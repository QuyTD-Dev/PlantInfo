using System;
using System.Collections.Generic;
using PlantInfo.Pages.Admin.Plants;

namespace PlantInfo.Models;

public partial class PinfoDisease : INameEntity
{
    public int DiseaseId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<PinfoPlant> Plants { get; set; } = new List<PinfoPlant>();
}
