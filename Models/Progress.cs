using System;
using System.Collections.Generic;

namespace Laba1db.Models;

public partial class Progress
{
    public string CodeStud { get; set; } = null!;

    public int CodeSubject { get; set; }

    public int? Mark { get; set; }

    public DateOnly? DateExam { get; set; }

    public int? CodeLector { get; set; }

    public virtual Lector? CodeLectorNavigation { get; set; }

    public virtual Student CodeStudNavigation { get; set; } = null!;

    public virtual Subject CodeSubjectNavigation { get; set; } = null!;
}
