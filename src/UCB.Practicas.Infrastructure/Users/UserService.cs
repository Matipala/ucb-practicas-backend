using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;
using UCB.Practicas.Shared.Security;
using UCB.Practicas.Users.Application;
using UCB.Practicas.Users.Application.Abstractions;
using UCB.Practicas.Users.Application.Contracts;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Users;

public sealed class UserService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    TimeProvider timeProvider) : IUserService
{
    public async Task<PagedResult<UserDto>> GetUsersAsync(
        UserQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var users = db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            users = users.Where(candidate =>
                EF.Functions.ILike(candidate.Email, term) ||
                EF.Functions.ILike(candidate.FirstName, term) ||
                EF.Functions.ILike(candidate.LastName, term));
        }

        if (query.IsActive is { } isActive)
        {
            users = users.Where(candidate => candidate.IsActive == isActive);
        }

        if (!string.IsNullOrWhiteSpace(query.RoleCode))
        {
            var roleCode = query.RoleCode.Trim().ToUpperInvariant();
            users = users.Where(candidate =>
                db.UserRoles.Any(userRole =>
                    userRole.UserId == candidate.Id &&
                    userRole.IsActive &&
                    db.Roles.Any(role => role.Id == userRole.RoleId && role.Code == roleCode)));
        }

        if (query.CareerId is { } careerId)
        {
            users = users.Where(candidate =>
                db.UserCareers.Any(userCareer =>
                    userCareer.UserId == candidate.Id &&
                    userCareer.CareerId == careerId &&
                    userCareer.IsActive));
        }

        var totalItems = await users.CountAsync(cancellationToken);

        var pageItems = await users
            .OrderBy(candidate => candidate.LastName)
            .ThenBy(candidate => candidate.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = await MapUsersAsync(pageItems, cancellationToken);

        return new PagedResult<UserDto>(items, page, pageSize, totalItems);
    }

    public async Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var mapped = await MapUsersAsync([user], cancellationToken);
        return mapped[0];
    }

    public async Task<Result<UserDto>> CreateUserAsync(
        UserCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var rolesResult = await ResolveRolesAsync(request.Roles ?? [], cancellationToken);

        if (rolesResult.IsFailure)
        {
            return Result.Failure<UserDto>(rolesResult.Error!, rolesResult.ErrorType);
        }

        var roleAssignments = rolesResult.Value!;

        var careersResult = await ResolveCareersAsync(
            request.Careers ?? [],
            roleAssignments,
            cancellationToken);

        if (careersResult.IsFailure)
        {
            return Result.Failure<UserDto>(careersResult.Error!, careersResult.ErrorType);
        }

        var email = NormalizeEmail(request.Email);

        var domainError = ValidateEmailDomain(email, roleAssignments);

        if (domainError is not null)
        {
            return Result.Failure<UserDto>(domainError);
        }

        var emailExists = await db.Users.AnyAsync(
            candidate => candidate.Email == email,
            cancellationToken);

        if (emailExists)
        {
            return Result.Failure<UserDto>(
                $"Ya existe un usuario con el correo {email}.",
                ResultErrorType.Conflict);
        }

        var now = timeProvider.GetUtcNow();

        var user = new User
        {
            Email = email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DocumentNumber = NullIfWhiteSpace(request.DocumentNumber),
            Phone = NullIfWhiteSpace(request.Phone),
            IsActive = request.IsActive,
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        db.Users.Add(user);

        foreach (var career in careersResult.Value!)
        {
            db.UserCareers.Add(new UserCareer
            {
                UserId = user.Id,
                CareerId = career.CareerId,
                StudentCode = NullIfWhiteSpace(career.StudentCode),
                IsActive = true,
            });
        }

        foreach (var assignment in roleAssignments)
        {
            db.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = assignment.Role.Id,
                CareerId = assignment.CareerId,
                IsActive = true,
                AssignedAt = now,
            });
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Result.Failure<UserDto>(
                "No se pudo crear el usuario. Verifique el correo y el código de estudiante.",
                ResultErrorType.Conflict);
        }

        return Result.Success((await GetUserAsync(user.Id, cancellationToken))!);
    }

    public async Task<Result<UserDto>> UpdateUserAsync(
        Guid id,
        UserUpdateRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (user is null)
        {
            return Result.Failure<UserDto>("El usuario no existe.", ResultErrorType.NotFound);
        }

        var rolesResult = await ResolveRolesAsync(request.Roles ?? [], cancellationToken);

        if (rolesResult.IsFailure)
        {
            return Result.Failure<UserDto>(rolesResult.Error!, rolesResult.ErrorType);
        }

        var roleAssignments = rolesResult.Value!;

        if (id == currentUserId)
        {
            if (!request.IsActive)
            {
                return Result.Failure<UserDto>(
                    "No puede desactivar su propia cuenta.",
                    ResultErrorType.Forbidden);
            }

            var keepsAdmin = roleAssignments.Any(assignment =>
                assignment.Role.Code == RoleCodes.Admin && assignment.CareerId is null);

            if (!keepsAdmin)
            {
                return Result.Failure<UserDto>(
                    "No puede quitarse el rol Administrador.",
                    ResultErrorType.Forbidden);
            }
        }

        var careersResult = await ResolveCareersAsync(
            request.Careers ?? [],
            roleAssignments,
            cancellationToken);

        if (careersResult.IsFailure)
        {
            return Result.Failure<UserDto>(careersResult.Error!, careersResult.ErrorType);
        }

        var email = NormalizeEmail(request.Email);

        var domainError = ValidateEmailDomain(email, roleAssignments);

        if (domainError is not null)
        {
            return Result.Failure<UserDto>(domainError);
        }

        var emailExists = await db.Users.AnyAsync(
            candidate => candidate.Email == email && candidate.Id != id,
            cancellationToken);

        if (emailExists)
        {
            return Result.Failure<UserDto>(
                $"Ya existe un usuario con el correo {email}.",
                ResultErrorType.Conflict);
        }

        user.Email = email;
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.DocumentNumber = NullIfWhiteSpace(request.DocumentNumber);
        user.Phone = NullIfWhiteSpace(request.Phone);
        user.IsActive = request.IsActive;

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
            await RevokeSessionsAsync(user.Id, cancellationToken);
        }

        await ReconcileCareersAsync(user.Id, careersResult.Value!, cancellationToken);
        await ReconcileRolesAsync(user.Id, roleAssignments, cancellationToken);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Result.Failure<UserDto>(
                "No se pudo actualizar el usuario. Verifique el correo y el código de estudiante.",
                ResultErrorType.Conflict);
        }

        return Result.Success((await GetUserAsync(user.Id, cancellationToken))!);
    }

    public async Task<Result> ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Id == userId,
            cancellationToken);

        if (user is null)
        {
            return Result.Failure("El usuario no existe.", ResultErrorType.NotFound);
        }

        var verification = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.CurrentPassword);

        if (verification == PasswordVerificationResult.Failed)
        {
            return Result.Failure("La contraseña actual no es correcta.");
        }

        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.NewPassword)
            != PasswordVerificationResult.Failed)
        {
            return Result.Failure("La nueva contraseña debe ser diferente de la actual.");
        }

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);

        await RevokeSessionsAsync(userId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(
        CancellationToken cancellationToken = default)
    {
        return await db.Roles
            .AsNoTracking()
            .Where(role => role.IsActive)
            .OrderBy(role => role.Name)
            .Select(role => new RoleDto(role.Id, role.Code, role.Name))
            .ToListAsync(cancellationToken);
    }

    private async Task<Result<List<RoleAssignment>>> ResolveRolesAsync(
        List<UserRoleRequest> requestedRoles,
        CancellationToken cancellationToken)
    {
        if (requestedRoles.Count == 0)
        {
            return Result.Failure<List<RoleAssignment>>(
                "Debe asignar al menos un rol al usuario.");
        }

        var codes = requestedRoles
            .Select(role => role.RoleCode.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();

        var roles = await db.Roles
            .Where(role => role.IsActive && codes.Contains(role.Code))
            .ToDictionaryAsync(role => role.Code, cancellationToken);

        var missing = codes.Where(code => !roles.ContainsKey(code)).ToList();

        if (missing.Count > 0)
        {
            return Result.Failure<List<RoleAssignment>>(
                $"Roles no válidos: {string.Join(", ", missing)}.");
        }

        var assignments = new List<RoleAssignment>();

        foreach (var requested in requestedRoles)
        {
            var code = requested.RoleCode.Trim().ToUpperInvariant();
            var role = roles[code];

            var scopeError = UserRules.ValidateRoleScope(code, requested.CareerId);

            if (scopeError is not null)
            {
                return Result.Failure<List<RoleAssignment>>(scopeError);
            }

            assignments.Add(new RoleAssignment(role, requested.CareerId));
        }

        return Result.Success(assignments);
    }

    private async Task<Result<List<UserCareerRequest>>> ResolveCareersAsync(
        List<UserCareerRequest> requestedCareers,
        List<RoleAssignment> roleAssignments,
        CancellationToken cancellationToken)
    {
        var requestedCodes = requestedCareers
            .GroupBy(career => career.CareerId)
            .ToDictionary(group => group.Key, group => group.First().StudentCode);

        var careerIds = requestedCodes.Keys
            .Concat(roleAssignments
                .Where(assignment => assignment.CareerId.HasValue)
                .Select(assignment => assignment.CareerId!.Value))
            .Distinct()
            .ToArray();

        var existingIds = await db.Careers
            .Where(career => career.IsActive && careerIds.Contains(career.Id))
            .Select(career => career.Id)
            .ToListAsync(cancellationToken);

        if (existingIds.Count != careerIds.Length)
        {
            return Result.Failure<List<UserCareerRequest>>(
                "Una de las carreras no existe o está inactiva.",
                ResultErrorType.NotFound);
        }

        var careers = careerIds
            .Select(careerId => new UserCareerRequest
            {
                CareerId = careerId,
                StudentCode = requestedCodes.GetValueOrDefault(careerId),
            })
            .ToList();

        return Result.Success(careers);
    }

    private async Task ReconcileCareersAsync(
        Guid userId,
        List<UserCareerRequest> desiredCareers,
        CancellationToken cancellationToken)
    {
        var desiredByCareer = desiredCareers.ToDictionary(
            career => career.CareerId,
            career => career.StudentCode);

        var existing = await db.UserCareers
            .Where(userCareer => userCareer.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var (careerId, studentCode) in desiredByCareer)
        {
            var link = existing.FirstOrDefault(userCareer => userCareer.CareerId == careerId);

            if (link is null)
            {
                db.UserCareers.Add(new UserCareer
                {
                    UserId = userId,
                    CareerId = careerId,
                    StudentCode = NullIfWhiteSpace(studentCode),
                    IsActive = true,
                });

                continue;
            }

            link.IsActive = true;
            link.StudentCode = NullIfWhiteSpace(studentCode);
        }

        foreach (var link in existing.Where(userCareer =>
                     userCareer.IsActive && !desiredByCareer.ContainsKey(userCareer.CareerId)))
        {
            link.IsActive = false;
        }
    }

    private async Task ReconcileRolesAsync(
        Guid userId,
        List<RoleAssignment> desiredRoles,
        CancellationToken cancellationToken)
    {
        var existing = await db.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var assignment in desiredRoles)
        {
            var row = existing.FirstOrDefault(userRole =>
                userRole.RoleId == assignment.Role.Id &&
                userRole.CareerId == assignment.CareerId);

            if (row is null)
            {
                db.UserRoles.Add(new UserRole
                {
                    UserId = userId,
                    RoleId = assignment.Role.Id,
                    CareerId = assignment.CareerId,
                    IsActive = true,
                    AssignedAt = timeProvider.GetUtcNow(),
                });

                continue;
            }

            row.IsActive = true;
        }

        foreach (var row in existing.Where(userRole =>
                     userRole.IsActive &&
                     !desiredRoles.Any(assignment =>
                         assignment.Role.Id == userRole.RoleId &&
                         assignment.CareerId == userRole.CareerId)))
        {
            row.IsActive = false;
        }
    }

    private async Task RevokeSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var activeSessions = await db.RefreshTokens
            .Where(token => token.UserId == userId && token.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var session in activeSessions)
        {
            session.RevokedAt = now;
        }
    }

    private async Task<IReadOnlyList<UserDto>> MapUsersAsync(
        IReadOnlyCollection<User> users,
        CancellationToken cancellationToken)
    {
        if (users.Count == 0)
        {
            return [];
        }

        var userIds = users.Select(user => user.Id).ToArray();

        var roleRows = await (
                from userRole in db.UserRoles
                join role in db.Roles on userRole.RoleId equals role.Id
                where userIds.Contains(userRole.UserId) && userRole.IsActive
                select new
                {
                    userRole.Id,
                    userRole.UserId,
                    userRole.CareerId,
                    role.Code,
                    RoleName = role.Name,
                })
            .ToListAsync(cancellationToken);

        var careerRows = await db.UserCareers
            .Where(userCareer => userIds.Contains(userCareer.UserId) && userCareer.IsActive)
            .Select(userCareer => new
            {
                userCareer.Id,
                userCareer.UserId,
                userCareer.CareerId,
                userCareer.StudentCode,
            })
            .ToListAsync(cancellationToken);

        var careerIds = roleRows
            .Where(row => row.CareerId.HasValue)
            .Select(row => row.CareerId!.Value)
            .Concat(careerRows.Select(row => row.CareerId))
            .Distinct()
            .ToArray();

        var careerNames = await db.Careers
            .Where(career => careerIds.Contains(career.Id))
            .ToDictionaryAsync(career => career.Id, career => career.Name, cancellationToken);

        return users.Select(user => new UserDto(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.DocumentNumber,
                user.Phone,
                user.IsActive,
                user.CreatedAt,
                roleRows
                    .Where(row => row.UserId == user.Id)
                    .Select(row => new UserRoleDto(
                        row.Id,
                        row.Code,
                        row.RoleName,
                        row.CareerId,
                        row.CareerId.HasValue
                            ? careerNames.GetValueOrDefault(row.CareerId.Value)
                            : null))
                    .ToList(),
                careerRows
                    .Where(row => row.UserId == user.Id)
                    .Select(row => new UserCareerDto(
                        row.Id,
                        row.CareerId,
                        careerNames.GetValueOrDefault(row.CareerId, "—"),
                        row.StudentCode))
                    .ToList()))
            .ToList();
    }

    private static string? ValidateEmailDomain(
        string email,
        IReadOnlyCollection<RoleAssignment> roleAssignments)
    {
        var roleCodes = roleAssignments.Select(assignment => assignment.Role.Code);

        if (UserRules.RequiresInstitutionalEmail(roleCodes) &&
            !UserRules.IsInstitutionalEmail(email))
        {
            return "Las cuentas institucionales deben usar un correo @ucb.edu.bo. " +
                   "Solo el tutor empresarial puede usar un correo externo.";
        }

        return null;
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private sealed record RoleAssignment(Role Role, Guid? CareerId);
}
