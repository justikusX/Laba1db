using System;
using System.Collections.Generic;

namespace Laba1db.Models;

public partial class Group
{
    public int CodeGroup { get; set; }

    public string NameGroup { get; set; } = null!;

    public string NameSpeciality { get; set; } = null!;

    public int NumCourse { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
