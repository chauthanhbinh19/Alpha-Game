// VfxConstants.cs - 100 theme. Cần VfxTheme.cs.
// Dải màu: core > glow > primary > smoke > dark (gần đen). accent = màu tương phản cho viền, tia.
using UnityEngine;

namespace GameVfx
{
    /// <summary>Thứ tự phải khớp với mảng Defs. Theme mới thì thêm vào CUỐI cả hai.</summary>
    public enum VfxThemeId
    {
        // Lửa
        Fire,
        Inferno,
        Ember,
        Magma,
        SolarFlare,
        Phoenix,
        BlueFlame,
        GreenFlame,
        PurpleFlame,
        HellFire,

        // Băng
        Ice,
        Frost,
        Glacier,
        Snow,
        Crystal,
        Blizzard,
        Permafrost,
        Aurora,
        FrozenNight,
        Diamond,

        // Nước
        Water,
        Ocean,
        Tide,
        Rain,
        Bubble,
        Abyss,
        Coral,
        Lagoon,
        Steam,
        Mist,

        // Sét
        Lightning,
        Thunder,
        Plasma,
        Volt,
        Storm,
        RedLightning,
        Tesla,
        BlackThunder,
        Static,
        Overload,

        // Tự nhiên
        Nature,
        Leaf,
        Forest,
        Sakura,
        Bloom,
        Spring,
        Autumn,
        Vine,
        Spore,
        LifeForce,

        // Độc
        Poison,
        Venom,
        Toxic,
        Acid,
        Plague,
        Swamp,
        Miasma,
        Radiation,
        Corrosion,
        Scorpion,

        // Đất và kim loại
        Earth,
        Sand,
        Stone,
        Mud,
        Iron,
        Steel,
        Gold,
        Silver,
        Copper,
        Obsidian,

        // Thánh và trời
        Holy,
        Divine,
        Radiance,
        Angel,
        Heal,
        Blessing,
        Sunrise,
        Moonlight,
        Starlight,
        Rainbow,

        // Bóng tối và phép thuật
        Shadow,
        Void,
        Curse,
        Blood,
        Necro,
        Nightmare,
        Arcane,
        Mana,
        Spirit,
        Chaos,

        // Vũ trụ và công nghệ
        Galaxy,
        Nebula,
        Meteor,
        BlackHole,
        Supernova,
        NeonPink,
        NeonCyan,
        Cyber,
        Hologram,
        Laser,
    }

    public static class VfxConstants
    {
        private readonly struct Def
        {
            public readonly string name;
            public readonly int core, glow, primary, accent, smoke, dark;
            public readonly float intensity;
            public Def(string n, int c, int g, int p, int a, int s, int d, float i)
            { name = n; core = c; glow = g; primary = p; accent = a; smoke = s; dark = d; intensity = i; }
        }

        private static Def T(string name, int core, int glow, int primary, int accent, int smoke, int dark, float intensity) =>
            new Def(name, core, glow, primary, accent, smoke, dark, intensity);

        private static readonly Def[] Defs =
        {
            // Lửa
            T("Fire", core: 0xFFEBE0, glow: 0xDEA27A, primary: 0xFF5A00, accent: 0x00C8FF, smoke: 0x3F3122, dark: 0x0A0C0A, intensity: 3.0f),
            T("Inferno", core: 0xFCE0E4, glow: 0xE25F89, primary: 0xE8001C, accent: 0x7A2BFF, smoke: 0x4A0629, dark: 0x0E020B, intensity: 3.0f),
            T("Ember", core: 0xFAE9E2, glow: 0xD08F6F, primary: 0xD9480F, accent: 0x2E7D6B, smoke: 0x3C2212, dark: 0x0B0805, intensity: 3.0f),
            T("Magma", core: 0xFFEA8C, glow: 0xFFD000, primary: 0xFF2D00, accent: 0xFFD000, smoke: 0x470D00, dark: 0x030005, intensity: 3.5f),
            T("SolarFlare", core: 0xFFF8E0, glow: 0xFFBF69, primary: 0xFFC400, accent: 0xFF007A, smoke: 0x613010, dark: 0x140805, intensity: 3.0f),
            T("Phoenix", core: 0xFFEDE0, glow: 0xFC9073, primary: 0xFF6A00, accent: 0xE600C8, smoke: 0x5E1A1B, dark: 0x130408, intensity: 3.0f),
            T("BlueFlame", core: 0xE0EBFF, glow: 0x7A96DE, primary: 0x0057FF, accent: 0xFF7A00, smoke: 0x22263F, dark: 0x0A080A, intensity: 3.0f),
            T("GreenFlame", core: 0xE3F8E4, glow: 0x84C476, primary: 0x12C21F, accent: 0xFF2E63, smoke: 0x263615, dark: 0x0B0A05, intensity: 3.0f),
            T("PurpleFlame", core: 0xF1E0FC, glow: 0xA87AE3, primary: 0x8A00E6, accent: 0x39FF88, smoke: 0x2A224B, dark: 0x080A0F, intensity: 3.0f),
            T("HellFire", core: 0xFFCE8C, glow: 0xFF9100, primary: 0x9B0000, accent: 0xFF9100, smoke: 0x2B0000, dark: 0x030005, intensity: 3.5f),

            // Băng
            T("Ice", core: 0xE0F5FD, glow: 0x67BBF7, primary: 0x00AEEF, accent: 0x6A35FF, smoke: 0x0E325D, dark: 0x040914, intensity: 3.0f),
            T("Frost", core: 0xF8FDFF, glow: 0xD4F5FF, primary: 0x9FE8FF, accent: 0xFF6FB5, smoke: 0x7C6783, dark: 0x401C2D, intensity: 2.0f),
            T("Glacier", core: 0xE2F0F1, glow: 0x76BCAE, primary: 0x0A7E8C, accent: 0xB8FF5A, smoke: 0x1B412F, dark: 0x080F09, intensity: 3.0f),
            T("Snow", core: 0xFBFCFF, glow: 0xE7EDFF, primary: 0xC9D8FF, accent: 0x8E7CC3, smoke: 0x676687, dark: 0x241F31, intensity: 2.0f),
            T("Crystal", core: 0xE3FBF9, glow: 0x87D6E5, primary: 0x18E0D0, accent: 0xFF3DF2, smoke: 0x283F54, dark: 0x0B0B12, intensity: 3.0f),
            T("Blizzard", core: 0xEBEFF6, glow: 0xA8B9D8, primary: 0x5B7CB8, accent: 0xF2F2F2, smoke: 0x373F4E, dark: 0x0D0F11, intensity: 3.0f),
            T("Permafrost", core: 0xD3EAFF, glow: 0x9ED0FF, primary: 0x00806E, accent: 0x9ED0FF, smoke: 0x00241F, dark: 0x030005, intensity: 3.5f),
            T("Aurora", core: 0xE0FEF3, glow: 0x6EE2CB, primary: 0x00F59B, accent: 0x9D4BFF, smoke: 0x154648, dark: 0x060D10, intensity: 3.0f),
            T("FrozenNight", core: 0x8CF3FF, glow: 0x00E5FF, primary: 0x1B2FA8, accent: 0x00E5FF, smoke: 0x080D2F, dark: 0x030005, intensity: 3.5f),
            T("Diamond", core: 0xFDFFFF, glow: 0xF5FDFF, primary: 0xE8FBFF, accent: 0xFFB000, smoke: 0x92804C, dark: 0x402C00, intensity: 2.0f),

            // Nước
            T("Water", core: 0xE2F0FF, glow: 0x5EBFF8, primary: 0x0A84FF, accent: 0x00FFC6, smoke: 0x024359, dark: 0x000F12, intensity: 3.0f),
            T("Ocean", core: 0xE0E8F3, glow: 0x5C94BF, primary: 0x003F9E, accent: 0x16C79A, smoke: 0x032A3C, dark: 0x010A0C, intensity: 3.0f),
            T("Tide", core: 0xE0F4F4, glow: 0x7AC2BC, primary: 0x00A6A6, accent: 0xFF8A5C, smoke: 0x223B35, dark: 0x0A0C0A, intensity: 3.0f),
            T("Rain", core: 0xECEFF2, glow: 0x9BB4C8, primary: 0x5E7896, accent: 0x7FDBFF, smoke: 0x283B47, dark: 0x090E10, intensity: 3.0f),
            T("Bubble", core: 0xF7FCFF, glow: 0xCDEDFF, primary: 0x8FD8FF, accent: 0xFF9DE2, smoke: 0x777090, dark: 0x402738, intensity: 2.0f),
            T("Abyss", core: 0x8CFFD6, glow: 0x00FFA3, primary: 0x002B6B, accent: 0x00FFA3, smoke: 0x000C1E, dark: 0x030005, intensity: 3.5f),
            T("Coral", core: 0xFFECEC, glow: 0xDEA2A3, primary: 0xFF5E62, accent: 0x00B8B0, smoke: 0x3F3030, dark: 0x0A0B0B, intensity: 3.0f),
            T("Lagoon", core: 0xE0F9F6, glow: 0x7AE3C0, primary: 0x00D1B2, accent: 0xFFE14D, smoke: 0x225236, dark: 0x0A110A, intensity: 3.0f),
            T("Steam", core: 0xFCFCFB, glow: 0xEDEBE6, primary: 0xD8D2C8, accent: 0xFF9F68, smoke: 0x8D6F5B, dark: 0x40281A, intensity: 2.0f),
            T("Mist", core: 0xF8FAF9, glow: 0xD2DFDB, primary: 0x9BB7B0, accent: 0xB39DDB, smoke: 0x646676, dark: 0x2D2737, intensity: 2.0f),

            // Sét
            T("Lightning", core: 0xE5EFFF, glow: 0x90B8DE, primary: 0x2979FF, accent: 0xFFF200, smoke: 0x2C3E3F, dark: 0x0C0F0A, intensity: 3.0f),
            T("Thunder", core: 0xFFF9E0, glow: 0xE4CE7A, primary: 0xFFCC00, accent: 0x304FFE, smoke: 0x453D22, dark: 0x0C0B0A, intensity: 3.0f),
            T("Plasma", core: 0xFFE6F9, glow: 0xDE8CE7, primary: 0xFF2BD1, accent: 0x00D9FF, smoke: 0x3F2756, dark: 0x0A0A13, intensity: 3.0f),
            T("Volt", core: 0xF8FFE0, glow: 0xCDDE78, primary: 0xC6FF00, accent: 0x6200EA, smoke: 0x3E3F1F, dark: 0x0C0A09, intensity: 3.0f),
            T("Storm", core: 0xB9FFEE, glow: 0x64FFDA, primary: 0x3F4E8C, accent: 0x64FFDA, smoke: 0x121627, dark: 0x030005, intensity: 3.5f),
            T("RedLightning", core: 0xF1F1FF, glow: 0xE0E0FF, primary: 0xFF0033, accent: 0xE0E0FF, smoke: 0x47000E, dark: 0x030005, intensity: 3.5f),
            T("Tesla", core: 0xE0FCFF, glow: 0x7AD9EF, primary: 0x00E5FF, accent: 0xFF4081, smoke: 0x224150, dark: 0x0A0C0F, intensity: 3.0f),
            T("BlackThunder", core: 0xFFF68C, glow: 0xFFEA00, primary: 0x6A1B9A, accent: 0xFFEA00, smoke: 0x1E082B, dark: 0x030005, intensity: 3.5f),
            T("Static", core: 0xF1F3F5, glow: 0xC2ADBC, primary: 0x8D99AE, accent: 0xEF233C, smoke: 0x432A33, dark: 0x0F0809, intensity: 3.0f),
            T("Overload", core: 0xFFF2E0, glow: 0xDEC678, primary: 0xFF9100, accent: 0x00FFF0, smoke: 0x3F4620, dark: 0x0A100A, intensity: 3.0f),

            // Tự nhiên
            T("Nature", core: 0xEAF5E4, glow: 0xA2D074, primary: 0x4CAF1F, accent: 0xFFD54F, smoke: 0x354812, dark: 0x0D1004, intensity: 3.0f),
            T("Leaf", core: 0xE6F1E4, glow: 0x8DC373, primary: 0x2E8B22, accent: 0xD4FF3F, smoke: 0x284411, dark: 0x0A1004, intensity: 3.0f),
            T("Forest", core: 0xFFD499, glow: 0xFF9F1C, primary: 0x0F5C32, accent: 0xFF9F1C, smoke: 0x041A0E, dark: 0x030005, intensity: 3.5f),
            T("Sakura", core: 0xFFF6F9, glow: 0xFFC4DA, primary: 0xFF7BAC, accent: 0x7EC8A0, smoke: 0x726164, dark: 0x203228, intensity: 2.0f),
            T("Bloom", core: 0xFFE6F1, glow: 0xFF8CA0, primary: 0xFF2E88, accent: 0xFFD000, smoke: 0x612722, dark: 0x140A05, intensity: 3.0f),
            T("Spring", core: 0xF7FDF3, glow: 0xCBF1AF, primary: 0x8BE04E, accent: 0xFF85C1, smoke: 0x766B51, dark: 0x402130, intensity: 2.0f),
            T("Autumn", core: 0xF8ECE1, glow: 0xD28D5F, primary: 0xC65D07, accent: 0x8C1C13, smoke: 0x441B04, dark: 0x0E0501, intensity: 3.0f),
            T("Vine", core: 0xEBEFE4, glow: 0xA29C75, primary: 0x5C7A1E, accent: 0xC2185B, smoke: 0x312114, dark: 0x0B0605, intensity: 3.0f),
            T("Spore", core: 0xF5F7E5, glow: 0xCCC989, primary: 0xA8C023, accent: 0xD05CE3, smoke: 0x453C27, dark: 0x0F0B0A, intensity: 3.0f),
            T("LifeForce", core: 0xE0FCEF, glow: 0x7AF0A6, primary: 0x00E676, accent: 0xFFF176, smoke: 0x22592D, dark: 0x0A1309, intensity: 3.0f),

            // Độc
            T("Poison", core: 0xEFF9E0, glow: 0xABC77A, primary: 0x76C900, accent: 0x9C27FF, smoke: 0x323722, dark: 0x0B0A0A, intensity: 3.0f),
            T("Venom", core: 0x8CBCB6, glow: 0x00695C, primary: 0x9BE000, accent: 0x00695C, smoke: 0x2B3F00, dark: 0x030005, intensity: 3.5f),
            T("Toxic", core: 0xFAFDE0, glow: 0xE9D66F, primary: 0xD4F000, accent: 0xFF00AA, smoke: 0x563B17, dark: 0x130A07, intensity: 3.0f),
            T("Acid", core: 0xF6FFE0, glow: 0xB6F57A, primary: 0xB2FF00, accent: 0x00B0FF, smoke: 0x2C5622, dark: 0x07110A, intensity: 3.0f),
            T("Plague", core: 0xEFF0E2, glow: 0xACA56F, primary: 0x7C8210, accent: 0x8E3B6B, smoke: 0x322812, dark: 0x0B0805, intensity: 3.0f),
            T("Swamp", core: 0xEAEDE6, glow: 0x9BA37A, primary: 0x4E6B2F, accent: 0xC08A3E, smoke: 0x2D2D14, dark: 0x0B0A04, intensity: 3.0f),
            T("Miasma", core: 0xCBE4AE, glow: 0x8BC34A, primary: 0x6A1B7A, accent: 0x8BC34A, smoke: 0x1E0822, dark: 0x030005, intensity: 3.5f),
            T("Radiation", core: 0xFFBD8C, glow: 0xFF6D00, primary: 0xF5FF00, accent: 0xFF6D00, smoke: 0x454700, dark: 0x030005, intensity: 3.5f),
            T("Corrosion", core: 0xF5F3E0, glow: 0xB1C36F, primary: 0xA89B00, accent: 0x00BFA5, smoke: 0x294016, dark: 0x070E07, intensity: 3.0f),
            T("Scorpion", core: 0xC4DDAA, glow: 0x7CB342, primary: 0xC77400, accent: 0x7CB342, smoke: 0x382000, dark: 0x030005, intensity: 3.5f),

            // Đất và kim loại
            T("Earth", core: 0xF3EBE4, glow: 0xB4A081, primary: 0x9C5A21, accent: 0x4DB6AC, smoke: 0x312E1F, dark: 0x090B08, intensity: 3.0f),
            T("Sand", core: 0xFCF5E8, glow: 0xDBBF91, primary: 0xE3A93C, accent: 0x5C6BC0, smoke: 0x443828, dark: 0x0D0B0A, intensity: 3.0f),
            T("Stone", core: 0xEFEFEE, glow: 0xBBA69C, primary: 0x7D7870, accent: 0xFF7043, smoke: 0x412D25, dark: 0x0F0907, intensity: 3.0f),
            T("Mud", core: 0xEDE9E4, glow: 0xA78F7A, primary: 0x6D4520, accent: 0xA1887F, smoke: 0x302319, dark: 0x0B0806, intensity: 3.0f),
            T("Iron", core: 0xECEFF1, glow: 0xACA6A6, primary: 0x607D8B, accent: 0xFF5722, smoke: 0x3A2A27, dark: 0x0E0807, intensity: 3.0f),
            T("Steel", core: 0xF2F6FA, glow: 0xA8BBDA, primary: 0x90B4D8, accent: 0x1A237E, smoke: 0x273146, dark: 0x07090E, intensity: 3.0f),
            T("Gold", core: 0xFFF6E0, glow: 0xFAB659, primary: 0xFFB300, accent: 0xD50000, smoke: 0x5B2C00, dark: 0x130700, intensity: 3.0f),
            T("Silver", core: 0xFCFCFD, glow: 0xE9EDEF, primary: 0xCFD8DC, accent: 0x2962FF, smoke: 0x4A5E8E, dark: 0x0A1840, intensity: 2.0f),
            T("Copper", core: 0xF8ECE6, glow: 0xBEA785, primary: 0xC2632B, accent: 0x00C9A7, smoke: 0x303321, dark: 0x080C08, intensity: 3.0f),
            T("Obsidian", core: 0xFFA88C, glow: 0xFF3D00, primary: 0x2A1745, accent: 0xFF3D00, smoke: 0x0C0613, dark: 0x030005, intensity: 3.5f),

            // Thánh và trời
            T("Holy", core: 0xFFF9E5, glow: 0xE6DB8F, primary: 0xFFC928, accent: 0x40C4FF, smoke: 0x474C2C, dark: 0x0D100C, intensity: 3.0f),
            T("Divine", core: 0xFFFEFA, glow: 0xFFF8DD, primary: 0xFFF0B3, accent: 0xB388FF, smoke: 0x827182, dark: 0x2D2240, intensity: 2.0f),
            T("Radiance", core: 0xFFFCE0, glow: 0xFFD959, primary: 0xFFE600, accent: 0xFF3D00, smoke: 0x614100, dark: 0x140C00, intensity: 3.0f),
            T("Angel", core: 0xFAFDFF, glow: 0xE0F0FD, primary: 0xBBDEFB, accent: 0xFFCC80, smoke: 0x858072, dark: 0x403320, intensity: 2.0f),
            T("Heal", core: 0xE6FCED, glow: 0x70EAAC, primary: 0x2BE86B, accent: 0x00B8D4, smoke: 0x0B5237, dark: 0x02110D, intensity: 3.0f),
            T("Blessing", core: 0xF3FDFB, glow: 0xAFF2E3, primary: 0x4DE1C1, accent: 0xFFD740, smoke: 0x64844D, dark: 0x403610, intensity: 2.0f),
            T("Sunrise", core: 0xFFF1EA, glow: 0xEEAC9C, primary: 0xFF8A50, accent: 0x7E57C2, smoke: 0x502E2E, dark: 0x0F090B, intensity: 3.0f),
            T("Moonlight", core: 0xEFF0F9, glow: 0xB9BFD7, primary: 0x7986CB, accent: 0xFFF59D, smoke: 0x404247, dark: 0x0F0F0E, intensity: 3.0f),
            T("Starlight", core: 0xE5E7F2, glow: 0x8F93AD, primary: 0x283593, accent: 0xFFEB3B, smoke: 0x2C2C2C, dark: 0x0C0C08, intensity: 3.0f),
            T("Rainbow", core: 0xFFE4F2, glow: 0xDE87B3, primary: 0xFF1F8F, accent: 0x00E676, smoke: 0x3F2633, dark: 0x0A0A0A, intensity: 3.0f),

            // Bóng tối và phép thuật
            T("Shadow", core: 0xDBE2E5, glow: 0xB0BEC5, primary: 0x4A148C, accent: 0xB0BEC5, smoke: 0x150627, dark: 0x030005, intensity: 3.5f),
            T("Void", core: 0xFF8CCD, glow: 0xFF0090, primary: 0x5500E0, accent: 0xFF0090, smoke: 0x18003F, dark: 0x030005, intensity: 3.5f),
            T("Curse", core: 0xC1FF8E, glow: 0x76FF03, primary: 0x6D006D, accent: 0x76FF03, smoke: 0x1F001F, dark: 0x030005, intensity: 3.5f),
            T("Blood", core: 0x99F5DE, glow: 0x1DE9B6, primary: 0xB00010, accent: 0x1DE9B6, smoke: 0x310004, dark: 0x030005, intensity: 3.5f),
            T("Necro", core: 0xC49AD5, glow: 0x7B1FA2, primary: 0x00A862, accent: 0x7B1FA2, smoke: 0x002F1B, dark: 0x030005, intensity: 3.5f),
            T("Nightmare", core: 0xA2B0FF, glow: 0x304FFE, primary: 0x880E4F, accent: 0x304FFE, smoke: 0x260416, dark: 0x030005, intensity: 3.5f),
            T("Arcane", core: 0xEFEAFF, glow: 0x9A9FFF, primary: 0x7C4DFF, accent: 0x00E5FF, smoke: 0x1F3161, dark: 0x050C14, intensity: 3.0f),
            T("Mana", core: 0xE3EDF7, glow: 0x8196DE, primary: 0x1565C0, accent: 0xE040FB, smoke: 0x232151, dark: 0x0A0712, intensity: 3.0f),
            T("Spirit", core: 0xECFFFB, glow: 0x98ECEC, primary: 0x64FFDA, accent: 0x536DFE, smoke: 0x244D58, dark: 0x070F13, intensity: 3.0f),
            T("Chaos", core: 0xC1FF8E, glow: 0x76FF03, primary: 0xFF006E, accent: 0x76FF03, smoke: 0x47001F, dark: 0x030005, intensity: 3.5f),

            // Vũ trụ và công nghệ
            T("Galaxy", core: 0xE8E6F5, glow: 0x9A7CC6, primary: 0x3D2CA8, accent: 0xFF5FA2, smoke: 0x31183F, dark: 0x0D060D, intensity: 3.0f),
            T("Nebula", core: 0xF5E4F4, glow: 0xB87DCC, primary: 0xAD1FA0, accent: 0x2196F3, smoke: 0x2F1C48, dark: 0x080710, intensity: 3.0f),
            T("Meteor", core: 0xBA9AFF, glow: 0x651FFF, primary: 0xFF4E1A, accent: 0x651FFF, smoke: 0x471607, dark: 0x030005, intensity: 3.5f),
            T("BlackHole", core: 0x9F91BC, glow: 0x2A0A6B, primary: 0xFF6F00, accent: 0x2A0A6B, smoke: 0x471F00, dark: 0x030005, intensity: 3.5f),
            T("Supernova", core: 0xE8FBFF, glow: 0x9CD1E7, primary: 0x40E0FF, accent: 0xFF1744, smoke: 0x323A48, dark: 0x0D0A0D, intensity: 3.0f),
            T("NeonPink", core: 0xFFE2F7, glow: 0xF883BD, primary: 0xFF10C0, accent: 0xC6FF00, smoke: 0x59262F, dark: 0x120B08, intensity: 3.0f),
            T("NeonCyan", core: 0xE0FFFC, glow: 0x7AE1DD, primary: 0x00FFE5, accent: 0xFF1565, smoke: 0x224246, dark: 0x0A0B0D, intensity: 3.0f),
            T("Cyber", core: 0x9FB8FF, glow: 0x2962FF, primary: 0x00FF66, accent: 0x2962FF, smoke: 0x00471D, dark: 0x030005, intensity: 3.5f),
            T("Hologram", core: 0xF0FAFE, glow: 0x9FDEFB, primary: 0x29B6F6, accent: 0xEA80FC, smoke: 0x525D95, dark: 0x3A203F, intensity: 2.0f),
            T("Laser", core: 0xFFE0E4, glow: 0xDE7A7F, primary: 0xFF0022, accent: 0x00FF9C, smoke: 0x3F221D, dark: 0x0A0A08, intensity: 3.0f),
        };

        private static readonly VfxTheme[] cache = new VfxTheme[Defs.Length];

        public static int Count => Defs.Length;

        public static VfxTheme Get(VfxThemeId id)
        {
            int i = (int)id;
            if (cache[i] != null) return cache[i];

            Def d = Defs[i];
            var t = ScriptableObject.CreateInstance<VfxTheme>();
            t.name = d.name;
            t.core = Rgb(d.core);
            t.primary = Rgb(d.primary);
            t.glow = Rgb(d.glow);
            t.secondary = Rgb(d.accent);
            t.dark = Rgb(d.dark);
            t.smoke = Rgb(d.smoke);
            t.intensity = d.intensity;
            return cache[i] = t;
        }

        /// <summary>Lấy theo tên, ví dụ "Ice" (không phân biệt hoa thường).</summary>
        public static VfxTheme Get(string name) =>
            Get((VfxThemeId)System.Enum.Parse(typeof(VfxThemeId), name, true));

        private static Color Rgb(int hex) =>
            new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
    }
}
