using System;
using System.Collections.Generic;

namespace PlantInfo.Models;

public partial class AspNetUserLogin
{
    public string LoginProvider { get; set; } = null!;

    public string ProviderKey { get; set; } = null!;

    public string? ProviderDisplayName { get; set; }

    public int UserId { get; set; }

    public virtual PinfoUser User { get; set; } = null!;
}
