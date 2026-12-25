-- Trigger: trg_emblems_before_insert

DROP TRIGGER IF EXISTS `trg_emblems_before_insert`;

CREATE TRIGGER trg_emblems_before_insert
BEFORE INSERT ON emblems
FOR EACH ROW
BEGIN
    -- Kiểm tra nếu người dùng không nhập code_name (để NULL hoặc chuỗi rỗng)
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_heroes_before_insert

DROP TRIGGER IF EXISTS `trg_card_heroes_before_insert`;

CREATE TRIGGER trg_card_heroes_before_insert
BEFORE INSERT ON card_heroes
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_soldiers_before_insert

DROP TRIGGER IF EXISTS `trg_card_soldiers_before_insert`;

CREATE TRIGGER trg_card_soldiers_before_insert
BEFORE INSERT ON card_soldiers
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_books_before_insert

DROP TRIGGER IF EXISTS `trg_books_before_insert`;

CREATE TRIGGER trg_books_before_insert
BEFORE INSERT ON books
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_captains_before_insert

DROP TRIGGER IF EXISTS `trg_card_captains_before_insert`;

CREATE TRIGGER trg_card_captains_before_insert
BEFORE INSERT ON card_captains
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_colonels_before_insert

DROP TRIGGER IF EXISTS `trg_card_colonels_before_insert`;

CREATE TRIGGER trg_card_colonels_before_insert
BEFORE INSERT ON card_colonels
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_generals_before_insert

DROP TRIGGER IF EXISTS `trg_card_generals_before_insert`;

CREATE TRIGGER trg_card_generals_before_insert
BEFORE INSERT ON card_generals
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_admirals_before_insert

DROP TRIGGER IF EXISTS `trg_card_admirals_before_insert`;

CREATE TRIGGER trg_card_admirals_before_insert
BEFORE INSERT ON card_admirals
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_collaboration_equipments_before_insert

DROP TRIGGER IF EXISTS `trg_collaboration_equipments_before_insert`;

CREATE TRIGGER trg_collaboration_equipments_before_insert
BEFORE INSERT ON collaboration_equipments
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_monsters_before_insert

DROP TRIGGER IF EXISTS `trg_card_monsters_before_insert`;

CREATE TRIGGER trg_card_monsters_before_insert
BEFORE INSERT ON card_monsters
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_currencies_before_insert

DROP TRIGGER IF EXISTS `trg_currencies_before_insert`;

CREATE TRIGGER trg_currencies_before_insert
BEFORE INSERT ON currencies
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_equipments_before_insert

DROP TRIGGER IF EXISTS `trg_equipments_before_insert`;

CREATE TRIGGER trg_equipments_before_insert
BEFORE INSERT ON equipments
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_items_before_insert

DROP TRIGGER IF EXISTS `trg_items_before_insert`;

CREATE TRIGGER trg_items_before_insert
BEFORE INSERT ON items
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_achievements_before_insert

DROP TRIGGER IF EXISTS `trg_achievements_before_insert`;

CREATE TRIGGER trg_achievements_before_insert
BEFORE INSERT ON achievements
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_medals_before_insert

DROP TRIGGER IF EXISTS `trg_medals_before_insert`;

CREATE TRIGGER trg_medals_before_insert
BEFORE INSERT ON medals
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_pets_before_insert

DROP TRIGGER IF EXISTS `trg_pets_before_insert`;

CREATE TRIGGER trg_pets_before_insert
BEFORE INSERT ON pets
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_skills_before_insert

DROP TRIGGER IF EXISTS `trg_skills_before_insert`;

CREATE TRIGGER trg_skills_before_insert
BEFORE INSERT ON skills
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_symbols_before_insert

DROP TRIGGER IF EXISTS `trg_symbols_before_insert`;

CREATE TRIGGER trg_symbols_before_insert
BEFORE INSERT ON symbols
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_titles_before_insert

DROP TRIGGER IF EXISTS `trg_titles_before_insert`;

CREATE TRIGGER trg_titles_before_insert
BEFORE INSERT ON titles
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_borders_before_insert

DROP TRIGGER IF EXISTS `trg_borders_before_insert`;

CREATE TRIGGER trg_borders_before_insert
BEFORE INSERT ON borders
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_avatars_before_insert

DROP TRIGGER IF EXISTS `trg_avatars_before_insert`;

CREATE TRIGGER trg_avatars_before_insert
BEFORE INSERT ON avatars
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_collaborations_before_insert

DROP TRIGGER IF EXISTS `trg_collaborations_before_insert`;

CREATE TRIGGER trg_collaborations_before_insert
BEFORE INSERT ON collaborations
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_militaries_before_insert

DROP TRIGGER IF EXISTS `trg_card_militaries_before_insert`;

CREATE TRIGGER trg_card_militaries_before_insert
BEFORE INSERT ON card_militaries
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_spells_before_insert

DROP TRIGGER IF EXISTS `trg_card_spells_before_insert`;

CREATE TRIGGER trg_card_spells_before_insert
BEFORE INSERT ON card_spells
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_relics_before_insert

DROP TRIGGER IF EXISTS `trg_relics_before_insert`;

CREATE TRIGGER trg_relics_before_insert
BEFORE INSERT ON relics
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_magic_formation_circles_before_insert

DROP TRIGGER IF EXISTS `trg_magic_formation_circles_before_insert`;

CREATE TRIGGER trg_magic_formation_circles_before_insert
BEFORE INSERT ON magic_formation_circles
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_talismans_before_insert

DROP TRIGGER IF EXISTS `trg_talismans_before_insert`;

CREATE TRIGGER trg_talismans_before_insert
BEFORE INSERT ON talismans
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_puppets_before_insert

DROP TRIGGER IF EXISTS `trg_puppets_before_insert`;

CREATE TRIGGER trg_puppets_before_insert
BEFORE INSERT ON puppets
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_alchemies_before_insert

DROP TRIGGER IF EXISTS `trg_alchemies_before_insert`;

CREATE TRIGGER trg_alchemies_before_insert
BEFORE INSERT ON alchemies
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_forges_before_insert

DROP TRIGGER IF EXISTS `trg_forges_before_insert`;

CREATE TRIGGER trg_forges_before_insert
BEFORE INSERT ON forges
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_lives_before_insert

DROP TRIGGER IF EXISTS `trg_card_lives_before_insert`;

CREATE TRIGGER trg_card_lives_before_insert
BEFORE INSERT ON card_lives
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_artworks_before_insert

DROP TRIGGER IF EXISTS `trg_artworks_before_insert`;

CREATE TRIGGER trg_artworks_before_insert
BEFORE INSERT ON artworks
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_dark_worlds_before_insert

DROP TRIGGER IF EXISTS `trg_card_dark_worlds_before_insert`;

CREATE TRIGGER trg_card_dark_worlds_before_insert
BEFORE INSERT ON card_dark_worlds
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_dark_creatures_before_insert

DROP TRIGGER IF EXISTS `trg_card_dark_creatures_before_insert`;

CREATE TRIGGER trg_card_dark_creatures_before_insert
BEFORE INSERT ON card_dark_creatures
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_light_worlds_before_insert

DROP TRIGGER IF EXISTS `trg_card_light_worlds_before_insert`;

CREATE TRIGGER trg_card_light_worlds_before_insert
BEFORE INSERT ON card_light_worlds
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_tactics_before_insert

DROP TRIGGER IF EXISTS `trg_card_tactics_before_insert`;

CREATE TRIGGER trg_card_tactics_before_insert
BEFORE INSERT ON card_tactics
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_contracts_before_insert

DROP TRIGGER IF EXISTS `trg_card_contracts_before_insert`;

CREATE TRIGGER trg_card_contracts_before_insert
BEFORE INSERT ON card_contracts
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_card_penalties_before_insert

DROP TRIGGER IF EXISTS `trg_card_penalties_before_insert`;

CREATE TRIGGER trg_card_penalties_before_insert
BEFORE INSERT ON card_penalties
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_spirit_beasts_before_insert

DROP TRIGGER IF EXISTS `trg_spirit_beasts_before_insert`;

CREATE TRIGGER trg_spirit_beasts_before_insert
BEFORE INSERT ON spirit_beasts
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_spirit_cards_before_insert

DROP TRIGGER IF EXISTS `trg_spirit_cards_before_insert`;

CREATE TRIGGER trg_spirit_cards_before_insert
BEFORE INSERT ON spirit_cards
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_architectures_before_insert

DROP TRIGGER IF EXISTS `trg_architectures_before_insert`;

CREATE TRIGGER trg_architectures_before_insert
BEFORE INSERT ON architectures
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_technologies_before_insert

DROP TRIGGER IF EXISTS `trg_technologies_before_insert`;

CREATE TRIGGER trg_technologies_before_insert
BEFORE INSERT ON technologies
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_vehicles_before_insert

DROP TRIGGER IF EXISTS `trg_vehicles_before_insert`;

CREATE TRIGGER trg_vehicles_before_insert
BEFORE INSERT ON vehicles
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_artifacts_before_insert

DROP TRIGGER IF EXISTS `trg_artifacts_before_insert`;

CREATE TRIGGER trg_artifacts_before_insert
BEFORE INSERT ON artifacts
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_cores_before_insert

DROP TRIGGER IF EXISTS `trg_cores_before_insert`;

CREATE TRIGGER trg_cores_before_insert
BEFORE INSERT ON cores
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_weapons_before_insert

DROP TRIGGER IF EXISTS `trg_weapons_before_insert`;

CREATE TRIGGER trg_weapons_before_insert
BEFORE INSERT ON weapons
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_robots_before_insert

DROP TRIGGER IF EXISTS `trg_robots_before_insert`;

CREATE TRIGGER trg_robots_before_insert
BEFORE INSERT ON robots
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_badges_before_insert

DROP TRIGGER IF EXISTS `trg_badges_before_insert`;

CREATE TRIGGER trg_badges_before_insert
BEFORE INSERT ON badges
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_mecha_beasts_before_insert

DROP TRIGGER IF EXISTS `trg_mecha_beasts_before_insert`;

CREATE TRIGGER trg_mecha_beasts_before_insert
BEFORE INSERT ON mecha_beasts
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_runes_before_insert

DROP TRIGGER IF EXISTS `trg_runes_before_insert`;

CREATE TRIGGER trg_runes_before_insert
BEFORE INSERT ON runes
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_furnitures_before_insert

DROP TRIGGER IF EXISTS `trg_furnitures_before_insert`;

CREATE TRIGGER trg_furnitures_before_insert
BEFORE INSERT ON furnitures
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_foods_before_insert

DROP TRIGGER IF EXISTS `trg_foods_before_insert`;

CREATE TRIGGER trg_foods_before_insert
BEFORE INSERT ON foods
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_beverages_before_insert

DROP TRIGGER IF EXISTS `trg_beverages_before_insert`;

CREATE TRIGGER trg_beverages_before_insert
BEFORE INSERT ON beverages
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_buildings_before_insert

DROP TRIGGER IF EXISTS `trg_buildings_before_insert`;

CREATE TRIGGER trg_buildings_before_insert
BEFORE INSERT ON buildings
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_plants_before_insert

DROP TRIGGER IF EXISTS `trg_plants_before_insert`;

CREATE TRIGGER trg_plants_before_insert
BEFORE INSERT ON plants
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_fashions_before_insert

DROP TRIGGER IF EXISTS `trg_fashions_before_insert`;

CREATE TRIGGER trg_fashions_before_insert
BEFORE INSERT ON fashions
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_emojis_before_insert

DROP TRIGGER IF EXISTS `trg_emojis_before_insert`;

CREATE TRIGGER trg_emojis_before_insert
BEFORE INSERT ON emojis
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_outfits_before_insert

DROP TRIGGER IF EXISTS `trg_outfits_before_insert`;

CREATE TRIGGER trg_outfits_before_insert
BEFORE INSERT ON outfits
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_features_before_insert

DROP TRIGGER IF EXISTS `trg_features_before_insert`;

CREATE TRIGGER trg_features_before_insert
BEFORE INSERT ON features
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.feature_name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_shops_before_insert

DROP TRIGGER IF EXISTS `trg_shops_before_insert`;

CREATE TRIGGER trg_shops_before_insert
BEFORE INSERT ON shops
FOR EACH ROW
BEGIN
    IF NEW.shop_code_name IS NULL OR TRIM(NEW.shop_code_name) = '' THEN
        SET NEW.shop_code_name = LOWER(REPLACE(NEW.shop_name, ' ', '_'));
    END IF;
END;

-- Trigger: trg_recipes_before_insert

DROP TRIGGER IF EXISTS `trg_recipes_before_insert`;

CREATE TRIGGER trg_recipes_before_insert
BEFORE INSERT ON recipes
FOR EACH ROW
BEGIN
    IF NEW.code_name IS NULL OR TRIM(NEW.code_name) = '' THEN
        SET NEW.code_name = LOWER(REPLACE(NEW.name, ' ', '_'));
    END IF;
END;