using Microsoft.EntityFrameworkCore;
using PowerGridApp.Components;
using PowerGridApp.Dal;
using PowerGridApp.Interfaces;

namespace PowerGridApp.Repositories
{
    public class ConsumerRepository : IConsumerRepository
    {
        private readonly PowerGridIdtyDbContext _context;

        public ConsumerRepository(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Consumer>> GetAllAsync() =>
            await _context.Consumers.ToListAsync();

        public async Task<Consumer?> GetByIdAsync(int? id) =>
            await _context.Consumers.FirstOrDefaultAsync(m => m.ConsumerId == id);

        public async Task AddAsync(Consumer consumer) =>
            await _context.Consumers.AddAsync(consumer);

        public async Task UpdateAsync(Consumer consumer) =>
            _context.Update(consumer);

        public async Task DeleteAsync(int id)
        {
            var consumer = await _context.Consumers.FindAsync(id);
            if (consumer != null) _context.Consumers.Remove(consumer);
        }

        public bool Exists(int id) =>
            _context.Consumers.Any(e => e.ConsumerId == id);

        public async Task SaveAsync() =>
            await _context.SaveChangesAsync();
    }
}