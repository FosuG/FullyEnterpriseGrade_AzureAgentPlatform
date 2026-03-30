using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;
using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;
using System.IO;
using System.Threading.Tasks;
using Azure.Identity;

namespace AgentHelloWorld.Web
{
    public static class WebServer
    {
        public static void Start(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ============================================================
            // DEPENDENCY INJECTION (THIS FIXES YOUR CRASH)
            // ============================================================

            // LLM
            // TODO: Swap back once Foundry available 
            //builder.Services.AddSingleton<IAzureOpenAIService, AzureOpenAIService>();
            builder.Services.AddSingleton<IAzureOpenAIService, MockAzureOpenAIService>();

            // Memory service (one instance shared by all agents)
            builder.Services.AddSingleton<IMemoryService, InMemoryMemoryService>();

            // Register BOTH AgentA and AgentB as IAgent
            builder.Services.AddSingleton<IAgent, AgentA>();   // first IAgent
            builder.Services.AddSingleton<IAgent, AgentB>();   // second IAgent

            // OrchestratorAgent expects: IAgent, IAgent, IMemoryService, IAzureOpenAIService
            builder.Services.AddSingleton<OrchestratorAgent>();

            // WebAgent sits above the Orchestrator
            builder.Services.AddSingleton<WebAgent>();

            // ============================================================
            // CORS for React front-end
            // ============================================================
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod());
            });

            var app = builder.Build();

            app.UseCors();

            // ============================================================
            // POST /api/chat
            // ============================================================
            app.MapPost("/api/chat", async (string message, WebAgent webAgent) =>
            {
                var result = await webAgent.HandleUserMessage(message);
                return Results.Ok(new { response = result });
            });

            // ============================================================
            // POST /api/upload
            // Fully working multipart upload handler
            // ============================================================
            app.MapPost("/api/upload", async (HttpRequest request, WebAgent webAgent) =>
            {
                if (!request.HasFormContentType)
                    return Results.BadRequest("Expected multipart/form-data.");

                var form = await request.ReadFormAsync();
                var file = form.Files["file"];

                if (file == null || file.Length == 0)
                    return Results.BadRequest("No file uploaded.");

                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);

                var bytes = ms.ToArray();
                var fileName = file.FileName;

                var result = await webAgent.HandleDocumentAsync(fileName, bytes);

                return Results.Ok(new { response = result });
            });

            // ============================================================
            // Start server
            // ============================================================
            app.Run();
        }
    }
}