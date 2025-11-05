using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class AuditLog
{
    public int LogId { get; set; }

    public string TableName { get; set; } = null!;

    public int RecordId { get; set; }

    public string Action { get; set; } = null!;

    public string? ChangedData { get; set; }

    public DateTime ChangedAt { get; set; }

    public int? ChangedBy { get; set; }

    public virtual PinfoUser? ChangedByNavigation { get; set; }
}
