# ── Giai đoạn 1: build (có SDK) ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Chép .csproj trước để Docker cache bước restore
COPY EduHub.API/EduHub.API.csproj EduHub.API/
COPY EduHub.Application/EduHub.Application.csproj EduHub.Application/
COPY EduHub.Domain/EduHub.Domain.csproj EduHub.Domain/
COPY EduHub.Infrastructure/EduHub.Infrastructure.csproj EduHub.Infrastructure/
RUN dotnet restore EduHub.API/EduHub.API.csproj

COPY EduHub.API/ EduHub.API/
COPY EduHub.Application/ EduHub.Application/
COPY EduHub.Domain/ EduHub.Domain/
COPY EduHub.Infrastructure/ EduHub.Infrastructure/
RUN dotnet publish EduHub.API/EduHub.API.csproj -c Release -o /app/publish --no-restore

# ── Giai đoạn 2: runtime (chỉ ASP.NET, image nhẹ) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "EduHub.API.dll"]
