FROM mcr.microsoft.com/dotnet/sdk:11.0-resolute AS restore
ENV NUGET_PACKAGES=/nuget/packages
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/HtmlToPdf.Renderer/HtmlToPdf.Renderer.csproj", "src/HtmlToPdf.Renderer/"]
COPY ["src/Hosting/HtmlToPdf.ServiceDefaults/HtmlToPdf.ServiceDefaults.csproj", "src/Hosting/HtmlToPdf.ServiceDefaults/"]
RUN dotnet restore "./src/HtmlToPdf.Renderer/HtmlToPdf.Renderer.csproj"

FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute AS base
USER root
ENV PLAYWRIGHT_BROWSERS_PATH=/ms-playwright
COPY --from=restore /nuget/packages/microsoft.playwright/ /tmp/playwright/
RUN driver=$(echo /tmp/playwright/*/.playwright) \
    && apt-get update \
    && apt-get install -y --no-install-recommends libatomic1 tini fonts-noto-core \
    && "$driver/node/linux-x64/node" "$driver/package/cli.js" install --with-deps chromium --only-shell \
    && rm -rf /var/lib/apt/lists/* /tmp/playwright \
    && chmod -R a+rX /ms-playwright
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM restore AS build
ARG BUILD_CONFIGURATION=Release
COPY . .
WORKDIR "/src/src/HtmlToPdf.Renderer"
RUN dotnet build "./HtmlToPdf.Renderer.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./HtmlToPdf.Renderer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
COPY --from=publish --chmod=a+rX /app/publish .
ENTRYPOINT ["/usr/bin/tini", "--", "dotnet", "/app/HtmlToPdf.Renderer.dll"]
