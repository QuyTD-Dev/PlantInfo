using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoComment
{
    public int CommentId { get; set; }

    public int PlantId { get; set; }

    public int EnduserId { get; set; }

    public int? Rating { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual PinfoUser Enduser { get; set; } = null!;

    public virtual PinfoPlant Plant { get; set; } = null!;
}
