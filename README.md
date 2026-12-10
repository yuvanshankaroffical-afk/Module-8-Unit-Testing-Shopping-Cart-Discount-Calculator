# Shopping Cart Discount Calculator

## Project Description

This project demonstrates unit testing in C# using the xUnit testing framework. It includes a DiscountCalculator class that calculates the final product price after applying a percentage discount.

Four unit tests verify standard discounts, zero discounts, invalid discounts, and negative prices.

## Technologies Used

- C#
- .NET
- xUnit
- Visual Studio

## Project Structure

```text
ShoppingApp/
│
├── ShoppingApp.sln
│
├── ShoppingApp/
│   ├── DiscountCalculator.cs
│   └── ShoppingApp.csproj
│
├── ShoppingApp.Tests/
│   ├── DiscountCalculatorTests.cs
│   └── ShoppingApp.Tests.csproj
│
├── .gitignore
└── README.md
```

## Features

- Calculate final product price.
- Apply percentage-based discounts.
- Validate original product price.
- Validate discount percentage.
- Handle invalid inputs using ArgumentException.

## Unit Test Cases

| Test Case | Expected Result |
|---|---|
| Standard Discount (10%) | 900 |
| Zero Discount | 1000 |
| Invalid Discount (120%) | ArgumentException |
| Negative Price | ArgumentException |

## Testing Approach

This project follows the AAA pattern:

1. Arrange – Prepare test inputs.
2. Act – Execute the method.
3. Assert – Verify the expected result.

## Run the Project

Execute the following command:

```bash
dotnet test
```

## Expected Test Results

- Total Tests: 4
- Passed: 4
- Failed: 0
- Skipped: 0

## Learning Outcomes

- Understand unit testing in C#.
- Learn xUnit attributes such as `[Fact]`.
- Use assertions like `Assert.Equal()` and `Assert.Throws()`.
- Understand exception handling.
- Practice the Arrange, Act, Assert pattern.

## Author

C# Unit Testing – Module 8 Assignment
