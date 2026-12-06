using System.ComponentModel;
using System.Text.RegularExpressions;

namespace CodeMate.Api.Tools
{
    public class CodeFixTool
    {
        private readonly ILogger<CodeFixTool> _logger;

        public CodeFixTool(ILogger<CodeFixTool> logger)
        {
            _logger = logger;
        }

        [Description(
            "Generate a proposed corrected version of C# source code. " +
            "Use this when the developer requests a code fix. " +
            "Currently supports a simple return numerator / denominator " +
            "statement by adding a DivideByZeroException guard. " +
            "Does not modify files or execute code.")]
        public string GenerateFix(
            [Description("The original C# source code.")]
        string sourceCode,

            [Description("The issue that needs to be fixed.")]
        string issueDescription)
        {
            _logger.LogInformation("GenerateFix tool invoked");

            if (string.IsNullOrWhiteSpace(sourceCode))
            {
                return "Fix generation failed: source code is empty.";
            }

            if (!issueDescription.Contains(
                    "division",
                    StringComparison.OrdinalIgnoreCase)
                && !issueDescription.Contains(
                    "zero",
                    StringComparison.OrdinalIgnoreCase))
            {
                return """
                   No automatic transformation was performed.

                   This workshop tool currently supports the
                   division-by-zero example only.
                   """;
            }

            // Find a simple return a / b statement.
            var match = Regex.Match(
                sourceCode,
                @"(?m)^(?<indent>\s*)return\s+" +
                @"(?<numerator>\w+)\s*/\s*" +
                @"(?<denominator>\w+)\s*;");

            if (!match.Success)
            {
                return """
                   No supported division statement was found.
                   Original source code has not been changed.
                   """;
            }

            string indent = match.Groups["indent"].Value;
            string numerator = match.Groups["numerator"].Value;
            string denominator = match.Groups["denominator"].Value;

            // Avoid adding a duplicate guard.
            string guardPattern =
                $@"if\s*\(\s*{Regex.Escape(denominator)}\s*==\s*0\s*\)";

            if (Regex.IsMatch(sourceCode, guardPattern))
            {
                return """
                   A simple zero-validation condition already exists.
                   No automatic transformation was performed.
                   """;
            }

            string replacement = $"""
            {indent}if ({denominator} == 0)
            {indent}    throw new DivideByZeroException(
            {indent}        "Denominator cannot be zero.");

            {indent}return {numerator} / {denominator};
            """;

            string correctedCode = sourceCode.Replace(
                match.Value,
                replacement,
                StringComparison.Ordinal);

            return $"""
                Proposed corrected C# code:

                {correctedCode}

                Explanation:
                A zero validation condition has been added before
                performing the division operation.

                This is a proposed transformation and has not
                been compiled or executed.
                """;
        }
    }
}
