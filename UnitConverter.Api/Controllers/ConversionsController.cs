using Microsoft.AspNetCore.Mvc;
using UnitConverter.Api.Models;
using UnitConverter.Api.Services;

namespace UnitConverter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly ILogger<ConversionsController> _logger;

    public ConversionsController(
        IConversionService conversionService,
        ILogger<ConversionsController> logger)
    {
        _conversionService = conversionService;
        _logger = logger;
    }

    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/conversions
    ///     {
    ///         "value": 100,
    ///         "fromUnit": "celsius",
    ///         "toUnit": "fahrenheit"
    ///     }
    ///
    /// </remarks>
    /// <response code="200">Conversion was successful.</response>
    /// <response code="400">Invalid input or incompatible units.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        try
        {
            var result = _conversionService.Convert(
                request.Value,
                request.FromUnit,
                request.ToUnit);

            _logger.LogInformation(
                "Converted {Value} {From} → {To} = {Result}",
                request.Value, request.FromUnit, request.ToUnit, result.ConvertedValue);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title  = "Invalid conversion request",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Lists all available units, optionally filtered by category.
    /// </summary>
    /// <param name="category">Optional category filter (e.g. Length, Temperature, Weight).</param>
    /// <response code="200">Returns the list of units.</response>
    /// <response code="400">Unknown category supplied.</response>
    [HttpGet("units")]
    [ProducesResponseType(typeof(IEnumerable<UnitInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult GetUnits([FromQuery] string? category = null)
    {
        try
        {
            var units = _conversionService.GetUnits(category);
            return Ok(units);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title  = "Invalid category",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Lists all supported conversion categories.
    /// </summary>
    /// <response code="200">Returns the list of category names.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public IActionResult GetCategories()
    {
        return Ok(_conversionService.GetCategories());
    }
}
