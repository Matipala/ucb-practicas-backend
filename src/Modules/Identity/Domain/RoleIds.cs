namespace UCB.Practicas.Identity.Domain;

/// <summary>Identificadores estables de los roles del sistema (coinciden con el seed).</summary>
public static class RoleIds
{
    public static readonly Guid Admin = Guid.Parse("00000000-0000-0000-0000-000000000001");
    public static readonly Guid CareerTeacher = Guid.Parse("00000000-0000-0000-0000-000000000002");
    public static readonly Guid CareerDirector = Guid.Parse("00000000-0000-0000-0000-000000000003");
    public static readonly Guid Student = Guid.Parse("00000000-0000-0000-0000-000000000004");
    public static readonly Guid CompanyTutor = Guid.Parse("00000000-0000-0000-0000-000000000005");
}
