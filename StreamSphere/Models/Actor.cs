using System;
using System.Collections.Generic;

namespace StreamSphere.Models;

public partial class Actor
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int LibraryId { get; set; }

    public virtual Library Library { get; set; } = null!;
}
