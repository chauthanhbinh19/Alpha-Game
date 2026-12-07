ALTER TABLE `game_growth_config`
    MODIFY COLUMN `growth_type` ENUM('LEVEL', 'STAR', 'AFFINITY') NOT NULL;
