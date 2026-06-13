using System.ComponentModel.DataAnnotations;

namespace UnitConverter.Api.Models;

/// <summary>Request payload for a conversion.</summary>
public class ConversionRequest
{
    /// <summary>The value to convert.</summary>
    [Required]
    public double Value { get; init; }

    /// <summary>The source unit id, e.g. "meter".</summary>
    [Required]
    [StringLength(50)]
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>The target unit id, e.g. "foot".</summary>
    [Required]
    [StringLength(50)]
    public string ToUnit { get; init; } = string.Empty;
}

/// <summary>Successful conversion result.</summary>
public class ConversionResponse
{
    public double InputValue { get; init; }
    public string FromUnit { get; init; } = string.Empty;
    public string FromUnitSymbol { get; init; } = string.Empty;
    public double ConvertedValue { get; init; }
    public string ToUnit { get; init; } = string.Empty;
    public string ToUnitSymbol { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
}

/// <summary>Metadata returned when listing available units.</summary>
public class UnitInfo
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Symbol { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
}
