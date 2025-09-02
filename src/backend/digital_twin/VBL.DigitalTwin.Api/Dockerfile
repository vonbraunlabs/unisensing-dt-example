# Base para runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build + restore
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# 1) Copia só o .csproj usando caminho relativo à RAIZ do repo (contexto ".")
COPY ["src/backend/digital_twin/VBL.DigitalTwin.Api/VBL.DigitalTwin.Api.csproj", "VBL.DigitalTwin.Api/"]

# 2) Restore do projeto
RUN dotnet restore "VBL.DigitalTwin.Api/VBL.DigitalTwin.Api.csproj"

# 3) Copia o restante do código
COPY . .

# 4) Entra na pasta do projeto (note o /src + caminho completo)
WORKDIR "/src/src/backend/digital_twin/VBL.DigitalTwin.Api"

# 5) Build
RUN dotnet build "VBL.DigitalTwin.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "VBL.DigitalTwin.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VBL.DigitalTwin.Api.dll"]