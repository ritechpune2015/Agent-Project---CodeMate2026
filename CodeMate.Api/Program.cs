
using CodeMate.Api.Agents;
using CodeMate.Api.Configurations;
using CodeMate.Api.Services;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Aspire common service configuration
builder
    .AddServiceDefaults();

// Register MVC controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Read OpenAI configuration.
string apiKey =
    builder.Configuration["OpenAI:OpenAIKey"]
    ?? throw new InvalidOperationException(
        "OpenAI API key is not configured.");

string model =
    builder.Configuration["OpenAI:Model"]
    ?? "gpt-5.4-mini";


//// Register OpenAI as Microsoft.Extensions.AI IChatClient.
IChatClient chatClient = new OpenAIClient(apiKey)
    .GetChatClient(model)
    .AsIChatClient();

//builder.Services.AddSingleton(chatClient);

builder.Services.AddSingleton<AIAgent>(serviceProvider =>
{
    // Create CodeMate AI Agent
    var agent = chatClient.AsAIAgent(
        name: "CodeMate",
        instructions: AgentInstructions.SystemPrompt);
    return agent;
});


builder.Services.AddScoped<IAIService, AIService>();

builder.Services.AddScoped<CodingAgent>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("ReactFrontend");

app.MapControllers();
// Aspire health and diagnostic endpoints
app.MapDefaultEndpoints();

app.Run();
