INSERT INTO skill_patterns (skill_id, pattern_id)
WITH RankedPatterns AS (
    -- Bước 1: Xáo trộn và đánh số thứ tự các pattern theo từng cell_number
    SELECT 
        id AS pattern_id,
        cell_number,
        ROW_NUMBER() OVER (PARTITION BY cell_number ORDER BY RAND()) - 1 AS pattern_rn,
        COUNT(*) OVER (PARTITION BY cell_number) AS max_patterns
    FROM patterns
),
RankedSkills AS (
    -- Bước 2: Đánh số thứ tự các skill theo từng target_count
    SELECT 
        id AS skill_id,
        target_count,
        ROW_NUMBER() OVER (PARTITION BY target_count ORDER BY RAND()) - 1 AS skill_rn
    FROM skills
),
MatchedSkills AS (
    -- Bước 3: Map trực tiếp cell_number = target_count xoay vòng
    SELECT 
        s.skill_id,
        p.pattern_id
    FROM RankedSkills s
    JOIN RankedPatterns p 
        ON s.target_count = p.cell_number 
       AND p.pattern_rn = (s.skill_rn % p.max_patterns)
)
-- Bước 4: Đẩy dữ liệu vào bảng
SELECT skill_id, pattern_id 
FROM MatchedSkills
WHERE pattern_id IS NOT NULL
-- GIẢI PHÁP: Bỏ hẳn chữ AS và dùng hàm VALUES() để lấy giá trị mới định chèn vào
ON DUPLICATE KEY UPDATE pattern_id = VALUES(pattern_id);