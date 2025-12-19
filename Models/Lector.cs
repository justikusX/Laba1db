using System;
using System.Collections.Generic;

namespace Laba1db.Models;

public partial class Lector
{
    public int CodeLector { get; set; }

    public string? NameLector { get; set; }

    public string? Post { get; set; }

    public string? Science { get; set; }

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
