
-- =====================================================
-- Achievements
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S1','Achievements Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Achievement Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S1') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S1';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S1' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ACHIEVEMENTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM achievements a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alchemies
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S2','Alchemies Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Alchemy Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S2') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S2';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S2' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ALCHEMIES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM alchemies a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Architectures
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S3','Architectures Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Architecture Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S3') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S3';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S3' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ARCHITECTURES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM architectures a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Artifacts
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S4','Artifacts Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Artifact Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S4') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S4';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S4' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ARTIFACTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM artifacts a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Artworks
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S5','Artworks Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Artwork Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S5') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S5';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S5' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ARTWORKS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM artworks a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Avatars
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S6','Avatars Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Avatar Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S6') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S6';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S6' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'AVATARS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM avatars a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Badges
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S7','Badges Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Badge Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S7') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S7';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S7' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'BADGES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM badges a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Beverages
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S8','Beverages Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Beverage Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S8') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S8';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S8' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'BEVERAGES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM beverages a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Books
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S9','Books Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Book Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S9') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S9';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S9' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'BOOKS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM books a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Borders
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S10','Borders Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Border Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S10') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S10';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S10' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'BORDERS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM borders a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Buildings
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S11','Buildings Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Building Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S11') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S11';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S11' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'BUILDINGS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM buildings a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Admirals
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S12','Card Admirals Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Admiral Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S12') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S12';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S12' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_ADMIRALS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_admirals a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Captains
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S13','Card Captains Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Captain Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S13') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S13';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S13' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_CAPTAINS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_captains a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Colonels
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S14','Card Colonels Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Colonel Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S14') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S14';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S14' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_COLONELS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_colonels a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Generals
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S15','Card Generals Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card General Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S15') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S15';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S15' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_GENERALS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_generals a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Heroes
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S16','Card Heroes Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Hero Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S16') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S16';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S16' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_HEROES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_heroes a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Lives
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S17','Card Lives Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Life Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S17') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S17';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S17' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_LIVES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_lives a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Militaries
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S18','Card Militaries Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Military Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S18') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S18';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S18' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_MILITARIES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_militaries a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Monsters
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S19','Card Monsters Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Monster Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S19') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S19';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S19' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_MONSTERS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_monsters a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Soldiers
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S20','Card Soldiers Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Soldier Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S20') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S20';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S20' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_SOLDIERS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_soldiers a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Card Spells
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S21','Card Spells Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Card Spell Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S21') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S21';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S21' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CARD_SPELLS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM card_spells a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Collaboration Equipments
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S22','Collaboration Equipments Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Collaboration Equipment Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S22') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S22';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S22' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'COLLABORATION_EQUIPMENTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM collaboration_equipments a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Collaborations
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S23','Collaborations Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Collaboration Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S23') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S23';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S23' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'COLLABORATIONS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM collaborations a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Cores
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S24','Cores Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Core Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S24') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S24';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S24' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'CORES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM cores a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Emojis
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S25','Emojis Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Emoji Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S25') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S25';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S25' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'EMOJIS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM emojis a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Equipments
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S26','Equipments Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Equipment Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S26') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S26';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S26' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'EQUIPMENTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM equipments a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Fashions
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S27','Fashions Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Fashion Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S27') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S27';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S27' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'FASHIONS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM fashions a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Foods
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S28','Foods Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Food Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S28') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S28';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S28' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'FOODS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM foods a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Forges
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S29','Forges Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Forge Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S29') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S29';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S29' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'FORGES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM forges a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Furnitures
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S30','Furnitures Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Furniture Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S30') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S30';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S30' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'FURNITURES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM furnitures a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Magic Formation Circles
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S31','Magic Formation Circles Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Magic Formation Circle Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S31') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S31';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S31' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'MAGIC_FORMATION_CIRCLES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM magic_formation_circles a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Mecha Beasts
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S32','Mecha Beasts Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Mecha Beast Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S32') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S32';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S32' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'MECHA_BEASTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM mecha_beasts a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Medals
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S33','Medals Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Medal Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S33') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S33';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S33' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'MEDALS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM medals a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Pets
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S34','Pets Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Pet Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S34') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S34';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S34' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'PETS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM pets a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Plants
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S35','Plants Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Plant Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S35') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S35';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S35' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'PLANTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM plants a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Puppets
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S36','Puppets Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Puppet Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S36') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S36';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S36' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'PUPPETS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM puppets a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Relics
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S37','Relics Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Relic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S37') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S37';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S37' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'RELICS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM relics a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Robots
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S38','Robots Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Robot Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S38') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S38';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S38' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ROBOTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM robots a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Runes
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S39','Runes Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Rune Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S39') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S39';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S39' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'RUNES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM runes a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Skills
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S40','Skills Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Skill Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S40') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S40';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S40' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'SKILLS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM skills a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Spirit Beasts
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S41','Spirit Beasts Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Spirit Beast Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S41') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S41';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S41' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'SPIRIT_BEASTS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM spirit_beasts a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Spirit Cards
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S42','Spirit Cards Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Spirit Card Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S42') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S42';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S42' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'SPIRIT_CARDS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM spirit_cards a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Symbols
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S43','Symbols Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Symbol Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S43') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S43';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S43' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'SYMBOLS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM symbols a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Talismans
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S44','Talismans Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Talisman Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S44') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S44';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S44' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'TALISMANS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM talismans a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Technologies
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S45','Technologies Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Technology Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S45') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S45';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S45' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'TECHNOLOGIES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM technologies a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Titles
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S46','Titles Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Title Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S46') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S46';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S46' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'TITLES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM titles a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Vehicles
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S47','Vehicles Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Vehicle Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S47') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S47';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S47' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'VEHICLES' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM vehicles a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Weapons
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S48','Weapons Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Weapon Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S48') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S48';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S48' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'WEAPONS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM weapons a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Outfits
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('S49','Outfits Shop','GENERAL','WEEKLY','');

SET @name = 'Synthetic Reverie Outfit Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'S49') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'S49';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'S49' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'OUTFITS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    100 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM outfits a
CROSS JOIN currencies c
WHERE c.name = @name
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;


-- =====================================================
-- Alliteria Campaign World A
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC1','Alliteria Campaign World A Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign A Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC1') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC1';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC1' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Archive'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World B
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC2','Alliteria Campaign World B Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign B Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC2') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC2';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC2' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'HICA'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World C
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC3','Alliteria Campaign World C Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign C Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC3') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC3';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC3' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'HICB'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World D
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC4','Alliteria Campaign World D Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign D Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC4') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC4';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC4' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HIDC'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World E
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC5','Alliteria Campaign World E Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign E Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC5') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC5';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC5' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HIEN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World F
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC6','Alliteria Campaign World F Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign F Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC6') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC6';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC6' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HIHN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World G
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC7','Alliteria Campaign World G Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign G Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC7') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC7';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC7' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HIIN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World H
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC8','Alliteria Campaign World H Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign H Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC8') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC8';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC8' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HIRN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World I
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC9','Alliteria Campaign World I Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign I Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC9') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC9';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC9' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HISN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World J
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC10','Alliteria Campaign World J Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign J Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC10') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC10';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC10' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'HITN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World K
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC11','Alliteria Campaign World K Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign K Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC11') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC11';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC11' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'SSWN'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World L
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC12','Alliteria Campaign World L Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign L Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC12') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC12';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC12' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Universe'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World M
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC13','Alliteria Campaign World M Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign M Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC13') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC13';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC13' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Module'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World N
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC14','Alliteria Campaign World N Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign N Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC14') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC14';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC14' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'Upgrade'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World O
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC15','Alliteria Campaign World O Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign O Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC15') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC15';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC15' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Bait'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World P
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC16','Alliteria Campaign World P Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign P Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC16') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC16';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC16' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Capsule'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World Q
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC17','Alliteria Campaign World Q Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign Q Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC17') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC17';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC17' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Crystal'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World R
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC18','Alliteria Campaign World R Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign R Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC18') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC18';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC18' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Matrix'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World S
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC19','Alliteria Campaign World S Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign S Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC19') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC19';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC19' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Orb'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World T
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC20','Alliteria Campaign World T Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign T Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC20') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC20';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC20' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Potion'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World U
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC21','Alliteria Campaign World U Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign U Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC21') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC21';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC21' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Product'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World V
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC22','Alliteria Campaign World V Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign V Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC22') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC22';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC22' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Painting'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World W
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC23','Alliteria Campaign World W Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign W Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC23') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC23';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC23' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Seed'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World X
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC24','Alliteria Campaign World X Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign X Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC24') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC24';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC24' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = 'Ingredients'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World Y
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC25','Alliteria Campaign World Y Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign Y Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC25') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC25';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC25' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name and a.type = ''
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Campaign World Z
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC26','Alliteria Campaign World Z Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Campaign Z Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC26') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC26';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC26' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name AND a.type = 'Gem'
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Bronze Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC27','Alliteria Dark World Bronze Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Bronze Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC27') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC27';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC27' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Silver Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC28','Alliteria Dark World Silver Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Silver Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC28') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC28';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC28' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Emerald Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC29','Alliteria Dark World Emerald Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Emerald Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC29') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC29';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC29' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Amethyst Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC30','Alliteria Dark World Amethyst Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Amethyst Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC30') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC30';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC30' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Gold Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC31','Alliteria Dark World Gold Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Gold Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC31') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC31';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC31' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Diamond Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC32','Alliteria Dark World Diamond Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Diamond Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC32') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC32';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC32' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Dark World Solar Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC33','Alliteria Dark World Solar Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Dark World Solar Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC33') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC33';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC33' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Bronze Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC34','Alliteria Light World Bronze Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Bronze Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC34') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC34';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC34' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Silver Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC35','Alliteria Light World Silver Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Silver Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC35') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC35';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC35' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Emerald Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC36','Alliteria Light World Emerald Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Emerald Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC36') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC36';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC36' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Amethyst Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC37','Alliteria Light World Amethyst Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Amethyst Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC37') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC37';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC37' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Gold Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC38','Alliteria Light World Gold Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Gold Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC38') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC38';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC38' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Diamond Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC39','Alliteria Light World Diamond Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Diamond Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC39') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC39';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC39' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Light World Solar Mythic
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SC40','Alliteria Light World Solar Mythic Shop','GENERAL','WEEKLY','');

SET @name = 'Alliteria Light World Solar Mythic Coin';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SC40') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SC40';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SC40' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 1
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA1','Alliteria Path Number 1 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA1') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA1';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA1' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 2
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA2','Alliteria Path Number 2 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA2') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA2';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA2' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 3
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA3','Alliteria Path Number 3 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA3') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA3';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA3' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 4
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA4','Alliteria Path Number 4 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA4') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA4';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA4' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 5
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA5','Alliteria Path Number 5 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA5') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA5';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA5' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 6
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA6','Alliteria Path Number 6 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA6') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA6';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA6' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 7
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA7','Alliteria Path Number 7 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA7') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA7';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA7' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 8
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA8','Alliteria Path Number 8 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA8') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA8';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA8' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 9
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA9','Alliteria Path Number 9 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA9') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA9';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA9' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 10
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA10','Alliteria Path Number 10 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA10') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA10';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA10' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 11
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA11','Alliteria Path Number 11 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA11') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA11';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA11' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 12
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA12','Alliteria Path Number 12 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA12') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA12';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA12' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 13
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA13','Alliteria Path Number 13 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA13') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA13';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA13' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 14
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA14','Alliteria Path Number 14 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA14') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA14';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA14' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 15
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA15','Alliteria Path Number 15 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA15') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA15';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA15' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 16
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA16','Alliteria Path Number 16 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA16') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA16';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA16' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 17
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA17','Alliteria Path Number 17 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA17') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA17';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA17' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 18
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA18','Alliteria Path Number 18 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA18') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA18';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA18' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 19
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA19','Alliteria Path Number 19 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA19') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA19';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA19' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 20
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA20','Alliteria Path Number 20 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA20') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA20';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA20' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 21
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA21','Alliteria Path Number 21 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA21') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA21';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA21' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 22
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA22','Alliteria Path Number 22 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA22') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA22';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA22' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 23
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA23','Alliteria Path Number 23 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA23') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA23';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA23' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 24
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCA24','Alliteria Path Number 24 World Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Phantom Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCA24') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCA24';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCA24' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 1
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB1','Alliteria Path Number 1 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB1') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB1';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB1' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 2
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB2','Alliteria Path Number 2 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB2') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB2';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB2' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 3
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB3','Alliteria Path Number 3 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB3') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB3';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB3' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 4
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB4','Alliteria Path Number 4 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB4') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB4';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB4' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 5
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB5','Alliteria Path Number 5 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB5') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB5';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB5' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 6
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB6','Alliteria Path Number 6 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB6') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB6';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB6' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 7
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB7','Alliteria Path Number 7 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB7') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB7';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB7' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 8
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB8','Alliteria Path Number 8 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB8') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB8';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB8' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 9
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB9','Alliteria Path Number 9 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB9') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB9';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB9' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 10
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB10','Alliteria Path Number 10 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB10') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB10';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB10' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 11
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB11','Alliteria Path Number 11 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB11') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB11';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB11' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 12
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB12','Alliteria Path Number 12 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB12') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB12';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB12' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 13
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB13','Alliteria Path Number 13 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB13') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB13';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB13' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 14
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB14','Alliteria Path Number 14 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB14') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB14';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB14' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 15
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB15','Alliteria Path Number 15 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB15') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB15';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB15' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 16
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB16','Alliteria Path Number 16 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB16') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB16';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB16' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 17
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB17','Alliteria Path Number 17 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB17') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB17';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB17' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 18
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB18','Alliteria Path Number 18 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB18') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB18';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB18' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 19
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB19','Alliteria Path Number 19 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB19') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB19';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB19' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 20
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB20','Alliteria Path Number 20 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB20') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB20';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB20' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 21
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB21','Alliteria Path Number 21 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB21') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB21';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB21' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 22
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB22','Alliteria Path Number 22 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB22') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB22';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB22' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 23
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB23','Alliteria Path Number 23 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB23') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB23';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB23' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 24
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCB24','Alliteria Path Number 24 World Super Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Twilit Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCB24') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCB24';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCB24' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 1
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC1','Alliteria Path Number 1 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC1') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC1';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC1' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 2
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC2','Alliteria Path Number 2 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC2') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC2';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC2' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 3
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC3','Alliteria Path Number 3 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC3') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC3';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC3' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 4
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC4','Alliteria Path Number 4 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC4') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC4';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC4' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 5
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC5','Alliteria Path Number 5 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC5') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC5';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC5' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 6
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC6','Alliteria Path Number 6 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC6') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC6';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC6' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 7
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC7','Alliteria Path Number 7 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC7') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC7';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC7' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 8
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC8','Alliteria Path Number 8 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC8') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC8';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC8' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 9
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC9','Alliteria Path Number 9 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC9') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC9';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC9' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 10
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC10','Alliteria Path Number 10 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC10') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC10';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC10' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 11
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC11','Alliteria Path Number 11 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC11') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC11';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC11' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 12
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC12','Alliteria Path Number 12 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC12') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC12';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC12' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 13
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC13','Alliteria Path Number 13 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC13') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC13';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC13' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 14
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC14','Alliteria Path Number 14 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC14') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC14';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC14' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 15
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC15','Alliteria Path Number 15 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC15') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC15';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC15' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 16
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC16','Alliteria Path Number 16 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC16') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC16';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC16' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 17
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC17','Alliteria Path Number 17 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC17') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC17';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC17' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 18
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC18','Alliteria Path Number 18 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC18') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC18';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC18' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 19
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC19','Alliteria Path Number 19 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC19') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC19';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC19' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 20
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC20','Alliteria Path Number 20 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC20') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC20';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC20' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 21
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC21','Alliteria Path Number 21 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC21') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC21';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC21' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 22
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC22','Alliteria Path Number 22 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC22') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC22';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC22' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 23
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC23','Alliteria Path Number 23 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC23') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC23';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC23' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 24
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCC24','Alliteria Path Number 24 World Ultra Rare Shop','GENERAL','WEEKLY','');

SET @name = 'Chasmic Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCC24') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCC24';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCC24' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 1
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD1','Alliteria Path Number 1 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD1') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD1';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD1' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 2
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD2','Alliteria Path Number 2 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD2') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD2';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD2' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 3
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD3','Alliteria Path Number 3 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD3') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD3';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD3' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 4
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD4','Alliteria Path Number 4 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD4') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD4';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD4' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 5
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD5','Alliteria Path Number 5 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD5') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD5';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD5' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 6
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD6','Alliteria Path Number 6 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Blue Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD6') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD6';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD6' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 7
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD7','Alliteria Path Number 7 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD7') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD7';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD7' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 8
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD8','Alliteria Path Number 8 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD8') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD8';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD8' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 9
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD9','Alliteria Path Number 9 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD9') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD9';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD9' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 10
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD10','Alliteria Path Number 10 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD10') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD10';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD10' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 11
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD11','Alliteria Path Number 11 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD11') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD11';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD11' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 12
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD12','Alliteria Path Number 12 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Grey Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD12') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD12';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD12' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 13
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD13','Alliteria Path Number 13 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD13') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD13';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD13' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 14
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD14','Alliteria Path Number 14 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD14') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD14';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD14' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 15
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD15','Alliteria Path Number 15 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD15') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD15';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD15' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 16
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD16','Alliteria Path Number 16 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD16') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD16';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD16' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 17
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD17','Alliteria Path Number 17 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD17') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD17';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD17' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 18
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD18','Alliteria Path Number 18 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Purple Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD18') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD18';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD18' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 19
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD19','Alliteria Path Number 19 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD19') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD19';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD19' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 20
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD20','Alliteria Path Number 20 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD20') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD20';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD20' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 21
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD21','Alliteria Path Number 21 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD21') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD21';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD21' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 22
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD22','Alliteria Path Number 22 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD22') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD22';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD22' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 23
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD23','Alliteria Path Number 23 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD23') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD23';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD23' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;

-- =====================================================
-- Alliteria Path Number 24
-- =====================================================
INSERT INTO shops (shop_id, shop_name, shop_type, reset_type, description) VALUES
('SCD24','Alliteria Path Number 24 World Legendary Shop','GENERAL','WEEKLY','');

SET @name = 'Pure Red Crystalyte';

SELECT 
    COALESCE(MAX(sequence), 1),
    COALESCE(SUM(CASE WHEN sequence = (SELECT MAX(sequence) FROM shop_details WHERE shop_id = 'SCD24') THEN 1 ELSE 0 END), 0)
INTO @max_seq, @curr_count
FROM shop_details 
WHERE shop_id = 'SCD24';

INSERT INTO shop_details (
    shop_id,
    sequence,
    object_id,
    object_type,
    object_quantity,
    currency_id,
    price,
    stock_limit,
    buy_limit_per_user,
    is_deleted,
    is_active
)
SELECT 
    'SCD24' AS shop_id,
    @max_seq + FLOOR((@curr_count + ROW_NUMBER() OVER(ORDER BY a.id) - 1) / 1000) AS sequence,
    a.id AS object_id,
    'ITEMS' AS object_type,
    1 AS object_quantity,
    c.id AS currency_id,
    1000 AS price,
    -1 AS stock_limit,
    10000 AS buy_limit_per_user,
    FALSE AS is_deleted,
    TRUE AS is_active
FROM items a
CROSS JOIN currencies c
WHERE c.name = @name 
    AND (a.type = 'Material-R' 
        or a.type = 'Material-SR' 
        or a.type = 'Material-SSR' 
        or a.type = 'Material-UR' 
        or a.type = 'Material-LG' 
        or a.type = 'Material-MR'
        or a.type = 'Realm Major'
        or a.type = 'Realm Ascension'
        or a.type = 'Realm Step')
ON DUPLICATE KEY UPDATE
    price = 1000,
    currency_id = VALUES(currency_id),
    object_quantity = VALUES(object_quantity),
    is_active = TRUE,
    updated_at = CURRENT_TIMESTAMP;
