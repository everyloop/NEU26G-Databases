
RecreateDatabase();

AddCity("Stockholm", "Sverige");
AddCity("Göteborg", "Sverige");
AddCity("Malmö", "Sverige");
AddCity("Oslo", "Norge");
AddCity("Bergen", "Norge");

static void AddCity(string cityName, string countryName)
{
    using var db = new SQLiteContext();

    if (db.Cities.Any(c => c.Name == cityName && c.Country.Name == countryName)) return;

    var newCountry = db.Countries.FirstOrDefault(c => c.Name == countryName) 
        ?? new Country() { Name = countryName };

    var newCity = new City() { Name = cityName, Country = newCountry };

    db.Cities.Add(newCity);

    db.SaveChanges();
}

static void RecreateDatabase()
{
    using var db = new SQLiteContext();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
}
