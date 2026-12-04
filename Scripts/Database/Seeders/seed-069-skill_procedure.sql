-- ====================================================================
-- Procedure - InsertTenSkillEffectsUltraDynamic
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS InsertTenSkillEffectsUltraDynamic$$

CREATE PROCEDURE InsertTenSkillEffectsUltraDynamic(
    -- Nhận trực tiếp ID và số lượng target từ câu SELECT bên ngoài của bạn
    IN p_skill_id VARCHAR(50),
    IN p_target_count INT,
    IN p_skill_type VARCHAR(50),
    IN p_skill_sub_type VARCHAR(50),
    
    -- Định nghĩa 10 dòng Effect (Kiểu xử lý: 'FIXED' hoặc 'RAND', kèm Giá trị)
    IN p_type_1 VARCHAR(10), IN p_val_1 VARCHAR(50),
    IN p_type_2 VARCHAR(10), IN p_val_2 VARCHAR(50),
    IN p_type_3 VARCHAR(10), IN p_val_3 VARCHAR(50),
    IN p_type_4 VARCHAR(10), IN p_val_4 VARCHAR(50),
    IN p_type_5 VARCHAR(10), IN p_val_5 VARCHAR(50),
    IN p_type_6 VARCHAR(10), IN p_val_6 VARCHAR(50),
    IN p_type_7 VARCHAR(10), IN p_val_7 VARCHAR(50),
    IN p_type_8 VARCHAR(10), IN p_val_8 VARCHAR(50),
    IN p_type_9 VARCHAR(10), IN p_val_9 VARCHAR(50),
    IN p_type_10 VARCHAR(10), IN p_val_10 VARCHAR(50)
)
BEGIN
    -- Các biến tính toán min/max
    DECLARE v_formula_val INT;
    DECLARE v_min_val INT;
    DECLARE v_max_val INT;

    -- Biến tạm chứa ID cuối cùng sẽ insert cho từng dòng
    DECLARE final_id_1, final_id_2, final_id_3, final_id_4, final_id_5 VARCHAR(50);
    DECLARE final_id_6, final_id_7, final_id_8, final_id_9, final_id_10 VARCHAR(50);

    -- Biến tạm chứa metadata random của từng dòng
    DECLARE phase_1, phase_2, phase_3, phase_4, phase_5 VARCHAR(50);
    DECLARE phase_6, phase_7, phase_8, phase_9, phase_10 VARCHAR(50);

    DECLARE cond_1, cond_2, cond_3, cond_4, cond_5 VARCHAR(255);
    DECLARE cond_6, cond_7, cond_8, cond_9, cond_10 VARCHAR(255);

    DECLARE tgt_1, tgt_2, tgt_3, tgt_4, tgt_5 VARCHAR(32);
    DECLARE tgt_6, tgt_7, tgt_8, tgt_9, tgt_10 VARCHAR(32);

    -- Chuỗi lưu danh sách ID đã dùng nhằm tránh trùng lặp khi random Effect ID
    DECLARE used_ids TEXT;

    -- 1. Tính toán giá trị min/max động theo công thức dựa trên p_target_count truyền vào
    SET v_formula_val = 300 * (11 - p_target_count);
    SET v_min_val = v_formula_val - 40;
    SET v_max_val = v_formula_val + 40;

    -- Reset danh sách ID đã sử dụng
    SET used_ids = '';

    -- ----------------------------------------------------------------
    -- BƯỚC 1: XỬ LÝ QUYẾT ĐỊNH ID CHO TỪNG DÒNG (TỪ 1 ĐẾN 10)
    -- ----------------------------------------------------------------

    -- DÒNG 1
    IF p_type_1 = 'FIXED' THEN SET final_id_1 = p_val_1;
    ELSE SELECT id INTO final_id_1 FROM effects WHERE id LIKE CONCAT(p_val_1, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_1) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_1);

    -- DÒNG 2
    IF p_type_2 = 'FIXED' THEN SET final_id_2 = p_val_2;
    ELSE SELECT id INTO final_id_2 FROM effects WHERE id LIKE CONCAT(p_val_2, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_2) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_2);

    -- DÒNG 3
    IF p_type_3 = 'FIXED' THEN SET final_id_3 = p_val_3;
    ELSE SELECT id INTO final_id_3 FROM effects WHERE id LIKE CONCAT(p_val_3, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_3) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_3);

    -- DÒNG 4
    IF p_type_4 = 'FIXED' THEN SET final_id_4 = p_val_4;
    ELSE SELECT id INTO final_id_4 FROM effects WHERE id LIKE CONCAT(p_val_4, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_4) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_4);

    -- DÒNG 5
    IF p_type_5 = 'FIXED' THEN SET final_id_5 = p_val_5;
    ELSE SELECT id INTO final_id_5 FROM effects WHERE id LIKE CONCAT(p_val_5, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_5) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_5);

    -- DÒNG 6
    IF p_type_6 = 'FIXED' THEN SET final_id_6 = p_val_6;
    ELSE SELECT id INTO final_id_6 FROM effects WHERE id LIKE CONCAT(p_val_6, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_6) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_6);

    -- DÒNG 7
    IF p_type_7 = 'FIXED' THEN SET final_id_7 = p_val_7;
    ELSE SELECT id INTO final_id_7 FROM effects WHERE id LIKE CONCAT(p_val_7, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_7) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_7);

    -- DÒNG 8
    IF p_type_8 = 'FIXED' THEN SET final_id_8 = p_val_8;
    ELSE SELECT id INTO final_id_8 FROM effects WHERE id LIKE CONCAT(p_val_8, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_8) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_8);

    -- DÒNG 9
    IF p_type_9 = 'FIXED' THEN SET final_id_9 = p_val_9;
    ELSE SELECT id INTO final_id_9 FROM effects WHERE id LIKE CONCAT(p_val_9, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_9) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF; SET used_ids = CONCAT_WS(',', used_ids, final_id_9);

    -- DÒNG 10
    IF p_type_10 = 'FIXED' THEN SET final_id_10 = p_val_10;
    ELSE SELECT id INTO final_id_10 FROM effects WHERE id LIKE CONCAT(p_val_10, 'EP%') AND CAST(SUBSTRING(id, LENGTH(p_val_10) + 3) AS UNSIGNED) BETWEEN 1 AND 49 AND NOT FIND_IN_SET(id, used_ids) ORDER BY RAND() LIMIT 1;
    END IF;

    -- ----------------------------------------------------------------
    -- BƯỚC 2: TIẾN HÀNH RANDOM METADATA ĐỘC LẬP CHO TỪNG DÒNG
    -- ----------------------------------------------------------------
    IF p_skill_type = 'Active' AND p_skill_sub_type IN ('DAMAGE', 'HEAL') THEN

        SET phase_1 = 'BATTLE_PHASE';
        SET phase_2 = 'BATTLE_PHASE';
        SET phase_3 = 'BATTLE_PHASE';
        SET phase_4 = 'BATTLE_PHASE';
        SET phase_5 = 'BATTLE_PHASE';
        SET phase_6 = 'BATTLE_PHASE';
        SET phase_7 = 'BATTLE_PHASE';
        SET phase_8 = 'BATTLE_PHASE';
        SET phase_9 = 'BATTLE_PHASE';
        SET phase_10 = 'BATTLE_PHASE';

    ELSE

        SET phase_1 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_2 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_3 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_4 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_5 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_6 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_7 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_8 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_9 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');
        SET phase_10 = ELT(FLOOR(RAND() * 3) + 1, 'START_PHASE', 'BATTLE_PHASE', 'END_PHASE');

    END IF;

    SET cond_1 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_2 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_3 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_4 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_5 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_6 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_7 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_8 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_9 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');
    SET cond_10 = ELT(FLOOR(RAND() * 18) + 1, 'ON_ATTACK', 'ON_HIT', 'ON_CRIT', 'ON_KILL', 'ON_MISS', 'ON_BE_ATTACKED', 'ON_BE_HIT', 'ON_DODGE', 'ON_BLOCK', 'ON_BE_CRIT', 'ON_DEATH', 'ON_REVIVE', 'ON_HEAL', 'ON_BE_HEALED', 'ON_BUFF_GAIN', 'ON_BUFF_REMOVE', 'ON_DEBUFF_GAIN', 'ON_DEBUFF_REMOVE');

    SET tgt_1 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_2 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_3 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_4 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_5 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_6 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_7 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_8 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_9 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');
    SET tgt_10 = ELT(FLOOR(RAND() * 3) + 1, 'PATTERN_MAIN', 'PATTERN_SPLASH', 'PATTERN_ALL');

    -- ----------------------------------------------------------------
    -- BƯỚC 3: THỰC THI INSERT 10 DÒNG CHO SKILL TRUYỀN VÀO (DÙNG p_skill_id)
    -- ----------------------------------------------------------------
    INSERT INTO skill_effect (skill_id, effect_id, min_value, max_value, trigger_phase, trigger_condition, is_stackable, is_removable, target_id)
    VALUES 
    (p_skill_id, final_id_1, v_min_val, v_max_val, phase_1, cond_1, FALSE, TRUE, tgt_1),
    (p_skill_id, final_id_2, v_min_val, v_max_val, phase_2, cond_2, FALSE, TRUE, tgt_2),
    (p_skill_id, final_id_3, v_min_val, v_max_val, phase_3, cond_3, FALSE, TRUE, tgt_3),
    (p_skill_id, final_id_4, v_min_val, v_max_val, phase_4, cond_4, FALSE, TRUE, tgt_4),
    (p_skill_id, final_id_5, v_min_val, v_max_val, phase_5, cond_5, FALSE, TRUE, tgt_5),
    (p_skill_id, final_id_6, v_min_val, v_max_val, phase_6, cond_6, FALSE, TRUE, tgt_6),
    (p_skill_id, final_id_7, v_min_val, v_max_val, phase_7, cond_7, FALSE, TRUE, tgt_7),
    (p_skill_id, final_id_8, v_min_val, v_max_val, phase_8, cond_8, FALSE, TRUE, tgt_8),
    (p_skill_id, final_id_9, v_min_val, v_max_val, phase_9, cond_9, FALSE, TRUE, tgt_9),
    (p_skill_id, final_id_10, v_min_val, v_max_val, phase_10, cond_10, FALSE, TRUE, tgt_10);

END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Active" - skill_sub_type = "DAMAGE" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GenerateActiveDamageSkillEffects$$

CREATE PROCEDURE GenerateActiveDamageSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill thỏa mãn điều kiện
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Active' AND skill_sub_type = 'DAMAGE';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1: 5 dòng đầu Damage FIXED, dòng 6-7 Break (EC5) RAND, dòng 8-10 Decrease (EC2) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC20EP50',
                'FIXED', 'EC20EP51',
                'FIXED', 'EC20EP52',
                'FIXED', 'EC20EP53',
                'FIXED', 'EC20EP54',
                'RAND', 'EC5',
                'RAND', 'EC5',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2: 5 dòng đầu Damage FIXED, dòng 6-7 Steal (EC10) RAND, dòng 8-10 Decrease (EC2) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC20EP50',
                'FIXED', 'EC20EP51',
                'FIXED', 'EC20EP52',
                'FIXED', 'EC20EP53',
                'FIXED', 'EC20EP54',
                'RAND', 'EC10',
                'RAND', 'EC10',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2'
            );

        ELSE
            -- NHÓM 3: 5 dòng đầu Damage FIXED, dòng 6-7 Copy (EC11) RAND, dòng 8-10 Decrease (EC2) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC20EP50',
                'FIXED', 'EC20EP51',
                'FIXED', 'EC20EP52',
                'FIXED', 'EC20EP53',
                'FIXED', 'EC20EP54',
                'RAND', 'EC11',
                'RAND', 'EC11',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Passive" - skill_sub_type = "DAMAGE" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GeneratePassiveDamageSkillEffects$$

CREATE PROCEDURE GeneratePassiveDamageSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill passive damage
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Passive' AND skill_sub_type = 'DAMAGE';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1: 5 dòng đầu Damage FIXED, dòng 6-7 Lock (EC4) RAND, dòng 8-10 Decrease (EC2) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC20EP50',
                'FIXED', 'EC20EP51',
                'FIXED', 'EC20EP52',
                'FIXED', 'EC20EP53',
                'FIXED', 'EC20EP54',
                'RAND', 'EC4',
                'RAND', 'EC4',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2: 5 dòng đầu Damage FIXED, dòng 6-7 Prevent (EC7) RAND, dòng 8-10 Decrease (EC2) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC20EP50',
                'FIXED', 'EC20EP51',
                'FIXED', 'EC20EP52',
                'FIXED', 'EC20EP53',
                'FIXED', 'EC20EP54',
                'RAND', 'EC7',
                'RAND', 'EC7',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2'
            );

        ELSE
            -- NHÓM 3: 5 dòng đầu Damage FIXED, dòng 6-7 Shorten (EC18) RAND, dòng 8-10 Decrease (EC2) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC20EP50',
                'FIXED', 'EC20EP51',
                'FIXED', 'EC20EP52',
                'FIXED', 'EC20EP53',
                'FIXED', 'EC20EP54',
                'RAND', 'EC18',
                'RAND', 'EC18',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Active" - skill_sub_type = "HEAL" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GenerateActiveHealSkillEffects$$

CREATE PROCEDURE GenerateActiveHealSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill active heal
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Active' AND skill_sub_type = 'HEAL';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1: 5 dòng đầu Heal FIXED, dòng 6-7 Restore (EC3) RAND, dòng 8-10 Increase (EC1) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC21EP50',
                'FIXED', 'EC21EP51',
                'FIXED', 'EC21EP52',
                'FIXED', 'EC21EP53',
                'FIXED', 'EC21EP54',
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2: 5 dòng đầu Heal FIXED, dòng 6-7 Convert (EC6) RAND, dòng 8-10 Increase (EC1) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC21EP50',
                'FIXED', 'EC21EP51',
                'FIXED', 'EC21EP52',
                'FIXED', 'EC21EP53',
                'FIXED', 'EC21EP54',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1'
            );

        ELSE
            -- NHÓM 3: 5 dòng đầu Heal FIXED, dòng 6-7 Transfer (EC12) RAND, dòng 8-10 Increase (EC1) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC21EP50',
                'FIXED', 'EC21EP51',
                'FIXED', 'EC21EP52',
                'FIXED', 'EC21EP53',
                'FIXED', 'EC21EP54',
                'RAND', 'EC12',
                'RAND', 'EC12',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Passive" - skill_sub_type = "HEAL" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GeneratePassiveHealSkillEffects$$

CREATE PROCEDURE GeneratePassiveHealSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill passive heal
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Passive' AND skill_sub_type = 'HEAL';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1: 5 dòng đầu Heal FIXED, dòng 6-7 Reverse (EC13) RAND, dòng 8-10 Increase (EC1) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC21EP50',
                'FIXED', 'EC21EP51',
                'FIXED', 'EC21EP52',
                'FIXED', 'EC21EP53',
                'FIXED', 'EC21EP54',
                'RAND', 'EC13',
                'RAND', 'EC13',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2: 5 dòng đầu Heal FIXED, dòng 6-7 Reflect (EC14) RAND, dòng 8-10 Increase (EC1) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC21EP50',
                'FIXED', 'EC21EP51',
                'FIXED', 'EC21EP52',
                'FIXED', 'EC21EP53',
                'FIXED', 'EC21EP54',
                'RAND', 'EC14',
                'RAND', 'EC14',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1'
            );

        ELSE
            -- NHÓM 3: 5 dòng đầu Heal FIXED, dòng 6-7 Extend (EC17) RAND, dòng 8-10 Increase (EC1) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'FIXED', 'EC21EP50',
                'FIXED', 'EC21EP51',
                'FIXED', 'EC21EP52',
                'FIXED', 'EC21EP53',
                'FIXED', 'EC21EP54',
                'RAND', 'EC17',
                'RAND', 'EC17',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Active" - skill_sub_type = "BUFF" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GenerateActiveBuffSkillEffects$$

CREATE PROCEDURE GenerateActiveBuffSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill active buff
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Active' AND skill_sub_type = 'BUFF';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1:
            -- 1->5: Increase (EC1) RAND
            -- 6->7: Extend (EC17) RAND
            -- 8->9: Reverse (EC13) RAND
            -- 10: Immunity (EC9) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC17',
                'RAND', 'EC17',
                'RAND', 'EC13',
                'RAND', 'EC13',
                'RAND', 'EC9'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2:
            -- 1->5: Increase (EC1) RAND
            -- 6->7: Restore (EC3) RAND
            -- 8->9: Reflect (EC14) RAND
            -- 10: Immunity (EC9) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC14',
                'RAND', 'EC14',
                'RAND', 'EC9'
            );

        ELSE
            -- NHÓM 3:
            -- 1->5: Increase (EC1) RAND
            -- 6: Convert (EC6) RAND
            -- 7: Prevent (EC7) RAND
            -- 8: Shorten (EC18) RAND
            -- 9: Lock (EC4) RAND
            -- 10: Set (EC8) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC6',
                'RAND', 'EC7',
                'RAND', 'EC18',
                'RAND', 'EC4',
                'RAND', 'EC8'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Passive" - skill_sub_type = "BUFF" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GeneratePassiveBuffSkillEffects$$

CREATE PROCEDURE GeneratePassiveBuffSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill passive buff
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Passive' AND skill_sub_type = 'BUFF';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1:
            -- 1->5: Increase (EC1) RAND
            -- 6->7: Extend (EC17) RAND
            -- 8->9: Reverse (EC13) RAND
            -- 10: Immunity (EC9) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC17',
                'RAND', 'EC17',
                'RAND', 'EC13',
                'RAND', 'EC13',
                'RAND', 'EC9'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2:
            -- 1->5: Increase (EC1) RAND
            -- 6->7: Restore (EC3) RAND
            -- 8->9: Reflect (EC14) RAND
            -- 10: Immunity (EC9) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC14',
                'RAND', 'EC14',
                'RAND', 'EC9'
            );

        ELSE
            -- NHÓM 3:
            -- 1->5: Increase (EC1) RAND
            -- 6->7: Prevent (EC7) RAND
            -- 8: Reverse (EC13) RAND
            -- 9: Extend (EC17) RAND
            -- 10: Set (EC8) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC1',
                'RAND', 'EC7',
                'RAND', 'EC7',
                'RAND', 'EC13',
                'RAND', 'EC17',
                'RAND', 'EC8'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Active" - skill_sub_type = "DEBUFF" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GenerateActiveDebuffSkillEffects$$

CREATE PROCEDURE GenerateActiveDebuffSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill active debuff
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Active' AND skill_sub_type = 'DEBUFF';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1:
            -- 1->5: Decrease (EC2) RAND
            -- 6: Lock (EC4) RAND
            -- 7: Prevent (EC7) RAND
            -- 8: Reverse (EC13) RAND
            -- 9: Shorten (EC18) RAND
            -- 10: Set (EC8) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC4',
                'RAND', 'EC7',
                'RAND', 'EC13',
                'RAND', 'EC18',
                'RAND', 'EC8'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2:
            -- 1->5: Decrease (EC2) RAND
            -- 6: Break (EC5) RAND
            -- 7: Lock (EC4) RAND
            -- 8: Prevent (EC7) RAND
            -- 9: Steal (EC10) RAND
            -- 10: Set (EC8) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC5',
                'RAND', 'EC4',
                'RAND', 'EC7',
                'RAND', 'EC10',
                'RAND', 'EC8'
            );

        ELSE
            -- NHÓM 3:
            -- 1->5: Decrease (EC2) RAND
            -- 6: Apply (EC15) RAND
            -- 7: Extend (EC17) RAND
            -- 8: Lock (EC4) RAND
            -- 9: Transfer (EC12) RAND
            -- 10: Convert (EC6) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC15',
                'RAND', 'EC17',
                'RAND', 'EC4',
                'RAND', 'EC12',
                'RAND', 'EC6'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Passive" - skill_sub_type = "DEBUFF" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GeneratePassiveDebuffSkillEffects$$

CREATE PROCEDURE GeneratePassiveDebuffSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill passive debuff
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Passive' AND skill_sub_type = 'DEBUFF';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random 1 số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1:
            -- 1->5: Decrease (EC2) RAND
            -- 6: Lock (EC4) RAND
            -- 7: Prevent (EC7) RAND
            -- 8: Reverse (EC13) RAND
            -- 9: Shorten (EC18) RAND
            -- 10: Set (EC8) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC4',
                'RAND', 'EC7',
                'RAND', 'EC13',
                'RAND', 'EC18',
                'RAND', 'EC8'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2:
            -- 1->5: Decrease (EC2) RAND
            -- 6: Break (EC5) RAND
            -- 7: Lock (EC4) RAND
            -- 8: Prevent (EC7) RAND
            -- 9: Steal (EC10) RAND
            -- 10: Set (EC8) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC5',
                'RAND', 'EC4',
                'RAND', 'EC7',
                'RAND', 'EC10',
                'RAND', 'EC8'
            );

        ELSE
            -- NHÓM 3:
            -- 1->5: Decrease (EC2) RAND
            -- 6: Apply (EC15) RAND
            -- 7: Extend (EC17) RAND
            -- 8: Lock (EC4) RAND
            -- 9: Transfer (EC12) RAND
            -- 10: Convert (EC6) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC2',
                'RAND', 'EC15',
                'RAND', 'EC17',
                'RAND', 'EC4',
                'RAND', 'EC12',
                'RAND', 'EC6'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Active" - skill_sub_type = "CLEANSE" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GenerateActiveCleanseSkillEffects$$

CREATE PROCEDURE GenerateActiveCleanseSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill active cleanse
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Active' AND skill_sub_type = 'CLEANSE';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random một số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1:
            -- 1->2: Restore (EC3) RAND
            -- 3->5: Convert (EC6) RAND
            -- 6->7: Remove (EC16) RAND
            -- 8: Immunity (EC9) RAND
            -- 9: Reverse (EC13) RAND
            -- 10: Shorten (EC18) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC16',
                'RAND', 'EC16',
                'RAND', 'EC9',
                'RAND', 'EC13',
                'RAND', 'EC18'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2:
            -- 1->2: Restore (EC3) RAND
            -- 3->5: Convert (EC6) RAND
            -- 6->7: Remove (EC16) RAND
            -- 8: Prevent (EC7) RAND
            -- 9: Set (EC8) RAND
            -- 10: Extend (EC17) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC16',
                'RAND', 'EC16',
                'RAND', 'EC7',
                'RAND', 'EC8',
                'RAND', 'EC17'
            );

        ELSE
            -- NHÓM 3:
            -- 1->2: Restore (EC3) RAND
            -- 3->5: Convert (EC6) RAND
            -- 6->7: Remove (EC16) RAND
            -- 8: Lock (EC4) RAND
            -- 9: Prevent (EC7) RAND
            -- 10: Shorten (EC18) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC16',
                'RAND', 'EC16',
                'RAND', 'EC4',
                'RAND', 'EC7',
                'RAND', 'EC18'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- ====================================================================
-- Skill - skill_type = "Passive" - skill_sub_type = "CLEANSE" (Bắt buộc theo công thức dưới)
-- ====================================================================

DELIMITER $$

DROP PROCEDURE IF EXISTS GeneratePassiveCleanseSkillEffects$$

CREATE PROCEDURE GeneratePassiveCleanseSkillEffects()
BEGIN
    -- Khai báo các biến để đọc dữ liệu từ Cursor
    DECLARE v_skill_id VARCHAR(50);
    DECLARE v_target_count INT;
    DECLARE v_skill_type VARCHAR(50);
    DECLARE v_skill_sub_type VARCHAR(50);
    
    -- Biến điều khiển vòng lặp Cursor
    DECLARE done INT DEFAULT FALSE;
    
    -- Biến lưu kết quả random nhóm (1, 2, hoặc 3)
    DECLARE chosen_group INT;
    
    -- Khai báo Cursor lấy toàn bộ skill passive cleanse
    DECLARE skill_cursor CURSOR FOR 
        SELECT id, target_count, skill_type, skill_sub_type
        FROM skills 
        WHERE skill_type = 'Passive' AND skill_sub_type = 'CLEANSE';
        
    -- Handler để kết thúc vòng lặp khi duyệt hết dữ liệu
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = TRUE;

    -- Mở Cursor để bắt đầu duyệt
    OPEN skill_cursor;

    read_loop: LOOP
        FETCH skill_cursor INTO v_skill_id, v_target_count, v_skill_type, v_skill_sub_type;
        
        IF done THEN
            LEAVE read_loop;
        END IF;

        -- Random một số nguyên ngẫu nhiên từ 1 đến 3 đại diện cho 3 nhóm cấu hình
        SET chosen_group = FLOOR(RAND() * 3) + 1;

        -- Rẽ nhánh gọi Procedure gốc tùy theo nhóm được chọn ngẫu nhiên
        IF chosen_group = 1 THEN
            -- NHÓM 1:
            -- 1->2: Restore (EC3) RAND
            -- 3->5: Convert (EC6) RAND
            -- 6->7: Remove (EC16) RAND
            -- 8: Immunity (EC9) RAND
            -- 9: Reverse (EC13) RAND
            -- 10: Shorten (EC18) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC16',
                'RAND', 'EC16',
                'RAND', 'EC9',
                'RAND', 'EC13',
                'RAND', 'EC18'
            );

        ELSEIF chosen_group = 2 THEN
            -- NHÓM 2:
            -- 1->2: Restore (EC3) RAND
            -- 3->5: Convert (EC6) RAND
            -- 6->7: Remove (EC16) RAND
            -- 8: Prevent (EC7) RAND
            -- 9: Set (EC8) RAND
            -- 10: Extend (EC17) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC16',
                'RAND', 'EC16',
                'RAND', 'EC7',
                'RAND', 'EC8',
                'RAND', 'EC17'
            );

        ELSE
            -- NHÓM 3:
            -- 1->2: Restore (EC3) RAND
            -- 3->5: Convert (EC6) RAND
            -- 6->7: Remove (EC16) RAND
            -- 8: Lock (EC4) RAND
            -- 9: Prevent (EC7) RAND
            -- 10: Shorten (EC18) RAND
            CALL InsertTenSkillEffectsUltraDynamic(
                v_skill_id, v_target_count, v_skill_type, v_skill_sub_type,
                'RAND', 'EC3',
                'RAND', 'EC3',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC6',
                'RAND', 'EC16',
                'RAND', 'EC16',
                'RAND', 'EC4',
                'RAND', 'EC7',
                'RAND', 'EC18'
            );
        END IF;

    END LOOP;

    -- Đóng Cursor giải phóng bộ nhớ
    CLOSE skill_cursor;
END$$

DELIMITER ;

-- 1. Nhóm DAMAGE
CALL GenerateActiveDamageSkillEffects();
CALL GeneratePassiveDamageSkillEffects();

-- 2. Nhóm HEAL
CALL GenerateActiveHealSkillEffects();
CALL GeneratePassiveHealSkillEffects();

-- 3. Nhóm BUFF
CALL GenerateActiveBuffSkillEffects();
CALL GeneratePassiveBuffSkillEffects();

-- 4. Nhóm DEBUFF
CALL GenerateActiveDebuffSkillEffects();
CALL GeneratePassiveDebuffSkillEffects();

-- 5. Nhóm CLEANSE
CALL GenerateActiveCleanseSkillEffects();
CALL GeneratePassiveCleanseSkillEffects();