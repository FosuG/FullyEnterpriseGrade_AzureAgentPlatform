using AgentHelloWorld.Agents;
using AgentHelloWorld.Services;
using Moq;
using Xunit;

namespace AgentHelloWorld.Tests.Unit
{
    public class AgentA_Tests
    {
        [Fact]
        public async Task RespondAsync_StoresStartToken_WhenInputNull()
        {
            // Arrange
            var memory = new InMemoryMemoryService();
            var llm = new Mock<IAzureOpenAIService>();
            llm.Setup(l => l.GenerateChatReplyAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync("Ignored");

            var agent = new AgentA(memory, llm.Object);

            // Act
            var result = await agent.RespondAsync(null);

            // Assert
            var stored = await memory.GetAllAsync();
            Assert.Contains("<start>", stored);
            Assert.Contains("Hi there", result); // Friendly init message
        }

        [Fact]
        public async Task RespondAsync_CallsLLM_WhenInputProvided()
        {
            // Arrange
            var memory = new InMemoryMemoryService();
            var llm = new Mock<IAzureOpenAIService>();
            llm.Setup(l => l.GenerateChatReplyAsync(It.IsAny<string>(), "Hello"))
                .ReturnsAsync("Friendly reply!");

            var agent = new AgentA(memory, llm.Object);

            // Act
            var output = await agent.RespondAsync("Hello");

            // Assert
            Assert.Equal("Friendly reply!", output);
            llm.Verify(l => l.GenerateChatReplyAsync(
                It.Is<string>(s => s.Contains("joyful")), // system prompt personality check
                "Hello"), Times.Once);

            var stored = await memory.GetAllAsync();
            Assert.Contains("Hello", stored);
        }
    }
}
