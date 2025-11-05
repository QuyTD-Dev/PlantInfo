using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace PlantInfo.Models
{
    public class PinfoUser : IdentityUser<int>
    {
        public string Role { get; set; } = "enduser"; 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public virtual ICollection<PinfoComment> PinfoComments { get; set; } = new List<PinfoComment>();
        public virtual ICollection<PinfoFavorite> PinfoFavorites { get; set; } = new List<PinfoFavorite>();
        public virtual ICollection<PinfoPlant> PinfoPlants { get; set; } = new List<PinfoPlant>();
        public virtual ICollection<PinfoReportConfig> PinfoReportConfigs { get; set; } = new List<PinfoReportConfig>();
        public virtual ICollection<PinfoSearchHistory> PinfoSearchHistories { get; set; } = new List<PinfoSearchHistory>();
    }
}

// using System;
// using System.Collections.Generic;

// namespace PlantInfo.Models;

// public partial class PinfoUser
// {
//     public int UserId { get; set; }

//     public string Username { get; set; } = null!;

//     public string Password { get; set; } = null!;

//     public string Email { get; set; } = null!;

//     public string Role { get; set; } = null!;

//     public DateTime CreatedAt { get; set; }

//     public string? Normalizedusername { get; set; }

//     public string? Normalizedemail { get; set; }

//     public bool Emailconfirmed { get; set; }

//     public string? Securitystamp { get; set; }

//     public string? Concurrencystamp { get; set; }

//     public string? Phonenumber { get; set; }

//     public bool Phonenumberconfirmed { get; set; }

//     public bool Twofactorenabled { get; set; }

//     public DateTime? Lockoutend { get; set; }

//     public bool Lockoutenabled { get; set; }

//     public int Accessfailedcount { get; set; }

//     public virtual ICollection<AspNetUserClaim> AspNetUserClaims { get; set; } = new List<AspNetUserClaim>();

//     public virtual ICollection<AspNetUserLogin> AspNetUserLogins { get; set; } = new List<AspNetUserLogin>();

//     public virtual ICollection<AspNetUserToken> AspNetUserTokens { get; set; } = new List<AspNetUserToken>();

//     public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

//     public virtual ICollection<PinfoComment> PinfoComments { get; set; } = new List<PinfoComment>();

//     public virtual ICollection<PinfoFavorite> PinfoFavorites { get; set; } = new List<PinfoFavorite>();

//     public virtual ICollection<PinfoPlant> PinfoPlants { get; set; } = new List<PinfoPlant>();

//     public virtual ICollection<PinfoReportConfig> PinfoReportConfigs { get; set; } = new List<PinfoReportConfig>();

//     public virtual ICollection<PinfoSearchHistory> PinfoSearchHistories { get; set; } = new List<PinfoSearchHistory>();

//     public virtual ICollection<AspNetRole> Roles { get; set; } = new List<AspNetRole>();
// }
