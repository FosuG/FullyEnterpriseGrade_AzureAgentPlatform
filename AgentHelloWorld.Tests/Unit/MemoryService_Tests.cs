using AgentHelloWorld.Services;
using Xunit;

namespace AgentHelloWorld.Tests.Unit
{
    public class MemoryService_Tests
    {
        [Fact]
        public async Task Memory_Adds_And_Retrieves_Items()
        {
            var memory = new InMemoryMemoryService();

            await memory.AddAsync("One");
            await memory.AddAsync("Two");

            var items = await memory.GetAllAsync();

            Assert.Equal(2, items.Count);
            Assert.Equal("One", items[0]);
            Assert.Equal("Two", items[1]);
        }
    }
}