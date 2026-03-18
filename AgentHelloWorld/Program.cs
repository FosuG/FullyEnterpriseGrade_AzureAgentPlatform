namespace AgentHelloWorld;
using System.Threading.Tasks;
using System;
using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;

class Program
{
    static async Task Main()
    {
        // var agentA = new AgentA();
        // var agentB = new AgentB();
        // var orchestrator = new OrchestratorAgent(agentA, agentB);

        var memoryA = new InMemoryMemoryService();
        var memoryB = new InMemoryMemoryService();
        var memoryOrch = new InMemoryMemoryService();

        var agentA = new AgentA(memoryA);
        var agentB = new AgentB(memoryB);
        var orchestrator = new OrchestratorAgent(agentA, agentB, memoryOrch);

        string? message = null;

        for (int i = 0; i < 5; i++)
        {
            message = await orchestrator.RouteMessageAsync(message);//+"Happy";
            Console.WriteLine($"{orchestrator.Name}: Routed response → {message}");
        }

        Console.WriteLine("\n=== GLOBAL MEMORY ===");
        foreach (var item in await orchestrator.GetGlobalMemoryAsync())
            Console.WriteLine(item);

        Console.WriteLine("\n=== Agent A Memory ===");
        foreach (var item in await agentA.GetMemoryAsync())
            Console.WriteLine(item);

        Console.WriteLine("\n=== Agent B Memory ===");
        foreach (var item in await agentB.GetMemoryAsync())
            Console.WriteLine(item);

    }
}

