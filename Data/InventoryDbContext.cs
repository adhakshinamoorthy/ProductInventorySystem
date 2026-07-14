using Microsoft.EntityFrameworkCore;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
}