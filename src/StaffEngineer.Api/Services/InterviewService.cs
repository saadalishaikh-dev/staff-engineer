using StaffEngineer.Api.Models;

namespace StaffEngineer.Api.Services;

public class InterviewService : IInterviewService
{
    private static readonly List<InterviewQuestion> _questions = new()
    {
        new InterviewQuestion
        {
            Id = 1,
            Title = "Design a distributed rate limiter",
            Description = "How would you design a rate limiting system that works across multiple service instances? Discuss the trade-offs between different approaches (token bucket, sliding window, fixed window) and how to handle distributed state.",
            Category = "System Design",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "distributed-systems", "rate-limiting", "redis", "system-design" },
            ExpectedAnswer = "A strong answer covers: Token bucket or sliding window algorithm, Redis for distributed state with atomic Lua scripts, local caching with eventual consistency, handling clock skew, trade-offs between strict vs approximate rate limiting, circuit breakers for Redis failures, and per-user vs global rate limits.",
            FollowUpQuestions = new List<string>
            {
                "How would you handle bursting traffic patterns?",
                "What happens when Redis becomes unavailable?",
                "How would you implement per-user vs per-IP rate limiting?",
                "How do you handle time synchronization across nodes?"
            },
            CodeExample = @"
// Redis Lua script for atomic sliding window rate limiting
local key = KEYS[1]
local limit = tonumber(ARGV[1])
local window = tonumber(ARGV[2])
local now = tonumber(ARGV[3])
local clearBefore = now - window

redis.call('ZREMRANGEBYSCORE', key, 0, clearBefore)
local count = redis.call('ZCARD', key)
if count < limit then
    redis.call('ZADD', key, now, now)
    redis.call('EXPIRE', key, window)
    return 1
end
return 0

// C# middleware usage
public class RateLimitMiddleware
{
    private readonly IConnectionMultiplexer _redis;
    private const int Limit = 100;
    private const int WindowSeconds = 60;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var clientId = context.Connection.RemoteIpAddress?.ToString() ?? ""unknown"";
        var key = $""rate_limit:{clientId}"";
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        var result = await _redis.GetDatabase().ScriptEvaluateAsync(
            LuaScript, new RedisKey[] { key },
            new RedisValue[] { Limit, WindowSeconds * 1000, now });

        if ((int)result == 0)
        {
            context.Response.StatusCode = 429;
            return;
        }
        await next(context);
    }
}"
        },
        new InterviewQuestion
        {
            Id = 2,
            Title = "Explain the CAP theorem and its practical implications",
            Description = "Describe the CAP theorem, give real-world examples of CP vs AP systems, and explain how modern distributed databases navigate these trade-offs. When would you choose each type?",
            Category = "Distributed Systems",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "cap-theorem", "distributed-systems", "consistency", "availability" },
            ExpectedAnswer = "CAP: Consistency (all nodes see same data), Availability (every request gets a response), Partition Tolerance (system continues during network splits). In practice, partition tolerance is mandatory, so you choose CA (impossible), CP (ZooKeeper, HBase, etcd), or AP (Cassandra, DynamoDB, CouchDB). PACELC extends CAP: under Partition, tradeoff between A and C; Else (normal operation), tradeoff between Latency and Consistency. Strong answers mention BASE (Basically Available, Soft state, Eventually consistent) vs ACID.",
            FollowUpQuestions = new List<string>
            {
                "How does Cassandra achieve tunable consistency?",
                "What is the difference between eventual consistency and strong consistency?",
                "How would you design a shopping cart that is always available?",
                "Explain the two-phase commit protocol and its drawbacks."
            },
            CodeExample = @"
// Cassandra tunable consistency example
// Write with QUORUM consistency (majority of replicas)
var session = cluster.Connect(""ecommerce"");
var statement = new SimpleStatement(
    ""INSERT INTO orders (id, user_id, total) VALUES (?, ?, ?)"",
    orderId, userId, total)
    .SetConsistencyLevel(ConsistencyLevel.Quorum);
session.Execute(statement);

// Read with ONE consistency (eventual - fast reads)
var readStatement = new SimpleStatement(
    ""SELECT * FROM orders WHERE id = ?"", orderId)
    .SetConsistencyLevel(ConsistencyLevel.One);

// For financial data, use SERIAL for linearizable reads
var checkStatement = new SimpleStatement(
    ""SELECT balance FROM accounts WHERE id = ?"", accountId)
    .SetConsistencyLevel(ConsistencyLevel.Serial);"
        },
        new InterviewQuestion
        {
            Id = 3,
            Title = "Design an event-driven microservices architecture",
            Description = "How would you migrate a monolithic e-commerce application to event-driven microservices? Cover domain decomposition, event sourcing, saga pattern for distributed transactions, and handling eventual consistency.",
            Category = "Architecture Patterns",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "microservices", "event-driven", "saga", "event-sourcing", "kafka" },
            ExpectedAnswer = "Key points: Domain-Driven Design for service boundaries (Order, Inventory, Payment, Shipping services). Saga pattern (choreography vs orchestration) for distributed transactions. Event sourcing for audit trail and temporal queries. Outbox pattern to prevent dual writes. Dead letter queues for failed events. Idempotency keys for exactly-once processing. Compensating transactions for rollback.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle the dual-write problem?",
                "Choreography vs orchestration sagas - when to use each?",
                "How do you debug issues in an event-driven system?",
                "What is the outbox pattern and why is it important?"
            },
            CodeExample = @"
// Outbox pattern - ensures atomicity between DB write and event publish
public class OrderService
{
    public async Task<Order> PlaceOrderAsync(CreateOrderCommand command)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var order = new Order { /* ... */ };
            _dbContext.Orders.Add(order);

            // Write event to outbox in same transaction
            _dbContext.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = ""OrderPlaced"",
                Payload = JsonSerializer.Serialize(new OrderPlacedEvent(order.Id)),
                CreatedAt = DateTime.UtcNow,
                ProcessedAt = null
            });

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

// Saga orchestrator
public class OrderSagaOrchestrator
{
    public async Task HandleOrderPlaced(OrderPlacedEvent evt)
    {
        await _inventoryService.ReserveItemsAsync(evt.OrderId, evt.Items);
        // On failure: publish OrderCancelled compensating event
    }
}"
        },
        new InterviewQuestion
        {
            Id = 4,
            Title = "How do you mentor junior and mid-level engineers?",
            Description = "As a staff engineer, describe your approach to mentoring engineers at different levels. How do you balance hands-on coding with technical leadership? How do you identify and develop engineering talent?",
            Category = "Leadership & Mentorship",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "mentorship", "leadership", "engineering-excellence", "career-growth" },
            ExpectedAnswer = "Strong answer includes: Structured 1:1s with technical career planning, code review as teaching opportunity (explain why, not just what), pairing on complex problems, helping engineers identify stretch goals, giving opportunities to lead projects, providing specific feedback on both technical and communication skills, sponsorship vs mentorship distinction, knowing when to give answers vs guide to discovery.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle a mentee who is resistant to feedback?",
                "How do you mentor someone who is more senior than you in some areas?",
                "Describe a time you helped an engineer grow significantly.",
                "How do you balance mentoring with your own delivery responsibilities?"
            },
            CodeExample = ""
        },
        new InterviewQuestion
        {
            Id = 5,
            Title = "Design a caching strategy for a high-traffic API",
            Description = "You have an API serving 100k requests/second with a database that can only handle 5k queries/second. Design a multi-layer caching strategy. Discuss cache invalidation, cache-aside vs write-through, TTL strategies, and cache stampede prevention.",
            Category = "Performance & Scalability",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "caching", "redis", "performance", "scalability", "cdn" },
            ExpectedAnswer = "Multi-layer: CDN (static/semi-static content, 60s-1h TTL), Application cache (in-memory, 1-30s TTL), Distributed cache (Redis, 1-10min TTL). Cache-aside for reads, write-through for critical data. Cache stampede prevention: mutex locks, probabilistic early expiration, background refresh. Cache invalidation: TTL-based, event-driven invalidation, cache tags. Hot key problem: local caching, key sharding.",
            FollowUpQuestions = new List<string>
            {
                "How do you prevent cache stampede under high load?",
                "What is the cache-aside pattern vs read-through pattern?",
                "How do you handle cache invalidation when data changes?",
                "What are hot keys and how do you handle them in Redis?"
            },
            CodeExample = @"
// Cache-aside with probabilistic early expiration (prevents stampede)
public async Task<Product?> GetProductAsync(int id)
{
    var cacheKey = $""product:{id}"";
    var cached = await _cache.GetAsync<CachedItem<Product>>(cacheKey);

    if (cached != null)
    {
        // Probabilistic early refresh: 5% chance of refresh in last 20% of TTL
        var remainingFraction = (cached.ExpiresAt - DateTime.UtcNow).TotalSeconds / 300.0;
        if (remainingFraction > 0.2 || Random.Shared.NextDouble() > 0.05)
            return cached.Value;
    }

    // Mutex to prevent stampede - only one request refreshes
    var lockKey = $""lock:{cacheKey}"";
    if (await _cache.SetAsync(lockKey, ""1"", TimeSpan.FromSeconds(5), onlyIfNotExists: true))
    {
        try
        {
            var product = await _repository.GetProductAsync(id);
            await _cache.SetAsync(cacheKey, new CachedItem<Product>(product, DateTime.UtcNow.AddMinutes(5)), TimeSpan.FromMinutes(5));
            return product;
        }
        finally
        {
            await _cache.RemoveAsync(lockKey);
        }
    }

    // Another process is refreshing, return stale data or wait
    return cached?.Value;
}"
        },
        new InterviewQuestion
        {
            Id = 6,
            Title = "Implement CQRS and Event Sourcing for an order system",
            Description = "Design and implement a Command Query Responsibility Segregation (CQRS) pattern with Event Sourcing for an e-commerce order system. Explain the benefits, drawbacks, and when to use this pattern.",
            Category = "Architecture Patterns",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "cqrs", "event-sourcing", "ddd", "architecture" },
            ExpectedAnswer = "CQRS separates read and write models for independent scaling. Event Sourcing stores state as sequence of events (full audit trail, temporal queries, event replay). Benefits: scalability, audit trail, temporal debugging. Drawbacks: eventual consistency, complexity, eventual data duplication. Use when: complex business logic, audit requirements, high read/write ratio disparity.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle schema evolution in event sourcing?",
                "What is a projection and how do you rebuild it?",
                "How do you handle concurrency in event sourcing?",
                "When would you NOT use event sourcing?"
            },
            CodeExample = @"
// Event sourced aggregate
public class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = new();
    public OrderStatus Status { get; private set; }
    public Guid CustomerId { get; private set; }

    // Apply method reconstructs state from events
    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case OrderCreated e:
                Id = e.OrderId;
                CustomerId = e.CustomerId;
                Status = OrderStatus.Pending;
                break;
            case OrderItemAdded e:
                _items.Add(new OrderItem(e.ProductId, e.Quantity, e.UnitPrice));
                break;
            case OrderConfirmed e:
                Status = OrderStatus.Confirmed;
                break;
        }
    }

    public void AddItem(Guid productId, int quantity, decimal unitPrice)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException(""Cannot add items to a non-pending order"");

        RaiseEvent(new OrderItemAdded(Id, productId, quantity, unitPrice));
    }
}

// Repository loads aggregate from event stream
public async Task<Order> GetOrderAsync(Guid orderId)
{
    var events = await _eventStore.LoadEventsAsync(orderId);
    var order = new Order();
    order.Rehydrate(events);
    return order;
}"
        },
        new InterviewQuestion
        {
            Id = 7,
            Title = "Design a secure authentication system with OAuth 2.0 and JWT",
            Description = "Design a production-grade authentication and authorization system. Cover OAuth 2.0 flows, JWT best practices, refresh token rotation, and how to prevent common security vulnerabilities (CSRF, token theft, replay attacks).",
            Category = "Security",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "security", "oauth2", "jwt", "authentication", "authorization" },
            ExpectedAnswer = "OAuth 2.0 PKCE flow for SPAs/mobile. JWT: short-lived access tokens (15min), long-lived refresh tokens with rotation. Store refresh tokens in httpOnly cookies (not localStorage). Refresh token family invalidation on theft detection. JWK endpoint for key rotation. Token binding to prevent theft. RBAC/ABAC for authorization. Rate limiting on auth endpoints. MFA for sensitive operations.",
            FollowUpQuestions = new List<string>
            {
                "What is the difference between authentication and authorization?",
                "Why are short-lived JWTs better than long-lived ones?",
                "How do you implement token revocation with JWTs?",
                "What is refresh token rotation and why is it important?"
            },
            CodeExample = @"
// JWT generation with proper claims
public string GenerateAccessToken(User user, IEnumerable<string> roles)
{
    var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new(JwtRegisteredClaimNames.Email, user.Email),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),  // unique per token
        new(JwtRegisteredClaimNames.Iat,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            ClaimValueTypes.Integer64),
    };
    claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config[""Jwt:Secret""]!));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _config[""Jwt:Issuer""],
        audience: _config[""Jwt:Audience""],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(15),  // Short-lived!
        signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
}

// Refresh token rotation - invalidate entire family on reuse
public async Task<TokenPair> RefreshAsync(string refreshToken)
{
    var stored = await _tokenStore.GetAsync(refreshToken);
    if (stored == null || stored.IsRevoked)
    {
        // Possible token theft - revoke entire family
        if (stored?.FamilyId != null)
            await _tokenStore.RevokeFamily(stored.FamilyId);
        throw new SecurityException(""Invalid refresh token"");
    }
    await _tokenStore.RevokeAsync(refreshToken);  // Rotate
    return await GenerateTokenPairAsync(stored.UserId, stored.FamilyId);
}"
        },
        new InterviewQuestion
        {
            Id = 8,
            Title = "How would you integrate GPT/LLM into a production application?",
            Description = "Describe your approach to building a production-ready LLM-powered feature. Cover prompt engineering, cost optimization, latency management, quality evaluation, and safety considerations.",
            Category = "AI & Machine Learning",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "llm", "gpt", "azure-openai", "prompt-engineering", "ai" },
            ExpectedAnswer = "Key areas: Prompt engineering (few-shot examples, system prompts, chain-of-thought), response caching for repeated queries, streaming for perceived performance, token optimization, output validation/guardrails, evals framework for quality testing, fallback strategies, cost monitoring, PII scrubbing before sending to API, rate limiting, semantic caching.",
            FollowUpQuestions = new List<string>
            {
                "How do you evaluate LLM output quality at scale?",
                "What is semantic caching and when does it help?",
                "How do you handle hallucinations in production?",
                "What is RAG (Retrieval Augmented Generation) and when to use it?"
            },
            CodeExample = @"
// Production LLM service with caching, retry, and streaming
public class LlmService
{
    private readonly OpenAIClient _client;
    private readonly ISemanticCache _semanticCache;

    public async IAsyncEnumerable<string> StreamCompletionAsync(
        string userPrompt,
        string systemPrompt,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        // Check semantic cache first (similarity search)
        var cached = await _semanticCache.FindSimilarAsync(userPrompt, threshold: 0.95);
        if (cached != null)
        {
            yield return cached;
            yield break;
        }

        var options = new ChatCompletionsOptions
        {
            DeploymentName = ""gpt-4"",
            Messages =
            {
                new ChatRequestSystemMessage(systemPrompt),
                new ChatRequestUserMessage(ScrubPii(userPrompt))  // PII protection
            },
            Temperature = 0.7f,
            MaxTokens = 1000,
            Stream = true
        };

        var response = await _client.GetChatCompletionsStreamingAsync(options, ct);
        var fullResponse = new StringBuilder();

        await foreach (var chunk in response.Value.GetChoicesStreaming(ct))
        {
            var content = chunk.Delta.Content ?? string.Empty;
            fullResponse.Append(content);
            yield return content;
        }

        // Cache the result
        await _semanticCache.StoreAsync(userPrompt, fullResponse.ToString());
    }
}"
        },
        new InterviewQuestion
        {
            Id = 9,
            Title = "Design a multi-region active-active deployment",
            Description = "How would you design a system that serves users from multiple geographic regions with active-active configuration? Cover data replication, conflict resolution, routing, and failover strategies.",
            Category = "Cloud & Infrastructure",
            Difficulty = DifficultyLevel.Principal,
            Tags = new List<string> { "multi-region", "active-active", "geo-distribution", "cloud", "azure" },
            ExpectedAnswer = "Traffic routing: Azure Traffic Manager or AWS Route 53 with latency-based routing. Data: Cosmos DB multi-region writes with automatic conflict resolution, or CockroachDB. Stateless services (session in Redis). CDN for static assets. Conflict resolution strategies: last-write-wins, vector clocks, CRDTs for mergeable data. Data sovereignty compliance. Circuit breakers for inter-region calls.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle data sovereignty and GDPR compliance in multi-region?",
                "What are CRDTs and when would you use them?",
                "How do you test failover scenarios?",
                "What is the difference between active-active and active-passive?"
            },
            CodeExample = @"
// Cosmos DB multi-region write with conflict resolution
var client = new CosmosClient(connectionString, new CosmosClientOptions
{
    ApplicationRegion = Regions.WestUS2,  // Preferred region
    ApplicationPreferredRegions = new List<string>
    {
        Regions.WestUS2,
        Regions.EastUS,
        Regions.WestEurope
    }
});

// Configure container with custom conflict resolution
var containerProperties = new ContainerProperties(""orders"", ""/userId"")
{
    ConflictResolutionPolicy = new ConflictResolutionPolicy
    {
        Mode = ConflictResolutionMode.Custom,
        ResolutionProcedure = ""dbs/ecommerce/colls/orders/sprocs/resolveConflict""
    }
};

// CRDT-style counter for distributed counting
public class DistributedCounter
{
    // G-Counter: each node only increments its own slot
    private readonly Dictionary<string, long> _counts = new();
    private readonly string _nodeId;

    public void Increment() => _counts[_nodeId] = (_counts.TryGetValue(_nodeId, out var v) ? v : 0) + 1;
    public long Value => _counts.Values.Sum();

    // Merge: take max of each node's count
    public DistributedCounter Merge(DistributedCounter other)
    {
        var merged = new DistributedCounter(_nodeId);
        foreach (var key in _counts.Keys.Union(other._counts.Keys))
            merged._counts[key] = Math.Max(
                _counts.GetValueOrDefault(key),
                other._counts.GetValueOrDefault(key));
        return merged;
    }
}"
        },
        new InterviewQuestion
        {
            Id = 10,
            Title = "Implement a circuit breaker pattern",
            Description = "Explain the circuit breaker pattern and implement it from scratch. Discuss how it differs from retry patterns, when to use each state (closed, open, half-open), and how to tune the thresholds.",
            Category = "Architecture Patterns",
            Difficulty = DifficultyLevel.Senior,
            Tags = new List<string> { "circuit-breaker", "resilience", "polly", "fault-tolerance" },
            ExpectedAnswer = "Circuit breaker has three states: Closed (normal operation), Open (failing fast), Half-Open (testing recovery). Closed->Open when failure rate exceeds threshold. Open->Half-Open after timeout. Half-Open->Closed on success, ->Open on failure. Different from retries: retries are for transient faults, circuit breaker is for systemic failures. Bulkhead pattern complements by isolating failures.",
            FollowUpQuestions = new List<string>
            {
                "How does circuit breaker interact with retry policies?",
                "What is the bulkhead pattern?",
                "How do you monitor circuit breaker state in production?",
                "What are the risks of setting thresholds too aggressively?"
            },
            CodeExample = @"
// Custom circuit breaker implementation
public class CircuitBreaker<T>
{
    private CircuitState _state = CircuitState.Closed;
    private int _failureCount;
    private DateTime _openedAt;
    private readonly int _failureThreshold;
    private readonly TimeSpan _resetTimeout;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<T> ExecuteAsync(Func<Task<T>> action)
    {
        await _lock.WaitAsync();
        try
        {
            if (_state == CircuitState.Open)
            {
                if (DateTime.UtcNow - _openedAt < _resetTimeout)
                    throw new CircuitBreakerOpenException();
                _state = CircuitState.HalfOpen;
            }
        }
        finally { _lock.Release(); }

        try
        {
            var result = await action();
            await OnSuccess();
            return result;
        }
        catch (Exception ex) when (ex is not CircuitBreakerOpenException)
        {
            await OnFailure();
            throw;
        }
    }

    private async Task OnSuccess()
    {
        await _lock.WaitAsync();
        try { _failureCount = 0; _state = CircuitState.Closed; }
        finally { _lock.Release(); }
    }

    private async Task OnFailure()
    {
        await _lock.WaitAsync();
        try
        {
            _failureCount++;
            if (_failureCount >= _failureThreshold || _state == CircuitState.HalfOpen)
            {
                _state = CircuitState.Open;
                _openedAt = DateTime.UtcNow;
            }
        }
        finally { _lock.Release(); }
    }
}

// Using Polly for production
var policy = Policy<HttpResponseMessage>
    .Handle<HttpRequestException>()
    .OrResult(r => !r.IsSuccessStatusCode)
    .CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 5,
        durationOfBreak: TimeSpan.FromSeconds(30),
        onBreak: (outcome, state, duration, context) =>
            logger.LogWarning(""Circuit breaker opened for {Duration}"", duration),
        onReset: context => logger.LogInformation(""Circuit breaker reset""));"
        },
        new InterviewQuestion
        {
            Id = 11,
            Title = "How do you conduct effective technical design reviews?",
            Description = "As a staff engineer, how do you run design reviews? What criteria do you use to evaluate designs? How do you balance speed with thoroughness? How do you handle disagreements about technical direction?",
            Category = "Leadership & Mentorship",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "design-review", "technical-leadership", "architecture", "collaboration" },
            ExpectedAnswer = "Structured approach: async pre-read, focused meeting (60-90min), clear decision criteria. Evaluate: correctness, simplicity, operability, security, cost, scalability. Use RFC/ADR documents. Escalation paths for unresolved disagreements. Strong opinions loosely held - data over seniority. Timeboxing decisions. Distinguishing reversible vs irreversible decisions (two-way vs one-way doors).",
            FollowUpQuestions = new List<string>
            {
                "How do you prevent analysis paralysis in design reviews?",
                "What is an ADR (Architecture Decision Record) and when do you use it?",
                "How do you handle a design you disagree with after a decision is made?",
                "How do you ensure diverse perspectives in design reviews?"
            },
            CodeExample = ""
        },
        new InterviewQuestion
        {
            Id = 12,
            Title = "Design a database sharding strategy",
            Description = "You need to scale a relational database beyond what vertical scaling can provide. Design a horizontal sharding strategy. Cover shard key selection, hot spots, resharding, cross-shard queries, and the trade-offs between different sharding approaches.",
            Category = "System Design",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "database", "sharding", "scalability", "sql", "distributed-systems" },
            ExpectedAnswer = "Shard key selection is critical: choose based on access patterns, avoid hot spots. Approaches: range-based (easy resharding, hot spots), hash-based (even distribution, hard resharding), directory-based (flexible, single point of failure). Consistent hashing for resharding. Cross-shard queries via scatter-gather or denormalization. Vitess or Citus for managed sharding. Global tables vs sharded tables.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle database migrations across shards?",
                "What is consistent hashing and why is it useful for resharding?",
                "How do you handle transactions that span multiple shards?",
                "When would you choose NoSQL over sharded SQL?"
            },
            CodeExample = @"
// Consistent hashing ring for shard routing
public class ConsistentHashRing
{
    private readonly SortedDictionary<uint, string> _ring = new();
    private readonly int _virtualNodes;
    private readonly HashAlgorithm _hasher = MD5.Create();

    public void AddNode(string node)
    {
        for (int i = 0; i < _virtualNodes; i++)
        {
            var hash = GetHash($""{node}:{i}"");
            _ring[hash] = node;
        }
    }

    public string GetNode(string key)
    {
        if (_ring.Count == 0) throw new InvalidOperationException(""No nodes available"");
        var hash = GetHash(key);
        // Find first node with hash >= key hash (clockwise)
        var node = _ring.FirstOrDefault(n => n.Key >= hash);
        return node.Value ?? _ring.First().Value;  // Wrap around
    }

    private uint GetHash(string key)
    {
        var bytes = _hasher.ComputeHash(Encoding.UTF8.GetBytes(key));
        return BitConverter.ToUInt32(bytes, 0);
    }
}

// Shard routing middleware
public class ShardRouter
{
    public IDbConnection GetConnection(string shardKey)
    {
        var shard = _ring.GetNode(shardKey);
        return _connectionPool[shard].GetConnection();
    }
}"
        },
        new InterviewQuestion
        {
            Id = 13,
            Title = "Implement observability for a microservices system",
            Description = "Design a comprehensive observability strategy for a microservices system. Cover the three pillars of observability (metrics, logs, traces), distributed tracing, alerting strategy, and SLI/SLO/SLA definitions.",
            Category = "Cloud & Infrastructure",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "observability", "opentelemetry", "distributed-tracing", "metrics", "alerting" },
            ExpectedAnswer = "Three pillars: Metrics (Prometheus/Azure Monitor) - latency p50/p95/p99, error rate, saturation. Logs (structured, correlation IDs, avoid logging PII). Traces (OpenTelemetry, B3 propagation across services). SLO: error budget based alerting (burn rate alerts). Four Golden Signals: latency, traffic, errors, saturation. Runbooks for every alert. Synthetic monitoring.",
            FollowUpQuestions = new List<string>
            {
                "What is an error budget and how do you use it?",
                "How do you correlate logs, metrics, and traces?",
                "What is the difference between monitoring and observability?",
                "How do you handle high-cardinality metrics?"
            },
            CodeExample = @"
// OpenTelemetry setup in .NET 8
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .SetResourceBuilder(ResourceBuilder.CreateDefault()
            .AddService(""OrderService"", serviceVersion: ""1.0.0"")
            .AddAttributes(new Dictionary<string, object>
            {
                [""deployment.environment""] = builder.Environment.EnvironmentName
            }))
        .AddAspNetCoreInstrumentation(opt =>
        {
            opt.RecordException = true;
            opt.Filter = ctx => !ctx.Request.Path.StartsWithSegments(""/health"");
        })
        .AddHttpClientInstrumentation()
        .AddSqlClientInstrumentation(opt => opt.SetDbStatementForText = true)
        .AddOtlpExporter(opt =>
            opt.Endpoint = new Uri(configuration[""OTEL_EXPORTER_OTLP_ENDPOINT""]!)))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddPrometheusExporter());

// Custom business metrics
public class OrderMetrics
{
    private readonly Counter<long> _ordersCreated;
    private readonly Histogram<double> _orderValue;

    public OrderMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(""OrderService"");
        _ordersCreated = meter.CreateCounter<long>(""orders.created"", description: ""Total orders created"");
        _orderValue = meter.CreateHistogram<double>(""order.value"", unit: ""USD"");
    }

    public void RecordOrder(decimal value, string region)
    {
        var tags = new TagList { { ""region"", region } };
        _ordersCreated.Add(1, tags);
        _orderValue.Record((double)value, tags);
    }
}"
        },
        new InterviewQuestion
        {
            Id = 14,
            Title = "Design a real-time collaborative document editor",
            Description = "Design the backend for a real-time collaborative document editor (like Google Docs). Handle concurrent edits from multiple users, conflict resolution, and offline support.",
            Category = "System Design",
            Difficulty = DifficultyLevel.Principal,
            Tags = new List<string> { "real-time", "websockets", "crdt", "operational-transform", "collaboration" },
            ExpectedAnswer = "Operational Transformation (OT) or CRDTs for conflict-free merging. OT: transform operations relative to concurrent operations (complex but used in Google Docs). CRDTs: simpler, eventually consistent, no central coordination. WebSockets for real-time sync. Server as single source of truth with sequence numbers. Offline: store ops locally, replay on reconnect. Presence service for cursor positions.",
            FollowUpQuestions = new List<string>
            {
                "What is the difference between OT and CRDTs?",
                "How do you handle network partitions in collaborative editing?",
                "How would you implement undo/redo in a collaborative system?",
                "How do you scale WebSocket connections across multiple servers?"
            },
            CodeExample = @"
// CRDT-based text editing with Logoot/LSEQ algorithm
public class CrdtDocument
{
    // Each character has a unique position identifier
    private readonly SortedList<PositionId, char> _content = new();

    public void Insert(PositionId position, char character, string siteId)
    {
        _content[position] = character;
        // Broadcast to all connected clients
        _broadcaster.Broadcast(new InsertOperation(position, character, siteId));
    }

    public void Delete(PositionId position, string siteId)
    {
        _content.Remove(position);
        _broadcaster.Broadcast(new DeleteOperation(position, siteId));
    }

    // Operations are commutative and idempotent - safe to apply in any order
    public void Apply(DocumentOperation op)
    {
        if (op is InsertOperation insert)
            _content[insert.Position] = insert.Character;
        else if (op is DeleteOperation delete)
            _content.Remove(delete.Position);
    }

    public string GetText() => new string(_content.Values.ToArray());
}

// WebSocket hub for real-time collaboration
public class DocumentHub : Hub
{
    public async Task JoinDocument(string documentId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, documentId);
        // Send current document state + pending operations
        var state = await _documentService.GetStateAsync(documentId);
        await Clients.Caller.SendAsync(""DocumentState"", state);
    }

    public async Task SendOperation(string documentId, DocumentOperation op)
    {
        await _documentService.ApplyOperationAsync(documentId, op);
        await Clients.OthersInGroup(documentId).SendAsync(""OperationReceived"", op);
    }
}"
        },
        new InterviewQuestion
        {
            Id = 15,
            Title = "Explain SOLID principles with real-world C# examples",
            Description = "Walk through each SOLID principle with practical C# examples. For each, explain when violations occur in practice, how to identify them in code reviews, and the consequences of not following them.",
            Category = "Architecture Patterns",
            Difficulty = DifficultyLevel.Senior,
            Tags = new List<string> { "solid", "design-principles", "clean-code", "csharp" },
            ExpectedAnswer = "SRP: one reason to change (e.g., separate logging from business logic). OCP: open for extension, closed for modification (strategy pattern, not switch statements). LSP: subtypes must be substitutable (no throwing NotImplementedException in overrides). ISP: specific interfaces over fat interfaces. DIP: depend on abstractions, not concretions. Key: these principles exist to manage change, not for their own sake.",
            FollowUpQuestions = new List<string>
            {
                "How do SOLID principles relate to testability?",
                "Can you over-apply SOLID principles? Give an example.",
                "How do you identify SRP violations in code reviews?",
                "How does dependency injection support SOLID principles?"
            },
            CodeExample = @"
// Open/Closed Principle violation vs correct approach
// BAD: Adding new payment type requires modifying existing code
public class PaymentProcessor
{
    public void Process(Payment payment)
    {
        if (payment.Type == ""CreditCard"") ProcessCreditCard(payment);
        else if (payment.Type == ""PayPal"") ProcessPayPal(payment);
        // Adding crypto requires modifying this class!
    }
}

// GOOD: Open for extension via strategy pattern
public interface IPaymentStrategy
{
    Task ProcessAsync(Payment payment);
    bool CanHandle(string paymentType);
}

public class PaymentProcessor
{
    private readonly IEnumerable<IPaymentStrategy> _strategies;

    public async Task ProcessAsync(Payment payment)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(payment.Type))
            ?? throw new NotSupportedException($""No handler for {payment.Type}"");
        await strategy.ProcessAsync(payment);
    }
}

// Register new payment types without changing PaymentProcessor
public class CryptoPaymentStrategy : IPaymentStrategy
{
    public bool CanHandle(string type) => type == ""Crypto"";
    public async Task ProcessAsync(Payment payment) { /* ... */ }
}

// Liskov Substitution Principle - violation example
// BAD: Square violates LSP for Rectangle
public class Rectangle { public virtual int Width { get; set; } public virtual int Height { get; set; } }
public class Square : Rectangle
{
    public override int Width { set { base.Width = base.Height = value; } }  // Breaks assumptions!
}
// Code expecting Rectangle will fail with Square:
void SetDimensions(Rectangle r) { r.Width = 5; r.Height = 10; Assert.Equal(50, r.Width * r.Height); }"
        },
        new InterviewQuestion
        {
            Id = 16,
            Title = "How do you handle technical debt strategically?",
            Description = "As a staff engineer, how do you identify, prioritize, and address technical debt? How do you communicate the business impact of technical debt to non-technical stakeholders? Describe your framework for making debt vs. feature trade-offs.",
            Category = "Leadership & Mentorship",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "technical-debt", "engineering-strategy", "communication", "prioritization" },
            ExpectedAnswer = "Categorize debt: reckless vs. prudent, deliberate vs. inadvertent (Fowler's quadrant). Quantify: developer time lost, incident rate, deployment frequency. Communicate in business terms: '$50k/quarter in lost productivity', 'blocking feature X'. Boy Scout Rule for incremental improvement. Dedicated debt reduction capacity (20% rule). Track in backlog with business justification. Distinguish debt from bugs.",
            FollowUpQuestions = new List<string>
            {
                "How do you prioritize between addressing tech debt and new features?",
                "How do you prevent debt accumulation in the first place?",
                "What metrics do you use to quantify technical debt?",
                "When is it acceptable to intentionally incur technical debt?"
            },
            CodeExample = ""
        },
        new InterviewQuestion
        {
            Id = 17,
            Title = "Design a content delivery network (CDN) from scratch",
            Description = "Design the core components of a CDN. Cover edge node architecture, cache invalidation, routing (anycast vs DNS), SSL termination, origin shielding, and how to handle dynamic vs static content.",
            Category = "System Design",
            Difficulty = DifficultyLevel.Principal,
            Tags = new List<string> { "cdn", "networking", "caching", "anycast", "system-design" },
            ExpectedAnswer = "Edge PoPs with local caches. Anycast routing for nearest node selection. Tiered caching: edge -> regional -> origin shield -> origin. Cache keys: URL + Vary headers. Purge API for invalidation. Dynamic content acceleration via optimized routing. SSL/TLS offloading at edge. DDoS protection. Real-time analytics. Cache-Control headers. Stale-while-revalidate.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle personalized content in a CDN?",
                "What is origin shielding and why is it important?",
                "How do CDNs handle SSL certificate management at edge nodes?",
                "What is the difference between push and pull CDNs?"
            },
            CodeExample = @"
// CDN cache-control middleware in .NET
public class CdnCacheMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        await next(context);

        var endpoint = context.GetEndpoint();
        var cacheAttr = endpoint?.Metadata.GetMetadata<CdnCacheAttribute>();

        if (cacheAttr != null)
        {
            var headers = context.Response.Headers;
            headers.CacheControl = new[]
            {
                $""public, max-age={cacheAttr.MaxAgeSecs}"",
                $""s-maxage={cacheAttr.CdnMaxAgeSecs}"",     // CDN-specific TTL
                ""stale-while-revalidate=60"",                // Serve stale while fetching
                cacheAttr.VaryByUser ? ""private"" : ""public""
            };
            if (cacheAttr.VaryHeaders?.Any() == true)
                headers.Vary = string.Join("", "", cacheAttr.VaryHeaders);
        }
    }
}

[AttributeUsage(AttributeTargets.Method)]
public class CdnCacheAttribute : Attribute
{
    public int MaxAgeSecs { get; set; } = 300;
    public int CdnMaxAgeSecs { get; set; } = 3600;
    public string[]? VaryHeaders { get; set; }
    public bool VaryByUser { get; set; }
}"
        },
        new InterviewQuestion
        {
            Id = 18,
            Title = "Implement a vector database search for AI applications",
            Description = "Explain how vector embeddings work and design a semantic search system using vector databases. Cover embedding models, similarity search algorithms (HNSW, IVF), and how to build a RAG (Retrieval Augmented Generation) pipeline.",
            Category = "AI & Machine Learning",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "vector-database", "embeddings", "rag", "semantic-search", "ai" },
            ExpectedAnswer = "Embeddings: dense vector representations capturing semantic meaning. Similarity: cosine similarity, dot product, Euclidean distance. HNSW (Hierarchical Navigable Small World) for approximate nearest neighbor. RAG pipeline: chunk documents, embed, store in vector DB, at query time embed query, find similar chunks, augment LLM prompt. Chunking strategies: fixed size with overlap, semantic chunking.",
            FollowUpQuestions = new List<string>
            {
                "What is the difference between sparse and dense vectors?",
                "How do you evaluate retrieval quality in a RAG system?",
                "What are the trade-offs between different vector similarity metrics?",
                "How do you handle document updates in a vector database?"
            },
            CodeExample = @"
// RAG pipeline implementation
public class RagService
{
    private readonly IEmbeddingService _embeddings;
    private readonly IVectorStore _vectorStore;
    private readonly IAiService _llm;

    public async Task<string> QueryAsync(string userQuestion)
    {
        // 1. Embed the query
        var queryVector = await _embeddings.GetEmbeddingAsync(userQuestion);

        // 2. Find semantically similar documents
        var relevantChunks = await _vectorStore.SearchAsync(
            vector: queryVector,
            topK: 5,
            minSimilarity: 0.7);

        // 3. Build context-augmented prompt
        var context = string.Join(""\n\n"", relevantChunks.Select(c =>
            string.Format(""Source: {0}\n{1}"", c.Source, c.Content)));

        var prompt = string.Format(
            ""Answer based on context. Context:\n{0}\n\nQuestion: {1}"",
            context, userQuestion);

        // 4. Generate answer with context
        return await _llm.CompleteAsync(prompt);
    }
}

// Document ingestion pipeline
public class DocumentIngestionPipeline
{
    public async Task IngestDocumentAsync(string document, string source)
    {
        // Chunk with overlap to preserve context
        var chunks = ChunkWithOverlap(document, chunkSize: 500, overlap: 50);

        var embeddings = await _embeddings.GetEmbeddingsBatchAsync(chunks);

        var entries = chunks.Zip(embeddings, (text, vec) => new VectorEntry
        {
            Id = Guid.NewGuid().ToString(),
            Content = text,
            Source = source,
            Vector = vec,
            Metadata = new { Source = source, IngestedAt = DateTime.UtcNow }
        });

        await _vectorStore.UpsertBatchAsync(entries);
    }
}"
        },
        new InterviewQuestion
        {
            Id = 19,
            Title = "SQL query optimization and index strategy",
            Description = "Given a slow-running query on a multi-million row database, walk through your diagnostic process and optimization strategies. Cover execution plans, index types, query rewriting, and when denormalization is appropriate.",
            Category = "Performance & Scalability",
            Difficulty = DifficultyLevel.Senior,
            Tags = new List<string> { "sql", "performance", "indexes", "query-optimization", "database" },
            ExpectedAnswer = "Process: EXPLAIN/execution plan, identify bottlenecks (table scans, nested loops). Index types: B-tree (default), covering indexes, partial indexes, composite indexes (column order matters). Query rewrites: avoid functions on indexed columns, use EXISTS over IN for subqueries, pagination with keyset vs OFFSET. Statistics: UPDATE STATISTICS, auto-update settings. Denormalization for read-heavy workloads.",
            FollowUpQuestions = new List<string>
            {
                "What is a covering index and when do you use it?",
                "How does index column order affect query performance?",
                "What is the N+1 query problem and how do you fix it?",
                "When would you choose a materialized view?"
            },
            CodeExample = @"
-- Slow query: find orders with their customer info and total items
-- BAD: N+1 queries and missing indexes
SELECT o.*, c.Name, c.Email,
       (SELECT COUNT(*) FROM OrderItems oi WHERE oi.OrderId = o.Id) as ItemCount
FROM Orders o
JOIN Customers c ON o.CustomerId = c.Id
WHERE o.CreatedAt > '2024-01-01'
ORDER BY o.CreatedAt DESC
OFFSET 0 ROWS FETCH NEXT 20 ROWS ONLY;

-- Create execution plan: this shows table scans and row-by-row processing

-- GOOD: Optimized with proper indexes and query rewrite
-- 1. Add covering index for the common query pattern
CREATE INDEX IX_Orders_CreatedAt_CustomerId
ON Orders (CreatedAt DESC)
INCLUDE (CustomerId, Status, TotalAmount);  -- Covering: avoids key lookup

-- 2. Add index for join
CREATE INDEX IX_Customers_Id_Name_Email
ON Customers (Id)
INCLUDE (Name, Email);

-- 3. Rewrite with keyset pagination (no OFFSET scan)
SELECT o.Id, o.CreatedAt, o.TotalAmount, c.Name,
       COUNT(oi.Id) as ItemCount
FROM Orders o
JOIN Customers c ON o.CustomerId = c.Id
LEFT JOIN OrderItems oi ON oi.OrderId = o.Id
WHERE o.CreatedAt > '2024-01-01'
  AND (o.CreatedAt < @LastCreatedAt OR (o.CreatedAt = @LastCreatedAt AND o.Id < @LastId))
GROUP BY o.Id, o.CreatedAt, o.TotalAmount, c.Name
ORDER BY o.CreatedAt DESC, o.Id DESC
FETCH NEXT 20 ROWS ONLY;  -- No OFFSET - uses index efficiently"
        },
        new InterviewQuestion
        {
            Id = 20,
            Title = "Design a feature flag system",
            Description = "Design a production-grade feature flag system that supports gradual rollouts, A/B testing, user targeting, and kill switches. How do you ensure it doesn't become a performance bottleneck or accumulate stale flags?",
            Category = "System Design",
            Difficulty = DifficultyLevel.Senior,
            Tags = new List<string> { "feature-flags", "gradual-rollout", "ab-testing", "system-design" },
            ExpectedAnswer = "Storage: Redis for fast reads with DB backup. SDK: local cache with background polling (avoid per-request network calls). Flag types: boolean, percentage rollout, user targeting (cohorts, attributes), time-based. Consistent hashing for percentage rollouts (same user always gets same variant). Lifecycle: draft -> active -> archived. Governance: require cleanup tickets, flag age alerts.",
            FollowUpQuestions = new List<string>
            {
                "How do you prevent 'flag debt' from accumulating?",
                "How do you ensure consistent assignment in A/B tests?",
                "What happens if the feature flag service goes down?",
                "How do you handle feature flags in database migrations?"
            },
            CodeExample = @"
// Feature flag service with local cache
public class FeatureFlagService : IFeatureFlagService
{
    private readonly IDistributedCache _cache;
    private readonly IFeatureFlagRepository _repository;
    private Dictionary<string, FeatureFlag> _localCache = new();
    private DateTime _lastRefresh = DateTime.MinValue;

    public async Task<bool> IsEnabledAsync(string flagName, User? user = null)
    {
        await RefreshCacheIfStaleAsync();

        if (!_localCache.TryGetValue(flagName, out var flag))
            return false;  // Default off for unknown flags

        return flag.Type switch
        {
            FlagType.Boolean => flag.Enabled,
            FlagType.PercentageRollout => IsInRollout(flag, user),
            FlagType.UserTargeting => IsTargeted(flag, user),
            _ => false
        };
    }

    private bool IsInRollout(FeatureFlag flag, User? user)
    {
        if (user == null) return false;
        // Consistent hashing: same user always in same bucket
        var hash = Fnv1aHash($""{flag.Name}:{user.Id}"");
        var bucket = hash % 100;
        return bucket < flag.RolloutPercentage;
    }

    private static uint Fnv1aHash(string input)
    {
        const uint FnvPrime = 16777619;
        uint hash = 2166136261;
        foreach (var b in Encoding.UTF8.GetBytes(input))
            hash = (hash ^ b) * FnvPrime;
        return hash;
    }
}

// Usage with cleanup tracking
[FeatureFlag(""new-checkout-flow"", ExpiresAfter = ""2024-06-01"")]
public async Task<IActionResult> Checkout(CheckoutRequest request)
{
    if (await _flags.IsEnabledAsync(""new-checkout-flow"", currentUser))
        return await NewCheckoutAsync(request);
    return await LegacyCheckoutAsync(request);
}"
        },
        new InterviewQuestion
        {
            Id = 21,
            Title = "Implement zero-downtime database migrations",
            Description = "How do you perform database schema changes (add/rename/remove columns, change data types) on a production database without downtime? Describe the expand-contract pattern and how to coordinate with application deployments.",
            Category = "System Design",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "database-migrations", "zero-downtime", "deployments", "devops" },
            ExpectedAnswer = "Expand-contract (parallel change) pattern: Phase 1 (Expand): add new column, write to both old and new. Phase 2: backfill old data, deploy code reading from new. Phase 3 (Contract): remove old column. Never rename directly (use add-copy-remove). Never add NOT NULL without default. Use tools like Flyway/EF Migrations. For large tables: batched updates with row locks, pt-online-schema-change.",
            FollowUpQuestions = new List<string>
            {
                "How do you handle large table migrations (hundreds of millions of rows)?",
                "What is the parallel change pattern?",
                "How do you rollback a migration that has already run?",
                "How do you handle foreign key constraints during migrations?"
            },
            CodeExample = @"
-- Zero-downtime column rename: OldName -> NewName
-- Step 1: Expand - add new column (backward compatible)
ALTER TABLE Users ADD COLUMN NewName NVARCHAR(100);
-- Deploy app: write to BOTH OldName and NewName, read from OldName

-- Step 2: Backfill existing data (batched to avoid lock contention)
DECLARE @BatchSize INT = 10000;
DECLARE @Offset INT = 0;
WHILE EXISTS (SELECT 1 FROM Users WHERE NewName IS NULL)
BEGIN
    UPDATE TOP (@BatchSize) Users
    SET NewName = OldName
    WHERE NewName IS NULL;
    WAITFOR DELAY '00:00:00.100';  -- Yield to avoid blocking
END
-- Deploy app: read from NewName, write to both

-- Step 3: Contract - remove old column
ALTER TABLE Users DROP COLUMN OldName;
-- Deploy app: only reference NewName

-- EF Core migration with batched backfill
public partial class RenameUserColumn : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Add new column
        migrationBuilder.AddColumn<string>(""NewName"", ""Users"", nullable: true);

        // Batched backfill via raw SQL
        migrationBuilder.Sql(@""
            DECLARE @done BIT = 0;
            WHILE @done = 0
            BEGIN
                UPDATE TOP (10000) Users SET NewName = OldName WHERE NewName IS NULL;
                IF @@ROWCOUNT = 0 SET @done = 1;
                WAITFOR DELAY '00:00:00.1';
            END"");
    }
}"
        },
        new InterviewQuestion
        {
            Id = 22,
            Title = "Design a Kubernetes-native application",
            Description = "How do you design a .NET application to be truly cloud-native and Kubernetes-ready? Cover health probes, graceful shutdown, secret management, horizontal pod autoscaling, and how to handle stateful services.",
            Category = "Cloud & Infrastructure",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "kubernetes", "cloud-native", "dotnet", "devops", "containers" },
            ExpectedAnswer = "Twelve-factor app principles. Liveness probe (is app alive) vs readiness probe (ready for traffic) vs startup probe (slow start). Graceful shutdown: drain in-flight requests, stop accepting new, cleanup resources. Secrets from Vault/Sealed Secrets, not env vars in YAML. HPA based on custom metrics (not just CPU). PodDisruptionBudget for availability. Sidecar pattern (service mesh, logging).",
            FollowUpQuestions = new List<string>
            {
                "What is the difference between liveness and readiness probes?",
                "How do you handle secrets rotation in Kubernetes?",
                "What is a PodDisruptionBudget and why is it important?",
                "How do you handle stateful services in Kubernetes?"
            },
            CodeExample = @"
// Graceful shutdown in .NET 8
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<GracefulShutdownService>();

var app = builder.Build();

// Readiness probe - checks if app is ready to serve traffic
app.MapGet(""/health/ready"", async (IServiceProvider sp) =>
{
    var checks = sp.GetRequiredService<IHealthCheckService>();
    var result = await checks.CheckHealthAsync(r => r.Tags.Contains(""ready""));
    return result.Status == HealthStatus.Healthy
        ? Results.Ok(new { status = ""ready"" })
        : Results.StatusCode(503);
});

// Liveness probe - checks if app needs restart
app.MapGet(""/health/live"", () => Results.Ok(new { status = ""alive"" }));

// Graceful shutdown handler
public class GracefulShutdownService : IHostedService
{
    private readonly IHostApplicationLifetime _lifetime;

    public Task StartAsync(CancellationToken ct)
    {
        _lifetime.ApplicationStopping.Register(() =>
        {
            // Stop accepting new requests (done by Kestrel automatically)
            // Wait for in-flight requests to complete
            Thread.Sleep(5000);  // Pre-stop hook delay
            // Flush telemetry, close DB connections, etc.
        });
        return Task.CompletedTask;
    }
    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}

// Kubernetes deployment snippet
// lifecycle:
//   preStop:
//     exec:
//       command: ['sh', '-c', 'sleep 5']  # Allow load balancer to deregister
// terminationGracePeriodSeconds: 30"
        },
        new InterviewQuestion
        {
            Id = 23,
            Title = "Threat modeling and secure design review",
            Description = "Walk through how you would perform a threat model for a new API feature that accepts user-uploaded files and processes them. Use the STRIDE model and describe mitigations for each threat category.",
            Category = "Security",
            Difficulty = DifficultyLevel.Staff,
            Tags = new List<string> { "security", "threat-modeling", "stride", "appsec" },
            ExpectedAnswer = "STRIDE: Spoofing (auth on upload), Tampering (validate file type/content, not just extension), Repudiation (audit logging), Information Disclosure (scan for PII, restrict access), Denial of Service (file size limits, rate limiting, async processing), Elevation of Privilege (execute in sandbox, no executing user content). Process in isolated environment, scan for malware, validate MIME type by parsing not extension.",
            FollowUpQuestions = new List<string>
            {
                "How do you validate file uploads safely?",
                "What is a SSRF attack and how do you prevent it?",
                "How do you safely process user-uploaded code or scripts?",
                "What is content security policy and how does it help?"
            },
            CodeExample = @"
// Secure file upload service
public class FileUploadService
{
    private static readonly Dictionary<string, byte[]> AllowedMagicBytes = new()
    {
        { ""image/jpeg"", new byte[] { 0xFF, 0xD8, 0xFF } },
        { ""image/png"", new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        { ""application/pdf"", new byte[] { 0x25, 0x50, 0x44, 0x46 } }
    };

    public async Task<UploadResult> UploadAsync(IFormFile file, string userId)
    {
        // 1. Size limit
        if (file.Length > 10 * 1024 * 1024)  // 10MB
            return UploadResult.Fail(""File too large"");

        // 2. Validate by magic bytes, NOT file extension (extension is user-controlled)
        using var stream = file.OpenReadStream();
        var header = new byte[8];
        await stream.ReadAsync(header);
        stream.Position = 0;

        var detectedType = DetectMimeType(header);
        if (detectedType == null)
            return UploadResult.Fail(""File type not allowed"");

        // 3. Generate safe filename (never use user-provided name)
        var safeFilename = $""{Guid.NewGuid()}{GetExtension(detectedType)}"";

        // 4. Store outside webroot, never serve directly from upload path
        var storagePath = Path.Combine(_storageRoot, userId, safeFilename);

        // 5. Scan for malware via ClamAV or similar
        if (!await _malwareScanner.ScanAsync(stream))
            return UploadResult.Fail(""File failed security scan"");

        // 6. Process in isolated container/process
        await _storageService.StoreAsync(storagePath, stream);

        // 7. Audit log
        _logger.LogInformation(""File uploaded: {SafeName} by {UserId}"", safeFilename, userId);

        return UploadResult.Ok(safeFilename);
    }
}"
        },
        new InterviewQuestion
        {
            Id = 24,
            Title = "Design a service mesh and API gateway architecture",
            Description = "Explain the difference between a service mesh and API gateway. When would you use each? Design an architecture using both for a microservices system with authentication, rate limiting, observability, and traffic management.",
            Category = "Cloud & Infrastructure",
            Difficulty = DifficultyLevel.Principal,
            Tags = new List<string> { "service-mesh", "api-gateway", "istio", "envoy", "microservices" },
            ExpectedAnswer = "API Gateway: north-south traffic (external to internal), authentication, rate limiting, SSL termination, request routing, API versioning. Service Mesh: east-west traffic (service to service), mTLS, load balancing, circuit breaking, observability (distributed tracing). Sidecar proxy (Envoy/Linkerd). Together: Gateway handles external auth and routing, mesh handles internal security and reliability. Avoid double encryption overhead.",
            FollowUpQuestions = new List<string>
            {
                "What is mTLS and why does it matter for service-to-service communication?",
                "How do you migrate to a service mesh without downtime?",
                "What is canary deployment and how does a service mesh enable it?",
                "How does Istio differ from Linkerd?"
            },
            CodeExample = @"
# Istio VirtualService for canary deployment
apiVersion: networking.istio.io/v1alpha3
kind: VirtualService
metadata:
  name: order-service
spec:
  hosts:
    - order-service
  http:
    - match:
        - headers:
            x-canary-user:
              exact: 'true'
      route:
        - destination:
            host: order-service
            subset: v2
    - route:
        - destination:
            host: order-service
            subset: v1
          weight: 90
        - destination:
            host: order-service
            subset: v2
          weight: 10  # 10% canary traffic
---
# DestinationRule for circuit breaking
apiVersion: networking.istio.io/v1alpha3
kind: DestinationRule
metadata:
  name: order-service
spec:
  host: order-service
  trafficPolicy:
    outlierDetection:
      consecutiveErrors: 5
      interval: 30s
      baseEjectionTime: 30s
  subsets:
    - name: v1
      labels:
        version: v1
    - name: v2
      labels:
        version: v2"
        }
    };

    public Task<IEnumerable<InterviewQuestion>> GetAllQuestionsAsync(string? category = null, DifficultyLevel? difficulty = null)
    {
        var questions = _questions.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(category))
            questions = questions.Where(q => q.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        if (difficulty.HasValue)
            questions = questions.Where(q => q.Difficulty == difficulty.Value);
        return Task.FromResult(questions);
    }

    public Task<InterviewQuestion?> GetQuestionByIdAsync(int id) =>
        Task.FromResult(_questions.FirstOrDefault(q => q.Id == id));

    public Task<IEnumerable<string>> GetCategoriesAsync() =>
        Task.FromResult(_questions.Select(q => q.Category).Distinct());
}
