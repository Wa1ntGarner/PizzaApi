# API: сборка и публикация ASP.NET Core (.NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# восстановление пакетов отдельным слоем — кэш не сбрасывается при правке кода
COPY pizza.csproj ./
RUN dotnet restore pizza.csproj

COPY . .
RUN dotnet publish pizza.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "pizza.dll"]
