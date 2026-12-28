namespace PowerGridApp.Interfaces
{
    public interface IAdminRepository
    {
        Task<int> GetTotalConsumersCountAsync();
        Task<int> GetActiveMetersCountAsync();
        Task<int> GetPendingBillsCountAsync();
        Task<int> GetActiveOutagesCountAsync();
        Task<decimal> GetTotalRevenueAsync();
    }
}