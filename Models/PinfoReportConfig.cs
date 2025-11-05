using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoReportConfig
{
    public int ReportId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string ConfigJson { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual PinfoUser? CreatedByNavigation { get; set; }
}
