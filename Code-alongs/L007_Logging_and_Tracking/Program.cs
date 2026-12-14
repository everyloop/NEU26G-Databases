

using L007_Logging_and_Tracking.Model;

using var db = new TrackingDemoContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();