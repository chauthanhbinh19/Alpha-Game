
DELIMITER //

DROP PROCEDURE IF EXISTS SeedTradingBySelectionTypes//

CREATE PROCEDURE SeedTradingBySelectionTypes(
    IN p_code_name VARCHAR(100),
    IN p_name VARCHAR(255),
    IN p_type VARCHAR(255),

    IN p_req_object_type VARCHAR(50),
    IN p_prod_object_type VARCHAR(50),

    IN p_required_item_name VARCHAR(100),
    IN p_required_qty DOUBLE,
    IN p_produced_qty DOUBLE,

    IN p_req_selection_type VARCHAR(20),
    IN p_prod_selection_type VARCHAR(20)
)
BEGIN
    DECLARE v_trading_id VARCHAR(36);
    DECLARE v_req_object_id VARCHAR(100);
    DECLARE v_prod_object_id VARCHAR(100);
    DECLARE v_req_table_name VARCHAR(100);

    SET v_trading_id = UUID();

    -- ==========================================
    -- 1. Xử lý Required Material
    -- ==========================================
    IF p_req_selection_type = 'SPECIFIC'
       AND p_required_item_name IS NOT NULL THEN

        SET v_req_table_name = CASE UPPER(p_req_object_type)
            WHEN 'USERS' THEN 'users'
            WHEN 'ACHIEVEMENTS' THEN 'achievements'
            WHEN 'ALCHEMIES' THEN 'alchemies'
            WHEN 'ARCHITECTURES' THEN 'architectures'
            WHEN 'ARTIFACTS' THEN 'artifacts'
            WHEN 'ARTWORKS' THEN 'artworks'
            WHEN 'AVATARS' THEN 'avatars'
            WHEN 'BADGES' THEN 'badges'
            WHEN 'BEVERAGES' THEN 'beverages'
            WHEN 'BOOKS' THEN 'books'
            WHEN 'BORDERS' THEN 'borders'
            WHEN 'BUILDINGS' THEN 'buildings'
            WHEN 'CARD_ADMIRALS' THEN 'card_admirals'
            WHEN 'CARD_CAPTAINS' THEN 'card_captains'
            WHEN 'CARD_COLONELS' THEN 'card_colonels'
            WHEN 'CARD_GENERALS' THEN 'card_generals'
            WHEN 'CARD_HEROES' THEN 'card_heroes'
            WHEN 'CARD_LIVES' THEN 'card_lives'
            WHEN 'CARD_MILITARIES' THEN 'card_militaries'
            WHEN 'CARD_MONSTERS' THEN 'card_monsters'
            WHEN 'CARD_SOLDIERS' THEN 'card_soldiers'
            WHEN 'CARD_SPELLS' THEN 'card_spells'
            WHEN 'COLLABORATION_EQUIPMENTS' THEN 'collaboration_equipments'
            WHEN 'COLLABORATIONS' THEN 'collaborations'
            WHEN 'CORES' THEN 'cores'
            WHEN 'EMOJIS' THEN 'emojis'
            WHEN 'EQUIPMENTS' THEN 'equipments'
            WHEN 'FASHIONS' THEN 'fashions'
            WHEN 'FOODS' THEN 'foods'
            WHEN 'FORGES' THEN 'forges'
            WHEN 'FURNITURES' THEN 'furnitures'
            WHEN 'ITEMS' THEN 'items'
            WHEN 'MAGIC_FORMATION_CIRCLES' THEN 'magic_formation_circles'
            WHEN 'MECHA_BEASTS' THEN 'mecha_beasts'
            WHEN 'MEDALS' THEN 'medals'
            WHEN 'OUTFITS' THEN 'outfits'
            WHEN 'PETS' THEN 'pets'
            WHEN 'PLANTS' THEN 'plants'
            WHEN 'PUPPETS' THEN 'puppets'
            WHEN 'RELICS' THEN 'relics'
            WHEN 'ROBOTS' THEN 'robots'
            WHEN 'RUNES' THEN 'runes'
            WHEN 'SKILLS' THEN 'skills'
            WHEN 'SPIRIT_BEASTS' THEN 'spirit_beasts'
            WHEN 'SPIRIT_CARDS' THEN 'spirit_cards'
            WHEN 'SYMBOLS' THEN 'symbols'
            WHEN 'TALISMANS' THEN 'talismans'
            WHEN 'TECHNOLOGIES' THEN 'technologies'
            WHEN 'TITLES' THEN 'titles'
            WHEN 'VEHICLES' THEN 'vehicles'
            WHEN 'WEAPONS' THEN 'weapons'
            WHEN 'CURRENCIES' THEN 'currencies'
            ELSE NULL
        END;

        IF v_req_table_name IS NULL THEN
            SIGNAL SQLSTATE '45000'
                SET MESSAGE_TEXT = 'Invalid Required Object Type';
        END IF;

        -- Lấy ID từ bảng tương ứng
        SET @extracted_id = NULL;

        SET @sql = CONCAT(
            'SELECT id INTO @extracted_id FROM ',
            v_req_table_name,
            ' WHERE name = ? LIMIT 1'
        );

        SET @item_name = p_required_item_name;

        PREPARE stmt FROM @sql;
        EXECUTE stmt USING @item_name;
        DEALLOCATE PREPARE stmt;

        IF @extracted_id IS NULL THEN
            SIGNAL SQLSTATE '45000'
                SET MESSAGE_TEXT = 'Required item not found';
        END IF;

        SET v_req_object_id = @extracted_id;

    ELSE
        SET v_req_object_id = 'NONE';
    END IF;

    -- ==========================================
    -- 2. Xử lý Produced Material
    -- ==========================================
    -- GENERAL: object_id = NONE
    -- SPECIFIC: hiện tại vẫn sử dụng NONE
    SET v_prod_object_id = 'NONE';

    -- ==========================================
    -- 3. Insert Trading
    -- ==========================================
    INSERT INTO tradings (
        id,
        code_name,
        name,
        type,
        trading_type,
        description,
        min_level,
        max_level,
        is_active,
        is_deleted,
        created_at,
        updated_at
    )
    VALUES (
        v_trading_id,
        p_code_name,
        p_name,
        p_type,
        'SPECIFIC_TO_GENERAL',
        CONCAT('Exchange ', p_required_item_name, ' for general items'),
        0,
        99999,
        1,
        0,
        NOW(),
        NOW()
    );

    -- ==========================================
    -- 4. Insert Required Materials
    -- ==========================================
    INSERT INTO trading_materials_required (
        id,
        trading_id,
        object_type,
        object_id,
        selection_type,
        object_value,
        required_quantity,
        created_at
    )
    VALUES (
        UUID(),
        v_trading_id,
        p_req_object_type,
        v_req_object_id,
        p_req_selection_type,
        1,
        p_required_qty,
        NOW()
    );

    -- ==========================================
    -- 5. Insert Produced Materials
    -- ==========================================
    INSERT INTO trading_materials_produced (
        id,
        trading_id,
        object_type,
        object_id,
        selection_type,
        object_value,
        produced_quantity,
        created_at
    )
    VALUES (
        UUID(),
        v_trading_id,
        p_prod_object_type,
        v_prod_object_id,
        p_prod_selection_type,
        1,
        p_produced_qty,
        NOW()
    );

END //

DELIMITER ;

-- 0. USERS
CALL SeedTradingBySelectionTypes('trading_users_quantity', 'Trading Users Quantity', 'Star Method', 'ITEMS', 'USERS', 'Star Users', 1, 1, 'SPECIFIC', 'GENERAL');

-- 1. ACHIEVEMENTS
CALL SeedTradingBySelectionTypes('trading_achievements_quantity', 'Trading Achievements Quantity', 'Star Method', 'ITEMS', 'ACHIEVEMENTS', 'Star Achievements', 1, 1, 'SPECIFIC', 'GENERAL');

-- 2. CARD_HEROES
CALL SeedTradingBySelectionTypes('trading_card_heroes_quantity', 'Trading Card Heroes Quantity', 'Star Method', 'ITEMS', 'CARD_HEROES', 'Star Card Heroes', 1, 1, 'SPECIFIC', 'GENERAL');

-- 3. BOOKS
CALL SeedTradingBySelectionTypes('trading_books_quantity', 'Trading Books Quantity', 'Star Method', 'ITEMS', 'BOOKS', 'Star Books', 1, 1, 'SPECIFIC', 'GENERAL');

-- 4. PETS
CALL SeedTradingBySelectionTypes('trading_pets_quantity', 'Trading Pets Quantity', 'Star Method', 'ITEMS', 'PETS', 'Star Pets', 1, 1, 'SPECIFIC', 'GENERAL');

-- 5. CARD_CAPTAINS
CALL SeedTradingBySelectionTypes('trading_card_captains_quantity', 'Trading Card Captains Quantity', 'Star Method', 'ITEMS', 'CARD_CAPTAINS', 'Star Card Captains', 1, 1, 'SPECIFIC', 'GENERAL');

-- 6. COLLABORATION_EQUIPMENTS
CALL SeedTradingBySelectionTypes('trading_collaboration_equipments_quantity', 'Trading Collaboration Equipments Quantity', 'Star Method', 'ITEMS', 'COLLABORATION_EQUIPMENTS', 'Star Collaboration Equipments', 1, 1, 'SPECIFIC', 'GENERAL');

-- 7. CARD_MILITARIES
CALL SeedTradingBySelectionTypes('trading_card_militaries_quantity', 'Trading Card Militaries Quantity', 'Star Method', 'ITEMS', 'CARD_MILITARIES', 'Star Card Militaries', 1, 1, 'SPECIFIC', 'GENERAL');

-- 8. CARD_SPELLS
CALL SeedTradingBySelectionTypes('trading_card_spells_quantity', 'Trading Card Spells Quantity', 'Star Method', 'ITEMS', 'CARD_SPELLS', 'Star Card Spells', 1, 1, 'SPECIFIC', 'GENERAL');

-- 9. COLLABORATIONS
CALL SeedTradingBySelectionTypes('trading_collaborations_quantity', 'Trading Collaborations Quantity', 'Star Method', 'ITEMS', 'COLLABORATIONS', 'Star Collaborations', 1, 1, 'SPECIFIC', 'GENERAL');

-- 10. CARD_MONSTERS
CALL SeedTradingBySelectionTypes('trading_card_monsters_quantity', 'Trading Card Monsters Quantity', 'Star Method', 'ITEMS', 'CARD_MONSTERS', 'Star Card Monsters', 1, 1, 'SPECIFIC', 'GENERAL');

-- 11. EQUIPMENTS
CALL SeedTradingBySelectionTypes('trading_equipments_quantity', 'Trading Equipments Quantity', 'Star Method', 'ITEMS', 'EQUIPMENTS', 'Star Equipments', 1, 1, 'SPECIFIC', 'GENERAL');

-- 12. MEDALS
CALL SeedTradingBySelectionTypes('trading_medals_quantity', 'Trading Medals Quantity', 'Star Method', 'ITEMS', 'MEDALS', 'Star Medals', 1, 1, 'SPECIFIC', 'GENERAL');

-- 13. SKILLS
CALL SeedTradingBySelectionTypes('trading_skills_quantity', 'Trading Skills Quantity', 'Star Method', 'ITEMS', 'SKILLS', 'Star Skills', 1, 1, 'SPECIFIC', 'GENERAL');

-- 14. SYMBOLS
CALL SeedTradingBySelectionTypes('trading_symbols_quantity', 'Trading Symbols Quantity', 'Star Method', 'ITEMS', 'SYMBOLS', 'Star Symbols', 1, 1, 'SPECIFIC', 'GENERAL');

-- 15. TITLES
CALL SeedTradingBySelectionTypes('trading_titles_quantity', 'Trading Titles Quantity', 'Star Method', 'ITEMS', 'TITLES', 'Star Titles', 1, 1, 'SPECIFIC', 'GENERAL');

-- 16. MAGIC_FORMATION_CIRCLES
CALL SeedTradingBySelectionTypes('trading_magic_formation_circles_quantity', 'Trading Magic Formation Circles Quantity', 'Star Method', 'ITEMS', 'MAGIC_FORMATION_CIRCLES', 'Star Magic Formation Circles', 1, 1, 'SPECIFIC', 'GENERAL');

-- 17. RELICS
CALL SeedTradingBySelectionTypes('trading_relics_quantity', 'Trading Relics Quantity', 'Star Method', 'ITEMS', 'RELICS', 'Star Relics', 1, 1, 'SPECIFIC', 'GENERAL');

-- 18. CARD_COLONELS
CALL SeedTradingBySelectionTypes('trading_card_colonels_quantity', 'Trading Card Colonels Quantity', 'Star Method', 'ITEMS', 'CARD_COLONELS', 'Star Card Colonels', 1, 1, 'SPECIFIC', 'GENERAL');

-- 19. CARD_GENERALS
CALL SeedTradingBySelectionTypes('trading_card_generals_quantity', 'Trading Card Generals Quantity', 'Star Method', 'ITEMS', 'CARD_GENERALS', 'Star Card Generals', 1, 1, 'SPECIFIC', 'GENERAL');

-- 20. CARD_ADMIRALS
CALL SeedTradingBySelectionTypes('trading_card_admirals_quantity', 'Trading Card Admirals Quantity', 'Star Method', 'ITEMS', 'CARD_ADMIRALS', 'Star Card Admirals', 1, 1, 'SPECIFIC', 'GENERAL');

-- 21. CARD_SOLDIERS
CALL SeedTradingBySelectionTypes('trading_card_soldiers_quantity', 'Trading Card Soldiers Quantity', 'Star Method', 'ITEMS', 'CARD_SOLDIERS', 'Star Card Soldiers', 1, 1, 'SPECIFIC', 'GENERAL');

-- 22. BORDERS
CALL SeedTradingBySelectionTypes('trading_borders_quantity', 'Trading Borders Quantity', 'Star Method', 'ITEMS', 'BORDERS', 'Star Borders', 1, 1, 'SPECIFIC', 'GENERAL');

-- 23. TALISMANS
CALL SeedTradingBySelectionTypes('trading_talismans_quantity', 'Trading Talismans Quantity', 'Star Method', 'ITEMS', 'TALISMANS', 'Star Talismans', 1, 1, 'SPECIFIC', 'GENERAL');

-- 24. PUPPETS
CALL SeedTradingBySelectionTypes('trading_puppets_quantity', 'Trading Puppets Quantity', 'Star Method', 'ITEMS', 'PUPPETS', 'Star Puppets', 1, 1, 'SPECIFIC', 'GENERAL');

-- 25. ALCHEMIES
CALL SeedTradingBySelectionTypes('trading_alchemies_quantity', 'Trading Alchemies Quantity', 'Star Method', 'ITEMS', 'ALCHEMIES', 'Star Alchemies', 1, 1, 'SPECIFIC', 'GENERAL');

-- 26. FORGES
CALL SeedTradingBySelectionTypes('trading_forges_quantity', 'Trading Forges Quantity', 'Star Method', 'ITEMS', 'FORGES', 'Star Forges', 1, 1, 'SPECIFIC', 'GENERAL');

-- 27. CARD_LIVES
CALL SeedTradingBySelectionTypes('trading_card_lives_quantity', 'Trading Card Lives Quantity', 'Star Method', 'ITEMS', 'CARD_LIVES', 'Star Card Lives', 1, 1, 'SPECIFIC', 'GENERAL');

-- 28. ARTWORKS
CALL SeedTradingBySelectionTypes('trading_artworks_quantity', 'Trading Artworks Quantity', 'Star Method', 'ITEMS', 'ARTWORKS', 'Star Artworks', 1, 1, 'SPECIFIC', 'GENERAL');

-- 29. SPIRIT_BEASTS
CALL SeedTradingBySelectionTypes('trading_spirit_beasts_quantity', 'Trading Spirit Beasts Quantity', 'Star Method', 'ITEMS', 'SPIRIT_BEASTS', 'Star Spirit Beasts', 1, 1, 'SPECIFIC', 'GENERAL');

-- 30. AVATARS
CALL SeedTradingBySelectionTypes('trading_avatars_quantity', 'Trading Avatars Quantity', 'Star Method', 'ITEMS', 'AVATARS', 'Star Avatars', 1, 1, 'SPECIFIC', 'GENERAL');

-- 31. SPIRIT_CARDS
CALL SeedTradingBySelectionTypes('trading_spirit_cards_quantity', 'Trading Spirit Cards Quantity', 'Star Method', 'ITEMS', 'SPIRIT_CARDS', 'Star Spirit Cards', 1, 1, 'SPECIFIC', 'GENERAL');

-- 32. ARTIFACTS
CALL SeedTradingBySelectionTypes('trading_artifacts_quantity', 'Trading Artifacts Quantity', 'Star Method', 'ITEMS', 'ARTIFACTS', 'Star Artifacts', 1, 1, 'SPECIFIC', 'GENERAL');

-- 33. ARCHITECTURES
CALL SeedTradingBySelectionTypes('trading_architectures_quantity', 'Trading Architectures Quantity', 'Star Method', 'ITEMS', 'ARCHITECTURES', 'Star Architectures', 1, 1, 'SPECIFIC', 'GENERAL');

-- 34. TECHNOLOGIES
CALL SeedTradingBySelectionTypes('trading_technologies_quantity', 'Trading Technologies Quantity', 'Star Method', 'ITEMS', 'TECHNOLOGIES', 'Star Technologies', 1, 1, 'SPECIFIC', 'GENERAL');

-- 35. VEHICLES
CALL SeedTradingBySelectionTypes('trading_vehicles_quantity', 'Trading Vehicles Quantity', 'Star Method', 'ITEMS', 'VEHICLES', 'Star Vehicles', 1, 1, 'SPECIFIC', 'GENERAL');

-- 36. CORES
CALL SeedTradingBySelectionTypes('trading_cores_quantity', 'Trading Cores Quantity', 'Star Method', 'ITEMS', 'CORES', 'Star Cores', 1, 1, 'SPECIFIC', 'GENERAL');

-- 37. WEAPONS
CALL SeedTradingBySelectionTypes('trading_weapons_quantity', 'Trading Weapons Quantity', 'Star Method', 'ITEMS', 'WEAPONS', 'Star Weapons', 1, 1, 'SPECIFIC', 'GENERAL');

-- 38. ROBOTS
CALL SeedTradingBySelectionTypes('trading_robots_quantity', 'Trading Robots Quantity', 'Star Method', 'ITEMS', 'ROBOTS', 'Star Robots', 1, 1, 'SPECIFIC', 'GENERAL');

-- 39. BADGES
CALL SeedTradingBySelectionTypes('trading_badges_quantity', 'Trading Badges Quantity', 'Star Method', 'ITEMS', 'BADGES', 'Star Badges', 1, 1, 'SPECIFIC', 'GENERAL');

-- 40. MECHA_BEASTS
CALL SeedTradingBySelectionTypes('trading_mecha_beasts_quantity', 'Trading Mecha Beasts Quantity', 'Star Method', 'ITEMS', 'MECHA_BEASTS', 'Star Mecha Beasts', 1, 1, 'SPECIFIC', 'GENERAL');

-- 41. RUNES
CALL SeedTradingBySelectionTypes('trading_runes_quantity', 'Trading Runes Quantity', 'Star Method', 'ITEMS', 'RUNES', 'Star Runes', 1, 1, 'SPECIFIC', 'GENERAL');

-- 42. FURNITURES
CALL SeedTradingBySelectionTypes('trading_furnitures_quantity', 'Trading Furnitures Quantity', 'Star Method', 'ITEMS', 'FURNITURES', 'Star Furnitures', 1, 1, 'SPECIFIC', 'GENERAL');

-- 43. FOODS
CALL SeedTradingBySelectionTypes('trading_foods_quantity', 'Trading Foods Quantity', 'Star Method', 'ITEMS', 'FOODS', 'Star Foods', 1, 1, 'SPECIFIC', 'GENERAL');

-- 44. BEVERAGES
CALL SeedTradingBySelectionTypes('trading_beverages_quantity', 'Trading Beverages Quantity', 'Star Method', 'ITEMS', 'BEVERAGES', 'Star Beverages', 1, 1, 'SPECIFIC', 'GENERAL');

-- 45. BUILDINGS
CALL SeedTradingBySelectionTypes('trading_buildings_quantity', 'Trading Buildings Quantity', 'Star Method', 'ITEMS', 'BUILDINGS', 'Star Buildings', 1, 1, 'SPECIFIC', 'GENERAL');

-- 46. PLANTS
CALL SeedTradingBySelectionTypes('trading_plants_quantity', 'Trading Plants Quantity', 'Star Method', 'ITEMS', 'PLANTS', 'Star Plants', 1, 1, 'SPECIFIC', 'GENERAL');

-- 47. FASHIONS
CALL SeedTradingBySelectionTypes('trading_fashions_quantity', 'Trading Fashions Quantity', 'Star Method', 'ITEMS', 'FASHIONS', 'Star Fashions', 1, 1, 'SPECIFIC', 'GENERAL');

-- 48. EMOJIS
CALL SeedTradingBySelectionTypes('trading_emojis_quantity', 'Trading Emojis Quantity', 'Star Method', 'ITEMS', 'EMOJIS', 'Star Emojis', 1, 1, 'SPECIFIC', 'GENERAL');

-- 49. OUTFITS
CALL SeedTradingBySelectionTypes('trading_outfits_quantity', 'Trading Outfits Quantity', 'Star Method', 'ITEMS', 'OUTFITS', 'Star Outfits', 1, 1, 'SPECIFIC', 'GENERAL');