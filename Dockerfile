# Version-aligned multi-stage Linux build.
FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS build
WORKDIR /source
COPY global.json Directory.Build.props ./
COPY src/ ./src/
RUN dotnet restore src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj
RUN dotnet publish src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj \
    --configuration Release --no-restore --output /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble AS runtime
ARG CIHD_SOURCE_REVISION
LABEL org.opencontainers.image.revision=$CIHD_SOURCE_REVISION
WORKDIR /app
COPY --from=build /out/ ./
RUN mkdir -p /app/data && chown app:app /app/data
USER $APP_UID
EXPOSE 8443
ENTRYPOINT ["dotnet", "CampusITHelpDesk.Web.dll"]
