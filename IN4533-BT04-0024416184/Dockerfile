# syntax=docker/dockerfile:1
# Multi-stage Dockerfile cho EduHub.MiniApi (build context = thư mục gốc bài tập)

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Sao chép csproj trước để tận dụng layer cache khi restore gói NuGet
COPY src/EduHub.MiniApi.csproj src/
RUN dotnet restore src/EduHub.MiniApi.csproj

# Sao chép phần mã nguồn còn lại và publish bản Release
COPY src/ src/
RUN dotnet publish src/EduHub.MiniApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080

# Chạy bằng user không có quyền root có sẵn trong image aspnet
USER $APP_UID
ENTRYPOINT ["dotnet", "EduHub.MiniApi.dll"]
