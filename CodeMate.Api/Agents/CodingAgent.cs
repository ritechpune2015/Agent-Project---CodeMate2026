using CodeMate.Api.Models;
using CodeMate.Api.Services;

namespace CodeMate.Api.Agents
{
    public class CodingAgent
    {
        private readonly IAIService _aiService;
        private readonly ILogger<CodingAgent> _logger;

        public CodingAgent(IAIService aiService,ILogger<CodingAgent> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<CodingResponse> ProcessAsync(CodingRequest request,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Coding task received for language: {Language}",
                request.Language);

            // Prepare the prompt for the AI service
            string prompt = $"""
            Developer Task:
            {request.Task}

            Programming Language:
            {request.Language}

            Source Code:
            ```{request.Language}
            {request.SourceCode}
            ```

            Analyze the request and provide your response.
            """;

            // Call the AI service
            string aiResponse = await _aiService.GenerateResponseAsync(prompt,cancellationToken);

            // Temporary structured response.
            // We will replace this with actual AI-generated
            // structured results in the AI integration part.

            var response = new CodingResponse
            {
                Success = true,
                Summary = aiResponse,
                Findings =
                [
                    "AI analysis will be implemented in the next part."
                ],
                CorrectedCode = string.Empty,
                UnitTests = string.Empty,
                Review = "The AI model is not connected yet."
            };

            return response;
        }
    }
}
