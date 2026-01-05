using Microsoft.EntityFrameworkCore;
using MyCompany.CustomerSupport.Models;
using System;

namespace MyCompany.CustomerSupport.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<CustomerAppeal> CustomerAppeals { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerAppeal>(entity =>
            {
                entity.ToTable("CustomerAppeals");

                entity.Property(e => e.CustomerName)
                      .HasMaxLength(200)
                      .IsRequired();

                entity.Property(e => e.PhoneNumber)
                      .HasMaxLength(20);

                entity.Property(e => e.IssueDescription)
                      .HasColumnType("nvarchar(max)")
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasMaxLength(50)
                      .HasDefaultValue("New")
                      .IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()")
                      .IsRequired();

                // Ensure allowed values in model as well
                entity.HasCheckConstraint("CK_CustomerAppeals_Status",
                    "Status IN (N'New', N'In Treatment', N'Closed')");
            });
        }
    }
}