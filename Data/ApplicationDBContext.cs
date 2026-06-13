using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> dbContextOptions)
            : base(dbContextOptions)
        {
            
        }

        // 🛠️ Pluralized and cleaned of all duplicate lines
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments { get; set; } 
    }
}