using Microsoft.EntityFrameworkCore;
using StoreApi.Models;

namespace StoreApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Store> Stores => Set<Store>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial data (optional) for testing. Remove or adjust as needed.
            modelBuilder.Entity<Store>().HasData(
                new Store
                {
                    Id = 1,
                    NamaToko = "Toko Satu",
                    AlamatToko = "Jalan Merdeka No. 1",
                    Keterangan = "Toko pertama",
                    Latitude = -6.200000,
                    Longitude = 106.816666,
                    CreateDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Store
                {
                    Id = 2,
                    NamaToko = "Toko Dua",
                    AlamatToko = "Jalan Sudirman No. 10",
                    Keterangan = "Toko kedua",
                    Latitude = -6.210000,
                    Longitude = 106.817000,
                    CreateDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}