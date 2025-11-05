using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoCareInstruction
{
    public int InstructionId { get; set; }

    public int PlantId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual PinfoPlant Plant { get; set; } = null!;
}
