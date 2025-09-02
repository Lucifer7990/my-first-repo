using Microsoft.EntityFrameworkCore;

public class ItemDBContext : DbContext
{
    public ItemDBContext(DbContextOptions<ItemDBContext> options) : base(options) { }

    public DbSet<Item> Items { get; set; }
}

