using System;
using System.Collections;
using System.Collections.Generic;
public class User
{
    // public GameObject signInPanel;
    // public GameObject namePanel;
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Lưu hash, không trả ra DTO/session công khai
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Border { get; set; } = string.Empty;

    public int Level { get; set; }
    public double Experience { get; set; }
    public int Vip { get; set; }
    public double Power { get; set; }
    public DateTime? Birthdate { get; set; }

    public int RoleId { get; set; }
    public Roles Role { get; set; }
    public bool PermissionsLoaded { get; set; }

    public UserStatus Status { get; set; } = UserStatus.Active;
    public string LockedReason { get; set; }
    public DateTime? LockedUntil { get; set; }
    public DateTime? EmailVerifiedAt { get; set; }
    public DateTime? PhoneVerifiedAt { get; set; }
    public string GoogleId { get; set; }

    public DateTime? LastLoginAt { get; set; }
    public string LastLoginIp { get; set; }
    public ulong LikeCount { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Currencies> Currencies { get; set; }
    public User()
    {
        Currencies = new List<Currencies>();
        Power = 0;
    }

    public User(string username, string password)
    {
        Username = username;
        Password = password;
    }
    // Danh sách permission code đã resolve (dùng nhanh khi đã gắn vào AuthContext)
    public HashSet<string> EffectivePermissions { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public bool IsAccountUsable(DateTime utcNow, out string reason)
    {
        if (IsDeleted || !IsActive)
        {
            reason = "Account is inactive or deleted.";
            return false;
        }

        if (Status == UserStatus.Banned)
        {
            reason = string.IsNullOrWhiteSpace(LockedReason) ? "Account is banned." : LockedReason;
            return false;
        }

        if (Status == UserStatus.Locked)
        {
            if (LockedUntil.HasValue && LockedUntil.Value > utcNow)
            {
                reason = $"Account is locked until {LockedUntil.Value:O}.";
                return false;
            }
        }

        if (Status == UserStatus.Pending)
        {
            reason = "Account is pending activation.";
            return false;
        }

        reason = null;
        return true;
    }
}
