FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Debian 11 (Bullseye) fue archivado; sus mirrors de seguridad dejaron
# de servir algunos paquetes y apt-get devolvía errores 404.
# Redirige las fuentes a los repositorios históricos oficiales de Debian.
RUN find /etc/apt -type f \( -name "*.list" -o -name "*.sources" \) \
    -exec sed -i \
        -e 's|https\?://deb.debian.org/debian-security|https://archive.debian.org/debian-security|g' \
        -e 's|https\?://security.debian.org/debian-security|https://archive.debian.org/debian-security|g' \
        -e 's|https\?://deb.debian.org/debian|https://archive.debian.org/debian|g' \
        {} + \
    && apt-get -o Acquire::Check-Valid-Until=false update \
    && apt-get install -y --no-install-recommends \
        wget \
        fontconfig \
        libjpeg62-turbo \
        libxrender1 \
        libxext6 \
        xfonts-75dpi \
        xfonts-base \
    && wget -O /tmp/wkhtmltox.deb \
        https://github.com/wkhtmltopdf/packaging/releases/download/0.12.6.1-2/wkhtmltox_0.12.6.1-2.bullseye_amd64.deb \
    && apt-get install -y --no-install-recommends /tmp/wkhtmltox.deb \
    && rm -f /tmp/wkhtmltox.deb \
    && rm -rf /var/lib/apt/lists/*


FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SmartCampus/SmartCampus.csproj", "SmartCampus/"]
COPY ["montessoriSystem.core.Application/MontessoriSystem.Core.Application.csproj", "montessoriSystem.core.Application/"]
COPY ["MontessoriSystem.Core.Domain/MontessoriSystem.Core.Domain.csproj", "MontessoriSystem.Core.Domain/"]
COPY ["MontessoriSystem.Core.Identity/MontessoriSystem.Infrastructure.Identity.csproj", "MontessoriSystem.Core.Identity/"]
COPY ["MontessoriSystem.Infrastructure.Shared/MontessoriSystem.Infrastructure.Shared.csproj", "MontessoriSystem.Infrastructure.Shared/"]
COPY ["MontessoriSystem.Infrastructure.Persistence/MontessoriSystem.Infrastructure.Persistence.csproj", "MontessoriSystem.Infrastructure.Persistence/"]
COPY ["MontessoriSystem.Infrastructure.Security/MontessoriSystem.Infrastructure.Security.csproj", "MontessoriSystem.Infrastructure.Security/"]
RUN dotnet restore "./SmartCampus/SmartCampus.csproj"
COPY . .
WORKDIR "/src/SmartCampus"

# Copia explícita de las vistas al directorio de publicación
RUN mkdir -p /app/Views && cp -r Views/* /app/Views/

RUN dotnet build "./SmartCampus.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./SmartCampus.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# Copia las vistas desde el stage de build
COPY --from=build /app/Views ./Views
ENTRYPOINT ["dotnet", "SmartCampus.dll"]