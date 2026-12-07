-- -------------------------------------------------------- Card Heroes -----------------------------------------------------
INSERT INTO card_hero_emblem (card_hero_id, emblem_id)
WITH ranked_heroes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_heroes
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_heroes h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng hero nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_hero_emblem (card_hero_id, emblem_id)
WITH ranked_heroes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_heroes
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_heroes h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng hero nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_hero_emblem (card_hero_id, emblem_id)
WITH ranked_heroes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_heroes
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_heroes h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng hero nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_hero_emblem (card_hero_id, emblem_id)
WITH ranked_heroes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_heroes
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_heroes h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng hero nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_hero_emblem (card_hero_id, emblem_id)
WITH ranked_heroes AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_heroes
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_heroes h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng hero nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card captains -----------------------------------------------------
INSERT INTO card_captain_emblem (card_captain_id, emblem_id)
WITH ranked_captains AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_captains
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_captains h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng captain nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_captain_emblem (card_captain_id, emblem_id)
WITH ranked_captains AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_captains
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_captains h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng captain nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_captain_emblem (card_captain_id, emblem_id)
WITH ranked_captains AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_captains
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_captains h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng captain nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_captain_emblem (card_captain_id, emblem_id)
WITH ranked_captains AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_captains
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_captains h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng captain nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_captain_emblem (card_captain_id, emblem_id)
WITH ranked_captains AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_captains
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_captains h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng captain nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card colonels -----------------------------------------------------
INSERT INTO card_colonel_emblem (card_colonel_id, emblem_id)
WITH ranked_colonels AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_colonels
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_colonels h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng colonel nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_colonel_emblem (card_colonel_id, emblem_id)
WITH ranked_colonels AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_colonels
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_colonels h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng colonel nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_colonel_emblem (card_colonel_id, emblem_id)
WITH ranked_colonels AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_colonels
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_colonels h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng colonel nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_colonel_emblem (card_colonel_id, emblem_id)
WITH ranked_colonels AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_colonels
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_colonels h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng colonel nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_colonel_emblem (card_colonel_id, emblem_id)
WITH ranked_colonels AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_colonels
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_colonels h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng colonel nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card generals -----------------------------------------------------
INSERT INTO card_general_emblem (card_general_id, emblem_id)
WITH ranked_generals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_generals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_generals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng general nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_general_emblem (card_general_id, emblem_id)
WITH ranked_generals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_generals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_generals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng general nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_general_emblem (card_general_id, emblem_id)
WITH ranked_generals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_generals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_generals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng general nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_general_emblem (card_general_id, emblem_id)
WITH ranked_generals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_generals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_generals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng general nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_general_emblem (card_general_id, emblem_id)
WITH ranked_generals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_generals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_generals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng general nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card admirals -----------------------------------------------------
INSERT INTO card_admiral_emblem (card_admiral_id, emblem_id)
WITH ranked_admirals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_admirals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_admirals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng admiral nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_admiral_emblem (card_admiral_id, emblem_id)
WITH ranked_admirals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_admirals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_admirals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng admiral nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_admiral_emblem (card_admiral_id, emblem_id)
WITH ranked_admirals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_admirals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_admirals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng admiral nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_admiral_emblem (card_admiral_id, emblem_id)
WITH ranked_admirals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_admirals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_admirals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng admiral nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_admiral_emblem (card_admiral_id, emblem_id)
WITH ranked_admirals AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_admirals
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_admirals h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng admiral nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card monsters -----------------------------------------------------
INSERT INTO card_monster_emblem (card_monster_id, emblem_id)
WITH ranked_monsters AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_monsters
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_monsters h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng monster nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_monster_emblem (card_monster_id, emblem_id)
WITH ranked_monsters AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_monsters
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_monsters h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng monster nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_monster_emblem (card_monster_id, emblem_id)
WITH ranked_monsters AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_monsters
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_monsters h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng monster nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_monster_emblem (card_monster_id, emblem_id)
WITH ranked_monsters AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_monsters
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_monsters h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng monster nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_monster_emblem (card_monster_id, emblem_id)
WITH ranked_monsters AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_monsters
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_monsters h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng monster nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card spells -----------------------------------------------------
INSERT INTO card_spell_emblem (card_spell_id, emblem_id)
WITH ranked_spells AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_spells
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_spells h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng spell nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_spell_emblem (card_spell_id, emblem_id)
WITH ranked_spells AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_spells
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_spells h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng spell nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_spell_emblem (card_spell_id, emblem_id)
WITH ranked_spells AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_spells
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_spells h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng spell nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_spell_emblem (card_spell_id, emblem_id)
WITH ranked_spells AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_spells
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_spells h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng spell nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_spell_emblem (card_spell_id, emblem_id)
WITH ranked_spells AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_spells
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_spells h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng spell nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card militaries -----------------------------------------------------
INSERT INTO card_military_emblem (card_military_id, emblem_id)
WITH ranked_militaries AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_militaries
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_militaries h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng military nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_military_emblem (card_military_id, emblem_id)
WITH ranked_militaries AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_militaries
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_militaries h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng military nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_military_emblem (card_military_id, emblem_id)
WITH ranked_militaries AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_militaries
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_militaries h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng military nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_military_emblem (card_military_id, emblem_id)
WITH ranked_militaries AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_militaries
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_militaries h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng military nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_military_emblem (card_military_id, emblem_id)
WITH ranked_militaries AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_militaries
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_militaries h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng military nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;

-- -------------------------------------------------------- Card Soldiers -----------------------------------------------------
INSERT INTO card_soldier_emblem (card_soldier_id, emblem_id)
WITH ranked_soldiers AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_soldiers
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_A'
)
SELECT h.id, e.id
FROM ranked_soldiers h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng soldier nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_soldier_emblem (card_soldier_id, emblem_id)
WITH ranked_soldiers AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_soldiers
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_B'
)
SELECT h.id, e.id
FROM ranked_soldiers h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng soldier nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_soldier_emblem (card_soldier_id, emblem_id)
WITH ranked_soldiers AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_soldiers
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_C'
)
SELECT h.id, e.id
FROM ranked_soldiers h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng soldier nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_soldier_emblem (card_soldier_id, emblem_id)
WITH ranked_soldiers AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_soldiers
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_D'
)
SELECT h.id, e.id
FROM ranked_soldiers h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng soldier nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;
    
INSERT INTO card_soldier_emblem (card_soldier_id, emblem_id)
WITH ranked_soldiers AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY id) as rn
    FROM card_soldiers
),
ranked_emblems AS (
    SELECT id, ROW_NUMBER() OVER (ORDER BY RAND()) as rn
    FROM emblems
    WHERE type = 'Faction_E'
)
SELECT h.id, e.id
FROM ranked_soldiers h
JOIN ranked_emblems e 
    -- Dùng phép chia lấy dư để lặp lại emblem nếu số lượng soldier nhiều hơn emblem
    ON e.rn = ((h.rn - 1) % (SELECT COUNT(*) FROM ranked_emblems)) + 1;