

using L003_EFcore_Intro.Model;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

//EnsureDatabaseIsDeleted();
//EnsureDatabaseIsCreated();

//List<Blog> blogs = GetBlogs(printSQL: true);

//foreach (Blog blog in blogs)
//{
//    Console.WriteLine($"{blog.Url}, Rating: {blog.Rating}");
//}

Blog blog = GetBlog("hejsan", printSQL: true);

Console.WriteLine($"{blog.Url}, Rating: {blog.RatingNewName}");


CreateBlog("myblog.com/newblog", rating: 1);

static Blog GetBlog(string searchString, bool printSQL = false)
{
    using var db = new BloggingContext();

    var query = db.Blogs.Where(b => b.Url.Contains(searchString));

    if (printSQL)
    {
        Console.WriteLine(query.ToQueryString());
        Console.WriteLine();
    }

    return query.FirstOrDefault() ?? new Blog() { Url = "myblog.com/default", RatingNewName = 5 };
}

static void CreateBlog(string url, int rating = 5)
{
    var newBlog = new Blog() { Url = url, RatingNewName = rating };

    using var db = new BloggingContext();

    db.Blogs.Add(newBlog);

    db.SaveChanges();
}

static List<Blog> GetBlogs(bool printSQL = false)
{
    using var db = new BloggingContext();
    var query = db.Blogs
        .Where(b => b.Url.StartsWith("my"))
        .OrderByDescending(b => b.RatingNewName)
        .Take(1);

    if (printSQL)
    {
        Console.WriteLine(query.ToQueryString());
        Console.WriteLine();
    }

    return query.ToList();
}

static void EnsureDatabaseIsCreated()
{
    using var db = new BloggingContext();
    db.Database.EnsureCreated();
}

static void EnsureDatabaseIsDeleted()
{
    using var db = new BloggingContext();
    db.Database.EnsureDeleted();
}