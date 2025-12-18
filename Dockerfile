FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY *.sln ./
COPY src/AutoServiceFlow.Billing.Api/*.csproj ./src/AutoServiceFlow.Billing.Api/
COPY src/AutoServiceFlow.Billing.Application/*.csproj ./src/AutoServiceFlow.Billing.Application/
COPY src/AutoServiceFlow.Billing.Domain/*.csproj ./src/AutoServiceFlow.Billing.Domain/
COPY src/AutoServiceFlow.Billing.Infrastructure/*.csproj ./src/AutoServiceFlow.Billing.Infrastructure/

RUN dotnet restore

COPY . .
RUN dotnet publish src/AutoServiceFlow.Billing.Api -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "AutoServiceFlow.Billing.Api.dll"]
