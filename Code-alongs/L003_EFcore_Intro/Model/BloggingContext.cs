using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace L003_EFcore_Intro.Model;

internal class BloggingContext : DbContext
{
    public DbSet<Blog> Blogs { get; set; }
    public DbSet<Post> Posts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = @"localhost\MSSQLSERVER01",
            InitialCatalog = "BlogDB",
            IntegratedSecurity = true,
            TrustServerCertificate = true
        };

        var connectionString = connectionStringBuilder.ConnectionString;

        //string connectionString = @"Server=localhost\MSSQLSERVER01;Database=BlogDB;Trusted_Connection=True;TrustServerCertificate=True;";
        
        optionsBuilder.UseSqlServer(connectionString);
    }
}

class Blog
{
    public int Id { get; set; }
    public string? Url { get; set; }
    public int? RatingNewName { get; set; }
    public List<Post> Posts { get; set; }
}

class Post
{
    public int PostId { get; set; }
    public string Author { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public int BlogId { get; set; }
    public Blog Blog { get; set; }
}
