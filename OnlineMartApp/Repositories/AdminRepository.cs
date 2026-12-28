using Microsoft.EntityFrameworkCore;
using PowerGridApp.Dal;
using PowerGridApp.Interfaces;
using PowerGridApp.Components;

namespace PowerGridApp.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly PowerGridIdtyDbContext _context;

        public AdminRepository(PowerGridIdtyDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalConsumersCountAsync() =>
            await _context.Consumers.CountAsync();

        public async Task<int> GetActiveMetersCountAsync() =>
            await _context.Meters.CountAsync();

        public async Task<int> GetPendingBillsCountAsync() =>
            await _context.Bills.CountAsync(b => b.PaymentStatus == PaymentStatus.PENDING);

        public async Task<int> GetActiveOutagesCountAsync() =>
            await _context.Outages.CountAsync(o => o.Status != OutageStatus.RESTORED);

        public async Task<decimal> GetTotalRevenueAsync() =>
            await _context.Bills
                .Where(b => b.PaymentStatus == PaymentStatus.PAID)
                .SumAsync(b => b.TotalAmount);
    }
}