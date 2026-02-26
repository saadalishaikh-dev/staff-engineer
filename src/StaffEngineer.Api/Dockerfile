FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/StaffEngineer.Api/StaffEngineer.Api.csproj", "src/StaffEngineer.Api/"]
RUN dotnet restore "src/StaffEngineer.Api/StaffEngineer.Api.csproj"
COPY . .
WORKDIR "/src/src/StaffEngineer.Api"
RUN dotnet build "StaffEngineer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "StaffEngineer.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create non-root user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "StaffEngineer.Api.dll"]
