# Product Service

A production-ready .NET 8 / C# 12 product management microservice for an e-commerce platform.

## Overview

This microservice provides full CRUD management for products using a clean 3-layer architecture with CQRS (MediatR), Entity Framework Core + PostgreSQL, Azure AD JWT authentication, and Kubernetes-ready deployment manifests.

### Architecture

```
ProductService.API        — REST Controllers, Middleware, Swagger, Serilog
ProductService.Service    — MediatR CQRS Commands/Queries/Handlers, DTOs
ProductService.Data       — EF Core + Npgsql, Entities, Repositories
ProductService.Tests      — xUnit + Moq unit tests
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [PostgreSQL 14+](https://www.postgresql.org/) (local or Docker)
- [Docker](https://www.docker.com/) (for containerised runs)
- [kubectl](https://kubernetes.io/docs/tasks/tools/) + AKS cluster access (for K8s deploy)
- Azure AD tenant with an app registration (for production auth)

## Local Development Setup

### 1. Start PostgreSQL

```bash
docker run -d \
  --name pg-ecommerce \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=ecommerce \
  -p 5432:5432 \
  postgres:15
```

Create the schema:

```sql
CREATE SCHEMA IF NOT EXISTS ecommerce;
```

### 2. Configure environment

`appsettings.Development.json` is already configured for localhost with JWT validation **disabled** (`AzureAd:ClientId` is empty). No extra setup is needed for local runs.

### 3. Run the API

```bash
cd ProductService.API
dotnet run
```

The API starts at `http://localhost:5000` (or `https://localhost:5001`). Swagger UI is available at the root URL in Development mode.

### 4. Apply database migrations (first run)

The API auto-migrates on startup in Development. To run manually:

```bash
dotnet ef database update --project ProductService.Data --startup-project ProductService.API
```

## API Endpoints

All endpoints require a Bearer JWT (Azure AD in production, any token in development).

| Method | Route | Auth Role | Description |
|--------|-------|-----------|-------------|
| GET | `/api/v1/products` | Any authenticated | Paginated product list |
| GET | `/api/v1/products/{id}` | Any authenticated | Get product by ID |
| GET | `/api/v1/products/category/{cat}` | Any authenticated | Products by category |
| POST | `/api/v1/products` | Admin | Create product |
| PUT | `/api/v1/products/{id}` | Admin | Update product |
| DELETE | `/api/v1/products/{id}` | Admin | Delete product |
| PATCH | `/api/v1/products/{id}/status` | Admin or Manager | Update status |

### Pagination

```
GET /api/v1/products?pageNumber=1&pageSize=20
```

Response shape:

```json
{
  "items": [...],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 100,
  "totalPages": 5,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

## Environment Variables

| Variable | Description | Example |
|----------|-------------|---------|
| `DB_HOST` | PostgreSQL host | `localhost` |
| `DB_USER` | PostgreSQL username | `postgres` |
| `DB_PASSWORD` | PostgreSQL password | `secret` |
| `AzureAd__TenantId` | Azure AD tenant ID | `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx` |
| `AzureAd__ClientId` | Azure AD client/app ID | `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx` |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Production` |

## Running Tests

```bash
cd ProductService.Tests
dotnet test --verbosity normal
```

With code coverage:

```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

## Docker Build

```bash
# Build the image
docker build -t product-service:latest .

# Run locally (requires DB accessible from container)
docker run -d \
  -p 8080:8080 \
  -e DB_HOST=host.docker.internal \
  -e DB_USER=postgres \
  -e DB_PASSWORD=postgres \
  -e ASPNETCORE_ENVIRONMENT=Development \
  product-service:latest
```

## Kubernetes Deployment

### Prerequisites

- AKS cluster configured
- `ecommerce` namespace exists
- ACR credentials configured
- Secrets populated in `k8s/secret.yaml`

### Deploy

```bash
# Create namespace
kubectl create namespace ecommerce --dry-run=client -o yaml | kubectl apply -f -

# Apply ConfigMap and Secrets first
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/secret.yaml

# Deploy the service
kubectl apply -f k8s/deployment.yaml
kubectl apply -f k8s/service.yaml
kubectl apply -f k8s/hpa.yaml

# Verify
kubectl rollout status deployment/product-service -n ecommerce
kubectl get pods -n ecommerce
```

### Update image after CI push

```bash
kubectl set image deployment/product-service \
  product-service=<ACR_REGISTRY>/product-service:<NEW_TAG> \
  -n ecommerce
```

## Azure DevOps CI/CD

The `azure-pipelines.yml` defines a 3-stage pipeline:

1. **Build** — restore, build, test with coverage, publish artifact
2. **Docker** — build and push image to ACR (all branches)
3. **Deploy** — `kubectl apply` to AKS (main branch only)

### Required Pipeline Variables / Service Connections

| Name | Type | Description |
|------|------|-------------|
| `ACR_REGISTRY` | Variable | Your ACR login server, e.g. `myacr.azurecr.io` |
| `AzureContainerRegistryServiceConnection` | Service Connection | Docker Registry connection to ACR |
| `AKSServiceConnection` | Service Connection | Kubernetes connection to AKS |

## CI/CD Pipeline

Build and deployment pipelines are maintained in the [ecommerce-devops](https://github.com/Prasanta-Pan/ecommerce-devops) repository.
See `.azure-pipelines/product-service.yml` in that repo for the full pipeline definition.

## Product Status Values

| Status | Meaning |
|--------|---------|
| `AVAILABLE` | In stock and available for purchase |
| `SOLD` | Sold out |
| `BOOKED` | Reserved / pre-ordered |

## Health Check

```
GET /health
```

Returns HTTP 200 when the service and database connection are healthy.
