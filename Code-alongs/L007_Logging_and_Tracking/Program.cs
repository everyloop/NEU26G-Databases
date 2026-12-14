

using L007_Logging_and_Tracking.Model;
using Microsoft.EntityFrameworkCore;

//RecreateDatabase();
//AddCountry("Sweden");
//AddCountry("Norway");
//AddCountry("Denmark");
//AddCountry("Finland");

UpdateDemo();


// Om man enbart ska hämta data och inte kommer använda sig av tracking-states för att
// uppdatera datat inom samma Context, så bör man använda sig av AsNoTracking().
static List<Country> GetAllCountries()
{
    using var db = new TrackingDemoContext();
    return db.Countries.AsNoTracking().Include(country => country.Cities).ToList();
}

static void UpdateDemo()
{
    using var db = new TrackingDemoContext();

    var countries = db.Countries.ToList();

    db.PrintChangeTrackerDebugInfo("Tracker status before change:");

    countries[0].Name = "Sweden1";
    countries[0].Name = "Sweden2";
    countries[0].Name = "Sweden3";
    countries[0].Name = "Sweden4";

    //countries[1].Population = 83463744;
    ////countries[3].Name = "Finland!!3287489";
    ////countries[3].Population = 44385754;

    //db.Countries.Remove(countries[2]);

    db.PrintChangeTrackerDebugInfo("Tracker status after change:");

    db.SaveChanges();

    db.PrintChangeTrackerDebugInfo("Tracker status after save:");

    countries[0].Name = "Sweden5";

    db.PrintChangeTrackerDebugInfo("Tracker status after another change:");

    db.SaveChanges();

    db.PrintChangeTrackerDebugInfo("Tracker status after last save:");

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
