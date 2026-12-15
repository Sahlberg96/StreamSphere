using System;
using System.Collections.Generic;

namespace StreamSphere.Models;

public partial class Episode
{
    public int Id { get; set; }

    public int EpisodeNumber { get; set; }

    public int SeasonNumber { get; set; }

    public DateOnly ReleaseYear { get; set; }

    public int SerieId { get; set; }

    public virtual Series Serie { get; set; } = null!;
}
