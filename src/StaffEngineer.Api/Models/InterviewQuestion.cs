namespace StaffEngineer.Api.Models;

public class InterviewQuestion
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public List<string> Tags { get; set; } = new();
    public string ExpectedAnswer { get; set; } = string.Empty;
    public List<string> FollowUpQuestions { get; set; } = new();
    public string CodeExample { get; set; } = string.Empty;
}

public enum DifficultyLevel
{
    Junior,
    Mid,
    Senior,
    Staff,
    Principal
}
