using CodeMate.Api.Models;
using CodeMate.Api.Services;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodeMate.Api.Agents
{
    public class CodingAgent
    {
        private readonly IAIService _aiService;

        private readonly ILogger<CodingAgent> _logger;

        public CodingAgent(
            IAIService aiService,
            ILogger<CodingAgent> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<CodingResponse> ProcessAsync(
            CodingRequest request,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Processing coding task for {Language}",
                request.Language);

            string prompt = $"""
            Developer Task:
            {request.Task}

            Programming Language:
            {request.Language}

            Source Code:
            {request.SourceCode}

            Analyze the request and use the available tools
            whenever required.

            Return the final response in the JSON structure
            defined in your system instructions.
            """;

            string aiResponse =
                await _aiService.GenerateResponseAsync(
                    prompt,
                    cancellationToken);

            try
            {
                string json = ExtractJson(aiResponse);

                var result =
                    JsonSerializer.Deserialize<CodingResponse>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (result == null)
                {
                    throw new JsonException(
                        "AI response could not be converted.");
                }

                result.Success = true;

                _logger.LogInformation(
                    "Structured CodeMate response created");

                return result;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Could not parse structured AI response");

                return new CodingResponse
                {
                    Success = true,
                    Summary = aiResponse
                };
            }
        }

        private static string ExtractJson(string response)
        {
            if (string.IsNullOrWhiteSpace(response))
            {
                throw new JsonException(
                    "AI response is empty.");
            }

            // First, try parsing the complete response.
            try
            {
                using var document = JsonDocument.Parse(response);

                if (document.RootElement.ValueKind ==
                    JsonValueKind.Object)
                {
                    return response;
                }
            }
            catch (JsonException)
            {
                // Try extracting a JSON object below.
            }

            // Fallback: extract JSON from a response
            // that may contain additional text or code fences.
            var match = Regex.Match(
                response,
                @"\{[\s\S]*\}");

            if (!match.Success)
            {
                throw new JsonException(
                    "No JSON object was found.");
            }

            return match.Value;
        }
    }
}