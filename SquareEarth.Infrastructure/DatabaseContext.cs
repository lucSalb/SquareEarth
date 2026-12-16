using Microsoft.EntityFrameworkCore;
using SquareEarth.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SquareEarth.Infrastructure
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PointModel>()
                        .HasIndex(p => new { p.X, p.Y })
                        .IsUnique(); 

            base.OnModelCreating(modelBuilder);
        }
    }
}
