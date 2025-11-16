# Multi-stage build for BankingApp API

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Build image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files for restore layer caching
COPY BankingApp.sln ./
COPY BankingApp.API/BankingApp.API.csproj BankingApp.API/
COPY BankingApp.Application/BankingApp.Application.csproj BankingApp.Application/
COPY BankingApp.Domain/BankingApp.Domain.csproj BankingApp.Domain/
COPY BankingApp.Infrastructure/BankingApp.Infrastructure.csproj BankingApp.Infrastructure/
COPY BankingApp.Tests/BankingApp.Tests.csproj BankingApp.Tests/

RUN dotnet restore BankingApp.sln

# Copy the rest of the source and publish
COPY . .
RUN dotnet publish BankingApp.API/BankingApp.API.csproj -c Release -o /app/publish --no-restore

# Final image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BankingApp.API.dll"]
