using Microsoft.AspNetCore.Mvc;
using StaffEngineer.Api.Models;
using StaffEngineer.Api.Services;

namespace StaffEngineer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;
    private readonly IInterviewService _interviewService;
    private readonly ILogger<AiController> _logger;

    public AiController(IAiService aiService, IInterviewService interviewService, ILogger<AiController> logger)
    {
        _aiService = aiService;
        _interviewService = interviewService;
        _logger = logger;
    }

    /// <summary>Evaluates a candidate's answer to an interview question using AI</summary>
    [HttpPost("evaluate")]
    [ProducesResponseType(typeof(ApiResponse<EvaluationResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<EvaluationResult>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EvaluateAnswer([FromBody] EvaluationRequest request)
    {
        var question = await _interviewService.GetQuestionByIdAsync(request.QuestionId);
        if (question == null)
            return NotFound(ApiResponse<EvaluationResult>.Fail($"Question {request.QuestionId} not found"));

        var result = await _aiService.EvaluateAnswerAsync(request, question);
        return Ok(ApiResponse<EvaluationResult>.Ok(result));
    }

    /// <summary>Gets an AI-generated hint for a specific question</summary>
    [HttpGet("hint/{questionId:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHint(int questionId)
    {
        var question = await _interviewService.GetQuestionByIdAsync(questionId);
        if (question == null)
            return NotFound(ApiResponse<string>.Fail($"Question {questionId} not found"));

        var hint = await _aiService.GenerateHintAsync(questionId);
        return Ok(ApiResponse<string>.Ok(hint));
    }

    /// <summary>Returns the availability status of the AI service</summary>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult GetStatus()
    {
        var status = new
        {
            Available = _aiService.IsAvailable,
            Message = _aiService.IsAvailable
                ? "Azure OpenAI is configured and available"
                : "Azure OpenAI is not configured. Set AzureOpenAI:Endpoint and AzureOpenAI:ApiKey in configuration."
        };
        return Ok(ApiResponse<object>.Ok(status));
    }
}
