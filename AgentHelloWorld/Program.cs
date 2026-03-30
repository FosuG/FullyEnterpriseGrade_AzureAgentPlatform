namespace AgentHelloWorld;

using AgentHelloWorld.Web;
using System.Threading.Tasks;

/// <summary>
/// dotnet run (webserver mode)
/// dotnet run -- --console (your agent loop)
/// </summary>
public class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Contains("--console"))
        {
            await RunConsoleMode();
            return;
        }

        // Default: start the webserver
        WebServer.Start(args);
    }

    private static async Task RunConsoleMode()
    {
        Console.WriteLine("Running Orchestrator in console mode...");

        var memoryA = new Services.InMemoryMemoryService();
        var memoryB = new Services.InMemoryMemoryService();
        var memoryOrch = new Services.InMemoryMemoryService();
        var llm = new Services.AzureOpenAIService();

        var agentA = new Agents.AgentA(memoryA, llm);
        var agentB = new Agents.AgentB(memoryB, llm);
        var orchestrator = new Agents.OrchestratorAgent(agentA, agentB, memoryOrch, llm);

        string? message = null;

        for (int i = 0; i < 5; i++)
        {
            message = await orchestrator.RouteMessageAsync(message);
            Console.WriteLine($"{orchestrator.Name}: Routed response → {message}");
        }

        Console.WriteLine("Console mode complete.");
    }
}


