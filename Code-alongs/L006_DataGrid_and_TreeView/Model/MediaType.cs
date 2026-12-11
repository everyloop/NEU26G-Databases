using System;
using System.Collections.Generic;

namespace L006_DataGrid_and_TreeView.Model;

public partial class MediaType
{
    public int MediaTypeId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Track> Tracks { get; set; } = new List<Track>();
}
