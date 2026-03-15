using System;
using System.Collections.Generic;

namespace практикаПроиз.DB;

public partial class Sport
{
    public int SportId { get; set; }

    public string SportName { get; set; } = null!;

    public string UnitOfMeasure { get; set; } = null!;

    public decimal? WorldRecord { get; set; }

    public DateOnly? WorldRecordDate { get; set; }

    public string? WorldRecordHolder { get; set; }

    public virtual ICollection<AthleteSport> AthleteSports { get; set; } = new List<AthleteSport>();

    public virtual ICollection<Competition> Competitions { get; set; } = new List<Competition>();
}
