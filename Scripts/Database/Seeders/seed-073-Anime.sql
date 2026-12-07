-- Bulk seed for Anime recipes from seed-073-Anime.sql.
-- Each block stages and inserts exactly 100 recipes before moving on.
-- Processes 100 recipes per batch to keep each data INSERT small.
-- Recipe IDs, names, item names, levels, quantities, and item values match the source.

DROP TEMPORARY TABLE IF EXISTS `_seed_073_anime_batch`;
DROP TEMPORARY TABLE IF EXISTS `_seed_073_anime_levels`;

CREATE TEMPORARY TABLE `_seed_073_anime_batch` (
    `batch_no` SMALLINT NOT NULL,
    `recipe_id` VARCHAR(32) NOT NULL PRIMARY KEY,
    `recipe_name` VARCHAR(100) NOT NULL,
    `item_name` VARCHAR(100) NOT NULL
) ENGINE=InnoDB;

CREATE TEMPORARY TABLE `_seed_073_anime_levels` (
    `recipe_level_id` VARCHAR(32) NOT NULL PRIMARY KEY,
    `quantity` DOUBLE NOT NULL
) ENGINE=InnoDB;

INSERT INTO `_seed_073_anime_levels` (`recipe_level_id`, `quantity`) VALUES
    ('RL1', 1000), ('RL2', 2000), ('RL3', 3000), ('RL4', 4000), ('RL5', 5000),
    ('RL6', 6000), ('RL7', 7000), ('RL8', 8000), ('RL9', 9000), ('RL10', 10000);

-- Batch 1 of 36: recipes 1-100.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (1, 'ANIM1RR1', 'One Piece Haki Research Recipe 1', 'One Piece Haki I'),
    (1, 'ANIM1RR2', 'One Piece Haki Research Recipe 2', 'One Piece Haki I'),
    (1, 'ANIM1RR3', 'One Piece Haki Research Recipe 3', 'One Piece Haki I'),
    (1, 'ANIM1RR4', 'One Piece Haki Research Recipe 4', 'One Piece Haki I'),
    (1, 'ANIM1RR5', 'One Piece Haki Research Recipe 5', 'One Piece Haki I'),
    (1, 'ANIM1RR6', 'One Piece Haki Research Recipe 6', 'One Piece Haki I'),
    (1, 'ANIM1RR7', 'One Piece Haki Research Recipe 7', 'One Piece Haki I'),
    (1, 'ANIM1RR8', 'One Piece Haki Research Recipe 8', 'One Piece Haki I'),
    (1, 'ANIM1RR9', 'One Piece Haki Research Recipe 9', 'One Piece Haki I'),
    (1, 'ANIM1RR10', 'One Piece Haki Research Recipe 10', 'One Piece Haki I'),
    (1, 'ANIM1RR11', 'One Piece Haki Research Recipe 11', 'One Piece Haki II'),
    (1, 'ANIM1RR12', 'One Piece Haki Research Recipe 12', 'One Piece Haki II'),
    (1, 'ANIM1RR13', 'One Piece Haki Research Recipe 13', 'One Piece Haki II'),
    (1, 'ANIM1RR14', 'One Piece Haki Research Recipe 14', 'One Piece Haki II'),
    (1, 'ANIM1RR15', 'One Piece Haki Research Recipe 15', 'One Piece Haki II'),
    (1, 'ANIM1RR16', 'One Piece Haki Research Recipe 16', 'One Piece Haki II'),
    (1, 'ANIM1RR17', 'One Piece Haki Research Recipe 17', 'One Piece Haki II'),
    (1, 'ANIM1RR18', 'One Piece Haki Research Recipe 18', 'One Piece Haki II'),
    (1, 'ANIM1RR19', 'One Piece Haki Research Recipe 19', 'One Piece Haki II'),
    (1, 'ANIM1RR20', 'One Piece Haki Research Recipe 20', 'One Piece Haki II'),
    (1, 'ANIM1RR21', 'One Piece Haki Research Recipe 21', 'One Piece Haki III'),
    (1, 'ANIM1RR22', 'One Piece Haki Research Recipe 22', 'One Piece Haki III'),
    (1, 'ANIM1RR23', 'One Piece Haki Research Recipe 23', 'One Piece Haki III'),
    (1, 'ANIM1RR24', 'One Piece Haki Research Recipe 24', 'One Piece Haki III'),
    (1, 'ANIM1RR25', 'One Piece Haki Research Recipe 25', 'One Piece Haki III'),
    (1, 'ANIM1RR26', 'One Piece Haki Research Recipe 26', 'One Piece Haki III'),
    (1, 'ANIM1RR27', 'One Piece Haki Research Recipe 27', 'One Piece Haki III'),
    (1, 'ANIM1RR28', 'One Piece Haki Research Recipe 28', 'One Piece Haki III'),
    (1, 'ANIM1RR29', 'One Piece Haki Research Recipe 29', 'One Piece Haki III'),
    (1, 'ANIM1RR30', 'One Piece Haki Research Recipe 30', 'One Piece Haki III'),
    (1, 'ANIM1RR31', 'One Piece Haki Research Recipe 31', 'One Piece Haki IV'),
    (1, 'ANIM1RR32', 'One Piece Haki Research Recipe 32', 'One Piece Haki IV'),
    (1, 'ANIM1RR33', 'One Piece Haki Research Recipe 33', 'One Piece Haki IV'),
    (1, 'ANIM1RR34', 'One Piece Haki Research Recipe 34', 'One Piece Haki IV'),
    (1, 'ANIM1RR35', 'One Piece Haki Research Recipe 35', 'One Piece Haki IV'),
    (1, 'ANIM1RR36', 'One Piece Haki Research Recipe 36', 'One Piece Haki IV'),
    (1, 'ANIM1RR37', 'One Piece Haki Research Recipe 37', 'One Piece Haki IV'),
    (1, 'ANIM1RR38', 'One Piece Haki Research Recipe 38', 'One Piece Haki IV'),
    (1, 'ANIM1RR39', 'One Piece Haki Research Recipe 39', 'One Piece Haki IV'),
    (1, 'ANIM1RR40', 'One Piece Haki Research Recipe 40', 'One Piece Haki IV'),
    (1, 'ANIM1RR41', 'One Piece Haki Research Recipe 41', 'One Piece Haki V'),
    (1, 'ANIM1RR42', 'One Piece Haki Research Recipe 42', 'One Piece Haki V'),
    (1, 'ANIM1RR43', 'One Piece Haki Research Recipe 43', 'One Piece Haki V'),
    (1, 'ANIM1RR44', 'One Piece Haki Research Recipe 44', 'One Piece Haki V'),
    (1, 'ANIM1RR45', 'One Piece Haki Research Recipe 45', 'One Piece Haki V'),
    (1, 'ANIM1RR46', 'One Piece Haki Research Recipe 46', 'One Piece Haki V'),
    (1, 'ANIM1RR47', 'One Piece Haki Research Recipe 47', 'One Piece Haki V'),
    (1, 'ANIM1RR48', 'One Piece Haki Research Recipe 48', 'One Piece Haki V'),
    (1, 'ANIM1RR49', 'One Piece Haki Research Recipe 49', 'One Piece Haki V'),
    (1, 'ANIM1RR50', 'One Piece Haki Research Recipe 50', 'One Piece Haki V'),
    (1, 'ANIM1RR51', 'One Piece Haki Research Recipe 51', 'One Piece Haki VI'),
    (1, 'ANIM1RR52', 'One Piece Haki Research Recipe 52', 'One Piece Haki VI'),
    (1, 'ANIM1RR53', 'One Piece Haki Research Recipe 53', 'One Piece Haki VI'),
    (1, 'ANIM1RR54', 'One Piece Haki Research Recipe 54', 'One Piece Haki VI'),
    (1, 'ANIM1RR55', 'One Piece Haki Research Recipe 55', 'One Piece Haki VI'),
    (1, 'ANIM1RR56', 'One Piece Haki Research Recipe 56', 'One Piece Haki VI'),
    (1, 'ANIM1RR57', 'One Piece Haki Research Recipe 57', 'One Piece Haki VI'),
    (1, 'ANIM1RR58', 'One Piece Haki Research Recipe 58', 'One Piece Haki VI'),
    (1, 'ANIM1RR59', 'One Piece Haki Research Recipe 59', 'One Piece Haki VI'),
    (1, 'ANIM1RR60', 'One Piece Haki Research Recipe 60', 'One Piece Haki VI'),
    (1, 'ANIM1RR61', 'One Piece Haki Research Recipe 61', 'One Piece Haki VII'),
    (1, 'ANIM1RR62', 'One Piece Haki Research Recipe 62', 'One Piece Haki VII'),
    (1, 'ANIM1RR63', 'One Piece Haki Research Recipe 63', 'One Piece Haki VII'),
    (1, 'ANIM1RR64', 'One Piece Haki Research Recipe 64', 'One Piece Haki VII'),
    (1, 'ANIM1RR65', 'One Piece Haki Research Recipe 65', 'One Piece Haki VII'),
    (1, 'ANIM1RR66', 'One Piece Haki Research Recipe 66', 'One Piece Haki VII'),
    (1, 'ANIM1RR67', 'One Piece Haki Research Recipe 67', 'One Piece Haki VII'),
    (1, 'ANIM1RR68', 'One Piece Haki Research Recipe 68', 'One Piece Haki VII'),
    (1, 'ANIM1RR69', 'One Piece Haki Research Recipe 69', 'One Piece Haki VII'),
    (1, 'ANIM1RR70', 'One Piece Haki Research Recipe 70', 'One Piece Haki VII'),
    (1, 'ANIM1RR71', 'One Piece Haki Research Recipe 71', 'One Piece Haki VIII'),
    (1, 'ANIM1RR72', 'One Piece Haki Research Recipe 72', 'One Piece Haki VIII'),
    (1, 'ANIM1RR73', 'One Piece Haki Research Recipe 73', 'One Piece Haki VIII'),
    (1, 'ANIM1RR74', 'One Piece Haki Research Recipe 74', 'One Piece Haki VIII'),
    (1, 'ANIM1RR75', 'One Piece Haki Research Recipe 75', 'One Piece Haki VIII'),
    (1, 'ANIM1RR76', 'One Piece Haki Research Recipe 76', 'One Piece Haki VIII'),
    (1, 'ANIM1RR77', 'One Piece Haki Research Recipe 77', 'One Piece Haki VIII'),
    (1, 'ANIM1RR78', 'One Piece Haki Research Recipe 78', 'One Piece Haki VIII'),
    (1, 'ANIM1RR79', 'One Piece Haki Research Recipe 79', 'One Piece Haki VIII'),
    (1, 'ANIM1RR80', 'One Piece Haki Research Recipe 80', 'One Piece Haki VIII'),
    (1, 'ANIM1RR81', 'One Piece Haki Research Recipe 81', 'One Piece Haki IX'),
    (1, 'ANIM1RR82', 'One Piece Haki Research Recipe 82', 'One Piece Haki IX'),
    (1, 'ANIM1RR83', 'One Piece Haki Research Recipe 83', 'One Piece Haki IX'),
    (1, 'ANIM1RR84', 'One Piece Haki Research Recipe 84', 'One Piece Haki IX'),
    (1, 'ANIM1RR85', 'One Piece Haki Research Recipe 85', 'One Piece Haki IX'),
    (1, 'ANIM1RR86', 'One Piece Haki Research Recipe 86', 'One Piece Haki IX'),
    (1, 'ANIM1RR87', 'One Piece Haki Research Recipe 87', 'One Piece Haki IX'),
    (1, 'ANIM1RR88', 'One Piece Haki Research Recipe 88', 'One Piece Haki IX'),
    (1, 'ANIM1RR89', 'One Piece Haki Research Recipe 89', 'One Piece Haki IX'),
    (1, 'ANIM1RR90', 'One Piece Haki Research Recipe 90', 'One Piece Haki IX'),
    (1, 'ANIM1RR91', 'One Piece Haki Research Recipe 91', 'One Piece Haki X'),
    (1, 'ANIM1RR92', 'One Piece Haki Research Recipe 92', 'One Piece Haki X'),
    (1, 'ANIM1RR93', 'One Piece Haki Research Recipe 93', 'One Piece Haki X'),
    (1, 'ANIM1RR94', 'One Piece Haki Research Recipe 94', 'One Piece Haki X'),
    (1, 'ANIM1RR95', 'One Piece Haki Research Recipe 95', 'One Piece Haki X'),
    (1, 'ANIM1RR96', 'One Piece Haki Research Recipe 96', 'One Piece Haki X'),
    (1, 'ANIM1RR97', 'One Piece Haki Research Recipe 97', 'One Piece Haki X'),
    (1, 'ANIM1RR98', 'One Piece Haki Research Recipe 98', 'One Piece Haki X'),
    (1, 'ANIM1RR99', 'One Piece Haki Research Recipe 99', 'One Piece Haki X'),
    (1, 'ANIM1RR100', 'One Piece Haki Research Recipe 100', 'One Piece Haki X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 1
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 1
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 1
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 2 of 36: recipes 101-200.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (2, 'ANIM2RR1', 'One Piece Devil Fruit Research Recipe 1', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR2', 'One Piece Devil Fruit Research Recipe 2', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR3', 'One Piece Devil Fruit Research Recipe 3', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR4', 'One Piece Devil Fruit Research Recipe 4', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR5', 'One Piece Devil Fruit Research Recipe 5', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR6', 'One Piece Devil Fruit Research Recipe 6', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR7', 'One Piece Devil Fruit Research Recipe 7', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR8', 'One Piece Devil Fruit Research Recipe 8', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR9', 'One Piece Devil Fruit Research Recipe 9', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR10', 'One Piece Devil Fruit Research Recipe 10', 'One Piece Devil Fruit I'),
    (2, 'ANIM2RR11', 'One Piece Devil Fruit Research Recipe 11', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR12', 'One Piece Devil Fruit Research Recipe 12', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR13', 'One Piece Devil Fruit Research Recipe 13', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR14', 'One Piece Devil Fruit Research Recipe 14', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR15', 'One Piece Devil Fruit Research Recipe 15', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR16', 'One Piece Devil Fruit Research Recipe 16', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR17', 'One Piece Devil Fruit Research Recipe 17', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR18', 'One Piece Devil Fruit Research Recipe 18', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR19', 'One Piece Devil Fruit Research Recipe 19', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR20', 'One Piece Devil Fruit Research Recipe 20', 'One Piece Devil Fruit II'),
    (2, 'ANIM2RR21', 'One Piece Devil Fruit Research Recipe 21', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR22', 'One Piece Devil Fruit Research Recipe 22', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR23', 'One Piece Devil Fruit Research Recipe 23', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR24', 'One Piece Devil Fruit Research Recipe 24', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR25', 'One Piece Devil Fruit Research Recipe 25', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR26', 'One Piece Devil Fruit Research Recipe 26', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR27', 'One Piece Devil Fruit Research Recipe 27', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR28', 'One Piece Devil Fruit Research Recipe 28', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR29', 'One Piece Devil Fruit Research Recipe 29', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR30', 'One Piece Devil Fruit Research Recipe 30', 'One Piece Devil Fruit III'),
    (2, 'ANIM2RR31', 'One Piece Devil Fruit Research Recipe 31', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR32', 'One Piece Devil Fruit Research Recipe 32', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR33', 'One Piece Devil Fruit Research Recipe 33', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR34', 'One Piece Devil Fruit Research Recipe 34', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR35', 'One Piece Devil Fruit Research Recipe 35', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR36', 'One Piece Devil Fruit Research Recipe 36', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR37', 'One Piece Devil Fruit Research Recipe 37', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR38', 'One Piece Devil Fruit Research Recipe 38', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR39', 'One Piece Devil Fruit Research Recipe 39', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR40', 'One Piece Devil Fruit Research Recipe 40', 'One Piece Devil Fruit IV'),
    (2, 'ANIM2RR41', 'One Piece Devil Fruit Research Recipe 41', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR42', 'One Piece Devil Fruit Research Recipe 42', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR43', 'One Piece Devil Fruit Research Recipe 43', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR44', 'One Piece Devil Fruit Research Recipe 44', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR45', 'One Piece Devil Fruit Research Recipe 45', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR46', 'One Piece Devil Fruit Research Recipe 46', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR47', 'One Piece Devil Fruit Research Recipe 47', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR48', 'One Piece Devil Fruit Research Recipe 48', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR49', 'One Piece Devil Fruit Research Recipe 49', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR50', 'One Piece Devil Fruit Research Recipe 50', 'One Piece Devil Fruit V'),
    (2, 'ANIM2RR51', 'One Piece Devil Fruit Research Recipe 51', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR52', 'One Piece Devil Fruit Research Recipe 52', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR53', 'One Piece Devil Fruit Research Recipe 53', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR54', 'One Piece Devil Fruit Research Recipe 54', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR55', 'One Piece Devil Fruit Research Recipe 55', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR56', 'One Piece Devil Fruit Research Recipe 56', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR57', 'One Piece Devil Fruit Research Recipe 57', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR58', 'One Piece Devil Fruit Research Recipe 58', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR59', 'One Piece Devil Fruit Research Recipe 59', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR60', 'One Piece Devil Fruit Research Recipe 60', 'One Piece Devil Fruit VI'),
    (2, 'ANIM2RR61', 'One Piece Devil Fruit Research Recipe 61', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR62', 'One Piece Devil Fruit Research Recipe 62', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR63', 'One Piece Devil Fruit Research Recipe 63', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR64', 'One Piece Devil Fruit Research Recipe 64', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR65', 'One Piece Devil Fruit Research Recipe 65', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR66', 'One Piece Devil Fruit Research Recipe 66', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR67', 'One Piece Devil Fruit Research Recipe 67', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR68', 'One Piece Devil Fruit Research Recipe 68', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR69', 'One Piece Devil Fruit Research Recipe 69', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR70', 'One Piece Devil Fruit Research Recipe 70', 'One Piece Devil Fruit VII'),
    (2, 'ANIM2RR71', 'One Piece Devil Fruit Research Recipe 71', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR72', 'One Piece Devil Fruit Research Recipe 72', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR73', 'One Piece Devil Fruit Research Recipe 73', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR74', 'One Piece Devil Fruit Research Recipe 74', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR75', 'One Piece Devil Fruit Research Recipe 75', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR76', 'One Piece Devil Fruit Research Recipe 76', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR77', 'One Piece Devil Fruit Research Recipe 77', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR78', 'One Piece Devil Fruit Research Recipe 78', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR79', 'One Piece Devil Fruit Research Recipe 79', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR80', 'One Piece Devil Fruit Research Recipe 80', 'One Piece Devil Fruit VIII'),
    (2, 'ANIM2RR81', 'One Piece Devil Fruit Research Recipe 81', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR82', 'One Piece Devil Fruit Research Recipe 82', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR83', 'One Piece Devil Fruit Research Recipe 83', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR84', 'One Piece Devil Fruit Research Recipe 84', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR85', 'One Piece Devil Fruit Research Recipe 85', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR86', 'One Piece Devil Fruit Research Recipe 86', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR87', 'One Piece Devil Fruit Research Recipe 87', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR88', 'One Piece Devil Fruit Research Recipe 88', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR89', 'One Piece Devil Fruit Research Recipe 89', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR90', 'One Piece Devil Fruit Research Recipe 90', 'One Piece Devil Fruit IX'),
    (2, 'ANIM2RR91', 'One Piece Devil Fruit Research Recipe 91', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR92', 'One Piece Devil Fruit Research Recipe 92', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR93', 'One Piece Devil Fruit Research Recipe 93', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR94', 'One Piece Devil Fruit Research Recipe 94', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR95', 'One Piece Devil Fruit Research Recipe 95', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR96', 'One Piece Devil Fruit Research Recipe 96', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR97', 'One Piece Devil Fruit Research Recipe 97', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR98', 'One Piece Devil Fruit Research Recipe 98', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR99', 'One Piece Devil Fruit Research Recipe 99', 'One Piece Devil Fruit X'),
    (2, 'ANIM2RR100', 'One Piece Devil Fruit Research Recipe 100', 'One Piece Devil Fruit X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 2
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 2
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 2
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 3 of 36: recipes 201-300.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (3, 'ANIM3RR1', 'Naruto Six Paths Research Recipe 1', 'Naruto Six Paths I'),
    (3, 'ANIM3RR2', 'Naruto Six Paths Research Recipe 2', 'Naruto Six Paths I'),
    (3, 'ANIM3RR3', 'Naruto Six Paths Research Recipe 3', 'Naruto Six Paths I'),
    (3, 'ANIM3RR4', 'Naruto Six Paths Research Recipe 4', 'Naruto Six Paths I'),
    (3, 'ANIM3RR5', 'Naruto Six Paths Research Recipe 5', 'Naruto Six Paths I'),
    (3, 'ANIM3RR6', 'Naruto Six Paths Research Recipe 6', 'Naruto Six Paths I'),
    (3, 'ANIM3RR7', 'Naruto Six Paths Research Recipe 7', 'Naruto Six Paths I'),
    (3, 'ANIM3RR8', 'Naruto Six Paths Research Recipe 8', 'Naruto Six Paths I'),
    (3, 'ANIM3RR9', 'Naruto Six Paths Research Recipe 9', 'Naruto Six Paths I'),
    (3, 'ANIM3RR10', 'Naruto Six Paths Research Recipe 10', 'Naruto Six Paths I'),
    (3, 'ANIM3RR11', 'Naruto Six Paths Research Recipe 11', 'Naruto Six Paths II'),
    (3, 'ANIM3RR12', 'Naruto Six Paths Research Recipe 12', 'Naruto Six Paths II'),
    (3, 'ANIM3RR13', 'Naruto Six Paths Research Recipe 13', 'Naruto Six Paths II'),
    (3, 'ANIM3RR14', 'Naruto Six Paths Research Recipe 14', 'Naruto Six Paths II'),
    (3, 'ANIM3RR15', 'Naruto Six Paths Research Recipe 15', 'Naruto Six Paths II'),
    (3, 'ANIM3RR16', 'Naruto Six Paths Research Recipe 16', 'Naruto Six Paths II'),
    (3, 'ANIM3RR17', 'Naruto Six Paths Research Recipe 17', 'Naruto Six Paths II'),
    (3, 'ANIM3RR18', 'Naruto Six Paths Research Recipe 18', 'Naruto Six Paths II'),
    (3, 'ANIM3RR19', 'Naruto Six Paths Research Recipe 19', 'Naruto Six Paths II'),
    (3, 'ANIM3RR20', 'Naruto Six Paths Research Recipe 20', 'Naruto Six Paths II'),
    (3, 'ANIM3RR21', 'Naruto Six Paths Research Recipe 21', 'Naruto Six Paths III'),
    (3, 'ANIM3RR22', 'Naruto Six Paths Research Recipe 22', 'Naruto Six Paths III'),
    (3, 'ANIM3RR23', 'Naruto Six Paths Research Recipe 23', 'Naruto Six Paths III'),
    (3, 'ANIM3RR24', 'Naruto Six Paths Research Recipe 24', 'Naruto Six Paths III'),
    (3, 'ANIM3RR25', 'Naruto Six Paths Research Recipe 25', 'Naruto Six Paths III'),
    (3, 'ANIM3RR26', 'Naruto Six Paths Research Recipe 26', 'Naruto Six Paths III'),
    (3, 'ANIM3RR27', 'Naruto Six Paths Research Recipe 27', 'Naruto Six Paths III'),
    (3, 'ANIM3RR28', 'Naruto Six Paths Research Recipe 28', 'Naruto Six Paths III'),
    (3, 'ANIM3RR29', 'Naruto Six Paths Research Recipe 29', 'Naruto Six Paths III'),
    (3, 'ANIM3RR30', 'Naruto Six Paths Research Recipe 30', 'Naruto Six Paths III'),
    (3, 'ANIM3RR31', 'Naruto Six Paths Research Recipe 31', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR32', 'Naruto Six Paths Research Recipe 32', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR33', 'Naruto Six Paths Research Recipe 33', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR34', 'Naruto Six Paths Research Recipe 34', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR35', 'Naruto Six Paths Research Recipe 35', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR36', 'Naruto Six Paths Research Recipe 36', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR37', 'Naruto Six Paths Research Recipe 37', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR38', 'Naruto Six Paths Research Recipe 38', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR39', 'Naruto Six Paths Research Recipe 39', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR40', 'Naruto Six Paths Research Recipe 40', 'Naruto Six Paths IV'),
    (3, 'ANIM3RR41', 'Naruto Six Paths Research Recipe 41', 'Naruto Six Paths V'),
    (3, 'ANIM3RR42', 'Naruto Six Paths Research Recipe 42', 'Naruto Six Paths V'),
    (3, 'ANIM3RR43', 'Naruto Six Paths Research Recipe 43', 'Naruto Six Paths V'),
    (3, 'ANIM3RR44', 'Naruto Six Paths Research Recipe 44', 'Naruto Six Paths V'),
    (3, 'ANIM3RR45', 'Naruto Six Paths Research Recipe 45', 'Naruto Six Paths V'),
    (3, 'ANIM3RR46', 'Naruto Six Paths Research Recipe 46', 'Naruto Six Paths V'),
    (3, 'ANIM3RR47', 'Naruto Six Paths Research Recipe 47', 'Naruto Six Paths V'),
    (3, 'ANIM3RR48', 'Naruto Six Paths Research Recipe 48', 'Naruto Six Paths V'),
    (3, 'ANIM3RR49', 'Naruto Six Paths Research Recipe 49', 'Naruto Six Paths V'),
    (3, 'ANIM3RR50', 'Naruto Six Paths Research Recipe 50', 'Naruto Six Paths V'),
    (3, 'ANIM3RR51', 'Naruto Six Paths Research Recipe 51', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR52', 'Naruto Six Paths Research Recipe 52', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR53', 'Naruto Six Paths Research Recipe 53', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR54', 'Naruto Six Paths Research Recipe 54', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR55', 'Naruto Six Paths Research Recipe 55', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR56', 'Naruto Six Paths Research Recipe 56', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR57', 'Naruto Six Paths Research Recipe 57', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR58', 'Naruto Six Paths Research Recipe 58', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR59', 'Naruto Six Paths Research Recipe 59', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR60', 'Naruto Six Paths Research Recipe 60', 'Naruto Six Paths VI'),
    (3, 'ANIM3RR61', 'Naruto Six Paths Research Recipe 61', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR62', 'Naruto Six Paths Research Recipe 62', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR63', 'Naruto Six Paths Research Recipe 63', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR64', 'Naruto Six Paths Research Recipe 64', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR65', 'Naruto Six Paths Research Recipe 65', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR66', 'Naruto Six Paths Research Recipe 66', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR67', 'Naruto Six Paths Research Recipe 67', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR68', 'Naruto Six Paths Research Recipe 68', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR69', 'Naruto Six Paths Research Recipe 69', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR70', 'Naruto Six Paths Research Recipe 70', 'Naruto Six Paths VII'),
    (3, 'ANIM3RR71', 'Naruto Six Paths Research Recipe 71', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR72', 'Naruto Six Paths Research Recipe 72', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR73', 'Naruto Six Paths Research Recipe 73', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR74', 'Naruto Six Paths Research Recipe 74', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR75', 'Naruto Six Paths Research Recipe 75', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR76', 'Naruto Six Paths Research Recipe 76', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR77', 'Naruto Six Paths Research Recipe 77', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR78', 'Naruto Six Paths Research Recipe 78', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR79', 'Naruto Six Paths Research Recipe 79', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR80', 'Naruto Six Paths Research Recipe 80', 'Naruto Six Paths VIII'),
    (3, 'ANIM3RR81', 'Naruto Six Paths Research Recipe 81', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR82', 'Naruto Six Paths Research Recipe 82', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR83', 'Naruto Six Paths Research Recipe 83', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR84', 'Naruto Six Paths Research Recipe 84', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR85', 'Naruto Six Paths Research Recipe 85', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR86', 'Naruto Six Paths Research Recipe 86', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR87', 'Naruto Six Paths Research Recipe 87', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR88', 'Naruto Six Paths Research Recipe 88', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR89', 'Naruto Six Paths Research Recipe 89', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR90', 'Naruto Six Paths Research Recipe 90', 'Naruto Six Paths IX'),
    (3, 'ANIM3RR91', 'Naruto Six Paths Research Recipe 91', 'Naruto Six Paths X'),
    (3, 'ANIM3RR92', 'Naruto Six Paths Research Recipe 92', 'Naruto Six Paths X'),
    (3, 'ANIM3RR93', 'Naruto Six Paths Research Recipe 93', 'Naruto Six Paths X'),
    (3, 'ANIM3RR94', 'Naruto Six Paths Research Recipe 94', 'Naruto Six Paths X'),
    (3, 'ANIM3RR95', 'Naruto Six Paths Research Recipe 95', 'Naruto Six Paths X'),
    (3, 'ANIM3RR96', 'Naruto Six Paths Research Recipe 96', 'Naruto Six Paths X'),
    (3, 'ANIM3RR97', 'Naruto Six Paths Research Recipe 97', 'Naruto Six Paths X'),
    (3, 'ANIM3RR98', 'Naruto Six Paths Research Recipe 98', 'Naruto Six Paths X'),
    (3, 'ANIM3RR99', 'Naruto Six Paths Research Recipe 99', 'Naruto Six Paths X'),
    (3, 'ANIM3RR100', 'Naruto Six Paths Research Recipe 100', 'Naruto Six Paths X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 3
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 3
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 3
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 4 of 36: recipes 301-400.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (4, 'ANIM4RR1', 'Naruto Kekkei Genkai Research Recipe 1', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR2', 'Naruto Kekkei Genkai Research Recipe 2', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR3', 'Naruto Kekkei Genkai Research Recipe 3', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR4', 'Naruto Kekkei Genkai Research Recipe 4', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR5', 'Naruto Kekkei Genkai Research Recipe 5', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR6', 'Naruto Kekkei Genkai Research Recipe 6', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR7', 'Naruto Kekkei Genkai Research Recipe 7', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR8', 'Naruto Kekkei Genkai Research Recipe 8', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR9', 'Naruto Kekkei Genkai Research Recipe 9', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR10', 'Naruto Kekkei Genkai Research Recipe 10', 'Naruto Kekkei Genkai I'),
    (4, 'ANIM4RR11', 'Naruto Kekkei Genkai Research Recipe 11', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR12', 'Naruto Kekkei Genkai Research Recipe 12', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR13', 'Naruto Kekkei Genkai Research Recipe 13', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR14', 'Naruto Kekkei Genkai Research Recipe 14', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR15', 'Naruto Kekkei Genkai Research Recipe 15', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR16', 'Naruto Kekkei Genkai Research Recipe 16', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR17', 'Naruto Kekkei Genkai Research Recipe 17', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR18', 'Naruto Kekkei Genkai Research Recipe 18', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR19', 'Naruto Kekkei Genkai Research Recipe 19', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR20', 'Naruto Kekkei Genkai Research Recipe 20', 'Naruto Kekkei Genkai II'),
    (4, 'ANIM4RR21', 'Naruto Kekkei Genkai Research Recipe 21', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR22', 'Naruto Kekkei Genkai Research Recipe 22', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR23', 'Naruto Kekkei Genkai Research Recipe 23', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR24', 'Naruto Kekkei Genkai Research Recipe 24', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR25', 'Naruto Kekkei Genkai Research Recipe 25', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR26', 'Naruto Kekkei Genkai Research Recipe 26', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR27', 'Naruto Kekkei Genkai Research Recipe 27', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR28', 'Naruto Kekkei Genkai Research Recipe 28', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR29', 'Naruto Kekkei Genkai Research Recipe 29', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR30', 'Naruto Kekkei Genkai Research Recipe 30', 'Naruto Kekkei Genkai III'),
    (4, 'ANIM4RR31', 'Naruto Kekkei Genkai Research Recipe 31', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR32', 'Naruto Kekkei Genkai Research Recipe 32', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR33', 'Naruto Kekkei Genkai Research Recipe 33', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR34', 'Naruto Kekkei Genkai Research Recipe 34', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR35', 'Naruto Kekkei Genkai Research Recipe 35', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR36', 'Naruto Kekkei Genkai Research Recipe 36', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR37', 'Naruto Kekkei Genkai Research Recipe 37', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR38', 'Naruto Kekkei Genkai Research Recipe 38', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR39', 'Naruto Kekkei Genkai Research Recipe 39', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR40', 'Naruto Kekkei Genkai Research Recipe 40', 'Naruto Kekkei Genkai IV'),
    (4, 'ANIM4RR41', 'Naruto Kekkei Genkai Research Recipe 41', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR42', 'Naruto Kekkei Genkai Research Recipe 42', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR43', 'Naruto Kekkei Genkai Research Recipe 43', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR44', 'Naruto Kekkei Genkai Research Recipe 44', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR45', 'Naruto Kekkei Genkai Research Recipe 45', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR46', 'Naruto Kekkei Genkai Research Recipe 46', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR47', 'Naruto Kekkei Genkai Research Recipe 47', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR48', 'Naruto Kekkei Genkai Research Recipe 48', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR49', 'Naruto Kekkei Genkai Research Recipe 49', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR50', 'Naruto Kekkei Genkai Research Recipe 50', 'Naruto Kekkei Genkai V'),
    (4, 'ANIM4RR51', 'Naruto Kekkei Genkai Research Recipe 51', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR52', 'Naruto Kekkei Genkai Research Recipe 52', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR53', 'Naruto Kekkei Genkai Research Recipe 53', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR54', 'Naruto Kekkei Genkai Research Recipe 54', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR55', 'Naruto Kekkei Genkai Research Recipe 55', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR56', 'Naruto Kekkei Genkai Research Recipe 56', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR57', 'Naruto Kekkei Genkai Research Recipe 57', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR58', 'Naruto Kekkei Genkai Research Recipe 58', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR59', 'Naruto Kekkei Genkai Research Recipe 59', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR60', 'Naruto Kekkei Genkai Research Recipe 60', 'Naruto Kekkei Genkai VI'),
    (4, 'ANIM4RR61', 'Naruto Kekkei Genkai Research Recipe 61', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR62', 'Naruto Kekkei Genkai Research Recipe 62', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR63', 'Naruto Kekkei Genkai Research Recipe 63', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR64', 'Naruto Kekkei Genkai Research Recipe 64', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR65', 'Naruto Kekkei Genkai Research Recipe 65', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR66', 'Naruto Kekkei Genkai Research Recipe 66', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR67', 'Naruto Kekkei Genkai Research Recipe 67', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR68', 'Naruto Kekkei Genkai Research Recipe 68', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR69', 'Naruto Kekkei Genkai Research Recipe 69', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR70', 'Naruto Kekkei Genkai Research Recipe 70', 'Naruto Kekkei Genkai VII'),
    (4, 'ANIM4RR71', 'Naruto Kekkei Genkai Research Recipe 71', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR72', 'Naruto Kekkei Genkai Research Recipe 72', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR73', 'Naruto Kekkei Genkai Research Recipe 73', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR74', 'Naruto Kekkei Genkai Research Recipe 74', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR75', 'Naruto Kekkei Genkai Research Recipe 75', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR76', 'Naruto Kekkei Genkai Research Recipe 76', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR77', 'Naruto Kekkei Genkai Research Recipe 77', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR78', 'Naruto Kekkei Genkai Research Recipe 78', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR79', 'Naruto Kekkei Genkai Research Recipe 79', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR80', 'Naruto Kekkei Genkai Research Recipe 80', 'Naruto Kekkei Genkai VIII'),
    (4, 'ANIM4RR81', 'Naruto Kekkei Genkai Research Recipe 81', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR82', 'Naruto Kekkei Genkai Research Recipe 82', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR83', 'Naruto Kekkei Genkai Research Recipe 83', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR84', 'Naruto Kekkei Genkai Research Recipe 84', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR85', 'Naruto Kekkei Genkai Research Recipe 85', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR86', 'Naruto Kekkei Genkai Research Recipe 86', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR87', 'Naruto Kekkei Genkai Research Recipe 87', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR88', 'Naruto Kekkei Genkai Research Recipe 88', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR89', 'Naruto Kekkei Genkai Research Recipe 89', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR90', 'Naruto Kekkei Genkai Research Recipe 90', 'Naruto Kekkei Genkai IX'),
    (4, 'ANIM4RR91', 'Naruto Kekkei Genkai Research Recipe 91', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR92', 'Naruto Kekkei Genkai Research Recipe 92', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR93', 'Naruto Kekkei Genkai Research Recipe 93', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR94', 'Naruto Kekkei Genkai Research Recipe 94', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR95', 'Naruto Kekkei Genkai Research Recipe 95', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR96', 'Naruto Kekkei Genkai Research Recipe 96', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR97', 'Naruto Kekkei Genkai Research Recipe 97', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR98', 'Naruto Kekkei Genkai Research Recipe 98', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR99', 'Naruto Kekkei Genkai Research Recipe 99', 'Naruto Kekkei Genkai X'),
    (4, 'ANIM4RR100', 'Naruto Kekkei Genkai Research Recipe 100', 'Naruto Kekkei Genkai X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 4
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 4
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 4
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 5 of 36: recipes 401-500.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (5, 'ANIM5RR1', 'Naruto Sage Mode Research Recipe 1', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR2', 'Naruto Sage Mode Research Recipe 2', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR3', 'Naruto Sage Mode Research Recipe 3', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR4', 'Naruto Sage Mode Research Recipe 4', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR5', 'Naruto Sage Mode Research Recipe 5', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR6', 'Naruto Sage Mode Research Recipe 6', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR7', 'Naruto Sage Mode Research Recipe 7', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR8', 'Naruto Sage Mode Research Recipe 8', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR9', 'Naruto Sage Mode Research Recipe 9', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR10', 'Naruto Sage Mode Research Recipe 10', 'Naruto Sage Mode I'),
    (5, 'ANIM5RR11', 'Naruto Sage Mode Research Recipe 11', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR12', 'Naruto Sage Mode Research Recipe 12', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR13', 'Naruto Sage Mode Research Recipe 13', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR14', 'Naruto Sage Mode Research Recipe 14', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR15', 'Naruto Sage Mode Research Recipe 15', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR16', 'Naruto Sage Mode Research Recipe 16', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR17', 'Naruto Sage Mode Research Recipe 17', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR18', 'Naruto Sage Mode Research Recipe 18', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR19', 'Naruto Sage Mode Research Recipe 19', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR20', 'Naruto Sage Mode Research Recipe 20', 'Naruto Sage Mode II'),
    (5, 'ANIM5RR21', 'Naruto Sage Mode Research Recipe 21', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR22', 'Naruto Sage Mode Research Recipe 22', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR23', 'Naruto Sage Mode Research Recipe 23', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR24', 'Naruto Sage Mode Research Recipe 24', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR25', 'Naruto Sage Mode Research Recipe 25', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR26', 'Naruto Sage Mode Research Recipe 26', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR27', 'Naruto Sage Mode Research Recipe 27', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR28', 'Naruto Sage Mode Research Recipe 28', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR29', 'Naruto Sage Mode Research Recipe 29', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR30', 'Naruto Sage Mode Research Recipe 30', 'Naruto Sage Mode III'),
    (5, 'ANIM5RR31', 'Naruto Sage Mode Research Recipe 31', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR32', 'Naruto Sage Mode Research Recipe 32', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR33', 'Naruto Sage Mode Research Recipe 33', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR34', 'Naruto Sage Mode Research Recipe 34', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR35', 'Naruto Sage Mode Research Recipe 35', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR36', 'Naruto Sage Mode Research Recipe 36', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR37', 'Naruto Sage Mode Research Recipe 37', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR38', 'Naruto Sage Mode Research Recipe 38', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR39', 'Naruto Sage Mode Research Recipe 39', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR40', 'Naruto Sage Mode Research Recipe 40', 'Naruto Sage Mode IV'),
    (5, 'ANIM5RR41', 'Naruto Sage Mode Research Recipe 41', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR42', 'Naruto Sage Mode Research Recipe 42', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR43', 'Naruto Sage Mode Research Recipe 43', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR44', 'Naruto Sage Mode Research Recipe 44', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR45', 'Naruto Sage Mode Research Recipe 45', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR46', 'Naruto Sage Mode Research Recipe 46', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR47', 'Naruto Sage Mode Research Recipe 47', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR48', 'Naruto Sage Mode Research Recipe 48', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR49', 'Naruto Sage Mode Research Recipe 49', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR50', 'Naruto Sage Mode Research Recipe 50', 'Naruto Sage Mode V'),
    (5, 'ANIM5RR51', 'Naruto Sage Mode Research Recipe 51', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR52', 'Naruto Sage Mode Research Recipe 52', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR53', 'Naruto Sage Mode Research Recipe 53', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR54', 'Naruto Sage Mode Research Recipe 54', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR55', 'Naruto Sage Mode Research Recipe 55', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR56', 'Naruto Sage Mode Research Recipe 56', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR57', 'Naruto Sage Mode Research Recipe 57', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR58', 'Naruto Sage Mode Research Recipe 58', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR59', 'Naruto Sage Mode Research Recipe 59', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR60', 'Naruto Sage Mode Research Recipe 60', 'Naruto Sage Mode VI'),
    (5, 'ANIM5RR61', 'Naruto Sage Mode Research Recipe 61', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR62', 'Naruto Sage Mode Research Recipe 62', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR63', 'Naruto Sage Mode Research Recipe 63', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR64', 'Naruto Sage Mode Research Recipe 64', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR65', 'Naruto Sage Mode Research Recipe 65', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR66', 'Naruto Sage Mode Research Recipe 66', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR67', 'Naruto Sage Mode Research Recipe 67', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR68', 'Naruto Sage Mode Research Recipe 68', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR69', 'Naruto Sage Mode Research Recipe 69', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR70', 'Naruto Sage Mode Research Recipe 70', 'Naruto Sage Mode VII'),
    (5, 'ANIM5RR71', 'Naruto Sage Mode Research Recipe 71', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR72', 'Naruto Sage Mode Research Recipe 72', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR73', 'Naruto Sage Mode Research Recipe 73', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR74', 'Naruto Sage Mode Research Recipe 74', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR75', 'Naruto Sage Mode Research Recipe 75', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR76', 'Naruto Sage Mode Research Recipe 76', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR77', 'Naruto Sage Mode Research Recipe 77', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR78', 'Naruto Sage Mode Research Recipe 78', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR79', 'Naruto Sage Mode Research Recipe 79', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR80', 'Naruto Sage Mode Research Recipe 80', 'Naruto Sage Mode VIII'),
    (5, 'ANIM5RR81', 'Naruto Sage Mode Research Recipe 81', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR82', 'Naruto Sage Mode Research Recipe 82', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR83', 'Naruto Sage Mode Research Recipe 83', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR84', 'Naruto Sage Mode Research Recipe 84', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR85', 'Naruto Sage Mode Research Recipe 85', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR86', 'Naruto Sage Mode Research Recipe 86', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR87', 'Naruto Sage Mode Research Recipe 87', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR88', 'Naruto Sage Mode Research Recipe 88', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR89', 'Naruto Sage Mode Research Recipe 89', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR90', 'Naruto Sage Mode Research Recipe 90', 'Naruto Sage Mode IX'),
    (5, 'ANIM5RR91', 'Naruto Sage Mode Research Recipe 91', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR92', 'Naruto Sage Mode Research Recipe 92', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR93', 'Naruto Sage Mode Research Recipe 93', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR94', 'Naruto Sage Mode Research Recipe 94', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR95', 'Naruto Sage Mode Research Recipe 95', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR96', 'Naruto Sage Mode Research Recipe 96', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR97', 'Naruto Sage Mode Research Recipe 97', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR98', 'Naruto Sage Mode Research Recipe 98', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR99', 'Naruto Sage Mode Research Recipe 99', 'Naruto Sage Mode X'),
    (5, 'ANIM5RR100', 'Naruto Sage Mode Research Recipe 100', 'Naruto Sage Mode X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 5
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 5
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 5
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 6 of 36: recipes 501-600.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (6, 'ANIM6RR1', 'Naruto Eight Gates Research Recipe 1', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR2', 'Naruto Eight Gates Research Recipe 2', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR3', 'Naruto Eight Gates Research Recipe 3', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR4', 'Naruto Eight Gates Research Recipe 4', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR5', 'Naruto Eight Gates Research Recipe 5', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR6', 'Naruto Eight Gates Research Recipe 6', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR7', 'Naruto Eight Gates Research Recipe 7', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR8', 'Naruto Eight Gates Research Recipe 8', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR9', 'Naruto Eight Gates Research Recipe 9', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR10', 'Naruto Eight Gates Research Recipe 10', 'Naruto Eight Gates I'),
    (6, 'ANIM6RR11', 'Naruto Eight Gates Research Recipe 11', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR12', 'Naruto Eight Gates Research Recipe 12', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR13', 'Naruto Eight Gates Research Recipe 13', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR14', 'Naruto Eight Gates Research Recipe 14', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR15', 'Naruto Eight Gates Research Recipe 15', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR16', 'Naruto Eight Gates Research Recipe 16', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR17', 'Naruto Eight Gates Research Recipe 17', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR18', 'Naruto Eight Gates Research Recipe 18', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR19', 'Naruto Eight Gates Research Recipe 19', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR20', 'Naruto Eight Gates Research Recipe 20', 'Naruto Eight Gates II'),
    (6, 'ANIM6RR21', 'Naruto Eight Gates Research Recipe 21', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR22', 'Naruto Eight Gates Research Recipe 22', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR23', 'Naruto Eight Gates Research Recipe 23', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR24', 'Naruto Eight Gates Research Recipe 24', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR25', 'Naruto Eight Gates Research Recipe 25', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR26', 'Naruto Eight Gates Research Recipe 26', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR27', 'Naruto Eight Gates Research Recipe 27', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR28', 'Naruto Eight Gates Research Recipe 28', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR29', 'Naruto Eight Gates Research Recipe 29', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR30', 'Naruto Eight Gates Research Recipe 30', 'Naruto Eight Gates III'),
    (6, 'ANIM6RR31', 'Naruto Eight Gates Research Recipe 31', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR32', 'Naruto Eight Gates Research Recipe 32', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR33', 'Naruto Eight Gates Research Recipe 33', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR34', 'Naruto Eight Gates Research Recipe 34', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR35', 'Naruto Eight Gates Research Recipe 35', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR36', 'Naruto Eight Gates Research Recipe 36', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR37', 'Naruto Eight Gates Research Recipe 37', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR38', 'Naruto Eight Gates Research Recipe 38', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR39', 'Naruto Eight Gates Research Recipe 39', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR40', 'Naruto Eight Gates Research Recipe 40', 'Naruto Eight Gates IV'),
    (6, 'ANIM6RR41', 'Naruto Eight Gates Research Recipe 41', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR42', 'Naruto Eight Gates Research Recipe 42', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR43', 'Naruto Eight Gates Research Recipe 43', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR44', 'Naruto Eight Gates Research Recipe 44', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR45', 'Naruto Eight Gates Research Recipe 45', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR46', 'Naruto Eight Gates Research Recipe 46', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR47', 'Naruto Eight Gates Research Recipe 47', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR48', 'Naruto Eight Gates Research Recipe 48', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR49', 'Naruto Eight Gates Research Recipe 49', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR50', 'Naruto Eight Gates Research Recipe 50', 'Naruto Eight Gates V'),
    (6, 'ANIM6RR51', 'Naruto Eight Gates Research Recipe 51', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR52', 'Naruto Eight Gates Research Recipe 52', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR53', 'Naruto Eight Gates Research Recipe 53', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR54', 'Naruto Eight Gates Research Recipe 54', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR55', 'Naruto Eight Gates Research Recipe 55', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR56', 'Naruto Eight Gates Research Recipe 56', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR57', 'Naruto Eight Gates Research Recipe 57', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR58', 'Naruto Eight Gates Research Recipe 58', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR59', 'Naruto Eight Gates Research Recipe 59', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR60', 'Naruto Eight Gates Research Recipe 60', 'Naruto Eight Gates VI'),
    (6, 'ANIM6RR61', 'Naruto Eight Gates Research Recipe 61', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR62', 'Naruto Eight Gates Research Recipe 62', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR63', 'Naruto Eight Gates Research Recipe 63', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR64', 'Naruto Eight Gates Research Recipe 64', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR65', 'Naruto Eight Gates Research Recipe 65', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR66', 'Naruto Eight Gates Research Recipe 66', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR67', 'Naruto Eight Gates Research Recipe 67', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR68', 'Naruto Eight Gates Research Recipe 68', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR69', 'Naruto Eight Gates Research Recipe 69', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR70', 'Naruto Eight Gates Research Recipe 70', 'Naruto Eight Gates VII'),
    (6, 'ANIM6RR71', 'Naruto Eight Gates Research Recipe 71', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR72', 'Naruto Eight Gates Research Recipe 72', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR73', 'Naruto Eight Gates Research Recipe 73', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR74', 'Naruto Eight Gates Research Recipe 74', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR75', 'Naruto Eight Gates Research Recipe 75', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR76', 'Naruto Eight Gates Research Recipe 76', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR77', 'Naruto Eight Gates Research Recipe 77', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR78', 'Naruto Eight Gates Research Recipe 78', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR79', 'Naruto Eight Gates Research Recipe 79', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR80', 'Naruto Eight Gates Research Recipe 80', 'Naruto Eight Gates VIII'),
    (6, 'ANIM6RR81', 'Naruto Eight Gates Research Recipe 81', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR82', 'Naruto Eight Gates Research Recipe 82', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR83', 'Naruto Eight Gates Research Recipe 83', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR84', 'Naruto Eight Gates Research Recipe 84', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR85', 'Naruto Eight Gates Research Recipe 85', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR86', 'Naruto Eight Gates Research Recipe 86', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR87', 'Naruto Eight Gates Research Recipe 87', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR88', 'Naruto Eight Gates Research Recipe 88', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR89', 'Naruto Eight Gates Research Recipe 89', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR90', 'Naruto Eight Gates Research Recipe 90', 'Naruto Eight Gates IX'),
    (6, 'ANIM6RR91', 'Naruto Eight Gates Research Recipe 91', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR92', 'Naruto Eight Gates Research Recipe 92', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR93', 'Naruto Eight Gates Research Recipe 93', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR94', 'Naruto Eight Gates Research Recipe 94', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR95', 'Naruto Eight Gates Research Recipe 95', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR96', 'Naruto Eight Gates Research Recipe 96', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR97', 'Naruto Eight Gates Research Recipe 97', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR98', 'Naruto Eight Gates Research Recipe 98', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR99', 'Naruto Eight Gates Research Recipe 99', 'Naruto Eight Gates X'),
    (6, 'ANIM6RR100', 'Naruto Eight Gates Research Recipe 100', 'Naruto Eight Gates X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 6
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 6
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 6
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 7 of 36: recipes 601-700.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (7, 'ANIM7RR1', 'Dragon Ball Kaio-ken Research Recipe 1', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR2', 'Dragon Ball Kaio-ken Research Recipe 2', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR3', 'Dragon Ball Kaio-ken Research Recipe 3', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR4', 'Dragon Ball Kaio-ken Research Recipe 4', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR5', 'Dragon Ball Kaio-ken Research Recipe 5', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR6', 'Dragon Ball Kaio-ken Research Recipe 6', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR7', 'Dragon Ball Kaio-ken Research Recipe 7', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR8', 'Dragon Ball Kaio-ken Research Recipe 8', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR9', 'Dragon Ball Kaio-ken Research Recipe 9', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR10', 'Dragon Ball Kaio-ken Research Recipe 10', 'Naruto Kaio-ken I'),
    (7, 'ANIM7RR11', 'Dragon Ball Kaio-ken Research Recipe 11', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR12', 'Dragon Ball Kaio-ken Research Recipe 12', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR13', 'Dragon Ball Kaio-ken Research Recipe 13', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR14', 'Dragon Ball Kaio-ken Research Recipe 14', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR15', 'Dragon Ball Kaio-ken Research Recipe 15', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR16', 'Dragon Ball Kaio-ken Research Recipe 16', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR17', 'Dragon Ball Kaio-ken Research Recipe 17', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR18', 'Dragon Ball Kaio-ken Research Recipe 18', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR19', 'Dragon Ball Kaio-ken Research Recipe 19', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR20', 'Dragon Ball Kaio-ken Research Recipe 20', 'Naruto Kaio-ken II'),
    (7, 'ANIM7RR21', 'Dragon Ball Kaio-ken Research Recipe 21', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR22', 'Dragon Ball Kaio-ken Research Recipe 22', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR23', 'Dragon Ball Kaio-ken Research Recipe 23', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR24', 'Dragon Ball Kaio-ken Research Recipe 24', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR25', 'Dragon Ball Kaio-ken Research Recipe 25', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR26', 'Dragon Ball Kaio-ken Research Recipe 26', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR27', 'Dragon Ball Kaio-ken Research Recipe 27', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR28', 'Dragon Ball Kaio-ken Research Recipe 28', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR29', 'Dragon Ball Kaio-ken Research Recipe 29', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR30', 'Dragon Ball Kaio-ken Research Recipe 30', 'Naruto Kaio-ken III'),
    (7, 'ANIM7RR31', 'Dragon Ball Kaio-ken Research Recipe 31', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR32', 'Dragon Ball Kaio-ken Research Recipe 32', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR33', 'Dragon Ball Kaio-ken Research Recipe 33', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR34', 'Dragon Ball Kaio-ken Research Recipe 34', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR35', 'Dragon Ball Kaio-ken Research Recipe 35', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR36', 'Dragon Ball Kaio-ken Research Recipe 36', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR37', 'Dragon Ball Kaio-ken Research Recipe 37', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR38', 'Dragon Ball Kaio-ken Research Recipe 38', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR39', 'Dragon Ball Kaio-ken Research Recipe 39', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR40', 'Dragon Ball Kaio-ken Research Recipe 40', 'Naruto Kaio-ken IV'),
    (7, 'ANIM7RR41', 'Dragon Ball Kaio-ken Research Recipe 41', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR42', 'Dragon Ball Kaio-ken Research Recipe 42', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR43', 'Dragon Ball Kaio-ken Research Recipe 43', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR44', 'Dragon Ball Kaio-ken Research Recipe 44', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR45', 'Dragon Ball Kaio-ken Research Recipe 45', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR46', 'Dragon Ball Kaio-ken Research Recipe 46', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR47', 'Dragon Ball Kaio-ken Research Recipe 47', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR48', 'Dragon Ball Kaio-ken Research Recipe 48', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR49', 'Dragon Ball Kaio-ken Research Recipe 49', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR50', 'Dragon Ball Kaio-ken Research Recipe 50', 'Naruto Kaio-ken V'),
    (7, 'ANIM7RR51', 'Dragon Ball Kaio-ken Research Recipe 51', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR52', 'Dragon Ball Kaio-ken Research Recipe 52', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR53', 'Dragon Ball Kaio-ken Research Recipe 53', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR54', 'Dragon Ball Kaio-ken Research Recipe 54', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR55', 'Dragon Ball Kaio-ken Research Recipe 55', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR56', 'Dragon Ball Kaio-ken Research Recipe 56', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR57', 'Dragon Ball Kaio-ken Research Recipe 57', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR58', 'Dragon Ball Kaio-ken Research Recipe 58', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR59', 'Dragon Ball Kaio-ken Research Recipe 59', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR60', 'Dragon Ball Kaio-ken Research Recipe 60', 'Naruto Kaio-ken VI'),
    (7, 'ANIM7RR61', 'Dragon Ball Kaio-ken Research Recipe 61', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR62', 'Dragon Ball Kaio-ken Research Recipe 62', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR63', 'Dragon Ball Kaio-ken Research Recipe 63', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR64', 'Dragon Ball Kaio-ken Research Recipe 64', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR65', 'Dragon Ball Kaio-ken Research Recipe 65', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR66', 'Dragon Ball Kaio-ken Research Recipe 66', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR67', 'Dragon Ball Kaio-ken Research Recipe 67', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR68', 'Dragon Ball Kaio-ken Research Recipe 68', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR69', 'Dragon Ball Kaio-ken Research Recipe 69', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR70', 'Dragon Ball Kaio-ken Research Recipe 70', 'Naruto Kaio-ken VII'),
    (7, 'ANIM7RR71', 'Dragon Ball Kaio-ken Research Recipe 71', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR72', 'Dragon Ball Kaio-ken Research Recipe 72', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR73', 'Dragon Ball Kaio-ken Research Recipe 73', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR74', 'Dragon Ball Kaio-ken Research Recipe 74', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR75', 'Dragon Ball Kaio-ken Research Recipe 75', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR76', 'Dragon Ball Kaio-ken Research Recipe 76', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR77', 'Dragon Ball Kaio-ken Research Recipe 77', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR78', 'Dragon Ball Kaio-ken Research Recipe 78', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR79', 'Dragon Ball Kaio-ken Research Recipe 79', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR80', 'Dragon Ball Kaio-ken Research Recipe 80', 'Naruto Kaio-ken VIII'),
    (7, 'ANIM7RR81', 'Dragon Ball Kaio-ken Research Recipe 81', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR82', 'Dragon Ball Kaio-ken Research Recipe 82', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR83', 'Dragon Ball Kaio-ken Research Recipe 83', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR84', 'Dragon Ball Kaio-ken Research Recipe 84', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR85', 'Dragon Ball Kaio-ken Research Recipe 85', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR86', 'Dragon Ball Kaio-ken Research Recipe 86', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR87', 'Dragon Ball Kaio-ken Research Recipe 87', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR88', 'Dragon Ball Kaio-ken Research Recipe 88', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR89', 'Dragon Ball Kaio-ken Research Recipe 89', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR90', 'Dragon Ball Kaio-ken Research Recipe 90', 'Naruto Kaio-ken IX'),
    (7, 'ANIM7RR91', 'Dragon Ball Kaio-ken Research Recipe 91', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR92', 'Dragon Ball Kaio-ken Research Recipe 92', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR93', 'Dragon Ball Kaio-ken Research Recipe 93', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR94', 'Dragon Ball Kaio-ken Research Recipe 94', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR95', 'Dragon Ball Kaio-ken Research Recipe 95', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR96', 'Dragon Ball Kaio-ken Research Recipe 96', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR97', 'Dragon Ball Kaio-ken Research Recipe 97', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR98', 'Dragon Ball Kaio-ken Research Recipe 98', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR99', 'Dragon Ball Kaio-ken Research Recipe 99', 'Naruto Kaio-ken X'),
    (7, 'ANIM7RR100', 'Dragon Ball Kaio-ken Research Recipe 100', 'Naruto Kaio-ken X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 7
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 7
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 7
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 8 of 36: recipes 701-800.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (8, 'ANIM8RR1', 'Dragon Ball Super Saiyan Research Recipe 1', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR2', 'Dragon Ball Super Saiyan Research Recipe 2', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR3', 'Dragon Ball Super Saiyan Research Recipe 3', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR4', 'Dragon Ball Super Saiyan Research Recipe 4', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR5', 'Dragon Ball Super Saiyan Research Recipe 5', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR6', 'Dragon Ball Super Saiyan Research Recipe 6', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR7', 'Dragon Ball Super Saiyan Research Recipe 7', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR8', 'Dragon Ball Super Saiyan Research Recipe 8', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR9', 'Dragon Ball Super Saiyan Research Recipe 9', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR10', 'Dragon Ball Super Saiyan Research Recipe 10', 'Dragon Ball Super Saiyan I'),
    (8, 'ANIM8RR11', 'Dragon Ball Super Saiyan Research Recipe 11', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR12', 'Dragon Ball Super Saiyan Research Recipe 12', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR13', 'Dragon Ball Super Saiyan Research Recipe 13', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR14', 'Dragon Ball Super Saiyan Research Recipe 14', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR15', 'Dragon Ball Super Saiyan Research Recipe 15', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR16', 'Dragon Ball Super Saiyan Research Recipe 16', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR17', 'Dragon Ball Super Saiyan Research Recipe 17', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR18', 'Dragon Ball Super Saiyan Research Recipe 18', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR19', 'Dragon Ball Super Saiyan Research Recipe 19', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR20', 'Dragon Ball Super Saiyan Research Recipe 20', 'Dragon Ball Super Saiyan II'),
    (8, 'ANIM8RR21', 'Dragon Ball Super Saiyan Research Recipe 21', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR22', 'Dragon Ball Super Saiyan Research Recipe 22', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR23', 'Dragon Ball Super Saiyan Research Recipe 23', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR24', 'Dragon Ball Super Saiyan Research Recipe 24', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR25', 'Dragon Ball Super Saiyan Research Recipe 25', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR26', 'Dragon Ball Super Saiyan Research Recipe 26', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR27', 'Dragon Ball Super Saiyan Research Recipe 27', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR28', 'Dragon Ball Super Saiyan Research Recipe 28', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR29', 'Dragon Ball Super Saiyan Research Recipe 29', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR30', 'Dragon Ball Super Saiyan Research Recipe 30', 'Dragon Ball Super Saiyan III'),
    (8, 'ANIM8RR31', 'Dragon Ball Super Saiyan Research Recipe 31', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR32', 'Dragon Ball Super Saiyan Research Recipe 32', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR33', 'Dragon Ball Super Saiyan Research Recipe 33', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR34', 'Dragon Ball Super Saiyan Research Recipe 34', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR35', 'Dragon Ball Super Saiyan Research Recipe 35', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR36', 'Dragon Ball Super Saiyan Research Recipe 36', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR37', 'Dragon Ball Super Saiyan Research Recipe 37', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR38', 'Dragon Ball Super Saiyan Research Recipe 38', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR39', 'Dragon Ball Super Saiyan Research Recipe 39', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR40', 'Dragon Ball Super Saiyan Research Recipe 40', 'Dragon Ball Super Saiyan IV'),
    (8, 'ANIM8RR41', 'Dragon Ball Super Saiyan Research Recipe 41', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR42', 'Dragon Ball Super Saiyan Research Recipe 42', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR43', 'Dragon Ball Super Saiyan Research Recipe 43', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR44', 'Dragon Ball Super Saiyan Research Recipe 44', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR45', 'Dragon Ball Super Saiyan Research Recipe 45', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR46', 'Dragon Ball Super Saiyan Research Recipe 46', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR47', 'Dragon Ball Super Saiyan Research Recipe 47', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR48', 'Dragon Ball Super Saiyan Research Recipe 48', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR49', 'Dragon Ball Super Saiyan Research Recipe 49', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR50', 'Dragon Ball Super Saiyan Research Recipe 50', 'Dragon Ball Super Saiyan V'),
    (8, 'ANIM8RR51', 'Dragon Ball Super Saiyan Research Recipe 51', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR52', 'Dragon Ball Super Saiyan Research Recipe 52', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR53', 'Dragon Ball Super Saiyan Research Recipe 53', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR54', 'Dragon Ball Super Saiyan Research Recipe 54', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR55', 'Dragon Ball Super Saiyan Research Recipe 55', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR56', 'Dragon Ball Super Saiyan Research Recipe 56', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR57', 'Dragon Ball Super Saiyan Research Recipe 57', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR58', 'Dragon Ball Super Saiyan Research Recipe 58', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR59', 'Dragon Ball Super Saiyan Research Recipe 59', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR60', 'Dragon Ball Super Saiyan Research Recipe 60', 'Dragon Ball Super Saiyan VI'),
    (8, 'ANIM8RR61', 'Dragon Ball Super Saiyan Research Recipe 61', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR62', 'Dragon Ball Super Saiyan Research Recipe 62', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR63', 'Dragon Ball Super Saiyan Research Recipe 63', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR64', 'Dragon Ball Super Saiyan Research Recipe 64', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR65', 'Dragon Ball Super Saiyan Research Recipe 65', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR66', 'Dragon Ball Super Saiyan Research Recipe 66', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR67', 'Dragon Ball Super Saiyan Research Recipe 67', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR68', 'Dragon Ball Super Saiyan Research Recipe 68', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR69', 'Dragon Ball Super Saiyan Research Recipe 69', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR70', 'Dragon Ball Super Saiyan Research Recipe 70', 'Dragon Ball Super Saiyan VII'),
    (8, 'ANIM8RR71', 'Dragon Ball Super Saiyan Research Recipe 71', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR72', 'Dragon Ball Super Saiyan Research Recipe 72', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR73', 'Dragon Ball Super Saiyan Research Recipe 73', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR74', 'Dragon Ball Super Saiyan Research Recipe 74', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR75', 'Dragon Ball Super Saiyan Research Recipe 75', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR76', 'Dragon Ball Super Saiyan Research Recipe 76', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR77', 'Dragon Ball Super Saiyan Research Recipe 77', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR78', 'Dragon Ball Super Saiyan Research Recipe 78', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR79', 'Dragon Ball Super Saiyan Research Recipe 79', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR80', 'Dragon Ball Super Saiyan Research Recipe 80', 'Dragon Ball Super Saiyan VIII'),
    (8, 'ANIM8RR81', 'Dragon Ball Super Saiyan Research Recipe 81', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR82', 'Dragon Ball Super Saiyan Research Recipe 82', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR83', 'Dragon Ball Super Saiyan Research Recipe 83', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR84', 'Dragon Ball Super Saiyan Research Recipe 84', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR85', 'Dragon Ball Super Saiyan Research Recipe 85', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR86', 'Dragon Ball Super Saiyan Research Recipe 86', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR87', 'Dragon Ball Super Saiyan Research Recipe 87', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR88', 'Dragon Ball Super Saiyan Research Recipe 88', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR89', 'Dragon Ball Super Saiyan Research Recipe 89', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR90', 'Dragon Ball Super Saiyan Research Recipe 90', 'Dragon Ball Super Saiyan IX'),
    (8, 'ANIM8RR91', 'Dragon Ball Super Saiyan Research Recipe 91', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR92', 'Dragon Ball Super Saiyan Research Recipe 92', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR93', 'Dragon Ball Super Saiyan Research Recipe 93', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR94', 'Dragon Ball Super Saiyan Research Recipe 94', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR95', 'Dragon Ball Super Saiyan Research Recipe 95', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR96', 'Dragon Ball Super Saiyan Research Recipe 96', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR97', 'Dragon Ball Super Saiyan Research Recipe 97', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR98', 'Dragon Ball Super Saiyan Research Recipe 98', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR99', 'Dragon Ball Super Saiyan Research Recipe 99', 'Dragon Ball Super Saiyan X'),
    (8, 'ANIM8RR100', 'Dragon Ball Super Saiyan Research Recipe 100', 'Dragon Ball Super Saiyan X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 8
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 8
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 8
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 9 of 36: recipes 801-900.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (9, 'ANIM9RR1', 'Dragon Ball Ultra Instinct Research Recipe 1', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR2', 'Dragon Ball Ultra Instinct Research Recipe 2', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR3', 'Dragon Ball Ultra Instinct Research Recipe 3', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR4', 'Dragon Ball Ultra Instinct Research Recipe 4', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR5', 'Dragon Ball Ultra Instinct Research Recipe 5', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR6', 'Dragon Ball Ultra Instinct Research Recipe 6', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR7', 'Dragon Ball Ultra Instinct Research Recipe 7', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR8', 'Dragon Ball Ultra Instinct Research Recipe 8', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR9', 'Dragon Ball Ultra Instinct Research Recipe 9', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR10', 'Dragon Ball Ultra Instinct Research Recipe 10', 'Dragon Ball Ultra Instinct I'),
    (9, 'ANIM9RR11', 'Dragon Ball Ultra Instinct Research Recipe 11', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR12', 'Dragon Ball Ultra Instinct Research Recipe 12', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR13', 'Dragon Ball Ultra Instinct Research Recipe 13', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR14', 'Dragon Ball Ultra Instinct Research Recipe 14', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR15', 'Dragon Ball Ultra Instinct Research Recipe 15', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR16', 'Dragon Ball Ultra Instinct Research Recipe 16', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR17', 'Dragon Ball Ultra Instinct Research Recipe 17', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR18', 'Dragon Ball Ultra Instinct Research Recipe 18', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR19', 'Dragon Ball Ultra Instinct Research Recipe 19', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR20', 'Dragon Ball Ultra Instinct Research Recipe 20', 'Dragon Ball Ultra Instinct II'),
    (9, 'ANIM9RR21', 'Dragon Ball Ultra Instinct Research Recipe 21', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR22', 'Dragon Ball Ultra Instinct Research Recipe 22', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR23', 'Dragon Ball Ultra Instinct Research Recipe 23', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR24', 'Dragon Ball Ultra Instinct Research Recipe 24', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR25', 'Dragon Ball Ultra Instinct Research Recipe 25', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR26', 'Dragon Ball Ultra Instinct Research Recipe 26', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR27', 'Dragon Ball Ultra Instinct Research Recipe 27', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR28', 'Dragon Ball Ultra Instinct Research Recipe 28', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR29', 'Dragon Ball Ultra Instinct Research Recipe 29', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR30', 'Dragon Ball Ultra Instinct Research Recipe 30', 'Dragon Ball Ultra Instinct III'),
    (9, 'ANIM9RR31', 'Dragon Ball Ultra Instinct Research Recipe 31', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR32', 'Dragon Ball Ultra Instinct Research Recipe 32', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR33', 'Dragon Ball Ultra Instinct Research Recipe 33', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR34', 'Dragon Ball Ultra Instinct Research Recipe 34', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR35', 'Dragon Ball Ultra Instinct Research Recipe 35', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR36', 'Dragon Ball Ultra Instinct Research Recipe 36', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR37', 'Dragon Ball Ultra Instinct Research Recipe 37', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR38', 'Dragon Ball Ultra Instinct Research Recipe 38', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR39', 'Dragon Ball Ultra Instinct Research Recipe 39', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR40', 'Dragon Ball Ultra Instinct Research Recipe 40', 'Dragon Ball Ultra Instinct IV'),
    (9, 'ANIM9RR41', 'Dragon Ball Ultra Instinct Research Recipe 41', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR42', 'Dragon Ball Ultra Instinct Research Recipe 42', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR43', 'Dragon Ball Ultra Instinct Research Recipe 43', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR44', 'Dragon Ball Ultra Instinct Research Recipe 44', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR45', 'Dragon Ball Ultra Instinct Research Recipe 45', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR46', 'Dragon Ball Ultra Instinct Research Recipe 46', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR47', 'Dragon Ball Ultra Instinct Research Recipe 47', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR48', 'Dragon Ball Ultra Instinct Research Recipe 48', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR49', 'Dragon Ball Ultra Instinct Research Recipe 49', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR50', 'Dragon Ball Ultra Instinct Research Recipe 50', 'Dragon Ball Ultra Instinct V'),
    (9, 'ANIM9RR51', 'Dragon Ball Ultra Instinct Research Recipe 51', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR52', 'Dragon Ball Ultra Instinct Research Recipe 52', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR53', 'Dragon Ball Ultra Instinct Research Recipe 53', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR54', 'Dragon Ball Ultra Instinct Research Recipe 54', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR55', 'Dragon Ball Ultra Instinct Research Recipe 55', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR56', 'Dragon Ball Ultra Instinct Research Recipe 56', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR57', 'Dragon Ball Ultra Instinct Research Recipe 57', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR58', 'Dragon Ball Ultra Instinct Research Recipe 58', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR59', 'Dragon Ball Ultra Instinct Research Recipe 59', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR60', 'Dragon Ball Ultra Instinct Research Recipe 60', 'Dragon Ball Ultra Instinct VI'),
    (9, 'ANIM9RR61', 'Dragon Ball Ultra Instinct Research Recipe 61', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR62', 'Dragon Ball Ultra Instinct Research Recipe 62', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR63', 'Dragon Ball Ultra Instinct Research Recipe 63', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR64', 'Dragon Ball Ultra Instinct Research Recipe 64', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR65', 'Dragon Ball Ultra Instinct Research Recipe 65', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR66', 'Dragon Ball Ultra Instinct Research Recipe 66', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR67', 'Dragon Ball Ultra Instinct Research Recipe 67', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR68', 'Dragon Ball Ultra Instinct Research Recipe 68', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR69', 'Dragon Ball Ultra Instinct Research Recipe 69', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR70', 'Dragon Ball Ultra Instinct Research Recipe 70', 'Dragon Ball Ultra Instinct VII'),
    (9, 'ANIM9RR71', 'Dragon Ball Ultra Instinct Research Recipe 71', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR72', 'Dragon Ball Ultra Instinct Research Recipe 72', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR73', 'Dragon Ball Ultra Instinct Research Recipe 73', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR74', 'Dragon Ball Ultra Instinct Research Recipe 74', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR75', 'Dragon Ball Ultra Instinct Research Recipe 75', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR76', 'Dragon Ball Ultra Instinct Research Recipe 76', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR77', 'Dragon Ball Ultra Instinct Research Recipe 77', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR78', 'Dragon Ball Ultra Instinct Research Recipe 78', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR79', 'Dragon Ball Ultra Instinct Research Recipe 79', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR80', 'Dragon Ball Ultra Instinct Research Recipe 80', 'Dragon Ball Ultra Instinct VIII'),
    (9, 'ANIM9RR81', 'Dragon Ball Ultra Instinct Research Recipe 81', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR82', 'Dragon Ball Ultra Instinct Research Recipe 82', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR83', 'Dragon Ball Ultra Instinct Research Recipe 83', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR84', 'Dragon Ball Ultra Instinct Research Recipe 84', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR85', 'Dragon Ball Ultra Instinct Research Recipe 85', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR86', 'Dragon Ball Ultra Instinct Research Recipe 86', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR87', 'Dragon Ball Ultra Instinct Research Recipe 87', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR88', 'Dragon Ball Ultra Instinct Research Recipe 88', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR89', 'Dragon Ball Ultra Instinct Research Recipe 89', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR90', 'Dragon Ball Ultra Instinct Research Recipe 90', 'Dragon Ball Ultra Instinct IX'),
    (9, 'ANIM9RR91', 'Dragon Ball Ultra Instinct Research Recipe 91', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR92', 'Dragon Ball Ultra Instinct Research Recipe 92', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR93', 'Dragon Ball Ultra Instinct Research Recipe 93', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR94', 'Dragon Ball Ultra Instinct Research Recipe 94', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR95', 'Dragon Ball Ultra Instinct Research Recipe 95', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR96', 'Dragon Ball Ultra Instinct Research Recipe 96', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR97', 'Dragon Ball Ultra Instinct Research Recipe 97', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR98', 'Dragon Ball Ultra Instinct Research Recipe 98', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR99', 'Dragon Ball Ultra Instinct Research Recipe 99', 'Dragon Ball Ultra Instinct X'),
    (9, 'ANIM9RR100', 'Dragon Ball Ultra Instinct Research Recipe 100', 'Dragon Ball Ultra Instinct X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 9
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 9
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 9
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 10 of 36: recipes 901-1000.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (10, 'ANIM10RR1', 'Dragon Ball Ultra Ego Research Recipe 1', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR2', 'Dragon Ball Ultra Ego Research Recipe 2', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR3', 'Dragon Ball Ultra Ego Research Recipe 3', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR4', 'Dragon Ball Ultra Ego Research Recipe 4', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR5', 'Dragon Ball Ultra Ego Research Recipe 5', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR6', 'Dragon Ball Ultra Ego Research Recipe 6', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR7', 'Dragon Ball Ultra Ego Research Recipe 7', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR8', 'Dragon Ball Ultra Ego Research Recipe 8', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR9', 'Dragon Ball Ultra Ego Research Recipe 9', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR10', 'Dragon Ball Ultra Ego Research Recipe 10', 'Dragon Ball Ultra Ego I'),
    (10, 'ANIM10RR11', 'Dragon Ball Ultra Ego Research Recipe 11', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR12', 'Dragon Ball Ultra Ego Research Recipe 12', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR13', 'Dragon Ball Ultra Ego Research Recipe 13', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR14', 'Dragon Ball Ultra Ego Research Recipe 14', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR15', 'Dragon Ball Ultra Ego Research Recipe 15', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR16', 'Dragon Ball Ultra Ego Research Recipe 16', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR17', 'Dragon Ball Ultra Ego Research Recipe 17', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR18', 'Dragon Ball Ultra Ego Research Recipe 18', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR19', 'Dragon Ball Ultra Ego Research Recipe 19', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR20', 'Dragon Ball Ultra Ego Research Recipe 20', 'Dragon Ball Ultra Ego II'),
    (10, 'ANIM10RR21', 'Dragon Ball Ultra Ego Research Recipe 21', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR22', 'Dragon Ball Ultra Ego Research Recipe 22', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR23', 'Dragon Ball Ultra Ego Research Recipe 23', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR24', 'Dragon Ball Ultra Ego Research Recipe 24', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR25', 'Dragon Ball Ultra Ego Research Recipe 25', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR26', 'Dragon Ball Ultra Ego Research Recipe 26', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR27', 'Dragon Ball Ultra Ego Research Recipe 27', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR28', 'Dragon Ball Ultra Ego Research Recipe 28', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR29', 'Dragon Ball Ultra Ego Research Recipe 29', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR30', 'Dragon Ball Ultra Ego Research Recipe 30', 'Dragon Ball Ultra Ego III'),
    (10, 'ANIM10RR31', 'Dragon Ball Ultra Ego Research Recipe 31', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR32', 'Dragon Ball Ultra Ego Research Recipe 32', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR33', 'Dragon Ball Ultra Ego Research Recipe 33', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR34', 'Dragon Ball Ultra Ego Research Recipe 34', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR35', 'Dragon Ball Ultra Ego Research Recipe 35', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR36', 'Dragon Ball Ultra Ego Research Recipe 36', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR37', 'Dragon Ball Ultra Ego Research Recipe 37', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR38', 'Dragon Ball Ultra Ego Research Recipe 38', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR39', 'Dragon Ball Ultra Ego Research Recipe 39', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR40', 'Dragon Ball Ultra Ego Research Recipe 40', 'Dragon Ball Ultra Ego IV'),
    (10, 'ANIM10RR41', 'Dragon Ball Ultra Ego Research Recipe 41', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR42', 'Dragon Ball Ultra Ego Research Recipe 42', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR43', 'Dragon Ball Ultra Ego Research Recipe 43', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR44', 'Dragon Ball Ultra Ego Research Recipe 44', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR45', 'Dragon Ball Ultra Ego Research Recipe 45', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR46', 'Dragon Ball Ultra Ego Research Recipe 46', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR47', 'Dragon Ball Ultra Ego Research Recipe 47', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR48', 'Dragon Ball Ultra Ego Research Recipe 48', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR49', 'Dragon Ball Ultra Ego Research Recipe 49', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR50', 'Dragon Ball Ultra Ego Research Recipe 50', 'Dragon Ball Ultra Ego V'),
    (10, 'ANIM10RR51', 'Dragon Ball Ultra Ego Research Recipe 51', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR52', 'Dragon Ball Ultra Ego Research Recipe 52', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR53', 'Dragon Ball Ultra Ego Research Recipe 53', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR54', 'Dragon Ball Ultra Ego Research Recipe 54', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR55', 'Dragon Ball Ultra Ego Research Recipe 55', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR56', 'Dragon Ball Ultra Ego Research Recipe 56', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR57', 'Dragon Ball Ultra Ego Research Recipe 57', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR58', 'Dragon Ball Ultra Ego Research Recipe 58', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR59', 'Dragon Ball Ultra Ego Research Recipe 59', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR60', 'Dragon Ball Ultra Ego Research Recipe 60', 'Dragon Ball Ultra Ego VI'),
    (10, 'ANIM10RR61', 'Dragon Ball Ultra Ego Research Recipe 61', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR62', 'Dragon Ball Ultra Ego Research Recipe 62', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR63', 'Dragon Ball Ultra Ego Research Recipe 63', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR64', 'Dragon Ball Ultra Ego Research Recipe 64', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR65', 'Dragon Ball Ultra Ego Research Recipe 65', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR66', 'Dragon Ball Ultra Ego Research Recipe 66', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR67', 'Dragon Ball Ultra Ego Research Recipe 67', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR68', 'Dragon Ball Ultra Ego Research Recipe 68', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR69', 'Dragon Ball Ultra Ego Research Recipe 69', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR70', 'Dragon Ball Ultra Ego Research Recipe 70', 'Dragon Ball Ultra Ego VII'),
    (10, 'ANIM10RR71', 'Dragon Ball Ultra Ego Research Recipe 71', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR72', 'Dragon Ball Ultra Ego Research Recipe 72', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR73', 'Dragon Ball Ultra Ego Research Recipe 73', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR74', 'Dragon Ball Ultra Ego Research Recipe 74', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR75', 'Dragon Ball Ultra Ego Research Recipe 75', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR76', 'Dragon Ball Ultra Ego Research Recipe 76', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR77', 'Dragon Ball Ultra Ego Research Recipe 77', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR78', 'Dragon Ball Ultra Ego Research Recipe 78', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR79', 'Dragon Ball Ultra Ego Research Recipe 79', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR80', 'Dragon Ball Ultra Ego Research Recipe 80', 'Dragon Ball Ultra Ego VIII'),
    (10, 'ANIM10RR81', 'Dragon Ball Ultra Ego Research Recipe 81', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR82', 'Dragon Ball Ultra Ego Research Recipe 82', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR83', 'Dragon Ball Ultra Ego Research Recipe 83', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR84', 'Dragon Ball Ultra Ego Research Recipe 84', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR85', 'Dragon Ball Ultra Ego Research Recipe 85', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR86', 'Dragon Ball Ultra Ego Research Recipe 86', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR87', 'Dragon Ball Ultra Ego Research Recipe 87', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR88', 'Dragon Ball Ultra Ego Research Recipe 88', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR89', 'Dragon Ball Ultra Ego Research Recipe 89', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR90', 'Dragon Ball Ultra Ego Research Recipe 90', 'Dragon Ball Ultra Ego IX'),
    (10, 'ANIM10RR91', 'Dragon Ball Ultra Ego Research Recipe 91', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR92', 'Dragon Ball Ultra Ego Research Recipe 92', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR93', 'Dragon Ball Ultra Ego Research Recipe 93', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR94', 'Dragon Ball Ultra Ego Research Recipe 94', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR95', 'Dragon Ball Ultra Ego Research Recipe 95', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR96', 'Dragon Ball Ultra Ego Research Recipe 96', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR97', 'Dragon Ball Ultra Ego Research Recipe 97', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR98', 'Dragon Ball Ultra Ego Research Recipe 98', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR99', 'Dragon Ball Ultra Ego Research Recipe 99', 'Dragon Ball Ultra Ego X'),
    (10, 'ANIM10RR100', 'Dragon Ball Ultra Ego Research Recipe 100', 'Dragon Ball Ultra Ego X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 10
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 10
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 10
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 11 of 36: recipes 1001-1100.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (11, 'ANIM11RR1', 'Fairy Tail Dragon Slayer Magic Research Recipe 1', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR2', 'Fairy Tail Dragon Slayer Magic Research Recipe 2', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR3', 'Fairy Tail Dragon Slayer Magic Research Recipe 3', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR4', 'Fairy Tail Dragon Slayer Magic Research Recipe 4', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR5', 'Fairy Tail Dragon Slayer Magic Research Recipe 5', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR6', 'Fairy Tail Dragon Slayer Magic Research Recipe 6', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR7', 'Fairy Tail Dragon Slayer Magic Research Recipe 7', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR8', 'Fairy Tail Dragon Slayer Magic Research Recipe 8', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR9', 'Fairy Tail Dragon Slayer Magic Research Recipe 9', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR10', 'Fairy Tail Dragon Slayer Magic Research Recipe 10', 'Fairy Tail Dragon Slayer Magic I'),
    (11, 'ANIM11RR11', 'Fairy Tail Dragon Slayer Magic Research Recipe 11', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR12', 'Fairy Tail Dragon Slayer Magic Research Recipe 12', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR13', 'Fairy Tail Dragon Slayer Magic Research Recipe 13', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR14', 'Fairy Tail Dragon Slayer Magic Research Recipe 14', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR15', 'Fairy Tail Dragon Slayer Magic Research Recipe 15', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR16', 'Fairy Tail Dragon Slayer Magic Research Recipe 16', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR17', 'Fairy Tail Dragon Slayer Magic Research Recipe 17', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR18', 'Fairy Tail Dragon Slayer Magic Research Recipe 18', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR19', 'Fairy Tail Dragon Slayer Magic Research Recipe 19', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR20', 'Fairy Tail Dragon Slayer Magic Research Recipe 20', 'Fairy Tail Dragon Slayer Magic II'),
    (11, 'ANIM11RR21', 'Fairy Tail Dragon Slayer Magic Research Recipe 21', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR22', 'Fairy Tail Dragon Slayer Magic Research Recipe 22', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR23', 'Fairy Tail Dragon Slayer Magic Research Recipe 23', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR24', 'Fairy Tail Dragon Slayer Magic Research Recipe 24', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR25', 'Fairy Tail Dragon Slayer Magic Research Recipe 25', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR26', 'Fairy Tail Dragon Slayer Magic Research Recipe 26', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR27', 'Fairy Tail Dragon Slayer Magic Research Recipe 27', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR28', 'Fairy Tail Dragon Slayer Magic Research Recipe 28', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR29', 'Fairy Tail Dragon Slayer Magic Research Recipe 29', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR30', 'Fairy Tail Dragon Slayer Magic Research Recipe 30', 'Fairy Tail Dragon Slayer Magic III'),
    (11, 'ANIM11RR31', 'Fairy Tail Dragon Slayer Magic Research Recipe 31', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR32', 'Fairy Tail Dragon Slayer Magic Research Recipe 32', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR33', 'Fairy Tail Dragon Slayer Magic Research Recipe 33', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR34', 'Fairy Tail Dragon Slayer Magic Research Recipe 34', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR35', 'Fairy Tail Dragon Slayer Magic Research Recipe 35', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR36', 'Fairy Tail Dragon Slayer Magic Research Recipe 36', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR37', 'Fairy Tail Dragon Slayer Magic Research Recipe 37', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR38', 'Fairy Tail Dragon Slayer Magic Research Recipe 38', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR39', 'Fairy Tail Dragon Slayer Magic Research Recipe 39', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR40', 'Fairy Tail Dragon Slayer Magic Research Recipe 40', 'Fairy Tail Dragon Slayer Magic IV'),
    (11, 'ANIM11RR41', 'Fairy Tail Dragon Slayer Magic Research Recipe 41', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR42', 'Fairy Tail Dragon Slayer Magic Research Recipe 42', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR43', 'Fairy Tail Dragon Slayer Magic Research Recipe 43', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR44', 'Fairy Tail Dragon Slayer Magic Research Recipe 44', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR45', 'Fairy Tail Dragon Slayer Magic Research Recipe 45', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR46', 'Fairy Tail Dragon Slayer Magic Research Recipe 46', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR47', 'Fairy Tail Dragon Slayer Magic Research Recipe 47', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR48', 'Fairy Tail Dragon Slayer Magic Research Recipe 48', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR49', 'Fairy Tail Dragon Slayer Magic Research Recipe 49', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR50', 'Fairy Tail Dragon Slayer Magic Research Recipe 50', 'Fairy Tail Dragon Slayer Magic V'),
    (11, 'ANIM11RR51', 'Fairy Tail Dragon Slayer Magic Research Recipe 51', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR52', 'Fairy Tail Dragon Slayer Magic Research Recipe 52', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR53', 'Fairy Tail Dragon Slayer Magic Research Recipe 53', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR54', 'Fairy Tail Dragon Slayer Magic Research Recipe 54', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR55', 'Fairy Tail Dragon Slayer Magic Research Recipe 55', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR56', 'Fairy Tail Dragon Slayer Magic Research Recipe 56', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR57', 'Fairy Tail Dragon Slayer Magic Research Recipe 57', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR58', 'Fairy Tail Dragon Slayer Magic Research Recipe 58', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR59', 'Fairy Tail Dragon Slayer Magic Research Recipe 59', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR60', 'Fairy Tail Dragon Slayer Magic Research Recipe 60', 'Fairy Tail Dragon Slayer Magic VI'),
    (11, 'ANIM11RR61', 'Fairy Tail Dragon Slayer Magic Research Recipe 61', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR62', 'Fairy Tail Dragon Slayer Magic Research Recipe 62', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR63', 'Fairy Tail Dragon Slayer Magic Research Recipe 63', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR64', 'Fairy Tail Dragon Slayer Magic Research Recipe 64', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR65', 'Fairy Tail Dragon Slayer Magic Research Recipe 65', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR66', 'Fairy Tail Dragon Slayer Magic Research Recipe 66', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR67', 'Fairy Tail Dragon Slayer Magic Research Recipe 67', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR68', 'Fairy Tail Dragon Slayer Magic Research Recipe 68', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR69', 'Fairy Tail Dragon Slayer Magic Research Recipe 69', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR70', 'Fairy Tail Dragon Slayer Magic Research Recipe 70', 'Fairy Tail Dragon Slayer Magic VII'),
    (11, 'ANIM11RR71', 'Fairy Tail Dragon Slayer Magic Research Recipe 71', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR72', 'Fairy Tail Dragon Slayer Magic Research Recipe 72', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR73', 'Fairy Tail Dragon Slayer Magic Research Recipe 73', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR74', 'Fairy Tail Dragon Slayer Magic Research Recipe 74', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR75', 'Fairy Tail Dragon Slayer Magic Research Recipe 75', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR76', 'Fairy Tail Dragon Slayer Magic Research Recipe 76', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR77', 'Fairy Tail Dragon Slayer Magic Research Recipe 77', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR78', 'Fairy Tail Dragon Slayer Magic Research Recipe 78', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR79', 'Fairy Tail Dragon Slayer Magic Research Recipe 79', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR80', 'Fairy Tail Dragon Slayer Magic Research Recipe 80', 'Fairy Tail Dragon Slayer Magic VIII'),
    (11, 'ANIM11RR81', 'Fairy Tail Dragon Slayer Magic Research Recipe 81', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR82', 'Fairy Tail Dragon Slayer Magic Research Recipe 82', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR83', 'Fairy Tail Dragon Slayer Magic Research Recipe 83', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR84', 'Fairy Tail Dragon Slayer Magic Research Recipe 84', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR85', 'Fairy Tail Dragon Slayer Magic Research Recipe 85', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR86', 'Fairy Tail Dragon Slayer Magic Research Recipe 86', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR87', 'Fairy Tail Dragon Slayer Magic Research Recipe 87', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR88', 'Fairy Tail Dragon Slayer Magic Research Recipe 88', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR89', 'Fairy Tail Dragon Slayer Magic Research Recipe 89', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR90', 'Fairy Tail Dragon Slayer Magic Research Recipe 90', 'Fairy Tail Dragon Slayer Magic IX'),
    (11, 'ANIM11RR91', 'Fairy Tail Dragon Slayer Magic Research Recipe 91', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR92', 'Fairy Tail Dragon Slayer Magic Research Recipe 92', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR93', 'Fairy Tail Dragon Slayer Magic Research Recipe 93', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR94', 'Fairy Tail Dragon Slayer Magic Research Recipe 94', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR95', 'Fairy Tail Dragon Slayer Magic Research Recipe 95', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR96', 'Fairy Tail Dragon Slayer Magic Research Recipe 96', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR97', 'Fairy Tail Dragon Slayer Magic Research Recipe 97', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR98', 'Fairy Tail Dragon Slayer Magic Research Recipe 98', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR99', 'Fairy Tail Dragon Slayer Magic Research Recipe 99', 'Fairy Tail Dragon Slayer Magic X'),
    (11, 'ANIM11RR100', 'Fairy Tail Dragon Slayer Magic Research Recipe 100', 'Fairy Tail Dragon Slayer Magic X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 11
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 11
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 11
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 12 of 36: recipes 1101-1200.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (12, 'ANIM12RR1', 'Fairy Tail Celestial Spirit Magic Research Recipe 1', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR2', 'Fairy Tail Celestial Spirit Magic Research Recipe 2', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR3', 'Fairy Tail Celestial Spirit Magic Research Recipe 3', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR4', 'Fairy Tail Celestial Spirit Magic Research Recipe 4', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR5', 'Fairy Tail Celestial Spirit Magic Research Recipe 5', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR6', 'Fairy Tail Celestial Spirit Magic Research Recipe 6', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR7', 'Fairy Tail Celestial Spirit Magic Research Recipe 7', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR8', 'Fairy Tail Celestial Spirit Magic Research Recipe 8', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR9', 'Fairy Tail Celestial Spirit Magic Research Recipe 9', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR10', 'Fairy Tail Celestial Spirit Magic Research Recipe 10', 'Fairy Tail Celestial Spirit Magic I'),
    (12, 'ANIM12RR11', 'Fairy Tail Celestial Spirit Magic Research Recipe 11', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR12', 'Fairy Tail Celestial Spirit Magic Research Recipe 12', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR13', 'Fairy Tail Celestial Spirit Magic Research Recipe 13', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR14', 'Fairy Tail Celestial Spirit Magic Research Recipe 14', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR15', 'Fairy Tail Celestial Spirit Magic Research Recipe 15', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR16', 'Fairy Tail Celestial Spirit Magic Research Recipe 16', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR17', 'Fairy Tail Celestial Spirit Magic Research Recipe 17', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR18', 'Fairy Tail Celestial Spirit Magic Research Recipe 18', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR19', 'Fairy Tail Celestial Spirit Magic Research Recipe 19', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR20', 'Fairy Tail Celestial Spirit Magic Research Recipe 20', 'Fairy Tail Celestial Spirit Magic II'),
    (12, 'ANIM12RR21', 'Fairy Tail Celestial Spirit Magic Research Recipe 21', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR22', 'Fairy Tail Celestial Spirit Magic Research Recipe 22', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR23', 'Fairy Tail Celestial Spirit Magic Research Recipe 23', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR24', 'Fairy Tail Celestial Spirit Magic Research Recipe 24', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR25', 'Fairy Tail Celestial Spirit Magic Research Recipe 25', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR26', 'Fairy Tail Celestial Spirit Magic Research Recipe 26', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR27', 'Fairy Tail Celestial Spirit Magic Research Recipe 27', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR28', 'Fairy Tail Celestial Spirit Magic Research Recipe 28', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR29', 'Fairy Tail Celestial Spirit Magic Research Recipe 29', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR30', 'Fairy Tail Celestial Spirit Magic Research Recipe 30', 'Fairy Tail Celestial Spirit Magic III'),
    (12, 'ANIM12RR31', 'Fairy Tail Celestial Spirit Magic Research Recipe 31', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR32', 'Fairy Tail Celestial Spirit Magic Research Recipe 32', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR33', 'Fairy Tail Celestial Spirit Magic Research Recipe 33', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR34', 'Fairy Tail Celestial Spirit Magic Research Recipe 34', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR35', 'Fairy Tail Celestial Spirit Magic Research Recipe 35', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR36', 'Fairy Tail Celestial Spirit Magic Research Recipe 36', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR37', 'Fairy Tail Celestial Spirit Magic Research Recipe 37', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR38', 'Fairy Tail Celestial Spirit Magic Research Recipe 38', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR39', 'Fairy Tail Celestial Spirit Magic Research Recipe 39', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR40', 'Fairy Tail Celestial Spirit Magic Research Recipe 40', 'Fairy Tail Celestial Spirit Magic IV'),
    (12, 'ANIM12RR41', 'Fairy Tail Celestial Spirit Magic Research Recipe 41', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR42', 'Fairy Tail Celestial Spirit Magic Research Recipe 42', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR43', 'Fairy Tail Celestial Spirit Magic Research Recipe 43', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR44', 'Fairy Tail Celestial Spirit Magic Research Recipe 44', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR45', 'Fairy Tail Celestial Spirit Magic Research Recipe 45', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR46', 'Fairy Tail Celestial Spirit Magic Research Recipe 46', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR47', 'Fairy Tail Celestial Spirit Magic Research Recipe 47', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR48', 'Fairy Tail Celestial Spirit Magic Research Recipe 48', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR49', 'Fairy Tail Celestial Spirit Magic Research Recipe 49', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR50', 'Fairy Tail Celestial Spirit Magic Research Recipe 50', 'Fairy Tail Celestial Spirit Magic V'),
    (12, 'ANIM12RR51', 'Fairy Tail Celestial Spirit Magic Research Recipe 51', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR52', 'Fairy Tail Celestial Spirit Magic Research Recipe 52', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR53', 'Fairy Tail Celestial Spirit Magic Research Recipe 53', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR54', 'Fairy Tail Celestial Spirit Magic Research Recipe 54', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR55', 'Fairy Tail Celestial Spirit Magic Research Recipe 55', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR56', 'Fairy Tail Celestial Spirit Magic Research Recipe 56', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR57', 'Fairy Tail Celestial Spirit Magic Research Recipe 57', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR58', 'Fairy Tail Celestial Spirit Magic Research Recipe 58', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR59', 'Fairy Tail Celestial Spirit Magic Research Recipe 59', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR60', 'Fairy Tail Celestial Spirit Magic Research Recipe 60', 'Fairy Tail Celestial Spirit Magic VI'),
    (12, 'ANIM12RR61', 'Fairy Tail Celestial Spirit Magic Research Recipe 61', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR62', 'Fairy Tail Celestial Spirit Magic Research Recipe 62', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR63', 'Fairy Tail Celestial Spirit Magic Research Recipe 63', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR64', 'Fairy Tail Celestial Spirit Magic Research Recipe 64', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR65', 'Fairy Tail Celestial Spirit Magic Research Recipe 65', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR66', 'Fairy Tail Celestial Spirit Magic Research Recipe 66', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR67', 'Fairy Tail Celestial Spirit Magic Research Recipe 67', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR68', 'Fairy Tail Celestial Spirit Magic Research Recipe 68', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR69', 'Fairy Tail Celestial Spirit Magic Research Recipe 69', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR70', 'Fairy Tail Celestial Spirit Magic Research Recipe 70', 'Fairy Tail Celestial Spirit Magic VII'),
    (12, 'ANIM12RR71', 'Fairy Tail Celestial Spirit Magic Research Recipe 71', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR72', 'Fairy Tail Celestial Spirit Magic Research Recipe 72', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR73', 'Fairy Tail Celestial Spirit Magic Research Recipe 73', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR74', 'Fairy Tail Celestial Spirit Magic Research Recipe 74', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR75', 'Fairy Tail Celestial Spirit Magic Research Recipe 75', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR76', 'Fairy Tail Celestial Spirit Magic Research Recipe 76', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR77', 'Fairy Tail Celestial Spirit Magic Research Recipe 77', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR78', 'Fairy Tail Celestial Spirit Magic Research Recipe 78', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR79', 'Fairy Tail Celestial Spirit Magic Research Recipe 79', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR80', 'Fairy Tail Celestial Spirit Magic Research Recipe 80', 'Fairy Tail Celestial Spirit Magic VIII'),
    (12, 'ANIM12RR81', 'Fairy Tail Celestial Spirit Magic Research Recipe 81', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR82', 'Fairy Tail Celestial Spirit Magic Research Recipe 82', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR83', 'Fairy Tail Celestial Spirit Magic Research Recipe 83', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR84', 'Fairy Tail Celestial Spirit Magic Research Recipe 84', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR85', 'Fairy Tail Celestial Spirit Magic Research Recipe 85', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR86', 'Fairy Tail Celestial Spirit Magic Research Recipe 86', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR87', 'Fairy Tail Celestial Spirit Magic Research Recipe 87', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR88', 'Fairy Tail Celestial Spirit Magic Research Recipe 88', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR89', 'Fairy Tail Celestial Spirit Magic Research Recipe 89', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR90', 'Fairy Tail Celestial Spirit Magic Research Recipe 90', 'Fairy Tail Celestial Spirit Magic IX'),
    (12, 'ANIM12RR91', 'Fairy Tail Celestial Spirit Magic Research Recipe 91', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR92', 'Fairy Tail Celestial Spirit Magic Research Recipe 92', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR93', 'Fairy Tail Celestial Spirit Magic Research Recipe 93', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR94', 'Fairy Tail Celestial Spirit Magic Research Recipe 94', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR95', 'Fairy Tail Celestial Spirit Magic Research Recipe 95', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR96', 'Fairy Tail Celestial Spirit Magic Research Recipe 96', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR97', 'Fairy Tail Celestial Spirit Magic Research Recipe 97', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR98', 'Fairy Tail Celestial Spirit Magic Research Recipe 98', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR99', 'Fairy Tail Celestial Spirit Magic Research Recipe 99', 'Fairy Tail Celestial Spirit Magic X'),
    (12, 'ANIM12RR100', 'Fairy Tail Celestial Spirit Magic Research Recipe 100', 'Fairy Tail Celestial Spirit Magic X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 12
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 12
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 12
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 13 of 36: recipes 1201-1300.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (13, 'ANIM13RR1', 'Fairy Tail Requip Magic Research Recipe 1', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR2', 'Fairy Tail Requip Magic Research Recipe 2', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR3', 'Fairy Tail Requip Magic Research Recipe 3', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR4', 'Fairy Tail Requip Magic Research Recipe 4', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR5', 'Fairy Tail Requip Magic Research Recipe 5', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR6', 'Fairy Tail Requip Magic Research Recipe 6', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR7', 'Fairy Tail Requip Magic Research Recipe 7', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR8', 'Fairy Tail Requip Magic Research Recipe 8', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR9', 'Fairy Tail Requip Magic Research Recipe 9', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR10', 'Fairy Tail Requip Magic Research Recipe 10', 'Fairy Tail Requip Magic I'),
    (13, 'ANIM13RR11', 'Fairy Tail Requip Magic Research Recipe 11', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR12', 'Fairy Tail Requip Magic Research Recipe 12', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR13', 'Fairy Tail Requip Magic Research Recipe 13', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR14', 'Fairy Tail Requip Magic Research Recipe 14', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR15', 'Fairy Tail Requip Magic Research Recipe 15', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR16', 'Fairy Tail Requip Magic Research Recipe 16', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR17', 'Fairy Tail Requip Magic Research Recipe 17', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR18', 'Fairy Tail Requip Magic Research Recipe 18', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR19', 'Fairy Tail Requip Magic Research Recipe 19', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR20', 'Fairy Tail Requip Magic Research Recipe 20', 'Fairy Tail Requip Magic II'),
    (13, 'ANIM13RR21', 'Fairy Tail Requip Magic Research Recipe 21', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR22', 'Fairy Tail Requip Magic Research Recipe 22', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR23', 'Fairy Tail Requip Magic Research Recipe 23', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR24', 'Fairy Tail Requip Magic Research Recipe 24', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR25', 'Fairy Tail Requip Magic Research Recipe 25', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR26', 'Fairy Tail Requip Magic Research Recipe 26', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR27', 'Fairy Tail Requip Magic Research Recipe 27', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR28', 'Fairy Tail Requip Magic Research Recipe 28', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR29', 'Fairy Tail Requip Magic Research Recipe 29', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR30', 'Fairy Tail Requip Magic Research Recipe 30', 'Fairy Tail Requip Magic III'),
    (13, 'ANIM13RR31', 'Fairy Tail Requip Magic Research Recipe 31', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR32', 'Fairy Tail Requip Magic Research Recipe 32', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR33', 'Fairy Tail Requip Magic Research Recipe 33', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR34', 'Fairy Tail Requip Magic Research Recipe 34', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR35', 'Fairy Tail Requip Magic Research Recipe 35', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR36', 'Fairy Tail Requip Magic Research Recipe 36', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR37', 'Fairy Tail Requip Magic Research Recipe 37', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR38', 'Fairy Tail Requip Magic Research Recipe 38', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR39', 'Fairy Tail Requip Magic Research Recipe 39', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR40', 'Fairy Tail Requip Magic Research Recipe 40', 'Fairy Tail Requip Magic IV'),
    (13, 'ANIM13RR41', 'Fairy Tail Requip Magic Research Recipe 41', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR42', 'Fairy Tail Requip Magic Research Recipe 42', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR43', 'Fairy Tail Requip Magic Research Recipe 43', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR44', 'Fairy Tail Requip Magic Research Recipe 44', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR45', 'Fairy Tail Requip Magic Research Recipe 45', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR46', 'Fairy Tail Requip Magic Research Recipe 46', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR47', 'Fairy Tail Requip Magic Research Recipe 47', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR48', 'Fairy Tail Requip Magic Research Recipe 48', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR49', 'Fairy Tail Requip Magic Research Recipe 49', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR50', 'Fairy Tail Requip Magic Research Recipe 50', 'Fairy Tail Requip Magic V'),
    (13, 'ANIM13RR51', 'Fairy Tail Requip Magic Research Recipe 51', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR52', 'Fairy Tail Requip Magic Research Recipe 52', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR53', 'Fairy Tail Requip Magic Research Recipe 53', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR54', 'Fairy Tail Requip Magic Research Recipe 54', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR55', 'Fairy Tail Requip Magic Research Recipe 55', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR56', 'Fairy Tail Requip Magic Research Recipe 56', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR57', 'Fairy Tail Requip Magic Research Recipe 57', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR58', 'Fairy Tail Requip Magic Research Recipe 58', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR59', 'Fairy Tail Requip Magic Research Recipe 59', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR60', 'Fairy Tail Requip Magic Research Recipe 60', 'Fairy Tail Requip Magic VI'),
    (13, 'ANIM13RR61', 'Fairy Tail Requip Magic Research Recipe 61', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR62', 'Fairy Tail Requip Magic Research Recipe 62', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR63', 'Fairy Tail Requip Magic Research Recipe 63', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR64', 'Fairy Tail Requip Magic Research Recipe 64', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR65', 'Fairy Tail Requip Magic Research Recipe 65', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR66', 'Fairy Tail Requip Magic Research Recipe 66', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR67', 'Fairy Tail Requip Magic Research Recipe 67', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR68', 'Fairy Tail Requip Magic Research Recipe 68', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR69', 'Fairy Tail Requip Magic Research Recipe 69', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR70', 'Fairy Tail Requip Magic Research Recipe 70', 'Fairy Tail Requip Magic VII'),
    (13, 'ANIM13RR71', 'Fairy Tail Requip Magic Research Recipe 71', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR72', 'Fairy Tail Requip Magic Research Recipe 72', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR73', 'Fairy Tail Requip Magic Research Recipe 73', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR74', 'Fairy Tail Requip Magic Research Recipe 74', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR75', 'Fairy Tail Requip Magic Research Recipe 75', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR76', 'Fairy Tail Requip Magic Research Recipe 76', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR77', 'Fairy Tail Requip Magic Research Recipe 77', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR78', 'Fairy Tail Requip Magic Research Recipe 78', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR79', 'Fairy Tail Requip Magic Research Recipe 79', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR80', 'Fairy Tail Requip Magic Research Recipe 80', 'Fairy Tail Requip Magic VIII'),
    (13, 'ANIM13RR81', 'Fairy Tail Requip Magic Research Recipe 81', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR82', 'Fairy Tail Requip Magic Research Recipe 82', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR83', 'Fairy Tail Requip Magic Research Recipe 83', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR84', 'Fairy Tail Requip Magic Research Recipe 84', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR85', 'Fairy Tail Requip Magic Research Recipe 85', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR86', 'Fairy Tail Requip Magic Research Recipe 86', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR87', 'Fairy Tail Requip Magic Research Recipe 87', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR88', 'Fairy Tail Requip Magic Research Recipe 88', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR89', 'Fairy Tail Requip Magic Research Recipe 89', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR90', 'Fairy Tail Requip Magic Research Recipe 90', 'Fairy Tail Requip Magic IX'),
    (13, 'ANIM13RR91', 'Fairy Tail Requip Magic Research Recipe 91', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR92', 'Fairy Tail Requip Magic Research Recipe 92', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR93', 'Fairy Tail Requip Magic Research Recipe 93', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR94', 'Fairy Tail Requip Magic Research Recipe 94', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR95', 'Fairy Tail Requip Magic Research Recipe 95', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR96', 'Fairy Tail Requip Magic Research Recipe 96', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR97', 'Fairy Tail Requip Magic Research Recipe 97', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR98', 'Fairy Tail Requip Magic Research Recipe 98', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR99', 'Fairy Tail Requip Magic Research Recipe 99', 'Fairy Tail Requip Magic X'),
    (13, 'ANIM13RR100', 'Fairy Tail Requip Magic Research Recipe 100', 'Fairy Tail Requip Magic X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 13
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 13
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 13
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 14 of 36: recipes 1301-1400.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (14, 'ANIM14RR1', 'Fairy Tail Death Magic Research Recipe 1', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR2', 'Fairy Tail Death Magic Research Recipe 2', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR3', 'Fairy Tail Death Magic Research Recipe 3', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR4', 'Fairy Tail Death Magic Research Recipe 4', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR5', 'Fairy Tail Death Magic Research Recipe 5', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR6', 'Fairy Tail Death Magic Research Recipe 6', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR7', 'Fairy Tail Death Magic Research Recipe 7', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR8', 'Fairy Tail Death Magic Research Recipe 8', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR9', 'Fairy Tail Death Magic Research Recipe 9', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR10', 'Fairy Tail Death Magic Research Recipe 10', 'Fairy Tail Death Magic I'),
    (14, 'ANIM14RR11', 'Fairy Tail Death Magic Research Recipe 11', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR12', 'Fairy Tail Death Magic Research Recipe 12', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR13', 'Fairy Tail Death Magic Research Recipe 13', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR14', 'Fairy Tail Death Magic Research Recipe 14', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR15', 'Fairy Tail Death Magic Research Recipe 15', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR16', 'Fairy Tail Death Magic Research Recipe 16', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR17', 'Fairy Tail Death Magic Research Recipe 17', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR18', 'Fairy Tail Death Magic Research Recipe 18', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR19', 'Fairy Tail Death Magic Research Recipe 19', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR20', 'Fairy Tail Death Magic Research Recipe 20', 'Fairy Tail Death Magic II'),
    (14, 'ANIM14RR21', 'Fairy Tail Death Magic Research Recipe 21', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR22', 'Fairy Tail Death Magic Research Recipe 22', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR23', 'Fairy Tail Death Magic Research Recipe 23', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR24', 'Fairy Tail Death Magic Research Recipe 24', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR25', 'Fairy Tail Death Magic Research Recipe 25', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR26', 'Fairy Tail Death Magic Research Recipe 26', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR27', 'Fairy Tail Death Magic Research Recipe 27', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR28', 'Fairy Tail Death Magic Research Recipe 28', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR29', 'Fairy Tail Death Magic Research Recipe 29', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR30', 'Fairy Tail Death Magic Research Recipe 30', 'Fairy Tail Death Magic III'),
    (14, 'ANIM14RR31', 'Fairy Tail Death Magic Research Recipe 31', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR32', 'Fairy Tail Death Magic Research Recipe 32', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR33', 'Fairy Tail Death Magic Research Recipe 33', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR34', 'Fairy Tail Death Magic Research Recipe 34', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR35', 'Fairy Tail Death Magic Research Recipe 35', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR36', 'Fairy Tail Death Magic Research Recipe 36', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR37', 'Fairy Tail Death Magic Research Recipe 37', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR38', 'Fairy Tail Death Magic Research Recipe 38', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR39', 'Fairy Tail Death Magic Research Recipe 39', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR40', 'Fairy Tail Death Magic Research Recipe 40', 'Fairy Tail Death Magic IV'),
    (14, 'ANIM14RR41', 'Fairy Tail Death Magic Research Recipe 41', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR42', 'Fairy Tail Death Magic Research Recipe 42', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR43', 'Fairy Tail Death Magic Research Recipe 43', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR44', 'Fairy Tail Death Magic Research Recipe 44', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR45', 'Fairy Tail Death Magic Research Recipe 45', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR46', 'Fairy Tail Death Magic Research Recipe 46', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR47', 'Fairy Tail Death Magic Research Recipe 47', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR48', 'Fairy Tail Death Magic Research Recipe 48', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR49', 'Fairy Tail Death Magic Research Recipe 49', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR50', 'Fairy Tail Death Magic Research Recipe 50', 'Fairy Tail Death Magic V'),
    (14, 'ANIM14RR51', 'Fairy Tail Death Magic Research Recipe 51', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR52', 'Fairy Tail Death Magic Research Recipe 52', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR53', 'Fairy Tail Death Magic Research Recipe 53', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR54', 'Fairy Tail Death Magic Research Recipe 54', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR55', 'Fairy Tail Death Magic Research Recipe 55', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR56', 'Fairy Tail Death Magic Research Recipe 56', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR57', 'Fairy Tail Death Magic Research Recipe 57', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR58', 'Fairy Tail Death Magic Research Recipe 58', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR59', 'Fairy Tail Death Magic Research Recipe 59', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR60', 'Fairy Tail Death Magic Research Recipe 60', 'Fairy Tail Death Magic VI'),
    (14, 'ANIM14RR61', 'Fairy Tail Death Magic Research Recipe 61', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR62', 'Fairy Tail Death Magic Research Recipe 62', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR63', 'Fairy Tail Death Magic Research Recipe 63', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR64', 'Fairy Tail Death Magic Research Recipe 64', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR65', 'Fairy Tail Death Magic Research Recipe 65', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR66', 'Fairy Tail Death Magic Research Recipe 66', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR67', 'Fairy Tail Death Magic Research Recipe 67', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR68', 'Fairy Tail Death Magic Research Recipe 68', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR69', 'Fairy Tail Death Magic Research Recipe 69', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR70', 'Fairy Tail Death Magic Research Recipe 70', 'Fairy Tail Death Magic VII'),
    (14, 'ANIM14RR71', 'Fairy Tail Death Magic Research Recipe 71', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR72', 'Fairy Tail Death Magic Research Recipe 72', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR73', 'Fairy Tail Death Magic Research Recipe 73', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR74', 'Fairy Tail Death Magic Research Recipe 74', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR75', 'Fairy Tail Death Magic Research Recipe 75', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR76', 'Fairy Tail Death Magic Research Recipe 76', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR77', 'Fairy Tail Death Magic Research Recipe 77', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR78', 'Fairy Tail Death Magic Research Recipe 78', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR79', 'Fairy Tail Death Magic Research Recipe 79', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR80', 'Fairy Tail Death Magic Research Recipe 80', 'Fairy Tail Death Magic VIII'),
    (14, 'ANIM14RR81', 'Fairy Tail Death Magic Research Recipe 81', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR82', 'Fairy Tail Death Magic Research Recipe 82', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR83', 'Fairy Tail Death Magic Research Recipe 83', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR84', 'Fairy Tail Death Magic Research Recipe 84', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR85', 'Fairy Tail Death Magic Research Recipe 85', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR86', 'Fairy Tail Death Magic Research Recipe 86', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR87', 'Fairy Tail Death Magic Research Recipe 87', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR88', 'Fairy Tail Death Magic Research Recipe 88', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR89', 'Fairy Tail Death Magic Research Recipe 89', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR90', 'Fairy Tail Death Magic Research Recipe 90', 'Fairy Tail Death Magic IX'),
    (14, 'ANIM14RR91', 'Fairy Tail Death Magic Research Recipe 91', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR92', 'Fairy Tail Death Magic Research Recipe 92', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR93', 'Fairy Tail Death Magic Research Recipe 93', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR94', 'Fairy Tail Death Magic Research Recipe 94', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR95', 'Fairy Tail Death Magic Research Recipe 95', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR96', 'Fairy Tail Death Magic Research Recipe 96', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR97', 'Fairy Tail Death Magic Research Recipe 97', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR98', 'Fairy Tail Death Magic Research Recipe 98', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR99', 'Fairy Tail Death Magic Research Recipe 99', 'Fairy Tail Death Magic X'),
    (14, 'ANIM14RR100', 'Fairy Tail Death Magic Research Recipe 100', 'Fairy Tail Death Magic X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 14
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 14
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 14
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 15 of 36: recipes 1401-1500.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (15, 'ANIM15RR1', 'Sword Art Online Dual Wielding Research Recipe 1', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR2', 'Sword Art Online Dual Wielding Research Recipe 2', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR3', 'Sword Art Online Dual Wielding Research Recipe 3', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR4', 'Sword Art Online Dual Wielding Research Recipe 4', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR5', 'Sword Art Online Dual Wielding Research Recipe 5', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR6', 'Sword Art Online Dual Wielding Research Recipe 6', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR7', 'Sword Art Online Dual Wielding Research Recipe 7', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR8', 'Sword Art Online Dual Wielding Research Recipe 8', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR9', 'Sword Art Online Dual Wielding Research Recipe 9', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR10', 'Sword Art Online Dual Wielding Research Recipe 10', 'Sword Art Online Dual Wielding I'),
    (15, 'ANIM15RR11', 'Sword Art Online Dual Wielding Research Recipe 11', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR12', 'Sword Art Online Dual Wielding Research Recipe 12', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR13', 'Sword Art Online Dual Wielding Research Recipe 13', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR14', 'Sword Art Online Dual Wielding Research Recipe 14', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR15', 'Sword Art Online Dual Wielding Research Recipe 15', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR16', 'Sword Art Online Dual Wielding Research Recipe 16', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR17', 'Sword Art Online Dual Wielding Research Recipe 17', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR18', 'Sword Art Online Dual Wielding Research Recipe 18', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR19', 'Sword Art Online Dual Wielding Research Recipe 19', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR20', 'Sword Art Online Dual Wielding Research Recipe 20', 'Sword Art Online Dual Wielding II'),
    (15, 'ANIM15RR21', 'Sword Art Online Dual Wielding Research Recipe 21', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR22', 'Sword Art Online Dual Wielding Research Recipe 22', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR23', 'Sword Art Online Dual Wielding Research Recipe 23', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR24', 'Sword Art Online Dual Wielding Research Recipe 24', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR25', 'Sword Art Online Dual Wielding Research Recipe 25', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR26', 'Sword Art Online Dual Wielding Research Recipe 26', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR27', 'Sword Art Online Dual Wielding Research Recipe 27', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR28', 'Sword Art Online Dual Wielding Research Recipe 28', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR29', 'Sword Art Online Dual Wielding Research Recipe 29', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR30', 'Sword Art Online Dual Wielding Research Recipe 30', 'Sword Art Online Dual Wielding III'),
    (15, 'ANIM15RR31', 'Sword Art Online Dual Wielding Research Recipe 31', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR32', 'Sword Art Online Dual Wielding Research Recipe 32', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR33', 'Sword Art Online Dual Wielding Research Recipe 33', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR34', 'Sword Art Online Dual Wielding Research Recipe 34', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR35', 'Sword Art Online Dual Wielding Research Recipe 35', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR36', 'Sword Art Online Dual Wielding Research Recipe 36', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR37', 'Sword Art Online Dual Wielding Research Recipe 37', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR38', 'Sword Art Online Dual Wielding Research Recipe 38', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR39', 'Sword Art Online Dual Wielding Research Recipe 39', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR40', 'Sword Art Online Dual Wielding Research Recipe 40', 'Sword Art Online Dual Wielding IV'),
    (15, 'ANIM15RR41', 'Sword Art Online Dual Wielding Research Recipe 41', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR42', 'Sword Art Online Dual Wielding Research Recipe 42', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR43', 'Sword Art Online Dual Wielding Research Recipe 43', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR44', 'Sword Art Online Dual Wielding Research Recipe 44', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR45', 'Sword Art Online Dual Wielding Research Recipe 45', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR46', 'Sword Art Online Dual Wielding Research Recipe 46', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR47', 'Sword Art Online Dual Wielding Research Recipe 47', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR48', 'Sword Art Online Dual Wielding Research Recipe 48', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR49', 'Sword Art Online Dual Wielding Research Recipe 49', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR50', 'Sword Art Online Dual Wielding Research Recipe 50', 'Sword Art Online Dual Wielding V'),
    (15, 'ANIM15RR51', 'Sword Art Online Dual Wielding Research Recipe 51', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR52', 'Sword Art Online Dual Wielding Research Recipe 52', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR53', 'Sword Art Online Dual Wielding Research Recipe 53', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR54', 'Sword Art Online Dual Wielding Research Recipe 54', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR55', 'Sword Art Online Dual Wielding Research Recipe 55', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR56', 'Sword Art Online Dual Wielding Research Recipe 56', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR57', 'Sword Art Online Dual Wielding Research Recipe 57', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR58', 'Sword Art Online Dual Wielding Research Recipe 58', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR59', 'Sword Art Online Dual Wielding Research Recipe 59', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR60', 'Sword Art Online Dual Wielding Research Recipe 60', 'Sword Art Online Dual Wielding VI'),
    (15, 'ANIM15RR61', 'Sword Art Online Dual Wielding Research Recipe 61', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR62', 'Sword Art Online Dual Wielding Research Recipe 62', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR63', 'Sword Art Online Dual Wielding Research Recipe 63', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR64', 'Sword Art Online Dual Wielding Research Recipe 64', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR65', 'Sword Art Online Dual Wielding Research Recipe 65', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR66', 'Sword Art Online Dual Wielding Research Recipe 66', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR67', 'Sword Art Online Dual Wielding Research Recipe 67', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR68', 'Sword Art Online Dual Wielding Research Recipe 68', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR69', 'Sword Art Online Dual Wielding Research Recipe 69', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR70', 'Sword Art Online Dual Wielding Research Recipe 70', 'Sword Art Online Dual Wielding VII'),
    (15, 'ANIM15RR71', 'Sword Art Online Dual Wielding Research Recipe 71', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR72', 'Sword Art Online Dual Wielding Research Recipe 72', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR73', 'Sword Art Online Dual Wielding Research Recipe 73', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR74', 'Sword Art Online Dual Wielding Research Recipe 74', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR75', 'Sword Art Online Dual Wielding Research Recipe 75', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR76', 'Sword Art Online Dual Wielding Research Recipe 76', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR77', 'Sword Art Online Dual Wielding Research Recipe 77', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR78', 'Sword Art Online Dual Wielding Research Recipe 78', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR79', 'Sword Art Online Dual Wielding Research Recipe 79', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR80', 'Sword Art Online Dual Wielding Research Recipe 80', 'Sword Art Online Dual Wielding VIII'),
    (15, 'ANIM15RR81', 'Sword Art Online Dual Wielding Research Recipe 81', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR82', 'Sword Art Online Dual Wielding Research Recipe 82', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR83', 'Sword Art Online Dual Wielding Research Recipe 83', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR84', 'Sword Art Online Dual Wielding Research Recipe 84', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR85', 'Sword Art Online Dual Wielding Research Recipe 85', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR86', 'Sword Art Online Dual Wielding Research Recipe 86', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR87', 'Sword Art Online Dual Wielding Research Recipe 87', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR88', 'Sword Art Online Dual Wielding Research Recipe 88', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR89', 'Sword Art Online Dual Wielding Research Recipe 89', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR90', 'Sword Art Online Dual Wielding Research Recipe 90', 'Sword Art Online Dual Wielding IX'),
    (15, 'ANIM15RR91', 'Sword Art Online Dual Wielding Research Recipe 91', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR92', 'Sword Art Online Dual Wielding Research Recipe 92', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR93', 'Sword Art Online Dual Wielding Research Recipe 93', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR94', 'Sword Art Online Dual Wielding Research Recipe 94', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR95', 'Sword Art Online Dual Wielding Research Recipe 95', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR96', 'Sword Art Online Dual Wielding Research Recipe 96', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR97', 'Sword Art Online Dual Wielding Research Recipe 97', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR98', 'Sword Art Online Dual Wielding Research Recipe 98', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR99', 'Sword Art Online Dual Wielding Research Recipe 99', 'Sword Art Online Dual Wielding X'),
    (15, 'ANIM15RR100', 'Sword Art Online Dual Wielding Research Recipe 100', 'Sword Art Online Dual Wielding X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 15
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 15
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 15
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 16 of 36: recipes 1501-1600.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (16, 'ANIM16RR1', 'Sword Art Online Sword Skill Mastery Research Recipe 1', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR2', 'Sword Art Online Sword Skill Mastery Research Recipe 2', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR3', 'Sword Art Online Sword Skill Mastery Research Recipe 3', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR4', 'Sword Art Online Sword Skill Mastery Research Recipe 4', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR5', 'Sword Art Online Sword Skill Mastery Research Recipe 5', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR6', 'Sword Art Online Sword Skill Mastery Research Recipe 6', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR7', 'Sword Art Online Sword Skill Mastery Research Recipe 7', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR8', 'Sword Art Online Sword Skill Mastery Research Recipe 8', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR9', 'Sword Art Online Sword Skill Mastery Research Recipe 9', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR10', 'Sword Art Online Sword Skill Mastery Research Recipe 10', 'Sword Art Online Sword Skill Mastery I'),
    (16, 'ANIM16RR11', 'Sword Art Online Sword Skill Mastery Research Recipe 11', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR12', 'Sword Art Online Sword Skill Mastery Research Recipe 12', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR13', 'Sword Art Online Sword Skill Mastery Research Recipe 13', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR14', 'Sword Art Online Sword Skill Mastery Research Recipe 14', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR15', 'Sword Art Online Sword Skill Mastery Research Recipe 15', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR16', 'Sword Art Online Sword Skill Mastery Research Recipe 16', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR17', 'Sword Art Online Sword Skill Mastery Research Recipe 17', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR18', 'Sword Art Online Sword Skill Mastery Research Recipe 18', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR19', 'Sword Art Online Sword Skill Mastery Research Recipe 19', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR20', 'Sword Art Online Sword Skill Mastery Research Recipe 20', 'Sword Art Online Sword Skill Mastery II'),
    (16, 'ANIM16RR21', 'Sword Art Online Sword Skill Mastery Research Recipe 21', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR22', 'Sword Art Online Sword Skill Mastery Research Recipe 22', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR23', 'Sword Art Online Sword Skill Mastery Research Recipe 23', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR24', 'Sword Art Online Sword Skill Mastery Research Recipe 24', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR25', 'Sword Art Online Sword Skill Mastery Research Recipe 25', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR26', 'Sword Art Online Sword Skill Mastery Research Recipe 26', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR27', 'Sword Art Online Sword Skill Mastery Research Recipe 27', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR28', 'Sword Art Online Sword Skill Mastery Research Recipe 28', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR29', 'Sword Art Online Sword Skill Mastery Research Recipe 29', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR30', 'Sword Art Online Sword Skill Mastery Research Recipe 30', 'Sword Art Online Sword Skill Mastery III'),
    (16, 'ANIM16RR31', 'Sword Art Online Sword Skill Mastery Research Recipe 31', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR32', 'Sword Art Online Sword Skill Mastery Research Recipe 32', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR33', 'Sword Art Online Sword Skill Mastery Research Recipe 33', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR34', 'Sword Art Online Sword Skill Mastery Research Recipe 34', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR35', 'Sword Art Online Sword Skill Mastery Research Recipe 35', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR36', 'Sword Art Online Sword Skill Mastery Research Recipe 36', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR37', 'Sword Art Online Sword Skill Mastery Research Recipe 37', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR38', 'Sword Art Online Sword Skill Mastery Research Recipe 38', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR39', 'Sword Art Online Sword Skill Mastery Research Recipe 39', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR40', 'Sword Art Online Sword Skill Mastery Research Recipe 40', 'Sword Art Online Sword Skill Mastery IV'),
    (16, 'ANIM16RR41', 'Sword Art Online Sword Skill Mastery Research Recipe 41', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR42', 'Sword Art Online Sword Skill Mastery Research Recipe 42', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR43', 'Sword Art Online Sword Skill Mastery Research Recipe 43', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR44', 'Sword Art Online Sword Skill Mastery Research Recipe 44', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR45', 'Sword Art Online Sword Skill Mastery Research Recipe 45', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR46', 'Sword Art Online Sword Skill Mastery Research Recipe 46', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR47', 'Sword Art Online Sword Skill Mastery Research Recipe 47', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR48', 'Sword Art Online Sword Skill Mastery Research Recipe 48', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR49', 'Sword Art Online Sword Skill Mastery Research Recipe 49', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR50', 'Sword Art Online Sword Skill Mastery Research Recipe 50', 'Sword Art Online Sword Skill Mastery V'),
    (16, 'ANIM16RR51', 'Sword Art Online Sword Skill Mastery Research Recipe 51', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR52', 'Sword Art Online Sword Skill Mastery Research Recipe 52', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR53', 'Sword Art Online Sword Skill Mastery Research Recipe 53', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR54', 'Sword Art Online Sword Skill Mastery Research Recipe 54', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR55', 'Sword Art Online Sword Skill Mastery Research Recipe 55', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR56', 'Sword Art Online Sword Skill Mastery Research Recipe 56', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR57', 'Sword Art Online Sword Skill Mastery Research Recipe 57', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR58', 'Sword Art Online Sword Skill Mastery Research Recipe 58', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR59', 'Sword Art Online Sword Skill Mastery Research Recipe 59', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR60', 'Sword Art Online Sword Skill Mastery Research Recipe 60', 'Sword Art Online Sword Skill Mastery VI'),
    (16, 'ANIM16RR61', 'Sword Art Online Sword Skill Mastery Research Recipe 61', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR62', 'Sword Art Online Sword Skill Mastery Research Recipe 62', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR63', 'Sword Art Online Sword Skill Mastery Research Recipe 63', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR64', 'Sword Art Online Sword Skill Mastery Research Recipe 64', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR65', 'Sword Art Online Sword Skill Mastery Research Recipe 65', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR66', 'Sword Art Online Sword Skill Mastery Research Recipe 66', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR67', 'Sword Art Online Sword Skill Mastery Research Recipe 67', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR68', 'Sword Art Online Sword Skill Mastery Research Recipe 68', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR69', 'Sword Art Online Sword Skill Mastery Research Recipe 69', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR70', 'Sword Art Online Sword Skill Mastery Research Recipe 70', 'Sword Art Online Sword Skill Mastery VII'),
    (16, 'ANIM16RR71', 'Sword Art Online Sword Skill Mastery Research Recipe 71', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR72', 'Sword Art Online Sword Skill Mastery Research Recipe 72', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR73', 'Sword Art Online Sword Skill Mastery Research Recipe 73', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR74', 'Sword Art Online Sword Skill Mastery Research Recipe 74', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR75', 'Sword Art Online Sword Skill Mastery Research Recipe 75', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR76', 'Sword Art Online Sword Skill Mastery Research Recipe 76', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR77', 'Sword Art Online Sword Skill Mastery Research Recipe 77', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR78', 'Sword Art Online Sword Skill Mastery Research Recipe 78', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR79', 'Sword Art Online Sword Skill Mastery Research Recipe 79', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR80', 'Sword Art Online Sword Skill Mastery Research Recipe 80', 'Sword Art Online Sword Skill Mastery VIII'),
    (16, 'ANIM16RR81', 'Sword Art Online Sword Skill Mastery Research Recipe 81', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR82', 'Sword Art Online Sword Skill Mastery Research Recipe 82', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR83', 'Sword Art Online Sword Skill Mastery Research Recipe 83', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR84', 'Sword Art Online Sword Skill Mastery Research Recipe 84', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR85', 'Sword Art Online Sword Skill Mastery Research Recipe 85', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR86', 'Sword Art Online Sword Skill Mastery Research Recipe 86', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR87', 'Sword Art Online Sword Skill Mastery Research Recipe 87', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR88', 'Sword Art Online Sword Skill Mastery Research Recipe 88', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR89', 'Sword Art Online Sword Skill Mastery Research Recipe 89', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR90', 'Sword Art Online Sword Skill Mastery Research Recipe 90', 'Sword Art Online Sword Skill Mastery IX'),
    (16, 'ANIM16RR91', 'Sword Art Online Sword Skill Mastery Research Recipe 91', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR92', 'Sword Art Online Sword Skill Mastery Research Recipe 92', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR93', 'Sword Art Online Sword Skill Mastery Research Recipe 93', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR94', 'Sword Art Online Sword Skill Mastery Research Recipe 94', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR95', 'Sword Art Online Sword Skill Mastery Research Recipe 95', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR96', 'Sword Art Online Sword Skill Mastery Research Recipe 96', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR97', 'Sword Art Online Sword Skill Mastery Research Recipe 97', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR98', 'Sword Art Online Sword Skill Mastery Research Recipe 98', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR99', 'Sword Art Online Sword Skill Mastery Research Recipe 99', 'Sword Art Online Sword Skill Mastery X'),
    (16, 'ANIM16RR100', 'Sword Art Online Sword Skill Mastery Research Recipe 100', 'Sword Art Online Sword Skill Mastery X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 16
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 16
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 16
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 17 of 36: recipes 1601-1700.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (17, 'ANIM17RR1', 'Sword Art Online System Assist Awakening Research Recipe 1', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR2', 'Sword Art Online System Assist Awakening Research Recipe 2', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR3', 'Sword Art Online System Assist Awakening Research Recipe 3', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR4', 'Sword Art Online System Assist Awakening Research Recipe 4', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR5', 'Sword Art Online System Assist Awakening Research Recipe 5', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR6', 'Sword Art Online System Assist Awakening Research Recipe 6', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR7', 'Sword Art Online System Assist Awakening Research Recipe 7', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR8', 'Sword Art Online System Assist Awakening Research Recipe 8', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR9', 'Sword Art Online System Assist Awakening Research Recipe 9', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR10', 'Sword Art Online System Assist Awakening Research Recipe 10', 'Sword Art Online System Assist Awakening I'),
    (17, 'ANIM17RR11', 'Sword Art Online System Assist Awakening Research Recipe 11', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR12', 'Sword Art Online System Assist Awakening Research Recipe 12', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR13', 'Sword Art Online System Assist Awakening Research Recipe 13', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR14', 'Sword Art Online System Assist Awakening Research Recipe 14', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR15', 'Sword Art Online System Assist Awakening Research Recipe 15', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR16', 'Sword Art Online System Assist Awakening Research Recipe 16', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR17', 'Sword Art Online System Assist Awakening Research Recipe 17', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR18', 'Sword Art Online System Assist Awakening Research Recipe 18', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR19', 'Sword Art Online System Assist Awakening Research Recipe 19', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR20', 'Sword Art Online System Assist Awakening Research Recipe 20', 'Sword Art Online System Assist Awakening II'),
    (17, 'ANIM17RR21', 'Sword Art Online System Assist Awakening Research Recipe 21', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR22', 'Sword Art Online System Assist Awakening Research Recipe 22', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR23', 'Sword Art Online System Assist Awakening Research Recipe 23', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR24', 'Sword Art Online System Assist Awakening Research Recipe 24', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR25', 'Sword Art Online System Assist Awakening Research Recipe 25', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR26', 'Sword Art Online System Assist Awakening Research Recipe 26', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR27', 'Sword Art Online System Assist Awakening Research Recipe 27', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR28', 'Sword Art Online System Assist Awakening Research Recipe 28', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR29', 'Sword Art Online System Assist Awakening Research Recipe 29', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR30', 'Sword Art Online System Assist Awakening Research Recipe 30', 'Sword Art Online System Assist Awakening III'),
    (17, 'ANIM17RR31', 'Sword Art Online System Assist Awakening Research Recipe 31', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR32', 'Sword Art Online System Assist Awakening Research Recipe 32', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR33', 'Sword Art Online System Assist Awakening Research Recipe 33', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR34', 'Sword Art Online System Assist Awakening Research Recipe 34', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR35', 'Sword Art Online System Assist Awakening Research Recipe 35', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR36', 'Sword Art Online System Assist Awakening Research Recipe 36', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR37', 'Sword Art Online System Assist Awakening Research Recipe 37', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR38', 'Sword Art Online System Assist Awakening Research Recipe 38', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR39', 'Sword Art Online System Assist Awakening Research Recipe 39', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR40', 'Sword Art Online System Assist Awakening Research Recipe 40', 'Sword Art Online System Assist Awakening IV'),
    (17, 'ANIM17RR41', 'Sword Art Online System Assist Awakening Research Recipe 41', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR42', 'Sword Art Online System Assist Awakening Research Recipe 42', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR43', 'Sword Art Online System Assist Awakening Research Recipe 43', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR44', 'Sword Art Online System Assist Awakening Research Recipe 44', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR45', 'Sword Art Online System Assist Awakening Research Recipe 45', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR46', 'Sword Art Online System Assist Awakening Research Recipe 46', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR47', 'Sword Art Online System Assist Awakening Research Recipe 47', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR48', 'Sword Art Online System Assist Awakening Research Recipe 48', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR49', 'Sword Art Online System Assist Awakening Research Recipe 49', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR50', 'Sword Art Online System Assist Awakening Research Recipe 50', 'Sword Art Online System Assist Awakening V'),
    (17, 'ANIM17RR51', 'Sword Art Online System Assist Awakening Research Recipe 51', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR52', 'Sword Art Online System Assist Awakening Research Recipe 52', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR53', 'Sword Art Online System Assist Awakening Research Recipe 53', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR54', 'Sword Art Online System Assist Awakening Research Recipe 54', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR55', 'Sword Art Online System Assist Awakening Research Recipe 55', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR56', 'Sword Art Online System Assist Awakening Research Recipe 56', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR57', 'Sword Art Online System Assist Awakening Research Recipe 57', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR58', 'Sword Art Online System Assist Awakening Research Recipe 58', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR59', 'Sword Art Online System Assist Awakening Research Recipe 59', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR60', 'Sword Art Online System Assist Awakening Research Recipe 60', 'Sword Art Online System Assist Awakening VI'),
    (17, 'ANIM17RR61', 'Sword Art Online System Assist Awakening Research Recipe 61', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR62', 'Sword Art Online System Assist Awakening Research Recipe 62', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR63', 'Sword Art Online System Assist Awakening Research Recipe 63', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR64', 'Sword Art Online System Assist Awakening Research Recipe 64', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR65', 'Sword Art Online System Assist Awakening Research Recipe 65', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR66', 'Sword Art Online System Assist Awakening Research Recipe 66', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR67', 'Sword Art Online System Assist Awakening Research Recipe 67', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR68', 'Sword Art Online System Assist Awakening Research Recipe 68', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR69', 'Sword Art Online System Assist Awakening Research Recipe 69', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR70', 'Sword Art Online System Assist Awakening Research Recipe 70', 'Sword Art Online System Assist Awakening VII'),
    (17, 'ANIM17RR71', 'Sword Art Online System Assist Awakening Research Recipe 71', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR72', 'Sword Art Online System Assist Awakening Research Recipe 72', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR73', 'Sword Art Online System Assist Awakening Research Recipe 73', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR74', 'Sword Art Online System Assist Awakening Research Recipe 74', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR75', 'Sword Art Online System Assist Awakening Research Recipe 75', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR76', 'Sword Art Online System Assist Awakening Research Recipe 76', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR77', 'Sword Art Online System Assist Awakening Research Recipe 77', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR78', 'Sword Art Online System Assist Awakening Research Recipe 78', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR79', 'Sword Art Online System Assist Awakening Research Recipe 79', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR80', 'Sword Art Online System Assist Awakening Research Recipe 80', 'Sword Art Online System Assist Awakening VIII'),
    (17, 'ANIM17RR81', 'Sword Art Online System Assist Awakening Research Recipe 81', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR82', 'Sword Art Online System Assist Awakening Research Recipe 82', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR83', 'Sword Art Online System Assist Awakening Research Recipe 83', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR84', 'Sword Art Online System Assist Awakening Research Recipe 84', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR85', 'Sword Art Online System Assist Awakening Research Recipe 85', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR86', 'Sword Art Online System Assist Awakening Research Recipe 86', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR87', 'Sword Art Online System Assist Awakening Research Recipe 87', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR88', 'Sword Art Online System Assist Awakening Research Recipe 88', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR89', 'Sword Art Online System Assist Awakening Research Recipe 89', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR90', 'Sword Art Online System Assist Awakening Research Recipe 90', 'Sword Art Online System Assist Awakening IX'),
    (17, 'ANIM17RR91', 'Sword Art Online System Assist Awakening Research Recipe 91', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR92', 'Sword Art Online System Assist Awakening Research Recipe 92', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR93', 'Sword Art Online System Assist Awakening Research Recipe 93', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR94', 'Sword Art Online System Assist Awakening Research Recipe 94', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR95', 'Sword Art Online System Assist Awakening Research Recipe 95', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR96', 'Sword Art Online System Assist Awakening Research Recipe 96', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR97', 'Sword Art Online System Assist Awakening Research Recipe 97', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR98', 'Sword Art Online System Assist Awakening Research Recipe 98', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR99', 'Sword Art Online System Assist Awakening Research Recipe 99', 'Sword Art Online System Assist Awakening X'),
    (17, 'ANIM17RR100', 'Sword Art Online System Assist Awakening Research Recipe 100', 'Sword Art Online System Assist Awakening X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 17
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 17
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 17
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 18 of 36: recipes 1701-1800.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (18, 'ANIM18RR1', 'Demon Slayer Breathing Technique Research Recipe 1', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR2', 'Demon Slayer Breathing Technique Research Recipe 2', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR3', 'Demon Slayer Breathing Technique Research Recipe 3', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR4', 'Demon Slayer Breathing Technique Research Recipe 4', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR5', 'Demon Slayer Breathing Technique Research Recipe 5', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR6', 'Demon Slayer Breathing Technique Research Recipe 6', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR7', 'Demon Slayer Breathing Technique Research Recipe 7', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR8', 'Demon Slayer Breathing Technique Research Recipe 8', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR9', 'Demon Slayer Breathing Technique Research Recipe 9', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR10', 'Demon Slayer Breathing Technique Research Recipe 10', 'Demon Slayer Breathing Technique I'),
    (18, 'ANIM18RR11', 'Demon Slayer Breathing Technique Research Recipe 11', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR12', 'Demon Slayer Breathing Technique Research Recipe 12', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR13', 'Demon Slayer Breathing Technique Research Recipe 13', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR14', 'Demon Slayer Breathing Technique Research Recipe 14', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR15', 'Demon Slayer Breathing Technique Research Recipe 15', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR16', 'Demon Slayer Breathing Technique Research Recipe 16', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR17', 'Demon Slayer Breathing Technique Research Recipe 17', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR18', 'Demon Slayer Breathing Technique Research Recipe 18', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR19', 'Demon Slayer Breathing Technique Research Recipe 19', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR20', 'Demon Slayer Breathing Technique Research Recipe 20', 'Demon Slayer Breathing Technique II'),
    (18, 'ANIM18RR21', 'Demon Slayer Breathing Technique Research Recipe 21', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR22', 'Demon Slayer Breathing Technique Research Recipe 22', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR23', 'Demon Slayer Breathing Technique Research Recipe 23', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR24', 'Demon Slayer Breathing Technique Research Recipe 24', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR25', 'Demon Slayer Breathing Technique Research Recipe 25', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR26', 'Demon Slayer Breathing Technique Research Recipe 26', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR27', 'Demon Slayer Breathing Technique Research Recipe 27', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR28', 'Demon Slayer Breathing Technique Research Recipe 28', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR29', 'Demon Slayer Breathing Technique Research Recipe 29', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR30', 'Demon Slayer Breathing Technique Research Recipe 30', 'Demon Slayer Breathing Technique III'),
    (18, 'ANIM18RR31', 'Demon Slayer Breathing Technique Research Recipe 31', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR32', 'Demon Slayer Breathing Technique Research Recipe 32', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR33', 'Demon Slayer Breathing Technique Research Recipe 33', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR34', 'Demon Slayer Breathing Technique Research Recipe 34', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR35', 'Demon Slayer Breathing Technique Research Recipe 35', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR36', 'Demon Slayer Breathing Technique Research Recipe 36', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR37', 'Demon Slayer Breathing Technique Research Recipe 37', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR38', 'Demon Slayer Breathing Technique Research Recipe 38', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR39', 'Demon Slayer Breathing Technique Research Recipe 39', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR40', 'Demon Slayer Breathing Technique Research Recipe 40', 'Demon Slayer Breathing Technique IV'),
    (18, 'ANIM18RR41', 'Demon Slayer Breathing Technique Research Recipe 41', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR42', 'Demon Slayer Breathing Technique Research Recipe 42', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR43', 'Demon Slayer Breathing Technique Research Recipe 43', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR44', 'Demon Slayer Breathing Technique Research Recipe 44', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR45', 'Demon Slayer Breathing Technique Research Recipe 45', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR46', 'Demon Slayer Breathing Technique Research Recipe 46', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR47', 'Demon Slayer Breathing Technique Research Recipe 47', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR48', 'Demon Slayer Breathing Technique Research Recipe 48', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR49', 'Demon Slayer Breathing Technique Research Recipe 49', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR50', 'Demon Slayer Breathing Technique Research Recipe 50', 'Demon Slayer Breathing Technique V'),
    (18, 'ANIM18RR51', 'Demon Slayer Breathing Technique Research Recipe 51', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR52', 'Demon Slayer Breathing Technique Research Recipe 52', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR53', 'Demon Slayer Breathing Technique Research Recipe 53', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR54', 'Demon Slayer Breathing Technique Research Recipe 54', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR55', 'Demon Slayer Breathing Technique Research Recipe 55', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR56', 'Demon Slayer Breathing Technique Research Recipe 56', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR57', 'Demon Slayer Breathing Technique Research Recipe 57', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR58', 'Demon Slayer Breathing Technique Research Recipe 58', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR59', 'Demon Slayer Breathing Technique Research Recipe 59', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR60', 'Demon Slayer Breathing Technique Research Recipe 60', 'Demon Slayer Breathing Technique VI'),
    (18, 'ANIM18RR61', 'Demon Slayer Breathing Technique Research Recipe 61', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR62', 'Demon Slayer Breathing Technique Research Recipe 62', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR63', 'Demon Slayer Breathing Technique Research Recipe 63', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR64', 'Demon Slayer Breathing Technique Research Recipe 64', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR65', 'Demon Slayer Breathing Technique Research Recipe 65', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR66', 'Demon Slayer Breathing Technique Research Recipe 66', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR67', 'Demon Slayer Breathing Technique Research Recipe 67', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR68', 'Demon Slayer Breathing Technique Research Recipe 68', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR69', 'Demon Slayer Breathing Technique Research Recipe 69', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR70', 'Demon Slayer Breathing Technique Research Recipe 70', 'Demon Slayer Breathing Technique VII'),
    (18, 'ANIM18RR71', 'Demon Slayer Breathing Technique Research Recipe 71', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR72', 'Demon Slayer Breathing Technique Research Recipe 72', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR73', 'Demon Slayer Breathing Technique Research Recipe 73', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR74', 'Demon Slayer Breathing Technique Research Recipe 74', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR75', 'Demon Slayer Breathing Technique Research Recipe 75', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR76', 'Demon Slayer Breathing Technique Research Recipe 76', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR77', 'Demon Slayer Breathing Technique Research Recipe 77', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR78', 'Demon Slayer Breathing Technique Research Recipe 78', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR79', 'Demon Slayer Breathing Technique Research Recipe 79', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR80', 'Demon Slayer Breathing Technique Research Recipe 80', 'Demon Slayer Breathing Technique VIII'),
    (18, 'ANIM18RR81', 'Demon Slayer Breathing Technique Research Recipe 81', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR82', 'Demon Slayer Breathing Technique Research Recipe 82', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR83', 'Demon Slayer Breathing Technique Research Recipe 83', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR84', 'Demon Slayer Breathing Technique Research Recipe 84', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR85', 'Demon Slayer Breathing Technique Research Recipe 85', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR86', 'Demon Slayer Breathing Technique Research Recipe 86', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR87', 'Demon Slayer Breathing Technique Research Recipe 87', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR88', 'Demon Slayer Breathing Technique Research Recipe 88', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR89', 'Demon Slayer Breathing Technique Research Recipe 89', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR90', 'Demon Slayer Breathing Technique Research Recipe 90', 'Demon Slayer Breathing Technique IX'),
    (18, 'ANIM18RR91', 'Demon Slayer Breathing Technique Research Recipe 91', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR92', 'Demon Slayer Breathing Technique Research Recipe 92', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR93', 'Demon Slayer Breathing Technique Research Recipe 93', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR94', 'Demon Slayer Breathing Technique Research Recipe 94', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR95', 'Demon Slayer Breathing Technique Research Recipe 95', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR96', 'Demon Slayer Breathing Technique Research Recipe 96', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR97', 'Demon Slayer Breathing Technique Research Recipe 97', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR98', 'Demon Slayer Breathing Technique Research Recipe 98', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR99', 'Demon Slayer Breathing Technique Research Recipe 99', 'Demon Slayer Breathing Technique X'),
    (18, 'ANIM18RR100', 'Demon Slayer Breathing Technique Research Recipe 100', 'Demon Slayer Breathing Technique X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 18
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 18
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 18
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 19 of 36: recipes 1801-1900.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (19, 'ANIM19RR1', 'Demon Slayer Mark Research Recipe 1', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR2', 'Demon Slayer Mark Research Recipe 2', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR3', 'Demon Slayer Mark Research Recipe 3', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR4', 'Demon Slayer Mark Research Recipe 4', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR5', 'Demon Slayer Mark Research Recipe 5', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR6', 'Demon Slayer Mark Research Recipe 6', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR7', 'Demon Slayer Mark Research Recipe 7', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR8', 'Demon Slayer Mark Research Recipe 8', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR9', 'Demon Slayer Mark Research Recipe 9', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR10', 'Demon Slayer Mark Research Recipe 10', 'Demon Slayer Mark I'),
    (19, 'ANIM19RR11', 'Demon Slayer Mark Research Recipe 11', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR12', 'Demon Slayer Mark Research Recipe 12', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR13', 'Demon Slayer Mark Research Recipe 13', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR14', 'Demon Slayer Mark Research Recipe 14', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR15', 'Demon Slayer Mark Research Recipe 15', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR16', 'Demon Slayer Mark Research Recipe 16', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR17', 'Demon Slayer Mark Research Recipe 17', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR18', 'Demon Slayer Mark Research Recipe 18', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR19', 'Demon Slayer Mark Research Recipe 19', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR20', 'Demon Slayer Mark Research Recipe 20', 'Demon Slayer Mark II'),
    (19, 'ANIM19RR21', 'Demon Slayer Mark Research Recipe 21', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR22', 'Demon Slayer Mark Research Recipe 22', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR23', 'Demon Slayer Mark Research Recipe 23', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR24', 'Demon Slayer Mark Research Recipe 24', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR25', 'Demon Slayer Mark Research Recipe 25', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR26', 'Demon Slayer Mark Research Recipe 26', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR27', 'Demon Slayer Mark Research Recipe 27', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR28', 'Demon Slayer Mark Research Recipe 28', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR29', 'Demon Slayer Mark Research Recipe 29', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR30', 'Demon Slayer Mark Research Recipe 30', 'Demon Slayer Mark III'),
    (19, 'ANIM19RR31', 'Demon Slayer Mark Research Recipe 31', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR32', 'Demon Slayer Mark Research Recipe 32', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR33', 'Demon Slayer Mark Research Recipe 33', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR34', 'Demon Slayer Mark Research Recipe 34', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR35', 'Demon Slayer Mark Research Recipe 35', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR36', 'Demon Slayer Mark Research Recipe 36', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR37', 'Demon Slayer Mark Research Recipe 37', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR38', 'Demon Slayer Mark Research Recipe 38', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR39', 'Demon Slayer Mark Research Recipe 39', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR40', 'Demon Slayer Mark Research Recipe 40', 'Demon Slayer Mark IV'),
    (19, 'ANIM19RR41', 'Demon Slayer Mark Research Recipe 41', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR42', 'Demon Slayer Mark Research Recipe 42', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR43', 'Demon Slayer Mark Research Recipe 43', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR44', 'Demon Slayer Mark Research Recipe 44', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR45', 'Demon Slayer Mark Research Recipe 45', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR46', 'Demon Slayer Mark Research Recipe 46', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR47', 'Demon Slayer Mark Research Recipe 47', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR48', 'Demon Slayer Mark Research Recipe 48', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR49', 'Demon Slayer Mark Research Recipe 49', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR50', 'Demon Slayer Mark Research Recipe 50', 'Demon Slayer Mark V'),
    (19, 'ANIM19RR51', 'Demon Slayer Mark Research Recipe 51', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR52', 'Demon Slayer Mark Research Recipe 52', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR53', 'Demon Slayer Mark Research Recipe 53', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR54', 'Demon Slayer Mark Research Recipe 54', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR55', 'Demon Slayer Mark Research Recipe 55', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR56', 'Demon Slayer Mark Research Recipe 56', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR57', 'Demon Slayer Mark Research Recipe 57', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR58', 'Demon Slayer Mark Research Recipe 58', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR59', 'Demon Slayer Mark Research Recipe 59', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR60', 'Demon Slayer Mark Research Recipe 60', 'Demon Slayer Mark VI'),
    (19, 'ANIM19RR61', 'Demon Slayer Mark Research Recipe 61', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR62', 'Demon Slayer Mark Research Recipe 62', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR63', 'Demon Slayer Mark Research Recipe 63', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR64', 'Demon Slayer Mark Research Recipe 64', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR65', 'Demon Slayer Mark Research Recipe 65', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR66', 'Demon Slayer Mark Research Recipe 66', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR67', 'Demon Slayer Mark Research Recipe 67', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR68', 'Demon Slayer Mark Research Recipe 68', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR69', 'Demon Slayer Mark Research Recipe 69', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR70', 'Demon Slayer Mark Research Recipe 70', 'Demon Slayer Mark VII'),
    (19, 'ANIM19RR71', 'Demon Slayer Mark Research Recipe 71', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR72', 'Demon Slayer Mark Research Recipe 72', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR73', 'Demon Slayer Mark Research Recipe 73', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR74', 'Demon Slayer Mark Research Recipe 74', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR75', 'Demon Slayer Mark Research Recipe 75', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR76', 'Demon Slayer Mark Research Recipe 76', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR77', 'Demon Slayer Mark Research Recipe 77', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR78', 'Demon Slayer Mark Research Recipe 78', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR79', 'Demon Slayer Mark Research Recipe 79', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR80', 'Demon Slayer Mark Research Recipe 80', 'Demon Slayer Mark VIII'),
    (19, 'ANIM19RR81', 'Demon Slayer Mark Research Recipe 81', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR82', 'Demon Slayer Mark Research Recipe 82', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR83', 'Demon Slayer Mark Research Recipe 83', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR84', 'Demon Slayer Mark Research Recipe 84', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR85', 'Demon Slayer Mark Research Recipe 85', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR86', 'Demon Slayer Mark Research Recipe 86', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR87', 'Demon Slayer Mark Research Recipe 87', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR88', 'Demon Slayer Mark Research Recipe 88', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR89', 'Demon Slayer Mark Research Recipe 89', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR90', 'Demon Slayer Mark Research Recipe 90', 'Demon Slayer Mark IX'),
    (19, 'ANIM19RR91', 'Demon Slayer Mark Research Recipe 91', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR92', 'Demon Slayer Mark Research Recipe 92', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR93', 'Demon Slayer Mark Research Recipe 93', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR94', 'Demon Slayer Mark Research Recipe 94', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR95', 'Demon Slayer Mark Research Recipe 95', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR96', 'Demon Slayer Mark Research Recipe 96', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR97', 'Demon Slayer Mark Research Recipe 97', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR98', 'Demon Slayer Mark Research Recipe 98', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR99', 'Demon Slayer Mark Research Recipe 99', 'Demon Slayer Mark X'),
    (19, 'ANIM19RR100', 'Demon Slayer Mark Research Recipe 100', 'Demon Slayer Mark X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 19
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 19
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 19
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 20 of 36: recipes 1901-2000.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (20, 'ANIM20RR1', 'Bleach Shikai Mastery Research Recipe 1', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR2', 'Bleach Shikai Mastery Research Recipe 2', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR3', 'Bleach Shikai Mastery Research Recipe 3', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR4', 'Bleach Shikai Mastery Research Recipe 4', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR5', 'Bleach Shikai Mastery Research Recipe 5', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR6', 'Bleach Shikai Mastery Research Recipe 6', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR7', 'Bleach Shikai Mastery Research Recipe 7', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR8', 'Bleach Shikai Mastery Research Recipe 8', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR9', 'Bleach Shikai Mastery Research Recipe 9', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR10', 'Bleach Shikai Mastery Research Recipe 10', 'Bleach Shikai Mastery I'),
    (20, 'ANIM20RR11', 'Bleach Shikai Mastery Research Recipe 11', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR12', 'Bleach Shikai Mastery Research Recipe 12', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR13', 'Bleach Shikai Mastery Research Recipe 13', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR14', 'Bleach Shikai Mastery Research Recipe 14', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR15', 'Bleach Shikai Mastery Research Recipe 15', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR16', 'Bleach Shikai Mastery Research Recipe 16', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR17', 'Bleach Shikai Mastery Research Recipe 17', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR18', 'Bleach Shikai Mastery Research Recipe 18', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR19', 'Bleach Shikai Mastery Research Recipe 19', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR20', 'Bleach Shikai Mastery Research Recipe 20', 'Bleach Shikai Mastery II'),
    (20, 'ANIM20RR21', 'Bleach Shikai Mastery Research Recipe 21', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR22', 'Bleach Shikai Mastery Research Recipe 22', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR23', 'Bleach Shikai Mastery Research Recipe 23', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR24', 'Bleach Shikai Mastery Research Recipe 24', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR25', 'Bleach Shikai Mastery Research Recipe 25', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR26', 'Bleach Shikai Mastery Research Recipe 26', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR27', 'Bleach Shikai Mastery Research Recipe 27', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR28', 'Bleach Shikai Mastery Research Recipe 28', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR29', 'Bleach Shikai Mastery Research Recipe 29', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR30', 'Bleach Shikai Mastery Research Recipe 30', 'Bleach Shikai Mastery III'),
    (20, 'ANIM20RR31', 'Bleach Shikai Mastery Research Recipe 31', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR32', 'Bleach Shikai Mastery Research Recipe 32', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR33', 'Bleach Shikai Mastery Research Recipe 33', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR34', 'Bleach Shikai Mastery Research Recipe 34', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR35', 'Bleach Shikai Mastery Research Recipe 35', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR36', 'Bleach Shikai Mastery Research Recipe 36', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR37', 'Bleach Shikai Mastery Research Recipe 37', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR38', 'Bleach Shikai Mastery Research Recipe 38', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR39', 'Bleach Shikai Mastery Research Recipe 39', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR40', 'Bleach Shikai Mastery Research Recipe 40', 'Bleach Shikai Mastery IV'),
    (20, 'ANIM20RR41', 'Bleach Shikai Mastery Research Recipe 41', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR42', 'Bleach Shikai Mastery Research Recipe 42', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR43', 'Bleach Shikai Mastery Research Recipe 43', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR44', 'Bleach Shikai Mastery Research Recipe 44', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR45', 'Bleach Shikai Mastery Research Recipe 45', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR46', 'Bleach Shikai Mastery Research Recipe 46', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR47', 'Bleach Shikai Mastery Research Recipe 47', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR48', 'Bleach Shikai Mastery Research Recipe 48', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR49', 'Bleach Shikai Mastery Research Recipe 49', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR50', 'Bleach Shikai Mastery Research Recipe 50', 'Bleach Shikai Mastery V'),
    (20, 'ANIM20RR51', 'Bleach Shikai Mastery Research Recipe 51', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR52', 'Bleach Shikai Mastery Research Recipe 52', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR53', 'Bleach Shikai Mastery Research Recipe 53', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR54', 'Bleach Shikai Mastery Research Recipe 54', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR55', 'Bleach Shikai Mastery Research Recipe 55', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR56', 'Bleach Shikai Mastery Research Recipe 56', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR57', 'Bleach Shikai Mastery Research Recipe 57', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR58', 'Bleach Shikai Mastery Research Recipe 58', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR59', 'Bleach Shikai Mastery Research Recipe 59', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR60', 'Bleach Shikai Mastery Research Recipe 60', 'Bleach Shikai Mastery VI'),
    (20, 'ANIM20RR61', 'Bleach Shikai Mastery Research Recipe 61', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR62', 'Bleach Shikai Mastery Research Recipe 62', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR63', 'Bleach Shikai Mastery Research Recipe 63', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR64', 'Bleach Shikai Mastery Research Recipe 64', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR65', 'Bleach Shikai Mastery Research Recipe 65', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR66', 'Bleach Shikai Mastery Research Recipe 66', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR67', 'Bleach Shikai Mastery Research Recipe 67', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR68', 'Bleach Shikai Mastery Research Recipe 68', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR69', 'Bleach Shikai Mastery Research Recipe 69', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR70', 'Bleach Shikai Mastery Research Recipe 70', 'Bleach Shikai Mastery VII'),
    (20, 'ANIM20RR71', 'Bleach Shikai Mastery Research Recipe 71', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR72', 'Bleach Shikai Mastery Research Recipe 72', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR73', 'Bleach Shikai Mastery Research Recipe 73', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR74', 'Bleach Shikai Mastery Research Recipe 74', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR75', 'Bleach Shikai Mastery Research Recipe 75', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR76', 'Bleach Shikai Mastery Research Recipe 76', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR77', 'Bleach Shikai Mastery Research Recipe 77', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR78', 'Bleach Shikai Mastery Research Recipe 78', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR79', 'Bleach Shikai Mastery Research Recipe 79', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR80', 'Bleach Shikai Mastery Research Recipe 80', 'Bleach Shikai Mastery VIII'),
    (20, 'ANIM20RR81', 'Bleach Shikai Mastery Research Recipe 81', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR82', 'Bleach Shikai Mastery Research Recipe 82', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR83', 'Bleach Shikai Mastery Research Recipe 83', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR84', 'Bleach Shikai Mastery Research Recipe 84', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR85', 'Bleach Shikai Mastery Research Recipe 85', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR86', 'Bleach Shikai Mastery Research Recipe 86', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR87', 'Bleach Shikai Mastery Research Recipe 87', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR88', 'Bleach Shikai Mastery Research Recipe 88', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR89', 'Bleach Shikai Mastery Research Recipe 89', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR90', 'Bleach Shikai Mastery Research Recipe 90', 'Bleach Shikai Mastery IX'),
    (20, 'ANIM20RR91', 'Bleach Shikai Mastery Research Recipe 91', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR92', 'Bleach Shikai Mastery Research Recipe 92', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR93', 'Bleach Shikai Mastery Research Recipe 93', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR94', 'Bleach Shikai Mastery Research Recipe 94', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR95', 'Bleach Shikai Mastery Research Recipe 95', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR96', 'Bleach Shikai Mastery Research Recipe 96', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR97', 'Bleach Shikai Mastery Research Recipe 97', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR98', 'Bleach Shikai Mastery Research Recipe 98', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR99', 'Bleach Shikai Mastery Research Recipe 99', 'Bleach Shikai Mastery X'),
    (20, 'ANIM20RR100', 'Bleach Shikai Mastery Research Recipe 100', 'Bleach Shikai Mastery X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 20
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 20
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 20
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 21 of 36: recipes 2001-2100.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (21, 'ANIM21RR1', 'Bleach Bankai Awakening Research Recipe 1', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR2', 'Bleach Bankai Awakening Research Recipe 2', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR3', 'Bleach Bankai Awakening Research Recipe 3', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR4', 'Bleach Bankai Awakening Research Recipe 4', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR5', 'Bleach Bankai Awakening Research Recipe 5', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR6', 'Bleach Bankai Awakening Research Recipe 6', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR7', 'Bleach Bankai Awakening Research Recipe 7', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR8', 'Bleach Bankai Awakening Research Recipe 8', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR9', 'Bleach Bankai Awakening Research Recipe 9', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR10', 'Bleach Bankai Awakening Research Recipe 10', 'Bleach Bankai Awakening I'),
    (21, 'ANIM21RR11', 'Bleach Bankai Awakening Research Recipe 11', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR12', 'Bleach Bankai Awakening Research Recipe 12', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR13', 'Bleach Bankai Awakening Research Recipe 13', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR14', 'Bleach Bankai Awakening Research Recipe 14', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR15', 'Bleach Bankai Awakening Research Recipe 15', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR16', 'Bleach Bankai Awakening Research Recipe 16', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR17', 'Bleach Bankai Awakening Research Recipe 17', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR18', 'Bleach Bankai Awakening Research Recipe 18', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR19', 'Bleach Bankai Awakening Research Recipe 19', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR20', 'Bleach Bankai Awakening Research Recipe 20', 'Bleach Bankai Awakening II'),
    (21, 'ANIM21RR21', 'Bleach Bankai Awakening Research Recipe 21', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR22', 'Bleach Bankai Awakening Research Recipe 22', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR23', 'Bleach Bankai Awakening Research Recipe 23', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR24', 'Bleach Bankai Awakening Research Recipe 24', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR25', 'Bleach Bankai Awakening Research Recipe 25', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR26', 'Bleach Bankai Awakening Research Recipe 26', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR27', 'Bleach Bankai Awakening Research Recipe 27', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR28', 'Bleach Bankai Awakening Research Recipe 28', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR29', 'Bleach Bankai Awakening Research Recipe 29', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR30', 'Bleach Bankai Awakening Research Recipe 30', 'Bleach Bankai Awakening III'),
    (21, 'ANIM21RR31', 'Bleach Bankai Awakening Research Recipe 31', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR32', 'Bleach Bankai Awakening Research Recipe 32', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR33', 'Bleach Bankai Awakening Research Recipe 33', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR34', 'Bleach Bankai Awakening Research Recipe 34', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR35', 'Bleach Bankai Awakening Research Recipe 35', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR36', 'Bleach Bankai Awakening Research Recipe 36', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR37', 'Bleach Bankai Awakening Research Recipe 37', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR38', 'Bleach Bankai Awakening Research Recipe 38', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR39', 'Bleach Bankai Awakening Research Recipe 39', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR40', 'Bleach Bankai Awakening Research Recipe 40', 'Bleach Bankai Awakening IV'),
    (21, 'ANIM21RR41', 'Bleach Bankai Awakening Research Recipe 41', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR42', 'Bleach Bankai Awakening Research Recipe 42', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR43', 'Bleach Bankai Awakening Research Recipe 43', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR44', 'Bleach Bankai Awakening Research Recipe 44', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR45', 'Bleach Bankai Awakening Research Recipe 45', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR46', 'Bleach Bankai Awakening Research Recipe 46', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR47', 'Bleach Bankai Awakening Research Recipe 47', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR48', 'Bleach Bankai Awakening Research Recipe 48', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR49', 'Bleach Bankai Awakening Research Recipe 49', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR50', 'Bleach Bankai Awakening Research Recipe 50', 'Bleach Bankai Awakening V'),
    (21, 'ANIM21RR51', 'Bleach Bankai Awakening Research Recipe 51', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR52', 'Bleach Bankai Awakening Research Recipe 52', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR53', 'Bleach Bankai Awakening Research Recipe 53', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR54', 'Bleach Bankai Awakening Research Recipe 54', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR55', 'Bleach Bankai Awakening Research Recipe 55', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR56', 'Bleach Bankai Awakening Research Recipe 56', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR57', 'Bleach Bankai Awakening Research Recipe 57', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR58', 'Bleach Bankai Awakening Research Recipe 58', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR59', 'Bleach Bankai Awakening Research Recipe 59', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR60', 'Bleach Bankai Awakening Research Recipe 60', 'Bleach Bankai Awakening VI'),
    (21, 'ANIM21RR61', 'Bleach Bankai Awakening Research Recipe 61', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR62', 'Bleach Bankai Awakening Research Recipe 62', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR63', 'Bleach Bankai Awakening Research Recipe 63', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR64', 'Bleach Bankai Awakening Research Recipe 64', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR65', 'Bleach Bankai Awakening Research Recipe 65', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR66', 'Bleach Bankai Awakening Research Recipe 66', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR67', 'Bleach Bankai Awakening Research Recipe 67', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR68', 'Bleach Bankai Awakening Research Recipe 68', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR69', 'Bleach Bankai Awakening Research Recipe 69', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR70', 'Bleach Bankai Awakening Research Recipe 70', 'Bleach Bankai Awakening VII'),
    (21, 'ANIM21RR71', 'Bleach Bankai Awakening Research Recipe 71', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR72', 'Bleach Bankai Awakening Research Recipe 72', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR73', 'Bleach Bankai Awakening Research Recipe 73', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR74', 'Bleach Bankai Awakening Research Recipe 74', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR75', 'Bleach Bankai Awakening Research Recipe 75', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR76', 'Bleach Bankai Awakening Research Recipe 76', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR77', 'Bleach Bankai Awakening Research Recipe 77', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR78', 'Bleach Bankai Awakening Research Recipe 78', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR79', 'Bleach Bankai Awakening Research Recipe 79', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR80', 'Bleach Bankai Awakening Research Recipe 80', 'Bleach Bankai Awakening VIII'),
    (21, 'ANIM21RR81', 'Bleach Bankai Awakening Research Recipe 81', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR82', 'Bleach Bankai Awakening Research Recipe 82', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR83', 'Bleach Bankai Awakening Research Recipe 83', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR84', 'Bleach Bankai Awakening Research Recipe 84', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR85', 'Bleach Bankai Awakening Research Recipe 85', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR86', 'Bleach Bankai Awakening Research Recipe 86', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR87', 'Bleach Bankai Awakening Research Recipe 87', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR88', 'Bleach Bankai Awakening Research Recipe 88', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR89', 'Bleach Bankai Awakening Research Recipe 89', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR90', 'Bleach Bankai Awakening Research Recipe 90', 'Bleach Bankai Awakening IX'),
    (21, 'ANIM21RR91', 'Bleach Bankai Awakening Research Recipe 91', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR92', 'Bleach Bankai Awakening Research Recipe 92', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR93', 'Bleach Bankai Awakening Research Recipe 93', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR94', 'Bleach Bankai Awakening Research Recipe 94', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR95', 'Bleach Bankai Awakening Research Recipe 95', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR96', 'Bleach Bankai Awakening Research Recipe 96', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR97', 'Bleach Bankai Awakening Research Recipe 97', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR98', 'Bleach Bankai Awakening Research Recipe 98', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR99', 'Bleach Bankai Awakening Research Recipe 99', 'Bleach Bankai Awakening X'),
    (21, 'ANIM21RR100', 'Bleach Bankai Awakening Research Recipe 100', 'Bleach Bankai Awakening X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 21
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 21
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 21
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 22 of 36: recipes 2101-2200.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (22, 'ANIM22RR1', 'Bleach Hollowfication Research Recipe 1', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR2', 'Bleach Hollowfication Research Recipe 2', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR3', 'Bleach Hollowfication Research Recipe 3', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR4', 'Bleach Hollowfication Research Recipe 4', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR5', 'Bleach Hollowfication Research Recipe 5', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR6', 'Bleach Hollowfication Research Recipe 6', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR7', 'Bleach Hollowfication Research Recipe 7', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR8', 'Bleach Hollowfication Research Recipe 8', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR9', 'Bleach Hollowfication Research Recipe 9', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR10', 'Bleach Hollowfication Research Recipe 10', 'Bleach Hollowfication I'),
    (22, 'ANIM22RR11', 'Bleach Hollowfication Research Recipe 11', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR12', 'Bleach Hollowfication Research Recipe 12', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR13', 'Bleach Hollowfication Research Recipe 13', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR14', 'Bleach Hollowfication Research Recipe 14', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR15', 'Bleach Hollowfication Research Recipe 15', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR16', 'Bleach Hollowfication Research Recipe 16', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR17', 'Bleach Hollowfication Research Recipe 17', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR18', 'Bleach Hollowfication Research Recipe 18', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR19', 'Bleach Hollowfication Research Recipe 19', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR20', 'Bleach Hollowfication Research Recipe 20', 'Bleach Hollowfication II'),
    (22, 'ANIM22RR21', 'Bleach Hollowfication Research Recipe 21', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR22', 'Bleach Hollowfication Research Recipe 22', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR23', 'Bleach Hollowfication Research Recipe 23', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR24', 'Bleach Hollowfication Research Recipe 24', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR25', 'Bleach Hollowfication Research Recipe 25', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR26', 'Bleach Hollowfication Research Recipe 26', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR27', 'Bleach Hollowfication Research Recipe 27', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR28', 'Bleach Hollowfication Research Recipe 28', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR29', 'Bleach Hollowfication Research Recipe 29', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR30', 'Bleach Hollowfication Research Recipe 30', 'Bleach Hollowfication III'),
    (22, 'ANIM22RR31', 'Bleach Hollowfication Research Recipe 31', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR32', 'Bleach Hollowfication Research Recipe 32', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR33', 'Bleach Hollowfication Research Recipe 33', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR34', 'Bleach Hollowfication Research Recipe 34', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR35', 'Bleach Hollowfication Research Recipe 35', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR36', 'Bleach Hollowfication Research Recipe 36', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR37', 'Bleach Hollowfication Research Recipe 37', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR38', 'Bleach Hollowfication Research Recipe 38', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR39', 'Bleach Hollowfication Research Recipe 39', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR40', 'Bleach Hollowfication Research Recipe 40', 'Bleach Hollowfication IV'),
    (22, 'ANIM22RR41', 'Bleach Hollowfication Research Recipe 41', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR42', 'Bleach Hollowfication Research Recipe 42', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR43', 'Bleach Hollowfication Research Recipe 43', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR44', 'Bleach Hollowfication Research Recipe 44', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR45', 'Bleach Hollowfication Research Recipe 45', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR46', 'Bleach Hollowfication Research Recipe 46', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR47', 'Bleach Hollowfication Research Recipe 47', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR48', 'Bleach Hollowfication Research Recipe 48', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR49', 'Bleach Hollowfication Research Recipe 49', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR50', 'Bleach Hollowfication Research Recipe 50', 'Bleach Hollowfication V'),
    (22, 'ANIM22RR51', 'Bleach Hollowfication Research Recipe 51', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR52', 'Bleach Hollowfication Research Recipe 52', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR53', 'Bleach Hollowfication Research Recipe 53', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR54', 'Bleach Hollowfication Research Recipe 54', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR55', 'Bleach Hollowfication Research Recipe 55', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR56', 'Bleach Hollowfication Research Recipe 56', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR57', 'Bleach Hollowfication Research Recipe 57', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR58', 'Bleach Hollowfication Research Recipe 58', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR59', 'Bleach Hollowfication Research Recipe 59', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR60', 'Bleach Hollowfication Research Recipe 60', 'Bleach Hollowfication VI'),
    (22, 'ANIM22RR61', 'Bleach Hollowfication Research Recipe 61', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR62', 'Bleach Hollowfication Research Recipe 62', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR63', 'Bleach Hollowfication Research Recipe 63', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR64', 'Bleach Hollowfication Research Recipe 64', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR65', 'Bleach Hollowfication Research Recipe 65', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR66', 'Bleach Hollowfication Research Recipe 66', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR67', 'Bleach Hollowfication Research Recipe 67', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR68', 'Bleach Hollowfication Research Recipe 68', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR69', 'Bleach Hollowfication Research Recipe 69', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR70', 'Bleach Hollowfication Research Recipe 70', 'Bleach Hollowfication VII'),
    (22, 'ANIM22RR71', 'Bleach Hollowfication Research Recipe 71', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR72', 'Bleach Hollowfication Research Recipe 72', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR73', 'Bleach Hollowfication Research Recipe 73', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR74', 'Bleach Hollowfication Research Recipe 74', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR75', 'Bleach Hollowfication Research Recipe 75', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR76', 'Bleach Hollowfication Research Recipe 76', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR77', 'Bleach Hollowfication Research Recipe 77', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR78', 'Bleach Hollowfication Research Recipe 78', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR79', 'Bleach Hollowfication Research Recipe 79', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR80', 'Bleach Hollowfication Research Recipe 80', 'Bleach Hollowfication VIII'),
    (22, 'ANIM22RR81', 'Bleach Hollowfication Research Recipe 81', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR82', 'Bleach Hollowfication Research Recipe 82', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR83', 'Bleach Hollowfication Research Recipe 83', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR84', 'Bleach Hollowfication Research Recipe 84', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR85', 'Bleach Hollowfication Research Recipe 85', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR86', 'Bleach Hollowfication Research Recipe 86', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR87', 'Bleach Hollowfication Research Recipe 87', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR88', 'Bleach Hollowfication Research Recipe 88', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR89', 'Bleach Hollowfication Research Recipe 89', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR90', 'Bleach Hollowfication Research Recipe 90', 'Bleach Hollowfication IX'),
    (22, 'ANIM22RR91', 'Bleach Hollowfication Research Recipe 91', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR92', 'Bleach Hollowfication Research Recipe 92', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR93', 'Bleach Hollowfication Research Recipe 93', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR94', 'Bleach Hollowfication Research Recipe 94', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR95', 'Bleach Hollowfication Research Recipe 95', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR96', 'Bleach Hollowfication Research Recipe 96', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR97', 'Bleach Hollowfication Research Recipe 97', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR98', 'Bleach Hollowfication Research Recipe 98', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR99', 'Bleach Hollowfication Research Recipe 99', 'Bleach Hollowfication X'),
    (22, 'ANIM22RR100', 'Bleach Hollowfication Research Recipe 100', 'Bleach Hollowfication X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 22
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 22
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 22
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 23 of 36: recipes 2201-2300.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (23, 'ANIM23RR1', 'Bleach Quincy Techniques Research Recipe 1', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR2', 'Bleach Quincy Techniques Research Recipe 2', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR3', 'Bleach Quincy Techniques Research Recipe 3', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR4', 'Bleach Quincy Techniques Research Recipe 4', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR5', 'Bleach Quincy Techniques Research Recipe 5', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR6', 'Bleach Quincy Techniques Research Recipe 6', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR7', 'Bleach Quincy Techniques Research Recipe 7', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR8', 'Bleach Quincy Techniques Research Recipe 8', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR9', 'Bleach Quincy Techniques Research Recipe 9', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR10', 'Bleach Quincy Techniques Research Recipe 10', 'Bleach Quincy Techniques I'),
    (23, 'ANIM23RR11', 'Bleach Quincy Techniques Research Recipe 11', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR12', 'Bleach Quincy Techniques Research Recipe 12', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR13', 'Bleach Quincy Techniques Research Recipe 13', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR14', 'Bleach Quincy Techniques Research Recipe 14', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR15', 'Bleach Quincy Techniques Research Recipe 15', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR16', 'Bleach Quincy Techniques Research Recipe 16', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR17', 'Bleach Quincy Techniques Research Recipe 17', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR18', 'Bleach Quincy Techniques Research Recipe 18', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR19', 'Bleach Quincy Techniques Research Recipe 19', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR20', 'Bleach Quincy Techniques Research Recipe 20', 'Bleach Quincy Techniques II'),
    (23, 'ANIM23RR21', 'Bleach Quincy Techniques Research Recipe 21', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR22', 'Bleach Quincy Techniques Research Recipe 22', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR23', 'Bleach Quincy Techniques Research Recipe 23', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR24', 'Bleach Quincy Techniques Research Recipe 24', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR25', 'Bleach Quincy Techniques Research Recipe 25', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR26', 'Bleach Quincy Techniques Research Recipe 26', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR27', 'Bleach Quincy Techniques Research Recipe 27', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR28', 'Bleach Quincy Techniques Research Recipe 28', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR29', 'Bleach Quincy Techniques Research Recipe 29', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR30', 'Bleach Quincy Techniques Research Recipe 30', 'Bleach Quincy Techniques III'),
    (23, 'ANIM23RR31', 'Bleach Quincy Techniques Research Recipe 31', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR32', 'Bleach Quincy Techniques Research Recipe 32', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR33', 'Bleach Quincy Techniques Research Recipe 33', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR34', 'Bleach Quincy Techniques Research Recipe 34', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR35', 'Bleach Quincy Techniques Research Recipe 35', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR36', 'Bleach Quincy Techniques Research Recipe 36', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR37', 'Bleach Quincy Techniques Research Recipe 37', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR38', 'Bleach Quincy Techniques Research Recipe 38', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR39', 'Bleach Quincy Techniques Research Recipe 39', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR40', 'Bleach Quincy Techniques Research Recipe 40', 'Bleach Quincy Techniques IV'),
    (23, 'ANIM23RR41', 'Bleach Quincy Techniques Research Recipe 41', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR42', 'Bleach Quincy Techniques Research Recipe 42', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR43', 'Bleach Quincy Techniques Research Recipe 43', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR44', 'Bleach Quincy Techniques Research Recipe 44', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR45', 'Bleach Quincy Techniques Research Recipe 45', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR46', 'Bleach Quincy Techniques Research Recipe 46', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR47', 'Bleach Quincy Techniques Research Recipe 47', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR48', 'Bleach Quincy Techniques Research Recipe 48', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR49', 'Bleach Quincy Techniques Research Recipe 49', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR50', 'Bleach Quincy Techniques Research Recipe 50', 'Bleach Quincy Techniques V'),
    (23, 'ANIM23RR51', 'Bleach Quincy Techniques Research Recipe 51', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR52', 'Bleach Quincy Techniques Research Recipe 52', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR53', 'Bleach Quincy Techniques Research Recipe 53', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR54', 'Bleach Quincy Techniques Research Recipe 54', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR55', 'Bleach Quincy Techniques Research Recipe 55', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR56', 'Bleach Quincy Techniques Research Recipe 56', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR57', 'Bleach Quincy Techniques Research Recipe 57', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR58', 'Bleach Quincy Techniques Research Recipe 58', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR59', 'Bleach Quincy Techniques Research Recipe 59', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR60', 'Bleach Quincy Techniques Research Recipe 60', 'Bleach Quincy Techniques VI'),
    (23, 'ANIM23RR61', 'Bleach Quincy Techniques Research Recipe 61', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR62', 'Bleach Quincy Techniques Research Recipe 62', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR63', 'Bleach Quincy Techniques Research Recipe 63', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR64', 'Bleach Quincy Techniques Research Recipe 64', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR65', 'Bleach Quincy Techniques Research Recipe 65', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR66', 'Bleach Quincy Techniques Research Recipe 66', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR67', 'Bleach Quincy Techniques Research Recipe 67', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR68', 'Bleach Quincy Techniques Research Recipe 68', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR69', 'Bleach Quincy Techniques Research Recipe 69', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR70', 'Bleach Quincy Techniques Research Recipe 70', 'Bleach Quincy Techniques VII'),
    (23, 'ANIM23RR71', 'Bleach Quincy Techniques Research Recipe 71', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR72', 'Bleach Quincy Techniques Research Recipe 72', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR73', 'Bleach Quincy Techniques Research Recipe 73', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR74', 'Bleach Quincy Techniques Research Recipe 74', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR75', 'Bleach Quincy Techniques Research Recipe 75', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR76', 'Bleach Quincy Techniques Research Recipe 76', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR77', 'Bleach Quincy Techniques Research Recipe 77', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR78', 'Bleach Quincy Techniques Research Recipe 78', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR79', 'Bleach Quincy Techniques Research Recipe 79', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR80', 'Bleach Quincy Techniques Research Recipe 80', 'Bleach Quincy Techniques VIII'),
    (23, 'ANIM23RR81', 'Bleach Quincy Techniques Research Recipe 81', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR82', 'Bleach Quincy Techniques Research Recipe 82', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR83', 'Bleach Quincy Techniques Research Recipe 83', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR84', 'Bleach Quincy Techniques Research Recipe 84', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR85', 'Bleach Quincy Techniques Research Recipe 85', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR86', 'Bleach Quincy Techniques Research Recipe 86', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR87', 'Bleach Quincy Techniques Research Recipe 87', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR88', 'Bleach Quincy Techniques Research Recipe 88', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR89', 'Bleach Quincy Techniques Research Recipe 89', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR90', 'Bleach Quincy Techniques Research Recipe 90', 'Bleach Quincy Techniques IX'),
    (23, 'ANIM23RR91', 'Bleach Quincy Techniques Research Recipe 91', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR92', 'Bleach Quincy Techniques Research Recipe 92', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR93', 'Bleach Quincy Techniques Research Recipe 93', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR94', 'Bleach Quincy Techniques Research Recipe 94', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR95', 'Bleach Quincy Techniques Research Recipe 95', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR96', 'Bleach Quincy Techniques Research Recipe 96', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR97', 'Bleach Quincy Techniques Research Recipe 97', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR98', 'Bleach Quincy Techniques Research Recipe 98', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR99', 'Bleach Quincy Techniques Research Recipe 99', 'Bleach Quincy Techniques X'),
    (23, 'ANIM23RR100', 'Bleach Quincy Techniques Research Recipe 100', 'Bleach Quincy Techniques X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 23
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 23
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 23
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 24 of 36: recipes 2301-2400.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (24, 'ANIM24RR1', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 1', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR2', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 2', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR3', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 3', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR4', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 4', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR5', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 5', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR6', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 6', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR7', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 7', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR8', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 8', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR9', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 9', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR10', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 10', 'Jujutsu Kaisen Cursed Energy Control I'),
    (24, 'ANIM24RR11', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 11', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR12', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 12', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR13', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 13', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR14', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 14', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR15', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 15', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR16', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 16', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR17', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 17', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR18', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 18', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR19', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 19', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR20', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 20', 'Jujutsu Kaisen Cursed Energy Control II'),
    (24, 'ANIM24RR21', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 21', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR22', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 22', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR23', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 23', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR24', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 24', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR25', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 25', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR26', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 26', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR27', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 27', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR28', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 28', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR29', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 29', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR30', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 30', 'Jujutsu Kaisen Cursed Energy Control III'),
    (24, 'ANIM24RR31', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 31', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR32', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 32', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR33', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 33', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR34', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 34', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR35', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 35', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR36', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 36', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR37', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 37', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR38', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 38', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR39', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 39', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR40', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 40', 'Jujutsu Kaisen Cursed Energy Control IV'),
    (24, 'ANIM24RR41', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 41', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR42', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 42', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR43', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 43', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR44', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 44', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR45', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 45', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR46', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 46', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR47', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 47', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR48', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 48', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR49', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 49', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR50', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 50', 'Jujutsu Kaisen Cursed Energy Control V'),
    (24, 'ANIM24RR51', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 51', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR52', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 52', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR53', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 53', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR54', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 54', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR55', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 55', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR56', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 56', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR57', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 57', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR58', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 58', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR59', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 59', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR60', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 60', 'Jujutsu Kaisen Cursed Energy Control VI'),
    (24, 'ANIM24RR61', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 61', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR62', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 62', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR63', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 63', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR64', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 64', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR65', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 65', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR66', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 66', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR67', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 67', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR68', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 68', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR69', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 69', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR70', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 70', 'Jujutsu Kaisen Cursed Energy Control VII'),
    (24, 'ANIM24RR71', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 71', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR72', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 72', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR73', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 73', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR74', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 74', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR75', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 75', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR76', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 76', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR77', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 77', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR78', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 78', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR79', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 79', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR80', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 80', 'Jujutsu Kaisen Cursed Energy Control VIII'),
    (24, 'ANIM24RR81', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 81', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR82', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 82', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR83', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 83', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR84', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 84', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR85', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 85', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR86', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 86', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR87', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 87', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR88', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 88', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR89', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 89', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR90', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 90', 'Jujutsu Kaisen Cursed Energy Control IX'),
    (24, 'ANIM24RR91', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 91', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR92', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 92', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR93', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 93', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR94', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 94', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR95', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 95', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR96', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 96', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR97', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 97', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR98', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 98', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR99', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 99', 'Jujutsu Kaisen Cursed Energy Control X'),
    (24, 'ANIM24RR100', 'Jujutsu Kaisen Cursed Energy Control Research Recipe 100', 'Jujutsu Kaisen Cursed Energy Control X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 24
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 24
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 24
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 25 of 36: recipes 2401-2500.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (25, 'ANIM25RR1', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 1', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR2', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 2', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR3', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 3', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR4', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 4', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR5', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 5', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR6', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 6', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR7', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 7', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR8', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 8', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR9', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 9', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR10', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 10', 'Jujutsu Kaisen Cursed Technique Mastery I'),
    (25, 'ANIM25RR11', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 11', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR12', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 12', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR13', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 13', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR14', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 14', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR15', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 15', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR16', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 16', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR17', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 17', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR18', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 18', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR19', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 19', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR20', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 20', 'Jujutsu Kaisen Cursed Technique Mastery II'),
    (25, 'ANIM25RR21', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 21', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR22', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 22', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR23', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 23', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR24', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 24', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR25', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 25', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR26', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 26', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR27', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 27', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR28', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 28', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR29', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 29', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR30', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 30', 'Jujutsu Kaisen Cursed Technique Mastery III'),
    (25, 'ANIM25RR31', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 31', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR32', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 32', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR33', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 33', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR34', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 34', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR35', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 35', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR36', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 36', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR37', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 37', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR38', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 38', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR39', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 39', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR40', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 40', 'Jujutsu Kaisen Cursed Technique Mastery IV'),
    (25, 'ANIM25RR41', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 41', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR42', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 42', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR43', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 43', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR44', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 44', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR45', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 45', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR46', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 46', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR47', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 47', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR48', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 48', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR49', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 49', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR50', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 50', 'Jujutsu Kaisen Cursed Technique Mastery V'),
    (25, 'ANIM25RR51', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 51', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR52', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 52', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR53', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 53', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR54', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 54', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR55', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 55', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR56', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 56', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR57', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 57', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR58', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 58', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR59', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 59', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR60', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 60', 'Jujutsu Kaisen Cursed Technique Mastery VI'),
    (25, 'ANIM25RR61', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 61', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR62', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 62', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR63', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 63', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR64', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 64', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR65', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 65', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR66', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 66', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR67', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 67', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR68', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 68', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR69', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 69', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR70', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 70', 'Jujutsu Kaisen Cursed Technique Mastery VII'),
    (25, 'ANIM25RR71', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 71', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR72', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 72', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR73', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 73', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR74', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 74', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR75', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 75', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR76', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 76', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR77', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 77', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR78', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 78', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR79', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 79', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR80', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 80', 'Jujutsu Kaisen Cursed Technique Mastery VIII'),
    (25, 'ANIM25RR81', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 81', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR82', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 82', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR83', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 83', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR84', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 84', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR85', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 85', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR86', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 86', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR87', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 87', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR88', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 88', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR89', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 89', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR90', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 90', 'Jujutsu Kaisen Cursed Technique Mastery IX'),
    (25, 'ANIM25RR91', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 91', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR92', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 92', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR93', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 93', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR94', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 94', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR95', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 95', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR96', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 96', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR97', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 97', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR98', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 98', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR99', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 99', 'Jujutsu Kaisen Cursed Technique Mastery X'),
    (25, 'ANIM25RR100', 'Jujutsu Kaisen Cursed Technique Mastery Research Recipe 100', 'Jujutsu Kaisen Cursed Technique Mastery X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 25
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 25
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 25
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 26 of 36: recipes 2501-2600.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (26, 'ANIM26RR1', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 1', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR2', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 2', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR3', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 3', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR4', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 4', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR5', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 5', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR6', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 6', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR7', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 7', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR8', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 8', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR9', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 9', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR10', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 10', 'Jujutsu Kaisen Domain Expansion Mastery I'),
    (26, 'ANIM26RR11', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 11', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR12', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 12', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR13', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 13', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR14', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 14', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR15', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 15', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR16', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 16', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR17', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 17', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR18', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 18', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR19', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 19', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR20', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 20', 'Jujutsu Kaisen Domain Expansion Mastery II'),
    (26, 'ANIM26RR21', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 21', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR22', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 22', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR23', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 23', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR24', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 24', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR25', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 25', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR26', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 26', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR27', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 27', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR28', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 28', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR29', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 29', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR30', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 30', 'Jujutsu Kaisen Domain Expansion Mastery III'),
    (26, 'ANIM26RR31', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 31', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR32', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 32', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR33', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 33', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR34', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 34', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR35', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 35', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR36', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 36', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR37', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 37', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR38', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 38', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR39', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 39', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR40', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 40', 'Jujutsu Kaisen Domain Expansion Mastery IV'),
    (26, 'ANIM26RR41', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 41', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR42', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 42', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR43', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 43', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR44', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 44', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR45', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 45', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR46', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 46', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR47', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 47', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR48', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 48', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR49', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 49', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR50', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 50', 'Jujutsu Kaisen Domain Expansion Mastery V'),
    (26, 'ANIM26RR51', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 51', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR52', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 52', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR53', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 53', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR54', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 54', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR55', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 55', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR56', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 56', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR57', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 57', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR58', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 58', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR59', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 59', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR60', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 60', 'Jujutsu Kaisen Domain Expansion Mastery VI'),
    (26, 'ANIM26RR61', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 61', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR62', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 62', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR63', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 63', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR64', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 64', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR65', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 65', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR66', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 66', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR67', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 67', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR68', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 68', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR69', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 69', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR70', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 70', 'Jujutsu Kaisen Domain Expansion Mastery VII'),
    (26, 'ANIM26RR71', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 71', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR72', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 72', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR73', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 73', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR74', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 74', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR75', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 75', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR76', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 76', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR77', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 77', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR78', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 78', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR79', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 79', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR80', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 80', 'Jujutsu Kaisen Domain Expansion Mastery VIII'),
    (26, 'ANIM26RR81', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 81', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR82', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 82', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR83', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 83', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR84', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 84', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR85', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 85', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR86', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 86', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR87', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 87', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR88', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 88', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR89', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 89', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR90', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 90', 'Jujutsu Kaisen Domain Expansion Mastery IX'),
    (26, 'ANIM26RR91', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 91', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR92', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 92', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR93', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 93', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR94', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 94', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR95', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 95', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR96', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 96', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR97', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 97', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR98', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 98', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR99', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 99', 'Jujutsu Kaisen Domain Expansion Mastery X'),
    (26, 'ANIM26RR100', 'Jujutsu Kaisen Domain Expansion Mastery Research Recipe 100', 'Jujutsu Kaisen Domain Expansion Mastery X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 26
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 26
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 26
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 27 of 36: recipes 2601-2700.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (27, 'ANIM27RR1', 'Black Clover Grimoire Awakening Research Recipe 1', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR2', 'Black Clover Grimoire Awakening Research Recipe 2', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR3', 'Black Clover Grimoire Awakening Research Recipe 3', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR4', 'Black Clover Grimoire Awakening Research Recipe 4', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR5', 'Black Clover Grimoire Awakening Research Recipe 5', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR6', 'Black Clover Grimoire Awakening Research Recipe 6', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR7', 'Black Clover Grimoire Awakening Research Recipe 7', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR8', 'Black Clover Grimoire Awakening Research Recipe 8', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR9', 'Black Clover Grimoire Awakening Research Recipe 9', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR10', 'Black Clover Grimoire Awakening Research Recipe 10', 'Black Clover Grimoire Awakening I'),
    (27, 'ANIM27RR11', 'Black Clover Grimoire Awakening Research Recipe 11', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR12', 'Black Clover Grimoire Awakening Research Recipe 12', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR13', 'Black Clover Grimoire Awakening Research Recipe 13', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR14', 'Black Clover Grimoire Awakening Research Recipe 14', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR15', 'Black Clover Grimoire Awakening Research Recipe 15', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR16', 'Black Clover Grimoire Awakening Research Recipe 16', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR17', 'Black Clover Grimoire Awakening Research Recipe 17', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR18', 'Black Clover Grimoire Awakening Research Recipe 18', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR19', 'Black Clover Grimoire Awakening Research Recipe 19', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR20', 'Black Clover Grimoire Awakening Research Recipe 20', 'Black Clover Grimoire Awakening II'),
    (27, 'ANIM27RR21', 'Black Clover Grimoire Awakening Research Recipe 21', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR22', 'Black Clover Grimoire Awakening Research Recipe 22', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR23', 'Black Clover Grimoire Awakening Research Recipe 23', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR24', 'Black Clover Grimoire Awakening Research Recipe 24', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR25', 'Black Clover Grimoire Awakening Research Recipe 25', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR26', 'Black Clover Grimoire Awakening Research Recipe 26', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR27', 'Black Clover Grimoire Awakening Research Recipe 27', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR28', 'Black Clover Grimoire Awakening Research Recipe 28', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR29', 'Black Clover Grimoire Awakening Research Recipe 29', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR30', 'Black Clover Grimoire Awakening Research Recipe 30', 'Black Clover Grimoire Awakening III'),
    (27, 'ANIM27RR31', 'Black Clover Grimoire Awakening Research Recipe 31', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR32', 'Black Clover Grimoire Awakening Research Recipe 32', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR33', 'Black Clover Grimoire Awakening Research Recipe 33', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR34', 'Black Clover Grimoire Awakening Research Recipe 34', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR35', 'Black Clover Grimoire Awakening Research Recipe 35', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR36', 'Black Clover Grimoire Awakening Research Recipe 36', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR37', 'Black Clover Grimoire Awakening Research Recipe 37', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR38', 'Black Clover Grimoire Awakening Research Recipe 38', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR39', 'Black Clover Grimoire Awakening Research Recipe 39', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR40', 'Black Clover Grimoire Awakening Research Recipe 40', 'Black Clover Grimoire Awakening IV'),
    (27, 'ANIM27RR41', 'Black Clover Grimoire Awakening Research Recipe 41', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR42', 'Black Clover Grimoire Awakening Research Recipe 42', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR43', 'Black Clover Grimoire Awakening Research Recipe 43', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR44', 'Black Clover Grimoire Awakening Research Recipe 44', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR45', 'Black Clover Grimoire Awakening Research Recipe 45', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR46', 'Black Clover Grimoire Awakening Research Recipe 46', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR47', 'Black Clover Grimoire Awakening Research Recipe 47', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR48', 'Black Clover Grimoire Awakening Research Recipe 48', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR49', 'Black Clover Grimoire Awakening Research Recipe 49', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR50', 'Black Clover Grimoire Awakening Research Recipe 50', 'Black Clover Grimoire Awakening V'),
    (27, 'ANIM27RR51', 'Black Clover Grimoire Awakening Research Recipe 51', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR52', 'Black Clover Grimoire Awakening Research Recipe 52', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR53', 'Black Clover Grimoire Awakening Research Recipe 53', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR54', 'Black Clover Grimoire Awakening Research Recipe 54', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR55', 'Black Clover Grimoire Awakening Research Recipe 55', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR56', 'Black Clover Grimoire Awakening Research Recipe 56', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR57', 'Black Clover Grimoire Awakening Research Recipe 57', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR58', 'Black Clover Grimoire Awakening Research Recipe 58', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR59', 'Black Clover Grimoire Awakening Research Recipe 59', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR60', 'Black Clover Grimoire Awakening Research Recipe 60', 'Black Clover Grimoire Awakening VI'),
    (27, 'ANIM27RR61', 'Black Clover Grimoire Awakening Research Recipe 61', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR62', 'Black Clover Grimoire Awakening Research Recipe 62', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR63', 'Black Clover Grimoire Awakening Research Recipe 63', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR64', 'Black Clover Grimoire Awakening Research Recipe 64', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR65', 'Black Clover Grimoire Awakening Research Recipe 65', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR66', 'Black Clover Grimoire Awakening Research Recipe 66', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR67', 'Black Clover Grimoire Awakening Research Recipe 67', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR68', 'Black Clover Grimoire Awakening Research Recipe 68', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR69', 'Black Clover Grimoire Awakening Research Recipe 69', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR70', 'Black Clover Grimoire Awakening Research Recipe 70', 'Black Clover Grimoire Awakening VII'),
    (27, 'ANIM27RR71', 'Black Clover Grimoire Awakening Research Recipe 71', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR72', 'Black Clover Grimoire Awakening Research Recipe 72', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR73', 'Black Clover Grimoire Awakening Research Recipe 73', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR74', 'Black Clover Grimoire Awakening Research Recipe 74', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR75', 'Black Clover Grimoire Awakening Research Recipe 75', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR76', 'Black Clover Grimoire Awakening Research Recipe 76', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR77', 'Black Clover Grimoire Awakening Research Recipe 77', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR78', 'Black Clover Grimoire Awakening Research Recipe 78', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR79', 'Black Clover Grimoire Awakening Research Recipe 79', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR80', 'Black Clover Grimoire Awakening Research Recipe 80', 'Black Clover Grimoire Awakening VIII'),
    (27, 'ANIM27RR81', 'Black Clover Grimoire Awakening Research Recipe 81', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR82', 'Black Clover Grimoire Awakening Research Recipe 82', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR83', 'Black Clover Grimoire Awakening Research Recipe 83', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR84', 'Black Clover Grimoire Awakening Research Recipe 84', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR85', 'Black Clover Grimoire Awakening Research Recipe 85', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR86', 'Black Clover Grimoire Awakening Research Recipe 86', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR87', 'Black Clover Grimoire Awakening Research Recipe 87', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR88', 'Black Clover Grimoire Awakening Research Recipe 88', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR89', 'Black Clover Grimoire Awakening Research Recipe 89', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR90', 'Black Clover Grimoire Awakening Research Recipe 90', 'Black Clover Grimoire Awakening IX'),
    (27, 'ANIM27RR91', 'Black Clover Grimoire Awakening Research Recipe 91', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR92', 'Black Clover Grimoire Awakening Research Recipe 92', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR93', 'Black Clover Grimoire Awakening Research Recipe 93', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR94', 'Black Clover Grimoire Awakening Research Recipe 94', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR95', 'Black Clover Grimoire Awakening Research Recipe 95', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR96', 'Black Clover Grimoire Awakening Research Recipe 96', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR97', 'Black Clover Grimoire Awakening Research Recipe 97', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR98', 'Black Clover Grimoire Awakening Research Recipe 98', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR99', 'Black Clover Grimoire Awakening Research Recipe 99', 'Black Clover Grimoire Awakening X'),
    (27, 'ANIM27RR100', 'Black Clover Grimoire Awakening Research Recipe 100', 'Black Clover Grimoire Awakening X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 27
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 27
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 27
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 28 of 36: recipes 2701-2800.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (28, 'ANIM28RR1', 'Black Clover Magic Affinity Mastery Research Recipe 1', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR2', 'Black Clover Magic Affinity Mastery Research Recipe 2', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR3', 'Black Clover Magic Affinity Mastery Research Recipe 3', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR4', 'Black Clover Magic Affinity Mastery Research Recipe 4', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR5', 'Black Clover Magic Affinity Mastery Research Recipe 5', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR6', 'Black Clover Magic Affinity Mastery Research Recipe 6', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR7', 'Black Clover Magic Affinity Mastery Research Recipe 7', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR8', 'Black Clover Magic Affinity Mastery Research Recipe 8', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR9', 'Black Clover Magic Affinity Mastery Research Recipe 9', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR10', 'Black Clover Magic Affinity Mastery Research Recipe 10', 'Black Clover Magic Affinity Mastery I'),
    (28, 'ANIM28RR11', 'Black Clover Magic Affinity Mastery Research Recipe 11', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR12', 'Black Clover Magic Affinity Mastery Research Recipe 12', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR13', 'Black Clover Magic Affinity Mastery Research Recipe 13', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR14', 'Black Clover Magic Affinity Mastery Research Recipe 14', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR15', 'Black Clover Magic Affinity Mastery Research Recipe 15', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR16', 'Black Clover Magic Affinity Mastery Research Recipe 16', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR17', 'Black Clover Magic Affinity Mastery Research Recipe 17', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR18', 'Black Clover Magic Affinity Mastery Research Recipe 18', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR19', 'Black Clover Magic Affinity Mastery Research Recipe 19', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR20', 'Black Clover Magic Affinity Mastery Research Recipe 20', 'Black Clover Magic Affinity Mastery II'),
    (28, 'ANIM28RR21', 'Black Clover Magic Affinity Mastery Research Recipe 21', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR22', 'Black Clover Magic Affinity Mastery Research Recipe 22', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR23', 'Black Clover Magic Affinity Mastery Research Recipe 23', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR24', 'Black Clover Magic Affinity Mastery Research Recipe 24', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR25', 'Black Clover Magic Affinity Mastery Research Recipe 25', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR26', 'Black Clover Magic Affinity Mastery Research Recipe 26', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR27', 'Black Clover Magic Affinity Mastery Research Recipe 27', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR28', 'Black Clover Magic Affinity Mastery Research Recipe 28', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR29', 'Black Clover Magic Affinity Mastery Research Recipe 29', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR30', 'Black Clover Magic Affinity Mastery Research Recipe 30', 'Black Clover Magic Affinity Mastery III'),
    (28, 'ANIM28RR31', 'Black Clover Magic Affinity Mastery Research Recipe 31', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR32', 'Black Clover Magic Affinity Mastery Research Recipe 32', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR33', 'Black Clover Magic Affinity Mastery Research Recipe 33', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR34', 'Black Clover Magic Affinity Mastery Research Recipe 34', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR35', 'Black Clover Magic Affinity Mastery Research Recipe 35', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR36', 'Black Clover Magic Affinity Mastery Research Recipe 36', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR37', 'Black Clover Magic Affinity Mastery Research Recipe 37', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR38', 'Black Clover Magic Affinity Mastery Research Recipe 38', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR39', 'Black Clover Magic Affinity Mastery Research Recipe 39', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR40', 'Black Clover Magic Affinity Mastery Research Recipe 40', 'Black Clover Magic Affinity Mastery IV'),
    (28, 'ANIM28RR41', 'Black Clover Magic Affinity Mastery Research Recipe 41', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR42', 'Black Clover Magic Affinity Mastery Research Recipe 42', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR43', 'Black Clover Magic Affinity Mastery Research Recipe 43', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR44', 'Black Clover Magic Affinity Mastery Research Recipe 44', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR45', 'Black Clover Magic Affinity Mastery Research Recipe 45', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR46', 'Black Clover Magic Affinity Mastery Research Recipe 46', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR47', 'Black Clover Magic Affinity Mastery Research Recipe 47', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR48', 'Black Clover Magic Affinity Mastery Research Recipe 48', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR49', 'Black Clover Magic Affinity Mastery Research Recipe 49', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR50', 'Black Clover Magic Affinity Mastery Research Recipe 50', 'Black Clover Magic Affinity Mastery V'),
    (28, 'ANIM28RR51', 'Black Clover Magic Affinity Mastery Research Recipe 51', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR52', 'Black Clover Magic Affinity Mastery Research Recipe 52', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR53', 'Black Clover Magic Affinity Mastery Research Recipe 53', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR54', 'Black Clover Magic Affinity Mastery Research Recipe 54', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR55', 'Black Clover Magic Affinity Mastery Research Recipe 55', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR56', 'Black Clover Magic Affinity Mastery Research Recipe 56', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR57', 'Black Clover Magic Affinity Mastery Research Recipe 57', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR58', 'Black Clover Magic Affinity Mastery Research Recipe 58', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR59', 'Black Clover Magic Affinity Mastery Research Recipe 59', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR60', 'Black Clover Magic Affinity Mastery Research Recipe 60', 'Black Clover Magic Affinity Mastery VI'),
    (28, 'ANIM28RR61', 'Black Clover Magic Affinity Mastery Research Recipe 61', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR62', 'Black Clover Magic Affinity Mastery Research Recipe 62', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR63', 'Black Clover Magic Affinity Mastery Research Recipe 63', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR64', 'Black Clover Magic Affinity Mastery Research Recipe 64', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR65', 'Black Clover Magic Affinity Mastery Research Recipe 65', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR66', 'Black Clover Magic Affinity Mastery Research Recipe 66', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR67', 'Black Clover Magic Affinity Mastery Research Recipe 67', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR68', 'Black Clover Magic Affinity Mastery Research Recipe 68', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR69', 'Black Clover Magic Affinity Mastery Research Recipe 69', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR70', 'Black Clover Magic Affinity Mastery Research Recipe 70', 'Black Clover Magic Affinity Mastery VII'),
    (28, 'ANIM28RR71', 'Black Clover Magic Affinity Mastery Research Recipe 71', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR72', 'Black Clover Magic Affinity Mastery Research Recipe 72', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR73', 'Black Clover Magic Affinity Mastery Research Recipe 73', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR74', 'Black Clover Magic Affinity Mastery Research Recipe 74', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR75', 'Black Clover Magic Affinity Mastery Research Recipe 75', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR76', 'Black Clover Magic Affinity Mastery Research Recipe 76', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR77', 'Black Clover Magic Affinity Mastery Research Recipe 77', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR78', 'Black Clover Magic Affinity Mastery Research Recipe 78', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR79', 'Black Clover Magic Affinity Mastery Research Recipe 79', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR80', 'Black Clover Magic Affinity Mastery Research Recipe 80', 'Black Clover Magic Affinity Mastery VIII'),
    (28, 'ANIM28RR81', 'Black Clover Magic Affinity Mastery Research Recipe 81', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR82', 'Black Clover Magic Affinity Mastery Research Recipe 82', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR83', 'Black Clover Magic Affinity Mastery Research Recipe 83', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR84', 'Black Clover Magic Affinity Mastery Research Recipe 84', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR85', 'Black Clover Magic Affinity Mastery Research Recipe 85', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR86', 'Black Clover Magic Affinity Mastery Research Recipe 86', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR87', 'Black Clover Magic Affinity Mastery Research Recipe 87', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR88', 'Black Clover Magic Affinity Mastery Research Recipe 88', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR89', 'Black Clover Magic Affinity Mastery Research Recipe 89', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR90', 'Black Clover Magic Affinity Mastery Research Recipe 90', 'Black Clover Magic Affinity Mastery IX'),
    (28, 'ANIM28RR91', 'Black Clover Magic Affinity Mastery Research Recipe 91', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR92', 'Black Clover Magic Affinity Mastery Research Recipe 92', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR93', 'Black Clover Magic Affinity Mastery Research Recipe 93', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR94', 'Black Clover Magic Affinity Mastery Research Recipe 94', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR95', 'Black Clover Magic Affinity Mastery Research Recipe 95', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR96', 'Black Clover Magic Affinity Mastery Research Recipe 96', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR97', 'Black Clover Magic Affinity Mastery Research Recipe 97', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR98', 'Black Clover Magic Affinity Mastery Research Recipe 98', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR99', 'Black Clover Magic Affinity Mastery Research Recipe 99', 'Black Clover Magic Affinity Mastery X'),
    (28, 'ANIM28RR100', 'Black Clover Magic Affinity Mastery Research Recipe 100', 'Black Clover Magic Affinity Mastery X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 28
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 28
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 28
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 29 of 36: recipes 2801-2900.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (29, 'ANIM29RR1', 'Black Clover Anti-Magic Awakening Research Recipe 1', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR2', 'Black Clover Anti-Magic Awakening Research Recipe 2', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR3', 'Black Clover Anti-Magic Awakening Research Recipe 3', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR4', 'Black Clover Anti-Magic Awakening Research Recipe 4', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR5', 'Black Clover Anti-Magic Awakening Research Recipe 5', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR6', 'Black Clover Anti-Magic Awakening Research Recipe 6', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR7', 'Black Clover Anti-Magic Awakening Research Recipe 7', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR8', 'Black Clover Anti-Magic Awakening Research Recipe 8', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR9', 'Black Clover Anti-Magic Awakening Research Recipe 9', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR10', 'Black Clover Anti-Magic Awakening Research Recipe 10', 'Black Clover Anti-Magic Awakening I'),
    (29, 'ANIM29RR11', 'Black Clover Anti-Magic Awakening Research Recipe 11', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR12', 'Black Clover Anti-Magic Awakening Research Recipe 12', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR13', 'Black Clover Anti-Magic Awakening Research Recipe 13', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR14', 'Black Clover Anti-Magic Awakening Research Recipe 14', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR15', 'Black Clover Anti-Magic Awakening Research Recipe 15', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR16', 'Black Clover Anti-Magic Awakening Research Recipe 16', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR17', 'Black Clover Anti-Magic Awakening Research Recipe 17', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR18', 'Black Clover Anti-Magic Awakening Research Recipe 18', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR19', 'Black Clover Anti-Magic Awakening Research Recipe 19', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR20', 'Black Clover Anti-Magic Awakening Research Recipe 20', 'Black Clover Anti-Magic Awakening II'),
    (29, 'ANIM29RR21', 'Black Clover Anti-Magic Awakening Research Recipe 21', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR22', 'Black Clover Anti-Magic Awakening Research Recipe 22', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR23', 'Black Clover Anti-Magic Awakening Research Recipe 23', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR24', 'Black Clover Anti-Magic Awakening Research Recipe 24', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR25', 'Black Clover Anti-Magic Awakening Research Recipe 25', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR26', 'Black Clover Anti-Magic Awakening Research Recipe 26', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR27', 'Black Clover Anti-Magic Awakening Research Recipe 27', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR28', 'Black Clover Anti-Magic Awakening Research Recipe 28', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR29', 'Black Clover Anti-Magic Awakening Research Recipe 29', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR30', 'Black Clover Anti-Magic Awakening Research Recipe 30', 'Black Clover Anti-Magic Awakening III'),
    (29, 'ANIM29RR31', 'Black Clover Anti-Magic Awakening Research Recipe 31', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR32', 'Black Clover Anti-Magic Awakening Research Recipe 32', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR33', 'Black Clover Anti-Magic Awakening Research Recipe 33', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR34', 'Black Clover Anti-Magic Awakening Research Recipe 34', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR35', 'Black Clover Anti-Magic Awakening Research Recipe 35', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR36', 'Black Clover Anti-Magic Awakening Research Recipe 36', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR37', 'Black Clover Anti-Magic Awakening Research Recipe 37', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR38', 'Black Clover Anti-Magic Awakening Research Recipe 38', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR39', 'Black Clover Anti-Magic Awakening Research Recipe 39', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR40', 'Black Clover Anti-Magic Awakening Research Recipe 40', 'Black Clover Anti-Magic Awakening IV'),
    (29, 'ANIM29RR41', 'Black Clover Anti-Magic Awakening Research Recipe 41', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR42', 'Black Clover Anti-Magic Awakening Research Recipe 42', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR43', 'Black Clover Anti-Magic Awakening Research Recipe 43', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR44', 'Black Clover Anti-Magic Awakening Research Recipe 44', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR45', 'Black Clover Anti-Magic Awakening Research Recipe 45', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR46', 'Black Clover Anti-Magic Awakening Research Recipe 46', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR47', 'Black Clover Anti-Magic Awakening Research Recipe 47', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR48', 'Black Clover Anti-Magic Awakening Research Recipe 48', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR49', 'Black Clover Anti-Magic Awakening Research Recipe 49', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR50', 'Black Clover Anti-Magic Awakening Research Recipe 50', 'Black Clover Anti-Magic Awakening V'),
    (29, 'ANIM29RR51', 'Black Clover Anti-Magic Awakening Research Recipe 51', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR52', 'Black Clover Anti-Magic Awakening Research Recipe 52', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR53', 'Black Clover Anti-Magic Awakening Research Recipe 53', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR54', 'Black Clover Anti-Magic Awakening Research Recipe 54', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR55', 'Black Clover Anti-Magic Awakening Research Recipe 55', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR56', 'Black Clover Anti-Magic Awakening Research Recipe 56', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR57', 'Black Clover Anti-Magic Awakening Research Recipe 57', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR58', 'Black Clover Anti-Magic Awakening Research Recipe 58', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR59', 'Black Clover Anti-Magic Awakening Research Recipe 59', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR60', 'Black Clover Anti-Magic Awakening Research Recipe 60', 'Black Clover Anti-Magic Awakening VI'),
    (29, 'ANIM29RR61', 'Black Clover Anti-Magic Awakening Research Recipe 61', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR62', 'Black Clover Anti-Magic Awakening Research Recipe 62', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR63', 'Black Clover Anti-Magic Awakening Research Recipe 63', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR64', 'Black Clover Anti-Magic Awakening Research Recipe 64', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR65', 'Black Clover Anti-Magic Awakening Research Recipe 65', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR66', 'Black Clover Anti-Magic Awakening Research Recipe 66', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR67', 'Black Clover Anti-Magic Awakening Research Recipe 67', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR68', 'Black Clover Anti-Magic Awakening Research Recipe 68', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR69', 'Black Clover Anti-Magic Awakening Research Recipe 69', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR70', 'Black Clover Anti-Magic Awakening Research Recipe 70', 'Black Clover Anti-Magic Awakening VII'),
    (29, 'ANIM29RR71', 'Black Clover Anti-Magic Awakening Research Recipe 71', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR72', 'Black Clover Anti-Magic Awakening Research Recipe 72', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR73', 'Black Clover Anti-Magic Awakening Research Recipe 73', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR74', 'Black Clover Anti-Magic Awakening Research Recipe 74', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR75', 'Black Clover Anti-Magic Awakening Research Recipe 75', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR76', 'Black Clover Anti-Magic Awakening Research Recipe 76', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR77', 'Black Clover Anti-Magic Awakening Research Recipe 77', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR78', 'Black Clover Anti-Magic Awakening Research Recipe 78', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR79', 'Black Clover Anti-Magic Awakening Research Recipe 79', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR80', 'Black Clover Anti-Magic Awakening Research Recipe 80', 'Black Clover Anti-Magic Awakening VIII'),
    (29, 'ANIM29RR81', 'Black Clover Anti-Magic Awakening Research Recipe 81', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR82', 'Black Clover Anti-Magic Awakening Research Recipe 82', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR83', 'Black Clover Anti-Magic Awakening Research Recipe 83', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR84', 'Black Clover Anti-Magic Awakening Research Recipe 84', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR85', 'Black Clover Anti-Magic Awakening Research Recipe 85', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR86', 'Black Clover Anti-Magic Awakening Research Recipe 86', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR87', 'Black Clover Anti-Magic Awakening Research Recipe 87', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR88', 'Black Clover Anti-Magic Awakening Research Recipe 88', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR89', 'Black Clover Anti-Magic Awakening Research Recipe 89', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR90', 'Black Clover Anti-Magic Awakening Research Recipe 90', 'Black Clover Anti-Magic Awakening IX'),
    (29, 'ANIM29RR91', 'Black Clover Anti-Magic Awakening Research Recipe 91', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR92', 'Black Clover Anti-Magic Awakening Research Recipe 92', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR93', 'Black Clover Anti-Magic Awakening Research Recipe 93', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR94', 'Black Clover Anti-Magic Awakening Research Recipe 94', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR95', 'Black Clover Anti-Magic Awakening Research Recipe 95', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR96', 'Black Clover Anti-Magic Awakening Research Recipe 96', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR97', 'Black Clover Anti-Magic Awakening Research Recipe 97', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR98', 'Black Clover Anti-Magic Awakening Research Recipe 98', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR99', 'Black Clover Anti-Magic Awakening Research Recipe 99', 'Black Clover Anti-Magic Awakening X'),
    (29, 'ANIM29RR100', 'Black Clover Anti-Magic Awakening Research Recipe 100', 'Black Clover Anti-Magic Awakening X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 29
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 29
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 29
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 30 of 36: recipes 2901-3000.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (30, 'ANIM30RR1', 'Hunter x Hunter Nen Awakening Research Recipe 1', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR2', 'Hunter x Hunter Nen Awakening Research Recipe 2', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR3', 'Hunter x Hunter Nen Awakening Research Recipe 3', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR4', 'Hunter x Hunter Nen Awakening Research Recipe 4', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR5', 'Hunter x Hunter Nen Awakening Research Recipe 5', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR6', 'Hunter x Hunter Nen Awakening Research Recipe 6', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR7', 'Hunter x Hunter Nen Awakening Research Recipe 7', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR8', 'Hunter x Hunter Nen Awakening Research Recipe 8', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR9', 'Hunter x Hunter Nen Awakening Research Recipe 9', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR10', 'Hunter x Hunter Nen Awakening Research Recipe 10', 'Hunter x Hunter Nen Awakening I'),
    (30, 'ANIM30RR11', 'Hunter x Hunter Nen Awakening Research Recipe 11', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR12', 'Hunter x Hunter Nen Awakening Research Recipe 12', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR13', 'Hunter x Hunter Nen Awakening Research Recipe 13', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR14', 'Hunter x Hunter Nen Awakening Research Recipe 14', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR15', 'Hunter x Hunter Nen Awakening Research Recipe 15', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR16', 'Hunter x Hunter Nen Awakening Research Recipe 16', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR17', 'Hunter x Hunter Nen Awakening Research Recipe 17', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR18', 'Hunter x Hunter Nen Awakening Research Recipe 18', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR19', 'Hunter x Hunter Nen Awakening Research Recipe 19', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR20', 'Hunter x Hunter Nen Awakening Research Recipe 20', 'Hunter x Hunter Nen Awakening II'),
    (30, 'ANIM30RR21', 'Hunter x Hunter Nen Awakening Research Recipe 21', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR22', 'Hunter x Hunter Nen Awakening Research Recipe 22', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR23', 'Hunter x Hunter Nen Awakening Research Recipe 23', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR24', 'Hunter x Hunter Nen Awakening Research Recipe 24', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR25', 'Hunter x Hunter Nen Awakening Research Recipe 25', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR26', 'Hunter x Hunter Nen Awakening Research Recipe 26', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR27', 'Hunter x Hunter Nen Awakening Research Recipe 27', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR28', 'Hunter x Hunter Nen Awakening Research Recipe 28', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR29', 'Hunter x Hunter Nen Awakening Research Recipe 29', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR30', 'Hunter x Hunter Nen Awakening Research Recipe 30', 'Hunter x Hunter Nen Awakening III'),
    (30, 'ANIM30RR31', 'Hunter x Hunter Nen Awakening Research Recipe 31', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR32', 'Hunter x Hunter Nen Awakening Research Recipe 32', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR33', 'Hunter x Hunter Nen Awakening Research Recipe 33', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR34', 'Hunter x Hunter Nen Awakening Research Recipe 34', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR35', 'Hunter x Hunter Nen Awakening Research Recipe 35', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR36', 'Hunter x Hunter Nen Awakening Research Recipe 36', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR37', 'Hunter x Hunter Nen Awakening Research Recipe 37', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR38', 'Hunter x Hunter Nen Awakening Research Recipe 38', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR39', 'Hunter x Hunter Nen Awakening Research Recipe 39', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR40', 'Hunter x Hunter Nen Awakening Research Recipe 40', 'Hunter x Hunter Nen Awakening IV'),
    (30, 'ANIM30RR41', 'Hunter x Hunter Nen Awakening Research Recipe 41', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR42', 'Hunter x Hunter Nen Awakening Research Recipe 42', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR43', 'Hunter x Hunter Nen Awakening Research Recipe 43', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR44', 'Hunter x Hunter Nen Awakening Research Recipe 44', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR45', 'Hunter x Hunter Nen Awakening Research Recipe 45', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR46', 'Hunter x Hunter Nen Awakening Research Recipe 46', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR47', 'Hunter x Hunter Nen Awakening Research Recipe 47', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR48', 'Hunter x Hunter Nen Awakening Research Recipe 48', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR49', 'Hunter x Hunter Nen Awakening Research Recipe 49', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR50', 'Hunter x Hunter Nen Awakening Research Recipe 50', 'Hunter x Hunter Nen Awakening V'),
    (30, 'ANIM30RR51', 'Hunter x Hunter Nen Awakening Research Recipe 51', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR52', 'Hunter x Hunter Nen Awakening Research Recipe 52', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR53', 'Hunter x Hunter Nen Awakening Research Recipe 53', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR54', 'Hunter x Hunter Nen Awakening Research Recipe 54', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR55', 'Hunter x Hunter Nen Awakening Research Recipe 55', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR56', 'Hunter x Hunter Nen Awakening Research Recipe 56', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR57', 'Hunter x Hunter Nen Awakening Research Recipe 57', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR58', 'Hunter x Hunter Nen Awakening Research Recipe 58', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR59', 'Hunter x Hunter Nen Awakening Research Recipe 59', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR60', 'Hunter x Hunter Nen Awakening Research Recipe 60', 'Hunter x Hunter Nen Awakening VI'),
    (30, 'ANIM30RR61', 'Hunter x Hunter Nen Awakening Research Recipe 61', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR62', 'Hunter x Hunter Nen Awakening Research Recipe 62', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR63', 'Hunter x Hunter Nen Awakening Research Recipe 63', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR64', 'Hunter x Hunter Nen Awakening Research Recipe 64', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR65', 'Hunter x Hunter Nen Awakening Research Recipe 65', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR66', 'Hunter x Hunter Nen Awakening Research Recipe 66', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR67', 'Hunter x Hunter Nen Awakening Research Recipe 67', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR68', 'Hunter x Hunter Nen Awakening Research Recipe 68', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR69', 'Hunter x Hunter Nen Awakening Research Recipe 69', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR70', 'Hunter x Hunter Nen Awakening Research Recipe 70', 'Hunter x Hunter Nen Awakening VII'),
    (30, 'ANIM30RR71', 'Hunter x Hunter Nen Awakening Research Recipe 71', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR72', 'Hunter x Hunter Nen Awakening Research Recipe 72', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR73', 'Hunter x Hunter Nen Awakening Research Recipe 73', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR74', 'Hunter x Hunter Nen Awakening Research Recipe 74', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR75', 'Hunter x Hunter Nen Awakening Research Recipe 75', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR76', 'Hunter x Hunter Nen Awakening Research Recipe 76', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR77', 'Hunter x Hunter Nen Awakening Research Recipe 77', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR78', 'Hunter x Hunter Nen Awakening Research Recipe 78', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR79', 'Hunter x Hunter Nen Awakening Research Recipe 79', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR80', 'Hunter x Hunter Nen Awakening Research Recipe 80', 'Hunter x Hunter Nen Awakening VIII'),
    (30, 'ANIM30RR81', 'Hunter x Hunter Nen Awakening Research Recipe 81', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR82', 'Hunter x Hunter Nen Awakening Research Recipe 82', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR83', 'Hunter x Hunter Nen Awakening Research Recipe 83', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR84', 'Hunter x Hunter Nen Awakening Research Recipe 84', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR85', 'Hunter x Hunter Nen Awakening Research Recipe 85', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR86', 'Hunter x Hunter Nen Awakening Research Recipe 86', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR87', 'Hunter x Hunter Nen Awakening Research Recipe 87', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR88', 'Hunter x Hunter Nen Awakening Research Recipe 88', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR89', 'Hunter x Hunter Nen Awakening Research Recipe 89', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR90', 'Hunter x Hunter Nen Awakening Research Recipe 90', 'Hunter x Hunter Nen Awakening IX'),
    (30, 'ANIM30RR91', 'Hunter x Hunter Nen Awakening Research Recipe 91', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR92', 'Hunter x Hunter Nen Awakening Research Recipe 92', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR93', 'Hunter x Hunter Nen Awakening Research Recipe 93', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR94', 'Hunter x Hunter Nen Awakening Research Recipe 94', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR95', 'Hunter x Hunter Nen Awakening Research Recipe 95', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR96', 'Hunter x Hunter Nen Awakening Research Recipe 96', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR97', 'Hunter x Hunter Nen Awakening Research Recipe 97', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR98', 'Hunter x Hunter Nen Awakening Research Recipe 98', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR99', 'Hunter x Hunter Nen Awakening Research Recipe 99', 'Hunter x Hunter Nen Awakening X'),
    (30, 'ANIM30RR100', 'Hunter x Hunter Nen Awakening Research Recipe 100', 'Hunter x Hunter Nen Awakening X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 30
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 30
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 30
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 31 of 36: recipes 3001-3100.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (31, 'ANIM31RR1', 'Hunter x Hunter Enhancement Mastery Research Recipe 1', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR2', 'Hunter x Hunter Enhancement Mastery Research Recipe 2', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR3', 'Hunter x Hunter Enhancement Mastery Research Recipe 3', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR4', 'Hunter x Hunter Enhancement Mastery Research Recipe 4', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR5', 'Hunter x Hunter Enhancement Mastery Research Recipe 5', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR6', 'Hunter x Hunter Enhancement Mastery Research Recipe 6', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR7', 'Hunter x Hunter Enhancement Mastery Research Recipe 7', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR8', 'Hunter x Hunter Enhancement Mastery Research Recipe 8', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR9', 'Hunter x Hunter Enhancement Mastery Research Recipe 9', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR10', 'Hunter x Hunter Enhancement Mastery Research Recipe 10', 'Hunter x Hunter Enhancement Mastery I'),
    (31, 'ANIM31RR11', 'Hunter x Hunter Enhancement Mastery Research Recipe 11', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR12', 'Hunter x Hunter Enhancement Mastery Research Recipe 12', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR13', 'Hunter x Hunter Enhancement Mastery Research Recipe 13', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR14', 'Hunter x Hunter Enhancement Mastery Research Recipe 14', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR15', 'Hunter x Hunter Enhancement Mastery Research Recipe 15', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR16', 'Hunter x Hunter Enhancement Mastery Research Recipe 16', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR17', 'Hunter x Hunter Enhancement Mastery Research Recipe 17', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR18', 'Hunter x Hunter Enhancement Mastery Research Recipe 18', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR19', 'Hunter x Hunter Enhancement Mastery Research Recipe 19', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR20', 'Hunter x Hunter Enhancement Mastery Research Recipe 20', 'Hunter x Hunter Enhancement Mastery II'),
    (31, 'ANIM31RR21', 'Hunter x Hunter Enhancement Mastery Research Recipe 21', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR22', 'Hunter x Hunter Enhancement Mastery Research Recipe 22', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR23', 'Hunter x Hunter Enhancement Mastery Research Recipe 23', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR24', 'Hunter x Hunter Enhancement Mastery Research Recipe 24', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR25', 'Hunter x Hunter Enhancement Mastery Research Recipe 25', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR26', 'Hunter x Hunter Enhancement Mastery Research Recipe 26', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR27', 'Hunter x Hunter Enhancement Mastery Research Recipe 27', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR28', 'Hunter x Hunter Enhancement Mastery Research Recipe 28', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR29', 'Hunter x Hunter Enhancement Mastery Research Recipe 29', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR30', 'Hunter x Hunter Enhancement Mastery Research Recipe 30', 'Hunter x Hunter Enhancement Mastery III'),
    (31, 'ANIM31RR31', 'Hunter x Hunter Enhancement Mastery Research Recipe 31', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR32', 'Hunter x Hunter Enhancement Mastery Research Recipe 32', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR33', 'Hunter x Hunter Enhancement Mastery Research Recipe 33', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR34', 'Hunter x Hunter Enhancement Mastery Research Recipe 34', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR35', 'Hunter x Hunter Enhancement Mastery Research Recipe 35', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR36', 'Hunter x Hunter Enhancement Mastery Research Recipe 36', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR37', 'Hunter x Hunter Enhancement Mastery Research Recipe 37', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR38', 'Hunter x Hunter Enhancement Mastery Research Recipe 38', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR39', 'Hunter x Hunter Enhancement Mastery Research Recipe 39', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR40', 'Hunter x Hunter Enhancement Mastery Research Recipe 40', 'Hunter x Hunter Enhancement Mastery IV'),
    (31, 'ANIM31RR41', 'Hunter x Hunter Enhancement Mastery Research Recipe 41', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR42', 'Hunter x Hunter Enhancement Mastery Research Recipe 42', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR43', 'Hunter x Hunter Enhancement Mastery Research Recipe 43', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR44', 'Hunter x Hunter Enhancement Mastery Research Recipe 44', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR45', 'Hunter x Hunter Enhancement Mastery Research Recipe 45', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR46', 'Hunter x Hunter Enhancement Mastery Research Recipe 46', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR47', 'Hunter x Hunter Enhancement Mastery Research Recipe 47', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR48', 'Hunter x Hunter Enhancement Mastery Research Recipe 48', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR49', 'Hunter x Hunter Enhancement Mastery Research Recipe 49', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR50', 'Hunter x Hunter Enhancement Mastery Research Recipe 50', 'Hunter x Hunter Enhancement Mastery V'),
    (31, 'ANIM31RR51', 'Hunter x Hunter Enhancement Mastery Research Recipe 51', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR52', 'Hunter x Hunter Enhancement Mastery Research Recipe 52', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR53', 'Hunter x Hunter Enhancement Mastery Research Recipe 53', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR54', 'Hunter x Hunter Enhancement Mastery Research Recipe 54', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR55', 'Hunter x Hunter Enhancement Mastery Research Recipe 55', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR56', 'Hunter x Hunter Enhancement Mastery Research Recipe 56', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR57', 'Hunter x Hunter Enhancement Mastery Research Recipe 57', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR58', 'Hunter x Hunter Enhancement Mastery Research Recipe 58', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR59', 'Hunter x Hunter Enhancement Mastery Research Recipe 59', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR60', 'Hunter x Hunter Enhancement Mastery Research Recipe 60', 'Hunter x Hunter Enhancement Mastery VI'),
    (31, 'ANIM31RR61', 'Hunter x Hunter Enhancement Mastery Research Recipe 61', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR62', 'Hunter x Hunter Enhancement Mastery Research Recipe 62', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR63', 'Hunter x Hunter Enhancement Mastery Research Recipe 63', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR64', 'Hunter x Hunter Enhancement Mastery Research Recipe 64', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR65', 'Hunter x Hunter Enhancement Mastery Research Recipe 65', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR66', 'Hunter x Hunter Enhancement Mastery Research Recipe 66', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR67', 'Hunter x Hunter Enhancement Mastery Research Recipe 67', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR68', 'Hunter x Hunter Enhancement Mastery Research Recipe 68', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR69', 'Hunter x Hunter Enhancement Mastery Research Recipe 69', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR70', 'Hunter x Hunter Enhancement Mastery Research Recipe 70', 'Hunter x Hunter Enhancement Mastery VII'),
    (31, 'ANIM31RR71', 'Hunter x Hunter Enhancement Mastery Research Recipe 71', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR72', 'Hunter x Hunter Enhancement Mastery Research Recipe 72', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR73', 'Hunter x Hunter Enhancement Mastery Research Recipe 73', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR74', 'Hunter x Hunter Enhancement Mastery Research Recipe 74', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR75', 'Hunter x Hunter Enhancement Mastery Research Recipe 75', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR76', 'Hunter x Hunter Enhancement Mastery Research Recipe 76', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR77', 'Hunter x Hunter Enhancement Mastery Research Recipe 77', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR78', 'Hunter x Hunter Enhancement Mastery Research Recipe 78', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR79', 'Hunter x Hunter Enhancement Mastery Research Recipe 79', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR80', 'Hunter x Hunter Enhancement Mastery Research Recipe 80', 'Hunter x Hunter Enhancement Mastery VIII'),
    (31, 'ANIM31RR81', 'Hunter x Hunter Enhancement Mastery Research Recipe 81', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR82', 'Hunter x Hunter Enhancement Mastery Research Recipe 82', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR83', 'Hunter x Hunter Enhancement Mastery Research Recipe 83', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR84', 'Hunter x Hunter Enhancement Mastery Research Recipe 84', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR85', 'Hunter x Hunter Enhancement Mastery Research Recipe 85', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR86', 'Hunter x Hunter Enhancement Mastery Research Recipe 86', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR87', 'Hunter x Hunter Enhancement Mastery Research Recipe 87', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR88', 'Hunter x Hunter Enhancement Mastery Research Recipe 88', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR89', 'Hunter x Hunter Enhancement Mastery Research Recipe 89', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR90', 'Hunter x Hunter Enhancement Mastery Research Recipe 90', 'Hunter x Hunter Enhancement Mastery IX'),
    (31, 'ANIM31RR91', 'Hunter x Hunter Enhancement Mastery Research Recipe 91', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR92', 'Hunter x Hunter Enhancement Mastery Research Recipe 92', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR93', 'Hunter x Hunter Enhancement Mastery Research Recipe 93', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR94', 'Hunter x Hunter Enhancement Mastery Research Recipe 94', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR95', 'Hunter x Hunter Enhancement Mastery Research Recipe 95', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR96', 'Hunter x Hunter Enhancement Mastery Research Recipe 96', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR97', 'Hunter x Hunter Enhancement Mastery Research Recipe 97', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR98', 'Hunter x Hunter Enhancement Mastery Research Recipe 98', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR99', 'Hunter x Hunter Enhancement Mastery Research Recipe 99', 'Hunter x Hunter Enhancement Mastery X'),
    (31, 'ANIM31RR100', 'Hunter x Hunter Enhancement Mastery Research Recipe 100', 'Hunter x Hunter Enhancement Mastery X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 31
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 31
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 31
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 32 of 36: recipes 3101-3200.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (32, 'ANIM32RR1', 'Hunter x Hunter Specialization Awakening Research Recipe 1', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR2', 'Hunter x Hunter Specialization Awakening Research Recipe 2', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR3', 'Hunter x Hunter Specialization Awakening Research Recipe 3', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR4', 'Hunter x Hunter Specialization Awakening Research Recipe 4', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR5', 'Hunter x Hunter Specialization Awakening Research Recipe 5', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR6', 'Hunter x Hunter Specialization Awakening Research Recipe 6', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR7', 'Hunter x Hunter Specialization Awakening Research Recipe 7', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR8', 'Hunter x Hunter Specialization Awakening Research Recipe 8', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR9', 'Hunter x Hunter Specialization Awakening Research Recipe 9', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR10', 'Hunter x Hunter Specialization Awakening Research Recipe 10', 'Hunter x Hunter Specialization Awakening I'),
    (32, 'ANIM32RR11', 'Hunter x Hunter Specialization Awakening Research Recipe 11', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR12', 'Hunter x Hunter Specialization Awakening Research Recipe 12', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR13', 'Hunter x Hunter Specialization Awakening Research Recipe 13', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR14', 'Hunter x Hunter Specialization Awakening Research Recipe 14', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR15', 'Hunter x Hunter Specialization Awakening Research Recipe 15', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR16', 'Hunter x Hunter Specialization Awakening Research Recipe 16', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR17', 'Hunter x Hunter Specialization Awakening Research Recipe 17', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR18', 'Hunter x Hunter Specialization Awakening Research Recipe 18', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR19', 'Hunter x Hunter Specialization Awakening Research Recipe 19', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR20', 'Hunter x Hunter Specialization Awakening Research Recipe 20', 'Hunter x Hunter Specialization Awakening II'),
    (32, 'ANIM32RR21', 'Hunter x Hunter Specialization Awakening Research Recipe 21', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR22', 'Hunter x Hunter Specialization Awakening Research Recipe 22', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR23', 'Hunter x Hunter Specialization Awakening Research Recipe 23', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR24', 'Hunter x Hunter Specialization Awakening Research Recipe 24', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR25', 'Hunter x Hunter Specialization Awakening Research Recipe 25', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR26', 'Hunter x Hunter Specialization Awakening Research Recipe 26', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR27', 'Hunter x Hunter Specialization Awakening Research Recipe 27', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR28', 'Hunter x Hunter Specialization Awakening Research Recipe 28', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR29', 'Hunter x Hunter Specialization Awakening Research Recipe 29', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR30', 'Hunter x Hunter Specialization Awakening Research Recipe 30', 'Hunter x Hunter Specialization Awakening III'),
    (32, 'ANIM32RR31', 'Hunter x Hunter Specialization Awakening Research Recipe 31', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR32', 'Hunter x Hunter Specialization Awakening Research Recipe 32', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR33', 'Hunter x Hunter Specialization Awakening Research Recipe 33', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR34', 'Hunter x Hunter Specialization Awakening Research Recipe 34', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR35', 'Hunter x Hunter Specialization Awakening Research Recipe 35', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR36', 'Hunter x Hunter Specialization Awakening Research Recipe 36', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR37', 'Hunter x Hunter Specialization Awakening Research Recipe 37', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR38', 'Hunter x Hunter Specialization Awakening Research Recipe 38', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR39', 'Hunter x Hunter Specialization Awakening Research Recipe 39', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR40', 'Hunter x Hunter Specialization Awakening Research Recipe 40', 'Hunter x Hunter Specialization Awakening IV'),
    (32, 'ANIM32RR41', 'Hunter x Hunter Specialization Awakening Research Recipe 41', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR42', 'Hunter x Hunter Specialization Awakening Research Recipe 42', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR43', 'Hunter x Hunter Specialization Awakening Research Recipe 43', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR44', 'Hunter x Hunter Specialization Awakening Research Recipe 44', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR45', 'Hunter x Hunter Specialization Awakening Research Recipe 45', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR46', 'Hunter x Hunter Specialization Awakening Research Recipe 46', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR47', 'Hunter x Hunter Specialization Awakening Research Recipe 47', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR48', 'Hunter x Hunter Specialization Awakening Research Recipe 48', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR49', 'Hunter x Hunter Specialization Awakening Research Recipe 49', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR50', 'Hunter x Hunter Specialization Awakening Research Recipe 50', 'Hunter x Hunter Specialization Awakening V'),
    (32, 'ANIM32RR51', 'Hunter x Hunter Specialization Awakening Research Recipe 51', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR52', 'Hunter x Hunter Specialization Awakening Research Recipe 52', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR53', 'Hunter x Hunter Specialization Awakening Research Recipe 53', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR54', 'Hunter x Hunter Specialization Awakening Research Recipe 54', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR55', 'Hunter x Hunter Specialization Awakening Research Recipe 55', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR56', 'Hunter x Hunter Specialization Awakening Research Recipe 56', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR57', 'Hunter x Hunter Specialization Awakening Research Recipe 57', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR58', 'Hunter x Hunter Specialization Awakening Research Recipe 58', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR59', 'Hunter x Hunter Specialization Awakening Research Recipe 59', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR60', 'Hunter x Hunter Specialization Awakening Research Recipe 60', 'Hunter x Hunter Specialization Awakening VI'),
    (32, 'ANIM32RR61', 'Hunter x Hunter Specialization Awakening Research Recipe 61', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR62', 'Hunter x Hunter Specialization Awakening Research Recipe 62', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR63', 'Hunter x Hunter Specialization Awakening Research Recipe 63', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR64', 'Hunter x Hunter Specialization Awakening Research Recipe 64', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR65', 'Hunter x Hunter Specialization Awakening Research Recipe 65', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR66', 'Hunter x Hunter Specialization Awakening Research Recipe 66', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR67', 'Hunter x Hunter Specialization Awakening Research Recipe 67', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR68', 'Hunter x Hunter Specialization Awakening Research Recipe 68', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR69', 'Hunter x Hunter Specialization Awakening Research Recipe 69', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR70', 'Hunter x Hunter Specialization Awakening Research Recipe 70', 'Hunter x Hunter Specialization Awakening VII'),
    (32, 'ANIM32RR71', 'Hunter x Hunter Specialization Awakening Research Recipe 71', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR72', 'Hunter x Hunter Specialization Awakening Research Recipe 72', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR73', 'Hunter x Hunter Specialization Awakening Research Recipe 73', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR74', 'Hunter x Hunter Specialization Awakening Research Recipe 74', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR75', 'Hunter x Hunter Specialization Awakening Research Recipe 75', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR76', 'Hunter x Hunter Specialization Awakening Research Recipe 76', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR77', 'Hunter x Hunter Specialization Awakening Research Recipe 77', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR78', 'Hunter x Hunter Specialization Awakening Research Recipe 78', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR79', 'Hunter x Hunter Specialization Awakening Research Recipe 79', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR80', 'Hunter x Hunter Specialization Awakening Research Recipe 80', 'Hunter x Hunter Specialization Awakening VIII'),
    (32, 'ANIM32RR81', 'Hunter x Hunter Specialization Awakening Research Recipe 81', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR82', 'Hunter x Hunter Specialization Awakening Research Recipe 82', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR83', 'Hunter x Hunter Specialization Awakening Research Recipe 83', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR84', 'Hunter x Hunter Specialization Awakening Research Recipe 84', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR85', 'Hunter x Hunter Specialization Awakening Research Recipe 85', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR86', 'Hunter x Hunter Specialization Awakening Research Recipe 86', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR87', 'Hunter x Hunter Specialization Awakening Research Recipe 87', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR88', 'Hunter x Hunter Specialization Awakening Research Recipe 88', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR89', 'Hunter x Hunter Specialization Awakening Research Recipe 89', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR90', 'Hunter x Hunter Specialization Awakening Research Recipe 90', 'Hunter x Hunter Specialization Awakening IX'),
    (32, 'ANIM32RR91', 'Hunter x Hunter Specialization Awakening Research Recipe 91', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR92', 'Hunter x Hunter Specialization Awakening Research Recipe 92', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR93', 'Hunter x Hunter Specialization Awakening Research Recipe 93', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR94', 'Hunter x Hunter Specialization Awakening Research Recipe 94', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR95', 'Hunter x Hunter Specialization Awakening Research Recipe 95', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR96', 'Hunter x Hunter Specialization Awakening Research Recipe 96', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR97', 'Hunter x Hunter Specialization Awakening Research Recipe 97', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR98', 'Hunter x Hunter Specialization Awakening Research Recipe 98', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR99', 'Hunter x Hunter Specialization Awakening Research Recipe 99', 'Hunter x Hunter Specialization Awakening X'),
    (32, 'ANIM32RR100', 'Hunter x Hunter Specialization Awakening Research Recipe 100', 'Hunter x Hunter Specialization Awakening X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 32
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 32
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 32
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 33 of 36: recipes 3201-3300.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (33, 'ANIM33RR1', 'One Punch Man Physical Strength Research Recipe 1', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR2', 'One Punch Man Physical Strength Research Recipe 2', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR3', 'One Punch Man Physical Strength Research Recipe 3', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR4', 'One Punch Man Physical Strength Research Recipe 4', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR5', 'One Punch Man Physical Strength Research Recipe 5', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR6', 'One Punch Man Physical Strength Research Recipe 6', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR7', 'One Punch Man Physical Strength Research Recipe 7', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR8', 'One Punch Man Physical Strength Research Recipe 8', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR9', 'One Punch Man Physical Strength Research Recipe 9', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR10', 'One Punch Man Physical Strength Research Recipe 10', 'One Punch Man Physical Strength I'),
    (33, 'ANIM33RR11', 'One Punch Man Physical Strength Research Recipe 11', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR12', 'One Punch Man Physical Strength Research Recipe 12', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR13', 'One Punch Man Physical Strength Research Recipe 13', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR14', 'One Punch Man Physical Strength Research Recipe 14', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR15', 'One Punch Man Physical Strength Research Recipe 15', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR16', 'One Punch Man Physical Strength Research Recipe 16', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR17', 'One Punch Man Physical Strength Research Recipe 17', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR18', 'One Punch Man Physical Strength Research Recipe 18', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR19', 'One Punch Man Physical Strength Research Recipe 19', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR20', 'One Punch Man Physical Strength Research Recipe 20', 'One Punch Man Physical Strength II'),
    (33, 'ANIM33RR21', 'One Punch Man Physical Strength Research Recipe 21', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR22', 'One Punch Man Physical Strength Research Recipe 22', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR23', 'One Punch Man Physical Strength Research Recipe 23', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR24', 'One Punch Man Physical Strength Research Recipe 24', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR25', 'One Punch Man Physical Strength Research Recipe 25', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR26', 'One Punch Man Physical Strength Research Recipe 26', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR27', 'One Punch Man Physical Strength Research Recipe 27', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR28', 'One Punch Man Physical Strength Research Recipe 28', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR29', 'One Punch Man Physical Strength Research Recipe 29', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR30', 'One Punch Man Physical Strength Research Recipe 30', 'One Punch Man Physical Strength III'),
    (33, 'ANIM33RR31', 'One Punch Man Physical Strength Research Recipe 31', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR32', 'One Punch Man Physical Strength Research Recipe 32', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR33', 'One Punch Man Physical Strength Research Recipe 33', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR34', 'One Punch Man Physical Strength Research Recipe 34', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR35', 'One Punch Man Physical Strength Research Recipe 35', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR36', 'One Punch Man Physical Strength Research Recipe 36', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR37', 'One Punch Man Physical Strength Research Recipe 37', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR38', 'One Punch Man Physical Strength Research Recipe 38', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR39', 'One Punch Man Physical Strength Research Recipe 39', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR40', 'One Punch Man Physical Strength Research Recipe 40', 'One Punch Man Physical Strength IV'),
    (33, 'ANIM33RR41', 'One Punch Man Physical Strength Research Recipe 41', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR42', 'One Punch Man Physical Strength Research Recipe 42', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR43', 'One Punch Man Physical Strength Research Recipe 43', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR44', 'One Punch Man Physical Strength Research Recipe 44', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR45', 'One Punch Man Physical Strength Research Recipe 45', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR46', 'One Punch Man Physical Strength Research Recipe 46', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR47', 'One Punch Man Physical Strength Research Recipe 47', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR48', 'One Punch Man Physical Strength Research Recipe 48', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR49', 'One Punch Man Physical Strength Research Recipe 49', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR50', 'One Punch Man Physical Strength Research Recipe 50', 'One Punch Man Physical Strength V'),
    (33, 'ANIM33RR51', 'One Punch Man Physical Strength Research Recipe 51', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR52', 'One Punch Man Physical Strength Research Recipe 52', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR53', 'One Punch Man Physical Strength Research Recipe 53', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR54', 'One Punch Man Physical Strength Research Recipe 54', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR55', 'One Punch Man Physical Strength Research Recipe 55', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR56', 'One Punch Man Physical Strength Research Recipe 56', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR57', 'One Punch Man Physical Strength Research Recipe 57', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR58', 'One Punch Man Physical Strength Research Recipe 58', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR59', 'One Punch Man Physical Strength Research Recipe 59', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR60', 'One Punch Man Physical Strength Research Recipe 60', 'One Punch Man Physical Strength VI'),
    (33, 'ANIM33RR61', 'One Punch Man Physical Strength Research Recipe 61', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR62', 'One Punch Man Physical Strength Research Recipe 62', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR63', 'One Punch Man Physical Strength Research Recipe 63', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR64', 'One Punch Man Physical Strength Research Recipe 64', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR65', 'One Punch Man Physical Strength Research Recipe 65', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR66', 'One Punch Man Physical Strength Research Recipe 66', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR67', 'One Punch Man Physical Strength Research Recipe 67', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR68', 'One Punch Man Physical Strength Research Recipe 68', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR69', 'One Punch Man Physical Strength Research Recipe 69', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR70', 'One Punch Man Physical Strength Research Recipe 70', 'One Punch Man Physical Strength VII'),
    (33, 'ANIM33RR71', 'One Punch Man Physical Strength Research Recipe 71', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR72', 'One Punch Man Physical Strength Research Recipe 72', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR73', 'One Punch Man Physical Strength Research Recipe 73', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR74', 'One Punch Man Physical Strength Research Recipe 74', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR75', 'One Punch Man Physical Strength Research Recipe 75', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR76', 'One Punch Man Physical Strength Research Recipe 76', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR77', 'One Punch Man Physical Strength Research Recipe 77', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR78', 'One Punch Man Physical Strength Research Recipe 78', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR79', 'One Punch Man Physical Strength Research Recipe 79', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR80', 'One Punch Man Physical Strength Research Recipe 80', 'One Punch Man Physical Strength VIII'),
    (33, 'ANIM33RR81', 'One Punch Man Physical Strength Research Recipe 81', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR82', 'One Punch Man Physical Strength Research Recipe 82', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR83', 'One Punch Man Physical Strength Research Recipe 83', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR84', 'One Punch Man Physical Strength Research Recipe 84', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR85', 'One Punch Man Physical Strength Research Recipe 85', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR86', 'One Punch Man Physical Strength Research Recipe 86', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR87', 'One Punch Man Physical Strength Research Recipe 87', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR88', 'One Punch Man Physical Strength Research Recipe 88', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR89', 'One Punch Man Physical Strength Research Recipe 89', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR90', 'One Punch Man Physical Strength Research Recipe 90', 'One Punch Man Physical Strength IX'),
    (33, 'ANIM33RR91', 'One Punch Man Physical Strength Research Recipe 91', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR92', 'One Punch Man Physical Strength Research Recipe 92', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR93', 'One Punch Man Physical Strength Research Recipe 93', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR94', 'One Punch Man Physical Strength Research Recipe 94', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR95', 'One Punch Man Physical Strength Research Recipe 95', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR96', 'One Punch Man Physical Strength Research Recipe 96', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR97', 'One Punch Man Physical Strength Research Recipe 97', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR98', 'One Punch Man Physical Strength Research Recipe 98', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR99', 'One Punch Man Physical Strength Research Recipe 99', 'One Punch Man Physical Strength X'),
    (33, 'ANIM33RR100', 'One Punch Man Physical Strength Research Recipe 100', 'One Punch Man Physical Strength X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 33
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 33
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 33
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 34 of 36: recipes 3301-3400.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (34, 'ANIM34RR1', 'One Punch Man Speed Research Recipe 1', 'One Punch Man Speed I'),
    (34, 'ANIM34RR2', 'One Punch Man Speed Research Recipe 2', 'One Punch Man Speed I'),
    (34, 'ANIM34RR3', 'One Punch Man Speed Research Recipe 3', 'One Punch Man Speed I'),
    (34, 'ANIM34RR4', 'One Punch Man Speed Research Recipe 4', 'One Punch Man Speed I'),
    (34, 'ANIM34RR5', 'One Punch Man Speed Research Recipe 5', 'One Punch Man Speed I'),
    (34, 'ANIM34RR6', 'One Punch Man Speed Research Recipe 6', 'One Punch Man Speed I'),
    (34, 'ANIM34RR7', 'One Punch Man Speed Research Recipe 7', 'One Punch Man Speed I'),
    (34, 'ANIM34RR8', 'One Punch Man Speed Research Recipe 8', 'One Punch Man Speed I'),
    (34, 'ANIM34RR9', 'One Punch Man Speed Research Recipe 9', 'One Punch Man Speed I'),
    (34, 'ANIM34RR10', 'One Punch Man Speed Research Recipe 10', 'One Punch Man Speed I'),
    (34, 'ANIM34RR11', 'One Punch Man Speed Research Recipe 11', 'One Punch Man Speed II'),
    (34, 'ANIM34RR12', 'One Punch Man Speed Research Recipe 12', 'One Punch Man Speed II'),
    (34, 'ANIM34RR13', 'One Punch Man Speed Research Recipe 13', 'One Punch Man Speed II'),
    (34, 'ANIM34RR14', 'One Punch Man Speed Research Recipe 14', 'One Punch Man Speed II'),
    (34, 'ANIM34RR15', 'One Punch Man Speed Research Recipe 15', 'One Punch Man Speed II'),
    (34, 'ANIM34RR16', 'One Punch Man Speed Research Recipe 16', 'One Punch Man Speed II'),
    (34, 'ANIM34RR17', 'One Punch Man Speed Research Recipe 17', 'One Punch Man Speed II'),
    (34, 'ANIM34RR18', 'One Punch Man Speed Research Recipe 18', 'One Punch Man Speed II'),
    (34, 'ANIM34RR19', 'One Punch Man Speed Research Recipe 19', 'One Punch Man Speed II'),
    (34, 'ANIM34RR20', 'One Punch Man Speed Research Recipe 20', 'One Punch Man Speed II'),
    (34, 'ANIM34RR21', 'One Punch Man Speed Research Recipe 21', 'One Punch Man Speed III'),
    (34, 'ANIM34RR22', 'One Punch Man Speed Research Recipe 22', 'One Punch Man Speed III'),
    (34, 'ANIM34RR23', 'One Punch Man Speed Research Recipe 23', 'One Punch Man Speed III'),
    (34, 'ANIM34RR24', 'One Punch Man Speed Research Recipe 24', 'One Punch Man Speed III'),
    (34, 'ANIM34RR25', 'One Punch Man Speed Research Recipe 25', 'One Punch Man Speed III'),
    (34, 'ANIM34RR26', 'One Punch Man Speed Research Recipe 26', 'One Punch Man Speed III'),
    (34, 'ANIM34RR27', 'One Punch Man Speed Research Recipe 27', 'One Punch Man Speed III'),
    (34, 'ANIM34RR28', 'One Punch Man Speed Research Recipe 28', 'One Punch Man Speed III'),
    (34, 'ANIM34RR29', 'One Punch Man Speed Research Recipe 29', 'One Punch Man Speed III'),
    (34, 'ANIM34RR30', 'One Punch Man Speed Research Recipe 30', 'One Punch Man Speed III'),
    (34, 'ANIM34RR31', 'One Punch Man Speed Research Recipe 31', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR32', 'One Punch Man Speed Research Recipe 32', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR33', 'One Punch Man Speed Research Recipe 33', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR34', 'One Punch Man Speed Research Recipe 34', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR35', 'One Punch Man Speed Research Recipe 35', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR36', 'One Punch Man Speed Research Recipe 36', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR37', 'One Punch Man Speed Research Recipe 37', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR38', 'One Punch Man Speed Research Recipe 38', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR39', 'One Punch Man Speed Research Recipe 39', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR40', 'One Punch Man Speed Research Recipe 40', 'One Punch Man Speed IV'),
    (34, 'ANIM34RR41', 'One Punch Man Speed Research Recipe 41', 'One Punch Man Speed V'),
    (34, 'ANIM34RR42', 'One Punch Man Speed Research Recipe 42', 'One Punch Man Speed V'),
    (34, 'ANIM34RR43', 'One Punch Man Speed Research Recipe 43', 'One Punch Man Speed V'),
    (34, 'ANIM34RR44', 'One Punch Man Speed Research Recipe 44', 'One Punch Man Speed V'),
    (34, 'ANIM34RR45', 'One Punch Man Speed Research Recipe 45', 'One Punch Man Speed V'),
    (34, 'ANIM34RR46', 'One Punch Man Speed Research Recipe 46', 'One Punch Man Speed V'),
    (34, 'ANIM34RR47', 'One Punch Man Speed Research Recipe 47', 'One Punch Man Speed V'),
    (34, 'ANIM34RR48', 'One Punch Man Speed Research Recipe 48', 'One Punch Man Speed V'),
    (34, 'ANIM34RR49', 'One Punch Man Speed Research Recipe 49', 'One Punch Man Speed V'),
    (34, 'ANIM34RR50', 'One Punch Man Speed Research Recipe 50', 'One Punch Man Speed V'),
    (34, 'ANIM34RR51', 'One Punch Man Speed Research Recipe 51', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR52', 'One Punch Man Speed Research Recipe 52', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR53', 'One Punch Man Speed Research Recipe 53', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR54', 'One Punch Man Speed Research Recipe 54', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR55', 'One Punch Man Speed Research Recipe 55', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR56', 'One Punch Man Speed Research Recipe 56', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR57', 'One Punch Man Speed Research Recipe 57', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR58', 'One Punch Man Speed Research Recipe 58', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR59', 'One Punch Man Speed Research Recipe 59', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR60', 'One Punch Man Speed Research Recipe 60', 'One Punch Man Speed VI'),
    (34, 'ANIM34RR61', 'One Punch Man Speed Research Recipe 61', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR62', 'One Punch Man Speed Research Recipe 62', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR63', 'One Punch Man Speed Research Recipe 63', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR64', 'One Punch Man Speed Research Recipe 64', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR65', 'One Punch Man Speed Research Recipe 65', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR66', 'One Punch Man Speed Research Recipe 66', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR67', 'One Punch Man Speed Research Recipe 67', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR68', 'One Punch Man Speed Research Recipe 68', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR69', 'One Punch Man Speed Research Recipe 69', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR70', 'One Punch Man Speed Research Recipe 70', 'One Punch Man Speed VII'),
    (34, 'ANIM34RR71', 'One Punch Man Speed Research Recipe 71', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR72', 'One Punch Man Speed Research Recipe 72', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR73', 'One Punch Man Speed Research Recipe 73', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR74', 'One Punch Man Speed Research Recipe 74', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR75', 'One Punch Man Speed Research Recipe 75', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR76', 'One Punch Man Speed Research Recipe 76', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR77', 'One Punch Man Speed Research Recipe 77', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR78', 'One Punch Man Speed Research Recipe 78', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR79', 'One Punch Man Speed Research Recipe 79', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR80', 'One Punch Man Speed Research Recipe 80', 'One Punch Man Speed VIII'),
    (34, 'ANIM34RR81', 'One Punch Man Speed Research Recipe 81', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR82', 'One Punch Man Speed Research Recipe 82', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR83', 'One Punch Man Speed Research Recipe 83', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR84', 'One Punch Man Speed Research Recipe 84', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR85', 'One Punch Man Speed Research Recipe 85', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR86', 'One Punch Man Speed Research Recipe 86', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR87', 'One Punch Man Speed Research Recipe 87', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR88', 'One Punch Man Speed Research Recipe 88', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR89', 'One Punch Man Speed Research Recipe 89', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR90', 'One Punch Man Speed Research Recipe 90', 'One Punch Man Speed IX'),
    (34, 'ANIM34RR91', 'One Punch Man Speed Research Recipe 91', 'One Punch Man Speed X'),
    (34, 'ANIM34RR92', 'One Punch Man Speed Research Recipe 92', 'One Punch Man Speed X'),
    (34, 'ANIM34RR93', 'One Punch Man Speed Research Recipe 93', 'One Punch Man Speed X'),
    (34, 'ANIM34RR94', 'One Punch Man Speed Research Recipe 94', 'One Punch Man Speed X'),
    (34, 'ANIM34RR95', 'One Punch Man Speed Research Recipe 95', 'One Punch Man Speed X'),
    (34, 'ANIM34RR96', 'One Punch Man Speed Research Recipe 96', 'One Punch Man Speed X'),
    (34, 'ANIM34RR97', 'One Punch Man Speed Research Recipe 97', 'One Punch Man Speed X'),
    (34, 'ANIM34RR98', 'One Punch Man Speed Research Recipe 98', 'One Punch Man Speed X'),
    (34, 'ANIM34RR99', 'One Punch Man Speed Research Recipe 99', 'One Punch Man Speed X'),
    (34, 'ANIM34RR100', 'One Punch Man Speed Research Recipe 100', 'One Punch Man Speed X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 34
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 34
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 34
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 35 of 36: recipes 3401-3500.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (35, 'ANIM35RR1', 'One Punch Man Psychic Power Research Recipe 1', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR2', 'One Punch Man Psychic Power Research Recipe 2', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR3', 'One Punch Man Psychic Power Research Recipe 3', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR4', 'One Punch Man Psychic Power Research Recipe 4', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR5', 'One Punch Man Psychic Power Research Recipe 5', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR6', 'One Punch Man Psychic Power Research Recipe 6', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR7', 'One Punch Man Psychic Power Research Recipe 7', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR8', 'One Punch Man Psychic Power Research Recipe 8', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR9', 'One Punch Man Psychic Power Research Recipe 9', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR10', 'One Punch Man Psychic Power Research Recipe 10', 'One Punch Man Psychic Power I'),
    (35, 'ANIM35RR11', 'One Punch Man Psychic Power Research Recipe 11', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR12', 'One Punch Man Psychic Power Research Recipe 12', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR13', 'One Punch Man Psychic Power Research Recipe 13', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR14', 'One Punch Man Psychic Power Research Recipe 14', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR15', 'One Punch Man Psychic Power Research Recipe 15', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR16', 'One Punch Man Psychic Power Research Recipe 16', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR17', 'One Punch Man Psychic Power Research Recipe 17', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR18', 'One Punch Man Psychic Power Research Recipe 18', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR19', 'One Punch Man Psychic Power Research Recipe 19', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR20', 'One Punch Man Psychic Power Research Recipe 20', 'One Punch Man Psychic Power II'),
    (35, 'ANIM35RR21', 'One Punch Man Psychic Power Research Recipe 21', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR22', 'One Punch Man Psychic Power Research Recipe 22', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR23', 'One Punch Man Psychic Power Research Recipe 23', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR24', 'One Punch Man Psychic Power Research Recipe 24', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR25', 'One Punch Man Psychic Power Research Recipe 25', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR26', 'One Punch Man Psychic Power Research Recipe 26', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR27', 'One Punch Man Psychic Power Research Recipe 27', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR28', 'One Punch Man Psychic Power Research Recipe 28', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR29', 'One Punch Man Psychic Power Research Recipe 29', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR30', 'One Punch Man Psychic Power Research Recipe 30', 'One Punch Man Psychic Power III'),
    (35, 'ANIM35RR31', 'One Punch Man Psychic Power Research Recipe 31', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR32', 'One Punch Man Psychic Power Research Recipe 32', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR33', 'One Punch Man Psychic Power Research Recipe 33', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR34', 'One Punch Man Psychic Power Research Recipe 34', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR35', 'One Punch Man Psychic Power Research Recipe 35', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR36', 'One Punch Man Psychic Power Research Recipe 36', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR37', 'One Punch Man Psychic Power Research Recipe 37', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR38', 'One Punch Man Psychic Power Research Recipe 38', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR39', 'One Punch Man Psychic Power Research Recipe 39', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR40', 'One Punch Man Psychic Power Research Recipe 40', 'One Punch Man Psychic Power IV'),
    (35, 'ANIM35RR41', 'One Punch Man Psychic Power Research Recipe 41', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR42', 'One Punch Man Psychic Power Research Recipe 42', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR43', 'One Punch Man Psychic Power Research Recipe 43', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR44', 'One Punch Man Psychic Power Research Recipe 44', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR45', 'One Punch Man Psychic Power Research Recipe 45', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR46', 'One Punch Man Psychic Power Research Recipe 46', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR47', 'One Punch Man Psychic Power Research Recipe 47', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR48', 'One Punch Man Psychic Power Research Recipe 48', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR49', 'One Punch Man Psychic Power Research Recipe 49', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR50', 'One Punch Man Psychic Power Research Recipe 50', 'One Punch Man Psychic Power V'),
    (35, 'ANIM35RR51', 'One Punch Man Psychic Power Research Recipe 51', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR52', 'One Punch Man Psychic Power Research Recipe 52', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR53', 'One Punch Man Psychic Power Research Recipe 53', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR54', 'One Punch Man Psychic Power Research Recipe 54', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR55', 'One Punch Man Psychic Power Research Recipe 55', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR56', 'One Punch Man Psychic Power Research Recipe 56', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR57', 'One Punch Man Psychic Power Research Recipe 57', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR58', 'One Punch Man Psychic Power Research Recipe 58', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR59', 'One Punch Man Psychic Power Research Recipe 59', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR60', 'One Punch Man Psychic Power Research Recipe 60', 'One Punch Man Psychic Power VI'),
    (35, 'ANIM35RR61', 'One Punch Man Psychic Power Research Recipe 61', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR62', 'One Punch Man Psychic Power Research Recipe 62', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR63', 'One Punch Man Psychic Power Research Recipe 63', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR64', 'One Punch Man Psychic Power Research Recipe 64', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR65', 'One Punch Man Psychic Power Research Recipe 65', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR66', 'One Punch Man Psychic Power Research Recipe 66', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR67', 'One Punch Man Psychic Power Research Recipe 67', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR68', 'One Punch Man Psychic Power Research Recipe 68', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR69', 'One Punch Man Psychic Power Research Recipe 69', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR70', 'One Punch Man Psychic Power Research Recipe 70', 'One Punch Man Psychic Power VII'),
    (35, 'ANIM35RR71', 'One Punch Man Psychic Power Research Recipe 71', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR72', 'One Punch Man Psychic Power Research Recipe 72', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR73', 'One Punch Man Psychic Power Research Recipe 73', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR74', 'One Punch Man Psychic Power Research Recipe 74', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR75', 'One Punch Man Psychic Power Research Recipe 75', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR76', 'One Punch Man Psychic Power Research Recipe 76', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR77', 'One Punch Man Psychic Power Research Recipe 77', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR78', 'One Punch Man Psychic Power Research Recipe 78', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR79', 'One Punch Man Psychic Power Research Recipe 79', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR80', 'One Punch Man Psychic Power Research Recipe 80', 'One Punch Man Psychic Power VIII'),
    (35, 'ANIM35RR81', 'One Punch Man Psychic Power Research Recipe 81', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR82', 'One Punch Man Psychic Power Research Recipe 82', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR83', 'One Punch Man Psychic Power Research Recipe 83', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR84', 'One Punch Man Psychic Power Research Recipe 84', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR85', 'One Punch Man Psychic Power Research Recipe 85', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR86', 'One Punch Man Psychic Power Research Recipe 86', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR87', 'One Punch Man Psychic Power Research Recipe 87', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR88', 'One Punch Man Psychic Power Research Recipe 88', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR89', 'One Punch Man Psychic Power Research Recipe 89', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR90', 'One Punch Man Psychic Power Research Recipe 90', 'One Punch Man Psychic Power IX'),
    (35, 'ANIM35RR91', 'One Punch Man Psychic Power Research Recipe 91', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR92', 'One Punch Man Psychic Power Research Recipe 92', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR93', 'One Punch Man Psychic Power Research Recipe 93', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR94', 'One Punch Man Psychic Power Research Recipe 94', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR95', 'One Punch Man Psychic Power Research Recipe 95', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR96', 'One Punch Man Psychic Power Research Recipe 96', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR97', 'One Punch Man Psychic Power Research Recipe 97', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR98', 'One Punch Man Psychic Power Research Recipe 98', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR99', 'One Punch Man Psychic Power Research Recipe 99', 'One Punch Man Psychic Power X'),
    (35, 'ANIM35RR100', 'One Punch Man Psychic Power Research Recipe 100', 'One Punch Man Psychic Power X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 35
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 35
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 35
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

-- Batch 36 of 36: recipes 3501-3600.
INSERT INTO `_seed_073_anime_batch` (`batch_no`, `recipe_id`, `recipe_name`, `item_name`) VALUES
    (36, 'ANIM36RR1', 'One Punch Man Energy-based Power Research Recipe 1', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR2', 'One Punch Man Energy-based Power Research Recipe 2', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR3', 'One Punch Man Energy-based Power Research Recipe 3', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR4', 'One Punch Man Energy-based Power Research Recipe 4', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR5', 'One Punch Man Energy-based Power Research Recipe 5', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR6', 'One Punch Man Energy-based Power Research Recipe 6', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR7', 'One Punch Man Energy-based Power Research Recipe 7', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR8', 'One Punch Man Energy-based Power Research Recipe 8', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR9', 'One Punch Man Energy-based Power Research Recipe 9', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR10', 'One Punch Man Energy-based Power Research Recipe 10', 'One Punch Man Energy-based Power I'),
    (36, 'ANIM36RR11', 'One Punch Man Energy-based Power Research Recipe 11', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR12', 'One Punch Man Energy-based Power Research Recipe 12', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR13', 'One Punch Man Energy-based Power Research Recipe 13', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR14', 'One Punch Man Energy-based Power Research Recipe 14', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR15', 'One Punch Man Energy-based Power Research Recipe 15', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR16', 'One Punch Man Energy-based Power Research Recipe 16', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR17', 'One Punch Man Energy-based Power Research Recipe 17', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR18', 'One Punch Man Energy-based Power Research Recipe 18', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR19', 'One Punch Man Energy-based Power Research Recipe 19', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR20', 'One Punch Man Energy-based Power Research Recipe 20', 'One Punch Man Energy-based Power II'),
    (36, 'ANIM36RR21', 'One Punch Man Energy-based Power Research Recipe 21', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR22', 'One Punch Man Energy-based Power Research Recipe 22', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR23', 'One Punch Man Energy-based Power Research Recipe 23', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR24', 'One Punch Man Energy-based Power Research Recipe 24', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR25', 'One Punch Man Energy-based Power Research Recipe 25', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR26', 'One Punch Man Energy-based Power Research Recipe 26', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR27', 'One Punch Man Energy-based Power Research Recipe 27', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR28', 'One Punch Man Energy-based Power Research Recipe 28', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR29', 'One Punch Man Energy-based Power Research Recipe 29', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR30', 'One Punch Man Energy-based Power Research Recipe 30', 'One Punch Man Energy-based Power III'),
    (36, 'ANIM36RR31', 'One Punch Man Energy-based Power Research Recipe 31', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR32', 'One Punch Man Energy-based Power Research Recipe 32', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR33', 'One Punch Man Energy-based Power Research Recipe 33', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR34', 'One Punch Man Energy-based Power Research Recipe 34', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR35', 'One Punch Man Energy-based Power Research Recipe 35', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR36', 'One Punch Man Energy-based Power Research Recipe 36', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR37', 'One Punch Man Energy-based Power Research Recipe 37', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR38', 'One Punch Man Energy-based Power Research Recipe 38', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR39', 'One Punch Man Energy-based Power Research Recipe 39', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR40', 'One Punch Man Energy-based Power Research Recipe 40', 'One Punch Man Energy-based Power IV'),
    (36, 'ANIM36RR41', 'One Punch Man Energy-based Power Research Recipe 41', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR42', 'One Punch Man Energy-based Power Research Recipe 42', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR43', 'One Punch Man Energy-based Power Research Recipe 43', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR44', 'One Punch Man Energy-based Power Research Recipe 44', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR45', 'One Punch Man Energy-based Power Research Recipe 45', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR46', 'One Punch Man Energy-based Power Research Recipe 46', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR47', 'One Punch Man Energy-based Power Research Recipe 47', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR48', 'One Punch Man Energy-based Power Research Recipe 48', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR49', 'One Punch Man Energy-based Power Research Recipe 49', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR50', 'One Punch Man Energy-based Power Research Recipe 50', 'One Punch Man Energy-based Power V'),
    (36, 'ANIM36RR51', 'One Punch Man Energy-based Power Research Recipe 51', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR52', 'One Punch Man Energy-based Power Research Recipe 52', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR53', 'One Punch Man Energy-based Power Research Recipe 53', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR54', 'One Punch Man Energy-based Power Research Recipe 54', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR55', 'One Punch Man Energy-based Power Research Recipe 55', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR56', 'One Punch Man Energy-based Power Research Recipe 56', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR57', 'One Punch Man Energy-based Power Research Recipe 57', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR58', 'One Punch Man Energy-based Power Research Recipe 58', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR59', 'One Punch Man Energy-based Power Research Recipe 59', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR60', 'One Punch Man Energy-based Power Research Recipe 60', 'One Punch Man Energy-based Power VI'),
    (36, 'ANIM36RR61', 'One Punch Man Energy-based Power Research Recipe 61', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR62', 'One Punch Man Energy-based Power Research Recipe 62', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR63', 'One Punch Man Energy-based Power Research Recipe 63', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR64', 'One Punch Man Energy-based Power Research Recipe 64', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR65', 'One Punch Man Energy-based Power Research Recipe 65', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR66', 'One Punch Man Energy-based Power Research Recipe 66', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR67', 'One Punch Man Energy-based Power Research Recipe 67', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR68', 'One Punch Man Energy-based Power Research Recipe 68', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR69', 'One Punch Man Energy-based Power Research Recipe 69', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR70', 'One Punch Man Energy-based Power Research Recipe 70', 'One Punch Man Energy-based Power VII'),
    (36, 'ANIM36RR71', 'One Punch Man Energy-based Power Research Recipe 71', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR72', 'One Punch Man Energy-based Power Research Recipe 72', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR73', 'One Punch Man Energy-based Power Research Recipe 73', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR74', 'One Punch Man Energy-based Power Research Recipe 74', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR75', 'One Punch Man Energy-based Power Research Recipe 75', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR76', 'One Punch Man Energy-based Power Research Recipe 76', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR77', 'One Punch Man Energy-based Power Research Recipe 77', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR78', 'One Punch Man Energy-based Power Research Recipe 78', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR79', 'One Punch Man Energy-based Power Research Recipe 79', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR80', 'One Punch Man Energy-based Power Research Recipe 80', 'One Punch Man Energy-based Power VIII'),
    (36, 'ANIM36RR81', 'One Punch Man Energy-based Power Research Recipe 81', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR82', 'One Punch Man Energy-based Power Research Recipe 82', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR83', 'One Punch Man Energy-based Power Research Recipe 83', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR84', 'One Punch Man Energy-based Power Research Recipe 84', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR85', 'One Punch Man Energy-based Power Research Recipe 85', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR86', 'One Punch Man Energy-based Power Research Recipe 86', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR87', 'One Punch Man Energy-based Power Research Recipe 87', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR88', 'One Punch Man Energy-based Power Research Recipe 88', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR89', 'One Punch Man Energy-based Power Research Recipe 89', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR90', 'One Punch Man Energy-based Power Research Recipe 90', 'One Punch Man Energy-based Power IX'),
    (36, 'ANIM36RR91', 'One Punch Man Energy-based Power Research Recipe 91', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR92', 'One Punch Man Energy-based Power Research Recipe 92', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR93', 'One Punch Man Energy-based Power Research Recipe 93', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR94', 'One Punch Man Energy-based Power Research Recipe 94', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR95', 'One Punch Man Energy-based Power Research Recipe 95', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR96', 'One Punch Man Energy-based Power Research Recipe 96', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR97', 'One Punch Man Energy-based Power Research Recipe 97', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR98', 'One Punch Man Energy-based Power Research Recipe 98', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR99', 'One Punch Man Energy-based Power Research Recipe 99', 'One Punch Man Energy-based Power X'),
    (36, 'ANIM36RR100', 'One Punch Man Energy-based Power Research Recipe 100', 'One Punch Man Energy-based Power X');

INSERT INTO `recipes` (`id`, `name`)
SELECT `recipe_id`, `recipe_name`
FROM `_seed_073_anime_batch`
WHERE `batch_no` = 36
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`);

INSERT INTO `recipe_details` (`id`, `recipe_id`, `recipe_level_id`)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
WHERE batch.`batch_no` = 36
ON DUPLICATE KEY UPDATE
    `recipe_id` = VALUES(`recipe_id`),
    `recipe_level_id` = VALUES(`recipe_level_id`);

INSERT INTO `recipe_level_items` (
    `id`, `recipe_id`, `recipe_level_id`, `item_id`, `object_type`, `quantity`, `item_value`
)
SELECT
    MD5(CONCAT(batch.`recipe_id`, ':', levels.`recipe_level_id`, ':', items.`id`)),
    batch.`recipe_id`,
    levels.`recipe_level_id`,
    items.`id`,
    'ITEMS',
    levels.`quantity`,
    0
FROM `_seed_073_anime_batch` AS batch
CROSS JOIN `_seed_073_anime_levels` AS levels
JOIN `items` AS items ON items.`name` = batch.`item_name`
WHERE batch.`batch_no` = 36
ON DUPLICATE KEY UPDATE
    `quantity` = VALUES(`quantity`),
    `item_value` = VALUES(`item_value`);

DROP TEMPORARY TABLE `_seed_073_anime_levels`;
DROP TEMPORARY TABLE `_seed_073_anime_batch`;
