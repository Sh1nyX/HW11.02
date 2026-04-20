using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication13.Models;

namespace WebApplication13.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}