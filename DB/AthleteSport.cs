using System;
using System.Collections.Generic;

namespace практикаПроиз.DB;

public partial class AthleteSport
{
    public int AthleteSportId { get; set; }

    public int? AthleteId { get; set; }

    public int? SportId { get; set; }

    public decimal? BestResult { get; set; }

    public DateOnly? BestResultDate { get; set; }

    public virtual Athlete? Athlete { get; set; }

    public virtual Sport? Sport { get; set; }
}
