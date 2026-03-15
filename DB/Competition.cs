using System;
using System.Collections.Generic;

namespace практикаПроиз.DB;

public partial class Competition
{
    public int CompetitionId { get; set; }

    public string CompetitionName { get; set; } = null!;

    public int? SportId { get; set; }

    public DateTime? CompetitionDate { get; set; }

    public string? Location { get; set; }

    public virtual ICollection<Result> Results { get; set; } = new List<Result>();

    public virtual Sport? Sport { get; set; }
}
