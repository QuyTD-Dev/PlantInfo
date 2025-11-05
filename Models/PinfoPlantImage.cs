using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class PinfoPlantImage
{
    public int ImageId { get; set; }

    public int PlantId { get; set; }

    public string FilePath { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public int FileSize { get; set; }

    public DateTime UploadedAt { get; set; }

    public virtual PinfoPlant Plant { get; set; } = null!;
}
