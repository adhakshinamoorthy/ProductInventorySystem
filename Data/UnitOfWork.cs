using ProductInventorySystem.Core;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly InventoryDbContext _context;

    public IRepository<InventoryItem> Inventory { get; private set; }

    public UnitOfWork(InventoryDbContext context)
    {
        _context = context;
        Inventory = new Repository<InventoryItem>(_context);
    }

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}