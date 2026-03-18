using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgentHelloWorld.Services
{
    public class InMemoryMemoryService : IMemoryService
    {
        private readonly List<string> _store = new List<string>();

        public Task AddAsync(string item)
        {
            _store.Add(item);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<string>> GetAllAsync()
        {
            return Task.FromResult((IReadOnlyList<string>)_store.AsReadOnly());
        }
    }
}