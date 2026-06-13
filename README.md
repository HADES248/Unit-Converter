# Unit Converter API

A REST API built with ASP.NET Core that converts values between units of measurement — length, temperature, weight, area, volume, speed, pressure, and energy.

**Live demo:** https://unit-converter-rrap.onrender.com

---

## Quick start

You'll need the [.NET 10 SDK](https://dotnet.microsoft.com/download) installed.

```bash
git clone <your-repo-url>
cd UnitConverter/UnitConverter.Api
dotnet run
```

Then open http://localhost:5000 — you'll see an interactive UI where you can test every endpoint.

---

## Endpoints

| Method | Path | What it does |
|--------|------|-------------|
| `POST` | `/api/conversions` | Convert a value |
| `GET` | `/api/conversions/units` | List all units (add `?category=Length` to filter) |
| `GET` | `/api/conversions/categories` | List all categories |

### Example request

```json
POST /api/conversions

{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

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

Unit IDs are lowercase strings like `meter`, `celsius`, `kilogram`. Call `GET /api/conversions/units` to see all of them.

---

## Run the tests

```bash
# from the repo root
dotnet test
```

---

## How it works

Every unit is defined by a single formula relative to its SI base unit (meters, kelvin, kilograms, etc.). Converting A → B always goes A → SI → B. This means adding a new unit is one line of code, and you never have to write conversion formulas between every possible pair.

The unit registry is hardcoded for now but deliberately decoupled from the rest of the app — swapping it out for a database later requires no changes to the API layer.

---

## Project structure

```
UnitConverter/
├── UnitConverter.Api/
│   ├── Controllers/      ← HTTP endpoints
│   ├── Data/             ← Unit definitions
│   ├── Models/           ← Request/response shapes
│   └── Services/         ← Conversion logic
└── UnitConverter.Tests/  ← Unit + integration tests
```
