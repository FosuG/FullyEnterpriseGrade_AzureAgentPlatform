using System.Threading.Tasks;
using AgentHelloWorld.Agents;

namespace AgentHelloWorld.Web
{
    public class WebAgent
    {
        private readonly OrchestratorAgent _orchestrator;

        public WebAgent(OrchestratorAgent orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public async Task<string> HandleUserMessage(string message)
        {
            var response = await _orchestrator.RouteMessageAsync(message);
            return response ?? "No response from agent.";
        }

        
public async Task<string> HandleDocumentAsync(string fileName, byte[] data)
{
    // For now, just confirm that the file was received
    return $"Received file {fileName} with {data.Length} bytes.";
}

    }
}