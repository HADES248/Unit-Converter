namespace UnitConverter.Api.Models;

/// <summary>
/// Describes a single unit of measurement.
/// </summary>
public class UnitDefinition
{
    /// <summary>Unique identifier, e.g. "meter", "celsius".</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Human-readable display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Common symbol/abbreviation, e.g. "m", "°C".</summary>
    public string Symbol { get; init; } = string.Empty;

    /// <summary>The category this unit belongs to.</summary>
    public UnitCategory Category { get; init; }

    // ---------------------------------------------------------------
    // Linear conversion  =>  SI value = (input * Factor) + Offset
    // ---------------------------------------------------------------

    /// <summary>
    /// Multiplication factor relative to the SI base unit for this category.
    /// For non-linear units (e.g. temperature) set to 1 and rely on
    /// <see cref="ToSiFormula"/> / <see cref="FromSiFormula"/>.
    /// </summary>
    public double Factor { get; init; } = 1.0;

    /// <summary>Additive offset after the factor is applied (e.g. Celsius → Kelvin = +273.15).</summary>
    public double Offset { get; init; } = 0.0;

    // ---------------------------------------------------------------
    // Optional custom formulas for non-linear conversions
    // ---------------------------------------------------------------

    /// <summary>
    /// Optional lambda: converts a value of this unit to the SI base unit.
    /// When null the linear formula is used.
    /// </summary>
    public Func<double, double>? ToSiFormula { get; init; }

    /// <summary>
    /// Optional lambda: converts an SI base-unit value back to this unit.
    /// When null the linear formula is inverted automatically.
    /// </summary>
    public Func<double, double>? FromSiFormula { get; init; }
}
