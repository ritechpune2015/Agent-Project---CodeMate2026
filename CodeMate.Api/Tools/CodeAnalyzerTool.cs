using System.ComponentModel;
using System.Text.RegularExpressions;

namespace CodeMate.Api.Tools
{
    public class CodeAnalyzerTool
    {
        private readonly ILogger<CodeAnalyzerTool> _logger;

        public CodeAnalyzerTool(ILogger<CodeAnalyzerTool> logger)
        {
            _logger = logger;
        }

        [Description(
            "Analyze submitted C# source code and identify potential bugs " +
            "and code smells. Use this tool before suggesting code fixes. " +
            "This tool performs basic static checks and does not execute code.")]
        public string AnalyzeCode(
            [Description("The complete C# source code to analyze.")]
        string sourceCode)
        {
            _logger.LogInformation("AnalyzeCode tool invoked");

            if (string.IsNullOrWhiteSpace(sourceCode))
            {
                return "Analysis failed: source code is empty.";
            }

            var findings = new List<string>();

            // Check for a simple division expression.
            var divisionMatch = Regex.Match(
                sourceCode,
                @"\b\w+\s*/\s*(?<denominator>\w+)\b");

            if (divisionMatch.Success)
            {
                string denominator =
                    divisionMatch.Groups["denominator"].Value;

                // Check for a simple zero validation.
                string zeroCheckPattern =
                    $@"if\s*\(\s*{Regex.Escape(denominator)}\s*==\s*0\s*\)";

                bool hasZeroCheck = Regex.IsMatch(
                    sourceCode,
                    zeroCheckPattern);

                if (!hasZeroCheck)
                {
                    findings.Add(
                        $"Potential division-by-zero bug: " +
                        $"'{denominator}' is used as a denominator, " +
                        "but an obvious zero check was not found.");
                }
            }

            // Check for First() usage.
            if (sourceCode.Contains(".First()"))
            {
                findings.Add(
                    "Potential collection issue: First() can throw " +
                    "an exception when the collection is empty. " +
                    "Consider checking the collection or using FirstOrDefault().");
            }

            // Check for TODO comments.
            if (sourceCode.Contains("TODO"))
            {
                findings.Add(
                    "A TODO comment exists. Review whether the pending " +
                    "implementation is required.");
            }

            if (findings.Count == 0)
            {
                return """
                   No issues were identified by the basic static checks.

                   Note: This is not a complete compiler or static analyzer.
                   Further manual review may still be necessary.
                   """;
            }

            return string.Join(
                Environment.NewLine,
                findings.Select((finding, index) =>
                    $"{index + 1}. {finding}"));
        }
    }

}
