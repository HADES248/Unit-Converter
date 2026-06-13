# Stage 1 — build the app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY UnitConverter.Api/UnitConverter.Api.csproj UnitConverter.Api/
RUN dotnet restore UnitConverter.Api/UnitConverter.Api.csproj

# Copy everything else and build
COPY . .
RUN dotnet publish UnitConverter.Api/UnitConverter.Api.csproj \
    -c Release -o /app/publish

# Stage 2 — run the app (smaller final image, no SDK)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Railway and Render set PORT automatically
ENV ASPNETCORE_URLS=http://+:${PORT:-8080}

ENTRYPOINT ["dotnet", "UnitConverter.Api.dll"]