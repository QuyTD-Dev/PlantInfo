using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoSearchHistory
{
    public int SearchId { get; set; }

    public int EnduserId { get; set; }

    public string Keyword { get; set; } = null!;

    public DateTime SearchedAt { get; set; }

    public virtual PinfoUser Enduser { get; set; } = null!;
}
