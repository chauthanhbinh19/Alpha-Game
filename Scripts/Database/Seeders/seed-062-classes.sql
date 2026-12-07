-- -------------------------------------------------------- Card Heroes -----------------------------------------------------
INSERT INTO card_hero_class (card_hero_id, class_id)
WITH ranked_heroes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_heroes
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_heroes h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng hero nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card captains -----------------------------------------------------
INSERT INTO card_captain_class (card_captain_id, class_id)
WITH ranked_captains AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_captains
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_captains h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng captain nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card colonels -----------------------------------------------------
INSERT INTO card_colonel_class (card_colonel_id, class_id)
WITH ranked_colonels AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_colonels
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_colonels h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng colonel nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card generals -----------------------------------------------------
INSERT INTO card_general_class (card_general_id, class_id)
WITH ranked_generals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_generals
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_generals h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng general nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card admirals -----------------------------------------------------
INSERT INTO card_admiral_class (card_admiral_id, class_id)
WITH ranked_admirals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_admirals
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_admirals h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng admiral nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card monsters -----------------------------------------------------
INSERT INTO card_monster_class (card_monster_id, class_id)
WITH ranked_monsters AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_monsters
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_monsters h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng monster nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card spells -----------------------------------------------------
INSERT INTO card_spell_class (card_spell_id, class_id)
WITH ranked_spells AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_spells
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_spells h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng spell nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card militaries -----------------------------------------------------
INSERT INTO card_military_class (card_military_id, class_id)
WITH ranked_militaries AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_militaries
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_militaries h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng military nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;

-- -------------------------------------------------------- Card soldiers -----------------------------------------------------
INSERT INTO card_soldier_class (card_soldier_id, class_id)
WITH ranked_soldiers AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_soldiers
),
ranked_classes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM classes
)
SELECT h.id, e.id
FROM ranked_soldiers h
JOIN ranked_classes e 
    -- Dùng phép chia lấy dư để lặp lại class nếu số lượng soldier nhiều hơn class
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_classes)) + 1;