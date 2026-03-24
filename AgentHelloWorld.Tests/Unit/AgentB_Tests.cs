using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;
using Moq;
using Xunit;

namespace AgentHelloWorld.Tests.Unit
{
    public class AgentB_Tests
    {
        [Fact]
        public async Task RespondAsync_StoresStartToken_WhenInputNull()
        {
            var memory = new InMemoryMemoryService();
            var llm = new Mock<IAzureOpenAIService>();
            llm.Setup(l => l.GenerateChatReplyAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync("Ignored");

            var agent = new AgentB(memory, llm.Object);

            var result = await agent.RespondAsync(null);

            var stored = await memory.GetAllAsync();
            Assert.Contains("<start>", stored);
            Assert.Contains("INITIATION COMPLETE", result);
        }

        [Fact]
        public async Task RespondAsync_UsesRoboticPrompt_WhenInputProvided()
        {
            var memory = new InMemoryMemoryService();
            var llm = new Mock<IAzureOpenAIService>();

            llm.Setup(l =>
                l.GenerateChatReplyAsync(
                    It.Is<string>(s => s.Contains("robotic")), // personality check
                    "Ping"))
                .ReturnsAsync("ROBOT: OK");

            var agent = new AgentB(memory, llm.Object);

            var output = await agent.RespondAsync("Ping");

            Assert.Equal("ROBOT: OK", output);
            llm.VerifyAll();

            var stored = await memory.GetAllAsync();
            Assert.Contains("Ping", stored);
        }
    }
}