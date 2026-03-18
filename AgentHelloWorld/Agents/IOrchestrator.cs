using System.Threading.Tasks;

namespace AgentHelloWorld.Agents
{
    public interface IOrchestrator
    {
        string Name { get; }
        Task<string> RouteMessageAsync(string input);
    }
}