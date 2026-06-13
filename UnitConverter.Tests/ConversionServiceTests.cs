using FluentAssertions;
using UnitConverter.Api.Services;

namespace UnitConverter.Tests;

public class ConversionServiceTests
{
    private readonly ConversionService _sut = new();

    // ------------------------------------------------------------------
    // Length
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(1.0, "meter", "foot",       3.28084)]
    [InlineData(1.0, "kilometer", "meter",  1000.0)]
    [InlineData(1.0, "mile", "kilometer",   1.609344)]
    [InlineData(1.0, "inch", "centimeter",  2.54)]
    public void Convert_Length_ReturnsCorrectValue(
        double input, string from, string to, double expected)
    {
        var result = _sut.Convert(input, from, to);
        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.001);
    }

    // ------------------------------------------------------------------
    // Temperature (non-linear conversions)
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(0.0,   "celsius",    "fahrenheit", 32.0)]
    [InlineData(100.0, "celsius",    "fahrenheit", 212.0)]
    [InlineData(0.0,   "celsius",    "kelvin",     273.15)]
    [InlineData(32.0,  "fahrenheit", "celsius",    0.0)]
    [InlineData(212.0, "fahrenheit", "celsius",    100.0)]
    [InlineData(300.0, "kelvin",     "celsius",    26.85)]
    public void Convert_Temperature_ReturnsCorrectValue(
        double input, string from, string to, double expected)
    {
        var result = _sut.Convert(input, from, to);
        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.01);
    }

    // ------------------------------------------------------------------
    // Weight
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(1.0,  "kilogram", "pound",     2.20462)]
    [InlineData(1.0,  "pound",    "kilogram",  0.453592)]
    [InlineData(1.0,  "kilogram", "gram",      1000.0)]
    [InlineData(1.0,  "metric_ton", "kilogram", 1000.0)]
    public void Convert_Weight_ReturnsCorrectValue(
        double input, string from, string to, double expected)
    {
        var result = _sut.Convert(input, from, to);
        result.ConvertedValue.Should().BeApproximately(expected, precision: 0.001);
    }

    // ------------------------------------------------------------------
    // Identity conversions (same unit)
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(42.0, "meter",      "meter")]
    [InlineData(42.0, "celsius",    "celsius")]
    [InlineData(42.0, "kilogram",   "kilogram")]
    public void Convert_SameUnit_ReturnsOriginalValue(
        double value, string from, string to)
    {
        var result = _sut.Convert(value, from, to);
        result.ConvertedValue.Should().BeApproximately(value, precision: 1e-9);
    }

    // ------------------------------------------------------------------
    // Negative values
    // ------------------------------------------------------------------

    [Fact]
    public void Convert_NegativeCelsius_ReturnsCorrectFahrenheit()
    {
        var result = _sut.Convert(-40, "celsius", "fahrenheit");
        result.ConvertedValue.Should().BeApproximately(-40, precision: 0.001);
    }

    // ------------------------------------------------------------------
    // Error cases
    // ------------------------------------------------------------------

    [Fact]
    public void Convert_UnknownFromUnit_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(1.0, "parsec", "meter");
        act.Should().Throw<ArgumentException>().WithMessage("*parsec*");
    }

    [Fact]
    public void Convert_UnknownToUnit_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(1.0, "meter", "lightyear_typo");
        act.Should().Throw<ArgumentException>().WithMessage("*lightyear_typo*");
    }

    [Fact]
    public void Convert_IncompatibleCategories_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(1.0, "meter", "kilogram");
        act.Should().Throw<ArgumentException>()
            .WithMessage("*different categories*");
    }

    // ------------------------------------------------------------------
    // GetUnits / GetCategories
    // ------------------------------------------------------------------

    [Fact]
    public void GetUnits_NoFilter_ReturnsAllUnits()
    {
        var units = _sut.GetUnits();
        units.Should().NotBeEmpty();
    }

    [Fact]
    public void GetUnits_ByCategory_ReturnsOnlyThatCategory()
    {
        var units = _sut.GetUnits("Length").ToList();
        units.Should().NotBeEmpty();
        units.Should().AllSatisfy(u => u.Category.Should().Be("Length"));
    }

    [Fact]
    public void GetUnits_UnknownCategory_ThrowsArgumentException()
    {
        var act = () => _sut.GetUnits("Velocity").ToList();
        act.Should().Throw<ArgumentException>().WithMessage("*Velocity*");
    }

    [Fact]
    public void GetCategories_ReturnsExpectedCategories()
    {
        var cats = _sut.GetCategories().ToList();
        cats.Should().Contain("Length");
        cats.Should().Contain("Temperature");
        cats.Should().Contain("Weight");
    }
}
