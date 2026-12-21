--select * from music.artists order by name

select 
	a.AlbumId as 'Id',
	a.Title as 'Album',
	(
		select
			t.Name as 'Title',
			g.Name as 'Genre',
			t.Composer,
			t.Bytes as 'MetaData.Bytes',
			t.Milliseconds as 'MetaData.Milliseconds',
			m.Name as 'MetaData.MediaType'
		from
			music.tracks t
			join music.genres g on g.GenreId = t.GenreId
			join music.media_types m on m.MediaTypeId = t.MediaTypeId
		where
			t.AlbumId = a.AlbumId
		for json path
	) as 'Tracks'
	
from 
	music.albums a
where 
	a.ArtistId = 90
for json path

