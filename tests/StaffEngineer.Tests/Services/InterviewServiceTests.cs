using FluentAssertions;
using StaffEngineer.Api.Models;
using StaffEngineer.Api.Services;
using Xunit;

namespace StaffEngineer.Tests.Services;

public class InterviewServiceTests
{
    private readonly InterviewService _service = new();

    [Fact]
    public async Task GetAllQuestionsAsync_ReturnsQuestions()
    {
        var questions = await _service.GetAllQuestionsAsync();
        questions.Should().NotBeNullOrEmpty();
        questions.Should().HaveCountGreaterThanOrEqualTo(20);
    }

    [Fact]
    public async Task GetAllQuestionsAsync_FiltersByCategory()
    {
        var allQuestions = await _service.GetAllQuestionsAsync();
        var category = allQuestions.First().Category;

        var filtered = await _service.GetAllQuestionsAsync(category: category);

        filtered.Should().NotBeEmpty();
        filtered.Should().OnlyContain(q => q.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetAllQuestionsAsync_FiltersByDifficulty()
    {
        var filtered = await _service.GetAllQuestionsAsync(difficulty: DifficultyLevel.Staff);

        filtered.Should().NotBeEmpty();
        filtered.Should().OnlyContain(q => q.Difficulty == DifficultyLevel.Staff);
    }

    [Fact]
    public async Task GetAllQuestionsAsync_ReturnsAll_WhenNoFilter()
    {
        var all = await _service.GetAllQuestionsAsync();
        var withCategory = await _service.GetAllQuestionsAsync(category: "System Design");

        all.Count().Should().BeGreaterThan(withCategory.Count());
    }

    [Fact]
    public async Task GetQuestionByIdAsync_ReturnsCorrectQuestion()
    {
        var question = await _service.GetQuestionByIdAsync(1);

        question.Should().NotBeNull();
        question!.Id.Should().Be(1);
        question.Title.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetQuestionByIdAsync_ReturnsNull_ForInvalidId()
    {
        var question = await _service.GetQuestionByIdAsync(99999);

        question.Should().BeNull();
    }

    [Fact]
    public async Task GetCategoriesAsync_ReturnsDistinctCategories()
    {
        var categories = await _service.GetCategoriesAsync();
        var categoryList = categories.ToList();

        categoryList.Should().NotBeEmpty();
        categoryList.Should().OnlyHaveUniqueItems();
        categoryList.Should().Contain("System Design");
        categoryList.Should().Contain("Architecture Patterns");
        categoryList.Should().Contain("Leadership & Mentorship");
    }

    [Fact]
    public async Task GetAllQuestionsAsync_AllQuestionsHaveRequiredFields()
    {
        var questions = await _service.GetAllQuestionsAsync();

        foreach (var q in questions)
        {
            q.Id.Should().BeGreaterThan(0);
            q.Title.Should().NotBeNullOrEmpty();
            q.Description.Should().NotBeNullOrEmpty();
            q.Category.Should().NotBeNullOrEmpty();
            q.ExpectedAnswer.Should().NotBeNullOrEmpty();
        }
    }

    [Fact]
    public async Task GetAllQuestionsAsync_CategoryFilterCaseInsensitive()
    {
        var lower = await _service.GetAllQuestionsAsync(category: "system design");
        var upper = await _service.GetAllQuestionsAsync(category: "SYSTEM DESIGN");
        var mixed = await _service.GetAllQuestionsAsync(category: "System Design");

        lower.Count().Should().Be(mixed.Count());
        upper.Count().Should().Be(mixed.Count());
    }

    [Fact]
    public async Task GetAllQuestionsAsync_CombinesFilters()
    {
        var filtered = await _service.GetAllQuestionsAsync(
            category: "System Design",
            difficulty: DifficultyLevel.Staff);

        filtered.Should().OnlyContain(q =>
            q.Category.Equals("System Design", StringComparison.OrdinalIgnoreCase) &&
            q.Difficulty == DifficultyLevel.Staff);
    }
}
