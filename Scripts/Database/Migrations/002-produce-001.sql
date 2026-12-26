-- Procedure: sp_add_user_item_chest

DROP PROCEDURE IF EXISTS `sp_add_user_item_chest`;

CREATE PROCEDURE sp_add_user_item_chest(
    IN p_user_id VARCHAR(32),
    IN p_item_id VARCHAR(32),
    IN p_quantity DOUBLE
)
BEGIN
    -- 1. Kiểm tra xem item_id có cấu hình sequence nào đang active không
    IF EXISTS (
        SELECT 1 
        FROM item_chest_configs 
        WHERE item_id = p_item_id 
          AND is_active = TRUE 
          AND is_deleted = FALSE
    ) THEN
        -- Nếu CÓ sequence: Insert toàn bộ các sequence tìm thấy
        INSERT INTO user_items (user_id, item_id, sequence_index, quantity)
        SELECT 
            p_user_id,
            p_item_id,
            sequence_index,
            p_quantity
        FROM item_chest_configs
        WHERE item_id = p_item_id 
          AND is_active = TRUE 
          AND is_deleted = FALSE
        ON DUPLICATE KEY UPDATE 
            quantity = quantity + VALUES(quantity),
            updated_at = CURRENT_TIMESTAMP;

    ELSE
        -- Nếu KHÔNG CÓ sequence nào: Insert mặc định với sequence_index = 0
        INSERT INTO user_items (user_id, item_id, sequence_index, quantity)
        VALUES (p_user_id, p_item_id, 0, p_quantity)
        ON DUPLICATE KEY UPDATE 
            quantity = quantity + VALUES(quantity),
            updated_at = CURRENT_TIMESTAMP;
    END IF;
END;

-- Procedure: SeedRecipeLevelItems

DROP PROCEDURE IF EXISTS `SeedRecipeLevelItems`;

CREATE PROCEDURE SeedRecipeLevelItems (
    IN p_recipe_id        VARCHAR(255),
    IN p_recipe_name      VARCHAR(100),
    IN p_recipe_level_id  VARCHAR(255),
    IN p_items_json       JSON,
    IN p_quantity         DOUBLE,
    IN p_item_value       DOUBLE
)
BEGIN
    -- 1. Insert/Update công thức chính (recipes)
    INSERT INTO recipes (id, name)
    VALUES (p_recipe_id, p_recipe_name)
    ON DUPLICATE KEY UPDATE name = VALUES(name);

    -- 2. Insert liên kết giữa recipe và recipe_level vào bảng trung gian recipe_details
    INSERT INTO recipe_details (recipe_id, recipe_level_id)
    VALUES (p_recipe_id, p_recipe_level_id)
    ON DUPLICATE KEY UPDATE recipe_id = VALUES(recipe_id);

    -- 3. Insert các item tương ứng vào recipe_level_items
    INSERT INTO recipe_level_items (
        recipe_id,
        recipe_level_id,
        item_id,
        object_type,
        quantity,
        item_value
    )
    SELECT
        p_recipe_id,
        rd.recipe_level_id,
        i.id,
        'ITEMS',
        p_quantity,
        p_item_value
    FROM recipe_details rd
    JOIN JSON_TABLE(
        p_items_json,
        '$[*]' COLUMNS (item_name VARCHAR(100) PATH '$')
    ) jt
    JOIN items i ON i.name = jt.item_name
    WHERE rd.recipe_id = p_recipe_id 
      AND rd.recipe_level_id = p_recipe_level_id
    ON DUPLICATE KEY UPDATE 
        quantity = VALUES(quantity),
        item_value = VALUES(item_value);
END;

-- Procedure: SeedRecipeLevelItems2

DROP PROCEDURE IF EXISTS `SeedRecipeLevelItems2`;

CREATE PROCEDURE SeedRecipeLevelItems2 (
    IN p_recipe_id        VARCHAR(255),
    IN p_recipe_name      VARCHAR(255),
    IN p_recipe_type      VARCHAR(255),
    IN p_recipe_level_id  VARCHAR(255),
    IN p_items_json       JSON,
    IN p_quantity         DOUBLE,
    IN p_item_value       DOUBLE
)
BEGIN
    -- 1. Insert/Update công thức chính (recipes)
    INSERT INTO recipes (id, name, type)
    VALUES (p_recipe_id, p_recipe_name, p_recipe_type)
    ON DUPLICATE KEY UPDATE
        name = VALUES(name),
        type = VALUES(type);

    -- 2. Insert liên kết giữa recipe và recipe_level vào bảng trung gian recipe_details
    INSERT INTO recipe_details (recipe_id, recipe_level_id)
    VALUES (p_recipe_id, p_recipe_level_id)
    ON DUPLICATE KEY UPDATE recipe_id = VALUES(recipe_id);

    -- 3. Insert các item tương ứng vào recipe_level_items
    INSERT INTO recipe_level_items (
        recipe_id,
        recipe_level_id,
        item_id,
        object_type,
        quantity,
        item_value
    )
    SELECT
        p_recipe_id,
        rd.recipe_level_id,
        i.id,
        'ITEMS',
        p_quantity,
        p_item_value
    FROM recipe_details rd
    JOIN JSON_TABLE(
        p_items_json,
        '$[*]' COLUMNS (item_name VARCHAR(100) PATH '$')
    ) jt
    JOIN items i ON i.name = jt.item_name
    WHERE rd.recipe_id = p_recipe_id 
      AND rd.recipe_level_id = p_recipe_level_id
    ON DUPLICATE KEY UPDATE 
        quantity = VALUES(quantity),
        item_value = VALUES(item_value);
END;