using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;
using Moq;
using Xunit;

namespace AgentHelloWorld.Tests.Integration
{
    public class ConversationTests
    {
        [Fact]
        public async Task Agents_Accumulate_Memory_In_Conversation()
        {
            var memA = new InMemoryMemoryService();
            var memB = new InMemoryMemoryService();
            var memO = new InMemoryMemoryService();

            var llm = new Mock<IAzureOpenAIService>();
            llm.Setup(l => l.GenerateChatReplyAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync("A"); // force routing to AgentA

            var agentA = new AgentA(memA, llm.Object);
            var agentB = new AgentB(memB, llm.Object);

            var orchestrator = new OrchestratorAgent(agentA, agentB, memO, llm.Object);

            await orchestrator.RouteMessageAsync("start convo");
            await orchestrator.RouteMessageAsync("second message");
            await orchestrator.RouteMessageAsync("third message");

            Assert.True((await memA.GetAllAsync()).Count > 0);
            Assert.True((await memO.GetAllAsync()).Count == 3);
        }
    }
}