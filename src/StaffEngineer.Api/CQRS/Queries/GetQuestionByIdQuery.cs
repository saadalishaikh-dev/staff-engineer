using MediatR;
using StaffEngineer.Api.Models;
using StaffEngineer.Api.Services;

namespace StaffEngineer.Api.CQRS.Queries;

public record GetQuestionByIdQuery(int Id) : IRequest<InterviewQuestion?>;

public class GetQuestionByIdQueryHandler : IRequestHandler<GetQuestionByIdQuery, InterviewQuestion?>
{
    private readonly IInterviewService _interviewService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<GetQuestionByIdQueryHandler> _logger;

    public GetQuestionByIdQueryHandler(IInterviewService interviewService, ICacheService cacheService, ILogger<GetQuestionByIdQueryHandler> logger)
    {
        _interviewService = interviewService;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<InterviewQuestion?> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"question:{request.Id}";

        var cached = await _cacheService.GetAsync<InterviewQuestion>(cacheKey);
        if (cached != null)
        {
            _logger.LogInformation("Cache hit for key: {CacheKey}", cacheKey);
            return cached;
        }

        var question = await _interviewService.GetQuestionByIdAsync(request.Id);
        if (question != null)
            await _cacheService.SetAsync(cacheKey, question, TimeSpan.FromMinutes(30));

        return question;
    }
}
