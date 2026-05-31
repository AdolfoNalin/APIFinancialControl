using APIFinancialContol.Controllers;
using APIFinancialContol.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace APIFinancialContol.Data
{
    public class APIFinancialControlDbContext : DbContext
    {
        public DbSet<User> User { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<Goals> Goals { get; set; }

        public APIFinancialControlDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
