using MediatR;
using Microsoft.AspNetCore.Mvc;
using StaffEngineer.Api.CQRS.Queries;
using StaffEngineer.Api.Models;
using StaffEngineer.Api.Services;

namespace StaffEngineer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class InterviewController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IInterviewService _interviewService;
    private readonly ILogger<InterviewController> _logger;

    public InterviewController(IMediator mediator, IInterviewService interviewService, ILogger<InterviewController> logger)
    {
        _mediator = mediator;
        _interviewService = interviewService;
        _logger = logger;
    }

    /// <summary>Gets all interview questions, optionally filtered by category and difficulty</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<InterviewQuestion>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetQuestions([FromQuery] string? category, [FromQuery] DifficultyLevel? difficulty)
    {
        var questions = await _mediator.Send(new GetQuestionsQuery(category, difficulty));
        return Ok(ApiResponse<IEnumerable<InterviewQuestion>>.Ok(questions));
    }

    /// <summary>Gets a specific interview question by ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<InterviewQuestion>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuestion(int id)
    {
        var question = await _mediator.Send(new GetQuestionByIdQuery(id));
        if (question == null) return NotFound(ApiResponse<InterviewQuestion>.Fail($"Question {id} not found"));
        return Ok(ApiResponse<InterviewQuestion>.Ok(question));
    }

    /// <summary>Gets all available categories</summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _interviewService.GetCategoriesAsync();
        return Ok(ApiResponse<IEnumerable<string>>.Ok(categories));
    }
}
