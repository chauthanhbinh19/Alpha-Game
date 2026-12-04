DELIMITER //

DROP PROCEDURE IF EXISTS `sp_seed_all_image_coin_packages` //

CREATE PROCEDURE `sp_seed_all_image_coin_packages`()
BEGIN
    -- 1. Tạo bảng thường (Thay vì TEMPORARY TABLE để tránh lỗi 1137)
    DROP TABLE IF EXISTS `temp_coin_names`;
    CREATE TABLE `temp_coin_names` (
        `coin_name` VARCHAR(255) NOT NULL,
        `prefix_id` VARCHAR(128) NOT NULL,
        `category_name` VARCHAR(255) NOT NULL,
        PRIMARY KEY (`prefix_id`)
    ) ENGINE=InnoDB;

    -- 2. Insert toàn bộ danh sách Coin
    INSERT INTO `temp_coin_names` (`coin_name`, `prefix_id`, `category_name`) VALUES
        -- Alliteria Dark World Mythic Coins
        ('Alliteria Dark World Amethyst Mythic Coin', 'adw_amethyst_coin', 'Alliteria Dark World Amethyst Mythic Coin'),
        ('Alliteria Dark World Bronze Mythic Coin', 'adw_bronze_coin', 'Alliteria Dark World Bronze Mythic Coin'),
        ('Alliteria Dark World Diamond Mythic Coin', 'adw_diamond_coin', 'Alliteria Dark World Diamond Mythic Coin'),
        ('Alliteria Dark World Emerald Mythic Coin', 'adw_emerald_coin', 'Alliteria Dark World Emerald Mythic Coin'),
        ('Alliteria Dark World Gold Mythic Coin', 'adw_gold_coin', 'Alliteria Dark World Gold Mythic Coin'),
        ('Alliteria Dark World Silver Mythic Coin', 'adw_silver_coin', 'Alliteria Dark World Silver Mythic Coin'),
        ('Alliteria Dark World Solar Mythic Coin', 'adw_solar_coin', 'Alliteria Dark World Solar Mythic Coin'),

        -- Alliteria Light World Mythic Coins
        ('Alliteria Light World Amethyst Mythic Coin', 'alw_amethyst_coin', 'Alliteria Light World Amethyst Mythic Coin'),
        ('Alliteria Light World Bronze Mythic Coin', 'alw_bronze_coin', 'Alliteria Light World Bronze Mythic Coin'),
        ('Alliteria Light World Diamond Mythic Coin', 'alw_diamond_coin', 'Alliteria Light World Diamond Mythic Coin'),
        ('Alliteria Light World Emerald Mythic Coin', 'alw_emerald_coin', 'Alliteria Light World Emerald Mythic Coin'),
        ('Alliteria Light World Gold Mythic Coin', 'alw_gold_coin', 'Alliteria Light World Gold Mythic Coin'),
        ('Alliteria Light World Silver Mythic Coin', 'alw_silver_coin', 'Alliteria Light World Silver Mythic Coin'),
        ('Alliteria Light World Solar Mythic Coin', 'alw_solar_coin', 'Alliteria Light World Solar Mythic Coin'),

        -- Chasmic Crystalytes
        ('Chasmic Blue Crystalyte', 'chasmic_blue_cryst', 'Chasmic Blue Crystalyte'),
        ('Chasmic Grey Crystalyte', 'chasmic_grey_cryst', 'Chasmic Grey Crystalyte'),
        ('Chasmic Purple Crystalyte', 'chasmic_purple_cryst', 'Chasmic Purple Crystalyte'),
        ('Chasmic Red Crystalyte', 'chasmic_red_cryst', 'Chasmic Red Crystalyte'),

        -- Phantom Crystalytes
        ('Phantom Blue Crystalyte', 'phantom_blue_cryst', 'Phantom Blue Crystalyte'),
        ('Phantom Grey Crystalyte', 'phantom_grey_cryst', 'Phantom Grey Crystalyte'),
        ('Phantom Purple Crystalyte', 'phantom_purple_cryst', 'Phantom Purple Crystalyte'),
        ('Phantom Red Crystalyte', 'phantom_red_cryst', 'Phantom Red Crystalyte'),

        -- Pure Crystalytes
        ('Pure Blue Crystalyte', 'pure_blue_cryst', 'Pure Blue Crystalyte'),
        ('Pure Grey Crystalyte', 'pure_grey_cryst', 'Pure Grey Crystalyte'),
        ('Pure Purple Crystalyte', 'pure_purple_cryst', 'Pure Purple Crystalyte'),
        ('Pure Red Crystalyte', 'pure_red_cryst', 'Pure Red Crystalyte'),

        -- Twilit Crystalytes
        ('Twilit Blue Crystalyte', 'twilit_blue_cryst', 'Twilit Blue Crystalyte'),
        ('Twilit Grey Crystalyte', 'twilit_grey_cryst', 'Twilit Grey Crystalyte'),
        ('Twilit Purple Crystalyte', 'twilit_purple_cryst', 'Twilit Purple Crystalyte'),
        ('Twilit Red Crystalyte', 'twilit_red_cryst', 'Twilit Red Crystalyte'),

        -- HIA Commemorative Coins
        ('HIA Commemorative Coin', 'hia_coin_std', 'HIA Commemorative Coin'),
        ('HIA Commemorative Coin Blazewood', 'hia_coin_blaze', 'HIA Commemorative Coin Blazewood'),
        ('HIA Commemorative Coin Harbor', 'hia_coin_harbor', 'HIA Commemorative Coin Harbor'),
        ('HIA Commemorative Coin Lumina', 'hia_coin_lumina', 'HIA Commemorative Coin Lumina'),

        -- Element Coins
        ('Element Atomic Coin', 'elem_atomic_coin', 'Element Atomic Coin'),
        ('Element Chemical Coin', 'elem_chem_coin', 'Element Chemical Coin'),
        ('Element Magical Coin', 'elem_magic_coin', 'Element Magical Coin'),
        ('Element Mental Coin', 'elem_mental_coin', 'Element Mental Coin'),
        ('Element Physical Coin', 'elem_phys_coin', 'Element Physical Coin'),

        -- Heratic Crystalytes
        ('Heratic Blue Crystalyte', 'heratic_blue_cryst', 'Heratic Blue Crystalyte'),
        ('Heratic Green Crystalyte', 'heratic_green_cryst', 'Heratic Green Crystalyte'),
        ('Heratic Orange Crystalyte', 'heratic_orange_cryst', 'Heratic Orange Crystalyte'),
        ('Heratic Purple Crystalyte', 'heratic_purple_cryst', 'Heratic Purple Crystalyte'),
        ('Heratic Yellow Crystalyte', 'heratic_yellow_cryst', 'Heratic Yellow Crystalyte'),

        -- Bounty Coins
        ('Bounty Gold Coin', 'bounty_gold_coin', 'Bounty Gold Coin'),
        ('Bounty Silver Coin', 'bounty_silver_coin', 'Bounty Silver Coin'),

        -- Raccoon Coins
        ('Raccoon Gold Coin', 'racc_gold_coin', 'Raccoon Gold Coin'),
        ('Raccoon Silver Coin', 'racc_silver_coin', 'Raccoon Silver Coin'),

        -- Nation Coins
        ('Nation East Coin', 'nation_east_coin', 'Nation East Coin'),
        ('Nation North Coin', 'nation_north_coin', 'Nation North Coin'),
        ('Nation South Coin', 'nation_south_coin', 'Nation South Coin'),
        ('Nation West Coin', 'nation_west_coin', 'Nation West Coin'),

        -- Binding Coins
        ('Binding Diamond Coin', 'bind_diamond_coin', 'Binding Diamond Coin'),
        ('Binding Gold Coin', 'bind_gold_coin', 'Binding Gold Coin'),
        ('Binding Silver Coin', 'bind_silver_coin', 'Binding Silver Coin'),
        
        ('Diamond', 'diamond', 'Diamond'),

        ('Synthetic Reverie Achievement Coin', 'achievement_coin', 'Achievement'),
        ('Synthetic Reverie Alchemy Coin', 'alchemy_coin', 'Alchemy'),
        ('Synthetic Reverie Architecture Coin', 'architecture_coin', 'Architecture'),
        ('Synthetic Reverie Artifact Coin', 'artifact_coin', 'Artifact'),
        ('Synthetic Reverie Artwork Coin', 'artwork_coin', 'Artwork'),
        ('Synthetic Reverie Avatar Coin', 'avatar_coin', 'Avatar'),
        ('Synthetic Reverie Badge Coin', 'badge_coin', 'Badge'),
        ('Synthetic Reverie Beverage Coin', 'beverage_coin', 'Beverage'),
        ('Synthetic Reverie Book Coin', 'book_coin', 'Book'),
        ('Synthetic Reverie Border Coin', 'border_coin', 'Border'),
        ('Synthetic Reverie Building Coin', 'building_coin', 'Building'),
        ('Synthetic Reverie Card Admiral Coin', 'card_admiral_coin', 'Card Admiral'),
        ('Synthetic Reverie Card Captain Coin', 'card_captain_coin', 'Card Captain'),
        ('Synthetic Reverie Card Colonel Coin', 'card_colonel_coin', 'Card Colonel'),
        ('Synthetic Reverie Furniture Coin', 'furniture_coin', 'Furniture'),
        ('Synthetic Reverie Card General Coin', 'card_general_coin', 'Card General'),
        ('Synthetic Reverie Card Hero Coin', 'card_hero_coin', 'Card Hero'),
        ('Synthetic Reverie Card Life Coin', 'card_life_coin', 'Card Life'),
        ('Synthetic Reverie Card Military Coin', 'card_military_coin', 'Card Military'),
        ('Synthetic Reverie Card Monster Coin', 'card_monster_coin', 'Card Monster'),
        ('Synthetic Reverie Card Soldier Coin', 'card_soldier_coin', 'Card Soldier'),
        ('Synthetic Reverie Card Spell Coin', 'card_spell_coin', 'Card Spell'),
        ('Synthetic Reverie Collaboration Coin', 'collaboration_coin', 'Collaboration'),
        ('Synthetic Reverie Collaboration Equipment Coin', 'collab_equipment_coin', 'Collaboration Equipment'),
        ('Synthetic Reverie Core Coin', 'core_coin', 'Core'),
        ('Synthetic Reverie Emoji Coin', 'emoji_coin', 'Emoji'),
        ('Synthetic Reverie Equipment Coin', 'equipment_coin', 'Equipment'),
        ('Synthetic Reverie Fashion Coin', 'fashion_coin', 'Fashion'),
        ('Synthetic Reverie Food Coin', 'food_coin', 'Food'),
        ('Synthetic Reverie Forge Coin', 'forge_coin', 'Forge'),
        ('Synthetic Reverie Magic Formation Circle Coin', 'magic_circle_coin', 'Magic Formation Circle'),
        ('Synthetic Reverie Mecha Beast Coin', 'mecha_beast_coin', 'Mecha Beast'),
        ('Synthetic Reverie Medal Coin', 'medal_coin', 'Medal'),
        ('Synthetic Reverie Outfit Coin', 'outfit_coin', 'Outfit'),
        ('Synthetic Reverie Pet Coin', 'pet_coin', 'Pet'),
        ('Synthetic Reverie Plant Coin', 'plant_coin', 'Plant'),
        ('Synthetic Reverie Puppet Coin', 'puppet_coin', 'Puppet'),
        ('Synthetic Reverie Relic Coin', 'relic_coin', 'Relic'),
        ('Synthetic Reverie Robot Coin', 'robot_coin', 'Robot'),
        ('Synthetic Reverie Rune Coin', 'rune_coin', 'Rune'),
        ('Synthetic Reverie Skill Coin', 'skill_coin', 'Skill'),
        ('Synthetic Reverie Spirit Beast Coin', 'spirit_beast_coin', 'Spirit Beast'),
        ('Synthetic Reverie Spirit Card Coin', 'spirit_card_coin', 'Spirit Card'),
        ('Synthetic Reverie Symbol Coin', 'symbol_coin', 'Symbol'),
        ('Synthetic Reverie Talisman Coin', 'talisman_coin', 'Talisman'),
        ('Synthetic Reverie Technology Coin', 'technology_coin', 'Technology'),
        ('Synthetic Reverie Title Coin', 'title_coin', 'Title'),
        ('Synthetic Reverie Vehicle Coin', 'vehicle_coin', 'Vehicle'),
        ('Synthetic Reverie Weapon Coin', 'weapon_coin', 'Weapon');

    -- 3. Insert 10 Tier cho tất cả gói shop
    INSERT INTO `shop_packages` (
        `package_id`, `package_name`, `category`, `price_usd`, 
        `original_price_usd`, `discount_percent`, `reward_currency_id`, `reward_amount`, `is_active`
    )
    SELECT CONCAT(t.prefix_id, '_tier_01'), CONCAT('Tiny ', t.category_name, ' Pouch'), t.category_name, 0.99, NULL, 0, c.id, 80, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_02'), CONCAT('Small ', t.category_name, ' Sack'), t.category_name, 2.99, NULL, 0, c.id, 250, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_03'), CONCAT('Medium ', t.category_name, ' Bag'), t.category_name, 4.99, 5.99, 17, c.id, 500, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_04'), CONCAT('Large ', t.category_name, ' Box'), t.category_name, 9.99, 11.99, 17, c.id, 1100, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_05'), CONCAT('Huge ', t.category_name, ' Chest'), t.category_name, 19.99, 24.99, 20, c.id, 2400, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_06'), CONCAT('Giant ', t.category_name, ' Crate'), t.category_name, 29.99, 39.99, 25, c.id, 3800, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_07'), CONCAT('Super ', t.category_name, ' Coffer'), t.category_name, 49.99, 69.99, 29, c.id, 6800, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_08'), CONCAT('Mega ', t.category_name, ' Cache'), t.category_name, 79.99, 109.99, 27, c.id, 11500, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_09'), CONCAT('Ultra ', t.category_name, ' Vault'), t.category_name, 99.99, 149.99, 33, c.id, 15000, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name UNION ALL
    SELECT CONCAT(t.prefix_id, '_tier_10'), CONCAT('Ultimate ', t.category_name, ' Hoard'), t.category_name, 199.99, 299.99, 33, c.id, 32000, 1 FROM `temp_coin_names` t JOIN `currencies` c ON c.name = t.coin_name

    ON DUPLICATE KEY UPDATE 
        `package_name` = VALUES(`package_name`),
        `price_usd` = VALUES(`price_usd`),
        `original_price_usd` = VALUES(`original_price_usd`),
        `discount_percent` = VALUES(`discount_percent`),
        `reward_currency_id` = VALUES(`reward_currency_id`),
        `reward_amount` = VALUES(`reward_amount`);

    -- 4. Dọn dẹp bảng tạm thời
    DROP TABLE IF EXISTS `temp_coin_names`;
END //

DELIMITER ;

-- Gọi thực thi Stored Procedure
CALL `sp_seed_all_image_coin_packages`();

-- Xóa SP sau khi hoàn tất
DROP PROCEDURE IF EXISTS `sp_seed_all_image_coin_packages`;
