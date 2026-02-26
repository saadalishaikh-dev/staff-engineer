using MediatR;
using StaffEngineer.Api.Models;
using StaffEngineer.Api.Services;

namespace StaffEngineer.Api.CQRS.Queries;

public record GetQuestionsQuery(string? Category, DifficultyLevel? Difficulty) : IRequest<IEnumerable<InterviewQuestion>>;

public class GetQuestionsQueryHandler : IRequestHandler<GetQuestionsQuery, IEnumerable<InterviewQuestion>>
{
    private readonly IInterviewService _interviewService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<GetQuestionsQueryHandler> _logger;

    public GetQuestionsQueryHandler(IInterviewService interviewService, ICacheService cacheService, ILogger<GetQuestionsQueryHandler> logger)
    {
        _interviewService = interviewService;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<IEnumerable<InterviewQuestion>> Handle(GetQuestionsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"questions:{request.Category ?? "all"}:{request.Difficulty?.ToString() ?? "all"}";

        var cached = await _cacheService.GetAsync<List<InterviewQuestion>>(cacheKey);
        if (cached != null)
        {
            _logger.LogInformation("Cache hit for key: {CacheKey}", cacheKey);
            return cached;
        }

        var questions = await _interviewService.GetAllQuestionsAsync(request.Category, request.Difficulty);
        var questionList = questions.ToList();

        await _cacheService.SetAsync(cacheKey, questionList, TimeSpan.FromMinutes(10));
        return questionList;
    }
}
