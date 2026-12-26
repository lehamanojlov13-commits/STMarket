FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY ["STMarket.server.csproj", "./"]

RUN dotnet restore "STMarket.server.csproj"

COPY . .

RUN dotnet publish "STMarket.server.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "STMarket.server.dll"]
