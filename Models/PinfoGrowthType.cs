using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoGrowthType
{
    public int GrowthTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<PinfoPlant> PinfoPlants { get; set; } = new List<PinfoPlant>();
}
