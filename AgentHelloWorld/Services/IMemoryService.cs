using System.Collections.Generic;
using System.Threading.Tasks;


namespace AgentHelloWorld.Services
{
    public interface IMemoryService
    {
        Task AddAsync(string item);
        Task<IReadOnlyList<string>> GetAllAsync();
    }
}