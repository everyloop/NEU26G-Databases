-- B+-träd

select index_id, name, type_desc
from sys.indexes
where object_id = object_id('DemoData_pk_indexB');
-- index_id 0 = heap
-- index_id 1 = clustered index
-- index_id 2..n = non-clustered index
--
-- index_depth = antal nivåer
-- index_level 0 = leaf level
-- högsta index_level = root level
-- page_count = antal pages på nivån
-- record_count = antal poster på nivån

select
    index_id,
    index_depth,
    index_level,
    page_count,
    record_count,
    avg_page_space_used_in_percent
from sys.dm_db_index_physical_stats(
    db_id(),
    object_id('DemoData_pk_indexB'),
    null,
    null,
    'DETAILED'
)
order by index_id, index_level desc;


-- Clustered Index Seek
select *
from DemoData_pk_indexB
where a = 435634;

-- Nonclustered Index Seek
select a, b
from DemoData_pk_indexB
where b = 435634;

-- Nonclustered Index Seek + Key Lookup
select a, b, c
from DemoData_pk_indexB
where b = 435634;