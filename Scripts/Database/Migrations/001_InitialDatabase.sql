-- Schema tables from alphaDatabase.sql.
-- Destructive: existing data in these tables is permanently deleted.
SET FOREIGN_KEY_CHECKS = 0;
-- Drop existing table: roles
DROP TABLE IF EXISTS `roles`;
-- Drop existing table: permissions
DROP TABLE IF EXISTS `permissions`;
-- Drop existing table: role_permissions
DROP TABLE IF EXISTS `role_permissions`;
-- Drop existing table: rarity
DROP TABLE IF EXISTS `rarity`;
-- Drop existing table: emblems
DROP TABLE IF EXISTS `emblems`;
-- Drop existing table: emblem_milestones
DROP TABLE IF EXISTS `emblem_milestones`;
-- Drop existing table: emblem_milestone_stats
DROP TABLE IF EXISTS `emblem_milestone_stats`;
-- Drop existing table: patterns
DROP TABLE IF EXISTS `patterns`;
-- Drop existing table: pattern_cells
DROP TABLE IF EXISTS `pattern_cells`;
-- Drop existing table: targets
DROP TABLE IF EXISTS `targets`;
-- Drop existing table: classes
DROP TABLE IF EXISTS `classes`;
-- Drop existing table: stats
DROP TABLE IF EXISTS `stats`;
-- Drop existing table: card_heroes
DROP TABLE IF EXISTS `card_heroes`;
-- Drop existing table: card_soldiers
DROP TABLE IF EXISTS `card_soldiers`;
-- Drop existing table: books
DROP TABLE IF EXISTS `books`;
-- Drop existing table: card_captains
DROP TABLE IF EXISTS `card_captains`;
-- Drop existing table: card_colonels
DROP TABLE IF EXISTS `card_colonels`;
-- Drop existing table: card_generals
DROP TABLE IF EXISTS `card_generals`;
-- Drop existing table: card_admirals
DROP TABLE IF EXISTS `card_admirals`;
-- Drop existing table: collaboration_equipments
DROP TABLE IF EXISTS `collaboration_equipments`;
-- Drop existing table: card_monsters
DROP TABLE IF EXISTS `card_monsters`;
-- Drop existing table: currencies
DROP TABLE IF EXISTS `currencies`;
-- Drop existing table: equipment_type
DROP TABLE IF EXISTS `equipment_type`;
-- Drop existing table: equipments
DROP TABLE IF EXISTS `equipments`;
-- Drop existing table: items
DROP TABLE IF EXISTS `items`;
-- Drop existing table: item_experience_configs
DROP TABLE IF EXISTS `item_experience_configs`;
-- Drop existing table: item_chest_configs
DROP TABLE IF EXISTS `item_chest_configs`;
-- Drop existing table: item_chest_configs_detail
DROP TABLE IF EXISTS `item_chest_configs_detail`;
-- Drop existing table: achievements
DROP TABLE IF EXISTS `achievements`;
-- Drop existing table: medals
DROP TABLE IF EXISTS `medals`;
-- Drop existing table: pets
DROP TABLE IF EXISTS `pets`;
-- Drop existing table: skill_sub_types
DROP TABLE IF EXISTS `skill_sub_types`;
-- Drop existing table: skills
DROP TABLE IF EXISTS `skills`;
-- Drop existing table: symbols
DROP TABLE IF EXISTS `symbols`;
-- Drop existing table: titles
DROP TABLE IF EXISTS `titles`;
-- Drop existing table: borders
DROP TABLE IF EXISTS `borders`;
-- Drop existing table: avatars
DROP TABLE IF EXISTS `avatars`;
-- Drop existing table: collaborations
DROP TABLE IF EXISTS `collaborations`;
-- Drop existing table: card_militaries
DROP TABLE IF EXISTS `card_militaries`;
-- Drop existing table: card_spells
DROP TABLE IF EXISTS `card_spells`;
-- Drop existing table: relics
DROP TABLE IF EXISTS `relics`;
-- Drop existing table: magic_formation_circles
DROP TABLE IF EXISTS `magic_formation_circles`;
-- Drop existing table: talismans
DROP TABLE IF EXISTS `talismans`;
-- Drop existing table: puppets
DROP TABLE IF EXISTS `puppets`;
-- Drop existing table: alchemies
DROP TABLE IF EXISTS `alchemies`;
-- Drop existing table: forges
DROP TABLE IF EXISTS `forges`;
-- Drop existing table: card_lives
DROP TABLE IF EXISTS `card_lives`;
-- Drop existing table: artworks
DROP TABLE IF EXISTS `artworks`;
-- Drop existing table: card_dark_worlds
DROP TABLE IF EXISTS `card_dark_worlds`;
-- Drop existing table: card_dark_creatures
DROP TABLE IF EXISTS `card_dark_creatures`;
-- Drop existing table: card_dark_world_creature
DROP TABLE IF EXISTS `card_dark_world_creature`;
-- Drop existing table: card_light_worlds
DROP TABLE IF EXISTS `card_light_worlds`;
-- Drop existing table: card_tactics
DROP TABLE IF EXISTS `card_tactics`;
-- Drop existing table: card_contracts
DROP TABLE IF EXISTS `card_contracts`;
-- Drop existing table: card_penalties
DROP TABLE IF EXISTS `card_penalties`;
-- Drop existing table: spirit_beasts
DROP TABLE IF EXISTS `spirit_beasts`;
-- Drop existing table: spirit_cards
DROP TABLE IF EXISTS `spirit_cards`;
-- Drop existing table: architectures
DROP TABLE IF EXISTS `architectures`;
-- Drop existing table: technologies
DROP TABLE IF EXISTS `technologies`;
-- Drop existing table: vehicles
DROP TABLE IF EXISTS `vehicles`;
-- Drop existing table: artifacts
DROP TABLE IF EXISTS `artifacts`;
-- Drop existing table: cores
DROP TABLE IF EXISTS `cores`;
-- Drop existing table: weapons
DROP TABLE IF EXISTS `weapons`;
-- Drop existing table: robots
DROP TABLE IF EXISTS `robots`;
-- Drop existing table: badges
DROP TABLE IF EXISTS `badges`;
-- Drop existing table: mecha_beasts
DROP TABLE IF EXISTS `mecha_beasts`;
-- Drop existing table: runes
DROP TABLE IF EXISTS `runes`;
-- Drop existing table: furnitures
DROP TABLE IF EXISTS `furnitures`;
-- Drop existing table: foods
DROP TABLE IF EXISTS `foods`;
-- Drop existing table: beverages
DROP TABLE IF EXISTS `beverages`;
-- Drop existing table: buildings
DROP TABLE IF EXISTS `buildings`;
-- Drop existing table: plants
DROP TABLE IF EXISTS `plants`;
-- Drop existing table: fashions
DROP TABLE IF EXISTS `fashions`;
-- Drop existing table: emojis
DROP TABLE IF EXISTS `emojis`;
-- Drop existing table: outfits
DROP TABLE IF EXISTS `outfits`;
-- Drop existing table: bases
DROP TABLE IF EXISTS `bases`;
-- Drop existing table: worlds
DROP TABLE IF EXISTS `worlds`;
-- Drop existing table: cities
DROP TABLE IF EXISTS `cities`;
-- Drop existing table: trains
DROP TABLE IF EXISTS `trains`;
-- Drop existing table: employees
DROP TABLE IF EXISTS `employees`;
-- Drop existing table: structures
DROP TABLE IF EXISTS `structures`;
-- Drop existing table: shops
DROP TABLE IF EXISTS `shops`;
-- Drop existing table: shop_details
DROP TABLE IF EXISTS `shop_details`;
-- Drop existing table: users
DROP TABLE IF EXISTS `users`;
-- Drop existing table: user_shop_purchase
DROP TABLE IF EXISTS `user_shop_purchase`;
-- Drop existing table: features
DROP TABLE IF EXISTS `features`;
-- Drop existing table: teams
DROP TABLE IF EXISTS `teams`;
-- Drop existing table: team_emblems
DROP TABLE IF EXISTS `team_emblems`;
-- Drop existing table: modules
DROP TABLE IF EXISTS `modules`;
-- Drop existing table: upgrades
DROP TABLE IF EXISTS `upgrades`;
-- Drop existing table: ranks
DROP TABLE IF EXISTS `ranks`;
-- Drop existing table: masters
DROP TABLE IF EXISTS `masters`;
-- Drop existing table: realm_steps
DROP TABLE IF EXISTS `realm_steps`;
-- Drop existing table: realm_ascensions
DROP TABLE IF EXISTS `realm_ascensions`;
-- Drop existing table: realm_majors
DROP TABLE IF EXISTS `realm_majors`;
-- Drop existing table: realms
DROP TABLE IF EXISTS `realms`;
-- Drop existing table: user_card_heroes
DROP TABLE IF EXISTS `user_card_heroes`;
-- Drop existing table: user_card_heroes_rank
DROP TABLE IF EXISTS `user_card_heroes_rank`;
-- Drop existing table: user_card_heroes_master
DROP TABLE IF EXISTS `user_card_heroes_master`;
-- Drop existing table: user_card_heroes_module
DROP TABLE IF EXISTS `user_card_heroes_module`;
-- Drop existing table: user_card_heroes_upgrade
DROP TABLE IF EXISTS `user_card_heroes_upgrade`;
-- Drop existing table: user_card_heroes_realm
DROP TABLE IF EXISTS `user_card_heroes_realm`;
-- Drop existing table: user_card_soldiers
DROP TABLE IF EXISTS `user_card_soldiers`;
-- Drop existing table: user_card_soldiers_rank
DROP TABLE IF EXISTS `user_card_soldiers_rank`;
-- Drop existing table: user_card_soldiers_master
DROP TABLE IF EXISTS `user_card_soldiers_master`;
-- Drop existing table: user_card_soldiers_module
DROP TABLE IF EXISTS `user_card_soldiers_module`;
-- Drop existing table: user_card_soldiers_upgrade
DROP TABLE IF EXISTS `user_card_soldiers_upgrade`;
-- Drop existing table: user_card_soldiers_realm
DROP TABLE IF EXISTS `user_card_soldiers_realm`;
-- Drop existing table: user_books
DROP TABLE IF EXISTS `user_books`;
-- Drop existing table: user_books_rank
DROP TABLE IF EXISTS `user_books_rank`;
-- Drop existing table: user_books_master
DROP TABLE IF EXISTS `user_books_master`;
-- Drop existing table: user_books_module
DROP TABLE IF EXISTS `user_books_module`;
-- Drop existing table: user_books_upgrade
DROP TABLE IF EXISTS `user_books_upgrade`;
-- Drop existing table: user_books_realm
DROP TABLE IF EXISTS `user_books_realm`;
-- Drop existing table: user_card_monsters
DROP TABLE IF EXISTS `user_card_monsters`;
-- Drop existing table: user_card_monsters_rank
DROP TABLE IF EXISTS `user_card_monsters_rank`;
-- Drop existing table: user_card_monsters_master
DROP TABLE IF EXISTS `user_card_monsters_master`;
-- Drop existing table: user_card_monsters_module
DROP TABLE IF EXISTS `user_card_monsters_module`;
-- Drop existing table: user_card_monsters_upgrade
DROP TABLE IF EXISTS `user_card_monsters_upgrade`;
-- Drop existing table: user_card_monsters_realm
DROP TABLE IF EXISTS `user_card_monsters_realm`;
-- Drop existing table: user_card_captains
DROP TABLE IF EXISTS `user_card_captains`;
-- Drop existing table: user_card_captains_rank
DROP TABLE IF EXISTS `user_card_captains_rank`;
-- Drop existing table: user_card_captains_master
DROP TABLE IF EXISTS `user_card_captains_master`;
-- Drop existing table: user_card_captains_module
DROP TABLE IF EXISTS `user_card_captains_module`;
-- Drop existing table: user_card_captains_upgrade
DROP TABLE IF EXISTS `user_card_captains_upgrade`;
-- Drop existing table: user_card_captains_realm
DROP TABLE IF EXISTS `user_card_captains_realm`;
-- Drop existing table: user_card_colonels
DROP TABLE IF EXISTS `user_card_colonels`;
-- Drop existing table: user_card_colonels_rank
DROP TABLE IF EXISTS `user_card_colonels_rank`;
-- Drop existing table: user_card_colonels_master
DROP TABLE IF EXISTS `user_card_colonels_master`;
-- Drop existing table: user_card_colonels_module
DROP TABLE IF EXISTS `user_card_colonels_module`;
-- Drop existing table: user_card_colonels_upgrade
DROP TABLE IF EXISTS `user_card_colonels_upgrade`;
-- Drop existing table: user_card_colonels_realm
DROP TABLE IF EXISTS `user_card_colonels_realm`;
-- Drop existing table: user_card_generals
DROP TABLE IF EXISTS `user_card_generals`;
-- Drop existing table: user_card_generals_rank
DROP TABLE IF EXISTS `user_card_generals_rank`;
-- Drop existing table: user_card_generals_master
DROP TABLE IF EXISTS `user_card_generals_master`;
-- Drop existing table: user_card_generals_module
DROP TABLE IF EXISTS `user_card_generals_module`;
-- Drop existing table: user_card_generals_upgrade
DROP TABLE IF EXISTS `user_card_generals_upgrade`;
-- Drop existing table: user_card_generals_realm
DROP TABLE IF EXISTS `user_card_generals_realm`;
-- Drop existing table: user_card_admirals
DROP TABLE IF EXISTS `user_card_admirals`;
-- Drop existing table: user_card_admirals_rank
DROP TABLE IF EXISTS `user_card_admirals_rank`;
-- Drop existing table: user_card_admirals_master
DROP TABLE IF EXISTS `user_card_admirals_master`;
-- Drop existing table: user_card_admirals_module
DROP TABLE IF EXISTS `user_card_admirals_module`;
-- Drop existing table: user_card_admirals_upgrade
DROP TABLE IF EXISTS `user_card_admirals_upgrade`;
-- Drop existing table: user_card_admirals_realm
DROP TABLE IF EXISTS `user_card_admirals_realm`;
-- Drop existing table: user_collaboration_equipments
DROP TABLE IF EXISTS `user_collaboration_equipments`;
-- Drop existing table: user_collaboration_equipments_module
DROP TABLE IF EXISTS `user_collaboration_equipments_module`;
-- Drop existing table: user_collaboration_equipments_upgrade
DROP TABLE IF EXISTS `user_collaboration_equipments_upgrade`;
-- Drop existing table: user_collaboration_equipments_realm
DROP TABLE IF EXISTS `user_collaboration_equipments_realm`;
-- Drop existing table: user_equipments
DROP TABLE IF EXISTS `user_equipments`;
-- Drop existing table: user_equipments_rank
DROP TABLE IF EXISTS `user_equipments_rank`;
-- Drop existing table: user_equipments_module
DROP TABLE IF EXISTS `user_equipments_module`;
-- Drop existing table: user_equipments_upgrade
DROP TABLE IF EXISTS `user_equipments_upgrade`;
-- Drop existing table: user_equipments_realm
DROP TABLE IF EXISTS `user_equipments_realm`;
-- Drop existing table: user_pets
DROP TABLE IF EXISTS `user_pets`;
-- Drop existing table: user_pets_rank
DROP TABLE IF EXISTS `user_pets_rank`;
-- Drop existing table: user_pets_master
DROP TABLE IF EXISTS `user_pets_master`;
-- Drop existing table: user_pets_module
DROP TABLE IF EXISTS `user_pets_module`;
-- Drop existing table: user_pets_upgrade
DROP TABLE IF EXISTS `user_pets_upgrade`;
-- Drop existing table: user_pets_realm
DROP TABLE IF EXISTS `user_pets_realm`;
-- Drop existing table: user_card_militaries
DROP TABLE IF EXISTS `user_card_militaries`;
-- Drop existing table: user_card_militaries_rank
DROP TABLE IF EXISTS `user_card_militaries_rank`;
-- Drop existing table: user_card_militaries_master
DROP TABLE IF EXISTS `user_card_militaries_master`;
-- Drop existing table: user_card_militaries_module
DROP TABLE IF EXISTS `user_card_militaries_module`;
-- Drop existing table: user_card_militaries_upgrade
DROP TABLE IF EXISTS `user_card_militaries_upgrade`;
-- Drop existing table: user_card_militaries_realm
DROP TABLE IF EXISTS `user_card_militaries_realm`;
-- Drop existing table: user_card_spells
DROP TABLE IF EXISTS `user_card_spells`;
-- Drop existing table: user_card_spells_rank
DROP TABLE IF EXISTS `user_card_spells_rank`;
-- Drop existing table: user_card_spells_master
DROP TABLE IF EXISTS `user_card_spells_master`;
-- Drop existing table: user_card_spells_module
DROP TABLE IF EXISTS `user_card_spells_module`;
-- Drop existing table: user_card_spells_upgrade
DROP TABLE IF EXISTS `user_card_spells_upgrade`;
-- Drop existing table: user_card_spells_realm
DROP TABLE IF EXISTS `user_card_spells_realm`;
-- Drop existing table: user_skills
DROP TABLE IF EXISTS `user_skills`;
-- Drop existing table: user_skills_module
DROP TABLE IF EXISTS `user_skills_module`;
-- Drop existing table: user_skills_upgrade
DROP TABLE IF EXISTS `user_skills_upgrade`;
-- Drop existing table: user_skills_realm
DROP TABLE IF EXISTS `user_skills_realm`;
-- Drop existing table: user_items
DROP TABLE IF EXISTS `user_items`;
-- Drop existing table: user_achievements
DROP TABLE IF EXISTS `user_achievements`;
-- Drop existing table: user_achievements_module
DROP TABLE IF EXISTS `user_achievements_module`;
-- Drop existing table: user_achievements_upgrade
DROP TABLE IF EXISTS `user_achievements_upgrade`;
-- Drop existing table: user_achievements_realm
DROP TABLE IF EXISTS `user_achievements_realm`;
-- Drop existing table: user_medals
DROP TABLE IF EXISTS `user_medals`;
-- Drop existing table: user_medals_module
DROP TABLE IF EXISTS `user_medals_module`;
-- Drop existing table: user_medals_upgrade
DROP TABLE IF EXISTS `user_medals_upgrade`;
-- Drop existing table: user_medals_realm
DROP TABLE IF EXISTS `user_medals_realm`;
-- Drop existing table: user_symbols
DROP TABLE IF EXISTS `user_symbols`;
-- Drop existing table: user_symbols_module
DROP TABLE IF EXISTS `user_symbols_module`;
-- Drop existing table: user_symbols_upgrade
DROP TABLE IF EXISTS `user_symbols_upgrade`;
-- Drop existing table: user_symbols_realm
DROP TABLE IF EXISTS `user_symbols_realm`;
-- Drop existing table: user_titles
DROP TABLE IF EXISTS `user_titles`;
-- Drop existing table: user_titles_module
DROP TABLE IF EXISTS `user_titles_module`;
-- Drop existing table: user_titles_upgrade
DROP TABLE IF EXISTS `user_titles_upgrade`;
-- Drop existing table: user_titles_realm
DROP TABLE IF EXISTS `user_titles_realm`;
-- Drop existing table: user_borders
DROP TABLE IF EXISTS `user_borders`;
-- Drop existing table: user_borders_module
DROP TABLE IF EXISTS `user_borders_module`;
-- Drop existing table: user_borders_upgrade
DROP TABLE IF EXISTS `user_borders_upgrade`;
-- Drop existing table: user_borders_realm
DROP TABLE IF EXISTS `user_borders_realm`;
-- Drop existing table: user_avatars
DROP TABLE IF EXISTS `user_avatars`;
-- Drop existing table: user_avatars_module
DROP TABLE IF EXISTS `user_avatars_module`;
-- Drop existing table: user_avatars_upgrade
DROP TABLE IF EXISTS `user_avatars_upgrade`;
-- Drop existing table: user_avatars_realm
DROP TABLE IF EXISTS `user_avatars_realm`;
-- Drop existing table: user_collaborations
DROP TABLE IF EXISTS `user_collaborations`;
-- Drop existing table: user_collaborations_module
DROP TABLE IF EXISTS `user_collaborations_module`;
-- Drop existing table: user_collaborations_upgrade
DROP TABLE IF EXISTS `user_collaborations_upgrade`;
-- Drop existing table: user_collaborations_realm
DROP TABLE IF EXISTS `user_collaborations_realm`;
-- Drop existing table: user_relics
DROP TABLE IF EXISTS `user_relics`;
-- Drop existing table: user_relics_module
DROP TABLE IF EXISTS `user_relics_module`;
-- Drop existing table: user_relics_upgrade
DROP TABLE IF EXISTS `user_relics_upgrade`;
-- Drop existing table: user_relics_realm
DROP TABLE IF EXISTS `user_relics_realm`;
-- Drop existing table: user_magic_formation_circles
DROP TABLE IF EXISTS `user_magic_formation_circles`;
-- Drop existing table: user_magic_formation_circles_module
DROP TABLE IF EXISTS `user_magic_formation_circles_module`;
-- Drop existing table: user_magic_formation_circles_upgrade
DROP TABLE IF EXISTS `user_magic_formation_circles_upgrade`;
-- Drop existing table: user_magic_formation_circles_realm
DROP TABLE IF EXISTS `user_magic_formation_circles_realm`;
-- Drop existing table: user_talismans
DROP TABLE IF EXISTS `user_talismans`;
-- Drop existing table: user_talismans_module
DROP TABLE IF EXISTS `user_talismans_module`;
-- Drop existing table: user_talismans_upgrade
DROP TABLE IF EXISTS `user_talismans_upgrade`;
-- Drop existing table: user_talismans_realm
DROP TABLE IF EXISTS `user_talismans_realm`;
-- Drop existing table: user_puppets
DROP TABLE IF EXISTS `user_puppets`;
-- Drop existing table: user_puppets_module
DROP TABLE IF EXISTS `user_puppets_module`;
-- Drop existing table: user_puppets_upgrade
DROP TABLE IF EXISTS `user_puppets_upgrade`;
-- Drop existing table: user_puppets_realm
DROP TABLE IF EXISTS `user_puppets_realm`;
-- Drop existing table: user_alchemies
DROP TABLE IF EXISTS `user_alchemies`;
-- Drop existing table: user_alchemies_module
DROP TABLE IF EXISTS `user_alchemies_module`;
-- Drop existing table: user_alchemies_upgrade
DROP TABLE IF EXISTS `user_alchemies_upgrade`;
-- Drop existing table: user_alchemies_realm
DROP TABLE IF EXISTS `user_alchemies_realm`;
-- Drop existing table: user_forges
DROP TABLE IF EXISTS `user_forges`;
-- Drop existing table: user_forges_module
DROP TABLE IF EXISTS `user_forges_module`;
-- Drop existing table: user_forges_upgrade
DROP TABLE IF EXISTS `user_forges_upgrade`;
-- Drop existing table: user_forges_realm
DROP TABLE IF EXISTS `user_forges_realm`;
-- Drop existing table: user_card_lives
DROP TABLE IF EXISTS `user_card_lives`;
-- Drop existing table: user_card_lives_module
DROP TABLE IF EXISTS `user_card_lives_module`;
-- Drop existing table: user_card_lives_upgrade
DROP TABLE IF EXISTS `user_card_lives_upgrade`;
-- Drop existing table: user_card_lives_realm
DROP TABLE IF EXISTS `user_card_lives_realm`;
-- Drop existing table: user_artworks
DROP TABLE IF EXISTS `user_artworks`;
-- Drop existing table: user_artworks_module
DROP TABLE IF EXISTS `user_artworks_module`;
-- Drop existing table: user_artworks_upgrade
DROP TABLE IF EXISTS `user_artworks_upgrade`;
-- Drop existing table: user_artworks_realm
DROP TABLE IF EXISTS `user_artworks_realm`;
-- Drop existing table: user_spirit_beasts
DROP TABLE IF EXISTS `user_spirit_beasts`;
-- Drop existing table: user_spirit_beasts_module
DROP TABLE IF EXISTS `user_spirit_beasts_module`;
-- Drop existing table: user_spirit_beasts_upgrade
DROP TABLE IF EXISTS `user_spirit_beasts_upgrade`;
-- Drop existing table: user_spirit_beasts_realm
DROP TABLE IF EXISTS `user_spirit_beasts_realm`;
-- Drop existing table: user_spirit_cards
DROP TABLE IF EXISTS `user_spirit_cards`;
-- Drop existing table: user_spirit_cards_module
DROP TABLE IF EXISTS `user_spirit_cards_module`;
-- Drop existing table: user_spirit_cards_upgrade
DROP TABLE IF EXISTS `user_spirit_cards_upgrade`;
-- Drop existing table: user_spirit_cards_realm
DROP TABLE IF EXISTS `user_spirit_cards_realm`;
-- Drop existing table: user_architectures
DROP TABLE IF EXISTS `user_architectures`;
-- Drop existing table: user_architectures_module
DROP TABLE IF EXISTS `user_architectures_module`;
-- Drop existing table: user_architectures_upgrade
DROP TABLE IF EXISTS `user_architectures_upgrade`;
-- Drop existing table: user_architectures_realm
DROP TABLE IF EXISTS `user_architectures_realm`;
-- Drop existing table: user_technologies
DROP TABLE IF EXISTS `user_technologies`;
-- Drop existing table: user_technologies_module
DROP TABLE IF EXISTS `user_technologies_module`;
-- Drop existing table: user_technologies_upgrade
DROP TABLE IF EXISTS `user_technologies_upgrade`;
-- Drop existing table: user_technologies_realm
DROP TABLE IF EXISTS `user_technologies_realm`;
-- Drop existing table: user_vehicles
DROP TABLE IF EXISTS `user_vehicles`;
-- Drop existing table: user_vehicles_module
DROP TABLE IF EXISTS `user_vehicles_module`;
-- Drop existing table: user_vehicles_upgrade
DROP TABLE IF EXISTS `user_vehicles_upgrade`;
-- Drop existing table: user_vehicles_realm
DROP TABLE IF EXISTS `user_vehicles_realm`;
-- Drop existing table: user_artifacts
DROP TABLE IF EXISTS `user_artifacts`;
-- Drop existing table: user_artifacts_module
DROP TABLE IF EXISTS `user_artifacts_module`;
-- Drop existing table: user_artifacts_upgrade
DROP TABLE IF EXISTS `user_artifacts_upgrade`;
-- Drop existing table: user_artifacts_realm
DROP TABLE IF EXISTS `user_artifacts_realm`;
-- Drop existing table: user_cores
DROP TABLE IF EXISTS `user_cores`;
-- Drop existing table: user_cores_module
DROP TABLE IF EXISTS `user_cores_module`;
-- Drop existing table: user_cores_upgrade
DROP TABLE IF EXISTS `user_cores_upgrade`;
-- Drop existing table: user_cores_realm
DROP TABLE IF EXISTS `user_cores_realm`;
-- Drop existing table: user_weapons
DROP TABLE IF EXISTS `user_weapons`;
-- Drop existing table: user_weapons_module
DROP TABLE IF EXISTS `user_weapons_module`;
-- Drop existing table: user_weapons_upgrade
DROP TABLE IF EXISTS `user_weapons_upgrade`;
-- Drop existing table: user_weapons_realm
DROP TABLE IF EXISTS `user_weapons_realm`;
-- Drop existing table: user_robots
DROP TABLE IF EXISTS `user_robots`;
-- Drop existing table: user_robots_module
DROP TABLE IF EXISTS `user_robots_module`;
-- Drop existing table: user_robots_upgrade
DROP TABLE IF EXISTS `user_robots_upgrade`;
-- Drop existing table: user_robots_realm
DROP TABLE IF EXISTS `user_robots_realm`;
-- Drop existing table: user_badges
DROP TABLE IF EXISTS `user_badges`;
-- Drop existing table: user_badges_module
DROP TABLE IF EXISTS `user_badges_module`;
-- Drop existing table: user_badges_upgrade
DROP TABLE IF EXISTS `user_badges_upgrade`;
-- Drop existing table: user_badges_realm
DROP TABLE IF EXISTS `user_badges_realm`;
-- Drop existing table: user_mecha_beasts
DROP TABLE IF EXISTS `user_mecha_beasts`;
-- Drop existing table: user_mecha_beasts_module
DROP TABLE IF EXISTS `user_mecha_beasts_module`;
-- Drop existing table: user_mecha_beasts_upgrade
DROP TABLE IF EXISTS `user_mecha_beasts_upgrade`;
-- Drop existing table: user_mecha_beasts_realm
DROP TABLE IF EXISTS `user_mecha_beasts_realm`;
-- Drop existing table: user_runes
DROP TABLE IF EXISTS `user_runes`;
-- Drop existing table: user_runes_module
DROP TABLE IF EXISTS `user_runes_module`;
-- Drop existing table: user_runes_upgrade
DROP TABLE IF EXISTS `user_runes_upgrade`;
-- Drop existing table: user_runes_realm
DROP TABLE IF EXISTS `user_runes_realm`;
-- Drop existing table: user_furnitures
DROP TABLE IF EXISTS `user_furnitures`;
-- Drop existing table: user_furnitures_module
DROP TABLE IF EXISTS `user_furnitures_module`;
-- Drop existing table: user_furnitures_upgrade
DROP TABLE IF EXISTS `user_furnitures_upgrade`;
-- Drop existing table: user_furnitures_realm
DROP TABLE IF EXISTS `user_furnitures_realm`;
-- Drop existing table: user_foods
DROP TABLE IF EXISTS `user_foods`;
-- Drop existing table: user_foods_module
DROP TABLE IF EXISTS `user_foods_module`;
-- Drop existing table: user_foods_upgrade
DROP TABLE IF EXISTS `user_foods_upgrade`;
-- Drop existing table: user_foods_realm
DROP TABLE IF EXISTS `user_foods_realm`;
-- Drop existing table: user_beverages
DROP TABLE IF EXISTS `user_beverages`;
-- Drop existing table: user_beverages_module
DROP TABLE IF EXISTS `user_beverages_module`;
-- Drop existing table: user_beverages_upgrade
DROP TABLE IF EXISTS `user_beverages_upgrade`;
-- Drop existing table: user_beverages_realm
DROP TABLE IF EXISTS `user_beverages_realm`;
-- Drop existing table: user_buildings
DROP TABLE IF EXISTS `user_buildings`;
-- Drop existing table: user_buildings_module
DROP TABLE IF EXISTS `user_buildings_module`;
-- Drop existing table: user_buildings_upgrade
DROP TABLE IF EXISTS `user_buildings_upgrade`;
-- Drop existing table: user_buildings_realm
DROP TABLE IF EXISTS `user_buildings_realm`;
-- Drop existing table: user_plants
DROP TABLE IF EXISTS `user_plants`;
-- Drop existing table: user_plants_module
DROP TABLE IF EXISTS `user_plants_module`;
-- Drop existing table: user_plants_upgrade
DROP TABLE IF EXISTS `user_plants_upgrade`;
-- Drop existing table: user_plants_realm
DROP TABLE IF EXISTS `user_plants_realm`;
-- Drop existing table: user_fashions
DROP TABLE IF EXISTS `user_fashions`;
-- Drop existing table: user_fashions_module
DROP TABLE IF EXISTS `user_fashions_module`;
-- Drop existing table: user_fashions_upgrade
DROP TABLE IF EXISTS `user_fashions_upgrade`;
-- Drop existing table: user_fashions_realm
DROP TABLE IF EXISTS `user_fashions_realm`;
-- Drop existing table: user_emojis
DROP TABLE IF EXISTS `user_emojis`;
-- Drop existing table: user_emojis_module
DROP TABLE IF EXISTS `user_emojis_module`;
-- Drop existing table: user_emojis_upgrade
DROP TABLE IF EXISTS `user_emojis_upgrade`;
-- Drop existing table: user_emojis_realm
DROP TABLE IF EXISTS `user_emojis_realm`;
-- Drop existing table: user_outfits
DROP TABLE IF EXISTS `user_outfits`;
-- Drop existing table: user_outfits_module
DROP TABLE IF EXISTS `user_outfits_module`;
-- Drop existing table: user_outfits_upgrade
DROP TABLE IF EXISTS `user_outfits_upgrade`;
-- Drop existing table: user_outfits_realm
DROP TABLE IF EXISTS `user_outfits_realm`;
-- Drop existing table: user_bases
DROP TABLE IF EXISTS `user_bases`;
-- Drop existing table: user_cities
DROP TABLE IF EXISTS `user_cities`;
-- Drop existing table: user_employees
DROP TABLE IF EXISTS `user_employees`;
-- Drop existing table: user_worlds
DROP TABLE IF EXISTS `user_worlds`;
-- Drop existing table: user_trains
DROP TABLE IF EXISTS `user_trains`;
-- Drop existing table: user_settings
DROP TABLE IF EXISTS `user_settings`;
-- Drop existing table: card_heroes_gallery
DROP TABLE IF EXISTS `card_heroes_gallery`;
-- Drop existing table: books_gallery
DROP TABLE IF EXISTS `books_gallery`;
-- Drop existing table: card_monsters_gallery
DROP TABLE IF EXISTS `card_monsters_gallery`;
-- Drop existing table: card_captains_gallery
DROP TABLE IF EXISTS `card_captains_gallery`;
-- Drop existing table: card_colonels_gallery
DROP TABLE IF EXISTS `card_colonels_gallery`;
-- Drop existing table: card_generals_gallery
DROP TABLE IF EXISTS `card_generals_gallery`;
-- Drop existing table: card_admirals_gallery
DROP TABLE IF EXISTS `card_admirals_gallery`;
-- Drop existing table: card_soldiers_gallery
DROP TABLE IF EXISTS `card_soldiers_gallery`;
-- Drop existing table: achievements_gallery
DROP TABLE IF EXISTS `achievements_gallery`;
-- Drop existing table: collaboration_equipments_gallery
DROP TABLE IF EXISTS `collaboration_equipments_gallery`;
-- Drop existing table: equipments_gallery
DROP TABLE IF EXISTS `equipments_gallery`;
-- Drop existing table: pets_gallery
DROP TABLE IF EXISTS `pets_gallery`;
-- Drop existing table: card_militaries_gallery
DROP TABLE IF EXISTS `card_militaries_gallery`;
-- Drop existing table: card_spells_gallery
DROP TABLE IF EXISTS `card_spells_gallery`;
-- Drop existing table: skills_gallery
DROP TABLE IF EXISTS `skills_gallery`;
-- Drop existing table: medals_gallery
DROP TABLE IF EXISTS `medals_gallery`;
-- Drop existing table: titles_gallery
DROP TABLE IF EXISTS `titles_gallery`;
-- Drop existing table: borders_gallery
DROP TABLE IF EXISTS `borders_gallery`;
-- Drop existing table: avatars_gallery
DROP TABLE IF EXISTS `avatars_gallery`;
-- Drop existing table: symbols_gallery
DROP TABLE IF EXISTS `symbols_gallery`;
-- Drop existing table: collaborations_gallery
DROP TABLE IF EXISTS `collaborations_gallery`;
-- Drop existing table: relics_gallery
DROP TABLE IF EXISTS `relics_gallery`;
-- Drop existing table: magic_formation_circles_gallery
DROP TABLE IF EXISTS `magic_formation_circles_gallery`;
-- Drop existing table: talismans_gallery
DROP TABLE IF EXISTS `talismans_gallery`;
-- Drop existing table: puppets_gallery
DROP TABLE IF EXISTS `puppets_gallery`;
-- Drop existing table: alchemies_gallery
DROP TABLE IF EXISTS `alchemies_gallery`;
-- Drop existing table: forges_gallery
DROP TABLE IF EXISTS `forges_gallery`;
-- Drop existing table: card_lives_gallery
DROP TABLE IF EXISTS `card_lives_gallery`;
-- Drop existing table: artworks_gallery
DROP TABLE IF EXISTS `artworks_gallery`;
-- Drop existing table: spirit_beasts_gallery
DROP TABLE IF EXISTS `spirit_beasts_gallery`;
-- Drop existing table: spirit_cards_gallery
DROP TABLE IF EXISTS `spirit_cards_gallery`;
-- Drop existing table: architectures_gallery
DROP TABLE IF EXISTS `architectures_gallery`;
-- Drop existing table: technologies_gallery
DROP TABLE IF EXISTS `technologies_gallery`;
-- Drop existing table: vehicles_gallery
DROP TABLE IF EXISTS `vehicles_gallery`;
-- Drop existing table: artifacts_gallery
DROP TABLE IF EXISTS `artifacts_gallery`;
-- Drop existing table: cores_gallery
DROP TABLE IF EXISTS `cores_gallery`;
-- Drop existing table: weapons_gallery
DROP TABLE IF EXISTS `weapons_gallery`;
-- Drop existing table: robots_gallery
DROP TABLE IF EXISTS `robots_gallery`;
-- Drop existing table: badges_gallery
DROP TABLE IF EXISTS `badges_gallery`;
-- Drop existing table: mecha_beasts_gallery
DROP TABLE IF EXISTS `mecha_beasts_gallery`;
-- Drop existing table: runes_gallery
DROP TABLE IF EXISTS `runes_gallery`;
-- Drop existing table: furnitures_gallery
DROP TABLE IF EXISTS `furnitures_gallery`;
-- Drop existing table: foods_gallery
DROP TABLE IF EXISTS `foods_gallery`;
-- Drop existing table: beverages_gallery
DROP TABLE IF EXISTS `beverages_gallery`;
-- Drop existing table: buildings_gallery
DROP TABLE IF EXISTS `buildings_gallery`;
-- Drop existing table: plants_gallery
DROP TABLE IF EXISTS `plants_gallery`;
-- Drop existing table: fashions_gallery
DROP TABLE IF EXISTS `fashions_gallery`;
-- Drop existing table: emojis_gallery
DROP TABLE IF EXISTS `emojis_gallery`;
-- Drop existing table: outfits_gallery
DROP TABLE IF EXISTS `outfits_gallery`;
-- Drop existing table: user_currencies
DROP TABLE IF EXISTS `user_currencies`;
-- Drop existing table: mails
DROP TABLE IF EXISTS `mails`;
-- Drop existing table: mail_items
DROP TABLE IF EXISTS `mail_items`;
-- Drop existing table: user_mails
DROP TABLE IF EXISTS `user_mails`;
-- Drop existing table: game_item_catalog
DROP TABLE IF EXISTS `game_item_catalog`;
-- Drop existing table: user_game_item_catalog
DROP TABLE IF EXISTS `user_game_item_catalog`;
-- Drop existing table: user_powers
DROP TABLE IF EXISTS `user_powers`;
-- Drop existing table: user_stats
DROP TABLE IF EXISTS `user_stats`;
-- Drop existing table: animes
DROP TABLE IF EXISTS `animes`;
-- Drop existing table: user_animes
DROP TABLE IF EXISTS `user_animes`;
-- Drop existing table: science_fictions
DROP TABLE IF EXISTS `science_fictions`;
-- Drop existing table: user_science_fictions
DROP TABLE IF EXISTS `user_science_fictions`;
-- Drop existing table: researchs
DROP TABLE IF EXISTS `researchs`;
-- Drop existing table: user_researchs
DROP TABLE IF EXISTS `user_researchs`;
-- Drop existing table: archives
DROP TABLE IF EXISTS `archives`;
-- Drop existing table: user_archives
DROP TABLE IF EXISTS `user_archives`;
-- Drop existing table: universes
DROP TABLE IF EXISTS `universes`;
-- Drop existing table: user_universes
DROP TABLE IF EXISTS `user_universes`;
-- Drop existing table: hiins
DROP TABLE IF EXISTS `hiins`;
-- Drop existing table: user_hiins
DROP TABLE IF EXISTS `user_hiins`;
-- Drop existing table: sswns
DROP TABLE IF EXISTS `sswns`;
-- Drop existing table: user_sswns
DROP TABLE IF EXISTS `user_sswns`;
-- Drop existing table: hitns
DROP TABLE IF EXISTS `hitns`;
-- Drop existing table: user_hitns
DROP TABLE IF EXISTS `user_hitns`;
-- Drop existing table: hihns
DROP TABLE IF EXISTS `hihns`;
-- Drop existing table: user_hihns
DROP TABLE IF EXISTS `user_hihns`;
-- Drop existing table: hiens
DROP TABLE IF EXISTS `hiens`;
-- Drop existing table: user_hiens
DROP TABLE IF EXISTS `user_hiens`;
-- Drop existing table: hicas
DROP TABLE IF EXISTS `hicas`;
-- Drop existing table: user_hicas
DROP TABLE IF EXISTS `user_hicas`;
-- Drop existing table: hirns
DROP TABLE IF EXISTS `hirns`;
-- Drop existing table: user_hirns
DROP TABLE IF EXISTS `user_hirns`;
-- Drop existing table: hidcs
DROP TABLE IF EXISTS `hidcs`;
-- Drop existing table: user_hidcs
DROP TABLE IF EXISTS `user_hidcs`;
-- Drop existing table: hicbs
DROP TABLE IF EXISTS `hicbs`;
-- Drop existing table: user_hicbs
DROP TABLE IF EXISTS `user_hicbs`;
-- Drop existing table: hisns
DROP TABLE IF EXISTS `hisns`;
-- Drop existing table: user_hisns
DROP TABLE IF EXISTS `user_hisns`;
-- Drop existing table: cosmic_imprINTs
DROP TABLE IF EXISTS `cosmic_imprINTs`;
-- Drop existing table: user_cosmic_imprINTs
DROP TABLE IF EXISTS `user_cosmic_imprINTs`;
-- Drop existing table: primordial_imprINTs
DROP TABLE IF EXISTS `primordial_imprINTs`;
-- Drop existing table: user_primordial_imprINTs
DROP TABLE IF EXISTS `user_primordial_imprINTs`;
-- Drop existing table: path_of_lord_imprINTs
DROP TABLE IF EXISTS `path_of_lord_imprINTs`;
-- Drop existing table: user_path_of_lord_imprINTs
DROP TABLE IF EXISTS `user_path_of_lord_imprINTs`;
-- Drop existing table: user_gear_equipment
DROP TABLE IF EXISTS `user_gear_equipment`;
-- Drop existing table: user_gear_equipment_detail
DROP TABLE IF EXISTS `user_gear_equipment_detail`;
-- Drop existing table: user_card_heroes_gear_equipment
DROP TABLE IF EXISTS `user_card_heroes_gear_equipment`;
-- Drop existing table: user_card_captains_gear_equipment
DROP TABLE IF EXISTS `user_card_captains_gear_equipment`;
-- Drop existing table: user_card_colonels_gear_equipment
DROP TABLE IF EXISTS `user_card_colonels_gear_equipment`;
-- Drop existing table: user_card_generals_gear_equipment
DROP TABLE IF EXISTS `user_card_generals_gear_equipment`;
-- Drop existing table: user_card_admirals_gear_equipment
DROP TABLE IF EXISTS `user_card_admirals_gear_equipment`;
-- Drop existing table: user_card_monsters_gear_equipment
DROP TABLE IF EXISTS `user_card_monsters_gear_equipment`;
-- Drop existing table: user_card_militaries_gear_equipment
DROP TABLE IF EXISTS `user_card_militaries_gear_equipment`;
-- Drop existing table: user_card_soldiers_gear_equipment
DROP TABLE IF EXISTS `user_card_soldiers_gear_equipment`;
-- Drop existing table: user_card_spells_gear_equipment
DROP TABLE IF EXISTS `user_card_spells_gear_equipment`;
-- Drop existing table: card_heroes_skills
DROP TABLE IF EXISTS `card_heroes_skills`;
-- Drop existing table: card_captains_skills
DROP TABLE IF EXISTS `card_captains_skills`;
-- Drop existing table: card_colonels_skills
DROP TABLE IF EXISTS `card_colonels_skills`;
-- Drop existing table: card_generals_skills
DROP TABLE IF EXISTS `card_generals_skills`;
-- Drop existing table: card_admirals_skills
DROP TABLE IF EXISTS `card_admirals_skills`;
-- Drop existing table: card_militaries_skills
DROP TABLE IF EXISTS `card_militaries_skills`;
-- Drop existing table: card_monsters_skills
DROP TABLE IF EXISTS `card_monsters_skills`;
-- Drop existing table: card_spells_skills
DROP TABLE IF EXISTS `card_spells_skills`;
-- Drop existing table: card_soldiers_skills
DROP TABLE IF EXISTS `card_soldiers_skills`;
-- Drop existing table: card_captain_trade
DROP TABLE IF EXISTS `card_captain_trade`;
-- Drop existing table: card_colonel_trade
DROP TABLE IF EXISTS `card_colonel_trade`;
-- Drop existing table: card_general_trade
DROP TABLE IF EXISTS `card_general_trade`;
-- Drop existing table: card_admiral_trade
DROP TABLE IF EXISTS `card_admiral_trade`;
-- Drop existing table: book_trade
DROP TABLE IF EXISTS `book_trade`;
-- Drop existing table: border_trade
DROP TABLE IF EXISTS `border_trade`;
-- Drop existing table: avatar_trade
DROP TABLE IF EXISTS `avatar_trade`;
-- Drop existing table: card_hero_trade
DROP TABLE IF EXISTS `card_hero_trade`;
-- Drop existing table: collaboration_trade
DROP TABLE IF EXISTS `collaboration_trade`;
-- Drop existing table: collaboration_equipment_trade
DROP TABLE IF EXISTS `collaboration_equipment_trade`;
-- Drop existing table: equipment_trade
DROP TABLE IF EXISTS `equipment_trade`;
-- Drop existing table: skill_trade
DROP TABLE IF EXISTS `skill_trade`;
-- Drop existing table: item_trade
DROP TABLE IF EXISTS `item_trade`;
-- Drop existing table: medal_trade
DROP TABLE IF EXISTS `medal_trade`;
-- Drop existing table: pet_trade
DROP TABLE IF EXISTS `pet_trade`;
-- Drop existing table: symbol_trade
DROP TABLE IF EXISTS `symbol_trade`;
-- Drop existing table: title_trade
DROP TABLE IF EXISTS `title_trade`;
-- Drop existing table: card_monster_trade
DROP TABLE IF EXISTS `card_monster_trade`;
-- Drop existing table: achievement_trade
DROP TABLE IF EXISTS `achievement_trade`;
-- Drop existing table: card_military_trade
DROP TABLE IF EXISTS `card_military_trade`;
-- Drop existing table: card_spell_trade
DROP TABLE IF EXISTS `card_spell_trade`;
-- Drop existing table: relic_trade
DROP TABLE IF EXISTS `relic_trade`;
-- Drop existing table: magic_formation_circle_trade
DROP TABLE IF EXISTS `magic_formation_circle_trade`;
-- Drop existing table: talisman_trade
DROP TABLE IF EXISTS `talisman_trade`;
-- Drop existing table: puppet_trade
DROP TABLE IF EXISTS `puppet_trade`;
-- Drop existing table: alchemy_trade
DROP TABLE IF EXISTS `alchemy_trade`;
-- Drop existing table: forge_trade
DROP TABLE IF EXISTS `forge_trade`;
-- Drop existing table: card_life_trade
DROP TABLE IF EXISTS `card_life_trade`;
-- Drop existing table: artwork_trade
DROP TABLE IF EXISTS `artwork_trade`;
-- Drop existing table: spirit_beast_trade
DROP TABLE IF EXISTS `spirit_beast_trade`;
-- Drop existing table: spirit_card_trade
DROP TABLE IF EXISTS `spirit_card_trade`;
-- Drop existing table: architecture_trade
DROP TABLE IF EXISTS `architecture_trade`;
-- Drop existing table: technology_trade
DROP TABLE IF EXISTS `technology_trade`;
-- Drop existing table: vehicle_trade
DROP TABLE IF EXISTS `vehicle_trade`;
-- Drop existing table: artifact_trade
DROP TABLE IF EXISTS `artifact_trade`;
-- Drop existing table: core_trade
DROP TABLE IF EXISTS `core_trade`;
-- Drop existing table: weapon_trade
DROP TABLE IF EXISTS `weapon_trade`;
-- Drop existing table: robot_trade
DROP TABLE IF EXISTS `robot_trade`;
-- Drop existing table: badge_trade
DROP TABLE IF EXISTS `badge_trade`;
-- Drop existing table: mecha_beast_trade
DROP TABLE IF EXISTS `mecha_beast_trade`;
-- Drop existing table: rune_trade
DROP TABLE IF EXISTS `rune_trade`;
-- Drop existing table: furniture_trade
DROP TABLE IF EXISTS `furniture_trade`;
-- Drop existing table: food_trade
DROP TABLE IF EXISTS `food_trade`;
-- Drop existing table: beverage_trade
DROP TABLE IF EXISTS `beverage_trade`;
-- Drop existing table: building_trade
DROP TABLE IF EXISTS `building_trade`;
-- Drop existing table: plant_trade
DROP TABLE IF EXISTS `plant_trade`;
-- Drop existing table: fashion_trade
DROP TABLE IF EXISTS `fashion_trade`;
-- Drop existing table: emoji_trade
DROP TABLE IF EXISTS `emoji_trade`;
-- Drop existing table: card_soldier_trade
DROP TABLE IF EXISTS `card_soldier_trade`;
-- Drop existing table: outfit_trade
DROP TABLE IF EXISTS `outfit_trade`;
-- Drop existing table: game_architectures
DROP TABLE IF EXISTS `game_architectures`;
-- Drop existing table: game_architecture_categories
DROP TABLE IF EXISTS `game_architecture_categories`;
-- Drop existing table: game_architecture_tools
DROP TABLE IF EXISTS `game_architecture_tools`;
-- Drop existing table: user_game_architectures
DROP TABLE IF EXISTS `user_game_architectures`;
-- Drop existing table: user_game_architecture_tools
DROP TABLE IF EXISTS `user_game_architecture_tools`;
-- Drop existing table: campaigns
DROP TABLE IF EXISTS `campaigns`;
-- Drop existing table: campaign_details
DROP TABLE IF EXISTS `campaign_details`;
-- Drop existing table: campaign_detail_card_heroes
DROP TABLE IF EXISTS `campaign_detail_card_heroes`;
-- Drop existing table: campaign_rewards
DROP TABLE IF EXISTS `campaign_rewards`;
-- Drop existing table: user_campaign
DROP TABLE IF EXISTS `user_campaign`;
-- Drop existing table: quests
DROP TABLE IF EXISTS `quests`;
-- Drop existing table: player_quests
DROP TABLE IF EXISTS `player_quests`;
-- Drop existing table: quest_rewards
DROP TABLE IF EXISTS `quest_rewards`;
-- Drop existing table: arena_mode
DROP TABLE IF EXISTS `arena_mode`;
-- Drop existing table: arena
DROP TABLE IF EXISTS `arena`;
-- Drop existing table: arena_participant
DROP TABLE IF EXISTS `arena_participant`;
-- Drop existing table: arena_team
DROP TABLE IF EXISTS `arena_team`;
-- Drop existing table: tower_mode
DROP TABLE IF EXISTS `tower_mode`;
-- Drop existing table: tower_floor
DROP TABLE IF EXISTS `tower_floor`;
-- Drop existing table: tower_floor_enemy
DROP TABLE IF EXISTS `tower_floor_enemy`;
-- Drop existing table: tower_rewards
DROP TABLE IF EXISTS `tower_rewards`;
-- Drop existing table: card_hero_emblem
DROP TABLE IF EXISTS `card_hero_emblem`;
-- Drop existing table: card_captain_emblem
DROP TABLE IF EXISTS `card_captain_emblem`;
-- Drop existing table: card_colonel_emblem
DROP TABLE IF EXISTS `card_colonel_emblem`;
-- Drop existing table: card_general_emblem
DROP TABLE IF EXISTS `card_general_emblem`;
-- Drop existing table: card_admiral_emblem
DROP TABLE IF EXISTS `card_admiral_emblem`;
-- Drop existing table: card_monster_emblem
DROP TABLE IF EXISTS `card_monster_emblem`;
-- Drop existing table: card_military_emblem
DROP TABLE IF EXISTS `card_military_emblem`;
-- Drop existing table: card_spell_emblem
DROP TABLE IF EXISTS `card_spell_emblem`;
-- Drop existing table: card_soldier_emblem
DROP TABLE IF EXISTS `card_soldier_emblem`;
-- Drop existing table: card_hero_class
DROP TABLE IF EXISTS `card_hero_class`;
-- Drop existing table: card_captain_class
DROP TABLE IF EXISTS `card_captain_class`;
-- Drop existing table: card_colonel_class
DROP TABLE IF EXISTS `card_colonel_class`;
-- Drop existing table: card_general_class
DROP TABLE IF EXISTS `card_general_class`;
-- Drop existing table: card_admiral_class
DROP TABLE IF EXISTS `card_admiral_class`;
-- Drop existing table: card_monster_class
DROP TABLE IF EXISTS `card_monster_class`;
-- Drop existing table: card_military_class
DROP TABLE IF EXISTS `card_military_class`;
-- Drop existing table: card_spell_class
DROP TABLE IF EXISTS `card_spell_class`;
-- Drop existing table: card_soldier_class
DROP TABLE IF EXISTS `card_soldier_class`;
-- Drop existing table: master_board
DROP TABLE IF EXISTS `master_board`;
-- Drop existing table: user_master_board
DROP TABLE IF EXISTS `user_master_board`;
-- Drop existing table: daily_checkin
DROP TABLE IF EXISTS `daily_checkin`;
-- Drop existing table: user_daily_checkin
DROP TABLE IF EXISTS `user_daily_checkin`;
-- Drop existing table: recipes
DROP TABLE IF EXISTS `recipes`;
-- Drop existing table: recipe_levels
DROP TABLE IF EXISTS `recipe_levels`;
-- Drop existing table: recipe_details
DROP TABLE IF EXISTS `recipe_details`;
-- Drop existing table: recipe_level_items
DROP TABLE IF EXISTS `recipe_level_items`;
-- Drop existing table: tradings
DROP TABLE IF EXISTS `tradings`;
-- Drop existing table: trading_materials_required
DROP TABLE IF EXISTS `trading_materials_required`;
-- Drop existing table: trading_materials_produced
DROP TABLE IF EXISTS `trading_materials_produced`;
-- Drop existing table: feature_recipe
DROP TABLE IF EXISTS `feature_recipe`;
-- Drop existing table: effects
DROP TABLE IF EXISTS `effects`;
-- Drop existing table: effect_property
DROP TABLE IF EXISTS `effect_property`;
-- Drop existing table: effect_action
DROP TABLE IF EXISTS `effect_action`;
-- Drop existing table: effect_property_action
DROP TABLE IF EXISTS `effect_property_action`;
-- Drop existing table: skill_effect
DROP TABLE IF EXISTS `skill_effect`;
-- Drop existing table: skill_patterns
DROP TABLE IF EXISTS `skill_patterns`;
-- Drop existing table: card_dark_world_effect
DROP TABLE IF EXISTS `card_dark_world_effect`;
-- Drop existing table: card_light_world_effect
DROP TABLE IF EXISTS `card_light_world_effect`;
-- Drop existing table: shop_packages
DROP TABLE IF EXISTS `shop_packages`;
-- Drop existing table: payment_transactions
DROP TABLE IF EXISTS `payment_transactions`;
-- Drop existing table: game_config
DROP TABLE IF EXISTS `game_config`;
-- Drop existing table: game_growth_config
DROP TABLE IF EXISTS `game_growth_config`;
SET FOREIGN_KEY_CHECKS = 1;

-- Create tables
-- Table: roles
CREATE TABLE roles (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL UNIQUE,
    display_name VARCHAR(255) DEFAULT NULL,
    description TEXT,
    scope ENUM('admin', 'player') NOT NULL DEFAULT 'player',
    level INT NOT NULL DEFAULT 0,
    is_system BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Table: permissions
CREATE TABLE permissions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    code VARCHAR(255) NOT NULL,
    module VARCHAR(255) NOT NULL,
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE KEY uq_module_code (module, code)
);

-- Table: role_permissions
CREATE TABLE role_permissions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    role_id INT NOT NULL,
    permission_id INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (role_id) REFERENCES roles(id) ON DELETE CASCADE,
    FOREIGN KEY (permission_id) REFERENCES permissions(id) ON DELETE CASCADE,
    UNIQUE KEY uq_role_permission (role_id, permission_id)
);

-- Table: rarity
CREATE TABLE rarity(
	id BIGINT auto_increment PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    value INT DEFAULT 0,
    description TEXT
);

-- Table: emblems
CREATE TABLE emblems(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    image VARCHAR(255) NOT NULL,
    type VARCHAR(100) NOT NULL,
    description TEXT
);

-- Table: emblem_milestones
CREATE TABLE emblem_milestones (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    emblem_id VARCHAR(36) NOT NULL,
    threshold INT DEFAULT 0, -- 2,4,6,8,10
    description TEXT,
	
    PRIMARY KEY (id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: emblem_milestone_stats
CREATE TABLE emblem_milestone_stats (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    milestone_id VARCHAR(36) NOT NULL,
    stat_name VARCHAR(36) NOT NULL,  -- ví dụ: attack, hp, crit_rate
    stat_value FLOAT NOT NULL,        -- giá trị
    is_percent BOOLEAN DEFAULT FALSE, -- % hay flat
	
    PRIMARY KEY (id),
    FOREIGN KEY (milestone_id) REFERENCES emblem_milestones(id)
);

-- Table: patterns
CREATE TABLE patterns (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(100),
    cell_number INT DEFAULT 0
);

-- Table: pattern_cells
CREATE TABLE pattern_cells (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    pattern_id VARCHAR(36) NOT NULL,
    offset_x INT DEFAULT 0,
    offset_y INT DEFAULT 0,
    is_main BOOLEAN DEFAULT FALSE,

    FOREIGN KEY (pattern_id) REFERENCES patterns(id)
);

-- Table: targets
CREATE TABLE targets (
    id VARCHAR(50) PRIMARY KEY, -- Chính là target_code cũ (Ví dụ: 'CASTER', 'CAST_TARGET')
    name VARCHAR(100),
    description VARCHAR(255) DEFAULT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: classes
CREATE TABLE classes(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    sub_type VARCHAR(100) NOT NULL,
    sub_image VARCHAR(255) NOT NULL,
    main_type VARCHAR(100) NOT NULL,
    main_image VARCHAR(255) NOT NULL,
    movement_range INT DEFAULT 0 DEFAULT 2, -- Số ô di chuyển tối đa trong bàn cờ 12x12
    movement_poINT INT DEFAULT 0 DEFAULT 4,
    attack_range INT DEFAULT 0 DEFAULT 1,   -- Số ô tầm đánh (Ví dụ: 1 = Cận chiến, 3-4 = Tạ tiễn/Pháp sư)
    description TEXT
);

-- Table: stats
CREATE TABLE stats (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
	power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: operators
CREATE TABLE operators(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
	sprite VARCHAR(255) DEFAULT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_heroes
CREATE TABLE card_heroes(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_soldiers
CREATE TABLE card_soldiers(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: books
CREATE TABLE books(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_captains
CREATE TABLE card_captains(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_colonels
CREATE TABLE card_colonels(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_generals
CREATE TABLE card_generals(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_admirals
CREATE TABLE card_admirals(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: collaboration_equipments
CREATE TABLE collaboration_equipments(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_monsters
CREATE TABLE card_monsters(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: currencies
CREATE TABLE currencies(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: equipment_type
CREATE TABLE equipment_type(
	type VARCHAR(100) PRIMARY KEY NOT NULL,
    slot_value INT DEFAULT 1,
    can_use_border_effect BOOLEAN DEFAULT true
);

-- Table: equipments
CREATE TABLE equipments(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    equipmentSet VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    special_health DOUBLE DEFAULT 0,
    special_physical_attack DOUBLE DEFAULT 0,
    special_physical_defense DOUBLE DEFAULT 0,
    special_magical_attack DOUBLE DEFAULT 0,
    special_magical_defense DOUBLE DEFAULT 0,
    special_chemical_attack DOUBLE DEFAULT 0,
    special_chemical_defense DOUBLE DEFAULT 0,
    special_atomic_attack DOUBLE DEFAULT 0,
    special_atomic_defense DOUBLE DEFAULT 0,
    special_mental_attack DOUBLE DEFAULT 0,
    special_mental_defense DOUBLE DEFAULT 0,
    special_speed DOUBLE DEFAULT 0,

    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (type) REFERENCES equipment_type(type)
);

-- Table: items
CREATE TABLE items(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    type VARCHAR(100) NOT NULL,
    chest_type VARCHAR(100) DEFAULT NULL,
    price DOUBLE DEFAULT 0,
    description TEXT,
    realm_step INT DEFAULT 0,
    realm_ascension INT DEFAULT 0,
    realm_tier INT DEFAULT 0,
    
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: item_experience_configs
CREATE TABLE item_experience_configs(
    item_id VARCHAR(36) PRIMARY KEY,
    experience_value DOUBLE DEFAULT 0,

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    FOREIGN KEY (item_id) REFERENCES items(id)
);

-- Table: item_chest_configs
CREATE TABLE item_chest_configs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    item_id VARCHAR(36) NOT NULL,
    sequence_index INT DEFAULT 0,
    name VARCHAR(255) DEFAULT "",

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
	
    PRIMARY KEY (id),
    FOREIGN KEY (item_id) REFERENCES items(id)
);

-- Table: item_chest_configs_detail
CREATE TABLE item_chest_configs_detail(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    item_id VARCHAR(36) NOT NULL,
    sequence_index INT DEFAULT 0,
    object_id VARCHAR(36) NOT NULL,
    object_type VARCHAR(100) DEFAULT NULL,
    
    min_quantity BIGINT DEFAULT 1,
    max_quantity BIGINT DEFAULT 1,
    drop_rate DOUBLE DEFAULT 100.0,

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
	
    PRIMARY KEY (id),
    FOREIGN KEY (item_id) REFERENCES items(id),
    INDEX idx_chest_lookup (item_id, is_active, is_deleted),
    INDEX idx_object_lookup (object_type, object_id)
);

-- Table: achievements
CREATE TABLE achievements(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: medals
CREATE TABLE medals(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: pets
CREATE TABLE pets(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: skill_sub_types
CREATE TABLE skill_sub_types (
    sub_type_code VARCHAR(50) PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description VARCHAR(255) DEFAULT NULL,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: skills
CREATE TABLE skills(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    skill_type VARCHAR(100) NOT NULL,
    skill_sub_type VARCHAR(50) DEFAULT 'DAMAGE',
    target_type VARCHAR(50) NOT NULL DEFAULT 'self',  -- chỉ định đối tượng (self, enemy, allies_exclude_self, allies_include_self, enemy_team)
	target_count INT DEFAULT 1 DEFAULT 1,         -- số lượng đối tượng bị ảnh hưởng
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (skill_sub_type) REFERENCES skill_sub_types(sub_type_code)
);

-- Table: symbols
CREATE TABLE symbols(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: titles
CREATE TABLE titles(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: borders
CREATE TABLE borders(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: avatars
CREATE TABLE avatars(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: collaborations
CREATE TABLE collaborations (
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_militaries
CREATE TABLE card_militaries(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_spells
CREATE TABLE card_spells(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: relics
CREATE TABLE relics(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: magic_formation_circles
CREATE TABLE magic_formation_circles(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: talismans
CREATE TABLE talismans(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: puppets
CREATE TABLE puppets(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: alchemies
CREATE TABLE alchemies(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: forges
CREATE TABLE forges(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_lives
CREATE TABLE card_lives(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: artworks
CREATE TABLE artworks(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description text,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_dark_worlds
CREATE TABLE card_dark_worlds(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_dark_creatures
CREATE TABLE card_dark_creatures(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_dark_world_creature
CREATE TABLE card_dark_world_creature(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_dark_world_id VARCHAR(36),
    card_dark_creature_id VARCHAR(36),
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_dark_world_id) REFERENCES card_dark_worlds(id),
    FOREIGN KEY (card_dark_creature_id) REFERENCES card_dark_creatures(id)
);

-- Table: card_light_worlds
CREATE TABLE card_light_worlds(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_tactics
CREATE TABLE card_tactics(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_contracts
CREATE TABLE card_contracts(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: card_penalties
CREATE TABLE card_penalties(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: spirit_beasts
CREATE TABLE spirit_beasts(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: spirit_cards
CREATE TABLE spirit_cards(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	type VARCHAR(100) NOT NULL,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: architectures
CREATE TABLE architectures(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: technologies
CREATE TABLE technologies(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: vehicles
CREATE TABLE vehicles(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: artifacts
CREATE TABLE artifacts(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: cores
CREATE TABLE cores(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: weapons
CREATE TABLE weapons(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: robots
CREATE TABLE robots(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: badges
CREATE TABLE badges(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: mecha_beasts
CREATE TABLE mecha_beasts(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: runes
CREATE TABLE runes(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: furnitures
CREATE TABLE furnitures(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: foods
CREATE TABLE foods(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: beverages
CREATE TABLE beverages(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: buildings
CREATE TABLE buildings(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: plants
CREATE TABLE plants(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: fashions
CREATE TABLE fashions(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: emojis
CREATE TABLE emojis(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: outfits
CREATE TABLE outfits(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: bases
CREATE TABLE bases(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: worlds
CREATE TABLE worlds(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: cities
CREATE TABLE cities(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: trains
CREATE TABLE trains(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: employees
CREATE TABLE employees(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
	star INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: structures
CREATE TABLE structures(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    code_name VARCHAR(255) DEFAULT NULL,
    availability_type VARCHAR(30) DEFAULT 'Normal',
    image VARCHAR(255) NOT NULL,
    rare VARCHAR(36) NOT NULL,
    quality DOUBLE DEFAULT 0,
    type VARCHAR(100) NOT NULL,
    star INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: shops
CREATE TABLE shops (
    shop_id VARCHAR(36) PRIMARY KEY,
    shop_name VARCHAR(100) NOT NULL,
    shop_code_name VARCHAR(100) NOT NULL,
    shop_type VARCHAR(50) DEFAULT 'GENERAL', -- Ví dụ: WEAPON, ARMOR, CONSUMABLE, EVENT
    reset_type ENUM  ('DAILY', 'WEEKLY', 'MONTHLY'),
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: shop_details
CREATE TABLE shop_details (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    shop_id VARCHAR(36) NOT NULL,
    object_id VARCHAR(36) NOT NULL,
    object_type VARCHAR(255) NOT NULL,
    object_quantity DOUBLE DEFAULT 0,
    sequence INT DEFAULT 0 DEFAULT 1,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,
    stock_limit INT DEFAULT -1, -- -1: Không giới hạn, >0: Số lượng có hạn
    buy_limit_per_user INT DEFAULT 0, -- 0: Không giới hạn mua theo ngày/tài khoản
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    -- Khóa ngoại liên kết tới bảng shop
    CONSTRAINT fk_shop_detail_shop FOREIGN KEY (shop_id) REFERENCES shops(shop_id) ON DELETE CASCADE ON UPDATE CASCADE,
        
    -- Đảm bảo 1 shop không bị trùng lặp cùng 1 item
    PRIMARY KEY (id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: users
CREATE TABLE users (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    email VARCHAR(255) NOT NULL UNIQUE,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL,
    name VARCHAR(100) NOT NULL,
    level INT NOT NULL DEFAULT 0,
    experience DOUBLE NOT NULL DEFAULT 0,
    vip INT NOT NULL DEFAULT 0,
    power DOUBLE NOT NULL DEFAULT 0,
    birthdate DATETIME DEFAULT NULL,
    role_id INT NOT NULL,
    status ENUM('pending', 'active', 'locked', 'banned') NOT NULL DEFAULT 'active',
    locked_reason TEXT DEFAULT NULL,
    locked_until DATETIME DEFAULT NULL,
    email_verified_at DATETIME DEFAULT NULL,
    phone_verified_at DATETIME DEFAULT NULL,
    google_id VARCHAR(255) DEFAULT NULL,
    last_login_at DATETIME DEFAULT NULL,
    last_login_ip VARCHAR(255) DEFAULT NULL,
    like_count BIGINT UNSIGNED NOT NULL DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    FOREIGN KEY (role_id) REFERENCES roles(id)
);

-- Table: user_shop_purchase
CREATE TABLE user_shop_purchase (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    shop_id VARCHAR(36) NOT NULL,
    object_id VARCHAR(36) NOT NULL,
    object_type VARCHAR(255) NOT NULL,
    purchase_count INT DEFAULT 0,
    reset_key VARCHAR(20) DEFAULT NULL, -- Định dạng theo reset_type (Xem giải thích bên dưới)
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    PRIMARY KEY (id)
);

-- Table: features
CREATE TABLE features (
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    feature_name VARCHAR(255) ,
    code_name VARCHAR(255) DEFAULT NULL,
    required_level INT DEFAULT 0,
    type VARCHAR(100),
    description TEXT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: teams
CREATE TABLE teams(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    team_id VARCHAR(36) NOT NULL,
    team_number INT DEFAULT 0,
    team_avatar VARCHAR(255) NOT NULL,
    team_border VARCHAR(255) NOT NULL,
    is_main BOOLEAN DEFAULT FALSE,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
	
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0001` (`user_id`, `team_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: team_emblems
CREATE TABLE team_emblems(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	team_id VARCHAR(36) NOT NULL,
    position INT DEFAULT 0,
    card_type VARCHAR(100),
    emblem_id VARCHAR(36),
    emblem_quantity BIGINT,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: modules
CREATE TABLE modules (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: upgrades
CREATE TABLE upgrades (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: ranks
CREATE TABLE ranks (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: masters
CREATE TABLE masters (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: realm_base_config
CREATE TABLE realm_base_config (
    id TINYINT UNSIGNED PRIMARY KEY,
    base_exp BIGINT UNSIGNED NOT NULL DEFAULT 100,
    base_power DECIMAL(20, 4) NOT NULL DEFAULT 0,
    base_stats JSON NOT NULL COMMENT 'Chỉ số nền chuẩn ở bậc khởi đầu',
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

INSERT INTO realm_base_config (id, base_exp, base_power, base_stats)
VALUES (1, 100, 10, '{"health": 100, "physical_attack": 10}');

-- Table: realm_paths
CREATE TABLE realm_paths (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    code_name VARCHAR(100) NOT NULL UNIQUE,
    display_name VARCHAR(255) NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    description TEXT NULL,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: realm_branches
CREATE TABLE realm_branches (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    code_name VARCHAR(100) NOT NULL UNIQUE,
    display_name VARCHAR(255) NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    description TEXT NULL,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: realm_steps
CREATE TABLE realm_steps (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    code_name VARCHAR(100) NOT NULL UNIQUE, -- e.g., 'STEP_TRANSCENDENT'
    display_name VARCHAR(255) NOT NULL,      -- e.g., 'Siêu Phàm' / 'Transcendent'
    order_index SMALLINT UNSIGNED DEFAULT 0, -- Thứ tự 1 -> 20
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    description TEXT NULL
);

-- Table: realm_ascensions
CREATE TABLE realm_ascensions (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    code_name VARCHAR(100) NOT NULL UNIQUE, -- e.g., 'ASCENSION_APPRENTICE'
    display_name VARCHAR(255) NOT NULL,      -- e.g., 'Học Đồ' / 'Apprentice'
    order_index SMALLINT UNSIGNED DEFAULT 0, -- Thứ tự 1 -> 26
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    description TEXT NULL
);

-- Table: realm_majors
CREATE TABLE realm_majors (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    code_name VARCHAR(100) NOT NULL UNIQUE, -- e.g., 'MAJOR_REALM_1'
    display_name VARCHAR(255) NOT NULL,      -- e.g., 'Luyện Khí' / 'Mortal Realm'
    order_index SMALLINT UNSIGNED DEFAULT 0, -- Thứ tự 1 -> 100
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    description TEXT NULL
);

-- Table: realm_path_branch
CREATE TABLE realm_path_branch (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id) ON DELETE CASCADE,
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id) ON DELETE CASCADE,
    UNIQUE KEY uk_path_branch (realm_path_id, realm_branch_id)
);

-- Table: realm_step_ascension
CREATE TABLE realm_step_ascension (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id) ON DELETE CASCADE,
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id) ON DELETE CASCADE,
    UNIQUE KEY uk_step_ascension (realm_step_id, realm_ascension_id)
);

-- Table: realm_ascension_major
CREATE TABLE realm_ascension_major (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id) ON DELETE CASCADE,
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id) ON DELETE CASCADE,
    UNIQUE KEY uk_ascension_major (realm_ascension_id, realm_major_id)
);

-- Table: realm_branch_step
CREATE TABLE realm_branch_step (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id) ON DELETE CASCADE,
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id) ON DELETE CASCADE,
    UNIQUE KEY uk_branch_step (realm_branch_id, realm_step_id)
);

CREATE TABLE realms (
    id INT UNSIGNED PRIMARY KEY AUTO_INCREMENT,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    order_index SMALLINT UNSIGNED DEFAULT 0,
    stat_multiplier DOUBLE DEFAULT 1,
    exp_multiplier DOUBLE DEFAULT 1,
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id) ON DELETE CASCADE,
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id) ON DELETE CASCADE,
    UNIQUE KEY uk_branch_step (realm_branch_id, realm_step_id)
);

-- Table: user_card_heroes
CREATE TABLE user_card_heroes(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_hero_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0002` (`user_id`, `card_hero_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_hero_id) REFERENCES card_heroes(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_heroes_rank
CREATE TABLE user_card_heroes_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_hero_id VARCHAR(36) NOT NULL, 
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (user_id, user_card_hero_id) REFERENCES user_card_heroes(user_id, card_hero_id)
);

-- Table: user_card_heroes_master
CREATE TABLE user_card_heroes_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_hero_id VARCHAR(36) NOT NULL, 
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (user_id, user_card_hero_id) REFERENCES user_card_heroes(user_id, card_hero_id)
);

-- Table: user_card_heroes_module
CREATE TABLE user_card_heroes_module (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36),
    user_card_hero_id VARCHAR(36),
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_hero_id) REFERENCES user_card_heroes(user_id, card_hero_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_heroes_upgrade
CREATE TABLE user_card_heroes_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_hero_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_hero_id) REFERENCES user_card_heroes(user_id, card_hero_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_heroes_realm
CREATE TABLE user_card_heroes_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_hero_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_hero_id) REFERENCES user_card_heroes(user_id, card_hero_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_soldiers
CREATE TABLE user_card_soldiers(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_soldier_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0003` (`user_id`, `card_soldier_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_soldier_id) REFERENCES card_soldiers(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_soldiers_rank
CREATE TABLE user_card_soldiers_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_soldier_id VARCHAR(36) NOT NULL, 
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (user_id, user_card_soldier_id) REFERENCES user_card_soldiers(user_id, card_soldier_id)
);

-- Table: user_card_soldiers_master
CREATE TABLE user_card_soldiers_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_soldier_id VARCHAR(36) NOT NULL, 
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (user_id, user_card_soldier_id) REFERENCES user_card_soldiers(user_id, card_soldier_id)
);

-- Table: user_card_soldiers_module
CREATE TABLE user_card_soldiers_module (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36),
    user_card_soldier_id VARCHAR(36),
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_soldier_id) REFERENCES user_card_soldiers(user_id, card_soldier_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_soldiers_upgrade
CREATE TABLE user_card_soldiers_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_soldier_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_soldier_id) REFERENCES user_card_soldiers(user_id, card_soldier_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_soldiers_realm
CREATE TABLE user_card_soldiers_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_soldier_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_soldier_id) REFERENCES user_card_soldiers(user_id, card_soldier_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_books
CREATE TABLE user_books(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    book_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0004` (`user_id`, `book_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (book_id) REFERENCES books(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_books_rank
CREATE TABLE user_books_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_book_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (`user_id`, `user_book_id`) REFERENCES user_books(`user_id`, `book_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_books_master
CREATE TABLE user_books_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_book_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,

    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_book_id`) REFERENCES user_books(`user_id`, `book_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_books_module
CREATE TABLE user_books_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_book_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_book_id) REFERENCES user_books(user_id, book_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_books_upgrade
CREATE TABLE user_books_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_book_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_book_id) REFERENCES user_books(user_id, book_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_books_realm
CREATE TABLE user_books_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_book_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_book_id) REFERENCES user_books(user_id, book_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_monsters
CREATE TABLE user_card_monsters(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_monster_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0005` (`user_id`, `card_monster_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_monster_id) REFERENCES card_monsters(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_monsters_rank
CREATE TABLE user_card_monsters_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_monster_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (`user_id`, `user_card_monster_id`) REFERENCES user_card_monsters(`user_id`, `card_monster_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_monsters_master
CREATE TABLE user_card_monsters_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_monster_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_monster_id`) REFERENCES user_card_monsters(`user_id`, `card_monster_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_monsters_module
CREATE TABLE user_card_monsters_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_monster_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_monster_id) REFERENCES user_card_monsters(user_id, card_monster_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_monsters_upgrade
CREATE TABLE user_card_monsters_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_monster_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_monster_id) REFERENCES user_card_monsters(user_id, card_monster_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_monsters_realm
CREATE TABLE user_card_monsters_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_monster_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_monster_id) REFERENCES user_card_monsters(user_id, card_monster_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_captains
CREATE TABLE user_card_captains(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_captain_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0006` (`user_id`, `card_captain_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_captain_id) REFERENCES card_captains(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_captains_rank
CREATE TABLE user_card_captains_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_captain_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (`user_id`, `user_card_captain_id`) REFERENCES user_card_captains(`user_id`, `card_captain_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_captains_master
CREATE TABLE user_card_captains_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_captain_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_captain_id`) REFERENCES user_card_captains(`user_id`, `card_captain_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_captains_module
CREATE TABLE user_card_captains_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_captain_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_captain_id) REFERENCES user_card_captains(user_id, card_captain_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_captains_upgrade
CREATE TABLE user_card_captains_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_captain_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_captain_id) REFERENCES user_card_captains(user_id, card_captain_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_captains_realm
CREATE TABLE user_card_captains_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_captain_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_captain_id) REFERENCES user_card_captains(user_id, card_captain_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_colonels
CREATE TABLE user_card_colonels(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_colonel_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0007` (`user_id`, `card_colonel_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_colonel_id) REFERENCES card_colonels(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_colonels_rank
CREATE TABLE user_card_colonels_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_colonel_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (`user_id`, `user_card_colonel_id`) REFERENCES user_card_colonels(`user_id`, `card_colonel_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_colonels_master
CREATE TABLE user_card_colonels_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_colonel_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_colonel_id`) REFERENCES user_card_colonels(`user_id`, `card_colonel_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_colonels_module
CREATE TABLE user_card_colonels_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_colonel_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_colonel_id) REFERENCES user_card_colonels(user_id, card_colonel_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_colonels_upgrade
CREATE TABLE user_card_colonels_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_colonel_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_colonel_id) REFERENCES user_card_colonels(user_id, card_colonel_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_colonels_realm
CREATE TABLE user_card_colonels_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_colonel_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_colonel_id) REFERENCES user_card_colonels(user_id, card_colonel_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_generals
CREATE TABLE user_card_generals(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_general_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0008` (`user_id`, `card_general_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_general_id) REFERENCES card_generals(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_generals_rank
CREATE TABLE user_card_generals_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_general_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (`user_id`, `user_card_general_id`) REFERENCES user_card_generals(`user_id`, `card_general_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_generals_master
CREATE TABLE user_card_generals_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_general_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_general_id`) REFERENCES user_card_generals(`user_id`, `card_general_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_generals_module
CREATE TABLE user_card_generals_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_general_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_general_id) REFERENCES user_card_generals(user_id, card_general_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_generals_upgrade
CREATE TABLE user_card_generals_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_general_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_general_id) REFERENCES user_card_generals(user_id, card_general_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_generals_realm
CREATE TABLE user_card_generals_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_general_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_general_id) REFERENCES user_card_generals(user_id, card_general_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_admirals
CREATE TABLE user_card_admirals(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_admiral_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE, 
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0009` (`user_id`, `card_admiral_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_admiral_id) REFERENCES card_admirals(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_admirals_rank
CREATE TABLE user_card_admirals_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_admiral_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES ranks(id),
    FOREIGN KEY (`user_id`, `user_card_admiral_id`) REFERENCES user_card_admirals(`user_id`, `card_admiral_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_admirals_master
CREATE TABLE user_card_admirals_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_admiral_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_admiral_id`) REFERENCES user_card_admirals(`user_id`, `card_admiral_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_admirals_module
CREATE TABLE user_card_admirals_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_admiral_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_admiral_id) REFERENCES user_card_admirals(user_id, card_admiral_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_admirals_upgrade
CREATE TABLE user_card_admirals_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_admiral_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_admiral_id) REFERENCES user_card_admirals(user_id, card_admiral_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_admirals_realm
CREATE TABLE user_card_admirals_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_admiral_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_admiral_id) REFERENCES user_card_admirals(user_id, card_admiral_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_collaboration_equipments
CREATE TABLE user_collaboration_equipments(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    collaboration_equipment_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0010` (`user_id`, `collaboration_equipment_id`),
    FOREIGN KEY (collaboration_equipment_id) REFERENCES collaboration_equipments(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_collaboration_equipments_module
CREATE TABLE user_collaboration_equipments_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_collaboration_equipment_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_collaboration_equipment_id) REFERENCES user_collaboration_equipments(user_id, collaboration_equipment_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_collaboration_equipments_upgrade
CREATE TABLE user_collaboration_equipments_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_collaboration_equipment_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_collaboration_equipment_id) REFERENCES user_collaboration_equipments(user_id, collaboration_equipment_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_collaboration_equipments_realm
CREATE TABLE user_collaboration_equipments_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_collaboration_equipment_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_collaboration_equipment_id) REFERENCES user_collaboration_equipments(user_id, collaboration_equipment_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_equipments
CREATE TABLE user_equipments(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    equipment_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
	
    special_health DOUBLE DEFAULT 0,
    special_physical_attack DOUBLE DEFAULT 0,
    special_physical_defense DOUBLE DEFAULT 0,
    special_magical_attack DOUBLE DEFAULT 0,
    special_magical_defense DOUBLE DEFAULT 0,
    special_chemical_attack DOUBLE DEFAULT 0,
    special_chemical_defense DOUBLE DEFAULT 0,
    special_atomic_attack DOUBLE DEFAULT 0,
    special_atomic_defense DOUBLE DEFAULT 0,
    special_mental_attack DOUBLE DEFAULT 0,
    special_mental_defense DOUBLE DEFAULT 0,
    special_speed DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0011` (`user_id`, `equipment_id`),
    FOREIGN KEY (equipment_id) REFERENCES equipments(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_equipments_rank
CREATE TABLE user_equipments_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_equipment_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES features(id),
    FOREIGN KEY (`user_id`, `user_equipment_id`) REFERENCES user_equipments(`user_id`, `equipment_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_equipments_module
CREATE TABLE user_equipments_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_equipment_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_equipment_id) REFERENCES user_equipments(user_id, equipment_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_equipments_upgrade
CREATE TABLE user_equipments_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_equipment_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_equipment_id) REFERENCES user_equipments(user_id, equipment_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_equipments_realm
CREATE TABLE user_equipments_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_equipment_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_equipment_id) REFERENCES user_equipments(user_id, equipment_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_pets
CREATE TABLE user_pets(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    pet_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0012` (`user_id`, `pet_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (pet_id) REFERENCES pets(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_pets_rank
CREATE TABLE user_pets_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_pet_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES features(id),
    FOREIGN KEY (`user_id`, `user_pet_id`) REFERENCES user_pets(`user_id`, `pet_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_pets_master
CREATE TABLE user_pets_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_pet_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_pet_id`) REFERENCES user_pets(`user_id`, `pet_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_pets_module
CREATE TABLE user_pets_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_pet_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_pet_id) REFERENCES user_pets(user_id, pet_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_pets_upgrade
CREATE TABLE user_pets_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_pet_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_pet_id) REFERENCES user_pets(user_id, pet_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_pets_realm
CREATE TABLE user_pets_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_pet_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_pet_id) REFERENCES user_pets(user_id, pet_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_militaries
CREATE TABLE user_card_militaries(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_military_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0013` (`user_id`, `card_military_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_military_id) REFERENCES card_militaries(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_militaries_rank
CREATE TABLE user_card_militaries_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_military_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES features(id),
    FOREIGN KEY (`user_id`, `user_card_military_id`) REFERENCES user_card_militaries(`user_id`, `card_military_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_militaries_master
CREATE TABLE user_card_militaries_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_military_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_military_id`) REFERENCES user_card_militaries(`user_id`, `card_military_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_militaries_module
CREATE TABLE user_card_militaries_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_military_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_military_id) REFERENCES user_card_militaries(user_id, card_military_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_militaries_upgrade
CREATE TABLE user_card_militaries_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_military_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_military_id) REFERENCES user_card_militaries(user_id, card_military_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_militaries_realm
CREATE TABLE user_card_militaries_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_military_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_military_id) REFERENCES user_card_militaries(user_id, card_military_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_spells
CREATE TABLE user_card_spells(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_spell_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    team_id VARCHAR(36) DEFAULT null,
    position VARCHAR(50) DEFAULT null,
    role VARCHAR(50) DEFAULT null,
    affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0014` (`user_id`, `card_spell_id`),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id),
    FOREIGN KEY (card_spell_id) REFERENCES card_spells(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_spells_rank
CREATE TABLE user_card_spells_rank(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_spell_id VARCHAR(36) NOT NULL,
    rank_id VARCHAR(36) NOT NULL,
    rank_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rank_id) REFERENCES features(id),
    FOREIGN KEY (`user_id`, `user_card_spell_id`) REFERENCES user_card_spells(`user_id`, `card_spell_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_spells_master
CREATE TABLE user_card_spells_master(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_card_spell_id VARCHAR(36) NOT NULL,
    master_id VARCHAR(36) NOT NULL,
    master_level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
	health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (master_id) REFERENCES masters(id),
    FOREIGN KEY (`user_id`, `user_card_spell_id`) REFERENCES user_card_spells(`user_id`, `card_spell_id`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_spells_module
CREATE TABLE user_card_spells_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_spell_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_spell_id) REFERENCES user_card_spells(user_id, card_spell_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_spells_upgrade
CREATE TABLE user_card_spells_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_spell_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_spell_id) REFERENCES user_card_spells(user_id, card_spell_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_spells_realm
CREATE TABLE user_card_spells_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_spell_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_spell_id) REFERENCES user_card_spells(user_id, card_spell_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_skills
CREATE TABLE user_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
	experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
	block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0015` (`user_id`, `skill_id`),
    FOREIGN KEY (skill_id) REFERENCES skills(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_skills_module
CREATE TABLE user_skills_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_skill_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_skill_id) REFERENCES user_skills(user_id, skill_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_skills_upgrade
CREATE TABLE user_skills_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_skill_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_skill_id) REFERENCES user_skills(user_id, skill_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_skills_realm
CREATE TABLE user_skills_realm (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    user_skill_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_skill_id) REFERENCES user_skills(user_id, skill_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_items
CREATE TABLE user_items (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    item_id VARCHAR(36) NOT NULL,
    sequence_index INT DEFAULT 0,
    quantity DOUBLE DEFAULT 0,

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (item_id) REFERENCES items(id)
);

-- Table: user_achievements
CREATE TABLE user_achievements(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    achievement_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
	experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0016` (`user_id`, `achievement_id`),
    FOREIGN KEY (achievement_id) REFERENCES achievements(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_achievements_module
CREATE TABLE user_achievements_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_achievement_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_achievement_id) REFERENCES user_achievements(user_id, achievement_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_achievements_upgrade
CREATE TABLE user_achievements_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_achievement_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_achievement_id) REFERENCES user_achievements(user_id, achievement_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_achievements_realm
CREATE TABLE user_achievements_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_achievement_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_achievement_id) REFERENCES user_achievements(user_id, achievement_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_medals
CREATE TABLE user_medals(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    medal_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
	block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0017` (`user_id`, `medal_id`),
    FOREIGN KEY (medal_id) REFERENCES medals(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_medals_module
CREATE TABLE user_medals_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_medal_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_medal_id) REFERENCES user_medals(user_id, medal_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_medals_upgrade
CREATE TABLE user_medals_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_medal_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_medal_id) REFERENCES user_medals(user_id, medal_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_medals_realm
CREATE TABLE user_medals_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_medal_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_medal_id) REFERENCES user_medals(user_id, medal_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_symbols
CREATE TABLE user_symbols(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    symbol_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0018` (`user_id`, `symbol_id`),
    FOREIGN KEY (symbol_id) REFERENCES symbols(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_symbols_module
CREATE TABLE user_symbols_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_symbol_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_symbol_id) REFERENCES user_symbols(user_id, symbol_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_symbols_upgrade
CREATE TABLE user_symbols_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_symbol_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_symbol_id) REFERENCES user_symbols(user_id, symbol_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_symbols_realm
CREATE TABLE user_symbols_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_symbol_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_symbol_id) REFERENCES user_symbols(user_id, symbol_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_titles
CREATE TABLE user_titles(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    title_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0019` (`user_id`, `title_id`),
    FOREIGN KEY (title_id) REFERENCES titles(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_titles_module
CREATE TABLE user_titles_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_title_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_title_id) REFERENCES user_titles(user_id, title_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_titles_upgrade
CREATE TABLE user_titles_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_title_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_title_id) REFERENCES user_titles(user_id, title_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_titles_realm
CREATE TABLE user_titles_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_title_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_title_id) REFERENCES user_titles(user_id, title_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_borders
CREATE TABLE user_borders(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    border_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
	experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    is_used BOOLEAN NOT NULL DEFAULT FALSE,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0020` (`user_id`, `border_id`),
    FOREIGN KEY (border_id) REFERENCES borders(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_borders_module
CREATE TABLE user_borders_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_border_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_border_id) REFERENCES user_borders(user_id, border_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_borders_upgrade
CREATE TABLE user_borders_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_border_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_border_id) REFERENCES user_borders(user_id, border_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_borders_realm
CREATE TABLE user_borders_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_border_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_border_id) REFERENCES user_borders(user_id, border_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_avatars
CREATE TABLE user_avatars(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    avatar_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
	experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    is_used BOOLEAN NOT NULL DEFAULT FALSE,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0021` (`user_id`, `avatar_id`),
    FOREIGN KEY (avatar_id) REFERENCES avatars(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_avatars_module
CREATE TABLE user_avatars_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_avatar_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_avatar_id) REFERENCES user_avatars(user_id, avatar_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_avatars_upgrade
CREATE TABLE user_avatars_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_avatar_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_avatar_id) REFERENCES user_avatars(user_id, avatar_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_avatars_realm
CREATE TABLE user_avatars_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_avatar_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_avatar_id) REFERENCES user_avatars(user_id, avatar_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_collaborations
CREATE TABLE user_collaborations(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    collaboration_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0022` (`user_id`, `collaboration_id`),
    FOREIGN KEY (collaboration_id) REFERENCES collaborations(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_collaborations_module
CREATE TABLE user_collaborations_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_collaboration_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_collaboration_id) REFERENCES user_collaborations(user_id, collaboration_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_collaborations_upgrade
CREATE TABLE user_collaborations_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_collaboration_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_collaboration_id) REFERENCES user_collaborations(user_id, collaboration_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_collaborations_realm
CREATE TABLE user_collaborations_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_collaboration_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_collaboration_id) REFERENCES user_collaborations(user_id, collaboration_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_relics
CREATE TABLE user_relics(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	relic_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
	level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0023` (`user_id`, `relic_id`),
    FOREIGN KEY (relic_id) REFERENCES relics(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_relics_module
CREATE TABLE user_relics_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_relic_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_relic_id) REFERENCES user_relics(user_id, relic_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_relics_upgrade
CREATE TABLE user_relics_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_relic_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_relic_id) REFERENCES user_relics(user_id, relic_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_relics_realm
CREATE TABLE user_relics_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_relic_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_relic_id) REFERENCES user_relics(user_id, relic_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_magic_formation_circles
CREATE TABLE user_magic_formation_circles(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	mfc_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0024` (`user_id`, `mfc_id`),
    FOREIGN KEY (mfc_id) REFERENCES magic_formation_circles(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_magic_formation_circles_module
CREATE TABLE user_magic_formation_circles_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_mfc_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_mfc_id) REFERENCES user_magic_formation_circles(user_id, mfc_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_magic_formation_circles_upgrade
CREATE TABLE user_magic_formation_circles_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_mfc_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_mfc_id) REFERENCES user_magic_formation_circles(user_id, mfc_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_magic_formation_circles_realm
CREATE TABLE user_magic_formation_circles_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_mfc_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_mfc_id) REFERENCES user_magic_formation_circles(user_id, mfc_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_talismans
CREATE TABLE user_talismans(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	talisman_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0025` (`user_id`, `talisman_id`),
    FOREIGN KEY (talisman_id) REFERENCES talismans(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_talismans_module
CREATE TABLE user_talismans_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_talisman_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_talisman_id) REFERENCES user_talismans(user_id, talisman_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_talismans_upgrade
CREATE TABLE user_talismans_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_talisman_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_talisman_id) REFERENCES user_talismans(user_id, talisman_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_talismans_realm
CREATE TABLE user_talismans_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_talisman_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_talisman_id) REFERENCES user_talismans(user_id, talisman_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_puppets
CREATE TABLE user_puppets(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	puppet_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0026` (`user_id`, `puppet_id`),
    FOREIGN KEY (puppet_id) REFERENCES puppets(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_puppets_module
CREATE TABLE user_puppets_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_puppet_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_puppet_id) REFERENCES user_puppets(user_id, puppet_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_puppets_upgrade
CREATE TABLE user_puppets_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_puppet_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_puppet_id) REFERENCES user_puppets(user_id, puppet_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_puppets_realm
CREATE TABLE user_puppets_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_puppet_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_puppet_id) REFERENCES user_puppets(user_id, puppet_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_alchemies
CREATE TABLE user_alchemies(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	alchemy_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0027` (`user_id`, `alchemy_id`),
    FOREIGN KEY (alchemy_id) REFERENCES alchemies(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_alchemies_module
CREATE TABLE user_alchemies_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_alchemy_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_alchemy_id) REFERENCES user_alchemies(user_id, alchemy_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_alchemies_upgrade
CREATE TABLE user_alchemies_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_alchemy_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_alchemy_id) REFERENCES user_alchemies(user_id, alchemy_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_alchemies_realm
CREATE TABLE user_alchemies_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_alchemy_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_alchemy_id) REFERENCES user_alchemies(user_id, alchemy_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_forges
CREATE TABLE user_forges(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	forge_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0028` (`user_id`, `forge_id`),
    FOREIGN KEY (forge_id) REFERENCES forges(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_forges_module
CREATE TABLE user_forges_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_forge_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_forge_id) REFERENCES user_forges(user_id, forge_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_forges_upgrade
CREATE TABLE user_forges_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_forge_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_forge_id) REFERENCES user_forges(user_id, forge_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_forges_realm
CREATE TABLE user_forges_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_forge_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_forge_id) REFERENCES user_forges(user_id, forge_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_card_lives
CREATE TABLE user_card_lives(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
	card_life_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
	quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0029` (`user_id`, `card_life_id`),
    FOREIGN KEY (card_life_id) REFERENCES card_lives(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_card_lives_module
CREATE TABLE user_card_lives_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_life_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_life_id) REFERENCES user_card_lives(user_id, card_life_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_card_lives_upgrade
CREATE TABLE user_card_lives_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_life_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_life_id) REFERENCES user_card_lives(user_id, card_life_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_card_lives_realm
CREATE TABLE user_card_lives_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_card_life_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_card_life_id) REFERENCES user_card_lives(user_id, card_life_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_artworks
CREATE TABLE user_artworks(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    artwork_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0030` (`user_id`, `artwork_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (artwork_id) REFERENCES artworks(id)
);

-- Table: user_artworks_module
CREATE TABLE user_artworks_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_artwork_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_artwork_id) REFERENCES user_artworks(user_id, artwork_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_artworks_upgrade
CREATE TABLE user_artworks_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_artwork_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_artwork_id) REFERENCES user_artworks(user_id, artwork_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_artworks_realm
CREATE TABLE user_artworks_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_artwork_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_artwork_id) REFERENCES user_artworks(user_id, artwork_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_spirit_beasts
CREATE TABLE user_spirit_beasts(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    spirit_beast_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0031` (`user_id`, `spirit_beast_id`),
    FOREIGN KEY (spirit_beast_id) REFERENCES spirit_beasts(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_spirit_beasts_module
CREATE TABLE user_spirit_beasts_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_spirit_beast_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_spirit_beast_id) REFERENCES user_spirit_beasts(user_id, spirit_beast_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_spirit_beasts_upgrade
CREATE TABLE user_spirit_beasts_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_spirit_beast_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_spirit_beast_id) REFERENCES user_spirit_beasts(user_id, spirit_beast_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_spirit_beasts_realm
CREATE TABLE user_spirit_beasts_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_spirit_beast_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_spirit_beast_id) REFERENCES user_spirit_beasts(user_id, spirit_beast_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_spirit_cards
CREATE TABLE user_spirit_cards(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    spirit_card_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0032` (`user_id`, `spirit_card_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (spirit_card_id) REFERENCES spirit_cards(id)
);

-- Table: user_spirit_cards_module
CREATE TABLE user_spirit_cards_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_spirit_card_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_spirit_card_id) REFERENCES user_spirit_cards(user_id, spirit_card_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_spirit_cards_upgrade
CREATE TABLE user_spirit_cards_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_spirit_card_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_spirit_card_id) REFERENCES user_spirit_cards(user_id, spirit_card_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_spirit_cards_realm
CREATE TABLE user_spirit_cards_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_spirit_card_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_spirit_card_id) REFERENCES user_spirit_cards(user_id, spirit_card_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_architectures
CREATE TABLE user_architectures(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    architecture_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0033` (`user_id`, `architecture_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (architecture_id) REFERENCES architectures(id)
);

-- Table: user_architectures_module
CREATE TABLE user_architectures_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_architecture_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_architecture_id) REFERENCES user_architectures(user_id, architecture_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_architectures_upgrade
CREATE TABLE user_architectures_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_architecture_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_architecture_id) REFERENCES user_architectures(user_id, architecture_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_architectures_realm
CREATE TABLE user_architectures_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_architecture_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_architecture_id) REFERENCES user_architectures(user_id, architecture_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_technologies
CREATE TABLE user_technologies(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    technology_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0034` (`user_id`, `technology_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (technology_id) REFERENCES technologies(id)
);

-- Table: user_technologies_module
CREATE TABLE user_technologies_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_technology_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_technology_id) REFERENCES user_technologies(user_id, technology_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_technologies_upgrade
CREATE TABLE user_technologies_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_technology_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_technology_id) REFERENCES user_technologies(user_id, technology_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_technologies_realm
CREATE TABLE user_technologies_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_technology_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_technology_id) REFERENCES user_technologies(user_id, technology_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_vehicles
CREATE TABLE user_vehicles(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    vehicle_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0035` (`user_id`, `vehicle_id`),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_vehicles_module
CREATE TABLE user_vehicles_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_vehicle_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_vehicle_id) REFERENCES user_vehicles(user_id, vehicle_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_vehicles_upgrade
CREATE TABLE user_vehicles_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_vehicle_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_vehicle_id) REFERENCES user_vehicles(user_id, vehicle_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_vehicles_realm
CREATE TABLE user_vehicles_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_vehicle_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_vehicle_id) REFERENCES user_vehicles(user_id, vehicle_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_artifacts
CREATE TABLE user_artifacts(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    artifact_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0036` (`user_id`, `artifact_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (artifact_id) REFERENCES artifacts(id)
);

-- Table: user_artifacts_module
CREATE TABLE user_artifacts_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_artifact_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_artifact_id) REFERENCES user_artifacts(user_id, artifact_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_artifacts_upgrade
CREATE TABLE user_artifacts_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_artifact_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_artifact_id) REFERENCES user_artifacts(user_id, artifact_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_artifacts_realm
CREATE TABLE user_artifacts_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_artifact_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_artifact_id) REFERENCES user_artifacts(user_id, artifact_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_cores
CREATE TABLE user_cores(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    core_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0037` (`user_id`, `core_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (core_id) REFERENCES cores(id)
);

-- Table: user_cores_module
CREATE TABLE user_cores_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_core_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_core_id) REFERENCES user_cores(user_id, core_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_cores_upgrade
CREATE TABLE user_cores_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_core_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_core_id) REFERENCES user_cores(user_id, core_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_cores_realm
CREATE TABLE user_cores_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_core_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_core_id) REFERENCES user_cores(user_id, core_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_weapons
CREATE TABLE user_weapons(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    weapon_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0038` (`user_id`, `weapon_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (weapon_id) REFERENCES weapons(id)
);

-- Table: user_weapons_module
CREATE TABLE user_weapons_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_weapon_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_weapon_id) REFERENCES user_weapons(user_id, weapon_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_weapons_upgrade
CREATE TABLE user_weapons_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_weapon_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_weapon_id) REFERENCES user_weapons(user_id, weapon_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_weapons_realm
CREATE TABLE user_weapons_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_weapon_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_weapon_id) REFERENCES user_weapons(user_id, weapon_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_robots
CREATE TABLE user_robots(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    robot_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0039` (`user_id`, `robot_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (robot_id) REFERENCES robots(id)
);

-- Table: user_robots_module
CREATE TABLE user_robots_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_robot_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_robot_id) REFERENCES user_robots(user_id, robot_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_robots_upgrade
CREATE TABLE user_robots_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_robot_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_robot_id) REFERENCES user_robots(user_id, robot_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_robots_realm
CREATE TABLE user_robots_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_robot_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_robot_id) REFERENCES user_robots(user_id, robot_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_badges
CREATE TABLE user_badges(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    badge_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0040` (`user_id`, `badge_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (badge_id) REFERENCES badges(id)
);

-- Table: user_badges_module
CREATE TABLE user_badges_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_badge_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_badge_id) REFERENCES user_badges(user_id, badge_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_badges_upgrade
CREATE TABLE user_badges_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_badge_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_badge_id) REFERENCES user_badges(user_id, badge_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_badges_realm
CREATE TABLE user_badges_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_badge_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_badge_id) REFERENCES user_badges(user_id, badge_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_mecha_beasts
CREATE TABLE user_mecha_beasts(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    mecha_beast_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0041` (`user_id`, `mecha_beast_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (mecha_beast_id) REFERENCES mecha_beasts(id)
);

-- Table: user_mecha_beasts_module
CREATE TABLE user_mecha_beasts_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_mecha_beast_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_mecha_beast_id) REFERENCES user_mecha_beasts(user_id, mecha_beast_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_mecha_beasts_upgrade
CREATE TABLE user_mecha_beasts_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_mecha_beast_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_mecha_beast_id) REFERENCES user_mecha_beasts(user_id, mecha_beast_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_mecha_beasts_realm
CREATE TABLE user_mecha_beasts_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_mecha_beast_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_mecha_beast_id) REFERENCES user_mecha_beasts(user_id, mecha_beast_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_runes
CREATE TABLE user_runes(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    rune_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0042` (`user_id`, `rune_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (rune_id) REFERENCES runes(id)
);

-- Table: user_runes_module
CREATE TABLE user_runes_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_rune_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_rune_id) REFERENCES user_runes(user_id, rune_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_runes_upgrade
CREATE TABLE user_runes_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_rune_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_rune_id) REFERENCES user_runes(user_id, rune_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_runes_realm
CREATE TABLE user_runes_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_rune_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_rune_id) REFERENCES user_runes(user_id, rune_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_furnitures
CREATE TABLE user_furnitures(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    furniture_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0043` (`user_id`, `furniture_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (furniture_id) REFERENCES furnitures(id)
);

-- Table: user_furnitures_module
CREATE TABLE user_furnitures_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_furniture_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_furniture_id) REFERENCES user_furnitures(user_id, furniture_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_furnitures_upgrade
CREATE TABLE user_furnitures_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_furniture_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_furniture_id) REFERENCES user_furnitures(user_id, furniture_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_furnitures_realm
CREATE TABLE user_furnitures_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_furniture_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_furniture_id) REFERENCES user_furnitures(user_id, furniture_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_foods
CREATE TABLE user_foods(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    food_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0044` (`user_id`, `food_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (food_id) REFERENCES foods(id)
);

-- Table: user_foods_module
CREATE TABLE user_foods_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_food_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_food_id) REFERENCES user_foods(user_id, food_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_foods_upgrade
CREATE TABLE user_foods_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_food_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_food_id) REFERENCES user_foods(user_id, food_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_foods_realm
CREATE TABLE user_foods_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_food_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_food_id) REFERENCES user_foods(user_id, food_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_beverages
CREATE TABLE user_beverages(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    beverage_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0045` (`user_id`, `beverage_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (beverage_id) REFERENCES beverages(id)
);

-- Table: user_beverages_module
CREATE TABLE user_beverages_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_beverage_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_beverage_id) REFERENCES user_beverages(user_id, beverage_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_beverages_upgrade
CREATE TABLE user_beverages_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_beverage_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_beverage_id) REFERENCES user_beverages(user_id, beverage_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_beverages_realm
CREATE TABLE user_beverages_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_beverage_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_beverage_id) REFERENCES user_beverages(user_id, beverage_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_buildings
CREATE TABLE user_buildings(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    building_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0046` (`user_id`, `building_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (building_id) REFERENCES buildings(id)
);

-- Table: user_buildings_module
CREATE TABLE user_buildings_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_building_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_building_id) REFERENCES user_buildings(user_id, building_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_buildings_upgrade
CREATE TABLE user_buildings_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_building_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_building_id) REFERENCES user_buildings(user_id, building_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_buildings_realm
CREATE TABLE user_buildings_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_building_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_building_id) REFERENCES user_buildings(user_id, building_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_plants
CREATE TABLE user_plants(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    plant_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0047` (`user_id`, `plant_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (plant_id) REFERENCES plants(id)
);

-- Table: user_plants_module
CREATE TABLE user_plants_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_plant_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_plant_id) REFERENCES user_plants(user_id, plant_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_plants_upgrade
CREATE TABLE user_plants_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_plant_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_plant_id) REFERENCES user_plants(user_id, plant_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_plants_realm
CREATE TABLE user_plants_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_plant_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_plant_id) REFERENCES user_plants(user_id, plant_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_fashions
CREATE TABLE user_fashions(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    fashion_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0048` (`user_id`, `fashion_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (fashion_id) REFERENCES fashions(id)
);

-- Table: user_fashions_module
CREATE TABLE user_fashions_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_fashion_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_fashion_id) REFERENCES user_fashions(user_id, fashion_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_fashions_upgrade
CREATE TABLE user_fashions_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_fashion_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_fashion_id) REFERENCES user_fashions(user_id, fashion_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_fashions_realm
CREATE TABLE user_fashions_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_fashion_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_fashion_id) REFERENCES user_fashions(user_id, fashion_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_emojis
CREATE TABLE user_emojis(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    emoji_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0049` (`user_id`, `emoji_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (emoji_id) REFERENCES emojis(id)
);

-- Table: user_emojis_module
CREATE TABLE user_emojis_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_emoji_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_emoji_id) REFERENCES user_emojis(user_id, emoji_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_emojis_upgrade
CREATE TABLE user_emojis_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_emoji_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_emoji_id) REFERENCES user_emojis(user_id, emoji_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_emojis_realm
CREATE TABLE user_emojis_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_emoji_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
    realm_branch_id INT UNSIGNED NOT NULL,
    realm_step_id INT UNSIGNED NOT NULL,
    realm_ascension_id INT UNSIGNED NOT NULL,
    realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_emoji_id) REFERENCES user_emojis(user_id, emoji_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_outfits
CREATE TABLE user_outfits(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    outfit_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    position VARCHAR(50) DEFAULT null,
	affinity_level INT DEFAULT 0,
    affinity_experience DOUBLE DEFAULT 0,
    
    block BOOLEAN NOT NULL,
    quantity BIGINT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0050` (`user_id`, `outfit_id`),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (outfit_id) REFERENCES outfits(id)
);

-- Table: user_outfits_module
CREATE TABLE user_outfits_module(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_outfit_id VARCHAR(36) NOT NULL,
    module_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_outfit_id) REFERENCES user_outfits(user_id, outfit_id),
    FOREIGN KEY (module_id) REFERENCES modules(id)
);

-- Table: user_outfits_upgrade
CREATE TABLE user_outfits_upgrade(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_outfit_id VARCHAR(36) NOT NULL,
    upgrade_id VARCHAR(36),
    current_level INT DEFAULT 0,
    current_multiplier DOUBLE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_outfit_id) REFERENCES user_outfits(user_id, outfit_id),
    FOREIGN KEY (upgrade_id) REFERENCES upgrades(id)
);

-- Table: user_outfits_realm
CREATE TABLE user_outfits_realm(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
	user_outfit_id VARCHAR(36) NOT NULL,
    realm_path_id INT UNSIGNED NOT NULL,
	realm_branch_id INT UNSIGNED NOT NULL,
	realm_step_id INT UNSIGNED NOT NULL,
	realm_ascension_id INT UNSIGNED NOT NULL,
	realm_major_id INT UNSIGNED NOT NULL,
    cultivation_path ENUM('SPELL', 'BODY', 'SOUL') NULL DEFAULT 'SPELL',
    current_experience BIGINT DEFAULT 0,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, user_outfit_id) REFERENCES user_outfits(user_id, outfit_id),
    FOREIGN KEY (realm_path_id) REFERENCES realm_paths(id),
    FOREIGN KEY (realm_branch_id) REFERENCES realm_branches(id),
    FOREIGN KEY (realm_step_id) REFERENCES realm_steps(id),
    FOREIGN KEY (realm_ascension_id) REFERENCES realm_ascensions(id),
    FOREIGN KEY (realm_major_id) REFERENCES realm_majors(id)
);

-- Table: user_bases
CREATE TABLE user_bases(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    base_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (base_id) REFERENCES bases(id)
);

-- Table: user_cities
CREATE TABLE user_cities(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    city_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (city_id) REFERENCES cities(id)
);

-- Table: user_employees
CREATE TABLE user_employees(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    employee_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (employee_id) REFERENCES employees(id)
);

-- Table: user_worlds
CREATE TABLE user_worlds(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    world_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (world_id) REFERENCES worlds(id)
);

-- Table: user_trains
CREATE TABLE user_trains(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    train_id VARCHAR(36) NOT NULL,
	rare VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    experience DOUBLE DEFAULT 0,
    star INT DEFAULT 0,
    quality DOUBLE DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (train_id) REFERENCES trains(id)
);

-- Table: user_settings
CREATE TABLE user_settings (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,   -- PostgreSQL dùng BIGSERIAL
    user_id VARCHAR(64) NOT NULL,           -- hoặc UUID
    setting_key VARCHAR(255) NOT NULL,      -- ví dụ: "audio.music", "graphics.quality"
    setting_value TEXT NOT NULL,            -- giá trị (string/BOOLEAN/FLOAT/json)
    value_type VARCHAR(20) NOT NULL,        -- "string" | "BOOLEAN" | "FLOAT" | "json" | "INT"
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Table: card_heroes_gallery
CREATE TABLE card_heroes_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_hero_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_hero_id) REFERENCES card_heroes(id)
);

-- Table: books_gallery
CREATE TABLE books_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    book_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (book_id) REFERENCES books(id)
);

-- Table: card_monsters_gallery
CREATE TABLE card_monsters_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_monster_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_monster_id) REFERENCES card_monsters(id)
);

-- Table: card_captains_gallery
CREATE TABLE card_captains_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_captain_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_captain_id) REFERENCES card_captains(id)
);

-- Table: card_colonels_gallery
CREATE TABLE card_colonels_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_colonel_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_colonel_id) REFERENCES card_colonels(id)
);

-- Table: card_generals_gallery
CREATE TABLE card_generals_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_general_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_general_id) REFERENCES card_generals(id)
);

-- Table: card_admirals_gallery
CREATE TABLE card_admirals_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_admiral_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_admiral_id) REFERENCES card_admirals(id)
);

-- Table: card_soldiers_gallery
CREATE TABLE card_soldiers_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_soldier_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_soldier_id) REFERENCES card_soldiers(id)
);

-- Table: achievements_gallery
CREATE TABLE achievements_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    achievement_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (achievement_id) REFERENCES achievements(id)
);

-- Table: collaboration_equipments_gallery
CREATE TABLE collaboration_equipments_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    collaboration_equipment_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (collaboration_equipment_id) REFERENCES collaboration_equipments(id)
);

-- Table: equipments_gallery
CREATE TABLE equipments_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    equipment_id VARCHAR(36) NOT NULL,
    
	status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (equipment_id) REFERENCES equipments(id)
);

-- Table: pets_gallery
CREATE TABLE pets_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    pet_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (pet_id) REFERENCES pets(id)
);

-- Table: card_militaries_gallery
CREATE TABLE card_militaries_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_military_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_military_id) REFERENCES card_militaries(id)
);

-- Table: card_spells_gallery
CREATE TABLE card_spells_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_spell_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_spell_id) REFERENCES card_spells(id)
);

-- Table: skills_gallery
CREATE TABLE skills_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: medals_gallery
CREATE TABLE medals_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    medal_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (medal_id) REFERENCES medals(id)
);

-- Table: titles_gallery
CREATE TABLE titles_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    title_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (title_id) REFERENCES titles(id)
);

-- Table: borders_gallery
CREATE TABLE borders_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    border_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (border_id) REFERENCES borders(id)
);

-- Table: avatars_gallery
CREATE TABLE avatars_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    avatar_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (avatar_id) REFERENCES avatars(id)
);

-- Table: symbols_gallery
CREATE TABLE symbols_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    symbol_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (symbol_id) REFERENCES symbols(id)
);

-- Table: collaborations_gallery
CREATE TABLE collaborations_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    collaboration_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (collaboration_id) REFERENCES collaborations(id)
);

-- Table: relics_gallery
CREATE TABLE relics_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    relic_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (relic_id) REFERENCES relics(id)
);

-- Table: magic_formation_circles_gallery
CREATE TABLE magic_formation_circles_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    mfc_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (mfc_id) REFERENCES magic_formation_circles(id)
);

-- Table: talismans_gallery
CREATE TABLE talismans_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    talisman_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (talisman_id) REFERENCES talismans(id)
);

-- Table: puppets_gallery
CREATE TABLE puppets_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    puppet_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (puppet_id) REFERENCES puppets(id)
);

-- Table: alchemies_gallery
CREATE TABLE alchemies_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    alchemy_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (alchemy_id) REFERENCES alchemies(id)
);

-- Table: forges_gallery
CREATE TABLE forges_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    forge_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (forge_id) REFERENCES forges(id)
);

-- Table: card_lives_gallery
CREATE TABLE card_lives_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_life_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_life_id) REFERENCES card_lives(id)
);

-- Table: artworks_gallery
CREATE TABLE artworks_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    artwork_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (artwork_id) REFERENCES artworks(id)
);

-- Table: spirit_beasts_gallery
CREATE TABLE spirit_beasts_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    spirit_beast_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (spirit_beast_id) REFERENCES spirit_beasts(id)
);

-- Table: spirit_cards_gallery
CREATE TABLE spirit_cards_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    spirit_card_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (spirit_card_id) REFERENCES spirit_cards(id)
);

-- Table: architectures_gallery
CREATE TABLE architectures_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    architecture_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (architecture_id) REFERENCES architectures(id)
);

-- Table: technologies_gallery
CREATE TABLE technologies_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    technology_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (technology_id) REFERENCES technologies(id)
);

-- Table: vehicles_gallery
CREATE TABLE vehicles_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    vehicle_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles(id)
);

-- Table: artifacts_gallery
CREATE TABLE artifacts_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    artifact_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (artifact_id) REFERENCES artifacts(id)
);

-- Table: cores_gallery
CREATE TABLE cores_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    core_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (core_id) REFERENCES cores(id)
);

-- Table: weapons_gallery
CREATE TABLE weapons_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    weapon_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (weapon_id) REFERENCES weapons(id)
);

-- Table: robots_gallery
CREATE TABLE robots_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    robot_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (robot_id) REFERENCES robots(id)
);

-- Table: badges_gallery
CREATE TABLE badges_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    badge_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (badge_id) REFERENCES badges(id)
);

-- Table: mecha_beasts_gallery
CREATE TABLE mecha_beasts_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    mecha_beast_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (mecha_beast_id) REFERENCES mecha_beasts(id)
);

-- Table: runes_gallery
CREATE TABLE runes_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    rune_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (rune_id) REFERENCES runes(id)
);

-- Table: furnitures_gallery
CREATE TABLE furnitures_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    furniture_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (furniture_id) REFERENCES furnitures(id)
);

-- Table: foods_gallery
CREATE TABLE foods_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    food_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (food_id) REFERENCES foods(id)
);

-- Table: beverages_gallery
CREATE TABLE beverages_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    beverage_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (beverage_id) REFERENCES beverages(id)
);

-- Table: buildings_gallery
CREATE TABLE buildings_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    building_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (building_id) REFERENCES buildings(id)
);

-- Table: plants_gallery
CREATE TABLE plants_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    plant_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (plant_id) REFERENCES plants(id)
);

-- Table: fashions_gallery
CREATE TABLE fashions_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    fashion_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (fashion_id) REFERENCES fashions(id)
);

-- Table: emojis_gallery
CREATE TABLE emojis_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    emoji_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (emoji_id) REFERENCES emojis(id)
);

-- Table: outfits_gallery
CREATE TABLE outfits_gallery(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    outfit_id VARCHAR(36) NOT NULL,
    
    status VARCHAR(36),
    current_star INT,
    temp_star INT,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (outfit_id) REFERENCES outfits(id)
);

-- Table: user_currencies
CREATE TABLE user_currencies(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    quantity BIGINT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: mails
CREATE TABLE mails (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    sender_id VARCHAR(36) NULL,             -- NULL nếu là SYSTEM mail
    subject VARCHAR(100) NOT NULL, 
    body TEXT, 
    type VARCHAR(36) NOT NULL,              -- SYSTEM, REWARD, RANKING, ANNOUNCEMENT...
    is_global BOOLEAN DEFAULT FALSE,        -- TRUE: Gửi toàn server (không cần tạo dòng trong user_mails)
    expired_at TIMESTAMP NULL,             -- Hạn chót nhận mail/quà
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    FOREIGN KEY (sender_id) REFERENCES users(id) ON DELETE SET NULL,
    
    -- INDEXES CHO BẢNG MAILS
    INDEX idx_mails_global_expired (is_global, expired_at), -- Lọc mail Global còn hạn cho User
    INDEX idx_mails_type (type),                           -- Lọc mail theo loại (SYSTEM, RANKING...)
    INDEX idx_mails_created_at (created_at DESC)           -- Sắp xếp mail mới nhất
);

-- Table: mail_items
CREATE TABLE mail_items (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    mail_id VARCHAR(36) NOT NULL,
    object_id VARCHAR(36) NOT NULL,         -- ID Card, Item, Gem, Gold...
    object_type VARCHAR(36) NOT NULL,       -- CARD_HERO, ITEM, CURRENCY...
    quantity INT DEFAULT 0 DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (mail_id) REFERENCES mails(id) ON DELETE CASCADE,
    
    -- INDEXES CHO BẢNG MAIL_ITEMS
    INDEX idx_mail_items_mail_id (mail_id)  -- Optimize JOIN khi lấy danh sách quà của 1 mail
);

-- Table: user_mails
CREATE TABLE user_mails (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    user_id VARCHAR(36) NOT NULL,
    mail_id VARCHAR(36) NOT NULL,
    is_read BOOLEAN DEFAULT FALSE, 
    is_claimed BOOLEAN DEFAULT FALSE,       -- Trạng thái nhận quà
    is_deleted BOOLEAN DEFAULT FALSE,
    read_at TIMESTAMP NULL,
    claimed_at TIMESTAMP NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP, -- Thời điểm gửi cho user này

    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (mail_id) REFERENCES mails(id) ON DELETE CASCADE,
    UNIQUE KEY uk_user_mail (user_id, mail_id),    -- Tránh gửi trùng 1 mail cho 1 user
    
    -- INDEXES CHO BẢNG USER_MAILS (RẤT QUAN TRỌNG CHO BẢNG NÀY VÌ DỮ LIỆU CỰC LỚN)
    -- Composite Index lấy danh sách hộp thư chính của User (chưa xóa, sắp xếp theo thời gian)
    INDEX idx_user_mails_inbox (user_id, is_deleted, created_at DESC),

    -- Composite Index đếm/lọc nhanh số mail CHƯA ĐỌC (để hiển thị Chấm đỏ/Badge thông báo)
    INDEX idx_user_mails_unread (user_id, is_read, is_deleted),

    -- Composite Index lọc nhanh các mail CÒN QUÀ CHƯA NHẬN (Nút "Nhận nhanh" / Claim All)
    INDEX idx_user_mails_unclaimed (user_id, is_claimed, is_deleted)
);

-- Table: game_item_catalog
CREATE TABLE game_item_catalog (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    object_id VARCHAR(64) NOT NULL,
    object_type VARCHAR(50) NOT NULL,
    name VARCHAR(255) NOT NULL,
    image VARCHAR(500) DEFAULT NULL,
    rare VARCHAR(50) DEFAULT NULL,
    quality DOUBLE DEFAULT NULL,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
    physical_attack DOUBLE DEFAULT 0,
    physical_defense DOUBLE DEFAULT 0,
    magical_attack DOUBLE DEFAULT 0,
    magical_defense DOUBLE DEFAULT 0,
    chemical_attack DOUBLE DEFAULT 0,
    chemical_defense DOUBLE DEFAULT 0,
    atomic_attack DOUBLE DEFAULT 0,
    atomic_defense DOUBLE DEFAULT 0,
    mental_attack DOUBLE DEFAULT 0,
    mental_defense DOUBLE DEFAULT 0,
    speed DOUBLE DEFAULT 0,
    critical_damage_rate DOUBLE DEFAULT 0,
    critical_rate DOUBLE DEFAULT 0,
    critical_resistance_rate DOUBLE DEFAULT 0,
    ignore_critical_rate DOUBLE DEFAULT 0,
    penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
    evasion_rate DOUBLE DEFAULT 0,
    damage_absorption_rate DOUBLE DEFAULT 0,
    ignore_damage_absorption_rate DOUBLE DEFAULT 0,
    absorbed_damage_rate DOUBLE DEFAULT 0,
    vitality_regeneration_rate DOUBLE DEFAULT 0,
    vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
    accuracy_rate DOUBLE DEFAULT 0,
    lifesteal_rate DOUBLE DEFAULT 0,
    shield_strength DOUBLE DEFAULT 0,
    tenacity DOUBLE DEFAULT 0,
    resistance_rate DOUBLE DEFAULT 0,
    combo_rate DOUBLE DEFAULT 0,
    ignore_combo_rate DOUBLE DEFAULT 0,
    combo_damage_rate DOUBLE DEFAULT 0,
    combo_resistance_rate DOUBLE DEFAULT 0,
    stun_rate DOUBLE DEFAULT 0,
    ignore_stun_rate DOUBLE DEFAULT 0,
    reflection_rate DOUBLE DEFAULT 0,
    ignore_reflection_rate DOUBLE DEFAULT 0,
    reflection_damage_rate DOUBLE DEFAULT 0,
    reflection_resistance_rate DOUBLE DEFAULT 0,
    vital_energy DOUBLE DEFAULT 0,
    vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
    damage_to_different_faction_rate DOUBLE DEFAULT 0,
    resistance_to_different_faction_rate DOUBLE DEFAULT 0,
    damage_to_same_faction_rate DOUBLE DEFAULT 0,
    resistance_to_same_faction_rate DOUBLE DEFAULT 0,
    normal_damage_rate DOUBLE DEFAULT 0,
    normal_resistance_rate DOUBLE DEFAULT 0,
    skill_damage_rate DOUBLE DEFAULT 0,
    skill_resistance_rate DOUBLE DEFAULT 0,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    INDEX idx_catalog_lookup (object_type, object_id)
);

-- Table: user_game_item_catalog
CREATE TABLE user_game_item_catalog (
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    object_id VARCHAR(64) NOT NULL,
    object_type VARCHAR(50) NOT NULL,
    rare VARCHAR(50) DEFAULT NULL,
    quality DOUBLE DEFAULT NULL,
    level INT DEFAULT 0,
    star INT DEFAULT 0,
    quantity DOUBLE DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
    physical_attack DOUBLE DEFAULT 0,
    physical_defense DOUBLE DEFAULT 0,
    magical_attack DOUBLE DEFAULT 0,
    magical_defense DOUBLE DEFAULT 0,
    chemical_attack DOUBLE DEFAULT 0,
    chemical_defense DOUBLE DEFAULT 0,
    atomic_attack DOUBLE DEFAULT 0,
    atomic_defense DOUBLE DEFAULT 0,
    mental_attack DOUBLE DEFAULT 0,
    mental_defense DOUBLE DEFAULT 0,
    speed DOUBLE DEFAULT 0,
    critical_damage_rate DOUBLE DEFAULT 0,
    critical_rate DOUBLE DEFAULT 0,
    critical_resistance_rate DOUBLE DEFAULT 0,
    ignore_critical_rate DOUBLE DEFAULT 0,
    penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
    evasion_rate DOUBLE DEFAULT 0,
    damage_absorption_rate DOUBLE DEFAULT 0,
    ignore_damage_absorption_rate DOUBLE DEFAULT 0,
    absorbed_damage_rate DOUBLE DEFAULT 0,
    vitality_regeneration_rate DOUBLE DEFAULT 0,
    vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
    accuracy_rate DOUBLE DEFAULT 0,
    lifesteal_rate DOUBLE DEFAULT 0,
    shield_strength DOUBLE DEFAULT 0,
    tenacity DOUBLE DEFAULT 0,
    resistance_rate DOUBLE DEFAULT 0,
    combo_rate DOUBLE DEFAULT 0,
    ignore_combo_rate DOUBLE DEFAULT 0,
    combo_damage_rate DOUBLE DEFAULT 0,
    combo_resistance_rate DOUBLE DEFAULT 0,
    stun_rate DOUBLE DEFAULT 0,
    ignore_stun_rate DOUBLE DEFAULT 0,
    reflection_rate DOUBLE DEFAULT 0,
    ignore_reflection_rate DOUBLE DEFAULT 0,
    reflection_damage_rate DOUBLE DEFAULT 0,
    reflection_resistance_rate DOUBLE DEFAULT 0,
    vital_energy DOUBLE DEFAULT 0,
    vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
    damage_to_different_faction_rate DOUBLE DEFAULT 0,
    resistance_to_different_faction_rate DOUBLE DEFAULT 0,
    damage_to_same_faction_rate DOUBLE DEFAULT 0,
    resistance_to_same_faction_rate DOUBLE DEFAULT 0,
    normal_damage_rate DOUBLE DEFAULT 0,
    normal_resistance_rate DOUBLE DEFAULT 0,
    skill_damage_rate DOUBLE DEFAULT 0,
    skill_resistance_rate DOUBLE DEFAULT 0,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    INDEX idx_user_catalog_lookup (user_id, object_type, object_id)
);

-- Table: user_powers
CREATE TABLE user_powers(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    type VARCHAR(255) NOT NULL,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_stats
CREATE TABLE user_stats(
    user_id VARCHAR(36) NOT NULL,
    type VARCHAR(255) DEFAULT NULL,
    
    all_power DOUBLE DEFAULT 0,
    all_health DOUBLE DEFAULT 0,
	all_physical_attack DOUBLE DEFAULT 0,
	all_physical_defense DOUBLE DEFAULT 0,
	all_magical_attack DOUBLE DEFAULT 0,
	all_magical_defense DOUBLE DEFAULT 0,
	all_chemical_attack DOUBLE DEFAULT 0,
	all_chemical_defense DOUBLE DEFAULT 0,
	all_atomic_attack DOUBLE DEFAULT 0,
	all_atomic_defense DOUBLE DEFAULT 0,
	all_mental_attack DOUBLE DEFAULT 0,
	all_mental_defense DOUBLE DEFAULT 0,
	all_speed DOUBLE DEFAULT 0,
	all_critical_damage_rate DOUBLE DEFAULT 0,
	all_critical_rate DOUBLE DEFAULT 0,
	all_critical_resistance_rate DOUBLE DEFAULT 0, 
	all_ignore_critical_rate DOUBLE DEFAULT 0, 
	all_penetration_rate DOUBLE DEFAULT 0,
    all_penetration_resistance_rate DOUBLE DEFAULT 0,
	all_evasion_rate DOUBLE DEFAULT 0,
	all_damage_absorption_rate DOUBLE DEFAULT 0,
	all_ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	all_absorbed_damage_rate DOUBLE DEFAULT 0, 
	all_vitality_regeneration_rate DOUBLE DEFAULT 0,
	all_vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	all_accuracy_rate DOUBLE DEFAULT 0,
	all_lifesteal_rate DOUBLE DEFAULT 0,
	all_shield_strength DOUBLE DEFAULT 0,
	all_tenacity DOUBLE DEFAULT 0,
	all_resistance_rate DOUBLE DEFAULT 0,
	all_combo_rate DOUBLE DEFAULT 0, 
	all_ignore_combo_rate DOUBLE DEFAULT 0, 
	all_combo_damage_rate DOUBLE DEFAULT 0, 
	all_combo_resistance_rate DOUBLE DEFAULT 0, 
	all_stun_rate DOUBLE DEFAULT 0, 
	all_ignore_stun_rate DOUBLE DEFAULT 0, 
	all_reflection_rate DOUBLE DEFAULT 0,  
	all_ignore_reflection_rate DOUBLE DEFAULT 0, 
	all_reflection_damage_rate DOUBLE DEFAULT 0, 
	all_reflection_resistance_rate DOUBLE DEFAULT 0, 
	all_vital_energy DOUBLE DEFAULT 0,
	all_vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	all_damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	all_resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	all_damage_to_same_faction_rate DOUBLE DEFAULT 0,
	all_resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	all_normal_damage_rate DOUBLE DEFAULT 0, 
	all_normal_resistance_rate DOUBLE DEFAULT 0, 
	all_skill_damage_rate DOUBLE DEFAULT 0, 
	all_skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (user_id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: animes
CREATE TABLE animes (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_animes
CREATE TABLE user_animes(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    anime_id VARCHAR(36) NOT NULL,
    anime_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (anime_id) REFERENCES animes(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: science_fictions
CREATE TABLE science_fictions (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_science_fictions
CREATE TABLE user_science_fictions(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    science_fiction_id VARCHAR(36) NOT NULL,
    science_fiction_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (science_fiction_id) REFERENCES science_fictions(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: researchs
CREATE TABLE researchs (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_researchs
CREATE TABLE user_researchs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    research_id VARCHAR(36) NOT NULL,
    research_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (research_id) REFERENCES researchs(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: archives
CREATE TABLE archives (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_archives
CREATE TABLE user_archives(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    archive_id VARCHAR(36) NOT NULL,
    archive_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (archive_id) REFERENCES archives(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: universes
CREATE TABLE universes (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_universes
CREATE TABLE user_universes(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    universe_id VARCHAR(36) NOT NULL,
    universe_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (universe_id) REFERENCES universes(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hiins
CREATE TABLE hiins (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hiins
CREATE TABLE user_hiins(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hiin_id VARCHAR(36) NOT NULL,
    hiin_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hiin_id) REFERENCES hiins(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: sswns
CREATE TABLE sswns (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_sswns
CREATE TABLE user_sswns(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    sswn_id VARCHAR(36) NOT NULL,
    sswn_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (sswn_id) REFERENCES sswns(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hitns
CREATE TABLE hitns (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hitns
CREATE TABLE user_hitns(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hitn_id VARCHAR(36) NOT NULL,
    hitn_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hitn_id) REFERENCES hitns(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hihns
CREATE TABLE hihns (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hihns
CREATE TABLE user_hihns(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hihn_id VARCHAR(36) NOT NULL,
    hihn_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hihn_id) REFERENCES hihns(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hiens
CREATE TABLE hiens (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hiens
CREATE TABLE user_hiens(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hien_id VARCHAR(36) NOT NULL,
    hien_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hien_id) REFERENCES hiens(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hicas
CREATE TABLE hicas (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hicas
CREATE TABLE user_hicas(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hica_id VARCHAR(36) NOT NULL,
    hica_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hica_id) REFERENCES hicas(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hirns
CREATE TABLE hirns (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hirns
CREATE TABLE user_hirns(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hirn_id VARCHAR(36) NOT NULL,
    hirn_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hirn_id) REFERENCES hirns(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hidcs
CREATE TABLE hidcs (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hidcs
CREATE TABLE user_hidcs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hidc_id VARCHAR(36) NOT NULL,
    hidc_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hidc_id) REFERENCES hidcs(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hicbs
CREATE TABLE hicbs (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hicbs
CREATE TABLE user_hicbs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hicb_id VARCHAR(36) NOT NULL,
    hicb_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hicb_id) REFERENCES hicbs(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: hisns
CREATE TABLE hisns (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_hisns
CREATE TABLE user_hisns(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    hisn_id VARCHAR(36) NOT NULL,
    hisn_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (hisn_id) REFERENCES hisns(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: cosmic_imprINTs
CREATE TABLE cosmic_imprINTs (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_cosmic_imprINTs
CREATE TABLE user_cosmic_imprINTs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    cosmic_imprINT_id VARCHAR(36) NOT NULL,
    cosmic_imprINT_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (cosmic_imprINT_id) REFERENCES cosmic_imprINTs(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: primordial_imprINTs
CREATE TABLE primordial_imprINTs (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_primordial_imprINTs
CREATE TABLE user_primordial_imprINTs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    primordial_imprINT_id VARCHAR(36) NOT NULL,
    primordial_imprINT_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (primordial_imprINT_id) REFERENCES primordial_imprINTs(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: path_of_lord_imprINTs
CREATE TABLE path_of_lord_imprINTs (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(50),
    base_multiplier DOUBLE,
    max_level INT DEFAULT 100,
    
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    FOREIGN KEY (id) REFERENCES features(id)
);

-- Table: user_path_of_lord_imprINTs
CREATE TABLE user_path_of_lord_imprINTs(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    path_of_lord_imprINT_id VARCHAR(36) NOT NULL,
    path_of_lord_imprINT_level INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

	percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (path_of_lord_imprINT_id) REFERENCES path_of_lord_imprINTs(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_gear_equipment
CREATE TABLE user_gear_equipment(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0051` (`user_id`, `number_of_gear`),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: user_gear_equipment_detail
CREATE TABLE user_gear_equipment_detail(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    equipment_id VARCHAR(36) NOT NULL,
    position INT DEFAULT 0,
    
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    FOREIGN KEY (user_id, number_of_gear) REFERENCES user_gear_equipment(user_id, number_of_gear),
    FOREIGN KEY (`user_id`, `equipment_id`) REFERENCES user_equipments(`user_id`, `equipment_id`)
);

-- Table: user_card_heroes_gear_equipment
CREATE TABLE user_card_heroes_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_hero_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_captains_gear_equipment
CREATE TABLE user_card_captains_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_captain_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_colonels_gear_equipment
CREATE TABLE user_card_colonels_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_colonel_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_generals_gear_equipment
CREATE TABLE user_card_generals_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_general_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_admirals_gear_equipment
CREATE TABLE user_card_admirals_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_admiral_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_monsters_gear_equipment
CREATE TABLE user_card_monsters_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_monster_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_militaries_gear_equipment
CREATE TABLE user_card_militaries_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_military_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_soldiers_gear_equipment
CREATE TABLE user_card_soldiers_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_soldier_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: user_card_spells_gear_equipment
CREATE TABLE user_card_spells_gear_equipment(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    card_spell_id VARCHAR(36) NOT NULL,
    number_of_gear INT DEFAULT 0,
    
    PRIMARY KEY (id)
);

-- Table: card_heroes_skills
CREATE TABLE card_heroes_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_hero_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_hero_id) REFERENCES user_card_heroes(user_id, card_hero_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_captains_skills
CREATE TABLE card_captains_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_captain_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_captain_id) REFERENCES user_card_captains(user_id, card_captain_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_colonels_skills
CREATE TABLE card_colonels_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_colonel_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE, 
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_colonel_id) REFERENCES user_card_colonels(user_id, card_colonel_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_generals_skills
CREATE TABLE card_generals_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_general_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_general_id) REFERENCES user_card_generals(user_id, card_general_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_admirals_skills
CREATE TABLE card_admirals_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_admiral_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_admiral_id) REFERENCES user_card_admirals(user_id, card_admiral_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_militaries_skills
CREATE TABLE card_militaries_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_military_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id,card_military_id) REFERENCES user_card_militaries(user_id, card_military_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_monsters_skills
CREATE TABLE card_monsters_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_monster_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_monster_id) REFERENCES user_card_monsters(user_id, card_monster_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_spells_skills
CREATE TABLE card_spells_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_spell_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_spell_id) REFERENCES user_card_spells(user_id, card_spell_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_soldiers_skills
CREATE TABLE card_soldiers_skills(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_soldier_id VARCHAR(36) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    position INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id, card_soldier_id) REFERENCES user_card_soldiers(user_id, card_soldier_id),
    -- FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (skill_id) REFERENCES skills(id)
);

-- Table: card_captain_trade
CREATE TABLE card_captain_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_captain_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_captain_id) REFERENCES card_captains(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_colonel_trade
CREATE TABLE card_colonel_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_colonel_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_colonel_id) REFERENCES card_colonels(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_general_trade
CREATE TABLE card_general_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_general_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_general_id) REFERENCES card_generals(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_admiral_trade
CREATE TABLE card_admiral_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_admiral_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_admiral_id) REFERENCES card_admirals(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: book_trade
CREATE TABLE book_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    book_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (book_id) REFERENCES books(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: border_trade
CREATE TABLE border_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    border_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (border_id) REFERENCES borders(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: avatar_trade
CREATE TABLE avatar_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    avatar_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (avatar_id) REFERENCES avatars(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_hero_trade
CREATE TABLE card_hero_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_hero_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_hero_id) REFERENCES card_heroes(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: collaboration_trade
CREATE TABLE collaboration_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    collaboration_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (collaboration_id) REFERENCES collaborations(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: collaboration_equipment_trade
CREATE TABLE collaboration_equipment_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    collaboration_equipment_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (collaboration_equipment_id) REFERENCES collaboration_equipments(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: equipment_trade
CREATE TABLE equipment_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    equipment_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (equipment_id) REFERENCES equipments(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: skill_trade
CREATE TABLE skill_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    skill_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
	price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (skill_id) REFERENCES skills(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: item_trade
CREATE TABLE item_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    item_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (item_id) REFERENCES items(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: medal_trade
CREATE TABLE medal_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    medal_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (medal_id) REFERENCES medals(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: pet_trade
CREATE TABLE pet_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    pet_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (pet_id) REFERENCES pets(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: symbol_trade
CREATE TABLE symbol_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    symbol_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (symbol_id) REFERENCES symbols(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: title_trade
CREATE TABLE title_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    title_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (title_id) REFERENCES titles(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_monster_trade
CREATE TABLE card_monster_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_monster_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_monster_id) REFERENCES card_monsters(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: achievement_trade
CREATE TABLE achievement_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    achievement_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (achievement_id) REFERENCES achievements(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_military_trade
CREATE TABLE card_military_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_military_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_military_id) REFERENCES card_militaries(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_spell_trade
CREATE TABLE card_spell_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_spell_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_spell_id) REFERENCES card_spells(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: relic_trade
CREATE TABLE relic_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    relic_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (relic_id) REFERENCES relics(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: magic_formation_circle_trade
CREATE TABLE magic_formation_circle_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    mfc_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (mfc_id) REFERENCES magic_formation_circles(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: talisman_trade
CREATE TABLE talisman_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    talisman_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (talisman_id) REFERENCES talismans(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: puppet_trade
CREATE TABLE puppet_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    puppet_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (puppet_id) REFERENCES puppets(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: alchemy_trade
CREATE TABLE alchemy_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    alchemy_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (alchemy_id) REFERENCES alchemies(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: forge_trade
CREATE TABLE forge_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    forge_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (forge_id) REFERENCES forges(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_life_trade
CREATE TABLE card_life_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_life_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_life_id) REFERENCES card_lives(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: artwork_trade
CREATE TABLE artwork_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    artwork_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (artwork_id) REFERENCES artworks(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: spirit_beast_trade
CREATE TABLE spirit_beast_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    spirit_beast_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (spirit_beast_id) REFERENCES spirit_beasts(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: spirit_card_trade
CREATE TABLE spirit_card_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    spirit_card_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (spirit_card_id) REFERENCES spirit_cards(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: architecture_trade
CREATE TABLE architecture_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    architecture_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (architecture_id) REFERENCES architectures(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: technology_trade
CREATE TABLE technology_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    technology_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (technology_id) REFERENCES technologies(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: vehicle_trade
CREATE TABLE vehicle_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    vehicle_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (vehicle_id) REFERENCES vehicles(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: artifact_trade
CREATE TABLE artifact_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    artifact_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (artifact_id) REFERENCES artifacts(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: core_trade
CREATE TABLE core_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    core_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (core_id) REFERENCES cores(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: weapon_trade
CREATE TABLE weapon_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    weapon_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (weapon_id) REFERENCES weapons(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: robot_trade
CREATE TABLE robot_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    robot_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (robot_id) REFERENCES robots(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: badge_trade
CREATE TABLE badge_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    badge_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (badge_id) REFERENCES badges(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: mecha_beast_trade
CREATE TABLE mecha_beast_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    mecha_beast_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (mecha_beast_id) REFERENCES mecha_beasts(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: rune_trade
CREATE TABLE rune_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    rune_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (rune_id) REFERENCES runes(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: furniture_trade
CREATE TABLE furniture_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    furniture_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (furniture_id) REFERENCES furnitures(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: food_trade
CREATE TABLE food_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    food_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (food_id) REFERENCES foods(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: beverage_trade
CREATE TABLE beverage_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    beverage_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (beverage_id) REFERENCES beverages(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: building_trade
CREATE TABLE building_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    building_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (building_id) REFERENCES buildings(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: plant_trade
CREATE TABLE plant_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    plant_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (plant_id) REFERENCES plants(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: fashion_trade
CREATE TABLE fashion_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    fashion_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (fashion_id) REFERENCES fashions(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: emoji_trade
CREATE TABLE emoji_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    emoji_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (emoji_id) REFERENCES emojis(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: card_soldier_trade
CREATE TABLE card_soldier_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    card_soldier_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_soldier_id) REFERENCES card_soldiers(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: outfit_trade
CREATE TABLE outfit_trade(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    outfit_id VARCHAR(36) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    price DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (outfit_id) REFERENCES outfits(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: game_architectures
CREATE TABLE game_architectures (
    id VARCHAR(255) PRIMARY KEY, -- Ví dụ: 'arch_alchemy'
    name VARCHAR(255) NOT NULL, -- Ví dụ: 'ALCHEMIES'
    type VARCHAR(50) NOT NULL DEFAULT 'CREATE', -- 'CREATE', 'UPGRADE', 'INSPECT', etc.
    object_type VARCHAR(255) NOT NULL,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: game_architecture_categories
CREATE TABLE game_architecture_categories (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL, -- Ví dụ: 'cat_prep'
    architecture_id VARCHAR(255) NOT NULL,
    name VARCHAR(255) NOT NULL, -- Ví dụ: 'Preparation Tools'
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (architecture_id) REFERENCES game_architectures(id)
);

-- Table: game_architecture_tools
CREATE TABLE game_architecture_tools (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL, -- Ví dụ: 'tool_crafting_bench'
    category_id VARCHAR(36) NOT NULL,
    name VARCHAR(255) NOT NULL, -- Ví dụ: 'Alchemy Crafting Table'
    description TEXT,
    max_level INT DEFAULT 100,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (category_id) REFERENCES game_architecture_categories(id)
);

-- Table: user_game_architectures
CREATE TABLE user_game_architectures (
    user_id VARCHAR(36) NOT NULL,
    architecture_id VARCHAR(255) NOT NULL,
    level INT DEFAULT 0,
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 
    
    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY uk_user_architecture (user_id, architecture_id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (architecture_id) REFERENCES game_architectures(id)
);

-- Table: user_game_architecture_tools
CREATE TABLE user_game_architecture_tools (
    user_id VARCHAR(36) NOT NULL,
    tool_id VARCHAR(36) NOT NULL,
    level INT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY uk_user_tool (user_id, tool_id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (tool_id) REFERENCES game_architecture_tools(id)
);

-- Table: campaigns
CREATE TABLE campaigns(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    chapter VARCHAR(100) NOT NULL,
    type VARCHAR(100),
    sub_type VARCHAR(100),
    difficulty VARCHAR(255),
    level_required INT DEFAULT 0,
    description TEXT,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id)
);

-- Table: campaign_details
CREATE TABLE campaign_details(
    campaign_id VARCHAR(36) DEFAULT NULL,
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    chapter VARCHAR(100) NOT NULL,
    name VARCHAR(100),
    difficulty VARCHAR(255),
    level_required INT,
    strength_multiplier DOUBLE DEFAULT 0,
    description TEXT,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (campaign_id) REFERENCES campaigns(id)
);

-- Table: campaign_detail_card_heroes
CREATE TABLE campaign_detail_card_heroes (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    campaign_id VARCHAR(36) DEFAULT NULL,
    campaign_detail_id VARCHAR(36) DEFAULT NULL, 
    card_hero_id VARCHAR(36) NOT NULL,  
    chapter VARCHAR(100) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id), 
    FOREIGN KEY (campaign_id) REFERENCES campaigns(id),    
    FOREIGN KEY (campaign_detail_id) REFERENCES campaign_details(id),
    FOREIGN KEY (card_hero_id) REFERENCES card_heroes(id)
);

-- Table: campaign_rewards
CREATE TABLE campaign_rewards (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    campaign_id VARCHAR(36) DEFAULT NULL,
    campaign_detail_id VARCHAR(36) DEFAULT NULL,
    item_id VARCHAR(36) NOT NULL,
    quantity BIGINT DEFAULT 1,    
    chapter VARCHAR(100) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),     
    FOREIGN KEY (campaign_id) REFERENCES campaigns(id),          
    FOREIGN KEY (campaign_detail_id) REFERENCES campaign_details(id),
    FOREIGN KEY (item_id) REFERENCES items(id)
);

-- Table: user_campaign
CREATE TABLE user_campaign (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,                                  
    campaign_id VARCHAR(36) DEFAULT NULL, 
    campaign_detail_id VARCHAR(36) DEFAULT NULL, 
    stars INT DEFAULT 0,                          
    completion_time DATETIME,                     
    is_completed BOOLEAN DEFAULT FALSE, 

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,  
    PRIMARY KEY (id), 
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (campaign_id) REFERENCES campaigns(id),
    FOREIGN KEY (campaign_detail_id) REFERENCES campaign_details(id)
);

-- Table: quests
CREATE TABLE quests (
    id INT PRIMARY KEY,
    name VARCHAR(255),
    description TEXT,
    required_level INT,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: player_quests
CREATE TABLE player_quests (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    quest_id INT DEFAULT 0,
    status VARCHAR(255),
    start_time DATETIME,
    end_time DATETIME,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (quest_id) REFERENCES quests(id)
);

-- Table: quest_rewards
CREATE TABLE quest_rewards (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    currency_id VARCHAR(36) NOT NULL,
    quest_id INT DEFAULT 0,
    amount INT,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (quest_id) REFERENCES quests(id),
    FOREIGN KEY (currency_id) REFERENCES currencies(id)
);

-- Table: arena_mode
CREATE TABLE arena_mode (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    mode VARCHAR(255) UNIQUE,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: arena
CREATE TABLE arena (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    mode_id VARCHAR(36) NOT NULL,
    start_time DATETIME,
    end_time DATETIME,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (mode_id) REFERENCES arena_mode(id)
);

-- Table: arena_participant
CREATE TABLE arena_participant (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    arena_id VARCHAR(36) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    rank_poINT INT DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,

    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0052` (`arena_id`, `user_id`),
    FOREIGN KEY (arena_id) REFERENCES arena(id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: arena_team
CREATE TABLE arena_team(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	arena_id VARCHAR(36) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    team_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (arena_id, user_id) REFERENCES arena_participant(arena_id, user_id),
    FOREIGN KEY (user_id, team_id) REFERENCES teams(user_id, team_id)
);

-- Table: tower_mode
CREATE TABLE tower_mode (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    mode VARCHAR(255) UNIQUE,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: tower_floor
CREATE TABLE tower_floor (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    mode_id VARCHAR(36),
    floor_number INT, -- tầng số mấy trong mode

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0053` (`mode_id`, `floor_number`),
    FOREIGN KEY (mode_id) REFERENCES tower_mode(id)
);

-- Table: tower_floor_enemy
CREATE TABLE tower_floor_enemy (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    mode_id VARCHAR(36),
    floor_number INT,
    enemy_id VARCHAR(36),     -- id của quái (tham chiếu đến bảng `enemy`)

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
	PRIMARY KEY (id),
    FOREIGN KEY (mode_id, floor_number) REFERENCES tower_floor(mode_id, floor_number),
    FOREIGN KEY (enemy_id) REFERENCES card_heroes(id) -- bạn cần bảng enemy riêng
);

-- Table: tower_rewards
CREATE TABLE tower_rewards (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    mode_id VARCHAR(36) NOT NULL,
    floor_number INT DEFAULT 0,
    item_id VARCHAR(36) NOT NULL,
    quantity BIGINT DEFAULT 1,    

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),     
    FOREIGN KEY (mode_id, floor_number) REFERENCES tower_floor(mode_id, floor_number),          
    FOREIGN KEY (item_id) REFERENCES items(id)
);

-- Table: user_card_hero_operator
CREATE TABLE user_card_hero_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_hero_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_hero_id) REFERENCES user_card_heroes(card_hero_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_captain_operator
CREATE TABLE user_card_captain_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_captain_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_captain_id) REFERENCES user_card_captains(card_captain_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_colonel_operator
CREATE TABLE user_card_colonel_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_colonel_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_colonel_id) REFERENCES user_card_colonels(card_colonel_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_general_operator
CREATE TABLE user_card_general_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_general_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_general_id) REFERENCES user_card_generals(card_general_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_admiral_operator
CREATE TABLE user_card_admiral_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_admiral_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_admiral_id) REFERENCES user_card_admirals(card_admiral_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_military_operator
CREATE TABLE user_card_military_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_military_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_military_id) REFERENCES user_card_militaries(card_military_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_monster_operator
CREATE TABLE user_card_monster_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_monster_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_monster_id) REFERENCES user_card_monsters(card_monster_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_soldier_operator
CREATE TABLE user_card_soldier_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_soldier_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_soldier_id) REFERENCES user_card_soldiers(card_soldier_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: user_card_spell_operator
CREATE TABLE user_card_spell_operator(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    user_id VARCHAR(36) NOT NULL,
    card_spell_id VARCHAR(36) NOT NULL,
    operator_id VARCHAR(36) NOT NULL,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (card_spell_id) REFERENCES user_card_spells(card_spell_id),
	FOREIGN KEY (operator_id) REFERENCES operators(id)
);

-- Table: card_hero_emblem
CREATE TABLE card_hero_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_hero_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_hero_id) REFERENCES card_heroes(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_captain_emblem
CREATE TABLE card_captain_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_captain_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_captain_id) REFERENCES card_captains(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_colonel_emblem
CREATE TABLE card_colonel_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_colonel_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_colonel_id) REFERENCES card_colonels(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_general_emblem
CREATE TABLE card_general_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_general_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_general_id) REFERENCES card_generals(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_admiral_emblem
CREATE TABLE card_admiral_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_admiral_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_admiral_id) REFERENCES card_admirals(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_monster_emblem
CREATE TABLE card_monster_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_monster_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_monster_id) REFERENCES card_monsters(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_military_emblem
CREATE TABLE card_military_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_military_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_military_id) REFERENCES card_militaries(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_spell_emblem
CREATE TABLE card_spell_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_spell_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_spell_id) REFERENCES card_spells(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_soldier_emblem
CREATE TABLE card_soldier_emblem(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_soldier_id VARCHAR(36),
    emblem_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_soldier_id) REFERENCES card_soldiers(id),
    FOREIGN KEY (emblem_id) REFERENCES emblems(id)
);

-- Table: card_hero_class
CREATE TABLE card_hero_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_hero_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_hero_id) REFERENCES card_heroes(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_captain_class
CREATE TABLE card_captain_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_captain_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_captain_id) REFERENCES card_captains(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_colonel_class
CREATE TABLE card_colonel_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_colonel_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_colonel_id) REFERENCES card_colonels(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_general_class
CREATE TABLE card_general_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_general_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_general_id) REFERENCES card_generals(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_admiral_class
CREATE TABLE card_admiral_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_admiral_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_admiral_id) REFERENCES card_admirals(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_monster_class
CREATE TABLE card_monster_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_monster_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_monster_id) REFERENCES card_monsters(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_military_class
CREATE TABLE card_military_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_military_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_military_id) REFERENCES card_militaries(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_spell_class
CREATE TABLE card_spell_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_spell_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_spell_id) REFERENCES card_spells(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: card_soldier_class
CREATE TABLE card_soldier_class(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_soldier_id VARCHAR(36),
    class_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (card_soldier_id) REFERENCES card_soldiers(id),
    FOREIGN KEY (class_id) REFERENCES classes(id)
);

-- Table: master_board
CREATE TABLE master_board(
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    name VARCHAR(100),
    node_id VARCHAR(36) NOT NULL,
    type VARCHAR(100),
    rank_level VARCHAR(100),
    
    position_x INT DEFAULT 0,
    position_y INT DEFAULT 0,
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),    UNIQUE KEY `uq_legacy_fk_0054` (`name`, `node_id`)

);

-- Table: user_master_board
CREATE TABLE user_master_board(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36) NOT NULL,
    name VARCHAR(100),
    node_id VARCHAR(36) NOT NULL,
    rank_level VARCHAR(100),
    
    power DOUBLE DEFAULT 0,
    health DOUBLE DEFAULT 0,
	physical_attack DOUBLE DEFAULT 0,
	physical_defense DOUBLE DEFAULT 0,
	magical_attack DOUBLE DEFAULT 0,
	magical_defense DOUBLE DEFAULT 0,
	chemical_attack DOUBLE DEFAULT 0,
	chemical_defense DOUBLE DEFAULT 0,
	atomic_attack DOUBLE DEFAULT 0,
	atomic_defense DOUBLE DEFAULT 0,
	mental_attack DOUBLE DEFAULT 0,
	mental_defense DOUBLE DEFAULT 0,
	speed DOUBLE DEFAULT 0,
	critical_damage_rate DOUBLE DEFAULT 0,
	critical_rate DOUBLE DEFAULT 0,
	critical_resistance_rate DOUBLE DEFAULT 0, 
	ignore_critical_rate DOUBLE DEFAULT 0, 
	penetration_rate DOUBLE DEFAULT 0,
    penetration_resistance_rate DOUBLE DEFAULT 0,
	evasion_rate DOUBLE DEFAULT 0,
	damage_absorption_rate DOUBLE DEFAULT 0,
	ignore_damage_absorption_rate DOUBLE DEFAULT 0, 
	absorbed_damage_rate DOUBLE DEFAULT 0, 
	vitality_regeneration_rate DOUBLE DEFAULT 0,
	vitality_regeneration_resistance_rate DOUBLE DEFAULT 0,
	accuracy_rate DOUBLE DEFAULT 0,
	lifesteal_rate DOUBLE DEFAULT 0,
	shield_strength DOUBLE DEFAULT 0,
	tenacity DOUBLE DEFAULT 0,
	resistance_rate DOUBLE DEFAULT 0,
	combo_rate DOUBLE DEFAULT 0, 
	ignore_combo_rate DOUBLE DEFAULT 0, 
	combo_damage_rate DOUBLE DEFAULT 0, 
	combo_resistance_rate DOUBLE DEFAULT 0, 
	stun_rate DOUBLE DEFAULT 0, 
	ignore_stun_rate DOUBLE DEFAULT 0, 
	reflection_rate DOUBLE DEFAULT 0,  
	ignore_reflection_rate DOUBLE DEFAULT 0, 
	reflection_damage_rate DOUBLE DEFAULT 0, 
	reflection_resistance_rate DOUBLE DEFAULT 0, 
	vital_energy DOUBLE DEFAULT 0,
	vital_energy_regeneration_rate DOUBLE DEFAULT 0,
	spirit_energy DOUBLE DEFAULT 0,
	spirit_energy_regeneration_rate DOUBLE DEFAULT 0,
	arcane_energy DOUBLE DEFAULT 0,
	arcane_energy_regeneration_rate DOUBLE DEFAULT 0,
	damage_to_different_faction_rate DOUBLE DEFAULT 0, 
	resistance_to_different_faction_rate DOUBLE DEFAULT 0,
	damage_to_same_faction_rate DOUBLE DEFAULT 0,
	resistance_to_same_faction_rate DOUBLE DEFAULT 0 ,
	normal_damage_rate DOUBLE DEFAULT 0, 
	normal_resistance_rate DOUBLE DEFAULT 0, 
	skill_damage_rate DOUBLE DEFAULT 0, 
	skill_resistance_rate DOUBLE DEFAULT 0, 

    percent_all_health DOUBLE DEFAULT 0,
    percent_all_physical_attack DOUBLE DEFAULT 0,
    percent_all_physical_defense DOUBLE DEFAULT 0,
    percent_all_magical_attack DOUBLE DEFAULT 0,
    percent_all_magical_defense DOUBLE DEFAULT 0,
    percent_all_chemical_attack DOUBLE DEFAULT 0,
    percent_all_chemical_defense DOUBLE DEFAULT 0,
    percent_all_atomic_attack DOUBLE DEFAULT 0,
    percent_all_atomic_defense DOUBLE DEFAULT 0,
    percent_all_mental_attack DOUBLE DEFAULT 0,
    percent_all_mental_defense DOUBLE DEFAULT 0,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (name, node_id) REFERENCES master_board(name, node_id)
);

-- Table: daily_checkin
CREATE TABLE daily_checkin(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    day DATE,
    month INT,
    year INT,
    type VARCHAR(100),
    object_id VARCHAR(36),
    quantity BIGINT,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: user_daily_checkin
CREATE TABLE user_daily_checkin(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	user_id VARCHAR(36),
    daily_checkin_id VARCHAR(36),
    status BOOLEAN DEFAULT false,
    day DATE,
    month INT,
    year INT,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    
    PRIMARY KEY (id),
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Table: recipes
CREATE TABLE recipes (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Table: recipe_levels
CREATE TABLE recipe_levels (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    min_level DOUBLE NOT NULL,
    max_level DOUBLE NOT NULL,

    CHECK (min_level <= max_level),
    UNIQUE (min_level, max_level)
);

-- Table: recipe_details
CREATE TABLE recipe_details(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	recipe_id VARCHAR(36) NOT NULL,
    recipe_level_id VARCHAR(36) NOT NULL,
    
    PRIMARY KEY (id),
    UNIQUE KEY `uq_legacy_fk_0055` (`recipe_id`, `recipe_level_id`),
    FOREIGN KEY (recipe_id) REFERENCES recipes(id),
    FOREIGN KEY (recipe_level_id) REFERENCES recipe_levels(id)
);

-- Table: recipe_level_items
CREATE TABLE recipe_level_items (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    recipe_id VARCHAR(36) NOT NULL,
    recipe_level_id VARCHAR(36) NOT NULL,
    item_id VARCHAR(36) NOT NULL,
    object_type VARCHAR(255) DEFAULT 'ITEMS',
    quantity DOUBLE DEFAULT 0,
    item_value DOUBLE DEFAULT 0,

    FOREIGN KEY (recipe_id, recipe_level_id) REFERENCES recipe_details(recipe_id, recipe_level_id),
    FOREIGN KEY (item_id) REFERENCES items(id),

    PRIMARY KEY (id)
);

-- Table: tradings
CREATE TABLE tradings (
    id VARCHAR(36) PRIMARY KEY DEFAULT (UUID()),
    code_name VARCHAR(100) NOT NULL UNIQUE COMMENT 'Mã định danh giao dịch (VD: TRADE_GOLD_TO_DIAMOND)',
    name VARCHAR(255) NOT NULL COMMENT 'Tên hiển thị giao dịch',
    trading_type VARCHAR(50) NOT NULL DEFAULT 'SPECIFIC_TO_SPECIFIC' COMMENT 'Phân loại chiều giao dịch: SPECIFIC_TO_SPECIFIC, SPECIFIC_TO_GENERAL, GENERAL_TO_SPECIFIC, GENERAL_TO_GENERAL',
    description TEXT NULL COMMENT 'Mô tả chi tiết giao dịch',
    min_level INT DEFAULT 0 COMMENT 'Yêu cầu level tối thiểu để thực hiện',
    max_level INT DEFAULT 99999 COMMENT 'Giới hạn level tối đa',
    is_active BOOLEAN DEFAULT TRUE COMMENT 'Trạng thái hoạt động',
    is_deleted BOOLEAN DEFAULT FALSE COMMENT 'Cờ xóa mềm',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_code_name (code_name),
    INDEX idx_status (is_active, is_deleted)
);

-- Table: trading_materials_required
CREATE TABLE trading_materials_required (
    id VARCHAR(36) PRIMARY KEY DEFAULT (UUID()),
    trading_id VARCHAR(36) NOT NULL COMMENT 'ID của giao dịch (liên kết bảng tradings)',
    object_type VARCHAR(50) NOT NULL COMMENT 'Loại đối tượng (VD: ITEM, MATERIAL, CURRENCY)',
    object_id VARCHAR(100) NOT NULL COMMENT 'Mã ID của vật liệu trong kho',
    selection_type VARCHAR(20) NOT NULL DEFAULT 'SPECIFIC' COMMENT 'SPECIFIC: Dùng ID cụ thể; GENERAL: Dùng chung theo object_type',
    object_value DOUBLE DEFAULT 1 COMMENT 'Giá trị quy đổi hoặc trọng số của vật liệu',
    required_quantity DOUBLE NOT NULL COMMENT 'Số lượng vật liệu cần tiêu thụ',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
--     PRIMARY KEY (id, trading_id),
    FOREIGN KEY (trading_id) REFERENCES tradings(id) ON DELETE CASCADE,
    INDEX idx_trading_id (trading_id)
);

-- Table: trading_materials_produced
CREATE TABLE trading_materials_produced (
    id VARCHAR(36) PRIMARY KEY DEFAULT (UUID()),
    trading_id VARCHAR(36) NOT NULL COMMENT 'ID của giao dịch (liên kết bảng tradings)',
    object_type VARCHAR(50) NOT NULL COMMENT 'Loại đối tượng nhận được (VD: ITEM, EQUIP, CURRENCY)',
    object_id VARCHAR(100) NOT NULL COMMENT 'Mã ID của vật liệu thành phẩm',
    selection_type VARCHAR(20) NOT NULL DEFAULT 'SPECIFIC' COMMENT 'SPECIFIC: Dùng ID cụ thể; GENERAL: Dùng chung theo object_type',
    object_value DOUBLE DEFAULT 1 COMMENT 'Giá trị quy đổi của thành phẩm',
    produced_quantity DOUBLE NOT NULL COMMENT 'Số lượng vật liệu nhận được',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    
--     PRIMARY KEY (id, trading_id),
    FOREIGN KEY (trading_id) REFERENCES tradings(id) ON DELETE CASCADE,
    INDEX idx_trading_id (trading_id)
);

-- Table: feature_recipe
CREATE TABLE feature_recipe(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	feature_id VARCHAR(36),
    recipe_id VARCHAR(36),
    
    PRIMARY KEY (id),
    FOREIGN KEY (feature_id) REFERENCES features(id) ON DELETE CASCADE,
    FOREIGN KEY (recipe_id) REFERENCES recipes(id) ON DELETE CASCADE
);

-- Table: effects
CREATE TABLE effects (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    effect_type VARCHAR(100) NOT NULL COMMENT 'Nhóm hành vi hiệu ứng, ví dụ COMBAT hoặc DAMAGE_OVER_TIME',
    duration INT NOT NULL DEFAULT 0, -- số lượt hiệu lực
    description text,

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: effect_property
CREATE TABLE effect_property(
    property_id VARCHAR(36) PRIMARY KEY,
    property_code VARCHAR(50) NOT NULL UNIQUE COMMENT 'Mã property viết tắt, dùng trong code, ví dụ: ATTACK, DEFENSE',
    property_name VARCHAR(100) NOT NULL COMMENT 'Tên property dễ đọc, ví dụ: Attack, Defense',
    property_type VARCHAR(50) NOT NULL DEFAULT 'CARD_STATS',
    description TEXT NULL COMMENT 'Mô tả chi tiết về property',

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: effect_action
CREATE TABLE effect_action(
    action_id VARCHAR(36) PRIMARY KEY,
    action_code VARCHAR(50) NOT NULL UNIQUE COMMENT 'Mã action viết tắt, ví dụ: INCREASE, DECREASE',
    action_name VARCHAR(100) NOT NULL COMMENT 'Tên action dễ đọc, ví dụ: Increase, Decrease',
    description TEXT NULL COMMENT 'Mô tả chi tiết về action',

	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE
);

-- Table: effect_property_action
CREATE TABLE effect_property_action (
    id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
    effect_id VARCHAR(36) NOT NULL,
    property_id VARCHAR(36) NOT NULL,
    action_id VARCHAR(36) NOT NULL,
    value_type VARCHAR(20) NOT NULL DEFAULT 'FLAT', -- 'Percentage' hoặc 'FLAT'
    value INT NOT NULL DEFAULT 0,                    -- giá trị phần trăm hoặc số tuyệt đối
    scaling_factor DECIMAL(8,4) NOT NULL DEFAULT 1.0000,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
	PRIMARY KEY (id),
    FOREIGN KEY (effect_id) REFERENCES effects(id) ON DELETE CASCADE,
    FOREIGN KEY (property_id) REFERENCES effect_property(property_id) ON DELETE CASCADE,
    FOREIGN KEY (action_id) REFERENCES effect_action(action_id) ON DELETE CASCADE,
    UNIQUE KEY uq_effect_property_action (effect_id, property_id, action_id)
);

-- Table: skill_effect
CREATE TABLE skill_effect(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	skill_id VARCHAR(36),
    effect_id VARCHAR(36),
	min_value DECIMAL(10,2) DEFAULT 0,  -- giá trị tối thiểu của hiệu ứng
	max_value DECIMAL(10,2) DEFAULT 0,  -- giá trị tối đa của hiệu ứng
	trigger_phase VARCHAR(50) NOT NULL,     -- thời điểm kích hoạt hiệu ứng: start, main, end
	trigger_condition VARCHAR(255) DEFAULT NULL, -- điều kiện đặc biệt (vd: "on_hit", "on_attack", "on_turn_end", "on_turn_start", "on_death", "on_ally_heal", ...)
    is_stackable BOOLEAN DEFAULT FALSE,
    is_removable BOOLEAN DEFAULT FALSE,
    target_id VARCHAR(50) NOT NULL,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (skill_id) REFERENCES skills(id) ON DELETE CASCADE,
    FOREIGN KEY (effect_id) REFERENCES effects(id) ON DELETE CASCADE,
    FOREIGN KEY (target_id) REFERENCES targets(id) ON DELETE CASCADE
);

-- Table: skill_patterns
CREATE TABLE skill_patterns (
    skill_id VARCHAR(36) NOT NULL,
    pattern_id VARCHAR(36) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (skill_id),
    FOREIGN KEY (skill_id) REFERENCES skills(id) ON DELETE CASCADE,
    FOREIGN KEY (pattern_id) REFERENCES patterns(id) ON DELETE CASCADE
);

-- Table: card_dark_world_effect
CREATE TABLE card_dark_world_effect(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_dark_world_id VARCHAR(36),
    effect_id VARCHAR(36),
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (card_dark_world_id) REFERENCES card_dark_worlds(id) ON DELETE CASCADE,
    FOREIGN KEY (effect_id) REFERENCES effects(id) ON DELETE CASCADE
);

-- Table: card_light_world_effect
CREATE TABLE card_light_world_effect(
	id VARCHAR(36) DEFAULT (REPLACE(UUID(), '-', '')) NOT NULL,
	card_light_world_id VARCHAR(36),
    effect_id VARCHAR(36),
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted BOOLEAN DEFAULT FALSE,
    is_active BOOLEAN DEFAULT TRUE,
    PRIMARY KEY (id),
    FOREIGN KEY (card_light_world_id) REFERENCES card_light_worlds(id) ON DELETE CASCADE,
    FOREIGN KEY (effect_id) REFERENCES effects(id) ON DELETE CASCADE
);

-- Table: shop_packages
CREATE TABLE `shop_packages` (
    `package_id` VARCHAR(64) NOT NULL,
    `package_name` VARCHAR(255) NOT NULL,
    `category` VARCHAR(255) NOT NULL DEFAULT 'GENERAL', -- Phân loại tab: 'COIN', 'GEM', 'STARTER', 'EVENT'
    `price_usd` DECIMAL(10,2) NOT NULL,              -- Giá bán thực tế
    `original_price_usd` DECIMAL(10,2) NULL,          -- Giá gốc chưa giảm (để gạch ngang trên UI)
    `discount_percent` INT UNSIGNED NOT NULL DEFAULT 0, -- % Giảm giá (0 nếu không giảm)
    `reward_currency_id` VARCHAR(36) NOT NULL,
    `reward_amount` BIGINT UNSIGNED NOT NULL,
    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (`package_id`),
    FOREIGN KEY (`reward_currency_id`) REFERENCES `currencies`(`id`) ON DELETE CASCADE
);

-- Table: payment_transactions
CREATE TABLE `payment_transactions` (
    `transaction_id` VARCHAR(128) NOT NULL COMMENT 'Mã đơn hàng nội bộ (Order ID)',
    `provider_tx_id` VARCHAR(128) NULL COMMENT 'Mã giao dịch từ VNPAY/MoMo/Google/Apple',
    `player_id` VARCHAR(36) NOT NULL,
    `package_id` VARCHAR(64) NOT NULL,
    
    -- Giá trị nạp & Giá gói
    `package_price_usd` DECIMAL(10,2) NOT NULL COMMENT 'Giá niêm yết gốc (USD) của gói tại thời điểm mua',
    `charged_amount` DECIMAL(18,2) NOT NULL COMMENT 'Số tiền thực tế user trả (VD: 25000.00)',
    `charged_currency` VARCHAR(10) NOT NULL DEFAULT 'VND' COMMENT 'Loại tiền thực tế trả (VND, USD, JPY)',
    `exchange_rate` DECIMAL(12,6) NOT NULL DEFAULT 1.000000 COMMENT 'Tỷ giá quy đổi ra USD',
    
    -- Vật phẩm thưởng
    `currency_type` VARCHAR(36) NOT NULL COMMENT 'Loại tiền game nhận được (GEM, COIN)',
    `currency_amount_granted` BIGINT UNSIGNED NOT NULL COMMENT 'Số lượng tiền game nhận được',
    
    -- Trạng thái & NCC
    `status` ENUM('PENDING', 'SUCCESS', 'FAILED', 'EXPIRED') NOT NULL DEFAULT 'PENDING',
    `provider` VARCHAR(36) NOT NULL COMMENT 'GOOGLE_PLAY, APP_STORE, VNPAY, MOMO',
    `payment_method` VARCHAR(36) NULL COMMENT 'QR, ATM, CREDIT_CARD, WALLET',
    
    -- Thời gian
    `created_at` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `completed_at` DATETIME NULL,
    
    PRIMARY KEY (`transaction_id`),
    INDEX `idx_player_status` (`player_id`, `status`),
    INDEX `idx_provider_tx` (`provider_tx_id`)
);

-- Table: game_config
CREATE TABLE game_config (
	id INT AUTO_INCREMENT PRIMARY KEY,
    object_type VARCHAR(50) NOT NULL,
    object_column VARCHAR(50) NOT NULL,
    min_value VARCHAR(255) DEFAULT 0,
    max_value VARCHAR(255) DEFAULT 0,
    description VARCHAR(255) DEFAULT NULL
);

-- Table: game_growth_config
CREATE TABLE game_growth_config (
    id INT AUTO_INCREMENT PRIMARY KEY,
    object_type VARCHAR(50) NOT NULL,              -- Ví dụ: 'HERO_LEVEL', 'WEAPON_STAR'
    growth_type ENUM('LEVEL', 'STAR') NOT NULL,     -- Phân biệt Level hay Star
    
    min_level INT DEFAULT 0 DEFAULT 1,               -- Level/Star bắt đầu áp dụng
    max_level INT DEFAULT 0,                          -- Level/Star kết thúc áp dụng (vd: 100000)
    
    formula_type VARCHAR(36) NOT NULL DEFAULT 'POWER', -- Loại công thức: 'POWER', 'EXPONENTIAL', 'LINEAR'
    
    -- Các tham số tác động cho công thức:
    -- EXP = base_exp + (level ^ power_factor) * multiplier + (level * linear_factor)
    base_exp BIGINT DEFAULT 0,             -- Hằng số EXP nền
    base_multiplier DOUBLE NOT NULL DEFAULT 1.0,     -- Hệ số nhân chính
    power_factor DOUBLE NOT NULL DEFAULT 1.0,        -- Số mũ
    linear_factor DOUBLE NOT NULL DEFAULT 0.0,       -- Hệ số tuyến tính
    step_size INT DEFAULT 0 DEFAULT 1,
    
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    INDEX idx_config_lookup (id, growth_type, min_level, max_level)
);

-- Additional indexes
-- Index: idx_card_heroes_status
CREATE INDEX idx_card_heroes_status 
ON card_heroes (id, is_active, is_deleted);

-- Index: idx_card_soldiers_status
CREATE INDEX idx_card_soldiers_status 
ON card_soldiers (id, is_active, is_deleted);

-- Index: idx_books_status
CREATE INDEX idx_books_status 
ON books (id, is_active, is_deleted);

-- Index: idx_card_captains_status
CREATE INDEX idx_card_captains_status 
ON card_captains (id, is_active, is_deleted);

-- Index: idx_card_colonels_status
CREATE INDEX idx_card_colonels_status 
ON card_colonels (id, is_active, is_deleted);

-- Index: idx_card_generals_status
CREATE INDEX idx_card_generals_status 
ON card_generals (id, is_active, is_deleted);

-- Index: idx_card_admirals_status
CREATE INDEX idx_card_admirals_status 
ON card_admirals (id, is_active, is_deleted);

-- Index: idx_card_monsters_status
CREATE INDEX idx_card_monsters_status 
ON card_monsters (id, is_active, is_deleted);

-- Index: idx_pets_status
CREATE INDEX idx_pets_status 
ON pets (id, is_active, is_deleted);

-- Index: idx_card_militaries_status
CREATE INDEX idx_card_militaries_status 
ON card_militaries (id, is_active, is_deleted);

-- Index: idx_card_spells_status
CREATE INDEX idx_card_spells_status 
ON card_spells (id, is_active, is_deleted);

-- Index: idx_shops_filter_order
CREATE INDEX idx_shops_filter_order 
ON shops (is_deleted, is_active, shop_type, created_at DESC);

-- Index: idx_shops_lookup
CREATE INDEX idx_shops_lookup 
ON shops (is_deleted, is_active, shop_code_name, shop_type, created_at DESC);

-- Index: idx_shop_details_composite
CREATE INDEX idx_shop_details_composite 
ON shop_details (shop_id, object_type, sequence, is_deleted, is_active);

-- Index: idx_user_purchase_reset
CREATE INDEX idx_user_purchase_reset 
ON user_shop_purchase (user_id, shop_id, object_id, reset_key);

-- Index: idx_features_feature_name
CREATE INDEX idx_features_feature_name
ON features(feature_name);

-- Index: idx_user_card_heroes_user_team
CREATE INDEX idx_user_card_heroes_user_team 
ON user_card_heroes (user_id, team_id, card_hero_id);

-- Index: idx_user_card_soldiers_user_team
CREATE INDEX idx_user_card_soldiers_user_team 
ON user_card_soldiers (user_id, team_id, card_soldier_id);

-- Index: idx_user_books_user_team
CREATE INDEX idx_user_books_user_team 
ON user_books (user_id, team_id, book_id);

-- Index: idx_user_card_monsters_user_team
CREATE INDEX idx_user_card_monsters_user_team 
ON user_card_monsters (user_id, team_id, card_monster_id);

-- Index: idx_user_card_captains_user_team
CREATE INDEX idx_user_card_captains_user_team 
ON user_card_captains (user_id, team_id, card_captain_id);

-- Index: idx_user_card_colonels_user_team
CREATE INDEX idx_user_card_colonels_user_team 
ON user_card_colonels (user_id, team_id, card_colonel_id);

-- Index: idx_user_card_generals_user_team
CREATE INDEX idx_user_card_generals_user_team 
ON user_card_generals (user_id, team_id, card_general_id);

-- Index: idx_user_card_admirals_user_team
CREATE INDEX idx_user_card_admirals_user_team 
ON user_card_admirals (user_id, team_id, card_admiral_id);

-- Index: idx_user_pets_user_team
CREATE INDEX idx_user_pets_user_team 
ON user_pets (user_id, team_id, pet_id);

-- Index: idx_user_card_militaries_user_team
CREATE INDEX idx_user_card_militaries_user_team 
ON user_card_militaries (user_id, team_id, card_military_id);

-- Index: idx_user_card_spells_user_team
CREATE INDEX idx_user_card_spells_user_team 
ON user_card_spells (user_id, team_id, card_spell_id);

-- Index: idx_item_chest_configs_lookup
CREATE INDEX idx_item_chest_configs_lookup 
ON item_chest_configs (item_id, is_active, is_deleted, sequence_index);

-- Index: idx_user_items_active_lookup
CREATE INDEX idx_user_items_active_lookup 
ON user_items (user_id, is_deleted, is_active);

-- Index: idx_ugic_user_type_rare_obj
CREATE INDEX idx_ugic_user_type_rare_obj
ON user_game_item_catalog (user_id, object_type, rare, object_id);

-- Index: idx_ugic_user_obj
CREATE INDEX idx_ugic_user_obj
ON user_game_item_catalog (user_id, object_type, object_id);

-- Index: idx_card_heroes_sid_cid
CREATE INDEX idx_card_heroes_sid_cid ON card_heroes_skills(skill_id, card_hero_id);

-- Index: idx_card_captains_sid_cid
CREATE INDEX idx_card_captains_sid_cid ON card_captains_skills(skill_id, card_captain_id);

-- Index: idx_card_colonels_sid_cid
CREATE INDEX idx_card_colonels_sid_cid ON card_colonels_skills(skill_id, card_colonel_id);

-- Index: idx_card_generals_sid_cid
CREATE INDEX idx_card_generals_sid_cid ON card_generals_skills(skill_id, card_general_id);

-- Index: idx_card_admirals_sid_cid
CREATE INDEX idx_card_admirals_sid_cid ON card_admirals_skills(skill_id, card_admiral_id);

-- Index: idx_card_monsters_sid_cid
CREATE INDEX idx_card_monsters_sid_cid ON card_monsters_skills(skill_id, card_monster_id);

-- Index: idx_card_militaries_sid_cid
CREATE INDEX idx_card_militaries_sid_cid ON card_militaries_skills(skill_id, card_military_id);

-- Index: idx_card_spells_sid_cid
CREATE INDEX idx_card_spells_sid_cid ON card_spells_skills(skill_id, card_spell_id);

-- Index: idx_card_soldiers_sid_cid
CREATE INDEX idx_card_soldiers_sid_cid ON card_soldiers_skills(skill_id, card_soldier_id);
