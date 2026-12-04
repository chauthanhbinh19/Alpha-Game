use alpha;

-- =====================================================================
-- Update skill_type
-- =====================================================================
-- Set Normal
update skills set target_count = 1
where type = 'Normal' and skill_type = 'Active';
-- Set Alternative
update skills set target_count = FLOOR(2 + (RAND() * 3))
where type = 'Alternative' and skill_type = 'Active';
update skills set target_count = 10
where type = 'Alternative' and skill_type = 'Passive';
-- Set Celestial
update skills set target_count = FLOOR(4 + (RAND() * 3))
where type = 'Celestial' and skill_type = 'Active';
update skills set target_count = 10
where type = 'Celestial' and skill_type = 'Passive';
-- Set Divine
update skills set target_count = FLOOR(6 + (RAND() * 4))
where type = 'Divine' and skill_type = 'Active';
update skills set target_count = 10
where type = 'Divine' and skill_type = 'Passive';
-- Set Forces
update skills set target_count = 1
where type = 'Forces' and skill_type = 'Active';
update skills set target_count = 10
where type = 'Forces' and skill_type = 'Passive';
-- Set Main
update skills set target_count = FLOOR(2 + (RAND() * 9))
where type = 'Main' and skill_type = 'Active';
update skills set target_count = 1
where type = 'Main' and skill_type = 'Passive';
-- Set Teamwork
update skills set target_count = 10
where type = 'Teamwork' and skill_type = 'Active';
-- Set Transcendence
update skills set target_count = 10
where type = 'Transcendence' and skill_type = 'Active';

-- =====================================================================
-- Update skill_sub_type
-- =====================================================================
UPDATE skills 
SET skill_sub_type = CASE 
    -- Xét riêng cho các Skill thuộc loại 'Active'
    WHEN skill_type = 'Active' THEN 
        IF(RAND() < 0.60, 
            -- 60% tỉ lệ rơi vào DAMAGE
            'DAMAGE', 
            -- 40% tỉ lệ còn lại bốc ngẫu nhiên từ các loại khác (Loại trừ DAMAGE và SUMMON)
            (
                SELECT sub_type_code 
                FROM skill_sub_types 
                WHERE is_deleted = FALSE 
                  AND is_active = TRUE 
                  AND sub_type_code NOT IN ('DAMAGE', 'SUMMON')
                ORDER BY RAND() 
                LIMIT 1
            )
        )
    -- Nếu skill_type không phải Active, bốc ngẫu nhiên từ danh sách (Loại trừ SUMMON)
    ELSE 
        (
            SELECT sub_type_code 
            FROM skill_sub_types 
            WHERE is_deleted = FALSE 
              AND is_active = TRUE
              AND sub_type_code != 'SUMMON'
            ORDER BY RAND() 
            LIMIT 1
        )
END;

-- =====================================================================
-- Update target_type dựa trên skill_sub_type
-- =====================================================================
UPDATE skills 
SET target_type = CASE 
    -- Nếu là kỹ năng gây sát thương (DAMAGE) -> Nhắm vào ENEMY (Kẻ địch)
    WHEN skill_sub_type = 'DAMAGE' THEN 'ENEMY'
    
    -- Nếu là kỹ năng bất lợi (DEBUFF) -> Nhắm vào ENEMY (Kẻ địch)
    WHEN skill_sub_type = 'DEBUFF' THEN 'ENEMY'
    
    -- Nếu là hồi máu (HEAL) -> Ngẫu nhiên 50% SELF (Bản thân) hoặc 50% ALLY (Đồng đội)
    WHEN skill_sub_type = 'HEAL' THEN IF(RAND() < 0.5, 'SELF', 'ALLY')
    
    -- Nếu là tăng lợi ích (BUFF) -> Ngẫu nhiên 50% SELF hoặc 50% ALLY
    WHEN skill_sub_type = 'BUFF' THEN IF(RAND() < 0.5, 'SELF', 'ALLY')
    
    -- Nếu là giải hiệu ứng xấu (CLEANSE) -> Ngẫu nhiên 50% SELF hoặc 50% ALLY
    WHEN skill_sub_type = 'CLEANSE' THEN IF(RAND() < 0.5, 'SELF', 'ALLY')
    
    -- Dự phòng trường hợp các sub_type khác không nằm trong danh sách trên thì giữ nguyên target_type cũ
    ELSE target_type 
END;
