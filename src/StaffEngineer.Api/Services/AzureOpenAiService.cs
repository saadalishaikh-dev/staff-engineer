using Azure;
using Azure.AI.OpenAI;
using StaffEngineer.Api.Models;
using System.Text.Json;

namespace StaffEngineer.Api.Services;

public class AzureOpenAiService : IAiService
{
    private readonly OpenAIClient? _client;
    private readonly string _deploymentName;
    private readonly ILogger<AzureOpenAiService> _logger;
    private readonly IInterviewService _interviewService;

    public bool IsAvailable => _client != null;

    public AzureOpenAiService(IConfiguration configuration, ILogger<AzureOpenAiService> logger, IInterviewService interviewService)
    {
        _logger = logger;
        _interviewService = interviewService;
        _deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-4";

        var endpoint = configuration["AzureOpenAI:Endpoint"];
        var apiKey = configuration["AzureOpenAI:ApiKey"];

        if (!string.IsNullOrEmpty(endpoint) && !string.IsNullOrEmpty(apiKey))
        {
            _client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
        }
        else
        {
            _logger.LogWarning("Azure OpenAI is not configured. AI features will be unavailable.");
        }
    }

    public async Task<EvaluationResult> EvaluateAnswerAsync(EvaluationRequest request, InterviewQuestion question)
    {
        if (_client == null)
        {
            return new EvaluationResult
            {
                QuestionId = request.QuestionId,
                CandidateAnswer = request.CandidateAnswer,
                Score = 0,
                Feedback = "AI evaluation is not available. Please configure Azure OpenAI credentials.",
            };
        }

        var prompt = $"You are a senior technical interviewer evaluating a candidate's response to a staff engineer interview question.\n\n" +
            $"Question: {question.Title}\n" +
            $"Description: {question.Description}\n" +
            $"Expected Answer Key Points: {question.ExpectedAnswer}\n\n" +
            $"Candidate's Answer: {request.CandidateAnswer}\n\n" +
            "Evaluate the answer on a scale of 0-10. Respond with JSON in this exact format:\n" +
            "{ \"score\": <number 0-10>, \"feedback\": \"<overall feedback>\", \"strengths\": [\"<strength1>\"], \"areasForImprovement\": [\"<area1>\"] }";

        try
        {
            var chatCompletionsOptions = new ChatCompletionsOptions
            {
                DeploymentName = _deploymentName,
                Messages =
                {
                    new ChatRequestSystemMessage("You are an expert technical interviewer for staff-level engineering roles."),
                    new ChatRequestUserMessage(prompt)
                },
                Temperature = 0.3f,
                MaxTokens = 800
            };

            var response = await _client.GetChatCompletionsAsync(chatCompletionsOptions);
            var content = response.Value.Choices[0].Message.Content;

            var evaluation = JsonSerializer.Deserialize<JsonElement>(content);
            return new EvaluationResult
            {
                QuestionId = request.QuestionId,
                CandidateAnswer = request.CandidateAnswer,
                Score = evaluation.GetProperty("score").GetDouble(),
                Feedback = evaluation.GetProperty("feedback").GetString() ?? string.Empty,
                Strengths = evaluation.GetProperty("strengths").EnumerateArray()
                    .Select(e => e.GetString() ?? string.Empty).ToList(),
                AreasForImprovement = evaluation.GetProperty("areasForImprovement").EnumerateArray()
                    .Select(e => e.GetString() ?? string.Empty).ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating answer with Azure OpenAI");
            return new EvaluationResult
            {
                QuestionId = request.QuestionId,
                CandidateAnswer = request.CandidateAnswer,
                Score = -1,
                Feedback = "Error evaluating answer. Please try again."
            };
        }
    }

    public async Task<string> GenerateHintAsync(int questionId)
    {
        var question = await _interviewService.GetQuestionByIdAsync(questionId);
        if (question == null) return "Question not found.";

        if (_client == null) return "AI hints are not available. Please configure Azure OpenAI credentials.";

        try
        {
            var chatCompletionsOptions = new ChatCompletionsOptions
            {
                DeploymentName = _deploymentName,
                Messages =
                {
                    new ChatRequestSystemMessage("You are a helpful technical interview coach."),
                    new ChatRequestUserMessage($"Give a helpful hint (without giving away the full answer) for this staff engineer interview question: {question.Title}\n\nDescription: {question.Description}")
                },
                Temperature = 0.7f,
                MaxTokens = 300
            };

            var response = await _client.GetChatCompletionsAsync(chatCompletionsOptions);
            return response.Value.Choices[0].Message.Content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating hint with Azure OpenAI");
            return "Unable to generate hint at this time.";
        }
    }
}
