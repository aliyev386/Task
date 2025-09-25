using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Context
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-MA549F0\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=30;");
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<Authors> Authors { get; set; }


        
    }
}
