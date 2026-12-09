using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace L005_ModelConfiguration.Model;

internal class ConfigDemoContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = new SqlConnectionStringBuilder()
        {
            DataSource = @"localhost\MSSQLSERVER01",
            InitialCatalog = "ConfigDemoDB",
            IntegratedSecurity = true,
            TrustServerCertificate = true
        }.ToString();

        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .ToTable("Skolbarn", schema: "Skola")
            .Ignore(s => s.Email);
            //.HasKey(s => s.FirstName);

        modelBuilder.Entity<Student>().Property(s => s.LastName)
            .HasColumnName("Efternamn")
            .HasColumnType("varchar(200)");
    }
}

