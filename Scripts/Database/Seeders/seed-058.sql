-- ===================================================================================================================================================================================================

-- =====================================================
-- Randombox 1
-- =====================================================
set @name = "Achievement Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'achievements', 
    'ACHIEVEMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 2
-- =====================================================
set @name = "Alchemy Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'alchemies', 
    'ALCHEMIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 3
-- =====================================================
set @name = "Architecture Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'architectures', 
    'ARCHITECTURES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 4
-- =====================================================
set @name = "Artifact Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artifacts', 
    'ARTIFACTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 5
-- =====================================================
set @name = "Artwork Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artworks', 
    'ARTWORKS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 6
-- =====================================================
set @name = "Avatar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'avatars', 
    'AVATARS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 7
-- =====================================================
set @name = "Badge Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'badges', 
    'BADGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 8
-- =====================================================
set @name = "Beverage Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'beverages', 
    'BEVERAGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 9
-- =====================================================
set @name = "Book Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 10
-- =====================================================
set @name = "Border Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'borders', 
    'BORDERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 11
-- =====================================================
set @name = "Building Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'buildings', 
    'BUILDINGS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 12
-- =====================================================
set @name = "Card Admiral Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 13
-- =====================================================
set @name = "Card Captain Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 14
-- =====================================================
set @name = "Card Colonel Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 15
-- =====================================================
set @name = "Card General Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 16
-- =====================================================
set @name = "Card Hero Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 17
-- =====================================================
set @name = "Card Life Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_lives', 
    'CARD_LIVES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 18
-- =====================================================
set @name = "Card Military Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 19
-- =====================================================
set @name = "Card Monster Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 20
-- =====================================================
set @name = "Card Soldier Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 21
-- =====================================================
set @name = "Card Spell Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_spells', 
    'CARD_SPELLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 22
-- =====================================================
set @name = "Collaboration Equipment Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaboration_equipments', 
    'COLLABORATION_EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 23
-- =====================================================
set @name = "Collaboration Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaborations', 
    'COLLABORATIONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 24
-- =====================================================
set @name = "Core Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'cores', 
    'CORES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 25
-- =====================================================
set @name = "Emoji Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'emojis', 
    'EMOJIS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 26
-- =====================================================
set @name = "Equipment Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 27
-- =====================================================
set @name = "Fashion Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'fashions', 
    'FASHIONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 28
-- =====================================================
set @name = "Food Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'foods', 
    'FOODS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 29
-- =====================================================
set @name = "Forge Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'forges', 
    'FORGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 30
-- =====================================================
set @name = "Furniture Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'furnitures', 
    'FURNITURES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 31
-- =====================================================
set @name = "Magic Formation Circle Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'magic_formation_circles', 
    'MAGIC_FORMATION_CIRCLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 32
-- =====================================================
set @name = "Mecha Beast Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'mecha_beasts', 
    'MECHA_BEASTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 33
-- =====================================================
set @name = "Medal Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'medals', 
    'MEDALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 34
-- =====================================================
set @name = "Pet Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'pets', 
    'PETS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 35
-- =====================================================
set @name = "Plant Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'plants', 
    'PLANTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 36
-- =====================================================
set @name = "Puppet Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'puppets', 
    'PUPPETS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 37
-- =====================================================
set @name = "Relic Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'relics', 
    'RELICS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 38
-- =====================================================
set @name = "Robot Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'robots', 
    'ROBOTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 39
-- =====================================================
set @name = "Rune Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'runes', 
    'RUNES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 40
-- =====================================================
set @name = "Skill Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 41
-- =====================================================
set @name = "Spirit Beast Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_beasts', 
    'SPIRIT_BEASTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 42
-- =====================================================
set @name = "Spirit Card Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_cards', 
    'SPIRIT_CARDS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 43
-- =====================================================
set @name = "Symbol Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'symbols', 
    'SYMBOLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 44
-- =====================================================
set @name = "Talisman Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'talismans', 
    'TALISMANS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 45
-- =====================================================
set @name = "Technology Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'technologies', 
    'TECHNOLOGIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 46
-- =====================================================
set @name = "Title Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'titles', 
    'TITLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 47
-- =====================================================
set @name = "Vehicle Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'vehicles', 
    'VEHICLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 48
-- =====================================================
set @name = "Weapon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'weapons', 
    'WEAPONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 49
-- =====================================================
set @name = "Outfit Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'outfits', 
    'OUTFITS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Randombox 50
-- =====================================================
set @name = "Item Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Selectbox 1
-- =====================================================
set @name = "Achievement Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'achievements', 
    'ACHIEVEMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 2
-- =====================================================
set @name = "Alchemy Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'alchemies', 
    'ALCHEMIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 3
-- =====================================================
set @name = "Architecture Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'architectures', 
    'ARCHITECTURES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 4
-- =====================================================
set @name = "Artifact Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artifacts', 
    'ARTIFACTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 5
-- =====================================================
set @name = "Artwork Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artworks', 
    'ARTWORKS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 6
-- =====================================================
set @name = "Avatar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'avatars', 
    'AVATARS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 7
-- =====================================================
set @name = "Badge Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'badges', 
    'BADGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 8
-- =====================================================
set @name = "Beverage Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'beverages', 
    'BEVERAGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 9
-- =====================================================
set @name = "Book Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 10
-- =====================================================
set @name = "Border Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'borders', 
    'BORDERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 11
-- =====================================================
set @name = "Building Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'buildings', 
    'BUILDINGS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 12
-- =====================================================
set @name = "Card Admiral Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 13
-- =====================================================
set @name = "Card Captain Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 14
-- =====================================================
set @name = "Card Colonel Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 15
-- =====================================================
set @name = "Card General Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 16
-- =====================================================
set @name = "Card Hero Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 17
-- =====================================================
set @name = "Card Life Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_lives', 
    'CARD_LIVES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 18
-- =====================================================
set @name = "Card Military Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 19
-- =====================================================
set @name = "Card Monster Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 20
-- =====================================================
set @name = "Card Soldier Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 21
-- =====================================================
set @name = "Card Spell Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_spells', 
    'CARD_SPELLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 22
-- =====================================================
set @name = "Collaboration Equipment Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaboration_equipments', 
    'COLLABORATION_EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 23
-- =====================================================
set @name = "Collaboration Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaborations', 
    'COLLABORATIONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 24
-- =====================================================
set @name = "Core Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'cores', 
    'CORES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 25
-- =====================================================
set @name = "Emoji Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'emojis', 
    'EMOJIS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 26
-- =====================================================
set @name = "Equipment Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 27
-- =====================================================
set @name = "Fashion Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'fashions', 
    'FASHIONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 28
-- =====================================================
set @name = "Food Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'foods', 
    'FOODS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 29
-- =====================================================
set @name = "Forge Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'forges', 
    'FORGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 30
-- =====================================================
set @name = "Furniture Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'furnitures', 
    'FURNITURES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 31
-- =====================================================
set @name = "Magic Formation Circle Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'magic_formation_circles', 
    'MAGIC_FORMATION_CIRCLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 32
-- =====================================================
set @name = "Mecha Beast Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'mecha_beasts', 
    'MECHA_BEASTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 33
-- =====================================================
set @name = "Medal Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'medals', 
    'MEDALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 34
-- =====================================================
set @name = "Pet Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'pets', 
    'PETS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 35
-- =====================================================
set @name = "Plant Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'plants', 
    'PLANTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 36
-- =====================================================
set @name = "Puppet Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'puppets', 
    'PUPPETS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 37
-- =====================================================
set @name = "Relic Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'relics', 
    'RELICS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 38
-- =====================================================
set @name = "Robot Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'robots', 
    'ROBOTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 39
-- =====================================================
set @name = "Rune Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'runes', 
    'RUNES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 40
-- =====================================================
set @name = "Skill Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 41
-- =====================================================
set @name = "Spirit Beast Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_beasts', 
    'SPIRIT_BEASTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 42
-- =====================================================
set @name = "Spirit Card Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_cards', 
    'SPIRIT_CARDS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 43
-- =====================================================
set @name = "Symbol Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'symbols', 
    'SYMBOLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 44
-- =====================================================
set @name = "Talisman Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'talismans', 
    'TALISMANS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 45
-- =====================================================
set @name = "Technology Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'technologies', 
    'TECHNOLOGIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 46
-- =====================================================
set @name = "Title Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'titles', 
    'TITLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 47
-- =====================================================
set @name = "Vehicle Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'vehicles', 
    'VEHICLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 48
-- =====================================================
set @name = "Weapon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'weapons', 
    'WEAPONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 49
-- =====================================================
set @name = "Outfit Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'outfits', 
    'OUTFITS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Selectbox 50
-- =====================================================
set @name = "Item Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Guaranteedbox 1
-- =====================================================
set @name = "Achievement Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'achievements', 
    'ACHIEVEMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 2
-- =====================================================
set @name = "Alchemy Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'alchemies', 
    'ALCHEMIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 3
-- =====================================================
set @name = "Architecture Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'architectures', 
    'ARCHITECTURES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 4
-- =====================================================
set @name = "Artifact Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artifacts', 
    'ARTIFACTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 5
-- =====================================================
set @name = "Artwork Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artworks', 
    'ARTWORKS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 6
-- =====================================================
set @name = "Avatar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'avatars', 
    'AVATARS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 7
-- =====================================================
set @name = "Badge Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'badges', 
    'BADGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 8
-- =====================================================
set @name = "Beverage Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'beverages', 
    'BEVERAGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 9
-- =====================================================
set @name = "Book Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 10
-- =====================================================
set @name = "Border Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'borders', 
    'BORDERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 11
-- =====================================================
set @name = "Building Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'buildings', 
    'BUILDINGS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 12
-- =====================================================
set @name = "Card Admiral Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 13
-- =====================================================
set @name = "Card Captain Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 14
-- =====================================================
set @name = "Card Colonel Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 15
-- =====================================================
set @name = "Card General Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 16
-- =====================================================
set @name = "Card Hero Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 17
-- =====================================================
set @name = "Card Life Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_lives', 
    'CARD_LIVES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 18
-- =====================================================
set @name = "Card Military Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 19
-- =====================================================
set @name = "Card Monster Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 20
-- =====================================================
set @name = "Card Soldier Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 21
-- =====================================================
set @name = "Card Spell Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_spells', 
    'CARD_SPELLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 22
-- =====================================================
set @name = "Collaboration Equipment Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaboration_equipments', 
    'COLLABORATION_EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 23
-- =====================================================
set @name = "Collaboration Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaborations', 
    'COLLABORATIONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 24
-- =====================================================
set @name = "Core Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'cores', 
    'CORES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Guaranteedbox 25
-- =====================================================
set @name = "Emoji Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'emojis', 
    'EMOJIS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 26
-- =====================================================
set @name = "Equipment Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 27
-- =====================================================
set @name = "Fashion Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'fashions', 
    'FASHIONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 28
-- =====================================================
set @name = "Food Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'foods', 
    'FOODS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 29
-- =====================================================
set @name = "Forge Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'forges', 
    'FORGES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 30
-- =====================================================
set @name = "Furniture Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'furnitures', 
    'FURNITURES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 31
-- =====================================================
set @name = "Magic Formation Circle Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'magic_formation_circles', 
    'MAGIC_FORMATION_CIRCLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 32
-- =====================================================
set @name = "Mecha Beast Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'mecha_beasts', 
    'MECHA_BEASTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 33
-- =====================================================
set @name = "Medal Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'medals', 
    'MEDALS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 34
-- =====================================================
set @name = "Pet Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'pets', 
    'PETS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 35
-- =====================================================
set @name = "Plant Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'plants', 
    'PLANTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 36
-- =====================================================
set @name = "Puppet Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'puppets', 
    'PUPPETS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 37
-- =====================================================
set @name = "Relic Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'relics', 
    'RELICS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 38
-- =====================================================
set @name = "Robot Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'robots', 
    'ROBOTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 39
-- =====================================================
set @name = "Rune Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'runes', 
    'RUNES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 40
-- =====================================================
set @name = "Skill Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 41
-- =====================================================
set @name = "Spirit Beast Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_beasts', 
    'SPIRIT_BEASTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 42
-- =====================================================
set @name = "Spirit Card Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_cards', 
    'SPIRIT_CARDS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 43
-- =====================================================
set @name = "Symbol Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'symbols', 
    'SYMBOLS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 44
-- =====================================================
set @name = "Talisman Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'talismans', 
    'TALISMANS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 45
-- =====================================================
set @name = "Technology Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'technologies', 
    'TECHNOLOGIES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 46
-- =====================================================
set @name = "Title Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'titles', 
    'TITLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 47
-- =====================================================
set @name = "Vehicle Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'vehicles', 
    'VEHICLES', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 48
-- =====================================================
set @name = "Weapon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'weapons', 
    'WEAPONS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 49
-- =====================================================
set @name = "Outfit Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'outfits', 
    'OUTFITS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Guaranteedbox 50
-- =====================================================
set @name = "Item Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Book Adamas Randombox
-- =====================================================
set @name = "Book Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Avian Randombox
-- =====================================================
set @name = "Book Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Barbarian Randombox
-- =====================================================
set @name = "Book Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Cylloran Randombox
-- =====================================================
set @name = "Book Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Dreizen Randombox
-- =====================================================
set @name = "Book Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Etrigon Randombox
-- =====================================================
set @name = "Book Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Firimir Randombox
-- =====================================================
set @name = "Book Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Gennesis Randombox
-- =====================================================
set @name = "Book Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Hecarus Randombox
-- =====================================================
set @name = "Book Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Illonima Randombox
-- =====================================================
set @name = "Book Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Jaguar Randombox
-- =====================================================
set @name = "Book Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Kryptonian Randombox
-- =====================================================
set @name = "Book Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Lamania Randombox
-- =====================================================
set @name = "Book Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Marverick Randombox
-- =====================================================
set @name = "Book Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Nemesis Randombox
-- =====================================================
set @name = "Book Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Onyx Randombox
-- =====================================================
set @name = "Book Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Palladian Randombox
-- =====================================================
set @name = "Book Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Quasar Randombox
-- =====================================================
set @name = "Book Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Riverven Randombox
-- =====================================================
set @name = "Book Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Starroian Randombox
-- =====================================================
set @name = "Book Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Terac Randombox
-- =====================================================
set @name = "Book Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Urius Randombox
-- =====================================================
set @name = "Book Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Vril Randombox
-- =====================================================
set @name = "Book Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Wyvern Randombox
-- =====================================================
set @name = "Book Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Xanthera Randombox
-- =====================================================
set @name = "Book Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Yornath Randombox
-- =====================================================
set @name = "Book Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Book Zerath Randombox
-- =====================================================
set @name = "Book Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Book Adamas Selectbox
-- =====================================================
set @name = "Book Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Avian Selectbox
-- =====================================================
set @name = "Book Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Barbarian Selectbox
-- =====================================================
set @name = "Book Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Cylloran Selectbox
-- =====================================================
set @name = "Book Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Dreizen Selectbox
-- =====================================================
set @name = "Book Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Etrigon Selectbox
-- =====================================================
set @name = "Book Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Firimir Selectbox
-- =====================================================
set @name = "Book Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Gennesis Selectbox
-- =====================================================
set @name = "Book Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Hecarus Selectbox
-- =====================================================
set @name = "Book Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Illonima Selectbox
-- =====================================================
set @name = "Book Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Jaguar Selectbox
-- =====================================================
set @name = "Book Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Kryptonian Selectbox
-- =====================================================
set @name = "Book Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Lamania Selectbox
-- =====================================================
set @name = "Book Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Marverick Selectbox
-- =====================================================
set @name = "Book Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Nemesis Selectbox
-- =====================================================
set @name = "Book Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Onyx Selectbox
-- =====================================================
set @name = "Book Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Palladian Selectbox
-- =====================================================
set @name = "Book Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Quasar Selectbox
-- =====================================================
set @name = "Book Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Riverven Selectbox
-- =====================================================
set @name = "Book Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Starroian Selectbox
-- =====================================================
set @name = "Book Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Terac Selectbox
-- =====================================================
set @name = "Book Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Urius Selectbox
-- =====================================================
set @name = "Book Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Vril Selectbox
-- =====================================================
set @name = "Book Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Wyvern Selectbox
-- =====================================================
set @name = "Book Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Xanthera Selectbox
-- =====================================================
set @name = "Book Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Yornath Selectbox
-- =====================================================
set @name = "Book Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Zerath Selectbox
-- =====================================================
set @name = "Book Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Book Adamas Guaranteedbox
-- =====================================================
set @name = "Book Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Avian Guaranteedbox
-- =====================================================
set @name = "Book Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Barbarian Guaranteedbox
-- =====================================================
set @name = "Book Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Cylloran Guaranteedbox
-- =====================================================
set @name = "Book Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Dreizen Guaranteedbox
-- =====================================================
set @name = "Book Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Etrigon Guaranteedbox
-- =====================================================
set @name = "Book Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Firimir Guaranteedbox
-- =====================================================
set @name = "Book Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Gennesis Guaranteedbox
-- =====================================================
set @name = "Book Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Hecarus Guaranteedbox
-- =====================================================
set @name = "Book Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Illonima Guaranteedbox
-- =====================================================
set @name = "Book Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Jaguar Guaranteedbox
-- =====================================================
set @name = "Book Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Kryptonian Guaranteedbox
-- =====================================================
set @name = "Book Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Lamania Guaranteedbox
-- =====================================================
set @name = "Book Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Marverick Guaranteedbox
-- =====================================================
set @name = "Book Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Nemesis Guaranteedbox
-- =====================================================
set @name = "Book Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Onyx Guaranteedbox
-- =====================================================
set @name = "Book Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Palladian Guaranteedbox
-- =====================================================
set @name = "Book Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Quasar Guaranteedbox
-- =====================================================
set @name = "Book Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Riverven Guaranteedbox
-- =====================================================
set @name = "Book Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Starroian Guaranteedbox
-- =====================================================
set @name = "Book Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Terac Guaranteedbox
-- =====================================================
set @name = "Book Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Urius Guaranteedbox
-- =====================================================
set @name = "Book Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Vril Guaranteedbox
-- =====================================================
set @name = "Book Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Wyvern Guaranteedbox
-- =====================================================
set @name = "Book Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Xanthera Guaranteedbox
-- =====================================================
set @name = "Book Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Yornath Guaranteedbox
-- =====================================================
set @name = "Book Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Book Zerath Guaranteedbox
-- =====================================================
set @name = "Book Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Admiral Adamas Randombox
-- =====================================================
set @name = "Card Admiral Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Avian Randombox
-- =====================================================
set @name = "Card Admiral Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Barbarian Randombox
-- =====================================================
set @name = "Card Admiral Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Cylloran Randombox
-- =====================================================
set @name = "Card Admiral Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Dreizen Randombox
-- =====================================================
set @name = "Card Admiral Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Etrigon Randombox
-- =====================================================
set @name = "Card Admiral Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Firimir Randombox
-- =====================================================
set @name = "Card Admiral Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Gennesis Randombox
-- =====================================================
set @name = "Card Admiral Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Hecarus Randombox
-- =====================================================
set @name = "Card Admiral Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Illonima Randombox
-- =====================================================
set @name = "Card Admiral Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Jaguar Randombox
-- =====================================================
set @name = "Card Admiral Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Kryptonian Randombox
-- =====================================================
set @name = "Card Admiral Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Lamania Randombox
-- =====================================================
set @name = "Card Admiral Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Marverick Randombox
-- =====================================================
set @name = "Card Admiral Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Nemesis Randombox
-- =====================================================
set @name = "Card Admiral Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Onyx Randombox
-- =====================================================
set @name = "Card Admiral Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Palladian Randombox
-- =====================================================
set @name = "Card Admiral Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Quasar Randombox
-- =====================================================
set @name = "Card Admiral Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Riverven Randombox
-- =====================================================
set @name = "Card Admiral Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Starroian Randombox
-- =====================================================
set @name = "Card Admiral Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Terac Randombox
-- =====================================================
set @name = "Card Admiral Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Urius Randombox
-- =====================================================
set @name = "Card Admiral Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Vril Randombox
-- =====================================================
set @name = "Card Admiral Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Wyvern Randombox
-- =====================================================
set @name = "Card Admiral Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Xanthera Randombox
-- =====================================================
set @name = "Card Admiral Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Yornath Randombox
-- =====================================================
set @name = "Card Admiral Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Admiral Zerath Randombox
-- =====================================================
set @name = "Card Admiral Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Admiral Adamas Selectbox
-- =====================================================
set @name = "Card Admiral Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Avian Selectbox
-- =====================================================
set @name = "Card Admiral Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Barbarian Selectbox
-- =====================================================
set @name = "Card Admiral Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Cylloran Selectbox
-- =====================================================
set @name = "Card Admiral Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Dreizen Selectbox
-- =====================================================
set @name = "Card Admiral Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Etrigon Selectbox
-- =====================================================
set @name = "Card Admiral Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Firimir Selectbox
-- =====================================================
set @name = "Card Admiral Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Gennesis Selectbox
-- =====================================================
set @name = "Card Admiral Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Hecarus Selectbox
-- =====================================================
set @name = "Card Admiral Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Illonima Selectbox
-- =====================================================
set @name = "Card Admiral Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Jaguar Selectbox
-- =====================================================
set @name = "Card Admiral Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Kryptonian Selectbox
-- =====================================================
set @name = "Card Admiral Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Lamania Selectbox
-- =====================================================
set @name = "Card Admiral Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Marverick Selectbox
-- =====================================================
set @name = "Card Admiral Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Nemesis Selectbox
-- =====================================================
set @name = "Card Admiral Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Onyx Selectbox
-- =====================================================
set @name = "Card Admiral Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Palladian Selectbox
-- =====================================================
set @name = "Card Admiral Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Quasar Selectbox
-- =====================================================
set @name = "Card Admiral Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Riverven Selectbox
-- =====================================================
set @name = "Card Admiral Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Starroian Selectbox
-- =====================================================
set @name = "Card Admiral Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Terac Selectbox
-- =====================================================
set @name = "Card Admiral Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Urius Selectbox
-- =====================================================
set @name = "Card Admiral Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Vril Selectbox
-- =====================================================
set @name = "Card Admiral Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Wyvern Selectbox
-- =====================================================
set @name = "Card Admiral Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Xanthera Selectbox
-- =====================================================
set @name = "Card Admiral Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Yornath Selectbox
-- =====================================================
set @name = "Card Admiral Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Zerath Selectbox
-- =====================================================
set @name = "Card Admiral Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Admiral Adamas Guaranteedbox
-- =====================================================
set @name = "Card Admiral Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Avian Guaranteedbox
-- =====================================================
set @name = "Card Admiral Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Admiral Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Admiral Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Admiral Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Admiral Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Firimir Guaranteedbox
-- =====================================================
set @name = "Card Admiral Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Admiral Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Admiral Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Illonima Guaranteedbox
-- =====================================================
set @name = "Card Admiral Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Admiral Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Admiral Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Lamania Guaranteedbox
-- =====================================================
set @name = "Card Admiral Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Marverick Guaranteedbox
-- =====================================================
set @name = "Card Admiral Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Admiral Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Onyx Guaranteedbox
-- =====================================================
set @name = "Card Admiral Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Palladian Guaranteedbox
-- =====================================================
set @name = "Card Admiral Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Quasar Guaranteedbox
-- =====================================================
set @name = "Card Admiral Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Riverven Guaranteedbox
-- =====================================================
set @name = "Card Admiral Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Starroian Guaranteedbox
-- =====================================================
set @name = "Card Admiral Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Terac Guaranteedbox
-- =====================================================
set @name = "Card Admiral Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Urius Guaranteedbox
-- =====================================================
set @name = "Card Admiral Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Vril Guaranteedbox
-- =====================================================
set @name = "Card Admiral Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Admiral Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Admiral Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Yornath Guaranteedbox
-- =====================================================
set @name = "Card Admiral Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Admiral Zerath Guaranteedbox
-- =====================================================
set @name = "Card Admiral Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Captain Adamas Randombox
-- =====================================================
set @name = "Card Captain Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Avian Randombox
-- =====================================================
set @name = "Card Captain Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Barbarian Randombox
-- =====================================================
set @name = "Card Captain Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Cylloran Randombox
-- =====================================================
set @name = "Card Captain Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Dreizen Randombox
-- =====================================================
set @name = "Card Captain Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Etrigon Randombox
-- =====================================================
set @name = "Card Captain Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Firimir Randombox
-- =====================================================
set @name = "Card Captain Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Gennesis Randombox
-- =====================================================
set @name = "Card Captain Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Hecarus Randombox
-- =====================================================
set @name = "Card Captain Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Illonima Randombox
-- =====================================================
set @name = "Card Captain Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Jaguar Randombox
-- =====================================================
set @name = "Card Captain Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Kryptonian Randombox
-- =====================================================
set @name = "Card Captain Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Lamania Randombox
-- =====================================================
set @name = "Card Captain Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Marverick Randombox
-- =====================================================
set @name = "Card Captain Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Nemesis Randombox
-- =====================================================
set @name = "Card Captain Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Onyx Randombox
-- =====================================================
set @name = "Card Captain Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Palladian Randombox
-- =====================================================
set @name = "Card Captain Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Quasar Randombox
-- =====================================================
set @name = "Card Captain Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Riverven Randombox
-- =====================================================
set @name = "Card Captain Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Starroian Randombox
-- =====================================================
set @name = "Card Captain Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Terac Randombox
-- =====================================================
set @name = "Card Captain Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Urius Randombox
-- =====================================================
set @name = "Card Captain Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Vril Randombox
-- =====================================================
set @name = "Card Captain Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Wyvern Randombox
-- =====================================================
set @name = "Card Captain Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Xanthera Randombox
-- =====================================================
set @name = "Card Captain Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Yornath Randombox
-- =====================================================
set @name = "Card Captain Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Captain Zerath Randombox
-- =====================================================
set @name = "Card Captain Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Captain Adamas Selectbox
-- =====================================================
set @name = "Card Captain Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Avian Selectbox
-- =====================================================
set @name = "Card Captain Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Barbarian Selectbox
-- =====================================================
set @name = "Card Captain Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Cylloran Selectbox
-- =====================================================
set @name = "Card Captain Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Dreizen Selectbox
-- =====================================================
set @name = "Card Captain Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Etrigon Selectbox
-- =====================================================
set @name = "Card Captain Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Firimir Selectbox
-- =====================================================
set @name = "Card Captain Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Gennesis Selectbox
-- =====================================================
set @name = "Card Captain Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Hecarus Selectbox
-- =====================================================
set @name = "Card Captain Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Illonima Selectbox
-- =====================================================
set @name = "Card Captain Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Jaguar Selectbox
-- =====================================================
set @name = "Card Captain Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Kryptonian Selectbox
-- =====================================================
set @name = "Card Captain Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Lamania Selectbox
-- =====================================================
set @name = "Card Captain Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Marverick Selectbox
-- =====================================================
set @name = "Card Captain Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Nemesis Selectbox
-- =====================================================
set @name = "Card Captain Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Onyx Selectbox
-- =====================================================
set @name = "Card Captain Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Palladian Selectbox
-- =====================================================
set @name = "Card Captain Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Quasar Selectbox
-- =====================================================
set @name = "Card Captain Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Riverven Selectbox
-- =====================================================
set @name = "Card Captain Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Starroian Selectbox
-- =====================================================
set @name = "Card Captain Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Terac Selectbox
-- =====================================================
set @name = "Card Captain Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Urius Selectbox
-- =====================================================
set @name = "Card Captain Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Vril Selectbox
-- =====================================================
set @name = "Card Captain Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Wyvern Selectbox
-- =====================================================
set @name = "Card Captain Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Xanthera Selectbox
-- =====================================================
set @name = "Card Captain Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Yornath Selectbox
-- =====================================================
set @name = "Card Captain Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Zerath Selectbox
-- =====================================================
set @name = "Card Captain Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Captain Adamas Guaranteedbox
-- =====================================================
set @name = "Card Captain Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Avian Guaranteedbox
-- =====================================================
set @name = "Card Captain Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Captain Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Captain Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Captain Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Captain Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Firimir Guaranteedbox
-- =====================================================
set @name = "Card Captain Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Captain Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Captain Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Illonima Guaranteedbox
-- =====================================================
set @name = "Card Captain Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Captain Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Captain Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Lamania Guaranteedbox
-- =====================================================
set @name = "Card Captain Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Marverick Guaranteedbox
-- =====================================================
set @name = "Card Captain Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Captain Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Onyx Guaranteedbox
-- =====================================================
set @name = "Card Captain Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Palladian Guaranteedbox
-- =====================================================
set @name = "Card Captain Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Quasar Guaranteedbox
-- =====================================================
set @name = "Card Captain Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Riverven Guaranteedbox
-- =====================================================
set @name = "Card Captain Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Starroian Guaranteedbox
-- =====================================================
set @name = "Card Captain Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Terac Guaranteedbox
-- =====================================================
set @name = "Card Captain Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Urius Guaranteedbox
-- =====================================================
set @name = "Card Captain Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Vril Guaranteedbox
-- =====================================================
set @name = "Card Captain Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Captain Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Captain Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Yornath Guaranteedbox
-- =====================================================
set @name = "Card Captain Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Captain Zerath Guaranteedbox
-- =====================================================
set @name = "Card Captain Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Colonel Adamas Randombox
-- =====================================================
set @name = "Card Colonel Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Avian Randombox
-- =====================================================
set @name = "Card Colonel Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Barbarian Randombox
-- =====================================================
set @name = "Card Colonel Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Cylloran Randombox
-- =====================================================
set @name = "Card Colonel Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Dreizen Randombox
-- =====================================================
set @name = "Card Colonel Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Etrigon Randombox
-- =====================================================
set @name = "Card Colonel Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Firimir Randombox
-- =====================================================
set @name = "Card Colonel Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Gennesis Randombox
-- =====================================================
set @name = "Card Colonel Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Hecarus Randombox
-- =====================================================
set @name = "Card Colonel Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Illonima Randombox
-- =====================================================
set @name = "Card Colonel Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Jaguar Randombox
-- =====================================================
set @name = "Card Colonel Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Kryptonian Randombox
-- =====================================================
set @name = "Card Colonel Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Lamania Randombox
-- =====================================================
set @name = "Card Colonel Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Marverick Randombox
-- =====================================================
set @name = "Card Colonel Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Nemesis Randombox
-- =====================================================
set @name = "Card Colonel Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Onyx Randombox
-- =====================================================
set @name = "Card Colonel Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Palladian Randombox
-- =====================================================
set @name = "Card Colonel Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Quasar Randombox
-- =====================================================
set @name = "Card Colonel Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Riverven Randombox
-- =====================================================
set @name = "Card Colonel Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Starroian Randombox
-- =====================================================
set @name = "Card Colonel Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Terac Randombox
-- =====================================================
set @name = "Card Colonel Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Urius Randombox
-- =====================================================
set @name = "Card Colonel Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Vril Randombox
-- =====================================================
set @name = "Card Colonel Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Wyvern Randombox
-- =====================================================
set @name = "Card Colonel Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Xanthera Randombox
-- =====================================================
set @name = "Card Colonel Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Yornath Randombox
-- =====================================================
set @name = "Card Colonel Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Colonel Zerath Randombox
-- =====================================================
set @name = "Card Colonel Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Colonel Adamas Selectbox
-- =====================================================
set @name = "Card Colonel Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Avian Selectbox
-- =====================================================
set @name = "Card Colonel Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Barbarian Selectbox
-- =====================================================
set @name = "Card Colonel Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Cylloran Selectbox
-- =====================================================
set @name = "Card Colonel Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Dreizen Selectbox
-- =====================================================
set @name = "Card Colonel Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Etrigon Selectbox
-- =====================================================
set @name = "Card Colonel Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Firimir Selectbox
-- =====================================================
set @name = "Card Colonel Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Gennesis Selectbox
-- =====================================================
set @name = "Card Colonel Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Hecarus Selectbox
-- =====================================================
set @name = "Card Colonel Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Illonima Selectbox
-- =====================================================
set @name = "Card Colonel Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Jaguar Selectbox
-- =====================================================
set @name = "Card Colonel Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Kryptonian Selectbox
-- =====================================================
set @name = "Card Colonel Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Lamania Selectbox
-- =====================================================
set @name = "Card Colonel Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Marverick Selectbox
-- =====================================================
set @name = "Card Colonel Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Nemesis Selectbox
-- =====================================================
set @name = "Card Colonel Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Onyx Selectbox
-- =====================================================
set @name = "Card Colonel Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Palladian Selectbox
-- =====================================================
set @name = "Card Colonel Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Quasar Selectbox
-- =====================================================
set @name = "Card Colonel Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Riverven Selectbox
-- =====================================================
set @name = "Card Colonel Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Starroian Selectbox
-- =====================================================
set @name = "Card Colonel Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Terac Selectbox
-- =====================================================
set @name = "Card Colonel Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Urius Selectbox
-- =====================================================
set @name = "Card Colonel Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Vril Selectbox
-- =====================================================
set @name = "Card Colonel Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Wyvern Selectbox
-- =====================================================
set @name = "Card Colonel Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Xanthera Selectbox
-- =====================================================
set @name = "Card Colonel Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Yornath Selectbox
-- =====================================================
set @name = "Card Colonel Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Zerath Selectbox
-- =====================================================
set @name = "Card Colonel Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Colonel Adamas Guaranteedbox
-- =====================================================
set @name = "Card Colonel Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Avian Guaranteedbox
-- =====================================================
set @name = "Card Colonel Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Colonel Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Colonel Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Colonel Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Colonel Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Firimir Guaranteedbox
-- =====================================================
set @name = "Card Colonel Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Colonel Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Colonel Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Illonima Guaranteedbox
-- =====================================================
set @name = "Card Colonel Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Colonel Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Colonel Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Lamania Guaranteedbox
-- =====================================================
set @name = "Card Colonel Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Marverick Guaranteedbox
-- =====================================================
set @name = "Card Colonel Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Colonel Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Onyx Guaranteedbox
-- =====================================================
set @name = "Card Colonel Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Palladian Guaranteedbox
-- =====================================================
set @name = "Card Colonel Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Quasar Guaranteedbox
-- =====================================================
set @name = "Card Colonel Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Riverven Guaranteedbox
-- =====================================================
set @name = "Card Colonel Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Starroian Guaranteedbox
-- =====================================================
set @name = "Card Colonel Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Terac Guaranteedbox
-- =====================================================
set @name = "Card Colonel Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Urius Guaranteedbox
-- =====================================================
set @name = "Card Colonel Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Vril Guaranteedbox
-- =====================================================
set @name = "Card Colonel Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Colonel Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Colonel Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Yornath Guaranteedbox
-- =====================================================
set @name = "Card Colonel Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Colonel Zerath Guaranteedbox
-- =====================================================
set @name = "Card Colonel Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card General Adamas Randombox
-- =====================================================
set @name = "Card General Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Avian Randombox
-- =====================================================
set @name = "Card General Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Barbarian Randombox
-- =====================================================
set @name = "Card General Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Cylloran Randombox
-- =====================================================
set @name = "Card General Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Dreizen Randombox
-- =====================================================
set @name = "Card General Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Etrigon Randombox
-- =====================================================
set @name = "Card General Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Firimir Randombox
-- =====================================================
set @name = "Card General Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Gennesis Randombox
-- =====================================================
set @name = "Card General Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Hecarus Randombox
-- =====================================================
set @name = "Card General Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Illonima Randombox
-- =====================================================
set @name = "Card General Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Jaguar Randombox
-- =====================================================
set @name = "Card General Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Kryptonian Randombox
-- =====================================================
set @name = "Card General Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Lamania Randombox
-- =====================================================
set @name = "Card General Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Marverick Randombox
-- =====================================================
set @name = "Card General Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Nemesis Randombox
-- =====================================================
set @name = "Card General Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Onyx Randombox
-- =====================================================
set @name = "Card General Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Palladian Randombox
-- =====================================================
set @name = "Card General Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Quasar Randombox
-- =====================================================
set @name = "Card General Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Riverven Randombox
-- =====================================================
set @name = "Card General Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Starroian Randombox
-- =====================================================
set @name = "Card General Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Terac Randombox
-- =====================================================
set @name = "Card General Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Urius Randombox
-- =====================================================
set @name = "Card General Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Vril Randombox
-- =====================================================
set @name = "Card General Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Wyvern Randombox
-- =====================================================
set @name = "Card General Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Xanthera Randombox
-- =====================================================
set @name = "Card General Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Yornath Randombox
-- =====================================================
set @name = "Card General Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card General Zerath Randombox
-- =====================================================
set @name = "Card General Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card General Adamas Selectbox
-- =====================================================
set @name = "Card General Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Avian Selectbox
-- =====================================================
set @name = "Card General Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Barbarian Selectbox
-- =====================================================
set @name = "Card General Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Cylloran Selectbox
-- =====================================================
set @name = "Card General Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Dreizen Selectbox
-- =====================================================
set @name = "Card General Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Etrigon Selectbox
-- =====================================================
set @name = "Card General Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Firimir Selectbox
-- =====================================================
set @name = "Card General Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Gennesis Selectbox
-- =====================================================
set @name = "Card General Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Hecarus Selectbox
-- =====================================================
set @name = "Card General Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Illonima Selectbox
-- =====================================================
set @name = "Card General Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Jaguar Selectbox
-- =====================================================
set @name = "Card General Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Kryptonian Selectbox
-- =====================================================
set @name = "Card General Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Lamania Selectbox
-- =====================================================
set @name = "Card General Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Marverick Selectbox
-- =====================================================
set @name = "Card General Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Nemesis Selectbox
-- =====================================================
set @name = "Card General Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Onyx Selectbox
-- =====================================================
set @name = "Card General Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Palladian Selectbox
-- =====================================================
set @name = "Card General Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Quasar Selectbox
-- =====================================================
set @name = "Card General Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Riverven Selectbox
-- =====================================================
set @name = "Card General Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Starroian Selectbox
-- =====================================================
set @name = "Card General Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Terac Selectbox
-- =====================================================
set @name = "Card General Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Urius Selectbox
-- =====================================================
set @name = "Card General Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Vril Selectbox
-- =====================================================
set @name = "Card General Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Wyvern Selectbox
-- =====================================================
set @name = "Card General Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Xanthera Selectbox
-- =====================================================
set @name = "Card General Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Yornath Selectbox
-- =====================================================
set @name = "Card General Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Zerath Selectbox
-- =====================================================
set @name = "Card General Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card General Adamas Guaranteedbox
-- =====================================================
set @name = "Card General Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Avian Guaranteedbox
-- =====================================================
set @name = "Card General Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Barbarian Guaranteedbox
-- =====================================================
set @name = "Card General Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Cylloran Guaranteedbox
-- =====================================================
set @name = "Card General Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Dreizen Guaranteedbox
-- =====================================================
set @name = "Card General Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Etrigon Guaranteedbox
-- =====================================================
set @name = "Card General Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Firimir Guaranteedbox
-- =====================================================
set @name = "Card General Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Gennesis Guaranteedbox
-- =====================================================
set @name = "Card General Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Hecarus Guaranteedbox
-- =====================================================
set @name = "Card General Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Illonima Guaranteedbox
-- =====================================================
set @name = "Card General Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Jaguar Guaranteedbox
-- =====================================================
set @name = "Card General Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card General Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Lamania Guaranteedbox
-- =====================================================
set @name = "Card General Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Marverick Guaranteedbox
-- =====================================================
set @name = "Card General Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Nemesis Guaranteedbox
-- =====================================================
set @name = "Card General Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Onyx Guaranteedbox
-- =====================================================
set @name = "Card General Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Palladian Guaranteedbox
-- =====================================================
set @name = "Card General Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Quasar Guaranteedbox
-- =====================================================
set @name = "Card General Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Riverven Guaranteedbox
-- =====================================================
set @name = "Card General Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Starroian Guaranteedbox
-- =====================================================
set @name = "Card General Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Terac Guaranteedbox
-- =====================================================
set @name = "Card General Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Urius Guaranteedbox
-- =====================================================
set @name = "Card General Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Vril Guaranteedbox
-- =====================================================
set @name = "Card General Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Wyvern Guaranteedbox
-- =====================================================
set @name = "Card General Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Xanthera Guaranteedbox
-- =====================================================
set @name = "Card General Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Yornath Guaranteedbox
-- =====================================================
set @name = "Card General Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card General Zerath Guaranteedbox
-- =====================================================
set @name = "Card General Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Hero Adamas Randombox
-- =====================================================
set @name = "Card Hero Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Avian Randombox
-- =====================================================
set @name = "Card Hero Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Barbarian Randombox
-- =====================================================
set @name = "Card Hero Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Cylloran Randombox
-- =====================================================
set @name = "Card Hero Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Dreizen Randombox
-- =====================================================
set @name = "Card Hero Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Etrigon Randombox
-- =====================================================
set @name = "Card Hero Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Firimir Randombox
-- =====================================================
set @name = "Card Hero Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Gennesis Randombox
-- =====================================================
set @name = "Card Hero Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Hecarus Randombox
-- =====================================================
set @name = "Card Hero Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Illonima Randombox
-- =====================================================
set @name = "Card Hero Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Jaguar Randombox
-- =====================================================
set @name = "Card Hero Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Kryptonian Randombox
-- =====================================================
set @name = "Card Hero Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Lamania Randombox
-- =====================================================
set @name = "Card Hero Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Marverick Randombox
-- =====================================================
set @name = "Card Hero Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Nemesis Randombox
-- =====================================================
set @name = "Card Hero Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Onyx Randombox
-- =====================================================
set @name = "Card Hero Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Palladian Randombox
-- =====================================================
set @name = "Card Hero Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Quasar Randombox
-- =====================================================
set @name = "Card Hero Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Riverven Randombox
-- =====================================================
set @name = "Card Hero Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Starroian Randombox
-- =====================================================
set @name = "Card Hero Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Terac Randombox
-- =====================================================
set @name = "Card Hero Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Urius Randombox
-- =====================================================
set @name = "Card Hero Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Vril Randombox
-- =====================================================
set @name = "Card Hero Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Wyvern Randombox
-- =====================================================
set @name = "Card Hero Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Xanthera Randombox
-- =====================================================
set @name = "Card Hero Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Yornath Randombox
-- =====================================================
set @name = "Card Hero Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Hero Zerath Randombox
-- =====================================================
set @name = "Card Hero Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Hero Adamas Selectbox
-- =====================================================
set @name = "Card Hero Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Avian Selectbox
-- =====================================================
set @name = "Card Hero Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Barbarian Selectbox
-- =====================================================
set @name = "Card Hero Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Cylloran Selectbox
-- =====================================================
set @name = "Card Hero Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Dreizen Selectbox
-- =====================================================
set @name = "Card Hero Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Etrigon Selectbox
-- =====================================================
set @name = "Card Hero Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Firimir Selectbox
-- =====================================================
set @name = "Card Hero Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Gennesis Selectbox
-- =====================================================
set @name = "Card Hero Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Hecarus Selectbox
-- =====================================================
set @name = "Card Hero Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Illonima Selectbox
-- =====================================================
set @name = "Card Hero Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Jaguar Selectbox
-- =====================================================
set @name = "Card Hero Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Kryptonian Selectbox
-- =====================================================
set @name = "Card Hero Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Lamania Selectbox
-- =====================================================
set @name = "Card Hero Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Marverick Selectbox
-- =====================================================
set @name = "Card Hero Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Nemesis Selectbox
-- =====================================================
set @name = "Card Hero Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Onyx Selectbox
-- =====================================================
set @name = "Card Hero Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Palladian Selectbox
-- =====================================================
set @name = "Card Hero Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Quasar Selectbox
-- =====================================================
set @name = "Card Hero Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Riverven Selectbox
-- =====================================================
set @name = "Card Hero Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Starroian Selectbox
-- =====================================================
set @name = "Card Hero Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Terac Selectbox
-- =====================================================
set @name = "Card Hero Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Urius Selectbox
-- =====================================================
set @name = "Card Hero Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Vril Selectbox
-- =====================================================
set @name = "Card Hero Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Wyvern Selectbox
-- =====================================================
set @name = "Card Hero Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Xanthera Selectbox
-- =====================================================
set @name = "Card Hero Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Yornath Selectbox
-- =====================================================
set @name = "Card Hero Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Zerath Selectbox
-- =====================================================
set @name = "Card Hero Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Hero Adamas Guaranteedbox
-- =====================================================
set @name = "Card Hero Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Avian Guaranteedbox
-- =====================================================
set @name = "Card Hero Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Hero Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Hero Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Hero Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Hero Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Firimir Guaranteedbox
-- =====================================================
set @name = "Card Hero Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Hero Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Hero Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Illonima Guaranteedbox
-- =====================================================
set @name = "Card Hero Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Hero Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Hero Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Lamania Guaranteedbox
-- =====================================================
set @name = "Card Hero Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Marverick Guaranteedbox
-- =====================================================
set @name = "Card Hero Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Hero Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Onyx Guaranteedbox
-- =====================================================
set @name = "Card Hero Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Palladian Guaranteedbox
-- =====================================================
set @name = "Card Hero Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Quasar Guaranteedbox
-- =====================================================
set @name = "Card Hero Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Riverven Guaranteedbox
-- =====================================================
set @name = "Card Hero Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Starroian Guaranteedbox
-- =====================================================
set @name = "Card Hero Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Terac Guaranteedbox
-- =====================================================
set @name = "Card Hero Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Urius Guaranteedbox
-- =====================================================
set @name = "Card Hero Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Vril Guaranteedbox
-- =====================================================
set @name = "Card Hero Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Hero Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Hero Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Yornath Guaranteedbox
-- =====================================================
set @name = "Card Hero Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Hero Zerath Guaranteedbox
-- =====================================================
set @name = "Card Hero Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Military Adamas Randombox
-- =====================================================
set @name = "Card Military Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Avian Randombox
-- =====================================================
set @name = "Card Military Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Barbarian Randombox
-- =====================================================
set @name = "Card Military Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Cylloran Randombox
-- =====================================================
set @name = "Card Military Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Dreizen Randombox
-- =====================================================
set @name = "Card Military Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Etrigon Randombox
-- =====================================================
set @name = "Card Military Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Firimir Randombox
-- =====================================================
set @name = "Card Military Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Gennesis Randombox
-- =====================================================
set @name = "Card Military Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Hecarus Randombox
-- =====================================================
set @name = "Card Military Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Illonima Randombox
-- =====================================================
set @name = "Card Military Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Jaguar Randombox
-- =====================================================
set @name = "Card Military Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Kryptonian Randombox
-- =====================================================
set @name = "Card Military Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Lamania Randombox
-- =====================================================
set @name = "Card Military Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Marverick Randombox
-- =====================================================
set @name = "Card Military Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Nemesis Randombox
-- =====================================================
set @name = "Card Military Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Onyx Randombox
-- =====================================================
set @name = "Card Military Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Palladian Randombox
-- =====================================================
set @name = "Card Military Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Quasar Randombox
-- =====================================================
set @name = "Card Military Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Riverven Randombox
-- =====================================================
set @name = "Card Military Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Starroian Randombox
-- =====================================================
set @name = "Card Military Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Terac Randombox
-- =====================================================
set @name = "Card Military Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Urius Randombox
-- =====================================================
set @name = "Card Military Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Vril Randombox
-- =====================================================
set @name = "Card Military Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Wyvern Randombox
-- =====================================================
set @name = "Card Military Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Xanthera Randombox
-- =====================================================
set @name = "Card Military Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Yornath Randombox
-- =====================================================
set @name = "Card Military Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Military Zerath Randombox
-- =====================================================
set @name = "Card Military Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Military Adamas Selectbox
-- =====================================================
set @name = "Card Military Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Avian Selectbox
-- =====================================================
set @name = "Card Military Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Barbarian Selectbox
-- =====================================================
set @name = "Card Military Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Cylloran Selectbox
-- =====================================================
set @name = "Card Military Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Dreizen Selectbox
-- =====================================================
set @name = "Card Military Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Etrigon Selectbox
-- =====================================================
set @name = "Card Military Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Firimir Selectbox
-- =====================================================
set @name = "Card Military Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Gennesis Selectbox
-- =====================================================
set @name = "Card Military Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Hecarus Selectbox
-- =====================================================
set @name = "Card Military Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Illonima Selectbox
-- =====================================================
set @name = "Card Military Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Jaguar Selectbox
-- =====================================================
set @name = "Card Military Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Kryptonian Selectbox
-- =====================================================
set @name = "Card Military Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Lamania Selectbox
-- =====================================================
set @name = "Card Military Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Marverick Selectbox
-- =====================================================
set @name = "Card Military Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Nemesis Selectbox
-- =====================================================
set @name = "Card Military Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Onyx Selectbox
-- =====================================================
set @name = "Card Military Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Palladian Selectbox
-- =====================================================
set @name = "Card Military Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Quasar Selectbox
-- =====================================================
set @name = "Card Military Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Riverven Selectbox
-- =====================================================
set @name = "Card Military Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Starroian Selectbox
-- =====================================================
set @name = "Card Military Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Terac Selectbox
-- =====================================================
set @name = "Card Military Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Urius Selectbox
-- =====================================================
set @name = "Card Military Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Vril Selectbox
-- =====================================================
set @name = "Card Military Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Wyvern Selectbox
-- =====================================================
set @name = "Card Military Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Xanthera Selectbox
-- =====================================================
set @name = "Card Military Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Yornath Selectbox
-- =====================================================
set @name = "Card Military Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Zerath Selectbox
-- =====================================================
set @name = "Card Military Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Military Adamas Guaranteedbox
-- =====================================================
set @name = "Card Military Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Avian Guaranteedbox
-- =====================================================
set @name = "Card Military Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Military Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Military Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Military Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Military Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Firimir Guaranteedbox
-- =====================================================
set @name = "Card Military Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Military Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Military Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Illonima Guaranteedbox
-- =====================================================
set @name = "Card Military Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Military Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Military Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Lamania Guaranteedbox
-- =====================================================
set @name = "Card Military Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Marverick Guaranteedbox
-- =====================================================
set @name = "Card Military Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Military Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Onyx Guaranteedbox
-- =====================================================
set @name = "Card Military Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Palladian Guaranteedbox
-- =====================================================
set @name = "Card Military Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Quasar Guaranteedbox
-- =====================================================
set @name = "Card Military Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Riverven Guaranteedbox
-- =====================================================
set @name = "Card Military Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Starroian Guaranteedbox
-- =====================================================
set @name = "Card Military Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Terac Guaranteedbox
-- =====================================================
set @name = "Card Military Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Urius Guaranteedbox
-- =====================================================
set @name = "Card Military Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Vril Guaranteedbox
-- =====================================================
set @name = "Card Military Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Military Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Military Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Yornath Guaranteedbox
-- =====================================================
set @name = "Card Military Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Military Zerath Guaranteedbox
-- =====================================================
set @name = "Card Military Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Monster Adamas Randombox
-- =====================================================
set @name = "Card Monster Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Avian Randombox
-- =====================================================
set @name = "Card Monster Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Barbarian Randombox
-- =====================================================
set @name = "Card Monster Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Cylloran Randombox
-- =====================================================
set @name = "Card Monster Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Dreizen Randombox
-- =====================================================
set @name = "Card Monster Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Etrigon Randombox
-- =====================================================
set @name = "Card Monster Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Firimir Randombox
-- =====================================================
set @name = "Card Monster Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Gennesis Randombox
-- =====================================================
set @name = "Card Monster Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Hecarus Randombox
-- =====================================================
set @name = "Card Monster Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Illonima Randombox
-- =====================================================
set @name = "Card Monster Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Jaguar Randombox
-- =====================================================
set @name = "Card Monster Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Kryptonian Randombox
-- =====================================================
set @name = "Card Monster Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Lamania Randombox
-- =====================================================
set @name = "Card Monster Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Marverick Randombox
-- =====================================================
set @name = "Card Monster Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Nemesis Randombox
-- =====================================================
set @name = "Card Monster Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Onyx Randombox
-- =====================================================
set @name = "Card Monster Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Palladian Randombox
-- =====================================================
set @name = "Card Monster Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Quasar Randombox
-- =====================================================
set @name = "Card Monster Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Riverven Randombox
-- =====================================================
set @name = "Card Monster Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Starroian Randombox
-- =====================================================
set @name = "Card Monster Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Terac Randombox
-- =====================================================
set @name = "Card Monster Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Urius Randombox
-- =====================================================
set @name = "Card Monster Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Vril Randombox
-- =====================================================
set @name = "Card Monster Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Wyvern Randombox
-- =====================================================
set @name = "Card Monster Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Xanthera Randombox
-- =====================================================
set @name = "Card Monster Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Yornath Randombox
-- =====================================================
set @name = "Card Monster Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Monster Zerath Randombox
-- =====================================================
set @name = "Card Monster Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Monster Adamas Selectbox
-- =====================================================
set @name = "Card Monster Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Avian Selectbox
-- =====================================================
set @name = "Card Monster Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Barbarian Selectbox
-- =====================================================
set @name = "Card Monster Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Cylloran Selectbox
-- =====================================================
set @name = "Card Monster Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Dreizen Selectbox
-- =====================================================
set @name = "Card Monster Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Etrigon Selectbox
-- =====================================================
set @name = "Card Monster Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Firimir Selectbox
-- =====================================================
set @name = "Card Monster Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Gennesis Selectbox
-- =====================================================
set @name = "Card Monster Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Hecarus Selectbox
-- =====================================================
set @name = "Card Monster Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Illonima Selectbox
-- =====================================================
set @name = "Card Monster Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Jaguar Selectbox
-- =====================================================
set @name = "Card Monster Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Kryptonian Selectbox
-- =====================================================
set @name = "Card Monster Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Lamania Selectbox
-- =====================================================
set @name = "Card Monster Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Marverick Selectbox
-- =====================================================
set @name = "Card Monster Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Nemesis Selectbox
-- =====================================================
set @name = "Card Monster Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Onyx Selectbox
-- =====================================================
set @name = "Card Monster Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Palladian Selectbox
-- =====================================================
set @name = "Card Monster Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Quasar Selectbox
-- =====================================================
set @name = "Card Monster Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Riverven Selectbox
-- =====================================================
set @name = "Card Monster Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Starroian Selectbox
-- =====================================================
set @name = "Card Monster Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Terac Selectbox
-- =====================================================
set @name = "Card Monster Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Urius Selectbox
-- =====================================================
set @name = "Card Monster Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Vril Selectbox
-- =====================================================
set @name = "Card Monster Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Wyvern Selectbox
-- =====================================================
set @name = "Card Monster Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Xanthera Selectbox
-- =====================================================
set @name = "Card Monster Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Yornath Selectbox
-- =====================================================
set @name = "Card Monster Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Zerath Selectbox
-- =====================================================
set @name = "Card Monster Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Monster Adamas Guaranteedbox
-- =====================================================
set @name = "Card Monster Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Avian Guaranteedbox
-- =====================================================
set @name = "Card Monster Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Monster Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Monster Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Monster Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Monster Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Firimir Guaranteedbox
-- =====================================================
set @name = "Card Monster Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Monster Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Monster Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Illonima Guaranteedbox
-- =====================================================
set @name = "Card Monster Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Monster Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Monster Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Lamania Guaranteedbox
-- =====================================================
set @name = "Card Monster Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Marverick Guaranteedbox
-- =====================================================
set @name = "Card Monster Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Monster Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Onyx Guaranteedbox
-- =====================================================
set @name = "Card Monster Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Palladian Guaranteedbox
-- =====================================================
set @name = "Card Monster Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Quasar Guaranteedbox
-- =====================================================
set @name = "Card Monster Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Riverven Guaranteedbox
-- =====================================================
set @name = "Card Monster Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Starroian Guaranteedbox
-- =====================================================
set @name = "Card Monster Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Terac Guaranteedbox
-- =====================================================
set @name = "Card Monster Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Urius Guaranteedbox
-- =====================================================
set @name = "Card Monster Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Vril Guaranteedbox
-- =====================================================
set @name = "Card Monster Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Monster Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Monster Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Yornath Guaranteedbox
-- =====================================================
set @name = "Card Monster Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Monster Zerath Guaranteedbox
-- =====================================================
set @name = "Card Monster Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Soldier Adamas Randombox
-- =====================================================
set @name = "Card Soldier Adamas Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Avian Randombox
-- =====================================================
set @name = "Card Soldier Avian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Barbarian Randombox
-- =====================================================
set @name = "Card Soldier Barbarian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Cylloran Randombox
-- =====================================================
set @name = "Card Soldier Cylloran Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Dreizen Randombox
-- =====================================================
set @name = "Card Soldier Dreizen Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Etrigon Randombox
-- =====================================================
set @name = "Card Soldier Etrigon Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Firimir Randombox
-- =====================================================
set @name = "Card Soldier Firimir Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Gennesis Randombox
-- =====================================================
set @name = "Card Soldier Gennesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Hecarus Randombox
-- =====================================================
set @name = "Card Soldier Hecarus Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Illonima Randombox
-- =====================================================
set @name = "Card Soldier Illonima Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Jaguar Randombox
-- =====================================================
set @name = "Card Soldier Jaguar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Kryptonian Randombox
-- =====================================================
set @name = "Card Soldier Kryptonian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Lamania Randombox
-- =====================================================
set @name = "Card Soldier Lamania Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Marverick Randombox
-- =====================================================
set @name = "Card Soldier Marverick Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Nemesis Randombox
-- =====================================================
set @name = "Card Soldier Nemesis Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Onyx Randombox
-- =====================================================
set @name = "Card Soldier Onyx Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Palladian Randombox
-- =====================================================
set @name = "Card Soldier Palladian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Quasar Randombox
-- =====================================================
set @name = "Card Soldier Quasar Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Riverven Randombox
-- =====================================================
set @name = "Card Soldier Riverven Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Starroian Randombox
-- =====================================================
set @name = "Card Soldier Starroian Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Terac Randombox
-- =====================================================
set @name = "Card Soldier Terac Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Urius Randombox
-- =====================================================
set @name = "Card Soldier Urius Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Vril Randombox
-- =====================================================
set @name = "Card Soldier Vril Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Wyvern Randombox
-- =====================================================
set @name = "Card Soldier Wyvern Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Xanthera Randombox
-- =====================================================
set @name = "Card Soldier Xanthera Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Yornath Randombox
-- =====================================================
set @name = "Card Soldier Yornath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Zerath Randombox
-- =====================================================
set @name = "Card Soldier Zerath Randombox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Soldier Adamas Selectbox
-- =====================================================
set @name = "Card Soldier Adamas Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Avian Selectbox
-- =====================================================
set @name = "Card Soldier Avian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Barbarian Selectbox
-- =====================================================
set @name = "Card Soldier Barbarian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Cylloran Selectbox
-- =====================================================
set @name = "Card Soldier Cylloran Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Dreizen Selectbox
-- =====================================================
set @name = "Card Soldier Dreizen Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Etrigon Selectbox
-- =====================================================
set @name = "Card Soldier Etrigon Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Firimir Selectbox
-- =====================================================
set @name = "Card Soldier Firimir Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Gennesis Selectbox
-- =====================================================
set @name = "Card Soldier Gennesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Hecarus Selectbox
-- =====================================================
set @name = "Card Soldier Hecarus Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Illonima Selectbox
-- =====================================================
set @name = "Card Soldier Illonima Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Jaguar Selectbox
-- =====================================================
set @name = "Card Soldier Jaguar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Kryptonian Selectbox
-- =====================================================
set @name = "Card Soldier Kryptonian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Lamania Selectbox
-- =====================================================
set @name = "Card Soldier Lamania Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Marverick Selectbox
-- =====================================================
set @name = "Card Soldier Marverick Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Nemesis Selectbox
-- =====================================================
set @name = "Card Soldier Nemesis Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Onyx Selectbox
-- =====================================================
set @name = "Card Soldier Onyx Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Palladian Selectbox
-- =====================================================
set @name = "Card Soldier Palladian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Quasar Selectbox
-- =====================================================
set @name = "Card Soldier Quasar Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Riverven Selectbox
-- =====================================================
set @name = "Card Soldier Riverven Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Starroian Selectbox
-- =====================================================
set @name = "Card Soldier Starroian Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Terac Selectbox
-- =====================================================
set @name = "Card Soldier Terac Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Urius Selectbox
-- =====================================================
set @name = "Card Soldier Urius Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Vril Selectbox
-- =====================================================
set @name = "Card Soldier Vril Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Wyvern Selectbox
-- =====================================================
set @name = "Card Soldier Wyvern Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Xanthera Selectbox
-- =====================================================
set @name = "Card Soldier Xanthera Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Yornath Selectbox
-- =====================================================
set @name = "Card Soldier Yornath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Zerath Selectbox
-- =====================================================
set @name = "Card Soldier Zerath Selectbox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Card Soldier Adamas Guaranteedbox
-- =====================================================
set @name = "Card Soldier Adamas Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Adamas',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Card Soldier Avian Guaranteedbox
-- =====================================================
set @name = "Card Soldier Avian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Avian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Barbarian Guaranteedbox
-- =====================================================
set @name = "Card Soldier Barbarian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Barbarian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Cylloran Guaranteedbox
-- =====================================================
set @name = "Card Soldier Cylloran Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Cylloran',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Dreizen Guaranteedbox
-- =====================================================
set @name = "Card Soldier Dreizen Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Dreizen',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Etrigon Guaranteedbox
-- =====================================================
set @name = "Card Soldier Etrigon Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Etrigon',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Firimir Guaranteedbox
-- =====================================================
set @name = "Card Soldier Firimir Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Firimir',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Gennesis Guaranteedbox
-- =====================================================
set @name = "Card Soldier Gennesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Gennesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Hecarus Guaranteedbox
-- =====================================================
set @name = "Card Soldier Hecarus Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Hecarus',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Illonima Guaranteedbox
-- =====================================================
set @name = "Card Soldier Illonima Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Illonima',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Jaguar Guaranteedbox
-- =====================================================
set @name = "Card Soldier Jaguar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Jaguar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Kryptonian Guaranteedbox
-- =====================================================
set @name = "Card Soldier Kryptonian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Kryptonian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Lamania Guaranteedbox
-- =====================================================
set @name = "Card Soldier Lamania Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Lamania',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Marverick Guaranteedbox
-- =====================================================
set @name = "Card Soldier Marverick Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Marverick',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Nemesis Guaranteedbox
-- =====================================================
set @name = "Card Soldier Nemesis Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Nemesis',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Onyx Guaranteedbox
-- =====================================================
set @name = "Card Soldier Onyx Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Onyx',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Palladian Guaranteedbox
-- =====================================================
set @name = "Card Soldier Palladian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Palladian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Quasar Guaranteedbox
-- =====================================================
set @name = "Card Soldier Quasar Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Quasar',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Riverven Guaranteedbox
-- =====================================================
set @name = "Card Soldier Riverven Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Riverven',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Starroian Guaranteedbox
-- =====================================================
set @name = "Card Soldier Starroian Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Starroian',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Terac Guaranteedbox
-- =====================================================
set @name = "Card Soldier Terac Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Terac',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Urius Guaranteedbox
-- =====================================================
set @name = "Card Soldier Urius Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Urius',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Vril Guaranteedbox
-- =====================================================
set @name = "Card Soldier Vril Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Vril',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Wyvern Guaranteedbox
-- =====================================================
set @name = "Card Soldier Wyvern Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Wyvern',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Xanthera Guaranteedbox
-- =====================================================
set @name = "Card Soldier Xanthera Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Xanthera',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Yornath Guaranteedbox
-- =====================================================
set @name = "Card Soldier Yornath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Yornath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Card Soldier Zerath Guaranteedbox
-- =====================================================
set @name = "Card Soldier Zerath Guaranteedbox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'Zerath',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Consume Randombox Equipment Amnitus
-- =====================================================
set @name = "Consume Randombox Equipment Amnitus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Amnitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Angelis
-- =====================================================
set @name = "Consume Randombox Equipment Angelis";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Angelis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Bellion
-- =====================================================
set @name = "Consume Randombox Equipment Bellion";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Bellion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Benzamin
-- =====================================================
set @name = "Consume Randombox Equipment Benzamin";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Benzamin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Celestial
-- =====================================================
set @name = "Consume Randombox Equipment Celestial";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Celestial_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Ceverus
-- =====================================================
set @name = "Consume Randombox Equipment Ceverus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ceverus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Delius
-- =====================================================
set @name = "Consume Randombox Equipment Delius";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Delius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Domitius
-- =====================================================
set @name = "Consume Randombox Equipment Domitius";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Domitius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Everlyn
-- =====================================================
set @name = "Consume Randombox Equipment Everlyn";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Everlyn_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Extra
-- =====================================================
set @name = "Consume Randombox Equipment Extra";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Extra_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Faltus
-- =====================================================
set @name = "Consume Randombox Equipment Faltus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Faltus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Fealan
-- =====================================================
set @name = "Consume Randombox Equipment Fealan";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Fealan_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Gamma
-- =====================================================
set @name = "Consume Randombox Equipment Gamma";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gamma_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Gem
-- =====================================================
set @name = "Consume Randombox Equipment Gem";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gem_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Hagoro
-- =====================================================
set @name = "Consume Randombox Equipment Hagoro";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hagoro_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Hakalite
-- =====================================================
set @name = "Consume Randombox Equipment Hakalite";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hakalite_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Ignis
-- =====================================================
set @name = "Consume Randombox Equipment Ignis";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ignis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Ivitus
-- =====================================================
set @name = "Consume Randombox Equipment Ivitus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ivitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Jorvan
-- =====================================================
set @name = "Consume Randombox Equipment Jorvan";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jorvan_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Jullian
-- =====================================================
set @name = "Consume Randombox Equipment Jullian";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jullian_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Karis
-- =====================================================
set @name = "Consume Randombox Equipment Karis";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Karmus
-- =====================================================
set @name = "Consume Randombox Equipment Karmus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karmus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Lotus
-- =====================================================
set @name = "Consume Randombox Equipment Lotus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Lotus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Luminius
-- =====================================================
set @name = "Consume Randombox Equipment Luminius";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Luminius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Macus
-- =====================================================
set @name = "Consume Randombox Equipment Macus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Macus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Morganis
-- =====================================================
set @name = "Consume Randombox Equipment Morganis";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Morganis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Nimigazin
-- =====================================================
set @name = "Consume Randombox Equipment Nimigazin";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nimigazin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Nova
-- =====================================================
set @name = "Consume Randombox Equipment Nova";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nova_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Omonitus
-- =====================================================
set @name = "Consume Randombox Equipment Omonitus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omonitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Omega
-- =====================================================
set @name = "Consume Randombox Equipment Omega";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omega_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Parius
-- =====================================================
set @name = "Consume Randombox Equipment Parius";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Parius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Pyros
-- =====================================================
set @name = "Consume Randombox Equipment Pyros";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Pyros_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Qiyantus
-- =====================================================
set @name = "Consume Randombox Equipment Qiyantus";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Qiyantus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Quasar
-- =====================================================
set @name = "Consume Randombox Equipment Quasar";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Quasar_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Rainbow
-- =====================================================
set @name = "Consume Randombox Equipment Rainbow";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Rainbow_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Redvenger
-- =====================================================
set @name = "Consume Randombox Equipment Redvenger";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Redvenger_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Souls
-- =====================================================
set @name = "Consume Randombox Equipment Souls";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Souls_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Syncroharon
-- =====================================================
set @name = "Consume Randombox Equipment Syncroharon";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Syncroharon_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Tarian
-- =====================================================
set @name = "Consume Randombox Equipment Tarian";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Tarian_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Teyric
-- =====================================================
set @name = "Consume Randombox Equipment Teyric";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Teyric_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Uni
-- =====================================================
set @name = "Consume Randombox Equipment Uni";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Uni_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Ultrion
-- =====================================================
set @name = "Consume Randombox Equipment Ultrion";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ultrion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Varethion
-- =====================================================
set @name = "Consume Randombox Equipment Varethion";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Varethion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Velmira
-- =====================================================
set @name = "Consume Randombox Equipment Velmira";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Velmira_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Wenlithar
-- =====================================================
set @name = "Consume Randombox Equipment Wenlithar";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wenlithar_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Wyrmora
-- =====================================================
set @name = "Consume Randombox Equipment Wyrmora";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wyrmora_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Xaltheon
-- =====================================================
set @name = "Consume Randombox Equipment Xaltheon";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xaltheon_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Xyralis
-- =====================================================
set @name = "Consume Randombox Equipment Xyralis";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xyralis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Yloran
-- =====================================================
set @name = "Consume Randombox Equipment Yloran";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yloran_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Yvarion
-- =====================================================
set @name = "Consume Randombox Equipment Yvarion";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yvarion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Zodiac
-- =====================================================
set @name = "Consume Randombox Equipment Zodiac";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zodiac_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment Zerox
-- =====================================================
set @name = "Consume Randombox Equipment Zerox";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zerox_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Consume Selectbox Equipment Amnitus
-- =====================================================
set @name = "Consume Selectbox Equipment Amnitus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Amnitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Angelis
-- =====================================================
set @name = "Consume Selectbox Equipment Angelis";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Angelis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Bellion
-- =====================================================
set @name = "Consume Selectbox Equipment Bellion";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Bellion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Benzamin
-- =====================================================
set @name = "Consume Selectbox Equipment Benzamin";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Benzamin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Celestial
-- =====================================================
set @name = "Consume Selectbox Equipment Celestial";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Celestial_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Ceverus
-- =====================================================
set @name = "Consume Selectbox Equipment Ceverus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ceverus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Delius
-- =====================================================
set @name = "Consume Selectbox Equipment Delius";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Delius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Domitius
-- =====================================================
set @name = "Consume Selectbox Equipment Domitius";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Domitius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Everlyn
-- =====================================================
set @name = "Consume Selectbox Equipment Everlyn";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Everlyn_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Extra
-- =====================================================
set @name = "Consume Selectbox Equipment Extra";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Extra_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Faltus
-- =====================================================
set @name = "Consume Selectbox Equipment Faltus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Faltus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Fealan
-- =====================================================
set @name = "Consume Selectbox Equipment Fealan";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Fealan_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Gamma
-- =====================================================
set @name = "Consume Selectbox Equipment Gamma";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gamma_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Gem
-- =====================================================
set @name = "Consume Selectbox Equipment Gem";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gem_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Hagoro
-- =====================================================
set @name = "Consume Selectbox Equipment Hagoro";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hagoro_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Hakalite
-- =====================================================
set @name = "Consume Selectbox Equipment Hakalite";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hakalite_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Ignis
-- =====================================================
set @name = "Consume Selectbox Equipment Ignis";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ignis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Ivitus
-- =====================================================
set @name = "Consume Selectbox Equipment Ivitus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ivitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Jorvan
-- =====================================================
set @name = "Consume Selectbox Equipment Jorvan";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jorvan_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Jullian
-- =====================================================
set @name = "Consume Selectbox Equipment Jullian";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jullian_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Karis
-- =====================================================
set @name = "Consume Selectbox Equipment Karis";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Karmus
-- =====================================================
set @name = "Consume Selectbox Equipment Karmus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karmus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Lotus
-- =====================================================
set @name = "Consume Selectbox Equipment Lotus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Lotus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Luminius
-- =====================================================
set @name = "Consume Selectbox Equipment Luminius";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Luminius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Macus
-- =====================================================
set @name = "Consume Selectbox Equipment Macus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Macus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Morganis
-- =====================================================
set @name = "Consume Selectbox Equipment Morganis";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Morganis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Nimigazin
-- =====================================================
set @name = "Consume Selectbox Equipment Nimigazin";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nimigazin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Nova
-- =====================================================
set @name = "Consume Selectbox Equipment Nova";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nova_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Omonitus
-- =====================================================
set @name = "Consume Selectbox Equipment Omonitus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omonitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Omega
-- =====================================================
set @name = "Consume Selectbox Equipment Omega";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omega_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Parius
-- =====================================================
set @name = "Consume Selectbox Equipment Parius";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Parius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Pyros
-- =====================================================
set @name = "Consume Selectbox Equipment Pyros";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Pyros_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Qiyantus
-- =====================================================
set @name = "Consume Selectbox Equipment Qiyantus";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Qiyantus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Quasar
-- =====================================================
set @name = "Consume Selectbox Equipment Quasar";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Quasar_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Rainbow
-- =====================================================
set @name = "Consume Selectbox Equipment Rainbow";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Rainbow_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Redvenger
-- =====================================================
set @name = "Consume Selectbox Equipment Redvenger";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Redvenger_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Souls
-- =====================================================
set @name = "Consume Selectbox Equipment Souls";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Souls_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Syncroharon
-- =====================================================
set @name = "Consume Selectbox Equipment Syncroharon";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Syncroharon_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Tarian
-- =====================================================
set @name = "Consume Selectbox Equipment Tarian";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Tarian_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Teyric
-- =====================================================
set @name = "Consume Selectbox Equipment Teyric";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Teyric_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Uni
-- =====================================================
set @name = "Consume Selectbox Equipment Uni";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Uni_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Ultrion
-- =====================================================
set @name = "Consume Selectbox Equipment Ultrion";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ultrion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Varethion
-- =====================================================
set @name = "Consume Selectbox Equipment Varethion";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Varethion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Velmira
-- =====================================================
set @name = "Consume Selectbox Equipment Velmira";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Velmira_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Wenlithar
-- =====================================================
set @name = "Consume Selectbox Equipment Wenlithar";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wenlithar_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Wyrmora
-- =====================================================
set @name = "Consume Selectbox Equipment Wyrmora";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wyrmora_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Xaltheon
-- =====================================================
set @name = "Consume Selectbox Equipment Xaltheon";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xaltheon_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Xyralis
-- =====================================================
set @name = "Consume Selectbox Equipment Xyralis";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xyralis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Yloran
-- =====================================================
set @name = "Consume Selectbox Equipment Yloran";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yloran_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Yvarion
-- =====================================================
set @name = "Consume Selectbox Equipment Yvarion";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yvarion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Zodiac
-- =====================================================
set @name = "Consume Selectbox Equipment Zodiac";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zodiac_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Selectbox Equipment Zerox
-- =====================================================
set @name = "Consume Selectbox Equipment Zerox";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zerox_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Consume Guaranteedbox Equipment Amnitus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Amnitus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Amnitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Angelis
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Angelis";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Angelis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Bellion
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Bellion";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Bellion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Benzamin
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Benzamin";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Benzamin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Celestial
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Celestial";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Celestial_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Ceverus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Ceverus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ceverus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Delius
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Delius";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Delius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Domitius
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Domitius";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Domitius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Everlyn
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Everlyn";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Everlyn_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Extra
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Extra";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Extra_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Faltus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Faltus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Faltus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Fealan
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Fealan";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Fealan_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Gamma
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Gamma";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gamma_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Gem
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Gem";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gem_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Hagoro
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Hagoro";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hagoro_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Hakalite
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Hakalite";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hakalite_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Ignis
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Ignis";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ignis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Ivitus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Ivitus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ivitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Jorvan
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Jorvan";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jorvan_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Jullian
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Jullian";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jullian_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Karis
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Karis";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Karmus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Karmus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karmus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Lotus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Lotus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Lotus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Luminius
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Luminius";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Luminius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Macus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Macus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Macus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Morganis
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Morganis";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Morganis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Nimigazin
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Nimigazin";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nimigazin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Nova
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Nova";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nova_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Omonitus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Omonitus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omonitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Omega
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Omega";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omega_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Parius
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Parius";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Parius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Pyros
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Pyros";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Pyros_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Qiyantus
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Qiyantus";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Qiyantus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Quasar
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Quasar";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Quasar_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Rainbow
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Rainbow";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Rainbow_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Redvenger
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Redvenger";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Redvenger_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Souls
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Souls";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Souls_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Syncroharon
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Syncroharon";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Syncroharon_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Tarian
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Tarian";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Tarian_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Teyric
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Teyric";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Teyric_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Uni
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Uni";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Uni_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Ultrion
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Ultrion";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ultrion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Varethion
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Varethion";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Varethion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Velmira
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Velmira";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Velmira_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Wenlithar
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Wenlithar";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wenlithar_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Wyrmora
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Wyrmora";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wyrmora_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Xaltheon
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Xaltheon";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xaltheon_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Xyralis
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Xyralis";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xyralis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Yloran
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Yloran";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yloran_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Yvarion
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Yvarion";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yvarion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Zodiac
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Zodiac";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zodiac_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Consume Guaranteedbox Equipment Zerox
-- =====================================================
set @name = "Consume Guaranteedbox Equipment Zerox";
update items set chest_type = 'Guaranteedbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zerox_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Equipment Randombox Number 1
-- =====================================================
set @name = "Equipment Randombox Number 1";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 2
-- =====================================================
set @name = "Equipment Randombox Number 2";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 3
-- =====================================================
set @name = "Equipment Randombox Number 3";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 4
-- =====================================================
set @name = "Equipment Randombox Number 4";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 5
-- =====================================================
set @name = "Equipment Randombox Number 5";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 6
-- =====================================================
set @name = "Equipment Randombox Number 6";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 7
-- =====================================================
set @name = "Equipment Randombox Number 7";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Number 8
-- =====================================================
set @name = "Equipment Randombox Number 8";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Equipment Randombox Pickup 10
-- =====================================================
set @name = "Equipment Randombox Pickup 10";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    10, 20, 100
);

-- =====================================================
-- Equipment Randombox Pickup 100
-- =====================================================
set @name = "Equipment Randombox Pickup 100";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    100, 200, 100
);

-- =====================================================
-- Equipment Selectbox Pickup 10
-- =====================================================
set @name = "Equipment Selectbox Pickup 10";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    10, 10, 100
);

-- =====================================================
-- Equipment Selectbox Pickup 100
-- =====================================================
set @name = "Equipment Selectbox Pickup 100";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    100, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Consume Randombox Equipment SR
-- =====================================================
set @name = "Consume Randombox Equipment SR";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'SR',         -- rare = 'SSR'
    1, 1, 100
);


-- =====================================================
-- Consume Randombox Equipment SSR
-- =====================================================
set @name = "Consume Randombox Equipment SSR";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'SSR',         -- rare = 'SSR'
    1, 1, 100
);


-- =====================================================
-- Consume Randombox Equipment UR
-- =====================================================
set @name = "Consume Randombox Equipment UR";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL',         -- type: lấy tất cả
    'UR',         -- rare = 'SSR'
    1, 1, 100
);


-- ===================================================================================================================================================================================================

-- =====================================================
-- Equipment Selectbox Type A
-- =====================================================
set @name = "Equipment Selectbox Type A";
update items set chest_type = 'Selectbox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Amnitus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Angelis_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Bellion_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Benzamin_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Celestial_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ceverus_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Delius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Domitius_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Everlyn_Equipment',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 1, 100
);

-- =====================================================
-- Equipment Selectbox Type B
-- =====================================================
set @name = "Equipment Selectbox Type B";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Extra_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Faltus_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Fealan_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gamma_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Gem_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hagoro_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Hakalite_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ignis_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ivitus_Equipment', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Equipment Selectbox Type C
-- =====================================================
set @name = "Equipment Selectbox Type C";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jorvan_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Jullian_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karis_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Karmus_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Lotus_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Luminius_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Macus_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Morganis_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nimigazin_Equipment', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Equipment Selectbox Type D
-- =====================================================
set @name = "Equipment Selectbox Type D";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Nova_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omonitus_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Omega_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Parius_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Pyros_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Qiyantus_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Quasar_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Rainbow_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Redvenger_Equipment', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Equipment Selectbox Type E
-- =====================================================
set @name = "Equipment Selectbox Type E";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Souls_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Syncroharon_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Tarian_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Teyric_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Uni_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Ultrion_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Varethion_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Velmira_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wenlithar_Equipment', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Equipment Selectbox Type F
-- =====================================================
set @name = "Equipment Selectbox Type F";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Wyrmora_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xaltheon_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Xyralis_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yloran_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Yvarion_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zodiac_Equipment', 
    'ALL', 
    1, 1, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'Zerox_Equipment', 
    'ALL', 
    1, 1, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Archive Randombox
-- =====================================================
set @name = "Item Archive Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Archive Selectbox
-- =====================================================
set @name = "Item Archive Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Archive Guaranteedbox
-- =====================================================
set @name = "Item Archive Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Card Randombox
-- =====================================================
set @name = "Item Card Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Card', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Card Selectbox
-- =====================================================
set @name = "Item Card Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Card', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Card Guaranteedbox
-- =====================================================
set @name = "Item Card Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Card', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Capsule Randombox
-- =====================================================
set @name = "Item Capsule Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Capsule', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Capsule Selectbox
-- =====================================================
set @name = "Item Capsule Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Capsule', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Capsule Guaranteedbox
-- =====================================================
set @name = "Item Capsule Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Capsule', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Coupon Randombox
-- =====================================================
set @name = "Item Coupon Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Coupon', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Coupon Selectbox
-- =====================================================
set @name = "Item Coupon Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Coupon', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Coupon Guaranteedbox
-- =====================================================
set @name = "Item Coupon Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Coupon', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Crystal Randombox
-- =====================================================
set @name = "Item Crystal Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Crystal Selectbox
-- =====================================================
set @name = "Item Crystal Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Crystal Guaranteedbox
-- =====================================================
set @name = "Item Crystal Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Disc Randombox
-- =====================================================
set @name = "Item Disc Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Disc', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Disc Selectbox
-- =====================================================
set @name = "Item Disc Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Disc', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Disc Guaranteedbox
-- =====================================================
set @name = "Item Disc Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Disc', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Dust Randombox
-- =====================================================
set @name = "Item Dust Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Dust', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Dust Selectbox
-- =====================================================
set @name = "Item Dust Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Dust', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Dust Guaranteedbox
-- =====================================================
set @name = "Item Dust Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Dust', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Essence Randombox
-- =====================================================
set @name = "Item Essence Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Essence', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Essence Selectbox
-- =====================================================
set @name = "Item Essence Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Essence', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Essence Guaranteedbox
-- =====================================================
set @name = "Item Essence Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Essence', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Event Randombox
-- =====================================================
set @name = "Item Event Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Event', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Event Selectbox
-- =====================================================
set @name = "Item Event Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Event', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Event Guaranteedbox
-- =====================================================
set @name = "Item Event Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Event', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Exchange Randombox
-- =====================================================
set @name = "Item Exchange Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Exchange', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Exchange Selectbox
-- =====================================================
set @name = "Item Exchange Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Exchange', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Exchange Guaranteedbox
-- =====================================================
set @name = "Item Exchange Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Exchange', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Experience Randombox
-- =====================================================
set @name = "Item Experience Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Experience Selectbox
-- =====================================================
set @name = "Item Experience Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Experience Guaranteedbox
-- =====================================================
set @name = "Item Experience Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Fish Randombox
-- =====================================================
set @name = "Item Fish Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Fish', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Fish Selectbox
-- =====================================================
set @name = "Item Fish Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Fish', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Fish Guaranteedbox
-- =====================================================
set @name = "Item Fish Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Fish', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Fish A1 Guaranteedbox
-- =====================================================
set @name = "Item Fish A1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Fish', 
    'ALL', 
    10, 10, 100
);

-- =====================================================
-- Item Fish A2 Guaranteedbox
-- =====================================================
set @name = "Item Fish A2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Fish', 
    'ALL', 
    20, 20, 100
);

-- =====================================================
-- Item Gem Randombox
-- =====================================================
set @name = "Item Gem Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Gem', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Gem Selectbox
-- =====================================================
set @name = "Item Gem Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Gem', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Gem Guaranteedbox
-- =====================================================
set @name = "Item Gem Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Gem', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HICA Randombox
-- =====================================================
set @name = "Item HICA Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HICA Selectbox
-- =====================================================
set @name = "Item HICA Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HICA Guaranteedbox
-- =====================================================
set @name = "Item HICA Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HICB Randombox
-- =====================================================
set @name = "Item HICB Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HICB Selectbox
-- =====================================================
set @name = "Item HICB Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HICB Guaranteedbox
-- =====================================================
set @name = "Item HICB Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIDC Randombox
-- =====================================================
set @name = "Item HIDC Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HIDC Selectbox
-- =====================================================
set @name = "Item HIDC Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIDC Guaranteedbox
-- =====================================================
set @name = "Item HIDC Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIEN Randombox
-- =====================================================
set @name = "Item HIEN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HIEN Selectbox
-- =====================================================
set @name = "Item HIEN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIEN Guaranteedbox
-- =====================================================
set @name = "Item HIEN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIHN Randombox
-- =====================================================
set @name = "Item HIHN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HIHN Selectbox
-- =====================================================
set @name = "Item HIHN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIHN Guaranteedbox
-- =====================================================
set @name = "Item HIHN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIIN Randombox
-- =====================================================
set @name = "Item HIIN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HIIN Selectbox
-- =====================================================
set @name = "Item HIIN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIIN Guaranteedbox
-- =====================================================
set @name = "Item HIIN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIRN Randombox
-- =====================================================
set @name = "Item HIRN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HIRN Selectbox
-- =====================================================
set @name = "Item HIRN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HIRN Guaranteedbox
-- =====================================================
set @name = "Item HIRN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HISN Randombox
-- =====================================================
set @name = "Item HISN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HISN Selectbox
-- =====================================================
set @name = "Item HISN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HISN Guaranteedbox
-- =====================================================
set @name = "Item HISN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HITN Randombox
-- =====================================================
set @name = "Item HITN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item HITN Selectbox
-- =====================================================
set @name = "Item HITN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item HITN Guaranteedbox
-- =====================================================
set @name = "Item HITN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Imbuement Randombox
-- =====================================================
set @name = "Item Imbuement Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Imbuement', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Imbuement Selectbox
-- =====================================================
set @name = "Item Imbuement Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Imbuement', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Imbuement Guaranteedbox
-- =====================================================
set @name = "Item Imbuement Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Imbuement', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Ingredients Randombox
-- =====================================================
set @name = "Item Ingredients Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ingredients', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Ingredients Selectbox
-- =====================================================
set @name = "Item Ingredients Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ingredients', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Ingredients Guaranteedbox
-- =====================================================
set @name = "Item Ingredients Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ingredients', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Key Randombox
-- =====================================================
set @name = "Item Key Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Key', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Key Selectbox
-- =====================================================
set @name = "Item Key Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Key', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Key Guaranteedbox
-- =====================================================
set @name = "Item Key Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Key', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Matrix Randombox
-- =====================================================
set @name = "Item Matrix Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Matrix', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Matrix Selectbox
-- =====================================================
set @name = "Item Matrix Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Matrix', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Matrix Guaranteedbox
-- =====================================================
set @name = "Item Matrix Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Matrix', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Mineral Randombox
-- =====================================================
set @name = "Item Mineral Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Mineral', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Mineral Selectbox
-- =====================================================
set @name = "Item Mineral Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Mineral', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Mineral Guaranteedbox
-- =====================================================
set @name = "Item Mineral Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Mineral', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Module Randombox
-- =====================================================
set @name = "Item Module Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Module Selectbox
-- =====================================================
set @name = "Item Module Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Module Guaranteedbox
-- =====================================================
set @name = "Item Module Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Orb Randombox
-- =====================================================
set @name = "Item Orb Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Orb', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Orb Selectbox
-- =====================================================
set @name = "Item Orb Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Orb', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Orb Guaranteedbox
-- =====================================================
set @name = "Item Orb Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Orb', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Painting Randombox
-- =====================================================
set @name = "Item Painting Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Painting', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Painting Selectbox
-- =====================================================
set @name = "Item Painting Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Painting', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Painting Guaranteedbox
-- =====================================================
set @name = "Item Painting Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Painting', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Potion Randombox
-- =====================================================
set @name = "Item Potion Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Potion', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Potion Selectbox
-- =====================================================
set @name = "Item Potion Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Potion', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Potion Guaranteedbox
-- =====================================================
set @name = "Item Potion Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Potion', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Bag Randombox
-- =====================================================
set @name = "Item Bag Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Bag', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Bag Selectbox
-- =====================================================
set @name = "Item Bag Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Bag', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Bag Guaranteedbox
-- =====================================================
set @name = "Item Bag Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Bag', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Product Randombox
-- =====================================================
set @name = "Item Product Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Product', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Product Selectbox
-- =====================================================
set @name = "Item Product Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Product', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Product Guaranteedbox
-- =====================================================
set @name = "Item Product Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Product', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Realm Randombox
-- =====================================================
set @name = "Item Realm Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Realm', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Realm Selectbox
-- =====================================================
set @name = "Item Realm Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Realm', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Realm Guaranteedbox
-- =====================================================
set @name = "Item Realm Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Realm', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Seed Randombox
-- =====================================================
set @name = "Item Seed Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Seed', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Seed Selectbox
-- =====================================================
set @name = "Item Seed Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Seed', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Seed Guaranteedbox
-- =====================================================
set @name = "Item Seed Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Seed', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Shard Randombox
-- =====================================================
set @name = "Item Shard Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Shard', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Shard Selectbox
-- =====================================================
set @name = "Item Shard Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Shard', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Shard Guaranteedbox
-- =====================================================
set @name = "Item Shard Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Shard', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Soulstone Randombox
-- =====================================================
set @name = "Item Soulstone Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Soulstone', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Soulstone Selectbox
-- =====================================================
set @name = "Item Soulstone Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Soulstone', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Soulstone Guaranteedbox
-- =====================================================
set @name = "Item Soulstone Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Soulstone', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item SSWN Randombox
-- =====================================================
set @name = "Item SSWN Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item SSWN Selectbox
-- =====================================================
set @name = "Item SSWN Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item SSWN Guaranteedbox
-- =====================================================
set @name = "Item SSWN Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Ticket Randombox
-- =====================================================
set @name = "Item Ticket Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ticket', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Ticket Selectbox
-- =====================================================
set @name = "Item Ticket Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ticket', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Ticket Guaranteedbox
-- =====================================================
set @name = "Item Ticket Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ticket', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Token Randombox
-- =====================================================
set @name = "Item Token Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Token', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Token Selectbox
-- =====================================================
set @name = "Item Token Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Token', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Token Guaranteedbox
-- =====================================================
set @name = "Item Token Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Token', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Universe Randombox
-- =====================================================
set @name = "Item Universe Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Universe Selectbox
-- =====================================================
set @name = "Item Universe Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Universe Guaranteedbox
-- =====================================================
set @name = "Item Universe Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Upgrade Randombox
-- =====================================================
set @name = "Item Upgrade Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Upgrade Selectbox
-- =====================================================
set @name = "Item Upgrade Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Upgrade Guaranteedbox
-- =====================================================
set @name = "Item Upgrade Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Voucher Randombox
-- =====================================================
set @name = "Item Voucher Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Voucher', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Voucher Selectbox
-- =====================================================
set @name = "Item Voucher Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Voucher', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Voucher Guaranteedbox
-- =====================================================
set @name = "Item Voucher Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Voucher', 
    'ALL', 
    1, 1, 100
);

-- =====================================================
-- Item Ingredients Legendary Guaranteedbox
-- =====================================================
set @name = "Item Ingredients Legendary Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Ingredients', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Crash Crystal Legendary Guaranteedbox
-- =====================================================
set @name = "Item Crash Crystal Legendary Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Crash Crystal Guaranteedbox
-- =====================================================
set @name = "Item Crash Crystal Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Crash Crystal Randombox
-- =====================================================
set @name = "Item Crash Crystal Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Crash Crystal Selectbox
-- =====================================================
set @name = "Item Crash Crystal Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Crystal Legendary Guaranteedbox
-- =====================================================
set @name = "Item Crystal Legendary Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Crystal', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Fish Legendary Guaranteedbox
-- =====================================================
set @name = "Item Fish Legendary Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Fish', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Item Painting Legendary Guaranteedbox
-- =====================================================
set @name = "Item Painting Legendary Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Painting', 
    'ALL', 
    100, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Legendary Randombox Type A
-- =====================================================
set @name = "Legendary Randombox Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 1000, 100
);

-- =====================================================
-- Legendary Randombox Type B
-- =====================================================
set @name = "Legendary Randombox Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 1000, 100
);

-- =====================================================
-- Legendary Randombox Type C
-- =====================================================
set @name = "Legendary Randombox Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 1000, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Consume Randombox Item LG
-- =====================================================
set @name = "Consume Randombox Item LG";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Item MR
-- =====================================================
set @name = "Consume Randombox Item MR";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Item R
-- =====================================================
set @name = "Consume Randombox Item R";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Item SR
-- =====================================================
set @name = "Consume Randombox Item SR";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Item SSR
-- =====================================================
set @name = "Consume Randombox Item SSR";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Item UR
-- =====================================================
set @name = "Consume Randombox Item UR";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Material LG Randombox Number 1
-- =====================================================
set @name = "Item Material LG Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material LG Randombox Number 2
-- =====================================================
set @name = "Item Material LG Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material LG Randombox Number 3
-- =====================================================
set @name = "Item Material LG Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material LG Randombox Number 4
-- =====================================================
set @name = "Item Material LG Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material MR Randombox Number 1
-- =====================================================
set @name = "Item Material MR Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material MR Randombox Number 2
-- =====================================================
set @name = "Item Material MR Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material MR Randombox Number 3
-- =====================================================
set @name = "Item Material MR Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material MR Randombox Number 4
-- =====================================================
set @name = "Item Material MR Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material R Randombox Number 1
-- =====================================================
set @name = "Item Material R Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material R Randombox Number 2
-- =====================================================
set @name = "Item Material R Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material R Randombox Number 3
-- =====================================================
set @name = "Item Material R Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material R Randombox Number 4
-- =====================================================
set @name = "Item Material R Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SR Randombox Number 1
-- =====================================================
set @name = "Item Material SR Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SR Randombox Number 2
-- =====================================================
set @name = "Item Material SR Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SR Randombox Number 3
-- =====================================================
set @name = "Item Material SR Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SR Randombox Number 4
-- =====================================================
set @name = "Item Material SR Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SSR Randombox Number 1
-- =====================================================
set @name = "Item Material SSR Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SSR Randombox Number 2
-- =====================================================
set @name = "Item Material SSR Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SSR Randombox Number 3
-- =====================================================
set @name = "Item Material SSR Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material SSR Randombox Number 4
-- =====================================================
set @name = "Item Material SSR Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material UR Randombox Number 1
-- =====================================================
set @name = "Item Material UR Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material UR Randombox Number 2
-- =====================================================
set @name = "Item Material UR Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material UR Randombox Number 3
-- =====================================================
set @name = "Item Material UR Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Item Material UR Randombox Number 4
-- =====================================================
set @name = "Item Material UR Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Pyramid Achievement Selectbox
-- =====================================================
set @name = "Pyramid Achievement Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'achievements', 
    'ACHIEVEMENTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Alchemy Selectbox
-- =====================================================
set @name = "Pyramid Alchemy Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'alchemies', 
    'ALCHEMIES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Architecture Selectbox
-- =====================================================
set @name = "Pyramid Architecture Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'architectures', 
    'ARCHITECTURES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Artifact Selectbox
-- =====================================================
set @name = "Pyramid Artifact Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artifacts', 
    'ARTIFACTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Artwork Selectbox
-- =====================================================
set @name = "Pyramid Artwork Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'artworks', 
    'ARTWORKS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Avatar Selectbox
-- =====================================================
set @name = "Pyramid Avatar Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'avatars', 
    'AVATARS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Badge Selectbox
-- =====================================================
set @name = "Pyramid Badge Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'badges', 
    'BADGES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Beverage Selectbox
-- =====================================================
set @name = "Pyramid Beverage Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'beverages', 
    'BEVERAGES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Book Selectbox
-- =====================================================
set @name = "Pyramid Book Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'books', 
    'BOOKS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Border Selectbox
-- =====================================================
set @name = "Pyramid Border Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'borders', 
    'BORDERS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Building Selectbox
-- =====================================================
set @name = "Pyramid Building Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'buildings', 
    'BUILDINGS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Admiral Selectbox
-- =====================================================
set @name = "Pyramid Card Admiral Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_admirals', 
    'CARD_ADMIRALS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Captain Selectbox
-- =====================================================
set @name = "Pyramid Card Captain Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_captains', 
    'CARD_CAPTAINS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Colonel Selectbox
-- =====================================================
set @name = "Pyramid Card Colonel Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_colonels', 
    'CARD_COLONELS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card General Selectbox
-- =====================================================
set @name = "Pyramid Card General Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_generals', 
    'CARD_GENERALS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Hero Selectbox
-- =====================================================
set @name = "Pyramid Card Hero Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_heroes', 
    'CARD_HEROES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Life Selectbox
-- =====================================================
set @name = "Pyramid Card Life Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_lives', 
    'CARD_LIVES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Military Selectbox
-- =====================================================
set @name = "Pyramid Card Military Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_militaries', 
    'CARD_MILITARIES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Monster Selectbox
-- =====================================================
set @name = "Pyramid Card Monster Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_monsters', 
    'CARD_MONSTERS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Soldier Selectbox
-- =====================================================
set @name = "Pyramid Card Soldier Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_soldiers', 
    'CARD_SOLDIERS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Card Spell Selectbox
-- =====================================================
set @name = "Pyramid Card Spell Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'card_spells', 
    'CARD_SPELLS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Collaboration Equipment Selectbox
-- =====================================================
set @name = "Pyramid Collaboration Equipment Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaboration_equipments', 
    'COLLABORATION_EQUIPMENTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Collaboration Selectbox
-- =====================================================
set @name = "Pyramid Collaboration Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'collaborations', 
    'COLLABORATIONS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Core Selectbox
-- =====================================================
set @name = "Pyramid Core Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'cores', 
    'CORES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Emoji Selectbox
-- =====================================================
set @name = "Pyramid Emoji Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'emojis', 
    'EMOJIS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Equipment Selectbox
-- =====================================================
set @name = "Pyramid Equipment Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Fashion Selectbox
-- =====================================================
set @name = "Pyramid Fashion Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'fashions', 
    'FASHIONS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Food Selectbox
-- =====================================================
set @name = "Pyramid Food Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'foods', 
    'FOODS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Forge Selectbox
-- =====================================================
set @name = "Pyramid Forge Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'forges', 
    'FORGES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Furniture Selectbox
-- =====================================================
set @name = "Pyramid Furniture Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'furnitures', 
    'FURNITURES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Magic Formation Circle Selectbox
-- =====================================================
set @name = "Pyramid Magic Formation Circle Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'magic_formation_circles', 
    'MAGIC_FORMATION_CIRCLES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Mecha Beast Selectbox
-- =====================================================
set @name = "Pyramid Mecha Beast Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'mecha_beasts', 
    'MECHA_BEASTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Medal Selectbox
-- =====================================================
set @name = "Pyramid Medal Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'medals', 
    'MEDALS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Pet Selectbox
-- =====================================================
set @name = "Pyramid Pet Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'pets', 
    'PETS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Plant Selectbox
-- =====================================================
set @name = "Pyramid Plant Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'plants', 
    'PLANTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Puppet Selectbox
-- =====================================================
set @name = "Pyramid Puppet Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'puppets', 
    'PUPPETS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Relic Selectbox
-- =====================================================
set @name = "Pyramid Relic Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'relics', 
    'RELICS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Robot Selectbox
-- =====================================================
set @name = "Pyramid Robot Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'robots', 
    'ROBOTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Rune Selectbox
-- =====================================================
set @name = "Pyramid Rune Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'runes', 
    'RUNES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Skill Selectbox
-- =====================================================
set @name = "Pyramid Skill Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Spirit Beast Selectbox
-- =====================================================
set @name = "Pyramid Spirit Beast Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_beasts', 
    'SPIRIT_BEASTS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Spirit Card Selectbox
-- =====================================================
set @name = "Pyramid Spirit Card Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'spirit_cards', 
    'SPIRIT_CARDS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Symbol Selectbox
-- =====================================================
set @name = "Pyramid Symbol Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'symbols', 
    'SYMBOLS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Talisman Selectbox
-- =====================================================
set @name = "Pyramid Talisman Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'talismans', 
    'TALISMANS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Technology Selectbox
-- =====================================================
set @name = "Pyramid Technology Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'technologies', 
    'TECHNOLOGIES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Title Selectbox
-- =====================================================
set @name = "Pyramid Title Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'titles', 
    'TITLES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Vehicle Selectbox
-- =====================================================
set @name = "Pyramid Vehicle Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'vehicles', 
    'VEHICLES', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Weapon Selectbox
-- =====================================================
set @name = "Pyramid Weapon Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'weapons', 
    'WEAPONS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- Pyramid Outfit Selectbox
-- =====================================================
set @name = "Pyramid Outfit Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'outfits', 
    'OUTFITS', 
    'ALL', 
    'ALL', 
    5, 5, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- LV05 Guide Subsidy
-- =====================================================
set @name = "LV05 Guide Subsidy";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- LV10 Guide Subsidy
-- =====================================================
set @name = "LV10 Guide Subsidy";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    10, 10, 100
);

-- =====================================================
-- LV15 Guide Subsidy
-- =====================================================
set @name = "LV15 Guide Subsidy";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    15, 15, 100
);

-- =====================================================
-- LV20 Guide Subsidy
-- =====================================================
set @name = "LV20 Guide Subsidy";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    20, 20, 100
);

-- =====================================================
-- LV25 Guide Subsidy
-- =====================================================
set @name = "LV25 Guide Subsidy";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    25, 25, 100
);

-- =====================================================
-- LV30 Guide Subsidy
-- =====================================================
set @name = "LV30 Guide Subsidy";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    30, 30, 100
);

-- =====================================================
-- LV05 Support Set
-- =====================================================
set @name = "LV05 Support Set";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    5, 5, 100
);

-- =====================================================
-- LV10 Support Set
-- =====================================================
set @name = "LV10 Support Set";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    10, 10, 100
);

-- =====================================================
-- LV15 Support Set
-- =====================================================
set @name = "LV15 Support Set";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    15, 15, 100
);

-- =====================================================
-- LV20 Support Set
-- =====================================================
set @name = "LV20 Support Set";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    20, 20, 100
);

-- =====================================================
-- LV25 Support Set
-- =====================================================
set @name = "LV25 Support Set";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    25, 25, 100
);

-- =====================================================
-- LV30 Support Set
-- =====================================================
set @name = "LV30 Support Set";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    30, 30, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Lunar New Year Randombox 1
-- =====================================================
set @name = "Lunar New Year Randombox 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Lunar New Year Randombox 2
-- =====================================================
set @name = "Lunar New Year Randombox 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Lunar New Year Randombox 3
-- =====================================================
set @name = "Lunar New Year Randombox 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Lunar New Year Randombox 4
-- =====================================================
set @name = "Lunar New Year Randombox 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Lunar New Year Randombox 5
-- =====================================================
set @name = "Lunar New Year Randombox 5";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Lunar New Year Selectbox
-- =====================================================
set @name = "Lunar New Year Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Material Randombox Type A
-- =====================================================
set @name = "Material Randombox Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 50, 100
);

-- =====================================================
-- Material Randombox Type B
-- =====================================================
set @name = "Material Randombox Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 50, 100
);

-- =====================================================
-- Material Randombox Type C
-- =====================================================
set @name = "Material Randombox Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 50, 100
);

-- =====================================================
-- Material Randombox Type D
-- =====================================================
set @name = "Material Randombox Type D";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 50, 100
);

-- =====================================================
-- Material Randombox Type E
-- =====================================================
set @name = "Material Randombox Type E";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 50, 100
);

-- =====================================================
-- Material Randombox Type F
-- =====================================================
set @name = "Material Randombox Type F";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Matrix Deep Supply Chest
-- =====================================================
set @name = "Matrix Deep Supply Chest";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Matrix', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Matrix Regular Supply Chest
-- =====================================================
set @name = "Matrix Regular Supply Chest";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Matrix', 
    'ALL', 
    10, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Operation Ashring Supplies
-- =====================================================
set @name = "Operation Ashring Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Barrenland Supplies
-- =====================================================
set @name = "Operation Barrenland Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Basepoint Supplies
-- =====================================================
set @name = "Operation Basepoint Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Blade Supplies
-- =====================================================
set @name = "Operation Blade Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Cinder Supplies
-- =====================================================
set @name = "Operation Cinder Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Dawnseeker Supplies
-- =====================================================
set @name = "Operation Dawnseeker Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Deepness Supplies
-- =====================================================
set @name = "Operation Deepness Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Fake Waves Supplies
-- =====================================================
set @name = "Operation Fake Waves Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Lead Seal Supplies
-- =====================================================
set @name = "Operation Lead Seal Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Pine Soot Supplies
-- =====================================================
set @name = "Operation Pine Soot Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Pyrite Supplies
-- =====================================================
set @name = "Operation Pyrite Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Mineral', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Spectrum Supplies
-- =====================================================
set @name = "Operation Spectrum Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Operation Wild Scales Supplies
-- =====================================================
set @name = "Operation Wild Scales Supplies";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    100, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Mid-Autumn Festival Randombox 1
-- =====================================================
set @name = "Mid-Autumn Festival Randombox 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Mid-Autumn Festival Randombox 2
-- =====================================================
set @name = "Mid-Autumn Festival Randombox 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Mid-Autumn Festival Randombox 3
-- =====================================================
set @name = "Mid-Autumn Festival Randombox 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Mid-Autumn Festival Randombox 4
-- =====================================================
set @name = "Mid-Autumn Festival Randombox 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Mid-Autumn Festival Randombox 5
-- =====================================================
set @name = "Mid-Autumn Festival Randombox 5";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Mid-Autumn Festival Randombox 6
-- =====================================================
set @name = "Mid-Autumn Festival Randombox 6";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Mystery Randombox 1
-- =====================================================
set @name = "Mystery Randombox 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Mystery Randombox 2
-- =====================================================
set @name = "Mystery Randombox 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Nightmare A1 Randombox
-- =====================================================
set @name = "Nightmare A1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    10, 100, 100
);

-- =====================================================
-- Nightmare A2 Randombox
-- =====================================================
set @name = "Nightmare A2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    100, 200, 100
);

-- =====================================================
-- Nightmare A3 Randombox
-- =====================================================
set @name = "Nightmare A3 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    200, 500, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Royal Number 1 Guaranteedbox
-- =====================================================
set @name = "Royal Number 1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Royal Number 2 Guaranteedbox
-- =====================================================
set @name = "Royal Number 2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Royal Number 3 Guaranteedbox
-- =====================================================
set @name = "Royal Number 3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Royal Number 4 Guaranteedbox
-- =====================================================
set @name = "Royal Number 4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Royal Number 5 Guaranteedbox
-- =====================================================
set @name = "Royal Number 5 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Royal Number 6 Guaranteedbox
-- =====================================================
set @name = "Royal Number 6 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Royal Number 7 Guaranteedbox
-- =====================================================
set @name = "Royal Number 7 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Skill Caster Randombox
-- =====================================================
set @name = "Skill Caster Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Caster', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Caster Selectbox
-- =====================================================
set @name = "Skill Caster Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Caster', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Caster Guaranteedbox
-- =====================================================
set @name = "Skill Caster Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Caster', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Defender Randombox
-- =====================================================
set @name = "Skill Defender Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Defender', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Defender Selectbox
-- =====================================================
set @name = "Skill Defender Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Defender', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Defender Guaranteedbox
-- =====================================================
set @name = "Skill Defender Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Defender', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Guard Randombox
-- =====================================================
set @name = "Skill Guard Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Guard', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Guard Selectbox
-- =====================================================
set @name = "Skill Guard Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Guard', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Guard Guaranteedbox
-- =====================================================
set @name = "Skill Guard Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Guard', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Medic Randombox
-- =====================================================
set @name = "Skill Medic Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Medic', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Medic Selectbox
-- =====================================================
set @name = "Skill Medic Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Medic', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Medic Guaranteedbox
-- =====================================================
set @name = "Skill Medic Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Medic', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Sniper Randombox
-- =====================================================
set @name = "Skill Sniper Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Sniper', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Sniper Selectbox
-- =====================================================
set @name = "Skill Sniper Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Sniper', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Sniper Guaranteedbox
-- =====================================================
set @name = "Skill Sniper Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Sniper', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Specialist Randombox
-- =====================================================
set @name = "Skill Specialist Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Specialist', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Specialist Selectbox
-- =====================================================
set @name = "Skill Specialist Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Specialist', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Specialist Guaranteedbox
-- =====================================================
set @name = "Skill Specialist Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Specialist', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Supporter Randombox
-- =====================================================
set @name = "Skill Supporter Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Supporter', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Supporter Selectbox
-- =====================================================
set @name = "Skill Supporter Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Supporter', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Supporter Guaranteedbox
-- =====================================================
set @name = "Skill Supporter Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Supporter', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Vanguard Randombox
-- =====================================================
set @name = "Skill Vanguard Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Vanguard', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Vanguard Selectbox
-- =====================================================
set @name = "Skill Vanguard Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Vanguard', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Skill Vanguard Guaranteedbox
-- =====================================================
set @name = "Skill Vanguard Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'skills', 
    'SKILLS', 
    'Vanguard', 
    'ALL', 
    100, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Super Legendary Level 1 Randombox
-- =====================================================
set @name = "Super Legendary Level 1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    10, 20, 100
);

-- =====================================================
-- Super Legendary Level 2 Randombox
-- =====================================================
set @name = "Super Legendary Level 2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    20, 50, 100
);

-- =====================================================
-- Super Legendary Level 3 Randombox
-- =====================================================
set @name = "Super Legendary Level 3 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 100, 100
);

-- =====================================================
-- Super Legendary Level 4 Randombox
-- =====================================================
set @name = "Super Legendary Level 4 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    100, 200, 100
);

-- =====================================================
-- Super Legendary Level 5 Randombox
-- =====================================================
set @name = "Super Legendary Level 5 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    200, 500, 100
);

-- =====================================================
-- Super Legendary Level 6 Randombox
-- =====================================================
set @name = "Super Legendary Level 6 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    500, 1000, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Supply Support Chest
-- =====================================================
set @name = "Supply Support Chest";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    10, 10, 100
);

-- =====================================================
-- Supply Synthetic Chest Lv1
-- =====================================================
set @name = "Supply Synthetic Chest Lv1";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    20, 20, 100
);

-- =====================================================
-- Supply Synthetic Chest Lv2
-- =====================================================
set @name = "Supply Synthetic Chest Lv2";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Supply Synthetic Chest Lv3
-- =====================================================
set @name = "Supply Synthetic Chest Lv3";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Experience', 
    'ALL', 
    100, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Synthetic Reverie Normal Selectbox
-- =====================================================
set @name = "Synthetic Reverie Normal Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Synthetic Reverie Rare Selectbox
-- =====================================================
set @name = "Synthetic Reverie Rare Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    200, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    200, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    200, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    200, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    200, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    200, 200, 100
);

-- =====================================================
-- Synthetic Reverie Ultimate Selectbox
-- =====================================================
set @name = "Synthetic Reverie Ultimate Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    500, 500, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    500, 500, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    500, 500, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    500, 500, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    500, 500, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    500, 500, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Ultimate Randombox
-- =====================================================
set @name = "Ultimate Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 200, 100
);

-- =====================================================
-- Ultra Rare Randombox Type A
-- =====================================================
set @name = "Ultra Rare Randombox Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 200, 100
);

-- =====================================================
-- Ultra Rare Randombox Type B
-- =====================================================
set @name = "Ultra Rare Randombox Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 200, 100
);

-- =====================================================
-- Ultra Rare Randombox Type C
-- =====================================================
set @name = "Ultra Rare Randombox Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 200, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 200, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- VIP Number 1 Guaranteedbox
-- =====================================================
set @name = "VIP Number 1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1000, 1000, 100
);

-- =====================================================
-- VIP Number 2 Guaranteedbox
-- =====================================================
set @name = "VIP Number 2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1000, 1000, 100
);

-- =====================================================
-- VIP Number 3 Guaranteedbox
-- =====================================================
set @name = "VIP Number 3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1000, 1000, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Prime Synthetic Chest Lv1
-- =====================================================
set @name = "Prime Synthetic Chest Lv1";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    10, 10, 100
);

-- =====================================================
-- Prime Synthetic Chest Lv2
-- =====================================================
set @name = "Prime Synthetic Chest Lv2";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    100, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    100, 100, 100
);

-- =====================================================
-- Prime Synthetic Chest Lv3
-- =====================================================
set @name = "Prime Synthetic Chest Lv3";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1000, 1000, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1000, 1000, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Mystery Randombox Number 1
-- =====================================================
set @name = "Item Mystery Randombox Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Item Mystery Randombox Number 2
-- =====================================================
set @name = "Item Mystery Randombox Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Item Mystery Randombox Number 3
-- =====================================================
set @name = "Item Mystery Randombox Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Item Mystery Randombox Number 4
-- =====================================================
set @name = "Item Mystery Randombox Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-R', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-SSR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-UR', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-LG', 
    'ALL', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Material-MR', 
    'ALL', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Breakthrough Randombox A
-- =====================================================
set @name = "Item Breakthrough Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Limit Break', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Limit Break', 
    1, 100, 100
);

-- =====================================================
-- Item Breakthrough Randombox B
-- =====================================================
set @name = "Item Breakthrough Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Limit Break', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Limit Break', 
    1, 100, 100
);

-- =====================================================
-- Item Breakthrough Randombox C
-- =====================================================
set @name = "Item Breakthrough Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Limit Break', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Limit Break', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Awakening Randombox A
-- =====================================================
set @name = "Item Awakening Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Awakening', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Awakening', 
    1, 100, 100
);

-- =====================================================
-- Item Awakening Randombox B
-- =====================================================
set @name = "Item Awakening Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Awakening', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Awakening', 
    1, 100, 100
);

-- =====================================================
-- Item Awakening Randombox C
-- =====================================================
set @name = "Item Awakening Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Awakening', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Awakening', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Ascension Randombox A
-- =====================================================
set @name = "Item Ascension Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Ascension', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Ascension', 
    1, 100, 100
);

-- =====================================================
-- Item Ascension Randombox B
-- =====================================================
set @name = "Item Ascension Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Ascension', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Ascension', 
    1, 100, 100
);

-- =====================================================
-- Item Ascension Randombox C
-- =====================================================
set @name = "Item Ascension Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Ascension', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Ascension', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Resonance Randombox A
-- =====================================================
set @name = "Item Resonance Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Resonance', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Resonance', 
    1, 100, 100
);

-- =====================================================
-- Item Resonance Randombox B
-- =====================================================
set @name = "Item Resonance Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Resonance', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Resonance', 
    1, 100, 100
);

-- =====================================================
-- Item Resonance Randombox C
-- =====================================================
set @name = "Item Resonance Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Resonance', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Resonance', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Enhancement Randombox A
-- =====================================================
set @name = "Item Enhancement Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Enhancement', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Enhancement', 
    1, 100, 100
);

-- =====================================================
-- Item Enhancement Randombox B
-- =====================================================
set @name = "Item Enhancement Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Enhancement', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Enhancement', 
    1, 100, 100
);

-- =====================================================
-- Item Enhancement Randombox C
-- =====================================================
set @name = "Item Enhancement Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Enhancement', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Enhancement', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Refinement Randombox A
-- =====================================================
set @name = "Item Refinement Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Refinement', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Refinement', 
    1, 100, 100
);

-- =====================================================
-- Item Refinement Randombox B
-- =====================================================
set @name = "Item Refinement Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Refinement', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Refinement', 
    1, 100, 100
);

-- =====================================================
-- Item Refinement Randombox C
-- =====================================================
set @name = "Item Refinement Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Refinement', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Refinement', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Evolution Randombox A
-- =====================================================
set @name = "Item Evolution Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Evolution', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Evolution', 
    1, 100, 100
);

-- =====================================================
-- Item Evolution Randombox B
-- =====================================================
set @name = "Item Evolution Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Evolution', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Evolution', 
    1, 100, 100
);

-- =====================================================
-- Item Evolution Randombox C
-- =====================================================
set @name = "Item Evolution Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Evolution', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Evolution', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Apotheosis Randombox A
-- =====================================================
set @name = "Item Apotheosis Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Apotheosis', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Apotheosis', 
    1, 100, 100
);

-- =====================================================
-- Item Apotheosis Randombox B
-- =====================================================
set @name = "Item Apotheosis Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Apotheosis', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Apotheosis', 
    1, 100, 100
);

-- =====================================================
-- Item Apotheosis Randombox C
-- =====================================================
set @name = "Item Apotheosis Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Apotheosis', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Apotheosis', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Engraving Randombox A
-- =====================================================
set @name = "Item Engraving Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Engraving', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Engraving', 
    1, 100, 100
);

-- =====================================================
-- Item Engraving Randombox B
-- =====================================================
set @name = "Item Engraving Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Engraving', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Engraving', 
    1, 100, 100
);

-- =====================================================
-- Item Engraving Randombox C
-- =====================================================
set @name = "Item Engraving Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Engraving', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Engraving', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Sanctification Randombox A
-- =====================================================
set @name = "Item Sanctification Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Sanctification', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Sanctification', 
    1, 100, 100
);

-- =====================================================
-- Item Sanctification Randombox B
-- =====================================================
set @name = "Item Sanctification Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Sanctification', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Sanctification', 
    1, 100, 100
);

-- =====================================================
-- Item Sanctification Randombox C
-- =====================================================
set @name = "Item Sanctification Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Sanctification', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Sanctification', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Synchronization Randombox A
-- =====================================================
set @name = "Item Synchronization Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Synchronization', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Synchronization', 
    1, 100, 100
);

-- =====================================================
-- Item Synchronization Randombox B
-- =====================================================
set @name = "Item Synchronization Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Synchronization', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Synchronization', 
    1, 100, 100
);

-- =====================================================
-- Item Synchronization Randombox C
-- =====================================================
set @name = "Item Synchronization Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Synchronization', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Synchronization', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Item Integration Randombox A
-- =====================================================
set @name = "Item Integration Randombox A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Integration', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Integration', 
    1, 100, 100
);

-- =====================================================
-- Item Integration Randombox B
-- =====================================================
set @name = "Item Integration Randombox B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Integration', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Integration', 
    1, 100, 100
);

-- =====================================================
-- Item Integration Randombox C
-- =====================================================
set @name = "Item Integration Randombox C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Module', 
    'ALL', 
    'Integration', 
    1, 100, 100
);

CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Upgrade', 
    'ALL', 
    'Integration', 
    1, 100, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- GiftBox 1
-- =====================================================
set @name = "GiftBox 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Biyoca
-- =====================================================
set @name = "GiftBox 1 Event Biyoca";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Charolic Type A
-- =====================================================
set @name = "GiftBox 1 Event Charolic Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Charolic Type B
-- =====================================================
set @name = "GiftBox 1 Event Charolic Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Cheeta
-- =====================================================
set @name = "GiftBox 1 Event Cheeta";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Clukay Type A
-- =====================================================
set @name = "GiftBox 1 Event Clukay Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Clukay Type B
-- =====================================================
set @name = "GiftBox 1 Event Clukay Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Colphne Type A
-- =====================================================
set @name = "GiftBox 1 Event Colphne Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Colphne Type B
-- =====================================================
set @name = "GiftBox 1 Event Colphne Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Daiyan
-- =====================================================
set @name = "GiftBox 1 Event Daiyan";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Faye
-- =====================================================
set @name = "GiftBox 1 Event Faye";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Florence
-- =====================================================
set @name = "GiftBox 1 Event Florence";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Groza Type A
-- =====================================================
set @name = "GiftBox 1 Event Groza Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Groza Type B
-- =====================================================
set @name = "GiftBox 1 Event Groza Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Groza Type C
-- =====================================================
set @name = "GiftBox 1 Event Groza Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Lene Type A
-- =====================================================
set @name = "GiftBox 1 Event Lene Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Lenna Type B
-- =====================================================
set @name = "GiftBox 1 Event Lenna Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Lenna Type C
-- =====================================================
set @name = "GiftBox 1 Event Lenna Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Leva
-- =====================================================
set @name = "GiftBox 1 Event Leva";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Lind
-- =====================================================
set @name = "GiftBox 1 Event Lind";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Lotta
-- =====================================================
set @name = "GiftBox 1 Event Lotta";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Macqiato Type A
-- =====================================================
set @name = "GiftBox 1 Event Macqiato Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Macqiato Type B
-- =====================================================
set @name = "GiftBox 1 Event Macqiato Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Mosinnagant
-- =====================================================
set @name = "GiftBox 1 Event Mosinnagant";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Nagant
-- =====================================================
set @name = "GiftBox 1 Event Nagant";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Nemesis Type A
-- =====================================================
set @name = "GiftBox 1 Event Nemesis Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Nemesis Type B
-- =====================================================
set @name = "GiftBox 1 Event Nemesis Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Nemesis Type C
-- =====================================================
set @name = "GiftBox 1 Event Nemesis Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Nikketa
-- =====================================================
set @name = "GiftBox 1 Event Nikketa";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Peritya Type A
-- =====================================================
set @name = "GiftBox 1 Event Peritya Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Peritya Type B
-- =====================================================
set @name = "GiftBox 1 Event Peritya Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Qiongjiu
-- =====================================================
set @name = "GiftBox 1 Event Qiongjiu";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Robella
-- =====================================================
set @name = "GiftBox 1 Event Robella";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Sabrina
-- =====================================================
set @name = "GiftBox 1 Event Sabrina";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Sharkry
-- =====================================================
set @name = "GiftBox 1 Event Sharkry";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Springfield
-- =====================================================
set @name = "GiftBox 1 Event Springfield";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Suomi
-- =====================================================
set @name = "GiftBox 1 Event Suomi";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Tololo
-- =====================================================
set @name = "GiftBox 1 Event Tololo";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Vector Type A
-- =====================================================
set @name = "GiftBox 1 Event Vector Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Vector Type B
-- =====================================================
set @name = "GiftBox 1 Event Vector Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Vepley Type A
-- =====================================================
set @name = "GiftBox 1 Event Vepley Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Vepley Type B
-- =====================================================
set @name = "GiftBox 1 Event Vepley Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event YooHee
-- =====================================================
set @name = "GiftBox 1 Event YooHee";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 1 Event Zhaohui
-- =====================================================
set @name = "GiftBox 1 Event Zhaohui";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 2
-- =====================================================
set @name = "GiftBox 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 2 Happy Birthday Number 1
-- =====================================================
set @name = "GiftBox 2 Happy Birthday Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 2 Happy Birthday Number 2
-- =====================================================
set @name = "GiftBox 2 Happy Birthday Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 2 Happy Birthday Number 3
-- =====================================================
set @name = "GiftBox 2 Happy Birthday Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 2 Happy Birthday Number 4
-- =====================================================
set @name = "GiftBox 2 Happy Birthday Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox 2 Happy Birthday Number 5
-- =====================================================
set @name = "GiftBox 2 Happy Birthday Number 5";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Andoris
-- =====================================================
set @name = "GiftBox Andoris";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Biyoca
-- =====================================================
set @name = "GiftBox Biyoca";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Centaureissi
-- =====================================================
set @name = "GiftBox Centaureissi";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Clukay
-- =====================================================
set @name = "GiftBox Clukay";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Daiyan
-- =====================================================
set @name = "GiftBox Daiyan";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Dusevnyj
-- =====================================================
set @name = "GiftBox Dusevnyj";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Florence
-- =====================================================
set @name = "GiftBox Florence";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Lene
-- =====================================================
set @name = "GiftBox Lene";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Leva
-- =====================================================
set @name = "GiftBox Leva";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Lind
-- =====================================================
set @name = "GiftBox Lind";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Macqiato
-- =====================================================
set @name = "GiftBox Macqiato";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Mishty
-- =====================================================
set @name = "GiftBox Mishty";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Nikketa
-- =====================================================
set @name = "GiftBox Nikketa";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Peri
-- =====================================================
set @name = "GiftBox Peri";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Qiuhua
-- =====================================================
set @name = "GiftBox Qiuhua";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Robella
-- =====================================================
set @name = "GiftBox Robella";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Springfield
-- =====================================================
set @name = "GiftBox Springfield";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Suomi
-- =====================================================
set @name = "GiftBox Suomi";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Ullrid
-- =====================================================
set @name = "GiftBox Ullrid";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Vector
-- =====================================================
set @name = "GiftBox Vector";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox YooHee
-- =====================================================
set @name = "GiftBox YooHee";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- GiftBox Zhaohui
-- =====================================================
set @name = "GiftBox Zhaohui";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 1
-- =====================================================
set @name = "Giftbox 3 Number 1";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 2
-- =====================================================
set @name = "Giftbox 3 Number 2";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 3
-- =====================================================
set @name = "Giftbox 3 Number 3";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 4
-- =====================================================
set @name = "Giftbox 3 Number 4";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 5
-- =====================================================
set @name = "Giftbox 3 Number 5";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 6
-- =====================================================
set @name = "Giftbox 3 Number 6";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 7
-- =====================================================
set @name = "Giftbox 3 Number 7";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 8
-- =====================================================
set @name = "Giftbox 3 Number 8";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 9
-- =====================================================
set @name = "Giftbox 3 Number 9";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 10
-- =====================================================
set @name = "Giftbox 3 Number 10";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 11
-- =====================================================
set @name = "Giftbox 3 Number 11";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 12
-- =====================================================
set @name = "Giftbox 3 Number 12";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 13
-- =====================================================
set @name = "Giftbox 3 Number 13";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 14
-- =====================================================
set @name = "Giftbox 3 Number 14";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- Giftbox 3 Number 15
-- =====================================================
set @name = "Giftbox 3 Number 15";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    1, 100, 100
);

-- =====================================================
-- 10 Anniversity Silver Selectbox
-- =====================================================
set @name = "10 Anniversity Silver Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 10 Anniversity Gold Selectbox
-- =====================================================
set @name = "10 Anniversity Gold Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 10 Anniversity Diamond Selectbox
-- =====================================================
set @name = "10 Anniversity Diamond Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 10 Anniversity Transcendence Selectbox
-- =====================================================
set @name = "10 Anniversity Transcendence Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 12 Anniversity Silver Selectbox
-- =====================================================
set @name = "12 Anniversity Silver Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 12 Anniversity Gold Selectbox
-- =====================================================
set @name = "12 Anniversity Gold Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 12 Anniversity Diamond Selectbox
-- =====================================================
set @name = "12 Anniversity Diamond Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 12 Anniversity Obsidian Selectbox
-- =====================================================
set @name = "12 Anniversity Obsidian Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 12 Anniversity Transcendence Selectbox
-- =====================================================
set @name = "12 Anniversity Transcendence Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Silver Randombox Type A
-- =====================================================
set @name = "Silver Randombox Type A";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'currencies', 
    'CURRENCIES', 
    'ALL', 
    'ALL', 
    'Silver', 
    1000, 100000, 100
);

-- =====================================================
-- Silver Randombox Type B
-- =====================================================
set @name = "Silver Randombox Type B";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'currencies', 
    'CURRENCIES', 
    'ALL', 
    'ALL', 
    'Silver', 
    1000, 100000, 100
);

-- =====================================================
-- Silver Randombox Type C
-- =====================================================
set @name = "Silver Randombox Type C";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'currencies', 
    'CURRENCIES', 
    'ALL', 
    'ALL', 
    'Silver', 
    1000, 100000, 100
);

-- =====================================================
-- Moonlight Dust Randombox
-- =====================================================
SET @name = 'Moonlight Dust Randombox';
SET @rewardItemName = 'Moonlight Dust';
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Dust', 
    'ALL', 
    @rewardItemName, 
    1000, 10000, 100
);

-- =====================================================
-- Sunlight Dust Randombox
-- =====================================================
SET @name = 'Sunlight Dust Randombox';
SET @rewardItemName = 'Sunlight Dust';
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic_v2(
    @name, 
    'items', 
    'ITEMS', 
    'Dust', 
    'ALL', 
    @rewardItemName, 
    1000, 10000, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- 1st Anniversary Number 1 Guaranteedbox
-- =====================================================
set @name = "1st Anniversary Number 1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 1st Anniversary Number 2 Guaranteedbox
-- =====================================================
set @name = "1st Anniversary Number 2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 1st Anniversary Number 3 Guaranteedbox
-- =====================================================
set @name = "1st Anniversary Number 3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 1st Anniversary Number 4 Guaranteedbox
-- =====================================================
set @name = "1st Anniversary Number 4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 2nd Anniversary Number 1 Guaranteedbox
-- =====================================================
set @name = "2nd Anniversary Number 1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 2nd Anniversary Number 2 Guaranteedbox
-- =====================================================
set @name = "2nd Anniversary Number 2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 2nd Anniversary Number 3 Guaranteedbox
-- =====================================================
set @name = "2nd Anniversary Number 3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- 2nd Anniversary Number 4 Guaranteedbox
-- =====================================================
set @name = "2nd Anniversary Number 4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Archive', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICA', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HICB', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIDC', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIEN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIHN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIIN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HIRN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HISN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'HITN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'SSWN', 
    'ALL', 
    50, 50, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'Universe', 
    'ALL', 
    50, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Ancient Empire Number 1 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 2 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 3 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 4 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 5 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 5 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 6 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 6 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 7 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 7 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 8 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 8 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 9 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 9 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 10 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 10 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Ancient Empire Number 11 Guaranteedbox
-- =====================================================
set @name = "Ancient Empire Number 11 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Equipment Normal Randombox
-- =====================================================
set @name = "Equipment Normal Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL', 
    'ALL', 
    1, 10, 100
);

-- =====================================================
-- Equipment Rare Randombox
-- =====================================================
set @name = "Equipment Rare Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL', 
    'ALL', 
    10, 20, 100
);

-- =====================================================
-- Equipment Legendary Randombox
-- =====================================================
set @name = "Equipment Legendary Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'ALL', 
    'ALL', 
    20, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Cube Event Number 1 Selectbox
-- =====================================================
set @name = "Cube Event Number 1 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 2 Selectbox
-- =====================================================
set @name = "Cube Event Number 2 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 3 Selectbox
-- =====================================================
set @name = "Cube Event Number 3 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 4 Selectbox
-- =====================================================
set @name = "Cube Event Number 4 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 5 Selectbox
-- =====================================================
set @name = "Cube Event Number 5 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 6 Selectbox
-- =====================================================
set @name = "Cube Event Number 6 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 7 Selectbox
-- =====================================================
set @name = "Cube Event Number 7 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 8 Selectbox
-- =====================================================
set @name = "Cube Event Number 8 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 9 Selectbox
-- =====================================================
set @name = "Cube Event Number 9 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 10 Selectbox
-- =====================================================
set @name = "Cube Event Number 10 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 11 Selectbox
-- =====================================================
set @name = "Cube Event Number 11 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 12 Selectbox
-- =====================================================
set @name = "Cube Event Number 12 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 13 Selectbox
-- =====================================================
set @name = "Cube Event Number 13 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Cube Event Number 14 Selectbox
-- =====================================================
set @name = "Cube Event Number 14 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Consume Randombox Equipment 1
-- =====================================================
set @name = "Consume Randombox Equipment 1";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 2
-- =====================================================
set @name = "Consume Randombox Equipment 2";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 3
-- =====================================================
set @name = "Consume Randombox Equipment 3";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 4
-- =====================================================
set @name = "Consume Randombox Equipment 4";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 5
-- =====================================================
set @name = "Consume Randombox Equipment 5";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 6
-- =====================================================
set @name = "Consume Randombox Equipment 6";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 7
-- =====================================================
set @name = "Consume Randombox Equipment 7";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 8
-- =====================================================
set @name = "Consume Randombox Equipment 8";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- =====================================================
-- Consume Randombox Equipment 9
-- =====================================================
set @name = "Consume Randombox Equipment 9";
update items set chest_type = 'Randombox' where name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'equipments', 
    'EQUIPMENTS', 
    'All',         -- type: lấy tất cả
    'ALL',         -- rare = 'SSR'
    1, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Azathoth A1 Guaranteedbox
-- =====================================================
set @name = "Azathoth A1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Azathoth A2 Guaranteedbox
-- =====================================================
set @name = "Azathoth A2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Azathoth A3 Guaranteedbox
-- =====================================================
set @name = "Azathoth A3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Azathoth A4 Guaranteedbox
-- =====================================================
set @name = "Azathoth A4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- =====================================================
-- Azathoth A5 Guaranteedbox
-- =====================================================
set @name = "Azathoth A5 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name, 
    'items', 
    'ITEMS', 
    'ALL', 
    'ALL', 
    50, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Equipment A1 Guaranteedbox
-- =====================================================
set @name = "Equipment A1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment A1 Randombox
-- =====================================================
set @name = "Equipment A1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment A1 Selectbox
-- =====================================================
set @name = "Equipment A1 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment A2 Guaranteedbox
-- =====================================================
set @name = "Equipment A2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment A2 Randombox
-- =====================================================
set @name = "Equipment A2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment A2 Selectbox
-- =====================================================
set @name = "Equipment A2 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment A3 Guaranteedbox
-- =====================================================
set @name = "Equipment A3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment A3 Selectbox
-- =====================================================
set @name = "Equipment A3 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment A4 Selectbox
-- =====================================================
set @name = "Equipment A4 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B1 Guaranteedbox
-- =====================================================
set @name = "Equipment B1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B1 Randombox
-- =====================================================
set @name = "Equipment B1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment B1 Selectbox
-- =====================================================
set @name = "Equipment B1 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B2 Guaranteedbox
-- =====================================================
set @name = "Equipment B2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B2 Randombox
-- =====================================================
set @name = "Equipment B2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment B2 Selectbox
-- =====================================================
set @name = "Equipment B2 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment B3 Guaranteedbox
-- =====================================================
set @name = "Equipment B3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B3 Randombox
-- =====================================================
set @name = "Equipment B3 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment B4 Guaranteedbox
-- =====================================================
set @name = "Equipment B4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B4 Randombox
-- =====================================================
set @name = "Equipment B4 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment B5 Guaranteedbox
-- =====================================================
set @name = "Equipment B5 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment B5 Randombox
-- =====================================================
set @name = "Equipment B5 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment C1 Guaranteedbox
-- =====================================================
set @name = "Equipment C1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment C1 Randombox
-- =====================================================
set @name = "Equipment C1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment C2 Guaranteedbox
-- =====================================================
set @name = "Equipment C2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment C2 Randombox
-- =====================================================
set @name = "Equipment C2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment C3 Randombox
-- =====================================================
set @name = "Equipment C3 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment C4 Randombox
-- =====================================================
set @name = "Equipment C4 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment C5 Randombox
-- =====================================================
set @name = "Equipment C5 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment D1 Guaranteedbox
-- =====================================================
set @name = "Equipment D1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment D1 Randombox
-- =====================================================
set @name = "Equipment D1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment D2 Guaranteedbox
-- =====================================================
set @name = "Equipment D2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment D2 Randombox
-- =====================================================
set @name = "Equipment D2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment D3 Randombox
-- =====================================================
set @name = "Equipment D3 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment D4 Randombox
-- =====================================================
set @name = "Equipment D4 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment E1 Guaranteedbox
-- =====================================================
set @name = "Equipment E1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment E1 Randombox
-- =====================================================
set @name = "Equipment E1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment E2 Guaranteedbox
-- =====================================================
set @name = "Equipment E2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment E2 Randombox
-- =====================================================
set @name = "Equipment E2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment F1 Guaranteedbox
-- =====================================================
set @name = "Equipment F1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment F1 Randombox
-- =====================================================
set @name = "Equipment F1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment F2 Guaranteedbox
-- =====================================================
set @name = "Equipment F2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment F2 Randombox
-- =====================================================
set @name = "Equipment F2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment G1 Guaranteedbox
-- =====================================================
set @name = "Equipment G1 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment G1 Randombox
-- =====================================================
set @name = "Equipment G1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment G2 Guaranteedbox
-- =====================================================
set @name = "Equipment G2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment G2 Randombox
-- =====================================================
set @name = "Equipment G2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- =====================================================
-- Equipment H1 Randombox
-- =====================================================
set @name = "Equipment H1 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Equipment H2 Randombox
-- =====================================================
set @name = "Equipment H2 Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'equipments',
    'EQUIPMENTS',
    'ALL',
    'ALL',
    10, 50, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- God Level 1 A Guaranteedbox
-- =====================================================
set @name = "God Level 1 A Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 1 B Guaranteedbox
-- =====================================================
set @name = "God Level 1 B Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 1 C Guaranteedbox
-- =====================================================
set @name = "God Level 1 C Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 1 D Guaranteedbox
-- =====================================================
set @name = "God Level 1 D Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 1 E Guaranteedbox
-- =====================================================
set @name = "God Level 1 E Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 1 F Guaranteedbox
-- =====================================================
set @name = "God Level 1 F Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 1 G Guaranteedbox
-- =====================================================
set @name = "God Level 1 G Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    5, 5, 100
);

-- =====================================================
-- God Level 2 Guaranteedbox
-- =====================================================
set @name = "God Level 2 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- God Level 3 Guaranteedbox
-- =====================================================
set @name = "God Level 3 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    20, 20, 100
);

-- =====================================================
-- God Level 4 Guaranteedbox
-- =====================================================
set @name = "God Level 4 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- God Level 5 Guaranteedbox
-- =====================================================
set @name = "God Level 5 Guaranteedbox";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    100, 100, 100
);

-- =====================================================
-- Honor Gold Selectbox
-- =====================================================
set @name = "Honor Gold Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    50, 50, 100
);

-- =====================================================
-- Honor Gold Upgrade Selectbox
-- =====================================================
set @name = "Honor Gold Upgrade Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    100, 100, 100
);

-- =====================================================
-- Honor Silver Selectbox
-- =====================================================
set @name = "Honor Silver Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Honor Silver Upgrade Selectbox
-- =====================================================
set @name = "Honor Silver Upgrade Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    20, 20, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Skin A1 Selectbox
-- =====================================================
set @name = "Skin A1 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Archive',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Skin A2 Selectbox
-- =====================================================
set @name = "Skin A2 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Archive',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Skin A3 Selectbox
-- =====================================================
set @name = "Skin A3 Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Archive',
    'ALL',
    10, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Arms OC Cosmic Voice
-- =====================================================
set @name = "Arms OC Cosmic Voice";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'All',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Express Delivery
-- =====================================================
set @name = "Arms OC Express Delivery";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Far Expedition
-- =====================================================
set @name = "Arms OC Far Expedition";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Graffiti
-- =====================================================
set @name = "Arms OC Graffiti";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Rising Mount
-- =====================================================
set @name = "Arms OC Rising Mount";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Smelting Forge
-- =====================================================
set @name = "Arms OC Smelting Forge";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Solid Ice
-- =====================================================
set @name = "Arms OC Solid Ice";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Arms OC Thunderous Peal
-- =====================================================
set @name = "Arms OC Thunderous Peal";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Curated Weapon Supply
-- =====================================================
set @name = "Curated Weapon Supply";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Essence Supply EX
-- =====================================================
set @name = "Essence Supply EX";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Exchange Crate-o-Surprise [L]
-- =====================================================
set @name = "Exchange Crate-o-Surprise [L]";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Exchange Crate-o-Surprise [M]
-- =====================================================
set @name = "Exchange Crate-o-Surprise [M]";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Exchange Crate-o-Surprise [S]
-- =====================================================
set @name = "Exchange Crate-o-Surprise [S]";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Multi-Purpose Breakthrough Selection Crate
-- =====================================================
set @name = "Multi-Purpose Breakthrough Selection Crate";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Multi-Purpose EXP Selection Crate
-- =====================================================
set @name = "Multi-Purpose EXP Selection Crate";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- New Horizons Weapon Supply
-- =====================================================
set @name = "New Horizons Weapon Supply";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Protocolized Weapon Pattern
-- =====================================================
set @name = "Protocolized Weapon Pattern";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Weapon Supply Awakening
-- =====================================================
set @name = "Weapon Supply Awakening";
UPDATE items SET chest_type = 'Guaranteedbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Ordinary Mon Material Selectbox
-- =====================================================
set @name = "Ordinary Mon Material Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'ALL',
    'ALL',
    10, 10, 100
);

-- ===================================================================================================================================================================================================

-- =====================================================
-- Common Material Gift Randombox
-- =====================================================
set @name = "Common Material Gift Randombox";
UPDATE items SET chest_type = 'Randombox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-R',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-SR',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-SSR',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-UR',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-LG',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-MR',
    'ALL',
    10, 10, 100
);

-- =====================================================
-- Common Material Gift Selectbox
-- =====================================================
set @name = "Common Material Gift Selectbox";
UPDATE items SET chest_type = 'Selectbox' WHERE name = @name;
CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-R',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-SR',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-SSR',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-UR',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-LG',
    'ALL',
    10, 10, 100
);

CALL sp_insert_item_chest_config_dynamic(
    @name,
    'items',
    'ITEMS',
    'Material-MR',
    'ALL',
    10, 10, 100
);
