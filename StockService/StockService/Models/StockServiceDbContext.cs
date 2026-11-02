using Microsoft.EntityFrameworkCore;

namespace StockService.Models
{
    public class StockServiceDbContext : DbContext
    {
        public StockServiceDbContext(DbContextOptions<StockServiceDbContext> options) : base(options)
        {
        }
        public DbSet<OrderInbox> OrderInboxes { get; set; }
    }
}
