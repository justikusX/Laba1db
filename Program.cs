using Laba1db.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
///////////////////////////////////////////////////67
//using (var context = new SchoolContext())
//{
//    var lectors = context.Lectors
//        .OrderBy(l => l.Post)          // по должности ↑
//        .ThenByDescending(l => l.Science) // по ученой степени ↓
//        .Select(l => new
//        {
//            Name = l.NameLector,
//            Post = l.Post,
//            Science = l.Science
//        })
//        .ToList();

//    foreach (var l in lectors)
//    {
//        Console.WriteLine($"{l.Name} | {l.Post} | {l.Science}");
//    }
//}


////////////////////////////////////////////////////72
//using var context = new SchoolContext();

//var result = await context.Progresses
//    .Where(p => p.DateExam != null)
//    .Join(context.Lectors,
//        p => p.CodeLector,
//        l => l.CodeLector,
//        (p, l) => new { p.DateExam, l.NameLector })
//    .Distinct()
//    .OrderBy(x => x.DateExam)
//    .ThenBy(x => x.NameLector)
//    .ToListAsync();

//foreach (var row in result)
//{
//    Console.WriteLine($"{row.DateExam:yyyy-MM-dd} | {row.NameLector}");
//}

//77

//using var context = new SchoolContext();

//var lectors = context.Lectors
//    .Where(l => l.Science != "д.т.н." || l.Science == null)
//    .Select(l => new
//    {
//        Name = l.NameLector,
//        Post = l.Post
//    })
//    .ToList();

//foreach (var l in lectors)
//{
//    Console.WriteLine($"{l.Name} — {l.Post}");
//}

//82


//using var context = new SchoolContext();

//var students = context.Students
//    .Where(s =>
//        s.Phone != null &&
//        string.Compare(s.Phone, "220000") >= 0 &&
//        string.Compare(s.Phone, "226666") <= 0)
//    .Select(s => new
//    {
//        s.Surname,
//        s.Name,
//        s.Lastname,
//        s.Phone
//    })
//    .ToList();

//foreach (var s in students)
//{
//    Console.WriteLine($"{s.Surname} {s.Name} {s.Lastname} — {s.Phone}");
//}

//87

//using var context = new SchoolContext();

//var subjects = context.Subjects
//    .Where(s => s.NameSubject != null && s.NameSubject.StartsWith("М"))
//    .Select(s => s.NameSubject)
//    .ToList();

//foreach (var name in subjects)
//{
//    Console.WriteLine(name);
//}

//92

//using var context = new SchoolContext();

//var dateFrom = new DateOnly(1976, 1, 1);
//var dateTo = new DateOnly(1978, 1, 1);

//var groups = context.Students
//    .Where(s => s.Birthday >= dateFrom && s.Birthday <= dateTo)
//    .Select(s => new
//    {
//        s.CodeGroup,
//        s.CodeStud
//    })
//    .AsEnumerable() // дальше фильтруем по коду на стороне C#
//    .Where(x =>
//    {
//        if (x.CodeStud == null) return false;

//        // вариант 1: "10"
//        if (int.TryParse(x.CodeStud, out var num))
//            return num >= 10 && num <= 150;

//        // вариант 2: "ST-001"
//        var cleaned = x.CodeStud.Replace("ST-", "");
//        return int.TryParse(cleaned, out num) && num >= 10 && num <= 150;
//    })
//    .Select(x => x.CodeGroup)
//    .Distinct()
//    .Join(context.Groups,
//        codeGroup => codeGroup,
//        g => g.CodeGroup,
//        (codeGroup, g) => new { g.NameGroup, g.NumCourse })
//    .Distinct()
//    .OrderBy(x => x.NameGroup)
//    .ThenBy(x => x.NumCourse)
//    .ToList();

//foreach (var g in groups)
//{
//    Console.WriteLine($"{g.NameGroup} — {g.NumCourse}");
//}

//97



//using var context = new SchoolContext();

//var lectors = context.Lectors
//    .Where(l => l.Date_ != null)
//    .Select(l => new
//    {
//        l.NameLector,
//        l.Science,
//        WorkYears = DateOnly.FromDateTime(DateTime.Now).Year - l.Date_.Value.Year
//    })
//    .ToList();

//foreach (var l in lectors)
//{
//    Console.WriteLine($"{l.NameLector} | {l.Science} | {l.WorkYears} лет");
//}


//102



//using var context = new SchoolContext();

//// 1) Находим максимальный средний балл
//var maxAvg = context.Progresses
//    .Where(p => p.Mark != null)
//    .GroupBy(p => p.CodeStud)
//    .Select(g => g.Average(x => (double)x.Mark!.Value))
//    .Max();

//// 2) Берём студентов, у которых средний балл == maxAvg
//var bestStudents = context.Progresses
//    .Where(p => p.Mark != null)
//    .GroupBy(p => p.CodeStud)
//    .Select(g => new
//    {
//        CodeStud = g.Key,
//        Avg = g.Average(x => (double)x.Mark!.Value)
//    })
//    .Where(x => x.Avg == maxAvg)
//    .Join(context.Students,
//        x => x.CodeStud,
//        s => s.CodeStud,
//        (x, s) => new { s.Surname, s.Name, Avg = x.Avg })
//    .ToList();

//foreach (var s in bestStudents)
//{
//    Console.WriteLine($"{s.Surname} {s.Name} — средний балл: {s.Avg:F2}");
//}


//107



//using var context = new SchoolContext();


//string Phone_begin = "220000";
//string Phone_end = "226666";

//var students = context.Students
//    .Where(s =>
//        s.Phone != null &&
//        string.Compare(s.Phone, Phone_begin) >= 0 &&
//        string.Compare(s.Phone, Phone_end) <= 0)
//    .Select(s => new
//    {
//        s.Surname,
//        s.Name,
//        s.Lastname,
//        s.Phone
//    })
//    .ToList();

//foreach (var s in students)
//{
//    Console.WriteLine($"{s.Surname} {s.Name} {s.Lastname} — {s.Phone}");
//}


//112


//using var context = new SchoolContext();

//var q =
//    from A in context.Students
//    join B in context.Progresses on A.CodeStud equals B.CodeStud
//    join C in context.Lectors on B.CodeLector equals C.CodeLector
//    select new
//    {
//        A.Surname,
//        A.Name,
//        C.NameLector,
//        C.CodeLector,
//        Estimate = B.Mark
//    };

//var result = q.ToList();

//foreach (var row in result)
//{
//    Console.WriteLine($"{row.Surname} {row.Name} | {row.NameLector} ({row.CodeLector}) | {row.Estimate}");
//}


//117


//using var context = new SchoolContext();

//
//var maxDate = context.Progresses
//    .Where(p => p.DateExam != null)
//    .Max(p => p.DateExam);

//
//var result = context.Progresses
//    .Where(p => p.DateExam == maxDate)
//    .Join(context.Students,
//        p => p.CodeStud,
//        s => s.CodeStud,
//        (p, s) => new
//        {
//            Progress = p,      // все поля Progress
//            s.Surname,
//            s.Name
//        })
//    .ToList();

//foreach (var row in result)
//{
//    var p = row.Progress;
//    Console.WriteLine($"{row.Surname} {row.Name} | {p.CodeStud} | {p.CodeSubject} | {p.Mark} | {p.DateExam:yyyy-MM-dd}");
//}

//122


//using var context = new SchoolContext();

//// текущая дата
//DateTime today = DateTime.Today;

//// проверка: 1 сентября
//if (today.Month == 9 && today.Day == 1)
//{
//    var groups = context.Groups.ToList();

//    foreach (var g in groups)
//    {
//        g.NumCourse += 1;
//    }

//    context.SaveChanges();
//    Console.WriteLine("Номер курса у всех групп увеличен на 1.");
//}
//else
//{
//    Console.WriteLine("Сегодня не 1 сентября — обновление не выполнено.");
//}


//127


//using var context = new SchoolContext();

//// MAX(Code_lector) + 1 (если таблица пустая — будет 1)
//int nextCode = (context.Lectors.Max(l => (int?)l.CodeLector) ?? 0) + 1;

//var newLector = new Lector
//{
//    CodeLector = nextCode,
//    NameLector = "Петров Савелий Яковлевич",
//    Science = "к.т.н.",
//    Post = null // если должность не задана — оставим NULL
//};

//context.Lectors.Add(newLector);
//context.SaveChanges();

//Console.WriteLine($"Добавлен преподаватель: Code_lector={nextCode}");
