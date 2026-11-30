#!/usr/bin/env python3
"""Pruebas funcionales de humo contra una API en ejecución.

Uso:
    python3 scripts/smoke-test.py

Requiere la base de datos demo recién sembrada (docker compose down -v + API).
No modifica datos: solo inicia sesión y realiza consultas.
"""

import json
import os
import sys
import urllib.error
import urllib.request

BASE_URL = os.environ.get("API_BASE_URL", "http://localhost:5080")
results = []


def call(method, path, body=None, token=None):
    data = json.dumps(body).encode() if body is not None else None
    request = urllib.request.Request(BASE_URL + path, data=data, method=method)
    request.add_header("Content-Type", "application/json")

    if token:
        request.add_header("Authorization", f"Bearer {token}")

    try:
        with urllib.request.urlopen(request, timeout=15) as response:
            text = response.read().decode()
            return response.status, (json.loads(text) if text else None)
    except urllib.error.HTTPError as error:
        text = error.read().decode()
        try:
            payload = json.loads(text)
        except Exception:
            payload = text
        return error.code, payload


def login(email, password):
    status, payload = call("POST", "/api/v1/auth/login", {"email": email, "password": password})
    if status != 200:
        raise RuntimeError(f"No se pudo iniciar sesión como {email}: {status} {payload}")
    return payload["accessToken"]


def check(name, condition, detail=""):
    results.append((name, bool(condition), detail))
    mark = "OK  " if condition else "FALLA"
    print(f"[{mark}] {name}" + (f" — {detail}" if detail else ""))


def main():
    try:
        health_status, health = call("GET", "/health")
    except Exception as error:  # noqa: BLE001
        print(f"No se pudo contactar la API en {BASE_URL}: {error}")
        return 1

    check("Health check público", health_status == 200 and health.get("status") == "Healthy")

    unauthorized, _ = call("GET", "/api/v1/practices")
    check("Endpoint protegido sin token", unauthorized == 401)

    wrong, _ = call(
        "POST",
        "/api/v1/auth/login",
        {"email": "admin@ucb.edu.bo", "password": "incorrecta"},
    )
    check("Login con contraseña incorrecta", wrong == 401)

    admin = login("admin@ucb.edu.bo", "UcbAdmin2026!")
    teacher = login("docente@ucb.edu.bo", "Demo2026!")
    director = login("director@ucb.edu.bo", "Demo2026!")
    student = login("estudiante@ucb.edu.bo", "Demo2026!")
    teacher_civ = login("docente.civ@ucb.edu.bo", "Demo2026!")
    student_civ = login("estudiante.civ@ucb.edu.bo", "Demo2026!")
    tutor = login("tutor@empresa-demo.com", "Demo2026!")

    _, careers = call("GET", "/api/v1/careers?pageSize=100", token=admin)
    codes = {career["code"] for career in careers["items"]}
    check("Carreras demo presentes", {"ING-SIS", "ING-CIV"} <= codes, ", ".join(sorted(codes)))

    _, users = call("GET", "/api/v1/users?pageSize=100", token=admin)
    check("Usuarios demo sembrados", users["totalItems"] >= 7, f"{users['totalItems']} usuarios")

    _, periods = call("GET", "/api/v1/academic-periods?pageSize=100", token=admin)
    period = next((p for p in periods["items"] if p["code"] == "2027-1"), None)
    check("Periodo 2027-1 presente", period is not None)

    sis = next(career for career in careers["items"] if career["code"] == "ING-SIS")
    civ = next(career for career in careers["items"] if career["code"] == "ING-CIV")

    _, sis_configs = call(
        "GET",
        f"/api/v1/career-configurations?careerId={sis['id']}&academicPeriodId={period['id']}",
        token=teacher,
    )
    active = next((version for version in sis_configs if version["status"] == "Active"), None)
    check(
        "Configuración vigente de ING-SIS",
        active is not None
        and active["requiredHours"] == 480
        and active["requirementCount"] == 3
        and active["evaluationCriterionCount"] == 2,
        f"v{active['version']}" if active else "sin vigente",
    )

    _, civ_configs = call(
        "GET",
        f"/api/v1/career-configurations?careerId={civ['id']}&academicPeriodId={period['id']}",
        token=teacher_civ,
    )
    check("ING-CIV sin configuración (caso negativo)", len(civ_configs) == 0)

    config_status, _ = call(
        "GET",
        f"/api/v1/career-configurations?careerId={sis['id']}&academicPeriodId={period['id']}",
        token=student,
    )
    check("Estudiante no accede a la configuración", config_status == 403)

    users_status, _ = call("GET", "/api/v1/users", token=student)
    check("Estudiante no accede a usuarios", users_status == 403)

    career_write, _ = call(
        "POST",
        "/api/v1/careers",
        {"code": "NO-PERM", "name": "No permitida", "isActive": True},
        teacher,
    )
    check("Docente no administra carreras", career_write == 403)

    _, practices_student = call("GET", "/api/v1/practices?pageSize=100", token=student)
    _, practices_teacher = call("GET", "/api/v1/practices?pageSize=100", token=teacher)
    _, practices_director = call("GET", "/api/v1/practices?pageSize=100", token=director)
    _, practices_tutor = call("GET", "/api/v1/practices?pageSize=100", token=tutor)
    _, practices_civ_teacher = call("GET", "/api/v1/practices?pageSize=100", token=teacher_civ)
    _, practices_civ_student = call("GET", "/api/v1/practices?pageSize=100", token=student_civ)

    check(
        "Práctica demo visible por estudiante, docente, director y tutor",
        min(
            practices_student["totalItems"],
            practices_teacher["totalItems"],
            practices_director["totalItems"],
            practices_tutor["totalItems"],
        )
        >= 1,
    )
    check(
        "Aislamiento de ING-CIV",
        practices_civ_teacher["totalItems"] == 0 and practices_civ_student["totalItems"] == 0,
    )

    practice = next(
        (item for item in practices_student["items"] if item["status"] == "Registered"),
        None,
    )
    check(
        "Práctica demo registrada con horas y tutor",
        practice is not None
        and practice["requiredHours"] == 480
        and practice["companyTutorName"] == "Tutor Demo",
    )

    if practice:
        detail_status, _ = call(
            "GET",
            f"/api/v1/practices/{practice['id']}",
            token=student_civ,
        )
        check("Estudiante ajeno no ve el detalle de la práctica", detail_status == 403)

    failed = [name for name, passed, _ in results if not passed]
    print()
    print(f"Resultado: {len(results) - len(failed)}/{len(results)} comprobaciones correctas.")

    if failed:
        print("Fallaron: " + ", ".join(failed))
        return 1

    return 0


if __name__ == "__main__":
    sys.exit(main())
