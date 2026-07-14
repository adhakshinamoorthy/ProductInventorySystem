using Microsoft.EntityFrameworkCore;
using ProductInventorySystem.Data;
using ProductInventorySystem.Models;

Console.WriteLine("--- 📦 .NET 10 / C# 14 Repository & Unit of Work System --- \n");

// 1. Context initialization
var options = new DbContextOptionsBuilder<InventoryDbContext>()
    .UseInMemoryDatabase("InventoryDb")
    .Options;

using var dbContext = new InventoryDbContext(options);

// 2. Business Flow executing via Unit of Work
using (var unitOfWork = new UnitOfWork(dbContext))
{
    // Add items safely abstracting DB interactions
    await unitOfWork.Inventory.AddAsync(new InventoryItem { SKU = "SKU-LAPTOP-01", Quantity = 50 });
    await unitOfWork.Inventory.AddAsync(new InventoryItem { SKU = "SKU-MONITOR-02", Quantity = 120 });

    // Save everything in a single database transaction context
    await unitOfWork.CompleteAsync();
    Console.WriteLine("[Database] Initial stock quantities securely saved.");
}

// 3. Simulating a stock adjustments workflow
using (var updateContext = new UnitOfWork(dbContext))
{
    var item = await updateContext.Inventory.GetByIdAsync(1);
    if (item is not null)
    {
        Console.WriteLine($"[Current Stock] {item.SKU} has {item.Quantity} items.");

        // Adjust quantity (Triggers C# 14 field property validation rules)
        item.Quantity -= 5;

        await updateContext.CompleteAsync();
        Console.WriteLine($"[Updated Stock] Deducted stock successfully. New count: {item.Quantity}");
    }
}