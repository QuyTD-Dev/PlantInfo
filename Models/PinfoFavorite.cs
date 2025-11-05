using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoFavorite
{
    public int EnduserId { get; set; }

    public int PlantId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual PinfoUser Enduser { get; set; } = null!;

    public virtual PinfoPlant Plant { get; set; } = null!;
}
