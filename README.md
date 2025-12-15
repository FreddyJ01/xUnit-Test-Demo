# xUnit-Test-Demo

## Create xUnit Test Project
Create "xUnit Test Project" Project
* Naming Convention: "ClassUnderTest"tests

## Add Project Reference
Your test project will exist independently of the project you intend to test. This means we need to add a reference from the test project to the project under test.
* Right click your xUnit Test Project
* Select "Add Project Reference"
* Select the project to test

## Creating Test Methods
### [Fact] Attribute
* Marks a method as a single test case
* No parameters
* Tests one specific scenario (hardcoded values)
* Always produces the same result
* xUnit automatically discovers and runs these methods

### [Theory] Attribute  
* Marks a method as a parameterized test template
* Accepts parameters (input values)
* Tests multiple scenarios with the same test logic
* Runs once for each set of data provided
* Data sources: `[InlineData]`, `[MemberData]`, `[ClassData]`, etc.
* Each data set creates a separate test execution

**Example:**
```csharp
[Theory]
[InlineData(2, 2, 4)]
[InlineData(3, 5, 8)]
public void Add_ReturnsCorrectSum(int x, int y, int expected)
{
    var calc = new Calculator();
    Assert.Equal(expected, calc.Add(x, y));
}
```

### [InlineData] - Providing Test Data Inline
* Used with `[Theory]` to supply test data directly as attributes
* Simple and concise for straightforward test cases
* Each `[InlineData]` attribute creates one test execution
* Parameters are passed directly to the test method
* Best for small datasets with simple types (numbers, strings, booleans)

**When to use:**
* Small number of test cases (typically 2-5)
* Simple primitive data types
* When test data is immediately clear and doesn't need explanation
* Quick and readable test scenarios

**Example:**
```csharp
[Theory]
[InlineData(10, 5, 5)]
[InlineData(20, 8, 12)]
[InlineData(100, 50, 50)]
public void Subtract_ReturnsCorrectDifference(int x, int y, int expected)
{
    var calc = new Calculator();
    Assert.Equal(expected, calc.Subtract(x, y));
}
```

### [MemberData] - Providing Test Data
* Used with `[Theory]` to supply test data from a static property or method
* Cleaner alternative to `[InlineData]` for large or complex datasets
* Data source must be static and return `IEnumerable<object[]>`
* Each `object[]` represents one test case with parameters
* Keeps test data organized and reusable

**When to use:**
* Large datasets that would clutter the test method
* Data needs to be reused across multiple tests
* Complex objects that can't be easily expressed in `[InlineData]`

**Example:**
```csharp
// Static property providing test data
public static IEnumerable<object[]> DivisionTestData =>
    new List<object[]>
    {
        new object[] { 16, 4, 4 },
        new object[] { 20, 5, 4 },
        new object[] { 100, 10, 10 }
    };

[Theory]
[MemberData(nameof(DivisionTestData))]
public void Divide_ReturnsCorrectQuotient(int x, int y, int expected)
{
    var calc = new Calculator();
    Assert.Equal(expected, calc.Divide(x, y));
}
```

## Using Tests
* After writing an xUnit Test, and building your project, in VSCode there will be a tiny play button to the left of the test method and it will allow you to run the test
* Or you can go to View then Testing to open the testing window in VSCode.

## AAA Framework (Arrange-Act-Assert)

The AAA pattern is a standard way to structure unit tests, making them easier to read and maintain:

### Arrange
Set up the test conditions and prepare everything needed for the test:
* Create instances of classes (objects under test)
* Initialize variables with test data
* Set up mock objects or dependencies
* Configure the initial state

**Example:**
```csharp
var calculator = new Calculator();
int firstNumber = 5;
int secondNumber = 3;
```

### Act
Execute the specific action or method you're testing:
* Call the method being tested with the arranged parameters
* This should typically be a single line of code
* Capture the result in a variable

**Example:**
```csharp
int result = calculator.Add(firstNumber, secondNumber);
```

### Assert
Verify that the action produced the expected result:
* Use `Assert` methods to compare expected vs actual values
* Common xUnit assertions:
  * `Assert.Equal(expected, actual)` - Values should match
  * `Assert.True(condition)` - Condition should be true
  * `Assert.NotNull(object)` - Object should not be null
  * `Assert.Throws<ExceptionType>()` - Should throw specific exception

**Example:**
```csharp
Assert.Equal(8, result);
```

### Complete Test Example
```csharp
[Fact]
public void Add_TwoPositiveNumbers_ReturnsSum()
{
    // Arrange
    var calculator = new Calculator();
    int firstNumber = 5;
    int secondNumber = 3;
    
    // Act
    int result = calculator.Add(firstNumber, secondNumber);
    
    // Assert
    Assert.Equal(8, result);
}
```

## Shouldly Assertion Library

Shouldly is an assertion library for .NET that makes test assertions more readable and provides better error messages.

### Installation

**Via CLI (Terminal):**
```bash
dotnet add package Shouldly
```

**Via VS Code:**
1. Open the Command Palette (Cmd+Shift+P on macOS)
2. Type "NuGet Package Manager: Add Package"
3. Search for "Shouldly"
4. Select and install the package

### Key Benefits:
* **Readable Syntax** - Assertions read like natural language
* **Better Error Messages** - Shows exactly what went wrong with clear, formatted output
* **Alternative to xUnit Assert** - Can be used alongside or instead of standard xUnit assertions

### Common Shouldly Methods:
* `result.ShouldBe(expected)` - Equality check
* `value.ShouldBeGreaterThan(10)` - Comparison
* `list.ShouldContain(item)` - Collection checks
* `obj.ShouldNotBeNull()` - Null checks
* `action.ShouldThrow<Exception>()` - Exception verification

**Example:**
```csharp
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
```