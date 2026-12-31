using System.Collections.Generic;
using System.Reflection;

namespace Game.Core.Permissions
{
    public static class PermissionCatalog
    {
        public static readonly string[] CrudActions =
        {
            Action.VIEW,
            Action.CREATE,
            Action.UPDATE,
            Action.DELETE
        };

        public static readonly string[] CatalogModules =
        {
            Module.ACHIEVEMENTS, Module.CARD_HEROES, Module.BOOKS, Module.PETS, Module.CARD_CAPTAINS,
            Module.COLLABORATION_EQUIPMENTS, Module.CARD_MILITARIES, Module.CARD_SPELLS, Module.COLLABORATIONS,
            Module.CARD_MONSTERS, Module.EQUIPMENTS, Module.MEDALS, Module.SKILLS, Module.SYMBOLS, Module.TITLES,
            Module.MAGIC_FORMATION_CIRCLES, Module.RELICS, Module.CARD_COLONELS, Module.CARD_GENERALS,
            Module.CARD_ADMIRALS, Module.CARD_SOLDIERS, Module.BORDERS, Module.TALISMANS, Module.PUPPETS,
            Module.ALCHEMIES, Module.FORGES, Module.CARD_LIVES, Module.ARTWORKS, Module.SPIRIT_BEASTS,
            Module.AVATARS, Module.SPIRIT_CARDS, Module.ARTIFACTS, Module.ARCHITECTURES, Module.TECHNOLOGIES,
            Module.VEHICLES, Module.CORES, Module.WEAPONS, Module.ROBOTS, Module.BADGES, Module.MECHA_BEASTS,
            Module.RUNES, Module.FURNITURES, Module.FOODS, Module.BEVERAGES, Module.BUILDINGS, Module.PLANTS,
            Module.FASHIONS, Module.EMOJIS, Module.OUTFITS, Module.ITEMS, Module.CURRENCIES,

            Module.USER_ACHIEVEMENTS, Module.USER_CARD_HEROES, Module.USER_BOOKS, Module.USER_PETS, Module.USER_CARD_CAPTAINS,
            Module.USER_COLLABORATION_EQUIPMENTS, Module.USER_CARD_MILITARIES, Module.USER_CARD_SPELLS, Module.USER_COLLABORATIONS,
            Module.USER_CARD_MONSTERS, Module.USER_EQUIPMENTS, Module.USER_MEDALS, Module.USER_SKILLS, Module.USER_SYMBOLS, Module.USER_TITLES,
            Module.USER_MAGIC_FORMATION_CIRCLES, Module.USER_RELICS, Module.USER_CARD_COLONELS, Module.USER_CARD_GENERALS,
            Module.USER_CARD_ADMIRALS, Module.USER_CARD_SOLDIERS, Module.USER_BORDERS, Module.USER_TALISMANS, Module.USER_PUPPETS,
            Module.USER_ALCHEMIES, Module.USER_FORGES, Module.USER_CARD_LIVES, Module.USER_ARTWORKS, Module.USER_SPIRIT_BEASTS,
            Module.USER_AVATARS, Module.USER_SPIRIT_CARDS, Module.USER_ARTIFACTS, Module.USER_ARCHITECTURES, Module.USER_TECHNOLOGIES,
            Module.USER_VEHICLES, Module.USER_CORES, Module.USER_WEAPONS, Module.USER_ROBOTS, Module.USER_BADGES, Module.USER_MECHA_BEASTS,
            Module.USER_RUNES, Module.USER_FURNITURES, Module.USER_FOODS, Module.USER_BEVERAGES, Module.USER_BUILDINGS, Module.USER_PLANTS,
            Module.USER_FASHIONS, Module.USER_EMOJIS, Module.USER_OUTFITS, Module.USER_ITEMS, Module.USER_CURRENCIES,

            Module.ACHIEVEMENTS_GALLERY, Module.CARD_HEROES_GALLERY, Module.BOOKS_GALLERY, Module.PETS_GALLERY, Module.CARD_CAPTAINS_GALLERY,
            Module.COLLABORATION_EQUIPMENTS_GALLERY, Module.CARD_MILITARIES_GALLERY, Module.CARD_SPELLS_GALLERY, Module.COLLABORATIONS_GALLERY,
            Module.CARD_MONSTERS_GALLERY, Module.EQUIPMENTS_GALLERY, Module.MEDALS_GALLERY, Module.SKILLS_GALLERY, Module.SYMBOLS_GALLERY, Module.TITLES_GALLERY,
            Module.MAGIC_FORMATION_CIRCLES_GALLERY, Module.RELICS_GALLERY, Module.CARD_COLONELS_GALLERY, Module.CARD_GENERALS_GALLERY,
            Module.CARD_ADMIRALS_GALLERY, Module.CARD_SOLDIERS_GALLERY, Module.BORDERS_GALLERY, Module.TALISMANS_GALLERY, Module.PUPPETS_GALLERY,
            Module.ALCHEMIES_GALLERY, Module.FORGES_GALLERY, Module.CARD_LIVES_GALLERY, Module.ARTWORKS_GALLERY, Module.SPIRIT_BEASTS_GALLERY,
            Module.AVATARS_GALLERY, Module.SPIRIT_CARDS_GALLERY, Module.ARTIFACTS_GALLERY, Module.ARCHITECTURES_GALLERY, Module.TECHNOLOGIES_GALLERY,
            Module.VEHICLES_GALLERY, Module.CORES_GALLERY, Module.WEAPONS_GALLERY, Module.ROBOTS_GALLERY, Module.BADGES_GALLERY, Module.MECHA_BEASTS_GALLERY,
            Module.RUNES_GALLERY, Module.FURNITURES_GALLERY, Module.FOODS_GALLERY, Module.BEVERAGES_GALLERY, Module.BUILDINGS_GALLERY, Module.PLANTS_GALLERY,
            Module.FASHIONS_GALLERY, Module.EMOJIS_GALLERY, Module.OUTFITS_GALLERY,

            Module.ANIMES, Module.ARCHIVES, Module.HICAS, Module.HICBS, Module.HIDCS, Module.HIENS, Module.HIHNS, Module.HIINS,
            Module.HIRNS, Module.HISNS, Module.HITNS, Module.SSWNS, Module.RESEARCHS, Module.SCIENCE_FICTIONS, Module.UNIVERSES,
            Module.RANKS, Module.MASTERS, Module.MODULES, Module.UPGRADES, Module.COSMIC_IMPRINTS, Module.PRIMORDIAL_IMPRINTS,
            Module.PATH_OF_LORD_IMPRINTS,

            Module.USER_ANIMES, Module.USER_ARCHIVES, Module.USER_HICAS, Module.USER_HICBS, Module.USER_HIDCS, Module.USER_HIENS,
            Module.USER_HIHNS, Module.USER_HIINS, Module.USER_HIRNS, Module.USER_HISNS, Module.USER_HITNS, Module.USER_SSWNS,
            Module.USER_RESEARCHS, Module.USER_SCIENCE_FICTIONS, Module.USER_UNIVERSES, Module.USER_RANKS, Module.USER_MASTERS,
            Module.USER_MODULES, Module.USER_UPGRADES, Module.USER_COSMIC_IMPRINTS, Module.USER_PRIMORDIAL_IMPRINTS,
            Module.USER_PATH_OF_LORD_IMPRINTS,
            Module.REALMS, Module.USER_REALMS, Module.CLASSES
        };

        public static readonly Dictionary<string, string[]> Modules = BuildModules();
        public static readonly HashSet<string> All = BuildAllPermissions();

        private static Dictionary<string, string[]> BuildModules()
        {
            var map = new Dictionary<string, string[]>(System.StringComparer.OrdinalIgnoreCase);

            FieldInfo[] moduleFields = typeof(Module).GetFields(BindingFlags.Public | BindingFlags.Static);
            foreach (FieldInfo field in moduleFields)
            {
                if (!field.IsLiteral || field.FieldType != typeof(string))
                    continue;

                string module = (string)field.GetRawConstantValue();
                if (!string.IsNullOrWhiteSpace(module))
                    map[module] = CrudActions;
            }

            map[Module.USER] = new[] { Action.VIEW, Action.CREATE, Action.UPDATE, Action.DELETE, Action.LOCK };

            map[Module.CURRENCY] = new[] { Action.VIEW, Action.GRANT, Action.DEDUCT, Action.ADJUST };
            map[Module.INVENTORY] = new[] { Action.VIEW, Action.MANAGE, Action.GRANT, Action.REMOVE };
            map[Module.SHOP] = new[] { Action.VIEW, Action.CREATE, Action.UPDATE, Action.DELETE, Action.MANAGE };
            map[Module.TRADING] = new[] { Action.VIEW, Action.CREATE, Action.UPDATE, Action.DELETE, Action.MANAGE };
            map[Module.PAYMENT] = new[] { Action.VIEW, Action.REFUND, Action.MANAGE };
            map[Module.MEMBERSHIP] = new[] { Action.VIEW, Action.MANAGE, Action.GIFT };

            map[Module.CHAT] = new[] { Action.VIEW, Action.SEND, Action.DELETE, Action.MODERATE };
            map[Module.GUILD] = new[] { Action.VIEW, Action.CREATE, Action.UPDATE, Action.DELETE, Action.MANAGE };
            map[Module.FRIEND] = new[] { Action.VIEW, Action.MANAGE };
            map[Module.MAIL] = new[] { Action.VIEW, Action.SEND, Action.DELETE };

            map[Module.ROLE] = new[] { Action.VIEW, Action.MANAGE };
            map[Module.STAFF] = new[] { Action.VIEW, Action.CREATE, Action.UPDATE, Action.DELETE };
            map[Module.SETTINGS] = new[] { Action.VIEW, Action.MANAGE };
            map[Module.REPORT] = new[] { Action.VIEW, Action.EXPORT };
            map[Module.DASHBOARD] = new[] { Action.VIEW };
            map[Module.SYSTEM] = new[] { Action.VIEW, Action.MANAGE };
            map[Module.AUDIT] = new[] { Action.VIEW };

            return map;
        }

        private static HashSet<string> BuildAllPermissions()
        {
            var result = new HashSet<string>();

            foreach (KeyValuePair<string, string[]> pair in Modules)
            {
                foreach (string action in pair.Value)
                {
                    result.Add(Perm.Of(pair.Key, action));
                }
            }

            return result;
        }

        public static void AddModuleActions(HashSet<string> target, string module, params string[] actions)
        {
            if (target == null || string.IsNullOrWhiteSpace(module) || actions == null)
                return;

            foreach (string action in actions)
            {
                target.Add(Perm.Of(module, action));
            }
        }

        public static void AddFullModule(HashSet<string> target, string module)
        {
            if (target == null || string.IsNullOrWhiteSpace(module))
                return;

            if (!Modules.TryGetValue(module, out string[] actions))
                return;

            foreach (string action in actions)
            {
                target.Add(Perm.Of(module, action));
            }
        }

        public static void AddCatalogView(HashSet<string> target)
        {
            if (target == null)
                return;

            foreach (string module in CatalogModules)
            {
                target.Add(Perm.View(module));
            }
        }

        public static void AddCommonView(HashSet<string> target)
        {
            if (target == null)
                return;

            foreach (string module in Modules.Keys)
            {
                if (module == Module.USER
                    || module.StartsWith("user_", System.StringComparison.OrdinalIgnoreCase)
                    || module.EndsWith("_gallery", System.StringComparison.OrdinalIgnoreCase)
                    || module == Module.ROLE
                    || module == Module.STAFF
                    || module == Module.SETTINGS
                    || module == Module.REPORT
                    || module == Module.DASHBOARD
                    || module == Module.SYSTEM
                    || module == Module.AUDIT)
                {
                    continue;
                }

                target.Add(Perm.View(module));
            }
        }

        public static void AddGalleryCrud(HashSet<string> target)
        {
            AddModulesBySuffix(target, "_gallery");
        }

        public static void AddUserCrud(HashSet<string> target)
        {
            AddModuleActions(target, Module.USER, Action.VIEW, Action.CREATE, Action.UPDATE, Action.DELETE);
            AddModulesByPrefix(target, "user_");
        }

        public static void AddCatalogAll(HashSet<string> target)
        {
            if (target == null)
                return;

            foreach (string module in CatalogModules)
            {
                foreach (string action in CrudActions)
                {
                    target.Add(Perm.Of(module, action));
                }
            }
        }

        private static void AddModulesByPrefix(HashSet<string> target, string prefix)
        {
            if (target == null)
                return;

            foreach (string module in Modules.Keys)
            {
                if (module.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase))
                    AddFullModule(target, module);
            }
        }

        private static void AddModulesBySuffix(HashSet<string> target, string suffix)
        {
            if (target == null)
                return;

            foreach (string module in Modules.Keys)
            {
                if (module.EndsWith(suffix, System.StringComparison.OrdinalIgnoreCase))
                    AddFullModule(target, module);
            }
        }

        public static bool Exists(string permission)
        {
            return !string.IsNullOrWhiteSpace(permission) && All.Contains(permission);
        }
    }
}