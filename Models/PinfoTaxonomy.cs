using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoTaxonomy
{
    public int TaxonomyId { get; set; }

    public string? Kingdom { get; set; }

    public string? Phylum { get; set; }

    public string? Class { get; set; }

    public string? Order { get; set; }

    public string? Family { get; set; }

    public string? Genus { get; set; }

    public string? Species { get; set; }

    public virtual ICollection<PinfoPlant> PinfoPlants { get; set; } = new List<PinfoPlant>();
}
