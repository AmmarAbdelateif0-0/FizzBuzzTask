# FizzBuzz Task

A C#/.NET implementation of the FizzBuzz algorithm developed as part of the **Akvelon Coding Assessment**.

The application processes alphanumeric words in an input string and replaces specific words based on their positions, while preserving the original punctuation and whitespace.

## Table of Contents

- [Overview](#overview)
- [Requirements](#requirements)
- [How It Works](#how-it-works)
- [Example](#example)
- [Project Structure](#project-structure)
- [Technologies](#technologies)
- [Getting Started](#getting-started)
- [Running Tests](#running-tests)
- [Code Coverage](#code-coverage)
- [Test Scenarios](#test-scenarios)

## Overview

The application implements a `FizzBuzzDetector` class with a `GetOverLappings` method that accepts a string and returns a `FizzBuzzResult` object containing:

- The processed output string.
- The total number of replacements performed.

The implementation processes the input character by character without relying on built-in or third-party FizzBuzz detection utilities.

## Requirements

The implementation follows the assessment requirements:

- Input must not be `null`.
- Input length must be between **7 and 100 characters**, inclusive.
- Only alphanumeric words are considered when calculating word positions.
- Punctuation and whitespace are preserved in the output.
- Every 3rd word is replaced with `Fizz`.
- Every 5th word is replaced with `Buzz`.
- Every 15th word is replaced with `FizzBuzz`.
- Each replacement contributes exactly **1** to the total count, including `FizzBuzz`.

## How It Works

The `FizzBuzzDetector` processes the input string sequentially:

1. Validates the input.
2. Identifies alphanumeric words while preserving separators.
3. Tracks the position of each word.
4. Applies the replacement rules in the following order:
   - Divisible by 15 → `FizzBuzz`
   - Divisible by 3 → `Fizz`
   - Divisible by 5 → `Buzz`
5. Increments the total count once for each replacement.
6. Returns the processed string and total count in a `FizzBuzzResult` object.

Checking divisibility by 15 first ensures that words matching both the Fizz and Buzz conditions are replaced with `FizzBuzz` and counted only once.

## Example

**Input:**

```text
Mary had a little lamb

Little lamb, little lamb

Mary had a little lamb

It's fleece was white as snow
```

**Expected Output:**

```text
Mary had Fizz little Buzz

Fizz lamb, little Fizz

Buzz had Fizz little lamb

FizzBuzz fleece was Fizz as Buzz
```

**Total Count:**

```text
9
```

## Project Structure

```text
FizzBuzzTask/
│
├── FizzBuzzTask.sln
│
├── src/
│   └── FizzBuzzTask/
│       ├── FizzBuzzTask.csproj
│       ├── FuzzBuzzDetector.cs
│       ├── FizzBuzzResult.cs
│       └── Program.cs
│
├── tests/
│   └── FizzBuzzTask.Tests/
│       ├── FizzBuzzTask.Tests.csproj
│       └── FizzBuzzTestCases.cs
│
└── README.md
```

## Technologies

- **C#**
- **.NET 9**
- **xUnit** – Unit testing framework.
- **Coverlet** – Code coverage collection.
- **ReportGenerator** – HTML coverage report generation.

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

### Clone the Repository

```bash
git clone https://github.com/AmmarAbdelateif0-0/FizzBuzzTask.git
cd FizzBuzzTask
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run --project src/FizzBuzzTask
```

## Running Tests

The project uses **xUnit** to verify the functionality of `FizzBuzzDetector`.

Run all unit tests using:

```bash
dotnet test
```

## Code Coverage

Code coverage is collected using **Coverlet**.

### Collect Coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

The generated Cobertura report will be available under:

```text
tests/FizzBuzzTask.Tests/TestResults/<GUID>/coverage.cobertura.xml
```

### Generate an HTML Report

Install ReportGenerator:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Generate the report:

```bash
reportgenerator \
  -reports:"tests/**/coverage.cobertura.xml" \
  -targetdir:"coveragereport" \
  -reporttypes:Html
```

Open the report:

```bash
xdg-open coveragereport/index.html
```

### Latest Coverage Results

The latest generated coverage report shows:

| Component | Line Coverage | Branch Coverage |
|---|---:|---:|
| FizzBuzzDetector | 100% | 100% |
| FizzBuzzResult | 100% | N/A |
| Program | 0% | 0% |
| **Overall** | **80.4%** | **92.3%** |

![Code Coverage Report](images/coverage-report.png)

The detector's business logic has complete line and branch coverage. The overall percentage is lower because the console application's `Program` class is not covered by the current unit tests.

## Test Scenarios

The xUnit test suite covers the following scenarios:

### Input Validation
- Null input.
- Empty input.
- Input shorter than the minimum length.
- Input longer than the maximum length.

### FizzBuzz Logic
- Input containing fewer than three words.
- Third word replacement with `Fizz`.
- Fifth word replacement with `Buzz`.
- Fifteenth word replacement with `FizzBuzz`.
- Multiple replacements and correct total count.

### Word Detection and Special Characters
- Words containing apostrophes.
- Punctuation and whitespace preservation.
- Consecutive punctuation.
- Numeric tokens.
- Alphanumeric tokens.

### Boundary Testing
- Input with exactly 7 characters.
- Input with exactly 100 characters.

---

**Note:** Each test focuses on verifying the expected behavior and output of the application, including input validation, replacement logic, word detection, and replacement counting.