using UnitConverter.Api.Models;

namespace UnitConverter.Api.Data;

/// <summary>
/// Static registry of all supported units.
///
/// Design note: units are stored as a flat dictionary keyed by unit-id.
/// Each unit is defined relative to the SI base unit for its category via
/// a linear factor + offset, or custom lambda formulas for non-linear cases
/// (e.g. Fahrenheit).
///
/// SI base units used per category:
///   Length      → meter (m)
///   Temperature → kelvin (K)
///   Weight/Mass → kilogram (kg)
///   Area        → square meter (m²)
///   Volume      → cubic meter (m³)
///   Speed       → meter per second (m/s)
///   Pressure    → pascal (Pa)
///   Energy      → joule (J)
/// </summary>
public static class UnitRegistry
{
    private static readonly Dictionary<string, UnitDefinition> _units =
        new(StringComparer.OrdinalIgnoreCase);

    static UnitRegistry()
    {
        RegisterAll();
    }

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    public static bool TryGet(string id, out UnitDefinition unit)
        => _units.TryGetValue(id, out unit!);

    public static IEnumerable<UnitDefinition> All() => _units.Values;

    public static IEnumerable<UnitDefinition> ByCategory(UnitCategory category)
        => _units.Values.Where(u => u.Category == category);

    // ------------------------------------------------------------------
    // Registration helpers
    // ------------------------------------------------------------------

    private static void Add(UnitDefinition unit) => _units[unit.Id] = unit;

    private static void RegisterAll()
    {
        RegisterLength();
        RegisterTemperature();
        RegisterWeight();
        RegisterArea();
        RegisterVolume();
        RegisterSpeed();
        RegisterPressure();
        RegisterEnergy();
    }

    // ------------------------------------------------------------------
    // LENGTH  (SI base: meter)
    // ------------------------------------------------------------------
    private static void RegisterLength()
    {
        Add(new() { Id = "meter",      Name = "Meter",       Symbol = "m",   Category = UnitCategory.Length, Factor = 1.0 });
        Add(new() { Id = "kilometer",  Name = "Kilometer",   Symbol = "km",  Category = UnitCategory.Length, Factor = 1_000.0 });
        Add(new() { Id = "centimeter", Name = "Centimeter",  Symbol = "cm",  Category = UnitCategory.Length, Factor = 0.01 });
        Add(new() { Id = "millimeter", Name = "Millimeter",  Symbol = "mm",  Category = UnitCategory.Length, Factor = 0.001 });
        Add(new() { Id = "micrometer", Name = "Micrometer",  Symbol = "µm",  Category = UnitCategory.Length, Factor = 1e-6 });
        Add(new() { Id = "nanometer",  Name = "Nanometer",   Symbol = "nm",  Category = UnitCategory.Length, Factor = 1e-9 });
        Add(new() { Id = "foot",       Name = "Foot",        Symbol = "ft",  Category = UnitCategory.Length, Factor = 0.3048 });
        Add(new() { Id = "inch",       Name = "Inch",        Symbol = "in",  Category = UnitCategory.Length, Factor = 0.0254 });
        Add(new() { Id = "yard",       Name = "Yard",        Symbol = "yd",  Category = UnitCategory.Length, Factor = 0.9144 });
        Add(new() { Id = "mile",       Name = "Mile",        Symbol = "mi",  Category = UnitCategory.Length, Factor = 1_609.344 });
        Add(new() { Id = "nautical_mile", Name = "Nautical Mile", Symbol = "nmi", Category = UnitCategory.Length, Factor = 1_852.0 });
        Add(new() { Id = "light_year", Name = "Light Year",  Symbol = "ly",  Category = UnitCategory.Length, Factor = 9.461e15 });
    }

    // ------------------------------------------------------------------
    // TEMPERATURE  (SI base: kelvin)
    // Non-linear → custom formulas required for Fahrenheit & Rankine.
    // ------------------------------------------------------------------
    private static void RegisterTemperature()
    {
        Add(new()
        {
            Id = "kelvin", Name = "Kelvin", Symbol = "K", Category = UnitCategory.Temperature,
            ToSiFormula   = v => v,
            FromSiFormula = v => v
        });
        Add(new()
        {
            Id = "celsius", Name = "Celsius", Symbol = "°C", Category = UnitCategory.Temperature,
            ToSiFormula   = v => v + 273.15,
            FromSiFormula = v => v - 273.15
        });
        Add(new()
        {
            Id = "fahrenheit", Name = "Fahrenheit", Symbol = "°F", Category = UnitCategory.Temperature,
            ToSiFormula   = v => (v + 459.67) * (5.0 / 9.0),
            FromSiFormula = v => v * (9.0 / 5.0) - 459.67
        });
        Add(new()
        {
            Id = "rankine", Name = "Rankine", Symbol = "°R", Category = UnitCategory.Temperature,
            ToSiFormula   = v => v * (5.0 / 9.0),
            FromSiFormula = v => v * (9.0 / 5.0)
        });
    }

    // ------------------------------------------------------------------
    // WEIGHT / MASS  (SI base: kilogram)
    // ------------------------------------------------------------------
    private static void RegisterWeight()
    {
        Add(new() { Id = "kilogram",     Name = "Kilogram",      Symbol = "kg",   Category = UnitCategory.Weight, Factor = 1.0 });
        Add(new() { Id = "gram",         Name = "Gram",          Symbol = "g",    Category = UnitCategory.Weight, Factor = 0.001 });
        Add(new() { Id = "milligram",    Name = "Milligram",     Symbol = "mg",   Category = UnitCategory.Weight, Factor = 1e-6 });
        Add(new() { Id = "metric_ton",   Name = "Metric Ton",    Symbol = "t",    Category = UnitCategory.Weight, Factor = 1_000.0 });
        Add(new() { Id = "pound",        Name = "Pound",         Symbol = "lb",   Category = UnitCategory.Weight, Factor = 0.453592 });
        Add(new() { Id = "ounce",        Name = "Ounce",         Symbol = "oz",   Category = UnitCategory.Weight, Factor = 0.0283495 });
        Add(new() { Id = "stone",        Name = "Stone",         Symbol = "st",   Category = UnitCategory.Weight, Factor = 6.35029 });
        Add(new() { Id = "short_ton",    Name = "Short Ton (US)",Symbol = "ton",  Category = UnitCategory.Weight, Factor = 907.185 });
        Add(new() { Id = "long_ton",     Name = "Long Ton (UK)", Symbol = "LT",   Category = UnitCategory.Weight, Factor = 1_016.05 });
    }

    // ------------------------------------------------------------------
    // AREA  (SI base: square meter)
    // ------------------------------------------------------------------
    private static void RegisterArea()
    {
        Add(new() { Id = "sq_meter",     Name = "Square Meter",      Symbol = "m²",   Category = UnitCategory.Area, Factor = 1.0 });
        Add(new() { Id = "sq_kilometer", Name = "Square Kilometer",  Symbol = "km²",  Category = UnitCategory.Area, Factor = 1e6 });
        Add(new() { Id = "sq_centimeter",Name = "Square Centimeter", Symbol = "cm²",  Category = UnitCategory.Area, Factor = 1e-4 });
        Add(new() { Id = "sq_foot",      Name = "Square Foot",       Symbol = "ft²",  Category = UnitCategory.Area, Factor = 0.092903 });
        Add(new() { Id = "sq_inch",      Name = "Square Inch",       Symbol = "in²",  Category = UnitCategory.Area, Factor = 6.4516e-4 });
        Add(new() { Id = "sq_yard",      Name = "Square Yard",       Symbol = "yd²",  Category = UnitCategory.Area, Factor = 0.836127 });
        Add(new() { Id = "sq_mile",      Name = "Square Mile",       Symbol = "mi²",  Category = UnitCategory.Area, Factor = 2.59e6 });
        Add(new() { Id = "acre",         Name = "Acre",              Symbol = "ac",   Category = UnitCategory.Area, Factor = 4_046.86 });
        Add(new() { Id = "hectare",      Name = "Hectare",           Symbol = "ha",   Category = UnitCategory.Area, Factor = 10_000.0 });
    }

    // ------------------------------------------------------------------
    // VOLUME  (SI base: cubic meter)
    // ------------------------------------------------------------------
    private static void RegisterVolume()
    {
        Add(new() { Id = "cubic_meter",  Name = "Cubic Meter",  Symbol = "m³",  Category = UnitCategory.Volume, Factor = 1.0 });
        Add(new() { Id = "liter",        Name = "Liter",        Symbol = "L",   Category = UnitCategory.Volume, Factor = 0.001 });
        Add(new() { Id = "milliliter",   Name = "Milliliter",   Symbol = "mL",  Category = UnitCategory.Volume, Factor = 1e-6 });
        Add(new() { Id = "gallon_us",    Name = "US Gallon",    Symbol = "gal", Category = UnitCategory.Volume, Factor = 0.00378541 });
        Add(new() { Id = "gallon_uk",    Name = "UK Gallon",    Symbol = "imp gal", Category = UnitCategory.Volume, Factor = 0.00454609 });
        Add(new() { Id = "quart",        Name = "Quart (US)",   Symbol = "qt",  Category = UnitCategory.Volume, Factor = 9.46353e-4 });
        Add(new() { Id = "pint",         Name = "Pint (US)",    Symbol = "pt",  Category = UnitCategory.Volume, Factor = 4.73176e-4 });
        Add(new() { Id = "cup",          Name = "Cup (US)",     Symbol = "cup", Category = UnitCategory.Volume, Factor = 2.36588e-4 });
        Add(new() { Id = "fluid_ounce",  Name = "Fluid Ounce (US)", Symbol = "fl oz", Category = UnitCategory.Volume, Factor = 2.95735e-5 });
        Add(new() { Id = "tablespoon",   Name = "Tablespoon",   Symbol = "tbsp",Category = UnitCategory.Volume, Factor = 1.47868e-5 });
        Add(new() { Id = "cubic_foot",   Name = "Cubic Foot",   Symbol = "ft³", Category = UnitCategory.Volume, Factor = 0.0283168 });
        Add(new() { Id = "cubic_inch",   Name = "Cubic Inch",   Symbol = "in³", Category = UnitCategory.Volume, Factor = 1.6387e-5 });
    }

    // ------------------------------------------------------------------
    // SPEED  (SI base: meter per second)
    // ------------------------------------------------------------------
    private static void RegisterSpeed()
    {
        Add(new() { Id = "mps",  Name = "Meters per Second",    Symbol = "m/s",  Category = UnitCategory.Speed, Factor = 1.0 });
        Add(new() { Id = "kph",  Name = "Kilometers per Hour",  Symbol = "km/h", Category = UnitCategory.Speed, Factor = 1.0 / 3.6 });
        Add(new() { Id = "mph",  Name = "Miles per Hour",       Symbol = "mph",  Category = UnitCategory.Speed, Factor = 0.44704 });
        Add(new() { Id = "knot", Name = "Knot",                 Symbol = "kn",   Category = UnitCategory.Speed, Factor = 0.514444 });
        Add(new() { Id = "fps",  Name = "Feet per Second",      Symbol = "ft/s", Category = UnitCategory.Speed, Factor = 0.3048 });
        Add(new() { Id = "mach", Name = "Mach (at sea level)",  Symbol = "Ma",   Category = UnitCategory.Speed, Factor = 340.29 });
    }

    // ------------------------------------------------------------------
    // PRESSURE  (SI base: pascal)
    // ------------------------------------------------------------------
    private static void RegisterPressure()
    {
        Add(new() { Id = "pascal",  Name = "Pascal",          Symbol = "Pa",   Category = UnitCategory.Pressure, Factor = 1.0 });
        Add(new() { Id = "kilopascal", Name = "Kilopascal",   Symbol = "kPa",  Category = UnitCategory.Pressure, Factor = 1_000.0 });
        Add(new() { Id = "megapascal", Name = "Megapascal",   Symbol = "MPa",  Category = UnitCategory.Pressure, Factor = 1e6 });
        Add(new() { Id = "bar",     Name = "Bar",             Symbol = "bar",  Category = UnitCategory.Pressure, Factor = 100_000.0 });
        Add(new() { Id = "atm",     Name = "Atmosphere",      Symbol = "atm",  Category = UnitCategory.Pressure, Factor = 101_325.0 });
        Add(new() { Id = "psi",     Name = "Pound per Sq In", Symbol = "psi",  Category = UnitCategory.Pressure, Factor = 6_894.76 });
        Add(new() { Id = "mmhg",    Name = "Millimeters of Mercury", Symbol = "mmHg", Category = UnitCategory.Pressure, Factor = 133.322 });
        Add(new() { Id = "torr",    Name = "Torr",            Symbol = "Torr", Category = UnitCategory.Pressure, Factor = 133.322 });
    }

    // ------------------------------------------------------------------
    // ENERGY  (SI base: joule)
    // ------------------------------------------------------------------
    private static void RegisterEnergy()
    {
        Add(new() { Id = "joule",     Name = "Joule",              Symbol = "J",    Category = UnitCategory.Energy, Factor = 1.0 });
        Add(new() { Id = "kilojoule", Name = "Kilojoule",          Symbol = "kJ",   Category = UnitCategory.Energy, Factor = 1_000.0 });
        Add(new() { Id = "calorie",   Name = "Calorie (small)",    Symbol = "cal",  Category = UnitCategory.Energy, Factor = 4.184 });
        Add(new() { Id = "kilocalorie", Name = "Kilocalorie",      Symbol = "kcal", Category = UnitCategory.Energy, Factor = 4_184.0 });
        Add(new() { Id = "watt_hour", Name = "Watt-hour",          Symbol = "Wh",   Category = UnitCategory.Energy, Factor = 3_600.0 });
        Add(new() { Id = "kwh",       Name = "Kilowatt-hour",      Symbol = "kWh",  Category = UnitCategory.Energy, Factor = 3_600_000.0 });
        Add(new() { Id = "btu",       Name = "British Thermal Unit",Symbol = "BTU", Category = UnitCategory.Energy, Factor = 1_055.06 });
        Add(new() { Id = "electronvolt", Name = "Electronvolt",    Symbol = "eV",   Category = UnitCategory.Energy, Factor = 1.60218e-19 });
        Add(new() { Id = "foot_pound",  Name = "Foot-pound",       Symbol = "ft·lbf", Category = UnitCategory.Energy, Factor = 1.35582 });
    }
}
