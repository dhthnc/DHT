using DHT.Models;
using Microsoft.EntityFrameworkCore;

namespace DHT.Data
{
    public class TriDbContext : DbContext
    {
        public TriDbContext(DbContextOptions<TriDbContext> options) : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
    }
}
