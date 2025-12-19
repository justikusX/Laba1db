using System;
using System.Collections.Generic;

namespace Laba1db.Models;

public partial class Student
{
    public string CodeStud { get; set; } = null!;

    public int CodeGroup { get; set; }

    public string? Surname { get; set; }

    public string? Name { get; set; }

    public string? Lastname { get; set; }

    public string? Phone { get; set; }

    public DateOnly? Birthday { get; set; }

    public virtual Group CodeGroupNavigation { get; set; } = null!;

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();
}
