using PowerGridApp.Components;

namespace PowerGridApp.Interfaces
{
    public interface IConsumerRepository
    {
        Task<IEnumerable<Consumer>> GetAllAsync();
        Task<Consumer?> GetByIdAsync(int? id);
        Task AddAsync(Consumer consumer);
        Task UpdateAsync(Consumer consumer);
        Task DeleteAsync(int id);
        bool Exists(int id);
        Task SaveAsync();
    }
}