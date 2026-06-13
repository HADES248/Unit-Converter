# Unit Converter API

A RESTful Web API built with **ASP.NET Core 8** that converts numerical values between units of measurement across multiple categories.

## Features

- **8 categories** out of the box: Length, Temperature, Weight/Mass, Area, Volume, Speed, Pressure, Energy
- **70+ units** supported
- Interactive **Swagger UI** available at `http://localhost:5000` when running locally
- Proper error responses using RFC 7807 `ProblemDetails`
- Full unit-test and integration-test coverage

---

## Prerequisites

| Tool | Version | Download |
|------|---------|----------|
| .NET SDK | **8.0** or later | https://dotnet.microsoft.com/download |
| Git | any recent | https://git-scm.com |

Verify your installation:
```bash
dotnet --version   # should print 8.x.x
```

---

## Running Locally

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd UnitConverter
```

### 2. Start the API

```bash
cd UnitConverter.Api
dotnet run
```

The API starts on **http://localhost:5000** (HTTP) and **https://localhost:5001** (HTTPS).

Open your browser at **http://localhost:5000** to see the interactive Swagger UI.

### 3. Run the tests

```bash
# from the repository root
dotnet test
```

---

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/api/conversions` | Convert a value between two units |
| `GET` | `/api/conversions/units` | List all supported units (optional `?category=` filter) |
| `GET` | `/api/conversions/categories` | List all supported categories |

### Convert a value

```
POST /api/conversions
Content-Type: application/json

{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

**Response 200 OK**
```json
{
  "inputValue": 100,
  "fromUnit": "Celsius",
  "fromUnitSymbol": "°C",
  "convertedValue": 212.0,
  "toUnit": "Fahrenheit",
  "toUnitSymbol": "°F",
  "category": "Temperature"
}
```

**Response 400 Bad Request** (unknown unit or mismatched categories)
```json
{
  "title": "Invalid conversion request",
  "detail": "Cannot convert between different categories: 'Length' and 'Weight'.",
  "status": 400
}
```

### List units (all or by category)

```
GET /api/conversions/units
GET /api/conversions/units?category=Length
```

### List categories

```
GET /api/conversions/categories
```

---

## Supported Unit IDs

All request fields `fromUnit` / `toUnit` use the **id** strings below (case-insensitive).

### Length
`meter`, `kilometer`, `centimeter`, `millimeter`, `micrometer`, `nanometer`, `foot`, `inch`, `yard`, `mile`, `nautical_mile`, `light_year`

### Temperature
`celsius`, `fahrenheit`, `kelvin`, `rankine`

### Weight / Mass
`kilogram`, `gram`, `milligram`, `metric_ton`, `pound`, `ounce`, `stone`, `short_ton`, `long_ton`

### Area
`sq_meter`, `sq_kilometer`, `sq_centimeter`, `sq_foot`, `sq_inch`, `sq_yard`, `sq_mile`, `acre`, `hectare`

### Volume
`cubic_meter`, `liter`, `milliliter`, `gallon_us`, `gallon_uk`, `quart`, `pint`, `cup`, `fluid_ounce`, `tablespoon`, `cubic_foot`, `cubic_inch`

### Speed
`mps`, `kph`, `mph`, `knot`, `fps`, `mach`

### Pressure
`pascal`, `kilopascal`, `megapascal`, `bar`, `atm`, `psi`, `mmhg`, `torr`

### Energy
`joule`, `kilojoule`, `calorie`, `kilocalorie`, `watt_hour`, `kwh`, `btu`, `electronvolt`, `foot_pound`

---

## Project Structure

```
UnitConverter/
├── UnitConverter.sln
├── README.md
├── .gitignore
├── .editorconfig
│
├── UnitConverter.Api/               ← Web API project
│   ├── Controllers/
│   │   └── ConversionsController.cs ← HTTP endpoints
│   ├── Data/
│   │   └── UnitRegistry.cs          ← All unit definitions (hardcoded)
│   ├── Models/
│   │   ├── UnitCategory.cs          ← Category enum
│   │   ├── UnitDefinition.cs        ← Unit metadata + conversion formula
│   │   └── Dtos.cs                  ← Request / response DTOs
│   ├── Services/
│   │   ├── IConversionService.cs    ← Service interface
│   │   └── ConversionService.cs     ← Conversion logic
│   └── Program.cs                   ← App entry point + DI setup
│
└── UnitConverter.Tests/             ← xUnit test project
    ├── ConversionServiceTests.cs    ← Unit tests
    └── ConversionsControllerIntegrationTests.cs ← HTTP integration tests
```

---

## Design Decisions & Trade-offs

### Hub-and-spoke conversion model
Each unit stores a **factor + offset** (or a custom lambda) relative to the SI base unit of its category. Converting A → B always goes A → SI → B. This means we need *N* formulas instead of *N²*, making it trivial to add new units without touching any existing code.

### Static registry vs database
Units are hardcoded in `UnitRegistry.cs`. The `UnitDefinition` model and `UnitRegistry` are deliberately kept decoupled from the API layer so a future version can swap the hardcoded dictionary for an EF Core DbContext or any other store without changing the service or controller.

### Hardcoded data as code (not JSON/YAML)
Storing unit definitions in C# gives compile-time safety and allows lambda formulas for non-linear conversions like Fahrenheit. A config-file approach would require a more complex expression evaluator for those cases.

### `IConversionService` interface
The service is registered as `Scoped` and consumed via its interface, making it straightforward to mock in unit tests and easy to replace with a different implementation later.

### Validation
The controller relies on ASP.NET Core's built-in model validation (`[Required]`, `[StringLength]`) for structural checks, and the service throws `ArgumentException` for domain errors (unknown unit, mismatched category). The controller translates these into RFC 7807 `ProblemDetails` 400 responses.

### No authentication
The current version is open. In a production deployment, add an API key or OAuth2 middleware in `Program.cs` — no other changes needed.

### Future scalability notes
- **Database-backed units**: Replace `UnitRegistry` with an `IUnitRepository` that reads from a database. The service and controller need zero changes.
- **Bulk conversions**: Add a `POST /api/conversions/batch` endpoint that accepts an array of `ConversionRequest`.
- **Rate limiting**: Add `Microsoft.AspNetCore.RateLimiting` middleware in `Program.cs`.
- **Caching**: Category/unit listings are read-only and could be cached with `IMemoryCache`.
