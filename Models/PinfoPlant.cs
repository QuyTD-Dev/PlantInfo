using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoPlant
{
    public int PlantId { get; set; }

    public string ScientificName { get; set; } = null!;

    public string? CommonName { get; set; }

    public string? Description { get; set; }

    public string? Origin { get; set; }

    public string? TooltipText { get; set; }

    public bool IsActive { get; set; }

    public int? GrowthTypeId { get; set; }

    public int? TaxonomyId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual PinfoUser? CreatedByNavigation { get; set; }

    public virtual PinfoGrowthType? GrowthType { get; set; }

    public virtual ICollection<PinfoCareInstruction> PinfoCareInstructions { get; set; } = new List<PinfoCareInstruction>();

    public virtual ICollection<PinfoComment> PinfoComments { get; set; } = new List<PinfoComment>();

    public virtual ICollection<PinfoFavorite> PinfoFavorites { get; set; } = new List<PinfoFavorite>();

    public virtual ICollection<PinfoPlantImage> PinfoPlantImages { get; set; } = new List<PinfoPlantImage>();

    public virtual PinfoTaxonomy? Taxonomy { get; set; }

    public virtual ICollection<PinfoCategory> Categories { get; set; } = new List<PinfoCategory>();

    public virtual ICollection<PinfoDisease> Diseases { get; set; } = new List<PinfoDisease>();

    public virtual ICollection<PinfoTag> Tags { get; set; } = new List<PinfoTag>();
}
