

using L007_Logging_and_Tracking.Model;
using Microsoft.EntityFrameworkCore;

//AddCountry("Sweden");
//AddCountry("Norway");
//AddCountry("Denmark");
//AddCountry("Finland");

//UpdateDemo();

//RecreateDatabase();
//AddCity("Stockholm", "Sweden");
//AddCity("Stockholm", "Spain");
//AddCity("Stockholm", "Sweden");
//AddCity("Göteborg", "Sweden");
//AddCity("Malmö", "Sweden");
//AddCity("Madrid", "Spain");
//AddCity("Barcelona", "Spain");

Country? myCountry = GetCountryByName("Spain?");

myCountry.Name = "Spain##";

SaveCountry(myCountry);

Console.WriteLine();

static void SaveCountry(Country country)
{
    using var db = new TrackingDemoContext();

    // Add / Update / Remove / Attach start tracking (with given state) and traverse the object graph
    // (i.e they walk navigation properties and attach relatated entities.
    db.Countries.Attach(country);

    // Set tracking state of root entity only (does NOT affect children)
    //db.Entry(country).State = EntityState.Modified;

    // Mark a single propery on the root entity as Modified
    db.Entry(country).Property(c => c.Name).IsModified = true;

    db.PrintChangeTrackerDebugInfo();

    db.SaveChanges();
}

static Country? GetCountryByName(string name)
{
    using var db = new TrackingDemoContext();
    return db.Countries.AsNoTracking().Include(c => c.Cities).FirstOrDefault(c => c.Name == name);
}

static void RemoveCityById(int id)
{
    using var db = new TrackingDemoContext();

    //City city = db.Cities.Where(c => c.Id == id).FirstOrDefault();

    City? city = db.Cities.FirstOrDefault(c => c.Id == id);

    if (city is null) return;

    db.Cities.Remove(city);

    db.PrintChangeTrackerDebugInfo();

    db.SaveChanges();
}



static void AddCity(string cityName, string countryName)
{
    using var db = new TrackingDemoContext();

    if (db.Cities.Any(city => city.Name == cityName && city.Country.Name == countryName)) return;

    Country country = db.Countries.FirstOrDefault(c => c.Name == countryName) 
                        ?? new Country() { Name = countryName };

    var city = new City() { Name = cityName, Country = country };

    db.Cities.Add(city);

    db.PrintChangeTrackerDebugInfo();

    db.SaveChanges();

}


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
