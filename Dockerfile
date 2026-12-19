# One image, two entrypoints. The default runs the API. Jobs override the command:
#   dotnet /app/jobs/MealMath.Jobs.dll
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/ src/
RUN dotnet publish src/Hosts/MealMath.Api/MealMath.Api.csproj -c Release -o /app/api
RUN dotnet publish src/Hosts/MealMath.Jobs/MealMath.Jobs.csproj -c Release -o /app/jobs

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "/app/api/MealMath.Api.dll"]
