#!/bin/bash

dotnet tool restore
dotnet restore TimescaleSolution.slnx

docker compose up -d
echo "Waiting for database..."
sleep 7

echo "Applying migrations..."
dotnet dotnet-ef database update --project src/TimescaleAPI.Infrastructure.Data/TimescaleAPI.Infrastructure.Data.csproj --startup-project src/TimescaleAPI.Web/TimescaleAPI.csproj

echo "Starting application..."
dotnet run --project src/TimescaleAPI.Web/TimescaleAPI.csproj
