-- Procedure: sp_insert_item_chest_config_dynamic_v2

DROP PROCEDURE IF EXISTS `sp_insert_item_chest_config_dynamic_v2`;

CREATE PROCEDURE sp_insert_item_chest_config_dynamic_v2(
    IN p_item_name VARCHAR(255),    -- Tên item trong bảng items
    IN p_table_name VARCHAR(64),    -- Tên bảng chứa list ID (ví dụ: 'card_heroes', 'items')
    IN p_object_type VARCHAR(100),  -- Loại object (ví dụ: 'CARD_HEROES', 'ITEM')
    IN p_type VARCHAR(100),         -- Filter theo type (Ví dụ: 'SSR', 'FIRE', hoặc 'ALL')
    IN p_rare VARCHAR(100),         -- Filter theo rare (Bỏ qua nếu p_table_name = 'items')
    IN p_name VARCHAR(255),         -- Filter theo name chứa từ khóa (Ví dụ: 'Equipment' hoặc 'ALL')
    IN p_min_quantity BIGINT,       -- Số lượng tối thiểu
    IN p_max_quantity BIGINT,       -- Số lượng tối đa
    IN p_drop_rate DOUBLE           -- Tỷ lệ rớt (ví dụ: 100.0)
)
BEGIN
    DECLARE v_item_id VARCHAR(32);

    -- 1. Lấy id của Item theo tên truyền vào VÀ lọc cố định type = 'Chest'
    SELECT id INTO v_item_id 
    FROM items 
    WHERE name = p_item_name 
      AND type = 'Chest' 
      AND is_deleted = FALSE 
    LIMIT 1;

    -- Kiểm tra nếu không tìm thấy Item thì báo lỗi
    IF v_item_id IS NULL THEN
        SIGNAL SQLSTATE '45000' 
        SET MESSAGE_TEXT = 'Không tìm thấy item_id với type = Chest tương ứng với tên truyền vào!';
    END IF;

    -- 2. Tạo bảng tạm bằng Dynamic SQL kết hợp lọc theo p_type, p_rare và p_name (LIKE)
    DROP TEMPORARY TABLE IF EXISTS tmp_sorted_objects;
    
    SET @sql_create_tmp = CONCAT('
        CREATE TEMPORARY TABLE tmp_sorted_objects AS
        SELECT 
            id AS object_id,
            ', QUOTE(p_object_type), ' AS object_type,
            ROW_NUMBER() OVER (ORDER BY LENGTH(id) ASC, id ASC) AS row_num
        FROM ', p_table_name, '
        WHERE is_deleted = FALSE ',
        -- ĐK 1: Filter theo type của object
        CASE 
            WHEN p_type IS NOT NULL AND UPPER(p_type) != 'ALL' 
            THEN CONCAT(' AND type = ', QUOTE(p_type))
            ELSE '' 
        END,
        -- ĐK 2: Filter theo rare của object (BỎ QUA nếu p_table_name = 'items')
        CASE 
            WHEN LOWER(p_table_name) != 'items' 
                 AND p_rare IS NOT NULL 
                 AND UPPER(p_rare) != 'ALL' 
            THEN CONCAT(' AND rare = ', QUOTE(p_rare))
            ELSE '' 
        END,
        -- ĐK 3: Filter theo name của object bằng LIKE %p_name%
        CASE 
            WHEN p_name IS NOT NULL AND UPPER(p_name) != 'ALL' 
            THEN CONCAT(' AND name LIKE ', QUOTE(CONCAT('%', p_name, '%')))
            ELSE '' 
        END, ';
    ');

    PREPARE stmt FROM @sql_create_tmp;
    EXECUTE stmt;
    DEALLOCATE PREPARE stmt;

    -- 3. INSERT vào bảng cha: item_chest_configs
    INSERT INTO item_chest_configs (item_id, sequence_index, name)
    SELECT 
        v_item_id,
        seq.sequence_index,
        CONCAT('Sequence ', seq.sequence_index) AS name
    FROM (
        SELECT DISTINCT CEIL(row_num / 100.0) AS sequence_index
        FROM tmp_sorted_objects
    ) seq
    ON DUPLICATE KEY UPDATE 
        updated_at = CURRENT_TIMESTAMP,
        is_deleted = FALSE;

    -- 4. INSERT vào bảng chi tiết: item_chest_configs_detail
    INSERT INTO item_chest_configs_detail (
        item_id, 
        sequence_index, 
        object_id, 
        object_type, 
        min_quantity, 
        max_quantity, 
        drop_rate
    )
    SELECT 
        v_item_id,
        CEIL(obj.row_num / 100.0) AS sequence_index,
        obj.object_id,
        obj.object_type,
        p_min_quantity,
        p_max_quantity,
        p_drop_rate
    FROM tmp_sorted_objects obj
    ON DUPLICATE KEY UPDATE
        min_quantity = VALUES(min_quantity),
        max_quantity = VALUES(max_quantity),
        drop_rate = VALUES(drop_rate),
        is_deleted = FALSE;

    -- Dọn dẹp bảng tạm
    DROP TEMPORARY TABLE IF EXISTS tmp_sorted_objects;
END;
