declare @playlist varchar(max) = 'Heavy Metal Classic';

select
	g.Name as 'Genre',
	art.Name as 'Artist',
	alb.Title as 'Album',
	t.name as 'Track',
	t.Milliseconds as 'Length',
	t.Milliseconds / 60000 as 'Minutes',
	concat(t.Milliseconds / 60000, ':', right('0' + cast((t.Milliseconds % 60000) / 1000 as varchar), 2)) as 'length',
	format((t.Milliseconds / 60000), '00') + ':' + format((t.Milliseconds % 60000 / 1000), '00') as 'Length',
	format(dateadd(millisecond, t.Milliseconds, 0), 'mm:ss') as 'lenght',
	cast(t.Bytes / power(1024.0, 2) as decimal(10, 1)) as 'Size',
	format(t.Bytes / power(1024.0, 2), 'f1') as 'Size',
	isnull(t.Composer, '-') as 'Composer'
from
	music.tracks t
	join music.genres g on t.GenreId = g.GenreId
	join music.albums alb on t.AlbumId = alb.AlbumId
	join music.artists art on art.ArtistId = alb.ArtistId
	join music.playlist_track pt on pt.TrackId = t.TrackId
	join music.playlists p on p.PlaylistId = pt.PlaylistId
where
	p.Name = @playlist



--select dateadd(second, 323, 0)
