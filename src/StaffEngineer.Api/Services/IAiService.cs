using StaffEngineer.Api.Models;

namespace StaffEngineer.Api.Services;

public interface IAiService
{
    Task<EvaluationResult> EvaluateAnswerAsync(EvaluationRequest request, InterviewQuestion question);
    Task<string> GenerateHintAsync(int questionId);
    bool IsAvailable { get; }
}
