using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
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

        optionsBuilder
            .UseSqlServer(connectionString)
            .LogTo(
                MyLogger, 
                new[] { DbLoggerCategory.Database.Name }, 
                LogLevel.Information,
                DbContextLoggerOptions.Level | DbContextLoggerOptions.LocalTime
            );
    }

    private void MyLogger(string message)
    {
        var lines = message.Split('\n');

        Console.WriteLine();

        for (int i = 0; i < lines.Length; i++)
        {
            if (i == 0) Console.ForegroundColor = ConsoleColor.Blue;
            if (i == 1) Console.ForegroundColor = ConsoleColor.DarkGray;
            if (i == 2) Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine(lines[i]);
        }

        Console.ResetColor();
        Console.WriteLine();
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
