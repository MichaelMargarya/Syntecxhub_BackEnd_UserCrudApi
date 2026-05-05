using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using UserManagement.Core.Entities;

namespace UserManagement.DataAccess.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; init; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().ToCollection("Users");
        }
    }
}
