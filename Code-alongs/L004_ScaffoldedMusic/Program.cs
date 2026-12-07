

using L004_ScaffoldedMusic.Model;

using var db = new MusicContext();

List<Album> albums = db.Albums.Where(a => a.Title.StartsWith("The")).Take(10).ToList();

foreach (Album album in albums)
{
    Console.WriteLine(album.Title);
}