using ProductInventorySystem.Models;

namespace ProductInventorySystem.Core;

public interface IUnitOfWork : IDisposable
{
    IRepository<InventoryItem> Inventory { get; }
    Task<int> CompleteAsync(); // Saves all changes across all repositories at once
}