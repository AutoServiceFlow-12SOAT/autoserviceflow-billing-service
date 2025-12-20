# ============================================================
# AutoServiceFlow Billing-Service Dockerfile
# Build: docker build -f autoserviceflow-billing-service/Dockerfile -t billing-service .
# (executar a partir da raiz do monorepo)
# ============================================================

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar contracts (dependência compartilhada)
COPY autoserviceflow-contracts/src/AutoServiceFlow.Contracts/*.csproj ./autoserviceflow-contracts/src/AutoServiceFlow.Contracts/

# Copiar projetos do Billing-Service
COPY autoserviceflow-billing-service/*.sln ./autoserviceflow-billing-service/
COPY autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Api/*.csproj ./autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Api/
COPY autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Application/*.csproj ./autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Application/
COPY autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Application.Contracts/*.csproj ./autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Application.Contracts/
COPY autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Domain/*.csproj ./autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Domain/
COPY autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Infrastructure/*.csproj ./autoserviceflow-billing-service/src/AutoServiceFlow.Billing.Infrastructure/

# Restore
WORKDIR /src/autoserviceflow-billing-service
RUN dotnet restore src/AutoServiceFlow.Billing.Api/AutoServiceFlow.Billing.Api.csproj

# Copiar código fonte
WORKDIR /src
COPY autoserviceflow-contracts/ ./autoserviceflow-contracts/
COPY autoserviceflow-billing-service/ ./autoserviceflow-billing-service/

# Build
WORKDIR /src/autoserviceflow-billing-service
RUN dotnet publish src/AutoServiceFlow.Billing.Api -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AutoServiceFlow.Billing.Api.dll"]
