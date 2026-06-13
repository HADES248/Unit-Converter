using UnitConverter.Api.Data;
using UnitConverter.Api.Models;

namespace UnitConverter.Api.Services;

/// <summary>
/// Converts values between units by routing through the SI base unit of each
/// category (a "hub-and-spoke" model).
///
/// Algorithm:
///   1. Convert input value → SI base unit using the source unit's formula.
///   2. Convert SI base value → target unit using the target unit's inverse formula.
///
/// This means we only ever need N formulas to support N*(N-1) conversion pairs.
/// </summary>
public sealed class ConversionService : IConversionService
{
    public ConversionResponse Convert(double value, string fromUnitId, string toUnitId)
    {
        if (!UnitRegistry.TryGet(fromUnitId, out var fromUnit))
            throw new ArgumentException($"Unknown unit: '{fromUnitId}'.", nameof(fromUnitId));

        if (!UnitRegistry.TryGet(toUnitId, out var toUnit))
            throw new ArgumentException($"Unknown unit: '{toUnitId}'.", nameof(toUnitId));

        if (fromUnit.Category != toUnit.Category)
            throw new ArgumentException(
                $"Cannot convert between different categories: " +
                $"'{fromUnit.Category}' and '{toUnit.Category}'.");

        var siValue      = ToSi(value, fromUnit);
        var convertedValue = FromSi(siValue, toUnit);

        return new ConversionResponse
        {
            InputValue      = value,
            FromUnit        = fromUnit.Name,
            FromUnitSymbol  = fromUnit.Symbol,
            ConvertedValue  = convertedValue,
            ToUnit          = toUnit.Name,
            ToUnitSymbol    = toUnit.Symbol,
            Category        = fromUnit.Category.ToString()
        };
    }

    public IEnumerable<UnitInfo> GetUnits(string? category = null)
    {
        var all = UnitRegistry.All();

        if (!string.IsNullOrWhiteSpace(category))
        {
            if (!Enum.TryParse<UnitCategory>(category, ignoreCase: true, out var cat))
                throw new ArgumentException($"Unknown category: '{category}'.");

            all = all.Where(u => u.Category == cat);
        }

        return all
            .OrderBy(u => u.Category)
            .ThenBy(u => u.Name)
            .Select(u => new UnitInfo
            {
                Id       = u.Id,
                Name     = u.Name,
                Symbol   = u.Symbol,
                Category = u.Category.ToString()
            });
    }

    public IEnumerable<string> GetCategories()
        => Enum.GetNames<UnitCategory>().OrderBy(n => n);

    // ------------------------------------------------------------------
    // Private helpers
    // ------------------------------------------------------------------

    private static double ToSi(double value, UnitDefinition unit)
        => unit.ToSiFormula is not null
            ? unit.ToSiFormula(value)
            : value * unit.Factor + unit.Offset;

    private static double FromSi(double siValue, UnitDefinition unit)
        => unit.FromSiFormula is not null
            ? unit.FromSiFormula(siValue)
            : (siValue - unit.Offset) / unit.Factor;
}
