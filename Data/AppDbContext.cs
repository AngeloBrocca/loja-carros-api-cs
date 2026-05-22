using Microsoft.EntityFrameworkCore;
using LojaCarrosApi.Models;

namespace LojaCarrosApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Carro> Carros { get; set; }
    }
}