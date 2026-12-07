

using L003_EFcore_Intro.Model;
using Microsoft.EntityFrameworkCore;

EnsureDatabaseIsDeleted();
EnsureDatabaseIsCreated();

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