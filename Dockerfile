FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY ["STMarket.Server.csproj", "./"]

RUN dotnet restore "STMarket.Server.csproj"

COPY . .

RUN dotnet publish "STMarket.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "STMarket.Server.dll"]