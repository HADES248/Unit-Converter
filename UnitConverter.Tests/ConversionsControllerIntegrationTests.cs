using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConverter.Api.Models;

namespace UnitConverter.Tests;

/// <summary>
/// Spins up the full ASP.NET Core pipeline in memory and tests the HTTP layer.
/// </summary>
public class ConversionsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    // ------------------------------------------------------------------
    // POST /api/conversions
    // ------------------------------------------------------------------

    [Fact]
    public async Task Post_ValidRequest_Returns200WithResult()
    {
        var request = new ConversionRequest
        {
            Value    = 100,
            FromUnit = "celsius",
            ToUnit   = "fahrenheit"
        };

        var response = await _client.PostAsJsonAsync("/api/conversions", request);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<ConversionResponse>();
        body.Should().NotBeNull();
        body!.ConvertedValue.Should().BeApproximately(212.0, precision: 0.01);
        body.Category.Should().Be("Temperature");
    }

    [Fact]
    public async Task Post_UnknownUnit_Returns400()
    {
        var request = new ConversionRequest
        {
            Value    = 1,
            FromUnit = "meter",
            ToUnit   = "not_a_unit"
        };

        var response = await _client.PostAsJsonAsync("/api/conversions", request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_IncompatibleUnits_Returns400()
    {
        var request = new ConversionRequest
        {
            Value    = 1,
            FromUnit = "meter",
            ToUnit   = "kilogram"
        };

        var response = await _client.PostAsJsonAsync("/api/conversions", request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ------------------------------------------------------------------
    // GET /api/conversions/units
    // ------------------------------------------------------------------

    [Fact]
    public async Task GetUnits_NoFilter_Returns200WithItems()
    {
        var response = await _client.GetAsync("/api/conversions/units");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var units = await response.Content.ReadFromJsonAsync<List<UnitInfo>>();
        units.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetUnits_WithCategoryFilter_ReturnsOnlyThatCategory()
    {
        var response = await _client.GetAsync("/api/conversions/units?category=Weight");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var units = await response.Content.ReadFromJsonAsync<List<UnitInfo>>();
        units.Should().NotBeNullOrEmpty();
        units!.Should().AllSatisfy(u => u.Category.Should().Be("Weight"));
    }

    [Fact]
    public async Task GetUnits_InvalidCategory_Returns400()
    {
        var response = await _client.GetAsync("/api/conversions/units?category=Flubberworms");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ------------------------------------------------------------------
    // GET /api/conversions/categories
    // ------------------------------------------------------------------

    [Fact]
    public async Task GetCategories_Returns200WithExpectedItems()
    {
        var response = await _client.GetAsync("/api/conversions/categories");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var categories = await response.Content.ReadFromJsonAsync<List<string>>();
        categories.Should().Contain("Length");
        categories.Should().Contain("Temperature");
        categories.Should().Contain("Weight");
    }
}
