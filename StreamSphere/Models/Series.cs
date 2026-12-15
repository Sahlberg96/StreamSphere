using System;
using System.Collections.Generic;

namespace StreamSphere.Models;

public partial class Series
{
    public int Id { get; set; }

    public int LibraryId { get; set; }

    public virtual ICollection<Episode> Episodes { get; set; } = new List<Episode>();

    public virtual Library Library { get; set; } = null!;
}
