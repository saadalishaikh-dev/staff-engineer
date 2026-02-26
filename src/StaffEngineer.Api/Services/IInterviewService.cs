using StaffEngineer.Api.Models;

namespace StaffEngineer.Api.Services;

public interface IInterviewService
{
    Task<IEnumerable<InterviewQuestion>> GetAllQuestionsAsync(string? category = null, DifficultyLevel? difficulty = null);
    Task<InterviewQuestion?> GetQuestionByIdAsync(int id);
    Task<IEnumerable<string>> GetCategoriesAsync();
}
