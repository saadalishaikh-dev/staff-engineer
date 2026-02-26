# Staff Engineer Interview Questions API

A comprehensive .NET 8 Web API for staff-level software engineer interview questions with AI-powered answer evaluation using Azure OpenAI.

## Overview

This project provides a curated library of **24 substantive interview questions** spanning key staff engineer competency areas, with:
- 🤖 **AI-powered evaluation** using Azure OpenAI GPT-4
- 📊 **Multi-layer caching** with Redis (graceful fallback)
- 📡 **CQRS pattern** using MediatR
- 🔭 **Observability** via OpenTelemetry + Serilog
- 🐳 **Docker & Kubernetes** ready
- ☁️ **Azure deployment** via Bicep IaC
- ✅ **Comprehensive test suite** (unit + integration)

---

## Interview Question Categories

| Category | # Questions | Difficulty |
|----------|-------------|------------|
| System Design | 5 | Staff / Principal |
| Architecture Patterns | 4 | Senior / Staff |
| Distributed Systems | 1 | Staff |
| Leadership & Mentorship | 3 | Staff |
| Performance & Scalability | 2 | Senior / Staff |
| Security | 2 | Staff |
| AI & Machine Learning | 2 | Staff |
| Cloud & Infrastructure | 4 | Staff / Principal |

### Sample Questions
1. **Design a distributed rate limiter** — Redis Lua scripts, token bucket vs sliding window
2. **CAP theorem and practical implications** — CP vs AP systems, PACELC, BASE
3. **Event-driven microservices architecture** — Saga pattern, outbox pattern, event sourcing
4. **Mentoring engineers at different levels** — Career ladders, sponsorship vs mentorship
5. **Multi-layer caching strategy** — Cache stampede prevention, cache-aside, hot keys
6. **CQRS and Event Sourcing** — Aggregate roots, event replay, projections
7. **OAuth 2.0 and JWT security** — PKCE, refresh token rotation, token families
8. **LLM integration in production** — Prompt engineering, RAG, semantic caching
9. **Multi-region active-active deployment** — Cosmos DB, CRDTs, conflict resolution
10. **Circuit breaker pattern** — Polly, state machine, bulkhead pattern
11. **Technical design reviews** — RFC/ADR documents, reversible decisions
12. **Database sharding strategy** — Consistent hashing, cross-shard queries
13. **Observability for microservices** — OpenTelemetry, SLI/SLO, error budgets
14. **Real-time collaborative editor** — OT vs CRDTs, WebSockets, offline sync
15. **SOLID principles with C# examples** — Strategy pattern, LSP violations
16. **Technical debt strategy** — Fowler's quadrant, quantification, boy scout rule
17. **CDN design from scratch** — Anycast, tiered caching, origin shielding
18. **Vector database and RAG** — HNSW, embeddings, retrieval pipeline
19. **SQL query optimization** — Execution plans, covering indexes, keyset pagination
20. **Feature flag system** — Percentage rollout, consistent hashing, lifecycle
21. **Zero-downtime database migrations** — Expand-contract pattern, batched backfill
22. **Kubernetes-native application design** — Health probes, graceful shutdown, HPA
23. **Threat modeling with STRIDE** — Secure file uploads, SSRF prevention
24. **Service mesh vs API gateway** — Istio VirtualService, canary deployments, mTLS

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (optional)
- [kubectl](https://kubernetes.io/docs/tasks/tools/) (optional, for Kubernetes)
- [Azure CLI](https://docs.microsoft.com/cli/azure/install-azure-cli) (optional, for Azure)

### Local Development

```bash
# Clone and restore
git clone https://github.com/your-org/staff-engineer.git
cd staff-engineer
dotnet restore

# Run the API
cd src/StaffEngineer.Api
dotnet run

# API available at https://localhost:7001 and http://localhost:5001
# Swagger UI at https://localhost:7001/swagger
```

### Running Tests

```bash
dotnet test --verbosity normal
```

### Docker Compose (recommended for local dev)

```bash
# Start API + Redis
docker compose up --build

# API at http://localhost:8080
# Swagger at http://localhost:8080/swagger
```

With Azure OpenAI:
```bash
AZURE_OPENAI_ENDPOINT=https://your-instance.openai.azure.com/ \
AZURE_OPENAI_API_KEY=your-key \
docker compose up --build
```

### Kubernetes Deployment

```bash
# Create namespace and apply manifests
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/secret.yaml
kubectl apply -f k8s/deployment.yaml
kubectl apply -f k8s/service.yaml
kubectl apply -f k8s/ingress.yaml
kubectl apply -f k8s/hpa.yaml

# Or apply all at once
kubectl apply -f k8s/

# Check status
kubectl get pods -n staff-engineer
kubectl get hpa -n staff-engineer
```

### Azure Deployment (Bicep)

```bash
# Login and create resource group
az login
az group create --name rg-staffengineer-prod --location eastus

# Deploy infrastructure
az deployment group create \
  --resource-group rg-staffengineer-prod \
  --template-file azure/main.bicep \
  --parameters azure/parameters.json
```

---

## API Documentation

### Base URL
- Local: `http://localhost:5001`
- Docker: `http://localhost:8080`
- Production: `https://staffengineer-api-prod.azurewebsites.net`

### Endpoints

#### Interview Questions

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/interview` | Get all questions (with optional filters) |
| `GET` | `/api/interview/{id}` | Get question by ID |
| `GET` | `/api/interview/categories` | Get all categories |

**Query Parameters for GET /api/interview:**
- `category` (string): Filter by category name (case-insensitive)
- `difficulty` (enum): `Junior`, `Mid`, `Senior`, `Staff`, `Principal`

#### AI Services

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/ai/evaluate` | Evaluate a candidate answer |
| `GET` | `/api/ai/hint/{questionId}` | Get a hint for a question |
| `GET` | `/api/ai/status` | Check if AI service is available |

**POST /api/ai/evaluate request body:**
```json
{
  "questionId": 1,
  "candidateAnswer": "I would use Redis with a Lua script for atomic operations..."
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "questionId": 1,
    "score": 8.5,
    "feedback": "Strong answer covering the key aspects...",
    "strengths": ["Mentioned atomic operations", "Discussed trade-offs"],
    "areasForImprovement": ["Could discuss clock skew handling"]
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Health

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/health` | ASP.NET health check endpoint |
| `GET` | `/api/health` | Detailed health with service status |

### Swagger UI
Available at `/swagger` when running in Development mode.

---

## Architecture Overview

```
┌─────────────────────────────────────────────────┐
│                   API Gateway                    │
│              (Azure API Management)              │
└──────────────────────┬──────────────────────────┘
                       │
┌──────────────────────▼──────────────────────────┐
│              StaffEngineer.Api                   │
│  ┌──────────┐  ┌──────────┐  ┌──────────────┐   │
│  │Interview │  │    AI    │  │   Health     │   │
│  │Controller│  │Controller│  │  Controller  │   │
│  └────┬─────┘  └────┬─────┘  └──────────────┘   │
│       │             │                            │
│  ┌────▼─────────────▼──────────────────────┐     │
│  │            MediatR (CQRS)               │     │
│  │   GetQuestionsQuery / GetByIdQuery      │     │
│  └────┬────────────────────────────────────┘     │
│       │                                          │
│  ┌────▼──────────┐  ┌─────────────────────────┐  │
│  │InterviewService│  │    AzureOpenAiService   │  │
│  │  (24 questions)│  │  (GPT-4 evaluation)    │  │
│  └───────────────┘  └─────────────────────────┘  │
│                                                  │
│  ┌─────────────────────────────────────────────┐  │
│  │         RedisCacheService (optional)        │  │
│  └─────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────┘
         │                          │
┌────────▼──────┐          ┌────────▼──────┐
│     Redis     │          │  Azure OpenAI │
│  (Caching)    │          │    (GPT-4)    │
└───────────────┘          └───────────────┘
```

### Key Patterns Used
- **CQRS** — Commands and queries separated via MediatR
- **Repository Pattern** — `IInterviewService` abstracts question storage
- **Decorator/Cache-Aside** — Transparent caching layer in query handlers
- **Circuit Breaker** — Graceful Redis and OpenAI degradation
- **Outbox Pattern** — Discussed in interview question examples
- **Event Sourcing** — Demonstrated in question code examples

### Technology Stack

| Layer | Technology |
|-------|-----------|
| Framework | .NET 8, ASP.NET Core Web API |
| Messaging | MediatR (CQRS) |
| Caching | StackExchange.Redis |
| AI | Azure OpenAI (GPT-4) |
| Logging | Serilog + Console/AppInsights sinks |
| Tracing | OpenTelemetry (OTLP/Console) |
| Monitoring | Azure Application Insights |
| Validation | FluentValidation |
| Testing | xUnit, Moq, FluentAssertions, WebApplicationFactory |
| Containers | Docker, Docker Compose |
| Orchestration | Kubernetes (with HPA) |
| IaC | Azure Bicep |
| CI/CD | GitHub Actions |

---

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ConnectionStrings__Redis` | Redis connection string | `localhost:6379` |
| `AzureOpenAI__Endpoint` | Azure OpenAI endpoint URL | (empty - AI disabled) |
| `AzureOpenAI__ApiKey` | Azure OpenAI API key | (empty - AI disabled) |
| `AzureOpenAI__DeploymentName` | GPT deployment name | `gpt-4` |
| `ApplicationInsights__ConnectionString` | App Insights connection string | (empty) |

### AI Feature Availability
The API works fully without Azure OpenAI configured — questions are served from the in-memory store. When `AzureOpenAI:Endpoint` and `AzureOpenAI:ApiKey` are set, AI evaluation and hints are enabled.

### Redis Availability
If Redis is unavailable, the API falls through to direct service calls without caching. No data loss occurs.

---

## Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/add-questions`
3. Add your interview questions to `InterviewService.cs`
4. Write tests for new functionality
5. Ensure `dotnet test` passes
6. Submit a Pull Request

### Adding Interview Questions

Questions are in `src/StaffEngineer.Api/Services/InterviewService.cs`. Each question has:
- `Id` — unique integer
- `Title` — concise question title
- `Description` — detailed question with context
- `Category` — one of the defined categories
- `Difficulty` — `Junior`, `Mid`, `Senior`, `Staff`, or `Principal`
- `Tags` — list of relevant technology/concept tags
- `ExpectedAnswer` — key points a strong answer should cover
- `FollowUpQuestions` — deeper probing questions
- `CodeExample` — relevant code snippet (use `@""` verbatim strings)

---

## License

MIT License - see [LICENSE](LICENSE) for details.
