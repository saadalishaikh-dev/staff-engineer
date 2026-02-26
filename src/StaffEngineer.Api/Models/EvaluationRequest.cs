namespace StaffEngineer.Api.Models;

public class EvaluationRequest
{
    public int QuestionId { get; set; }
    public string CandidateAnswer { get; set; } = string.Empty;
}

public class EvaluationResult
{
    public int QuestionId { get; set; }
    public string CandidateAnswer { get; set; } = string.Empty;
    public double Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public List<string> Strengths { get; set; } = new();
    public List<string> AreasForImprovement { get; set; } = new();
}
