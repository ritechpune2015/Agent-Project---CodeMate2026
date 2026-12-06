using System.ComponentModel;
using System.Text.RegularExpressions;

namespace CodeMate.Api.Tools
{
    public class UnitTestGeneratorTool
    {
        private readonly ILogger<UnitTestGeneratorTool> _logger;

        public UnitTestGeneratorTool(
            ILogger<UnitTestGeneratorTool> logger)
        {
            _logger = logger;
        }

        [Description(
            "Generate xUnit unit test source code for a proposed C# solution. " +
            "For the workshop Calculator example, generate tests for normal " +
            "division and division by zero. Do not claim that tests were run.")]
        public string GenerateUnitTests(
            [Description("The proposed corrected C# source code.")]
        string correctedCode)
        {
            _logger.LogInformation("GenerateUnitTests tool invoked");

            if (string.IsNullOrWhiteSpace(correctedCode))
            {
                return "Unit test generation failed: corrected code is empty.";
            }

            var classMatch = Regex.Match(
                correctedCode,
                @"\bclass\s+(?<className>\w+)");

            var methodMatch = Regex.Match(
                correctedCode,
                @"public\s+int\s+Divide\s*\(\s*int\s+\w+\s*,\s*int\s+\w+\s*\)");

            if (!classMatch.Success || !methodMatch.Success)
            {
                return """
                   The submitted code does not match the supported
                   Calculator example.

                   This workshop tool currently generates tests for
                   a public int Divide(int, int) method.
                   """;
            }

            string className = classMatch.Groups["className"].Value;

            string testClassName = $"{className}Tests";

            string tests = $$"""
            using Xunit;

            public class {{testClassName}}
            {
                private readonly {{className}} _calculator = new();

                [Fact]
                public void Divide_WhenNumbersAreValid_ReturnsQuotient()
                {
                    // Arrange
                    int a = 10;
                    int b = 2;

                    // Act
                    int result = _calculator.Divide(a, b);

                    // Assert
                    Assert.Equal(5, result);
                }

                [Fact]
                public void Divide_WhenDenominatorIsZero_ThrowsException()
                {
                    // Arrange
                    int a = 10;
                    int b = 0;

                    // Act and Assert
                    Assert.Throws<DivideByZeroException>(
                        () => _calculator.Divide(a, b));
                }
            }
            """;

            return $"""
                Generated xUnit test code:

                {tests}

                Note: These tests have been generated but
                have not been executed.
                """;
        }

    }
}