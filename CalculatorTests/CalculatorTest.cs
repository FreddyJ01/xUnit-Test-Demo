using System;
using ConsoleCalculator;
using Shouldly;

namespace CalculatorTests;

public class CalculatorTest
{
/*
    In this example, TwoPlusTwoShouldEqualFour() is marked with the [Fact] attribute, which means:
    - xUnit will automatically find and run this method when we run our tests
    - The test has no parameters
    - It tests one specific scenario (2 + 2 = 4), which we set inside the test method.
    - It should always produce the same result 
*/
    [Fact]
    public void TwoPlusTwoShouldEqualFour()
    {
        // Arrange
        Calculator calc = new Calculator();
        int x = 2;
        int y = 2;
        int expected = 4;

        // Act and Assert
        Assert.Equal(expected, calc.Add(x, y));
    }
/*
    The [Theory] attribute in xUnit marks a method as a parameterized test that runs multiple times with different input data.

    Think of it as telling xUnit: "This is a test template - run it once for each set of data I provide."

    If you marked a method with [Theory], it means:
    - xUnit will automatically find and run this method when you run tests
    - The test has parameters (it accepts input values)
    - It tests multiple scenarios using the same test logic
    - Each set of input data (from [InlineData], [MemberData], etc.) creates a separate test execution
*/
    [Theory]
    [InlineData(2, 2, 0)]
    [InlineData(27, 15, 12)]
    public void SubtractShouldReturnCorrectDifference(int x, int y, int expected)
    {
        // Arrange
        Calculator calc = new Calculator();

        // Act and Assert
        Assert.Equal(expected, calc.Subtract(x, y));
    }
/*
    Shouldly is an assertion library for .NET that makes test assertions more readable and provides better error messages.

    Common Shouldly Methods:
    - result.ShouldBe(expected);           // Equality
    - value.ShouldBeGreaterThan(10);       // Comparison
    - list.ShouldContain(item);            // Collections
    - obj.ShouldNotBeNull();               // Null checks
    - action.ShouldThrow<Exception>();     // Exceptions
*/

    [Fact]
    public void MultiplyShouldReturnCorrectProduct()
    {
        // Arrange
        Calculator calc = new Calculator();
        int x = 5;
        int y = 6;
        int expected = 30;

        // Act and Assert
        calc.Multiply(x, y).ShouldBe(expected);
    }
/*
    [MemberData] is used with [Theory] to provide test data from a static property or method.

    Key differences:
    - [InlineData] - Data defined directly on attributes (simple, inline)
    - [MemberData] - Data comes from a separate property/method (reusable, cleaner for large datasets)

    When to use [MemberData]:
    - Large datasets that would clutter the test method
    - Data needs to be reused across multiple tests
    - Complex objects that can't be expressed in [InlineData]
    
    The property should be:
    - Static
    - Return IEnumerable<object[]>
    - Placed inside the test class (typically right before the test that uses it)
*/

    public static IEnumerable<object[]> DivisionTestData =>
        new List<object[]>
        {
            new object[] {16, 4, 4},
            new object[] {20, 5, 4},
            new object[] {100, 10, 10}
        };

    [Theory]
    [MemberData(nameof(DivisionTestData))]
    public void DivideShouldReturnCorrectQuotient(int x, int y, int expected)
    {
        // Arrange
        Calculator calc = new Calculator();

        // Act and Assert
        calc.Divide(x, y).ShouldBe(expected);
    } 
}
