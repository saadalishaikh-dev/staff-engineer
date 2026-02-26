using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using StaffEngineer.Api.Models;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace StaffEngineer.Tests.Controllers;

public class InterviewControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public InterviewControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetQuestions_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/interview");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetQuestions_ReturnsApiResponse()
    {
        var response = await _client.GetFromJsonAsync<ApiResponse<IEnumerable<InterviewQuestion>>>("/api/interview");
        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().NotBeNull();
        response.Data!.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetQuestions_FiltersByCategory()
    {
        var response = await _client.GetFromJsonAsync<ApiResponse<IEnumerable<InterviewQuestion>>>(
            "/api/interview?category=System+Design");

        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data!.Should().OnlyContain(q =>
            q.Category.Equals("System Design", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetQuestion_ReturnsOk_ForValidId()
    {
        var response = await _client.GetAsync("/api/interview/1");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetQuestion_ReturnsNotFound_ForInvalidId()
    {
        var response = await _client.GetAsync("/api/interview/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetQuestion_ReturnsCorrectQuestion()
    {
        var response = await _client.GetFromJsonAsync<ApiResponse<InterviewQuestion>>("/api/interview/1");

        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data.Should().NotBeNull();
        response.Data!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetCategories_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/interview/categories");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetCategories_ReturnsDistinctCategories()
    {
        var response = await _client.GetFromJsonAsync<ApiResponse<IEnumerable<string>>>(
            "/api/interview/categories");

        response.Should().NotBeNull();
        response!.Success.Should().BeTrue();
        response.Data!.Should().NotBeEmpty();
        response.Data!.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task GetAiStatus_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/ai/status");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
