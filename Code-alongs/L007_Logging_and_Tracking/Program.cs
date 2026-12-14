

using L007_Logging_and_Tracking.Model;

//RecreateDatabase();
//AddCountry("Sweden");
//AddCountry("Norway");
//AddCountry("Denmark");
//AddCountry("Finland");

UpdateDemo();

static void UpdateDemo()
{
    using var db = new TrackingDemoContext();

    var countries = db.Countries.ToList();

    countries[0].Name = "Sweden!!";

    db.ChangeTracker.DetectChanges();

    db.SaveChanges();
}

static void AddCountry(string countryName)
{
    using var db = new TrackingDemoContext();

    Country newCountry = new Country() { Name = countryName };

    db.Countries.Add(newCountry);

    db.SaveChanges();
}

static void RecreateDatabase()
{
    using var db = new TrackingDemoContext();

    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
}
