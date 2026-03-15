using System;
using System.Collections.Generic;

namespace практикаПроиз.DB;

public partial class Athlete
{
    public int AthleteId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? Patronymic { get; set; }

    public int? BirthYear { get; set; }

    public string? Team { get; set; }

    public string? SportRank { get; set; }

    public virtual ICollection<AthleteSport> AthleteSports { get; set; } = new List<AthleteSport>();

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();
}
