using UnitConverter.Api.Models;

namespace UnitConverter.Api.Services;

public interface IConversionService
{
    /// <summary>
    /// Converts <paramref name="value"/> from <paramref name="fromUnitId"/>
    /// to <paramref name="toUnitId"/>.
    /// </summary>
    /// <returns>A <see cref="ConversionResponse"/> on success.</returns>
    /// <exception cref="ArgumentException">Thrown when a unit id is unknown or the units belong to different categories.</exception>
    ConversionResponse Convert(double value, string fromUnitId, string toUnitId);

    /// <summary>Returns all units, optionally filtered by category name.</summary>
    IEnumerable<UnitInfo> GetUnits(string? category = null);

    /// <summary>Returns all distinct category names.</summary>
    IEnumerable<string> GetCategories();
}
