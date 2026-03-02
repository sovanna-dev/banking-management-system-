using BankingAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BankingAPI.Data
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(DbContextOptions<BankingDbContext> options)
            : base(options) { }

        // This connects to your MySQL "users" table
        public DbSet<User> Users { get; set; }
    }
}