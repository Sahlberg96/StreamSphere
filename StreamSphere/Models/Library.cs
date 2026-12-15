using System;
using System.Collections.Generic;

namespace StreamSphere.Models;

public partial class Library
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateOnly ReleaseYear { get; set; }

    public int CategoryId { get; set; }

    public int TypeId { get; set; }

    public virtual ICollection<Actor> Actors { get; set; } = new List<Actor>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Series> Series { get; set; } = new List<Series>();

    public virtual Type Type { get; set; } = null!;
}
