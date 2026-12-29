# Chương 6 — Testing, Docker và CI/CD: EduHub Production-Ready

MSSV: 0024418178. Kế thừa EduHub Chương 5 (JWT, Argon2id, Identity, QR check-in).

## Nội dung
- Unit test (xUnit, Moq, FluentAssertions): Club, Event, Registration, CheckIn
- Integration test cho `/api/clubs` và `/healthz` bằng `WebApplicationFactory` (EF Core in-memory)
- Dockerfile multi-stage (Alpine)
- Docker Compose: api + postgres, biến môi trường từ `.env`, healthcheck
- GitHub Actions (`.github/workflows/ci.yml` ở gốc repo): build, test, push image lên ghcr.io

## Test và coverage
```bash
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage
```

## Chạy bằng Docker
```bash
cp .env.example .env      # rồi sửa giá trị trong .env
docker compose up -d --build
docker compose ps         # api và postgres phải healthy
curl http://localhost:8080/healthz
```
Swagger: http://localhost:8080/swagger
