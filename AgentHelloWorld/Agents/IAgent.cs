using System.Threading.Tasks;

namespace AgentHelloWorld.Agents
{
    public interface IAgent
    {
        string Name { get; }
        Task<string> RespondAsync(string input);
    }
}