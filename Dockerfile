# ---- Build stage: uses the full SDK to compile the app ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy just the project file first and restore packages.
# Docker caches this step, so later builds are faster when only code changes.
COPY CSE325-Team2-Project.csproj ./
RUN dotnet restore

# Copy everything else and publish a release build
COPY . ./
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---- Run stage: a smaller image with only the runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./

# .NET 8+ images listen on port 8080 by default; this makes it explicit
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CSE325-Team2-Project.dll"]