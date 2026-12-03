# Akvelon Coding Task – FizzBuzz

A C# console application that implements the FizzBuzz algorithm by replacing words according to their positions in the input string.

Developed as part of the **Akvelon coding assignment**.

## Overview

The application processes an input string, identifies alphanumeric words, and replaces them based on their positions while preserving the original punctuation and whitespace.

### Replacement Rules

| Word Position | Replacement |
|---|---|
| Every 3rd word | `Fizz` |
| Every 5th word | `Buzz` |
| Every 15th word | `FizzBuzz` |

**Important:**
- Only alphanumeric words are counted.
- Punctuation and whitespace are ignored when calculating word positions.
- Original punctuation and whitespace are preserved in the output.
- Words at positions divisible by both 3 and 5 are replaced with `FizzBuzz`.
- Each replacement (`Fizz`, `Buzz`, or `FizzBuzz`) counts as one occurrence.

## Example

### Input

```text
Mary had a little lamb

Little lamb, little lamb

Mary had a little lamb

It's fleece was white as snow
```

### Expected Output

```text
Mary had Fizz little Buzz

Fizz lamb, little Fizz

Buzz had Fizz little lamb

FizzBuzz fleece was Fizz as Buzz
```

### Result

```text
Count: 9
```

The count represents the total number of replacements performed.

## Input Validation

The application validates input before processing:

- Input must not be null.
- Minimum input length: 7 characters.
- Maximum input length: 100 characters.
- Invalid inputs are handled through appropriate exceptions.

## Project Structure

```text
FizzBuzzTask/
├── src/
│   └── FizzBuzzTask/
│       ├── Program.cs
│       ├── FizzBuzzDetector.cs
│       ├── FizzBuzzResult.cs
│       └── FizzBuzzTask.csproj
│
├── tests/
│   └── FizzBuzzTask.Tests/
│       ├── FizzBuzzTestCases.cs
│       └── FizzBuzzTask.Tests.csproj
│
├── FizzBuzzTask.sln
└── README.md
```

## Technologies

- C#
- .NET 9
- xUnit
- Coverlet (Code Coverage)

## Getting Started

### Prerequisites

- .NET 9 SDK
- Git

### Clone the Repository

```bash
git clone https://github.com/AmmarAbdelateif0-0/FizzBuzzTask.git
cd FizzBuzzTask
```

### Run the Application

```bash
dotnet run --project src/FizzBuzzTask
```

Enter a string between 7 and 100 characters when prompted.

### Run Unit Tests

```bash
dotnet test
```

## Testing

The project includes **8 unit test cases** using xUnit to verify the main functionality and input validation.

### Test Coverage

| Test Scenario | Expected Behavior |
|---|---|
| Akvelon example output | Returns the expected transformed string |
| Fizz count | Returns 5 |
| Buzz count | Returns 3 |
| FizzBuzz count | Returns 1 |
| Total replacement count | Returns 9 |
| Null input | Throws `ArgumentNullException` |
| Input shorter than minimum | Throws `ArgumentOutOfRangeException` |
| Input length verification | Confirms the example input contains 100 characters |

### Run Tests

```bash
dotnet test
```
