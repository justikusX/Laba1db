using System;
using System.Collections.Generic;

namespace Laba1db.Models;

public partial class Subject
{
    public int CodeSubject { get; set; }

    public string? NameSubject { get; set; }

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
