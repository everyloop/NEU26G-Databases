using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace L007_Logging_and_Tracking.Model;

internal class TrackingDemoContext : DbContext
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = new SqlConnectionStringBuilder()
        {
            DataSource = @"localhost\MSSQLSERVER01",
            InitialCatalog = "TrackingDemoDB",
            IntegratedSecurity = true,
            TrustServerCertificate = true
        }.ToString();

        optionsBuilder.UseSqlServer(connectionString);
    }
}

class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int? Population { get; set; }
    public List<City> Cities { get; set; } = new List<City>();
}

class City
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public Country Country { get; set; } = new Country();
}
