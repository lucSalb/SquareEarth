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
                        .HasKey(p => new { p.ListId, p.X, p.Y });

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<PointModel> PointsTable { get; set; }
        public DbSet<PointsListModel> PointsListTable { get; set; }
    }
}
