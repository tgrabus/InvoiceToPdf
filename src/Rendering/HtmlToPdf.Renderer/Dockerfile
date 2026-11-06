FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/Rendering/HtmlToPdf.Renderer/HtmlToPdf.Renderer.csproj", "src/Rendering/HtmlToPdf.Renderer/"]
COPY ["src/Hosting/HtmlToPdf.ServiceDefaults/HtmlToPdf.ServiceDefaults.csproj", "src/Hosting/HtmlToPdf.ServiceDefaults/"]
RUN dotnet restore "./src/Rendering/HtmlToPdf.Renderer/HtmlToPdf.Renderer.csproj"
COPY . .
WORKDIR "/src/src/Rendering/HtmlToPdf.Renderer"
RUN dotnet build "./HtmlToPdf.Renderer.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./HtmlToPdf.Renderer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
USER root
WORKDIR /app
COPY --from=publish /app/publish .
ENV PLAYWRIGHT_BROWSERS_PATH=/ms-playwright
RUN .playwright/node/linux-x64/node .playwright/package/cli.js install --with-deps chromium --no-shell \
    && apt-get update \
    && apt-get install -y --no-install-recommends curl tini fonts-noto-core \
    && rm -rf /var/lib/apt/lists/* \
    && chmod -R a+rX /ms-playwright
RUN chmod -R a+rX /app/.playwright
COPY --chmod=755 src/Rendering/HtmlToPdf.Renderer/start-container.sh /app/start-container.sh
USER $APP_UID
ENTRYPOINT ["/usr/bin/tini", "--", "/app/start-container.sh"]
