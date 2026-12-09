

using L004_ScaffoldedMusic.Model;
using Microsoft.EntityFrameworkCore;

using var db = new MusicContext();

//var query = db.Albums
//   .Where(album => album.Title.StartsWith("The"))
//   .Take(10)
//   .Include(album => album.Tracks.Where(t => t.Milliseconds < 180000))
//   .ThenInclude(track => track.Genre)
//   .Include(album => album.Artist);

//Console.WriteLine(query.ToQueryString());
//Console.WriteLine();

//List<Album> albums = query.ToList();


Console.Write("Album search:");

var searchString = Console.ReadLine() ?? string.Empty;

List<Album> albums = db.Albums
    .Where(a => a.Title.Contains(searchString))
    .Take(20)
    .ToList();

// List<Track> track = db.Tracks.ToList();

//Album myAlbum = albums[0];

for (int i = 0; i < albums.Count; i++)
{
    Console.WriteLine($"{i}: {albums[i].Title}");
}

Console.Write("Select album (number):" );
string selectedAlbum = Console.ReadLine() ?? string.Empty;

if (Int32.TryParse(selectedAlbum, out int albumIndex))
{
    db.Entry(albums[albumIndex]).Collection(a => a.Tracks).Load();
}

foreach (Track track in albums[albumIndex].Tracks)
{
    Console.WriteLine(track.Name);
}