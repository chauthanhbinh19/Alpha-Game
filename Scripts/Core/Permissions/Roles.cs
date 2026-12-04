using System.Collections.Generic;

namespace Game.Core.Permissions
{
    public static class Roles
    {
        public const string SUPER_ADMIN = "super_admin";
        public const string ADMIN = "admin";
        public const string DEVELOPER = "developer";
        public const string GAME_MASTER = "game_master";
        public const string MODERATOR = "moderator";
        public const string SUPPORT = "support";
        public const string PLAYER = "player";

        public static readonly List<RoleDefinition> All = BuildRoles();

        private static List<RoleDefinition> BuildRoles()
        {
            var roles = new List<RoleDefinition>();

            // 1. Super Admin
            var superAdminPerms = new HashSet<string>(PermissionCatalog.All);
            roles.Add(new RoleDefinition
            {
                Name = SUPER_ADMIN,
                DisplayName = "Super Admin",
                Scope = RoleScope.Admin,
                Level = 100,
                IsSystem = true,
                Permissions = new HashSet<string>(superAdminPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            // 2. Admin (mọi quyền trừ role, staff và system.manage)
            var adminPerms = new HashSet<string>(PermissionCatalog.All);
            foreach (string action in PermissionCatalog.Modules[Module.ROLE])
                adminPerms.Remove(Perm.Of(Module.ROLE, action));
            foreach (string action in PermissionCatalog.Modules[Module.STAFF])
                adminPerms.Remove(Perm.Of(Module.STAFF, action));
            adminPerms.Remove(Perm.Of(Module.SYSTEM, Action.MANAGE));

            roles.Add(new RoleDefinition
            {
                Name = ADMIN,
                DisplayName = "Quản trị viên",
                Scope = RoleScope.Admin,
                Level = 90,
                IsSystem = true,
                Permissions = new HashSet<string>(adminPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            // 3. Developer
            var devPerms = new HashSet<string>();
            PermissionCatalog.AddFullModule(devPerms, Module.SYSTEM);
            PermissionCatalog.AddFullModule(devPerms, Module.SETTINGS);
            PermissionCatalog.AddFullModule(devPerms, Module.REPORT);
            PermissionCatalog.AddFullModule(devPerms, Module.AUDIT);
            PermissionCatalog.AddFullModule(devPerms, Module.DASHBOARD);

            roles.Add(new RoleDefinition
            {
                Name = DEVELOPER,
                DisplayName = "Nhà phát triển",
                Scope = RoleScope.Admin,
                Level = 85,
                IsSystem = true,
                Permissions = new HashSet<string>(devPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            // 4. Game Master
            var gmPerms = new HashSet<string>();
            PermissionCatalog.AddCatalogAll(gmPerms);
            PermissionCatalog.AddFullModule(gmPerms, Module.USER);
            PermissionCatalog.AddFullModule(gmPerms, Module.INVENTORY);

            roles.Add(new RoleDefinition
            {
                Name = GAME_MASTER,
                DisplayName = "Quản lý trò chơi",
                Scope = RoleScope.Admin,
                Level = 70,
                IsSystem = true,
                Permissions = new HashSet<string>(gmPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            // 5. Moderator
            var modPerms = new HashSet<string>();
            PermissionCatalog.AddFullModule(modPerms, Module.CHAT);
            PermissionCatalog.AddFullModule(modPerms, Module.GUILD);

            roles.Add(new RoleDefinition
            {
                Name = MODERATOR,
                DisplayName = "Kiểm duyệt viên",
                Scope = RoleScope.Admin,
                Level = 50,
                IsSystem = true,
                Permissions = new HashSet<string>(modPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            // 6. Support
            var supportPerms = new HashSet<string>();
            PermissionCatalog.AddModuleActions(supportPerms, Module.USER, Action.VIEW);
            PermissionCatalog.AddModuleActions(supportPerms, Module.INVENTORY, Action.VIEW);
            PermissionCatalog.AddModuleActions(supportPerms, Module.CURRENCY, Action.VIEW);
            PermissionCatalog.AddModuleActions(supportPerms, Module.MEMBERSHIP, Action.VIEW);
            PermissionCatalog.AddModuleActions(supportPerms, Module.CHAT, Action.VIEW);

            roles.Add(new RoleDefinition
            {
                Name = SUPPORT,
                DisplayName = "Hỗ trợ người chơi",
                Scope = RoleScope.Admin,
                Level = 40,
                IsSystem = true,
                Permissions = new HashSet<string>(supportPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            // 7. Player
            var playerPerms = new HashSet<string>();
            PermissionCatalog.AddCommonView(playerPerms);
            PermissionCatalog.AddGalleryCrud(playerPerms);
            PermissionCatalog.AddUserCrud(playerPerms);
            PermissionCatalog.AddModuleActions(playerPerms, Module.INVENTORY, Action.VIEW);
            PermissionCatalog.AddModuleActions(playerPerms, Module.SHOP, Action.VIEW);
            PermissionCatalog.AddModuleActions(playerPerms, Module.TRADING, Action.VIEW);
            PermissionCatalog.AddModuleActions(playerPerms, Module.CHAT, Action.VIEW, Action.SEND);
            PermissionCatalog.AddModuleActions(playerPerms, Module.FRIEND, Action.VIEW, Action.MANAGE);
            PermissionCatalog.AddModuleActions(playerPerms, Module.GUILD, Action.VIEW);
            PermissionCatalog.AddModuleActions(playerPerms, Module.MAIL, Action.VIEW);

            roles.Add(new RoleDefinition
            {
                Name = PLAYER,
                DisplayName = "Người chơi",
                Scope = RoleScope.Player,
                Level = 0,
                IsSystem = true,
                Permissions = new HashSet<string>(playerPerms, System.StringComparer.OrdinalIgnoreCase)
            });

            return roles;
        }

        public static RoleDefinition Get(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            foreach (RoleDefinition role in All)
            {
                if (string.Equals(role.Name, name, System.StringComparison.OrdinalIgnoreCase))
                    return role;
            }

            return null;
        }
    }

    public class RoleDefinition
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public RoleScope Scope { get; set; }
        public int Level { get; set; }
        public bool IsSystem { get; set; }
        public HashSet<string> Permissions { get; set; } =
            new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
    }
}