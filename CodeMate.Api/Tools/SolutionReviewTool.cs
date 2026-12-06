using System.ComponentModel;
using System.Text.RegularExpressions;

namespace CodeMate.Api.Tools
{
    public class SolutionReviewTool
    {
        private readonly ILogger<SolutionReviewTool> _logger;

        public SolutionReviewTool(
            ILogger<SolutionReviewTool> logger)
        {
            _logger = logger;
        }

        [Description(
            "Review the original C# source code, proposed corrected code, " +
            "and generated unit tests. Check whether the division-by-zero " +
            "guard and expected xUnit assertions are present. " +
            "Do not claim that code or tests were executed.")]
        public string ReviewSolution(
            [Description("The original C# source code.")]
        string originalCode,

            [Description("The proposed corrected C# source code.")]
        string correctedCode,

            [Description("The generated xUnit test source code.")]
        string unitTests)
        {
            _logger.LogInformation("ReviewSolution tool invoked");

            var findings = new List<string>();

            if (string.IsNullOrWhiteSpace(correctedCode))
            {
                findings.Add("Corrected code was not provided.");
            }
            else if (correctedCode.Contains(
                         "if (b == 0)",
                         StringComparison.Ordinal))
            {
                findings.Add(
                    "A denominator-zero validation is present.");
            }
            else
            {
                findings.Add(
                    "The expected denominator-zero validation " +
                    "was not found.");
            }

            if (string.IsNullOrWhiteSpace(unitTests))
            {
                findings.Add("Unit tests were not provided.");
            }
            else
            {
                if (unitTests.Contains("[Fact]"))
                {
                    findings.Add("xUnit Fact attributes were found.");
                }
                else
                {
                    findings.Add("No xUnit Fact attributes were found.");
                }

                if (unitTests.Contains(
                        "Assert.Throws<DivideByZeroException>"))
                {
                    findings.Add(
                        "A division-by-zero exception test was found.");
                }
                else
                {
                    findings.Add(
                        "A division-by-zero exception test was not found.");
                }
            }

            return $"""
                CodeMate Review

                Original code length: {originalCode.Length} characters

                Findings:
                {string.Join(Environment.NewLine, findings.Select(
                        (finding, index) => $"{index + 1}. {finding}"))}

                Review limitation:
                This review checks expected text patterns only.
                It does not compile or execute the code or tests.
                """;
        }

    }
}