using Microsoft.EntityFrameworkCore;
using LojaCarros.App.Models;

namespace LojaCarros.App.Data
{
    public class AppDbContext : DbContext
    {

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Carro> Carros { get; set; }


        protected override void OnConfiguring(
            DbContextOptionsBuilder options)
        {
            options.UseSqlite(
                "Data Source=loja.db");
        }

    }
}