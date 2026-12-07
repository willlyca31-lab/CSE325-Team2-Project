# ---- Build stage: uses the full SDK to compile the app ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the whole project, then restore and publish in one step
COPY . ./
RUN dotnet publish CSE325-Team2-Project.csproj -c Release -o /app/publish

# ---- Run stage: a smaller image with only the runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CSE325-Team2-Project.dll"]