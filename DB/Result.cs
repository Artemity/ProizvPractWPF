using System;
using System.Collections.Generic;

namespace практикаПроиз.DB;

public partial class Result
{
    public int ResultId { get; set; }

    public int? AthleteId { get; set; }

    public int? CompetitionId { get; set; }

    public decimal? Result1 { get; set; }

    public int? Place { get; set; }

    public string? Notes { get; set; }

    public virtual Athlete? Athlete { get; set; }

    public virtual Competition? Competition { get; set; }
}
