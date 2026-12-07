-- Seeder 001: initial admin account, roles, permission catalog, role grants, and static game data.

-- Static INSERT statements are copied from alphaDatabase.sql; runtime routine DML is excluded.



-- Default roles from alphaDatabase.sql.

INSERT IGNORE INTO `roles` (`name`, `display_name`, `description`, `scope`, `level`, `is_system`) VALUES

('super_admin', 'Super Admin', 'Quản trị viên cấp cao nhất, có toàn quyền hệ thống.', 'admin', 100, TRUE),
('admin', 'Quản trị viên', 'Quản lý và vận hành hệ thống.', 'admin', 90, TRUE),
('developer', 'Nhà phát triển', 'Quản lý hệ thống, cấu hình và báo cáo.', 'admin', 85, TRUE),
('game_master', 'Quản lý trò chơi', 'Quản lý trò chơi, người chơi và kho vật phẩm.', 'admin', 70, TRUE),
('moderator', 'Kiểm duyệt viên', 'Kiểm duyệt trò chuyện và bang hội.', 'admin', 50, TRUE),
('support', 'Hỗ trợ người chơi', 'Hỗ trợ và giải đáp thắc mắc cho người chơi.', 'admin', 40, TRUE),
('player', 'Người chơi', 'Tài khoản người chơi thông thường.', 'player', 0, TRUE);

-- Bootstrap administrator. Password is stored as a BCrypt hash, never as plaintext.
INSERT INTO `users` (`email`, `username`, `password`, `name`, `role_id`, `status`, `is_active`, `is_deleted`)
SELECT
    'admin@syntheticreverie.local',
    'admin',
    '$2b$11$vPQb3RYFVWXkFeZ0nrV1k.0mY4tz1Qm7TVYrhFk2HP2y11PmFQI5y',
    'Administrator',
    r.`id`,
    'active',
    TRUE,
    FALSE
FROM `roles` r
WHERE r.`name` = 'super_admin'
  AND r.`scope` = 'admin'
  AND NOT EXISTS (
      SELECT 1
      FROM `users` u
      WHERE u.`username` = 'admin'
         OR u.`email` = 'admin@syntheticreverie.local'
  )
LIMIT 1;

-- One bootstrap account for each remaining role; each hash uses its own BCrypt salt.
INSERT INTO `users` (`email`, `username`, `password`, `name`, `role_id`, `status`, `is_active`, `is_deleted`)
SELECT accounts.`email`, accounts.`username`, accounts.`password`, accounts.`name`,
       r.`id`, 'active', TRUE, FALSE
FROM (
    SELECT 'role-admin@syntheticreverie.local' AS `email`, 'admin_role' AS `username`,
           '$2b$11$npJmdDH2NM3NDqAD/OAj7ekP2Qc9HnZUFJEgVcw1V8QdGwvfiWcwe' AS `password`,
           'Admin Role Account' AS `name`, 'admin' AS `role_name`
    UNION ALL SELECT 'developer@syntheticreverie.local', 'developer',
           '$2b$11$l644SgySrF3OSSNJtcV0eel/jAF.iLTPyAFEg7mI.cxBxbzEcRLQK',
           'Developer Account', 'developer'
    UNION ALL SELECT 'game-master@syntheticreverie.local', 'game_master',
           '$2b$11$FczxgBqVcluO1frl44r8OuHwgnJhS4YsQ/Ak8CAdfh7tMFSQyH3Iu',
           'Game Master Account', 'game_master'
    UNION ALL SELECT 'moderator@syntheticreverie.local', 'moderator',
           '$2b$11$cblqgL/ZvoH7O4ejKxXf4eEUpERhlZ.jM4lx9pJvt3J433xdLygku',
           'Moderator Account', 'moderator'
    UNION ALL SELECT 'support@syntheticreverie.local', 'support',
           '$2b$11$aMTyqY61roPHoeGwdMcvjOZgJMzASUfv1i5EoVZflzXUR.M37yCiu',
           'Support Account', 'support'
    UNION ALL SELECT 'player@syntheticreverie.local', 'player',
           '$2b$11$.QvR9kiqon4Z16oabYcViOzHNRLiVrxG6cJV373FpBfh3D7oEcw0e',
           'Player Account', 'player'
) AS accounts
INNER JOIN `roles` r ON r.`name` = accounts.`role_name`
WHERE NOT EXISTS (
    SELECT 1
    FROM `users` u
    WHERE u.`username` = accounts.`username`
       OR u.`email` = accounts.`email`
);



-- Permission rows generated from the current PermissionCatalog and Action constants.

INSERT IGNORE INTO `permissions` (`code`, `module`, `description`) VALUES
('create', 'achievements', NULL),
('delete', 'achievements', NULL),
('update', 'achievements', NULL),
('view', 'achievements', NULL),
('create', 'achievements_gallery', NULL),
('delete', 'achievements_gallery', NULL),
('update', 'achievements_gallery', NULL),
('view', 'achievements_gallery', NULL),
('create', 'alchemies', NULL),
('delete', 'alchemies', NULL),
('update', 'alchemies', NULL),
('view', 'alchemies', NULL),
('create', 'alchemies_gallery', NULL),
('delete', 'alchemies_gallery', NULL),
('update', 'alchemies_gallery', NULL),
('view', 'alchemies_gallery', NULL),
('create', 'anime_stats', NULL),
('delete', 'anime_stats', NULL),
('update', 'anime_stats', NULL),
('view', 'anime_stats', NULL),
('create', 'animes', NULL),
('delete', 'animes', NULL),
('update', 'animes', NULL),
('view', 'animes', NULL),
('create', 'architectures', NULL),
('delete', 'architectures', NULL),
('update', 'architectures', NULL),
('view', 'architectures', NULL),
('create', 'architectures_gallery', NULL),
('delete', 'architectures_gallery', NULL),
('update', 'architectures_gallery', NULL),
('view', 'architectures_gallery', NULL),
('create', 'archives', NULL),
('delete', 'archives', NULL),
('update', 'archives', NULL),
('view', 'archives', NULL),
('create', 'arena', NULL),
('delete', 'arena', NULL),
('update', 'arena', NULL),
('view', 'arena', NULL),
('create', 'artifacts', NULL),
('delete', 'artifacts', NULL),
('update', 'artifacts', NULL),
('view', 'artifacts', NULL),
('create', 'artifacts_gallery', NULL),
('delete', 'artifacts_gallery', NULL),
('update', 'artifacts_gallery', NULL),
('view', 'artifacts_gallery', NULL),
('create', 'artworks', NULL),
('delete', 'artworks', NULL),
('update', 'artworks', NULL),
('view', 'artworks', NULL),
('create', 'artworks_gallery', NULL),
('delete', 'artworks_gallery', NULL),
('update', 'artworks_gallery', NULL),
('view', 'artworks_gallery', NULL),
('view', 'audit', NULL),
('create', 'avatars', NULL),
('delete', 'avatars', NULL),
('update', 'avatars', NULL),
('view', 'avatars', NULL),
('create', 'avatars_gallery', NULL),
('delete', 'avatars_gallery', NULL),
('update', 'avatars_gallery', NULL),
('view', 'avatars_gallery', NULL),
('create', 'badges', NULL),
('delete', 'badges', NULL),
('update', 'badges', NULL),
('view', 'badges', NULL),
('create', 'badges_gallery', NULL),
('delete', 'badges_gallery', NULL),
('update', 'badges_gallery', NULL),
('view', 'badges_gallery', NULL),
('create', 'bases', NULL),
('delete', 'bases', NULL),
('update', 'bases', NULL),
('view', 'bases', NULL),
('create', 'beverages', NULL),
('delete', 'beverages', NULL),
('update', 'beverages', NULL),
('view', 'beverages', NULL),
('create', 'beverages_gallery', NULL),
('delete', 'beverages_gallery', NULL),
('update', 'beverages_gallery', NULL),
('view', 'beverages_gallery', NULL),
('create', 'books', NULL),
('delete', 'books', NULL),
('update', 'books', NULL),
('view', 'books', NULL),
('create', 'books_gallery', NULL),
('delete', 'books_gallery', NULL),
('update', 'books_gallery', NULL),
('view', 'books_gallery', NULL),
('create', 'borders', NULL),
('delete', 'borders', NULL),
('update', 'borders', NULL),
('view', 'borders', NULL),
('create', 'borders_gallery', NULL),
('delete', 'borders_gallery', NULL),
('update', 'borders_gallery', NULL),
('view', 'borders_gallery', NULL),
('create', 'buildings', NULL),
('delete', 'buildings', NULL),
('update', 'buildings', NULL),
('view', 'buildings', NULL),
('create', 'buildings_gallery', NULL),
('delete', 'buildings_gallery', NULL),
('update', 'buildings_gallery', NULL),
('view', 'buildings_gallery', NULL),
('create', 'card_admirals', NULL),
('delete', 'card_admirals', NULL),
('update', 'card_admirals', NULL),
('view', 'card_admirals', NULL),
('create', 'card_admirals_gallery', NULL),
('delete', 'card_admirals_gallery', NULL),
('update', 'card_admirals_gallery', NULL),
('view', 'card_admirals_gallery', NULL),
('create', 'card_captains', NULL),
('delete', 'card_captains', NULL),
('update', 'card_captains', NULL),
('view', 'card_captains', NULL),
('create', 'card_captains_gallery', NULL),
('delete', 'card_captains_gallery', NULL),
('update', 'card_captains_gallery', NULL),
('view', 'card_captains_gallery', NULL),
('create', 'card_colonels', NULL),
('delete', 'card_colonels', NULL),
('update', 'card_colonels', NULL),
('view', 'card_colonels', NULL),
('create', 'card_colonels_gallery', NULL),
('delete', 'card_colonels_gallery', NULL),
('update', 'card_colonels_gallery', NULL),
('view', 'card_colonels_gallery', NULL),
('create', 'card_generals', NULL),
('delete', 'card_generals', NULL),
('update', 'card_generals', NULL),
('view', 'card_generals', NULL),
('create', 'card_generals_gallery', NULL),
('delete', 'card_generals_gallery', NULL),
('update', 'card_generals_gallery', NULL),
('view', 'card_generals_gallery', NULL),
('create', 'card_heroes', NULL),
('delete', 'card_heroes', NULL),
('update', 'card_heroes', NULL),
('view', 'card_heroes', NULL),
('create', 'card_heroes_gallery', NULL),
('delete', 'card_heroes_gallery', NULL),
('update', 'card_heroes_gallery', NULL),
('view', 'card_heroes_gallery', NULL),
('create', 'card_lives', NULL),
('delete', 'card_lives', NULL),
('update', 'card_lives', NULL),
('view', 'card_lives', NULL),
('create', 'card_lives_gallery', NULL),
('delete', 'card_lives_gallery', NULL),
('update', 'card_lives_gallery', NULL),
('view', 'card_lives_gallery', NULL),
('create', 'card_militaries', NULL),
('delete', 'card_militaries', NULL),
('update', 'card_militaries', NULL),
('view', 'card_militaries', NULL),
('create', 'card_militaries_gallery', NULL),
('delete', 'card_militaries_gallery', NULL),
('update', 'card_militaries_gallery', NULL),
('view', 'card_militaries_gallery', NULL),
('create', 'card_monsters', NULL),
('delete', 'card_monsters', NULL),
('update', 'card_monsters', NULL),
('view', 'card_monsters', NULL),
('create', 'card_monsters_gallery', NULL),
('delete', 'card_monsters_gallery', NULL),
('update', 'card_monsters_gallery', NULL),
('view', 'card_monsters_gallery', NULL),
('create', 'card_soldiers', NULL),
('delete', 'card_soldiers', NULL),
('update', 'card_soldiers', NULL),
('view', 'card_soldiers', NULL),
('create', 'card_soldiers_gallery', NULL),
('delete', 'card_soldiers_gallery', NULL),
('update', 'card_soldiers_gallery', NULL),
('view', 'card_soldiers_gallery', NULL),
('create', 'card_spells', NULL),
('delete', 'card_spells', NULL),
('update', 'card_spells', NULL),
('view', 'card_spells', NULL),
('create', 'card_spells_gallery', NULL),
('delete', 'card_spells_gallery', NULL),
('update', 'card_spells_gallery', NULL),
('view', 'card_spells_gallery', NULL),
('delete', 'chat', NULL),
('moderate', 'chat', NULL),
('send', 'chat', NULL),
('view', 'chat', NULL),
('create', 'cities', NULL),
('delete', 'cities', NULL),
('update', 'cities', NULL),
('view', 'cities', NULL),
('create', 'collaboration_equipments', NULL),
('delete', 'collaboration_equipments', NULL),
('update', 'collaboration_equipments', NULL),
('view', 'collaboration_equipments', NULL),
('create', 'collaboration_equipments_gallery', NULL),
('delete', 'collaboration_equipments_gallery', NULL),
('update', 'collaboration_equipments_gallery', NULL),
('view', 'collaboration_equipments_gallery', NULL),
('create', 'collaborations', NULL),
('delete', 'collaborations', NULL),
('update', 'collaborations', NULL),
('view', 'collaborations', NULL),
('create', 'collaborations_gallery', NULL),
('delete', 'collaborations_gallery', NULL),
('update', 'collaborations_gallery', NULL),
('view', 'collaborations_gallery', NULL),
('create', 'cores', NULL),
('delete', 'cores', NULL),
('update', 'cores', NULL),
('view', 'cores', NULL),
('create', 'cores_gallery', NULL),
('delete', 'cores_gallery', NULL),
('update', 'cores_gallery', NULL),
('view', 'cores_gallery', NULL),
('create', 'cosmic_imprints', NULL),
('delete', 'cosmic_imprints', NULL),
('update', 'cosmic_imprints', NULL),
('view', 'cosmic_imprints', NULL),
('create', 'currencies', NULL),
('delete', 'currencies', NULL),
('update', 'currencies', NULL),
('view', 'currencies', NULL),
('adjust', 'currency', NULL),
('deduct', 'currency', NULL),
('grant', 'currency', NULL),
('view', 'currency', NULL),
('create', 'daily_checkin', NULL),
('delete', 'daily_checkin', NULL),
('update', 'daily_checkin', NULL),
('view', 'daily_checkin', NULL),
('view', 'dashboard', NULL),
('create', 'emojis', NULL),
('delete', 'emojis', NULL),
('update', 'emojis', NULL),
('view', 'emojis', NULL),
('create', 'emojis_gallery', NULL),
('delete', 'emojis_gallery', NULL),
('update', 'emojis_gallery', NULL),
('view', 'emojis_gallery', NULL),
('create', 'employees', NULL),
('delete', 'employees', NULL),
('update', 'employees', NULL),
('view', 'employees', NULL);

INSERT IGNORE INTO `permissions` (`code`, `module`, `description`) VALUES
('create', 'equipment_type', NULL),
('delete', 'equipment_type', NULL),
('update', 'equipment_type', NULL),
('view', 'equipment_type', NULL),
('create', 'equipments', NULL),
('delete', 'equipments', NULL),
('update', 'equipments', NULL),
('view', 'equipments', NULL),
('create', 'equipments_gallery', NULL),
('delete', 'equipments_gallery', NULL),
('update', 'equipments_gallery', NULL),
('view', 'equipments_gallery', NULL),
('create', 'fashions', NULL),
('delete', 'fashions', NULL),
('update', 'fashions', NULL),
('view', 'fashions', NULL),
('create', 'fashions_gallery', NULL),
('delete', 'fashions_gallery', NULL),
('update', 'fashions_gallery', NULL),
('view', 'fashions_gallery', NULL),
('create', 'features', NULL),
('delete', 'features', NULL),
('update', 'features', NULL),
('view', 'features', NULL),
('create', 'foods', NULL),
('delete', 'foods', NULL),
('update', 'foods', NULL),
('view', 'foods', NULL),
('create', 'foods_gallery', NULL),
('delete', 'foods_gallery', NULL),
('update', 'foods_gallery', NULL),
('view', 'foods_gallery', NULL),
('create', 'forges', NULL),
('delete', 'forges', NULL),
('update', 'forges', NULL),
('view', 'forges', NULL),
('create', 'forges_gallery', NULL),
('delete', 'forges_gallery', NULL),
('update', 'forges_gallery', NULL),
('view', 'forges_gallery', NULL),
('manage', 'friend', NULL),
('view', 'friend', NULL),
('create', 'furnitures', NULL),
('delete', 'furnitures', NULL),
('update', 'furnitures', NULL),
('view', 'furnitures', NULL),
('create', 'furnitures_gallery', NULL),
('delete', 'furnitures_gallery', NULL),
('update', 'furnitures_gallery', NULL),
('view', 'furnitures_gallery', NULL),
('create', 'game_config', NULL),
('delete', 'game_config', NULL),
('update', 'game_config', NULL),
('view', 'game_config', NULL),
('create', 'game_growth_config', NULL),
('delete', 'game_growth_config', NULL),
('update', 'game_growth_config', NULL),
('view', 'game_growth_config', NULL),
('create', 'game_item_catalog', NULL),
('delete', 'game_item_catalog', NULL),
('update', 'game_item_catalog', NULL),
('view', 'game_item_catalog', NULL),
('create', 'guild', NULL),
('delete', 'guild', NULL),
('manage', 'guild', NULL),
('update', 'guild', NULL),
('view', 'guild', NULL),
('create', 'hicas', NULL),
('delete', 'hicas', NULL),
('update', 'hicas', NULL),
('view', 'hicas', NULL),
('create', 'hicbs', NULL),
('delete', 'hicbs', NULL),
('update', 'hicbs', NULL),
('view', 'hicbs', NULL),
('create', 'hidcs', NULL),
('delete', 'hidcs', NULL),
('update', 'hidcs', NULL),
('view', 'hidcs', NULL),
('create', 'hiens', NULL),
('delete', 'hiens', NULL),
('update', 'hiens', NULL),
('view', 'hiens', NULL),
('create', 'hihns', NULL),
('delete', 'hihns', NULL),
('update', 'hihns', NULL),
('view', 'hihns', NULL),
('create', 'hiins', NULL),
('delete', 'hiins', NULL),
('update', 'hiins', NULL),
('view', 'hiins', NULL),
('create', 'hirns', NULL),
('delete', 'hirns', NULL),
('update', 'hirns', NULL),
('view', 'hirns', NULL),
('create', 'hisns', NULL),
('delete', 'hisns', NULL),
('update', 'hisns', NULL),
('view', 'hisns', NULL),
('create', 'hitns', NULL),
('delete', 'hitns', NULL),
('update', 'hitns', NULL),
('view', 'hitns', NULL),
('grant', 'inventory', NULL),
('manage', 'inventory', NULL),
('remove', 'inventory', NULL),
('view', 'inventory', NULL),
('create', 'items', NULL),
('delete', 'items', NULL),
('update', 'items', NULL),
('view', 'items', NULL),
('create', 'magic_formation_circles', NULL),
('delete', 'magic_formation_circles', NULL),
('update', 'magic_formation_circles', NULL),
('view', 'magic_formation_circles', NULL),
('create', 'magic_formation_circles_gallery', NULL),
('delete', 'magic_formation_circles_gallery', NULL),
('update', 'magic_formation_circles_gallery', NULL),
('view', 'magic_formation_circles_gallery', NULL),
('delete', 'mail', NULL),
('send', 'mail', NULL),
('view', 'mail', NULL),
('create', 'mails', NULL),
('delete', 'mails', NULL),
('update', 'mails', NULL),
('view', 'mails', NULL),
('create', 'master_board', NULL),
('delete', 'master_board', NULL),
('update', 'master_board', NULL),
('view', 'master_board', NULL),
('create', 'masters', NULL),
('delete', 'masters', NULL),
('update', 'masters', NULL),
('view', 'masters', NULL),
('create', 'mecha_beasts', NULL),
('delete', 'mecha_beasts', NULL),
('update', 'mecha_beasts', NULL),
('view', 'mecha_beasts', NULL),
('create', 'mecha_beasts_gallery', NULL),
('delete', 'mecha_beasts_gallery', NULL),
('update', 'mecha_beasts_gallery', NULL),
('view', 'mecha_beasts_gallery', NULL),
('create', 'medals', NULL),
('delete', 'medals', NULL),
('update', 'medals', NULL),
('view', 'medals', NULL),
('create', 'medals_gallery', NULL),
('delete', 'medals_gallery', NULL),
('update', 'medals_gallery', NULL),
('view', 'medals_gallery', NULL),
('gift', 'membership', NULL),
('manage', 'membership', NULL),
('view', 'membership', NULL),
('create', 'modules', NULL),
('delete', 'modules', NULL),
('update', 'modules', NULL),
('view', 'modules', NULL),
('create', 'outfits', NULL),
('delete', 'outfits', NULL),
('update', 'outfits', NULL),
('view', 'outfits', NULL),
('create', 'outfits_gallery', NULL),
('delete', 'outfits_gallery', NULL),
('update', 'outfits_gallery', NULL),
('view', 'outfits_gallery', NULL),
('create', 'path_of_lord_imprints', NULL),
('delete', 'path_of_lord_imprints', NULL),
('update', 'path_of_lord_imprints', NULL),
('view', 'path_of_lord_imprints', NULL),
('create', 'patterns', NULL),
('delete', 'patterns', NULL),
('update', 'patterns', NULL),
('view', 'patterns', NULL),
('manage', 'payment', NULL),
('refund', 'payment', NULL),
('view', 'payment', NULL),
('create', 'pets', NULL),
('delete', 'pets', NULL),
('update', 'pets', NULL),
('view', 'pets', NULL),
('create', 'pets_gallery', NULL),
('delete', 'pets_gallery', NULL),
('update', 'pets_gallery', NULL),
('view', 'pets_gallery', NULL),
('create', 'plants', NULL),
('delete', 'plants', NULL),
('update', 'plants', NULL),
('view', 'plants', NULL),
('create', 'plants_gallery', NULL),
('delete', 'plants_gallery', NULL),
('update', 'plants_gallery', NULL),
('view', 'plants_gallery', NULL),
('create', 'primordial_imprints', NULL),
('delete', 'primordial_imprints', NULL),
('update', 'primordial_imprints', NULL),
('view', 'primordial_imprints', NULL),
('create', 'puppets', NULL),
('delete', 'puppets', NULL),
('update', 'puppets', NULL),
('view', 'puppets', NULL),
('create', 'puppets_gallery', NULL),
('delete', 'puppets_gallery', NULL),
('update', 'puppets_gallery', NULL),
('view', 'puppets_gallery', NULL),
('create', 'ranks', NULL),
('delete', 'ranks', NULL),
('update', 'ranks', NULL),
('view', 'ranks', NULL),
('create', 'recipe', NULL),
('delete', 'recipe', NULL),
('update', 'recipe', NULL),
('view', 'recipe', NULL),
('create', 'relics', NULL),
('delete', 'relics', NULL),
('update', 'relics', NULL),
('view', 'relics', NULL),
('create', 'relics_gallery', NULL),
('delete', 'relics_gallery', NULL),
('update', 'relics_gallery', NULL),
('view', 'relics_gallery', NULL),
('export', 'report', NULL),
('view', 'report', NULL),
('create', 'researchs', NULL),
('delete', 'researchs', NULL),
('update', 'researchs', NULL),
('view', 'researchs', NULL),
('create', 'robots', NULL),
('delete', 'robots', NULL),
('update', 'robots', NULL),
('view', 'robots', NULL),
('create', 'robots_gallery', NULL),
('delete', 'robots_gallery', NULL),
('update', 'robots_gallery', NULL),
('view', 'robots_gallery', NULL),
('manage', 'role', NULL),
('view', 'role', NULL),
('create', 'runes', NULL),
('delete', 'runes', NULL),
('update', 'runes', NULL),
('view', 'runes', NULL),
('create', 'runes_gallery', NULL),
('delete', 'runes_gallery', NULL),
('update', 'runes_gallery', NULL),
('view', 'runes_gallery', NULL),
('create', 'science_fictions', NULL),
('delete', 'science_fictions', NULL),
('update', 'science_fictions', NULL),
('view', 'science_fictions', NULL),
('manage', 'settings', NULL),
('view', 'settings', NULL);

INSERT IGNORE INTO `permissions` (`code`, `module`, `description`) VALUES
('create', 'shop', NULL),
('delete', 'shop', NULL),
('manage', 'shop', NULL),
('update', 'shop', NULL),
('view', 'shop', NULL),
('create', 'shops', NULL),
('delete', 'shops', NULL),
('update', 'shops', NULL),
('view', 'shops', NULL),
('create', 'skills', NULL),
('delete', 'skills', NULL),
('update', 'skills', NULL),
('view', 'skills', NULL),
('create', 'skills_gallery', NULL),
('delete', 'skills_gallery', NULL),
('update', 'skills_gallery', NULL),
('view', 'skills_gallery', NULL),
('create', 'spirit_beasts', NULL),
('delete', 'spirit_beasts', NULL),
('update', 'spirit_beasts', NULL),
('view', 'spirit_beasts', NULL),
('create', 'spirit_beasts_gallery', NULL),
('delete', 'spirit_beasts_gallery', NULL),
('update', 'spirit_beasts_gallery', NULL),
('view', 'spirit_beasts_gallery', NULL),
('create', 'spirit_cards', NULL),
('delete', 'spirit_cards', NULL),
('update', 'spirit_cards', NULL),
('view', 'spirit_cards', NULL),
('create', 'spirit_cards_gallery', NULL),
('delete', 'spirit_cards_gallery', NULL),
('update', 'spirit_cards_gallery', NULL),
('view', 'spirit_cards_gallery', NULL),
('create', 'sswns', NULL),
('delete', 'sswns', NULL),
('update', 'sswns', NULL),
('view', 'sswns', NULL),
('create', 'staff', NULL),
('delete', 'staff', NULL),
('update', 'staff', NULL),
('view', 'staff', NULL),
('create', 'symbols', NULL),
('delete', 'symbols', NULL),
('update', 'symbols', NULL),
('view', 'symbols', NULL),
('create', 'symbols_gallery', NULL),
('delete', 'symbols_gallery', NULL),
('update', 'symbols_gallery', NULL),
('view', 'symbols_gallery', NULL),
('manage', 'system', NULL),
('view', 'system', NULL),
('create', 'talismans', NULL),
('delete', 'talismans', NULL),
('update', 'talismans', NULL),
('view', 'talismans', NULL),
('create', 'talismans_gallery', NULL),
('delete', 'talismans_gallery', NULL),
('update', 'talismans_gallery', NULL),
('view', 'talismans_gallery', NULL),
('create', 'teams', NULL),
('delete', 'teams', NULL),
('update', 'teams', NULL),
('view', 'teams', NULL),
('create', 'technologies', NULL),
('delete', 'technologies', NULL),
('update', 'technologies', NULL),
('view', 'technologies', NULL),
('create', 'technologies_gallery', NULL),
('delete', 'technologies_gallery', NULL),
('update', 'technologies_gallery', NULL),
('view', 'technologies_gallery', NULL),
('create', 'titles', NULL),
('delete', 'titles', NULL),
('update', 'titles', NULL),
('view', 'titles', NULL),
('create', 'titles_gallery', NULL),
('delete', 'titles_gallery', NULL),
('update', 'titles_gallery', NULL),
('view', 'titles_gallery', NULL),
('create', 'trading', NULL),
('delete', 'trading', NULL),
('manage', 'trading', NULL),
('update', 'trading', NULL),
('view', 'trading', NULL),
('create', 'tradings', NULL),
('delete', 'tradings', NULL),
('update', 'tradings', NULL),
('view', 'tradings', NULL),
('create', 'trains', NULL),
('delete', 'trains', NULL),
('update', 'trains', NULL),
('view', 'trains', NULL),
('create', 'universes', NULL),
('delete', 'universes', NULL),
('update', 'universes', NULL),
('view', 'universes', NULL),
('create', 'upgrades', NULL),
('delete', 'upgrades', NULL),
('update', 'upgrades', NULL),
('view', 'upgrades', NULL),
('create', 'user', NULL),
('delete', 'user', NULL),
('lock', 'user', NULL),
('update', 'user', NULL),
('view', 'user', NULL),
('create', 'user_achievements', NULL),
('delete', 'user_achievements', NULL),
('update', 'user_achievements', NULL),
('view', 'user_achievements', NULL),
('create', 'user_alchemies', NULL),
('delete', 'user_alchemies', NULL),
('update', 'user_alchemies', NULL),
('view', 'user_alchemies', NULL),
('create', 'user_animes', NULL),
('delete', 'user_animes', NULL),
('update', 'user_animes', NULL),
('view', 'user_animes', NULL),
('create', 'user_architectures', NULL),
('delete', 'user_architectures', NULL),
('update', 'user_architectures', NULL),
('view', 'user_architectures', NULL),
('create', 'user_archives', NULL),
('delete', 'user_archives', NULL),
('update', 'user_archives', NULL),
('view', 'user_archives', NULL),
('create', 'user_artifacts', NULL),
('delete', 'user_artifacts', NULL),
('update', 'user_artifacts', NULL),
('view', 'user_artifacts', NULL),
('create', 'user_artworks', NULL),
('delete', 'user_artworks', NULL),
('update', 'user_artworks', NULL),
('view', 'user_artworks', NULL),
('create', 'user_avatars', NULL),
('delete', 'user_avatars', NULL),
('update', 'user_avatars', NULL),
('view', 'user_avatars', NULL),
('create', 'user_badges', NULL),
('delete', 'user_badges', NULL),
('update', 'user_badges', NULL),
('view', 'user_badges', NULL),
('create', 'user_beverages', NULL),
('delete', 'user_beverages', NULL),
('update', 'user_beverages', NULL),
('view', 'user_beverages', NULL),
('create', 'user_books', NULL),
('delete', 'user_books', NULL),
('update', 'user_books', NULL),
('view', 'user_books', NULL),
('create', 'user_books_master', NULL),
('delete', 'user_books_master', NULL),
('update', 'user_books_master', NULL),
('view', 'user_books_master', NULL),
('create', 'user_books_rank', NULL),
('delete', 'user_books_rank', NULL),
('update', 'user_books_rank', NULL),
('view', 'user_books_rank', NULL),
('create', 'user_borders', NULL),
('delete', 'user_borders', NULL),
('update', 'user_borders', NULL),
('view', 'user_borders', NULL),
('create', 'user_buildings', NULL),
('delete', 'user_buildings', NULL),
('update', 'user_buildings', NULL),
('view', 'user_buildings', NULL),
('create', 'user_campaign', NULL),
('delete', 'user_campaign', NULL),
('update', 'user_campaign', NULL),
('view', 'user_campaign', NULL),
('create', 'user_card_admirals', NULL),
('delete', 'user_card_admirals', NULL),
('update', 'user_card_admirals', NULL),
('view', 'user_card_admirals', NULL),
('create', 'user_card_admirals_master', NULL),
('delete', 'user_card_admirals_master', NULL),
('update', 'user_card_admirals_master', NULL),
('view', 'user_card_admirals_master', NULL),
('create', 'user_card_admirals_rank', NULL),
('delete', 'user_card_admirals_rank', NULL),
('update', 'user_card_admirals_rank', NULL),
('view', 'user_card_admirals_rank', NULL),
('create', 'user_card_captains', NULL),
('delete', 'user_card_captains', NULL),
('update', 'user_card_captains', NULL),
('view', 'user_card_captains', NULL),
('create', 'user_card_captains_master', NULL),
('delete', 'user_card_captains_master', NULL),
('update', 'user_card_captains_master', NULL),
('view', 'user_card_captains_master', NULL),
('create', 'user_card_captains_rank', NULL),
('delete', 'user_card_captains_rank', NULL),
('update', 'user_card_captains_rank', NULL),
('view', 'user_card_captains_rank', NULL),
('create', 'user_card_colonels', NULL),
('delete', 'user_card_colonels', NULL),
('update', 'user_card_colonels', NULL),
('view', 'user_card_colonels', NULL),
('create', 'user_card_colonels_master', NULL),
('delete', 'user_card_colonels_master', NULL),
('update', 'user_card_colonels_master', NULL),
('view', 'user_card_colonels_master', NULL),
('create', 'user_card_colonels_rank', NULL),
('delete', 'user_card_colonels_rank', NULL),
('update', 'user_card_colonels_rank', NULL),
('view', 'user_card_colonels_rank', NULL),
('create', 'user_card_generals', NULL),
('delete', 'user_card_generals', NULL),
('update', 'user_card_generals', NULL),
('view', 'user_card_generals', NULL),
('create', 'user_card_generals_master', NULL),
('delete', 'user_card_generals_master', NULL),
('update', 'user_card_generals_master', NULL),
('view', 'user_card_generals_master', NULL),
('create', 'user_card_generals_rank', NULL),
('delete', 'user_card_generals_rank', NULL),
('update', 'user_card_generals_rank', NULL),
('view', 'user_card_generals_rank', NULL),
('create', 'user_card_heroes', NULL),
('delete', 'user_card_heroes', NULL),
('update', 'user_card_heroes', NULL),
('view', 'user_card_heroes', NULL),
('create', 'user_card_heroes_master', NULL),
('delete', 'user_card_heroes_master', NULL),
('update', 'user_card_heroes_master', NULL),
('view', 'user_card_heroes_master', NULL),
('create', 'user_card_heroes_rank', NULL),
('delete', 'user_card_heroes_rank', NULL),
('update', 'user_card_heroes_rank', NULL),
('view', 'user_card_heroes_rank', NULL),
('create', 'user_card_lives', NULL),
('delete', 'user_card_lives', NULL),
('update', 'user_card_lives', NULL),
('view', 'user_card_lives', NULL),
('create', 'user_card_militaries', NULL),
('delete', 'user_card_militaries', NULL),
('update', 'user_card_militaries', NULL),
('view', 'user_card_militaries', NULL),
('create', 'user_card_militaries_master', NULL),
('delete', 'user_card_militaries_master', NULL),
('update', 'user_card_militaries_master', NULL),
('view', 'user_card_militaries_master', NULL),
('create', 'user_card_militaries_rank', NULL),
('delete', 'user_card_militaries_rank', NULL),
('update', 'user_card_militaries_rank', NULL),
('view', 'user_card_militaries_rank', NULL),
('create', 'user_card_monsters', NULL),
('delete', 'user_card_monsters', NULL),
('update', 'user_card_monsters', NULL),
('view', 'user_card_monsters', NULL),
('create', 'user_card_monsters_master', NULL);

INSERT IGNORE INTO `permissions` (`code`, `module`, `description`) VALUES
('delete', 'user_card_monsters_master', NULL),
('update', 'user_card_monsters_master', NULL),
('view', 'user_card_monsters_master', NULL),
('create', 'user_card_monsters_rank', NULL),
('delete', 'user_card_monsters_rank', NULL),
('update', 'user_card_monsters_rank', NULL),
('view', 'user_card_monsters_rank', NULL),
('create', 'user_card_soldiers', NULL),
('delete', 'user_card_soldiers', NULL),
('update', 'user_card_soldiers', NULL),
('view', 'user_card_soldiers', NULL),
('create', 'user_card_soldiers_master', NULL),
('delete', 'user_card_soldiers_master', NULL),
('update', 'user_card_soldiers_master', NULL),
('view', 'user_card_soldiers_master', NULL),
('create', 'user_card_soldiers_rank', NULL),
('delete', 'user_card_soldiers_rank', NULL),
('update', 'user_card_soldiers_rank', NULL),
('view', 'user_card_soldiers_rank', NULL),
('create', 'user_card_spells', NULL),
('delete', 'user_card_spells', NULL),
('update', 'user_card_spells', NULL),
('view', 'user_card_spells', NULL),
('create', 'user_card_spells_master', NULL),
('delete', 'user_card_spells_master', NULL),
('update', 'user_card_spells_master', NULL),
('view', 'user_card_spells_master', NULL),
('create', 'user_card_spells_rank', NULL),
('delete', 'user_card_spells_rank', NULL),
('update', 'user_card_spells_rank', NULL),
('view', 'user_card_spells_rank', NULL),
('create', 'user_collaboration_equipments', NULL),
('delete', 'user_collaboration_equipments', NULL),
('update', 'user_collaboration_equipments', NULL),
('view', 'user_collaboration_equipments', NULL),
('create', 'user_collaborations', NULL),
('delete', 'user_collaborations', NULL),
('update', 'user_collaborations', NULL),
('view', 'user_collaborations', NULL),
('create', 'user_cores', NULL),
('delete', 'user_cores', NULL),
('update', 'user_cores', NULL),
('view', 'user_cores', NULL),
('create', 'user_cosmic_imprints', NULL),
('delete', 'user_cosmic_imprints', NULL),
('update', 'user_cosmic_imprints', NULL),
('view', 'user_cosmic_imprints', NULL),
('create', 'user_currencies', NULL),
('delete', 'user_currencies', NULL),
('update', 'user_currencies', NULL),
('view', 'user_currencies', NULL),
('create', 'user_daily_checkin', NULL),
('delete', 'user_daily_checkin', NULL),
('update', 'user_daily_checkin', NULL),
('view', 'user_daily_checkin', NULL),
('create', 'user_emojis', NULL),
('delete', 'user_emojis', NULL),
('update', 'user_emojis', NULL),
('view', 'user_emojis', NULL),
('create', 'user_equipments', NULL),
('delete', 'user_equipments', NULL),
('update', 'user_equipments', NULL),
('view', 'user_equipments', NULL),
('create', 'user_equipments_rank', NULL),
('delete', 'user_equipments_rank', NULL),
('update', 'user_equipments_rank', NULL),
('view', 'user_equipments_rank', NULL),
('create', 'user_fashions', NULL),
('delete', 'user_fashions', NULL),
('update', 'user_fashions', NULL),
('view', 'user_fashions', NULL),
('create', 'user_foods', NULL),
('delete', 'user_foods', NULL),
('update', 'user_foods', NULL),
('view', 'user_foods', NULL),
('create', 'user_forges', NULL),
('delete', 'user_forges', NULL),
('update', 'user_forges', NULL),
('view', 'user_forges', NULL),
('create', 'user_furnitures', NULL),
('delete', 'user_furnitures', NULL),
('update', 'user_furnitures', NULL),
('view', 'user_furnitures', NULL),
('create', 'user_game_item_catalog', NULL),
('delete', 'user_game_item_catalog', NULL),
('update', 'user_game_item_catalog', NULL),
('view', 'user_game_item_catalog', NULL),
('create', 'user_gear_equipment', NULL),
('delete', 'user_gear_equipment', NULL),
('update', 'user_gear_equipment', NULL),
('view', 'user_gear_equipment', NULL),
('create', 'user_hicas', NULL),
('delete', 'user_hicas', NULL),
('update', 'user_hicas', NULL),
('view', 'user_hicas', NULL),
('create', 'user_hicbs', NULL),
('delete', 'user_hicbs', NULL),
('update', 'user_hicbs', NULL),
('view', 'user_hicbs', NULL),
('create', 'user_hidcs', NULL),
('delete', 'user_hidcs', NULL),
('update', 'user_hidcs', NULL),
('view', 'user_hidcs', NULL),
('create', 'user_hiens', NULL),
('delete', 'user_hiens', NULL),
('update', 'user_hiens', NULL),
('view', 'user_hiens', NULL),
('create', 'user_hihns', NULL),
('delete', 'user_hihns', NULL),
('update', 'user_hihns', NULL),
('view', 'user_hihns', NULL),
('create', 'user_hiins', NULL),
('delete', 'user_hiins', NULL),
('update', 'user_hiins', NULL),
('view', 'user_hiins', NULL),
('create', 'user_hirns', NULL),
('delete', 'user_hirns', NULL),
('update', 'user_hirns', NULL),
('view', 'user_hirns', NULL),
('create', 'user_hisns', NULL),
('delete', 'user_hisns', NULL),
('update', 'user_hisns', NULL),
('view', 'user_hisns', NULL),
('create', 'user_hitns', NULL),
('delete', 'user_hitns', NULL),
('update', 'user_hitns', NULL),
('view', 'user_hitns', NULL),
('create', 'user_items', NULL),
('delete', 'user_items', NULL),
('update', 'user_items', NULL),
('view', 'user_items', NULL),
('create', 'user_magic_formation_circles', NULL),
('delete', 'user_magic_formation_circles', NULL),
('update', 'user_magic_formation_circles', NULL),
('view', 'user_magic_formation_circles', NULL),
('create', 'user_mails', NULL),
('delete', 'user_mails', NULL),
('update', 'user_mails', NULL),
('view', 'user_mails', NULL),
('create', 'user_master_board', NULL),
('delete', 'user_master_board', NULL),
('update', 'user_master_board', NULL),
('view', 'user_master_board', NULL),
('create', 'user_masters', NULL),
('delete', 'user_masters', NULL),
('update', 'user_masters', NULL),
('view', 'user_masters', NULL),
('create', 'user_mecha_beasts', NULL),
('delete', 'user_mecha_beasts', NULL),
('update', 'user_mecha_beasts', NULL),
('view', 'user_mecha_beasts', NULL),
('create', 'user_medals', NULL),
('delete', 'user_medals', NULL),
('update', 'user_medals', NULL),
('view', 'user_medals', NULL),
('create', 'user_modules', NULL),
('delete', 'user_modules', NULL),
('update', 'user_modules', NULL),
('view', 'user_modules', NULL),
('create', 'user_outfits', NULL),
('delete', 'user_outfits', NULL),
('update', 'user_outfits', NULL),
('view', 'user_outfits', NULL),
('create', 'user_path_of_lord_imprints', NULL),
('delete', 'user_path_of_lord_imprints', NULL),
('update', 'user_path_of_lord_imprints', NULL),
('view', 'user_path_of_lord_imprints', NULL),
('create', 'user_pets', NULL),
('delete', 'user_pets', NULL),
('update', 'user_pets', NULL),
('view', 'user_pets', NULL),
('create', 'user_pets_master', NULL),
('delete', 'user_pets_master', NULL),
('update', 'user_pets_master', NULL),
('view', 'user_pets_master', NULL),
('create', 'user_pets_rank', NULL),
('delete', 'user_pets_rank', NULL),
('update', 'user_pets_rank', NULL),
('view', 'user_pets_rank', NULL),
('create', 'user_plants', NULL),
('delete', 'user_plants', NULL),
('update', 'user_plants', NULL),
('view', 'user_plants', NULL),
('create', 'user_powers', NULL),
('delete', 'user_powers', NULL),
('update', 'user_powers', NULL),
('view', 'user_powers', NULL),
('create', 'user_primordial_imprints', NULL),
('delete', 'user_primordial_imprints', NULL),
('update', 'user_primordial_imprints', NULL),
('view', 'user_primordial_imprints', NULL),
('create', 'user_puppets', NULL),
('delete', 'user_puppets', NULL),
('update', 'user_puppets', NULL),
('view', 'user_puppets', NULL),
('create', 'user_ranks', NULL),
('delete', 'user_ranks', NULL),
('update', 'user_ranks', NULL),
('view', 'user_ranks', NULL),
('create', 'user_relics', NULL),
('delete', 'user_relics', NULL),
('update', 'user_relics', NULL),
('view', 'user_relics', NULL),
('create', 'user_researchs', NULL),
('delete', 'user_researchs', NULL),
('update', 'user_researchs', NULL),
('view', 'user_researchs', NULL),
('create', 'user_robots', NULL),
('delete', 'user_robots', NULL),
('update', 'user_robots', NULL),
('view', 'user_robots', NULL),
('create', 'user_runes', NULL),
('delete', 'user_runes', NULL),
('update', 'user_runes', NULL),
('view', 'user_runes', NULL),
('create', 'user_science_fictions', NULL),
('delete', 'user_science_fictions', NULL),
('update', 'user_science_fictions', NULL),
('view', 'user_science_fictions', NULL),
('create', 'user_settings', NULL),
('delete', 'user_settings', NULL),
('update', 'user_settings', NULL),
('view', 'user_settings', NULL),
('create', 'user_shop_purchase', NULL),
('delete', 'user_shop_purchase', NULL),
('update', 'user_shop_purchase', NULL),
('view', 'user_shop_purchase', NULL),
('create', 'user_skills', NULL),
('delete', 'user_skills', NULL),
('update', 'user_skills', NULL),
('view', 'user_skills', NULL),
('create', 'user_spirit_beasts', NULL),
('delete', 'user_spirit_beasts', NULL),
('update', 'user_spirit_beasts', NULL),
('view', 'user_spirit_beasts', NULL),
('create', 'user_spirit_cards', NULL),
('delete', 'user_spirit_cards', NULL),
('update', 'user_spirit_cards', NULL),
('view', 'user_spirit_cards', NULL),
('create', 'user_sswns', NULL),
('delete', 'user_sswns', NULL),
('update', 'user_sswns', NULL),
('view', 'user_sswns', NULL),
('create', 'user_symbols', NULL),
('delete', 'user_symbols', NULL),
('update', 'user_symbols', NULL),
('view', 'user_symbols', NULL),
('create', 'user_talismans', NULL),
('delete', 'user_talismans', NULL),
('update', 'user_talismans', NULL);

INSERT IGNORE INTO `permissions` (`code`, `module`, `description`) VALUES
('view', 'user_talismans', NULL),
('create', 'user_technologies', NULL),
('delete', 'user_technologies', NULL),
('update', 'user_technologies', NULL),
('view', 'user_technologies', NULL),
('create', 'user_titles', NULL),
('delete', 'user_titles', NULL),
('update', 'user_titles', NULL),
('view', 'user_titles', NULL),
('create', 'user_universes', NULL),
('delete', 'user_universes', NULL),
('update', 'user_universes', NULL),
('view', 'user_universes', NULL),
('create', 'user_upgrades', NULL),
('delete', 'user_upgrades', NULL),
('update', 'user_upgrades', NULL),
('view', 'user_upgrades', NULL),
('create', 'user_vehicles', NULL),
('delete', 'user_vehicles', NULL),
('update', 'user_vehicles', NULL),
('view', 'user_vehicles', NULL),
('create', 'user_weapons', NULL),
('delete', 'user_weapons', NULL),
('update', 'user_weapons', NULL),
('view', 'user_weapons', NULL),
('create', 'vehicles', NULL),
('delete', 'vehicles', NULL),
('update', 'vehicles', NULL),
('view', 'vehicles', NULL),
('create', 'vehicles_gallery', NULL),
('delete', 'vehicles_gallery', NULL),
('update', 'vehicles_gallery', NULL),
('view', 'vehicles_gallery', NULL),
('create', 'weapons', NULL),
('delete', 'weapons', NULL),
('update', 'weapons', NULL),
('view', 'weapons', NULL),
('create', 'weapons_gallery', NULL),
('delete', 'weapons_gallery', NULL),
('update', 'weapons_gallery', NULL),
('view', 'weapons_gallery', NULL),
('create', 'worlds', NULL),
('delete', 'worlds', NULL),
('update', 'worlds', NULL),
('view', 'worlds', NULL);



-- Role grants mirror the role definitions in Game.Core.Permissions.Roles.

INSERT IGNORE INTO `role_permissions` (`role_id`, `permission_id`)
SELECT r.`id`, p.`id`
FROM `roles` r
CROSS JOIN `permissions` p
WHERE r.name = 'super_admin'
   OR (r.name = 'admin' AND NOT ((p.module = 'role') OR (p.module = 'staff') OR (p.module = 'system' AND p.code = 'manage')))
   OR (r.name = 'developer' AND ((p.module = 'audit' AND p.code = 'view')
            OR (p.module = 'dashboard' AND p.code = 'view')
            OR (p.module = 'report' AND p.code IN ('export', 'view'))
            OR (p.module = 'settings' AND p.code IN ('manage', 'view'))
            OR (p.module = 'system' AND p.code IN ('manage', 'view'))))
   OR (r.name = 'game_master' AND ((p.module = 'achievements' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'achievements_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'alchemies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'alchemies_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'animes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'architectures' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'architectures_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'archives' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'artifacts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'artifacts_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'artworks' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'artworks_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'avatars' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'avatars_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'badges' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'badges_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'beverages' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'beverages_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'books' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'books_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'borders' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'borders_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'buildings' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'buildings_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_admirals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_admirals_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_captains' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_captains_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_colonels' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_colonels_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_generals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_generals_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_heroes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_heroes_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_lives' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_lives_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_militaries' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_militaries_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_monsters' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_monsters_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_soldiers' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_soldiers_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_spells' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_spells_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'collaboration_equipments' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'collaboration_equipments_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'collaborations' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'collaborations_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'cores' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'cores_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'cosmic_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'currencies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'emojis' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'emojis_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'equipments' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'equipments_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'fashions' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'fashions_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'foods' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'foods_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'forges' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'forges_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'furnitures' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'furnitures_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hicas' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hicbs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hidcs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hiens' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hihns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hiins' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hirns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hisns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'hitns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'inventory' AND p.code IN ('grant', 'manage', 'remove', 'view'))
            OR (p.module = 'items' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'magic_formation_circles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'magic_formation_circles_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'masters' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'mecha_beasts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'mecha_beasts_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'medals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'medals_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'modules' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'outfits' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'outfits_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'path_of_lord_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'pets' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'pets_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'plants' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'plants_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'primordial_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'puppets' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'puppets_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'ranks' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'relics' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'relics_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'researchs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'robots' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'robots_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'runes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'runes_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'science_fictions' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'skills' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'skills_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'spirit_beasts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'spirit_beasts_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'spirit_cards' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'spirit_cards_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'sswns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'symbols' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'symbols_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'talismans' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'talismans_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'technologies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'technologies_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'titles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'titles_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'universes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'upgrades' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user' AND p.code IN ('create', 'delete', 'lock', 'update', 'view'))
            OR (p.module = 'user_achievements' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_alchemies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_animes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_architectures' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_archives' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_artifacts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_artworks' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_avatars' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_badges' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_beverages' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_books' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_borders' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_buildings' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_admirals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_captains' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_colonels' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_generals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_heroes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_lives' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_militaries' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_monsters' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_soldiers' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_spells' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_collaboration_equipments' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_collaborations' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_cores' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_cosmic_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_currencies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_emojis' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_equipments' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_fashions' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_foods' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_forges' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_furnitures' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hicas' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hicbs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hidcs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hiens' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hihns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hiins' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hirns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hisns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hitns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_items' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_magic_formation_circles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_masters' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_mecha_beasts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_medals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_modules' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_outfits' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_path_of_lord_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_pets' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_plants' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_primordial_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_puppets' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_ranks' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_relics' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_researchs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_robots' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_runes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_science_fictions' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_skills' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_spirit_beasts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_spirit_cards' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_sswns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_symbols' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_talismans' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_technologies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_titles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_universes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_upgrades' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_vehicles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_weapons' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'vehicles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'vehicles_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'weapons' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'weapons_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))))
   OR (r.name = 'moderator' AND ((p.module = 'chat' AND p.code IN ('delete', 'moderate', 'send', 'view'))
            OR (p.module = 'guild' AND p.code IN ('create', 'delete', 'manage', 'update', 'view'))))
   OR (r.name = 'support' AND ((p.module = 'chat' AND p.code = 'view')
            OR (p.module = 'currency' AND p.code = 'view')
            OR (p.module = 'inventory' AND p.code = 'view')
            OR (p.module = 'membership' AND p.code = 'view')
            OR (p.module = 'user' AND p.code = 'view')))
   OR (r.name = 'player' AND ((p.module = 'achievements' AND p.code = 'view')
            OR (p.module = 'achievements_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'alchemies' AND p.code = 'view')
            OR (p.module = 'alchemies_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'anime_stats' AND p.code = 'view')
            OR (p.module = 'animes' AND p.code = 'view')
            OR (p.module = 'architectures' AND p.code = 'view')
            OR (p.module = 'architectures_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'archives' AND p.code = 'view')
            OR (p.module = 'arena' AND p.code = 'view')
            OR (p.module = 'artifacts' AND p.code = 'view')
            OR (p.module = 'artifacts_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'artworks' AND p.code = 'view')
            OR (p.module = 'artworks_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'avatars' AND p.code = 'view')
            OR (p.module = 'avatars_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'badges' AND p.code = 'view')
            OR (p.module = 'badges_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'bases' AND p.code = 'view')
            OR (p.module = 'beverages' AND p.code = 'view')
            OR (p.module = 'beverages_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'books' AND p.code = 'view')
            OR (p.module = 'books_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'borders' AND p.code = 'view')
            OR (p.module = 'borders_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'buildings' AND p.code = 'view')
            OR (p.module = 'buildings_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_admirals' AND p.code = 'view')
            OR (p.module = 'card_admirals_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_captains' AND p.code = 'view')
            OR (p.module = 'card_captains_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_colonels' AND p.code = 'view')
            OR (p.module = 'card_colonels_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_generals' AND p.code = 'view')
            OR (p.module = 'card_generals_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_heroes' AND p.code = 'view')
            OR (p.module = 'card_heroes_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_lives' AND p.code = 'view')
            OR (p.module = 'card_lives_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_militaries' AND p.code = 'view')
            OR (p.module = 'card_militaries_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_monsters' AND p.code = 'view')
            OR (p.module = 'card_monsters_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_soldiers' AND p.code = 'view')
            OR (p.module = 'card_soldiers_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'card_spells' AND p.code = 'view')
            OR (p.module = 'card_spells_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'chat' AND p.code IN ('send', 'view'))
            OR (p.module = 'cities' AND p.code = 'view')
            OR (p.module = 'collaboration_equipments' AND p.code = 'view')
            OR (p.module = 'collaboration_equipments_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'collaborations' AND p.code = 'view')
            OR (p.module = 'collaborations_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'cores' AND p.code = 'view')
            OR (p.module = 'cores_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'cosmic_imprints' AND p.code = 'view')
            OR (p.module = 'currencies' AND p.code = 'view')
            OR (p.module = 'currency' AND p.code = 'view')
            OR (p.module = 'daily_checkin' AND p.code = 'view')
            OR (p.module = 'emojis' AND p.code = 'view')
            OR (p.module = 'emojis_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'employees' AND p.code = 'view')
            OR (p.module = 'equipment_type' AND p.code = 'view')
            OR (p.module = 'equipments' AND p.code = 'view')
            OR (p.module = 'equipments_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'fashions' AND p.code = 'view')
            OR (p.module = 'fashions_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'features' AND p.code = 'view')
            OR (p.module = 'foods' AND p.code = 'view')
            OR (p.module = 'foods_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'forges' AND p.code = 'view')
            OR (p.module = 'forges_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'friend' AND p.code IN ('manage', 'view'))
            OR (p.module = 'furnitures' AND p.code = 'view')
            OR (p.module = 'furnitures_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'game_config' AND p.code = 'view')
            OR (p.module = 'game_growth_config' AND p.code = 'view')
            OR (p.module = 'game_item_catalog' AND p.code = 'view')
            OR (p.module = 'guild' AND p.code = 'view')
            OR (p.module = 'hicas' AND p.code = 'view')
            OR (p.module = 'hicbs' AND p.code = 'view')
            OR (p.module = 'hidcs' AND p.code = 'view')
            OR (p.module = 'hiens' AND p.code = 'view')
            OR (p.module = 'hihns' AND p.code = 'view')
            OR (p.module = 'hiins' AND p.code = 'view')
            OR (p.module = 'hirns' AND p.code = 'view')
            OR (p.module = 'hisns' AND p.code = 'view')
            OR (p.module = 'hitns' AND p.code = 'view')
            OR (p.module = 'inventory' AND p.code = 'view')
            OR (p.module = 'items' AND p.code = 'view')
            OR (p.module = 'magic_formation_circles' AND p.code = 'view')
            OR (p.module = 'magic_formation_circles_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'mail' AND p.code = 'view')
            OR (p.module = 'mails' AND p.code = 'view')
            OR (p.module = 'master_board' AND p.code = 'view')
            OR (p.module = 'masters' AND p.code = 'view')
            OR (p.module = 'mecha_beasts' AND p.code = 'view')
            OR (p.module = 'mecha_beasts_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'medals' AND p.code = 'view')
            OR (p.module = 'medals_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'membership' AND p.code = 'view')
            OR (p.module = 'modules' AND p.code = 'view')
            OR (p.module = 'outfits' AND p.code = 'view')
            OR (p.module = 'outfits_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'path_of_lord_imprints' AND p.code = 'view')
            OR (p.module = 'patterns' AND p.code = 'view')
            OR (p.module = 'payment' AND p.code = 'view')
            OR (p.module = 'pets' AND p.code = 'view')
            OR (p.module = 'pets_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'plants' AND p.code = 'view')
            OR (p.module = 'plants_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'primordial_imprints' AND p.code = 'view')
            OR (p.module = 'puppets' AND p.code = 'view')
            OR (p.module = 'puppets_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'ranks' AND p.code = 'view')
            OR (p.module = 'recipe' AND p.code = 'view')
            OR (p.module = 'relics' AND p.code = 'view')
            OR (p.module = 'relics_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'researchs' AND p.code = 'view')
            OR (p.module = 'robots' AND p.code = 'view')
            OR (p.module = 'robots_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'runes' AND p.code = 'view')
            OR (p.module = 'runes_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'science_fictions' AND p.code = 'view')
            OR (p.module = 'shop' AND p.code = 'view')
            OR (p.module = 'shops' AND p.code = 'view')
            OR (p.module = 'skills' AND p.code = 'view')
            OR (p.module = 'skills_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'spirit_beasts' AND p.code = 'view')
            OR (p.module = 'spirit_beasts_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'spirit_cards' AND p.code = 'view')
            OR (p.module = 'spirit_cards_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'sswns' AND p.code = 'view')
            OR (p.module = 'symbols' AND p.code = 'view')
            OR (p.module = 'symbols_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'talismans' AND p.code = 'view')
            OR (p.module = 'talismans_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'teams' AND p.code = 'view')
            OR (p.module = 'technologies' AND p.code = 'view')
            OR (p.module = 'technologies_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'titles' AND p.code = 'view')
            OR (p.module = 'titles_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'trading' AND p.code = 'view')
            OR (p.module = 'tradings' AND p.code = 'view')
            OR (p.module = 'trains' AND p.code = 'view')
            OR (p.module = 'universes' AND p.code = 'view')
            OR (p.module = 'upgrades' AND p.code = 'view')
            OR (p.module = 'user' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_achievements' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_alchemies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_animes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_architectures' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_archives' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_artifacts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_artworks' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_avatars' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_badges' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_beverages' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_books' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_books_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_books_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_borders' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_buildings' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_campaign' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_admirals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_admirals_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_admirals_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_captains' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_captains_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_captains_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_colonels' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_colonels_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_colonels_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_generals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_generals_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_generals_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_heroes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_heroes_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_heroes_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_lives' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_militaries' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_militaries_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_militaries_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_monsters' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_monsters_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_monsters_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_soldiers' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_soldiers_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_soldiers_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_spells' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_spells_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_card_spells_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_collaboration_equipments' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_collaborations' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_cores' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_cosmic_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_currencies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_daily_checkin' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_emojis' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_equipments' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_equipments_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_fashions' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_foods' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_forges' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_furnitures' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_game_item_catalog' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_gear_equipment' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hicas' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hicbs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hidcs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hiens' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hihns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hiins' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hirns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hisns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_hitns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_items' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_magic_formation_circles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_mails' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_master_board' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_masters' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_mecha_beasts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_medals' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_modules' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_outfits' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_path_of_lord_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_pets' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_pets_master' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_pets_rank' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_plants' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_powers' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_primordial_imprints' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_puppets' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_ranks' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_relics' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_researchs' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_robots' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_runes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_science_fictions' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_settings' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_shop_purchase' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_skills' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_spirit_beasts' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_spirit_cards' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_sswns' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_symbols' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_talismans' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_technologies' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_titles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_universes' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_upgrades' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_vehicles' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'user_weapons' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'vehicles' AND p.code = 'view')
            OR (p.module = 'vehicles_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'weapons' AND p.code = 'view')
            OR (p.module = 'weapons_gallery' AND p.code IN ('create', 'delete', 'update', 'view'))
            OR (p.module = 'worlds' AND p.code = 'view')));



-- Static top-level inserts from alphaDatabase.sql, preserving source order.

INSERT INTO rarity (id, name, value, description) VALUES
(1, 'SR', 2, ''),
(2, 'SSR', 5, ''),
(3, 'UR', 10, ''),
(4, 'UR_PLUS', 13, ''),
(5, 'LG', 15, ''),
(6, 'LG_PLUS', 20, ''),
(7, 'MR', 25, ''),
(8, 'MR_PLUS', 30, ''),
(9, 'SP', 35, ''),
(10, 'SP_PLUS', 40, ''),
(11, 'SSP', 45, ''),
(12, 'SSP_PLUS', 50, ''),
(13, 'SRP', 55, ''),
(14, 'SRP_PLUS', 60, ''),
(15, 'SUP', 65, ''),
(16, 'SUP_PLUS', 70, ''),
(17, 'SLG', 75, ''),
(18, 'SLG_PLUS', 80, '');

INSERT INTO patterns (id, name, cell_number) VALUES ('1P', '1_Single_Target',1);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('1P-1', '1P', 0, 0, TRUE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P1', '2_Cells_North',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P1-1', '2P1', 0, 0, TRUE), 
('2P1-2', '2P1', 0, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P2', '2_Cells_South',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P2-1', '2P2', 0, 0, TRUE), 
('2P2-2', '2P2', 0, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P3', '2_Cells_East',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P3-1', '2P3', 0, 0, TRUE), 
('2P3-2', '2P3', 1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P4', '2_Cells_West',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P4-1', '2P4', -1, 0, FALSE), -- Đã sửa id đồng bộ với logic gốc
('2P4-2', '2P4', 0, 0, TRUE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P5', '2_Cells_North_East',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P5-1', '2P5', 0, 0, TRUE), 
('2P5-2', '2P5', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P6', '2_Cells_North_West',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P6-1', '2P6', 0, 0, TRUE), 
('2P6-2', '2P6', -1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P7', '2_Cells_South_East',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P7-1', '2P7', 0, 0, TRUE), 
('2P7-2', '2P7', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P8', '2_Cells_South_West',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P8-1', '2P8', 0, 0, TRUE), 
('2P8-2', '2P8', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P9', '2_Cells_Far_North',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P9-1', '2P9', 0, 0, TRUE), 
('2P9-2', '2P9', 0, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P10', '2_Cells_Far_South',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P10-1', '2P10', 0, 0, TRUE), 
('2P10-2', '2P10', 0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P11', '2_Cells_Far_East',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P11-1', '2P11', 0, 0, TRUE), 
('2P11-2', '2P11', 2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('2P12', '2_Cells_Far_West',2);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('2P12-1', '2P12', 0, 0, TRUE), 
('2P12-2', '2P12', -2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P1', '3_Cells_Line_North',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P1-1', '3P1', 0, 0, TRUE), 
('3P1-2', '3P1', 0, 1, FALSE), 
('3P1-3', '3P1', 0, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P2', '3_Cells_Line_South',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P2-1', '3P2', 0, 0, TRUE), 
('3P2-2', '3P2', 0, -1, FALSE), 
('3P2-3', '3P2', 0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P3', '3_Cells_Line_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P3-1', '3P3', 0, 0, TRUE), 
('3P3-2', '3P3', 1, 0, FALSE), 
('3P3-3', '3P3', 2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P4', '3_Cells_Line_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P4-1', '3P4', 0, 0, TRUE), 
('3P4-2', '3P4', -1, 0, FALSE), 
('3P4-3', '3P4', -2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P5', '3_Cells_Diagonal_North_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P5-1', '3P5', 0, 0, TRUE), 
('3P5-2', '3P5', 1, 1, FALSE), 
('3P5-3', '3P5', 2, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P6', '3_Cells_Diagonal_North_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P6-1', '3P6', 0, 0, TRUE), 
('3P6-2', '3P6', -1, 1, FALSE), 
('3P6-3', '3P6', -2, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P7', '3_Cells_Diagonal_South_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P7-1', '3P7', 0, 0, TRUE), 
('3P7-2', '3P7', 1, -1, FALSE), 
('3P7-3', '3P7', 2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P8', '3_Cells_Diagonal_South_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P8-1', '3P8', 0, 0, TRUE), 
('3P8-2', '3P8', -1, -1, FALSE), 
('3P8-3', '3P8', -2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P9', '3_Cells_Row_Center',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P9-1', '3P9', 0, 0, TRUE), 
('3P9-2', '3P9', -1, 0, FALSE), 
('3P9-3', '3P9', 1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P10', '3_Cells_Column_Center',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P10-1', '3P10', 0, 0, TRUE), 
('3P10-2', '3P10', 0, 1, FALSE), 
('3P10-3', '3P10', 0, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P11', '3_Cells_L_North_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P11-1', '3P11', 0, 0, TRUE), 
('3P11-2', '3P11', 0, 1, FALSE), 
('3P11-3', '3P11', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P12', '3_Cells_L_North_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P12-1', '3P12', 0, 0, TRUE), 
('3P12-2', '3P12', 0, 1, FALSE), 
('3P12-3', '3P12', -1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P13', '3_Cells_L_South_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P13-1', '3P13', 0, 0, TRUE), 
('3P13-2', '3P13', 0, -1, FALSE), 
('3P13-3', '3P13', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P14', '3_Cells_L_South_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P14-1', '3P14', 0, 0, TRUE), 
('3P14-2', '3P14', 0, -1, FALSE), 
('3P14-3', '3P14', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P15', '3_Cells_Far_Column',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P15-1', '3P15', 0, 0, TRUE), 
('3P15-2', '3P15', 0, 2, FALSE), 
('3P15-3', '3P15', 0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P16', '3_Cells_Far_Row',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P16-1', '3P16', 0, 0, TRUE), 
('3P16-2', '3P16', 2, 0, FALSE), 
('3P16-3', '3P16', -2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P17', '3_Cells_L_Horizontal_North_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P17-1', '3P17', 0, 0, TRUE), 
('3P17-2', '3P17', 1, 0, FALSE), 
('3P17-3', '3P17', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P18', '3_Cells_L_Horizontal_North_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P18-1', '3P18', 0, 0, TRUE), 
('3P18-2', '3P18', -1, 0, FALSE), 
('3P18-3', '3P18', -1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P19', '3_Cells_L_Horizontal_South_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P19-1', '3P19', 0, 0, TRUE), 
('3P19-2', '3P19', 1, 0, FALSE), 
('3P19-3', '3P19', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P20', '3_Cells_L_Horizontal_South_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P20-1', '3P20', 0, 0, TRUE), 
('3P20-2', '3P20', -1, 0, FALSE), 
('3P20-3', '3P20', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P21', '3_Cells_Far_Line_North',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P21-1', '3P21', 0, 0, TRUE), 
('3P21-2', '3P21', 0, 2, FALSE), 
('3P21-3', '3P21', 0, 4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P22', '3_Cells_Far_Line_South',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P22-1', '3P22', 0, 0, TRUE), 
('3P22-2', '3P22', 0, -2, FALSE), 
('3P22-3', '3P22', 0, -4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P23', '3_Cells_Far_Line_East',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P23-1', '3P23', 0, 0, TRUE), 
('3P23-2', '3P23', 2, 0, FALSE), 
('3P23-3', '3P23', 4, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P24', '3_Cells_Far_Line_West',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P24-1', '3P24', 0, 0, TRUE), 
('3P24-2', '3P24', -2, 0, FALSE), 
('3P24-3', '3P24', -4, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P25', '3_Cells_Diagonal_Center_NE_SW',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P25-1', '3P25', 0, 0, TRUE), 
('3P25-2', '3P25', 1, 1, FALSE), 
('3P25-3', '3P25', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P26', '3_Cells_Diagonal_Center_NW_SE',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P26-1', '3P26', 0, 0, TRUE), 
('3P26-2', '3P26', -1, 1, FALSE), 
('3P26-3', '3P26', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P27', '3_Cells_Far_Diagonal_Center_NE_SW',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P27-1', '3P27', 0, 0, TRUE), 
('3P27-2', '3P27', 2, 2, FALSE), 
('3P27-3', '3P27', -2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('3P28', '3_Cells_Far_Diagonal_Center_NW_SE',3);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('3P28-1', '3P28', 0, 0, TRUE), 
('3P28-2', '3P28', -2, 2, FALSE), 
('3P28-3', '3P28', 2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P1', '4_Cells_Line_North',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P1-1', '4P1', 0, 0, TRUE), 
('4P1-2', '4P1', 0, 1, FALSE), 
('4P1-3', '4P1', 0, 2, FALSE),
('4P1-4', '4P1', 0, 3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P2', '4_Cells_Line_South',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P2-1', '4P2', 0, 0, TRUE), 
('4P2-2', '4P2', 0, -1, FALSE), 
('4P2-3', '4P2', 0, -2, FALSE),
('4P2-4', '4P2', 0, -3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P3', '4_Cells_Line_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P3-1', '4P3', 0, 0, TRUE), 
('4P3-2', '4P3', 1, 0, FALSE), 
('4P3-3', '4P3', 2, 0, FALSE),
('4P3-4', '4P3', 3, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P4', '4_Cells_Line_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P4-1', '4P4', 0, 0, TRUE), 
('4P4-2', '4P4', -1, 0, FALSE), 
('4P4-3', '4P4', -2, 0, FALSE),
('4P4-4', '4P4', -3, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P5', '4_Cells_Diagonal_North_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P5-1', '4P5', 0, 0, TRUE), 
('4P5-2', '4P5', 1, 1, FALSE), 
('4P5-3', '4P5', 2, 2, FALSE),
('4P5-4', '4P5', 3, 3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P6', '4_Cells_Diagonal_North_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P6-1', '4P6', 0, 0, TRUE), 
('4P6-2', '4P6', -1, 1, FALSE), 
('4P6-3', '4P6', -2, 2, FALSE),
('4P6-4', '4P6', -3, 3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P7', '4_Cells_Diagonal_South_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P7-1', '4P7', 0, 0, TRUE), 
('4P7-2', '4P7', 1, -1, FALSE), 
('4P7-3', '4P7', 2, -2, FALSE),
('4P7-4', '4P7', 3, -3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P8', '4_Cells_Diagonal_South_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P8-1', '4P8', 0, 0, TRUE), 
('4P8-2', '4P8', -1, -1, FALSE), 
('4P8-3', '4P8', -2, -2, FALSE),
('4P8-4', '4P8', -3, -3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P9', '4_Cells_Square_North_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P9-1', '4P9', 0, 0, TRUE), 
('4P9-2', '4P9', 0, 1, FALSE), 
('4P9-3', '4P9', 1, 0, FALSE),
('4P9-4', '4P9', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P10', '4_Cells_Square_North_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P10-1', '4P10', 0, 0, TRUE), 
('4P10-2', '4P10', 0, 1, FALSE), 
('4P10-3', '4P10', -1, 0, FALSE),
('4P10-4', '4P10', -1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P11', '4_Cells_Square_South_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P11-1', '4P11', 0, 0, TRUE), 
('4P11-2', '4P11', 0, -1, FALSE), 
('4P11-3', '4P11', 1, 0, FALSE),
('4P11-4', '4P11', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P12', '4_Cells_Square_South_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P12-1', '4P12', 0, 0, TRUE), 
('4P12-2', '4P12', 0, -1, FALSE), 
('4P12-3', '4P12', -1, 0, FALSE),
('4P12-4', '4P12', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P13', '4_Cells_T_Shape_North',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P13-1', '4P13', 0, 0, TRUE), 
('4P13-2', '4P13', 0, 1, FALSE), 
('4P13-3', '4P13', -1, 1, FALSE),
('4P13-4', '4P13', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P14', '4_Cells_T_Shape_South',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P14-1', '4P14', 0, 0, TRUE), 
('4P14-2', '4P14', 0, -1, FALSE), 
('4P14-3', '4P14', -1, -1, FALSE),
('4P14-4', '4P14', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P15', '4_Cells_T_Shape_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P15-1', '4P15', 0, 0, TRUE), 
('4P15-2', '4P15', 1, 0, FALSE), 
('4P15-3', '4P15', 1, 1, FALSE),
('4P15-4', '4P15', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P16', '4_Cells_T_Shape_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P16-1', '4P16', 0, 0, TRUE), 
('4P16-2', '4P16', -1, 0, FALSE), 
('4P16-3', '4P16', -1, 1, FALSE),
('4P16-4', '4P16', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P17', '4_Cells_Cross_No_South',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P17-1', '4P17', 0, 0, TRUE), 
('4P17-2', '4P17', 0, 1, FALSE), 
('4P17-3', '4P17', 1, 0, FALSE),
('4P17-4', '4P17', -1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P18', '4_Cells_Cross_No_North',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P18-1', '4P18', 0, 0, TRUE), 
('4P18-2', '4P18', 0, -1, FALSE), 
('4P18-3', '4P18', 1, 0, FALSE),
('4P18-4', '4P18', -1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P19', '4_Cells_Arc_North',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P19-1', '4P19', 0, 0, TRUE), 
('4P19-2', '4P19', 0, 1, FALSE), 
('4P19-3', '4P19', -1, 1, FALSE),
('4P19-4', '4P19', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P20', '4_Cells_Arc_South',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P20-1', '4P20', 0, 0, TRUE), 
('4P20-2', '4P20', 0, -1, FALSE), 
('4P20-3', '4P20', -1, -1, FALSE),
('4P20-4', '4P20', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P21', '4_Cells_Cross_No_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P21-1', '4P21', 0, 0, TRUE), 
('4P21-2', '4P21', 0, 1, FALSE),   -- Bắc
('4P21-3', '4P21', 0, -1, FALSE),  -- Nam
('4P21-4', '4P21', -1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P22', '4_Cells_Cross_No_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P22-1', '4P22', 0, 0, TRUE), 
('4P22-2', '4P22', 0, 1, FALSE),   -- Bắc
('4P22-3', '4P22', 0, -1, FALSE),  -- Nam
('4P22-4', '4P22', 1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P23', '4_Cells_Arc_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P23-1', '4P23', 0, 0, TRUE), 
('4P23-2', '4P23', 1, 0, FALSE),   -- Thẳng Đông
('4P23-3', '4P23', 1, 1, FALSE),   -- Chéo Đông Bắc
('4P23-4', '4P23', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P24', '4_Cells_Arc_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P24-1', '4P24', 0, 0, TRUE), 
('4P24-2', '4P24', -1, 0, FALSE),  -- Thẳng Tây
('4P24-3', '4P24', -1, 1, FALSE),  -- Chéo Tây Bắc
('4P24-4', '4P24', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P25', '4_Cells_Far_Line_North',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P25-1', '4P25', 0, 0, TRUE), 
('4P25-2', '4P25', 0, 2, FALSE), 
('4P25-3', '4P25', 0, 4, FALSE),
('4P25-4', '4P25', 0, 6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P26', '4_Cells_Far_Line_South',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P26-1', '4P26', 0, 0, TRUE), 
('4P26-2', '4P26', 0, -2, FALSE), 
('4P26-3', '4P26', 0, -2, FALSE),
('4P26-4', '4P26', 0, -6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P27', '4_Cells_Far_Line_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P27-1', '4P27', 0, 0, TRUE), 
('4P27-2', '4P27', 2, 0, FALSE), 
('4P27-3', '4P27', 4, 0, FALSE),
('4P27-4', '4P27', 6, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P28', '4_Cells_Far_Line_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P28-1', '4P28', 0, 0, TRUE), 
('4P28-2', '4P28', -2, 0, FALSE), 
('4P28-3', '4P28', -4, 0, FALSE),
('4P28-4', '4P28', -6, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P29', '4_Cells_Long_L_North_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P29-1', '4P29', 0, 0, TRUE), 
('4P29-2', '4P29', 0, 1, FALSE), 
('4P29-3', '4P29', 0, 2, FALSE),
('4P29-4', '4P29', 1, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P30', '4_Cells_Long_L_North_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P30-1', '4P30', 0, 0, TRUE), 
('4P30-2', '4P30', 0, 1, FALSE), 
('4P30-3', '4P30', 0, 2, FALSE),
('4P30-4', '4P30', -1, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P31', '4_Cells_Long_L_South_East',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P31-1', '4P31', 0, 0, TRUE), 
('4P31-2', '4P31', 0, -1, FALSE), 
('4P31-3', '4P31', 0, -2, FALSE),
('4P31-4', '4P31', 1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('4P32', '4_Cells_Long_L_South_West',4);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('4P32-1', '4P32', 0, 0, TRUE), 
('4P32-2', '4P32', 0, -1, FALSE), 
('4P32-3', '4P32', 0, -2, FALSE),
('4P32-4', '4P32', -1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P1', '5_Cells_Full_Cross',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P1-1', '5P1', 0, 0, TRUE),   -- Tâm ngắm
('5P1-2', '5P1', 0, 1, FALSE),  -- Trên
('5P1-3', '5P1', 0, -1, FALSE), -- Dưới
('5P1-4', '5P1', -1, 0, FALSE), -- Trái
('5P1-5', '5P1', 1, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P2', '5_Cells_Full_X_Shape',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P2-1', '5P2', 0, 0, TRUE),   -- Tâm ngắm
('5P2-2', '5P2', 1, 1, FALSE),  -- Chéo TRÊN - PHẢI (Đông Bắc)
('5P2-3', '5P2', -1, 1, FALSE), -- Chéo TRÊN - TRÁI (Tây Bắc)
('5P2-4', '5P2', 1, -1, FALSE), -- Chéo DƯỚI - PHẢI (Đông Nam)
('5P2-5', '5P2', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P3', '5_Cells_Line_North',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P3-1', '5P3', 0, 0, TRUE), 
('5P3-2', '5P3', 0, 1, FALSE), 
('5P3-3', '5P3', 0, 2, FALSE),
('5P3-4', '5P3', 0, 3, FALSE),
('5P3-5', '5P3', 0, 4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P4', '5_Cells_Line_South',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P4-1', '5P4', 0, 0, TRUE), 
('5P4-2', '5P4', 0, -1, FALSE), 
('5P4-3', '5P4', 0, -2, FALSE),
('5P4-4', '5P4', 0, -3, FALSE),
('5P4-5', '5P4', 0, -4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P5', '5_Cells_Line_East',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P5-1', '5P5', 0, 0, TRUE), 
('5P5-2', '5P5', 1, 0, FALSE), 
('5P5-3', '5P5', 2, 0, FALSE),
('5P5-4', '5P5', 3, 0, FALSE),
('5P5-5', '5P5', 4, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P6', '5_Cells_Line_West',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P6-1', '5P6', 0, 0, TRUE), 
('5P6-2', '5P6', -1, 0, FALSE), 
('5P6-3', '5P6', -2, 0, FALSE),
('5P6-4', '5P6', -3, 0, FALSE),
('5P6-5', '5P6', -4, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P11', '5_Cells_Line_North_East',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P11-1', '5P11', 0, 0, TRUE), 
('5P11-2', '5P11', 1, 1, FALSE), 
('5P11-3', '5P11', 2, 2, FALSE),
('5P11-4', '5P11', 3, 3, FALSE),
('5P11-5', '5P11', 4, 4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P12', '5_Cells_Line_North_West',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P12-1', '5P12', 0, 0, TRUE), 
('5P12-2', '5P12', -1, 1, FALSE), 
('5P12-3', '5P12', -2, 2, FALSE),
('5P12-4', '5P12', -3, 3, FALSE),
('5P12-5', '5P12', -4, 4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P13', '5_Cells_Line_South_East',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P13-1', '5P13', 0, 0, TRUE), 
('5P13-2', '5P13', 1, -1, FALSE), 
('5P13-3', '5P13', 2, -2, FALSE),
('5P13-4', '5P13', 3, -3, FALSE),
('5P13-5', '5P13', 4, -4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P14', '5_Cells_Line_South_West',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P14-1', '5P14', 0, 0, TRUE), 
('5P14-2', '5P14', -1, -1, FALSE), 
('5P14-3', '5P14', -2, -2, FALSE),
('5P14-4', '5P14', -3, -3, FALSE),
('5P14-5', '5P14', -4, -4, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P7', '5_Cells_Row_Center',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P7-1', '5P7', 0, 0, TRUE), 
('5P7-2', '5P7', -1, 0, FALSE), ('5P7-3', '5P7', -2, 0, FALSE), -- Về bên trái
('5P7-4', '5P7', 1, 0, FALSE),  ('5P7-5', '5P7', 2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P8', '5_Cells_Column_Center',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P8-1', '5P8', 0, 0, TRUE), 
('5P8-2', '5P8', 0, 1, FALSE),  ('5P8-3', '5P8', 0, 2, FALSE),  -- Lên trên
('5P8-4', '5P8', 0, -1, FALSE), ('5P8-5', '5P8', 0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P9', '5_Cells_U_Shape_North',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P9-1', '5P9', 0, 0, TRUE), 
('5P9-2', '5P9', -1, 0, FALSE), ('5P9-3', '5P9', -1, 1, FALSE), -- Cánh trái bẻ góc lên
('5P9-4', '5P9', 1, 0, FALSE),  ('5P9-5', '5P9', 1, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P10', '5_Cells_U_Shape_South',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P10-1', '5P10', 0, 0, TRUE), 
('5P10-2', '5P10', -1, 0, FALSE), ('5P10-3', '5P10', -1, -1, FALSE), -- Cánh trái bẻ góc xuống
('5P10-4', '5P10', 1, 0, FALSE),  ('5P10-5', '5P10', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P15', '5_Cells_U_Shape_East',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P15-1', '5P15', 0, 0, TRUE), 
('5P15-2', '5P15', 0, 1, FALSE),  ('5P15-3', '5P15', 1, 1, FALSE),  -- Cánh trên bẻ góc sang phải
('5P15-4', '5P15', 0, -1, FALSE), ('5P15-5', '5P15', 1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('5P16', '5_Cells_U_Shape_West',5);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('5P16-1', '5P16', 0, 0, TRUE), 
('5P16-2', '5P16', 0, 1, FALSE),  ('5P16-3', '5P16', -1, 1, FALSE),  -- Cánh trên bẻ góc sang trái
('5P16-4', '5P16', 0, -1, FALSE), ('5P16-5', '5P16', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P1', '6_Cells_Rectangle_North',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P1-1', '6P1', 0, 0, TRUE), 
('6P1-2', '6P1', 0, 1, FALSE), ('6P1-3', '6P1', 0, 2, FALSE), -- Cột dọc bên trái (trục X=0)
('6P1-4', '6P1', 1, 0, FALSE), ('6P1-5', '6P1', 1, 1, FALSE), ('6P1-6', '6P1', 1, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P2', '6_Cells_Rectangle_South',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P2-1', '6P2', 0, 0, TRUE), 
('6P2-2', '6P2', 0, -1, FALSE), ('6P2-3', '6P2', 0, -2, FALSE), -- Cột dọc bên phải (trục X=0)
('6P2-4', '6P2', -1, 0, FALSE), ('6P2-5', '6P2', -1, -1, FALSE), ('6P2-6', '6P2', -1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P9', '6_Cells_Rectangle_East',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P9-1', '6P9', 0, 0, TRUE), 
('6P9-2', '6P9', 1, 0, FALSE), ('6P9-3', '6P9', 2, 0, FALSE), -- Hàng ngang dưới (trục Y=0)
('6P9-4', '6P9', 0, 1, FALSE), ('6P9-5', '6P9', 1, 1, FALSE), ('6P9-6', '6P9', 2, 1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P10', '6_Cells_Rectangle_West',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P10-1', '6P10', 0, 0, TRUE), 
('6P10-2', '6P10', -1, 0, FALSE), ('6P10-3', '6P10', -2, 0, FALSE), -- Hàng ngang trên (trục Y=0)
('6P10-4', '6P10', 0, -1, FALSE), ('6P10-5', '6P10', -1, -1, FALSE), ('6P10-6', '6P10', -2, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P3', '6_Cells_Line_North',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P3-1', '6P3', 0, 0, TRUE), ('6P3-2', '6P3', 0, 1, FALSE), ('6P3-3', '6P3', 0, 2, FALSE), ('6P3-4', '6P3', 0, 3, FALSE), ('6P3-5', '6P3', 0, 4, FALSE), ('6P3-6', '6P3', 0, 5, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P4', '6_Cells_Line_East',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P4-1', '6P4', 0, 0, TRUE), ('6P4-2', '6P4', 1, 0, FALSE), ('6P4-3', '6P4', 2, 0, FALSE), ('6P4-4', '6P4', 3, 0, FALSE), ('6P4-5', '6P4', 4, 0, FALSE), ('6P4-6', '6P4', 5, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P11', '6_Cells_Line_South',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P11-1', '6P11', 0, 0, TRUE), ('6P11-2', '6P11', 0, -1, FALSE), ('6P11-3', '6P11', 0, -2, FALSE), ('6P11-4', '6P11', 0, -3, FALSE), ('6P11-5', '6P11', 0, -4, FALSE), ('6P11-6', '6P11', 0, -5, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P12', '6_Cells_Line_West',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P12-1', '6P12', 0, 0, TRUE), ('6P12-2', '6P12', -1, 0, FALSE), ('6P12-3', '6P12', -2, 0, FALSE), ('6P12-4', '6P12', -3, 0, FALSE), ('6P12-5', '6P12', -4, 0, FALSE), ('6P12-6', '6P12', -5, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P13', '6_Cells_Line_North_East',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P13-1', '6P13', 0, 0, TRUE), ('6P13-2', '6P13', 1, 1, FALSE), ('6P13-3', '6P13', 2, 2, FALSE), ('6P13-4', '6P13', 3, 3, FALSE), ('6P13-5', '6P13', 4, 4, FALSE), ('6P13-6', '6P13', 5, 5, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P14', '6_Cells_Line_North_West',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P14-1', '6P14', 0, 0, TRUE), ('6P14-2', '6P14', -1, 1, FALSE), ('6P14-3', '6P14', -2, 2, FALSE), ('6P14-4', '6P14', -3, 3, FALSE), ('6P14-5', '6P14', -4, 4, FALSE), ('6P14-6', '6P14', -5, 5, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P15', '6_Cells_Line_South_East',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P15-1', '6P15', 0, 0, TRUE), ('6P15-2', '6P15', 1, -1, FALSE), ('6P15-3', '6P15', 2, -2, FALSE), ('6P15-4', '6P15', 3, -3, FALSE), ('6P15-5', '6P15', 4, -4, FALSE), ('6P15-6', '6P15', 5, -5, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P16', '6_Cells_Line_South_West',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P16-1', '6P16', 0, 0, TRUE), ('6P16-2', '6P16', -1, -1, FALSE), ('6P16-3', '6P16', -2, -2, FALSE), ('6P16-4', '6P16', -3, -3, FALSE), ('6P16-5', '6P16', -4, -4, FALSE), ('6P16-6', '6P16', -5, -5, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P5', '6_Cells_Long_T_North',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P5-1', '6P5', 0, 0, TRUE),   -- Gốc chưởng (Tâm)
('6P5-2', '6P5', 0, 1, FALSE),  -- Thân giữa
('6P5-3', '6P5', 0, 2, FALSE),  -- Mũi giao điểm
('6P5-4', '6P5', -1, 2, FALSE), -- Thanh ngang trái ở mũi
('6P5-5', '6P5', 1, 2, FALSE),  -- Thanh ngang phải ở mũi
('6P5-6', '6P5', 0, 3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P6', '6_Cells_Long_T_South',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P6-1', '6P6', 0, 0, TRUE), 
('6P6-2', '6P6', 0, -1, FALSE), 
('6P6-3', '6P6', 0, -2, FALSE), 
('6P6-4', '6P6', -1, -2, FALSE), 
('6P6-5', '6P6', 1, -2, FALSE), 
('6P6-6', '6P6', 0, -3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P17', '6_Cells_Long_T_East',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P17-1', '6P17', 0, 0, TRUE), 
('6P17-2', '6P17', 1, 0, FALSE), 
('6P17-3', '6P17', 2, 0, FALSE), 
('6P17-4', '6P17', 2, 1, FALSE),  -- Cánh trên ở mũi
('6P17-5', '6P17', 2, -1, FALSE), -- Cánh dưới ở mũi
('6P17-6', '6P17', 3, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P18', '6_Cells_Long_T_West',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P18-1', '6P18', 0, 0, TRUE), 
('6P18-2', '6P18', -1, 0, FALSE), 
('6P18-3', '6P18', -2, 0, FALSE), 
('6P18-4', '6P18', -2, 1, FALSE), 
('6P18-5', '6P18', -2, -1, FALSE), 
('6P18-6', '6P18', -3, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P7', '6_Cells_Fan_North',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P7-1', '6P7', 0, 0, TRUE),   -- Tâm ngắm (Hàng 1)
('6P7-2', '6P7', 0, 1, FALSE),  -- Hàng 2 (Chính giữa)
('6P7-3', '6P7', -1, 1, FALSE), -- Hàng 2 (Bên trái)
('6P7-4', '6P7', 1, 1, FALSE),  -- Hàng 2 (Bên phải)
('6P7-5', '6P7', -2, 2, FALSE), -- Hàng 3 (Cánh xa trái)
('6P7-6', '6P7', 2, 2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P8', '6_Cells_Fan_South',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P8-1', '6P8', 0, 0, TRUE), 
('6P8-2', '6P8', 0, -1, FALSE), 
('6P8-3', '6P8', -1, -1, FALSE), 
('6P8-4', '6P8', 1, -1, FALSE), 
('6P8-5', '6P8', -2, -2, FALSE), 
('6P8-6', '6P8', 2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P19', '6_Cells_Fan_East',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P19-1', '6P19', 0, 0, TRUE), 
('6P19-2', '6P19', 1, 0, FALSE),  -- Cột 2 (Chính giữa)
('6P19-3', '6P19', 1, 1, FALSE),  -- Cột 2 (Phía trên)
('6P19-4', '6P19', 1, -1, FALSE), -- Cột 2 (Phía dưới)
('6P19-5', '6P19', 2, 2, FALSE),  -- Cột 3 (Cánh cao hẳn)
('6P19-6', '6P19', 2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('6P20', '6_Cells_Fan_West',6);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('6P20-1', '6P20', 0, 0, TRUE), 
('6P20-2', '6P20', -1, 0, FALSE), 
('6P20-3', '6P20', -1, 1, FALSE), 
('6P20-4', '6P20', -1, -1, FALSE), 
('6P20-5', '6P20', -2, 2, FALSE), 
('6P20-6', '6P20', -2, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P1', '7_Cells_Circle_Radius_1',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P1-1', '7P1',  0,  0, TRUE),   -- Tâm ngắm
('7P1-2', '7P1',  0,  1, FALSE),  -- Trên
('7P1-3', '7P1',  0, -1, FALSE),  -- Dưới
('7P1-4', '7P1', -1,  0, FALSE),  -- Trái
('7P1-5', '7P1',  1,  0, FALSE),  -- Phải
('7P1-6', '7P1', -1,  1, FALSE),  -- Chéo Trên - Trái
('7P1-7', '7P1',  1,  1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P2', '7_Cells_Line_North',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P2-1', '7P2', 0, 0, TRUE), ('7P2-2', '7P2', 0, 1, FALSE), ('7P2-3', '7P2', 0, 2, FALSE), ('7P2-4', '7P2', 0, 3, FALSE), ('7P2-5', '7P2', 0, 4, FALSE), ('7P2-6', '7P2', 0, 5, FALSE), ('7P2-7', '7P2', 0, 6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P3', '7_Cells_Line_East',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P3-1', '7P3', 0, 0, TRUE), ('7P3-2', '7P3', 1, 0, FALSE), ('7P3-3', '7P3', 2, 0, FALSE), ('7P3-4', '7P3', 3, 0, FALSE), ('7P3-5', '7P3', 4, 0, FALSE), ('7P3-6', '7P3', 5, 0, FALSE), ('7P3-7', '7P3', 6, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P8', '7_Cells_Line_South',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P8-1', '7P8', 0, 0, TRUE), ('7P8-2', '7P8', 0, -1, FALSE), ('7P8-3', '7P8', 0, -2, FALSE), ('7P8-4', '7P8', 0, -3, FALSE), ('7P8-5', '7P8', 0, -4, FALSE), ('7P8-6', '7P8', 0, -5, FALSE), ('7P8-7', '7P8', 0, -6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P9', '7_Cells_Line_West',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P9-1', '7P9', 0, 0, TRUE), ('7P9-2', '7P9', -1, 0, FALSE), ('7P9-3', '7P9', -2, 0, FALSE), ('7P9-4', '7P9', -3, 0, FALSE), ('7P9-5', '7P9', -4, 0, FALSE), ('7P9-6', '7P9', -5, 0, FALSE), ('7P9-7', '7P9', -6, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P10', '7_Cells_Line_North_East',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P10-1', '7P10', 0, 0, TRUE), ('7P10-2', '7P10', 1, 1, FALSE), ('7P10-3', '7P10', 2, 2, FALSE), ('7P10-4', '7P10', 3, 3, FALSE), ('7P10-5', '7P10', 4, 4, FALSE), ('7P10-6', '7P10', 5, 5, FALSE), ('7P10-7', '7P10', 6, 6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P11', '7_Cells_Line_North_West',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P11-1', '7P11', 0, 0, TRUE), ('7P11-2', '7P11', -1, 1, FALSE), ('7P11-3', '7P11', -2, 2, FALSE), ('7P11-4', '7P11', -3, 3, FALSE), ('7P11-5', '7P11', -4, 4, FALSE), ('7P11-6', '7P11', -5, 5, FALSE), ('7P11-7', '7P11', -6, 6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P12', '7_Cells_Line_South_East',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P12-1', '7P12', 0, 0, TRUE), ('7P12-2', '7P12', 1, -1, FALSE), ('7P12-3', '7P12', 2, -2, FALSE), ('7P12-4', '7P12', 3, -3, FALSE), ('7P12-5', '7P12', 4, -4, FALSE), ('7P12-6', '7P12', 5, -5, FALSE), ('7P12-7', '7P12', 6, -6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P13', '7_Cells_Line_South_West',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P13-1', '7P13', 0, 0, TRUE), ('7P13-2', '7P13', -1, -1, FALSE), ('7P13-3', '7P13', -2, -2, FALSE), ('7P13-4', '7P13', -3, -3, FALSE), ('7P13-5', '7P13', -4, -4, FALSE), ('7P13-6', '7P13', -5, -5, FALSE), ('7P13-7', '7P13', -6, -6, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P4', '7_Cells_Arrow_North',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P4-1', '7P4',  0, 0, TRUE),   -- Gốc mũi tên (Tâm)
('7P4-2', '7P4',  0, 1, FALSE),  -- Thân mũi tên
('7P4-3', '7P4',  0, 2, FALSE),  -- Đỉnh mũi nhọn
('7P4-4', '7P4', -1, 1, FALSE),  -- Ngạnh trái hàng giữa
('7P4-5', '7P4',  1, 1, FALSE),  -- Ngạnh phải hàng giữa
('7P4-6', '7P4', -2, 0, FALSE),  -- Đáy rộng bên trái
('7P4-7', '7P4',  2, 0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P5', '7_Cells_Arrow_South',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P5-1', '7P5',  0,  0, TRUE), 
('7P5-2', '7P5',  0, -1, FALSE), 
('7P5-3', '7P5',  0, -2, FALSE), 
('7P5-4', '7P5', -1, -1, FALSE), 
('7P5-5', '7P5',  1, -1, FALSE), 
('7P5-6', '7P5', -2,  0, FALSE), 
('7P5-7', '7P5',  2,  0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P14', '7_Cells_Arrow_East',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P14-1', '7P14', 0, 0, TRUE),   -- Gốc mũi tên (Tâm)
('7P14-2', '7P14', 1, 0, FALSE),   -- Thân mũi tên
('7P14-3', '7P14', 2, 0, FALSE),   -- Đỉnh mũi nhọn
('7P14-4', '7P14', 1, 1, FALSE),   -- Ngạnh trên cột giữa
('7P14-5', '7P14', 1, -1, FALSE),  -- Ngạnh dưới cột giữa
('7P14-6', '7P14', 0, 2, FALSE),   -- Đáy rộng phía trên
('7P14-7', '7P14', 0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P15', '7_Cells_Arrow_West',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P15-1', '7P15', 0, 0, TRUE), 
('7P15-2', '7P15', -1, 0, FALSE), 
('7P15-3', '7P15', -2, 0, FALSE), 
('7P15-4', '7P15', -1, 1, FALSE), 
('7P15-5', '7P15', -1, -1, FALSE), 
('7P15-6', '7P15', 0, 2, FALSE), 
('7P15-7', '7P15', 0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P6', '7_Cells_H_Shape_Vertical',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P6-1', '7P6',  0,  0, TRUE),   -- Tâm ở giữa trống
-- Cột biên bên TRÁI (X = -1)
('7P6-2', '7P6', -1,  1, FALSE), ('7P6-3', '7P6', -1,  0, FALSE), ('7P6-4', '7P6', -1, -1, FALSE),
-- Cột biên bên PHẢI (X = 1)
('7P6-5', '7P6',  1,  1, FALSE), ('7P6-6', '7P6',  1,  0, FALSE), ('7P6-7', '7P6',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('7P7', '7_Cells_H_Shape_Horizontal',7);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('7P7-1', '7P7',  0,  0, TRUE), 
-- Hàng biên phía TRÊN (Y = 1)
('7P7-2', '7P7', -1,  1, FALSE), ('7P7-3', '7P7',  0,  1, FALSE), ('7P7-4', '7P7',  1,  1, FALSE),
-- Hàng biên phía DƯỚI (Y = -1)
('7P7-5', '7P7', -1, -1, FALSE), ('7P7-6', '7P7',  0, -1, FALSE), ('7P7-7', '7P7',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P1', '8_Cells_Ring_Outer',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P1-1', '8P1',  0,  1, FALSE), -- Bắc
('8P1-2', '8P1',  0, -1, FALSE), -- Nam
('8P1-3', '8P1',  1,  0, FALSE), -- Đông
('8P1-4', '8P1', -1,  0, FALSE), -- Tây
('8P1-5', '8P1',  1,  1, FALSE), -- Đông Bắc
('8P1-6', '8P1', -1,  1, FALSE), -- Tây Bắc
('8P1-7', '8P1',  1, -1, FALSE), -- Đông Nam
('8P1-8', '8P1', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P2', '8_Cells_Rectangle_North',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P2-1', '8P2',  0,  0, TRUE),  -- Tâm ngắm
('8P2-2', '8P2', -1,  0, FALSE), ('8P2-3', '8P2',  1,  0, FALSE), ('8P2-4', '8P2',  2,  0, FALSE), -- Hàng dưới (Y = 0)
('8P2-5', '8P2', -1,  1, FALSE), ('8P2-6', '8P2',  0,  1, FALSE), ('8P2-7', '8P2',  1,  1, FALSE), ('8P2-8', '8P2',  2,  1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P3', '8_Cells_Rectangle_South',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P3-1', '8P3',  0,  0, TRUE),  -- Tâm ngắm
('8P3-2', '8P3', -1,  0, FALSE), ('8P3-3', '8P3',  1,  0, FALSE), ('8P3-4', '8P3',  2,  0, FALSE), -- Hàng trên (Y = 0)
('8P3-5', '8P3', -1, -1, FALSE), ('8P3-6', '8P3',  0, -1, FALSE), ('8P3-7', '8P3',  1, -1, FALSE), ('8P3-8', '8P3',  2, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P7', '8_Cells_Rectangle_East',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P7-1', '8P7',  0,  0, TRUE),  -- Tâm ngắm
('8P7-2', '8P7',  0, -1, FALSE), ('8P7-3', '8P7',  0,  1, FALSE), ('8P7-4', '8P7',  0,  2, FALSE), -- Cột trái (X = 0)
('8P7-5', '8P7',  1, -1, FALSE), ('8P7-6', '8P7',  1,  0, FALSE), ('8P7-7', '8P7',  1,  1, FALSE), ('8P7-8', '8P7',  1,  2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P8', '8_Cells_Rectangle_West',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P8-1', '8P8',  0,  0, TRUE),  -- Tâm ngắm
('8P8-2', '8P8',  0, -1, FALSE), ('8P8-3', '8P8',  0,  1, FALSE), ('8P8-4', '8P8',  0,  2, FALSE), -- Cột phải (X = 0)
('8P8-5', '8P8', -1, -1, FALSE), ('8P8-6', '8P8', -1,  0, FALSE), ('8P8-7', '8P8', -1,  1, FALSE), ('8P8-8', '8P8', -1,  2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P4', '8_Cells_Big_H_Shape_Vertical',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P4-1', '8P4',  0,  0, TRUE),   -- Tâm ngắm nằm trên thanh ngang
('8P4-2', '8P4',  1,  0, FALSE),  -- Ô ngang bên phải nối vào cột biên phải
-- Cột dọc biên bên TRÁI (X = -1)
('8P4-3', '8P4', -1,  1, FALSE), ('8P4-4', '8P4', -1,  0, FALSE), ('8P4-5', '8P4', -1, -1, FALSE),
-- Cột dọc biên bên PHẢI (X = 2)
('8P4-6', '8P4',  2,  1, FALSE), ('8P4-7', '8P4',  2,  0, FALSE), ('8P4-8', '8P4',  2, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P9', '8_Cells_Big_H_Shape_Horizontal',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('8P9-1', '8P9',  0,  0, TRUE),   -- Tâm ngắm nằm trên thanh dọc nối
('8P9-2', '8P9',  0,  1, FALSE),  -- Ô dọc phía trên nối vào hàng biên trên
-- Hàng ngang biên phía TRÊN (Y = 2)
('8P9-3', '8P9', -1,  2, FALSE), ('8P9-4', '8P9',  0,  2, FALSE), ('8P9-5', '8P9',  1,  2, FALSE),
-- Hàng ngang biên phía DƯỚI (Y = -1)
('8P9-6', '8P9', -1, -1, FALSE), ('8P9-7', '8P9',  0, -1, FALSE), ('8P9-8', '8P9',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P5', '8_Cells_Dual_Lines_North',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
-- Tia bên TRÁI (X = -1) dài 4 ô về trước
('8P5-1', '8P5', -1,  0, FALSE), ('8P5-2', '8P5', -1,  1, FALSE), ('8P5-3', '8P5', -1,  2, FALSE), ('8P5-4', '8P5', -1,  3, FALSE),
-- Tia bên PHẢI (X = 1) dài 4 ô về trước
('8P5-5', '8P5',  1,  0, FALSE), ('8P5-6', '8P5',  1,  1, FALSE), ('8P5-7', '8P5',  1,  2, FALSE), ('8P5-8', '8P5',  1,  3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P6', '8_Cells_Dual_Lines_East',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
-- Tia phía TRÊN (Y = 1) dài 4 ô sang phải
('8P6-1', '8P6',  0,  1, FALSE), ('8P6-2', '8P6',  1,  1, FALSE), ('8P6-3', '8P6',  2,  1, FALSE), ('8P6-4', '8P6',  3,  1, FALSE),
-- Tia phía DƯỚI (Y = -1) dài 4 ô sang phải
('8P6-5', '8P6',  0, -1, FALSE), ('8P6-6', '8P6',  1, -1, FALSE), ('8P6-7', '8P6',  2, -1, FALSE), ('8P6-8', '8P6',  3, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P10', '8_Cells_Dual_Lines_South',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
-- Tia bên TRÁI (X = -1) dài 4 ô lùi về sau
('8P10-1', '8P10', -1,  0, FALSE), ('8P10-2', '8P10', -1, -1, FALSE), ('8P10-3', '8P10', -1, -2, FALSE), ('8P10-4', '8P10', -1, -3, FALSE),
-- Tia bên PHẢI (X = 1) dài 4 ô lùi về sau
('8P10-5', '8P10',  1,  0, FALSE), ('8P10-6', '8P10',  1, -1, FALSE), ('8P10-7', '8P10',  1, -2, FALSE), ('8P10-8', '8P10',  1, -3, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('8P11', '8_Cells_Dual_Lines_West',8);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
-- Tia phía TRÊN (Y = 1) dài 4 ô sang trái
('8P11-1', '8P11',  0,  1, FALSE), ('8P11-2', '8P11', -1,  1, FALSE), ('8P11-3', '8P11', -2,  1, FALSE), ('8P11-4', '8P11', -3,  1, FALSE),
-- Tia phía DƯỚI (Y = -1) dài 4 ô sang trái
('8P11-5', '8P11',  0, -1, FALSE), ('8P11-6', '8P11', -1, -1, FALSE), ('8P11-7', '8P11', -2, -1, FALSE), ('8P11-8', '8P11', -3, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P1', '9_Cells_Full_Square_3x3',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P1-1', '9P1',  0,  0, TRUE),   -- Tâm ngắm chính giữa
('9P1-2', '9P1', -1,  1, FALSE), ('9P1-3', '9P1',  0,  1, FALSE), ('9P1-4', '9P1',  1,  1, FALSE), -- Hàng trên
('9P1-5', '9P1', -1,  0, FALSE),                                 ('9P1-6', '9P1',  1,  0, FALSE), -- Hàng giữa
('9P1-7', '9P1', -1, -1, FALSE), ('9P1-8', '9P1',  0, -1, FALSE), ('9P1-9', '9P1',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P2', '9_Cells_Diamond_R2',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P2-1', '9P2',  0,  0, TRUE),   -- Tâm ngắm chính giữa
('9P2-2', '9P2',  0,  1, FALSE), ('9P2-3', '9P2',  0,  2, FALSE),  -- Trục dọc lên trên
('9P2-4', '9P2',  0, -1, FALSE), ('9P2-5', '9P2',  0, -2, FALSE),  -- Trục dọc xuống dưới
('9P2-6', '9P2', -1,  0, FALSE), ('9P2-7', '9P2',  1,  0, FALSE),  -- Trục ngang trái / phải
('9P2-8', '9P2', -1,  1, FALSE),   -- Chéo Trên - Trái
('9P2-9', '9P2',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P3', '9_Cells_Wide_T_North',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P3-1', '9P3',  0,  0, TRUE),   -- Gốc chưởng
('9P3-2', '9P3',  0,  1, FALSE),  -- Thân giữa
('9P3-3', '9P3',  0,  2, FALSE),  -- Mũi chính giữa hàng ngang
('9P3-4', '9P3', -1,  2, FALSE), ('9P3-5', '9P3', -2,  2, FALSE), -- Cánh trái hàng ngang
('9P3-6', '9P3',  1,  2, FALSE), ('9P3-7', '9P3',  2,  2, FALSE), -- Cánh phải hàng ngang
('9P3-8', '9P3', -1,  1, FALSE), ('9P3-9', '9P3',  1,  1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P5', '9_Cells_Wide_T_South',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P5-1', '9P5',  0,  0, TRUE), 
('9P5-2', '9P5',  0, -1, FALSE), 
('9P5-3', '9P5',  0, -2, FALSE), 
('9P5-4', '9P5', -1, -2, FALSE), ('9P5-5', '9P5', -2, -2, FALSE), 
('9P5-6', '9P5',  1, -2, FALSE), ('9P5-7', '9P5',  2, -2, FALSE), 
('9P5-8', '9P5', -1, -1, FALSE), ('9P5-9', '9P5',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P6', '9_Cells_Wide_T_East',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P6-1', '9P6',  0,  0, TRUE), 
('9P6-2', '9P6',  1,  0, FALSE), 
('9P6-3', '9P6',  2,  0, FALSE), 
('9P6-4', '9P6',  2,  1, FALSE), ('9P6-5', '9P6',  2,  2, FALSE), -- Cánh trên cột dọc
('9P6-6', '9P6',  2, -1, FALSE), ('9P6-7', '9P6',  2, -2, FALSE), -- Cánh dưới cột dọc
('9P6-8', '9P6',  1,  1, FALSE), ('9P6-9', '9P6',  1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P7', '9_Cells_Wide_T_West',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P7-1', '9P7',  0,  0, TRUE), 
('9P7-2', '9P7', -1,  0, FALSE), 
('9P7-3', '9P7', -2,  0, FALSE), 
('9P7-4', '9P7', -2,  1, FALSE), ('9P7-5', '9P7', -2,  2, FALSE), 
('9P7-6', '9P7', -2, -1, FALSE), ('9P7-7', '9P7', -2, -2, FALSE), 
('9P7-8', '9P7', -1,  1, FALSE), ('9P7-9', '9P7', -1, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P4', '9_Cells_Shield_U_North',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P4-1', '9P4',  0,  0, TRUE),   -- Tâm ở gốc
('9P4-2', '9P4', -1,  0, FALSE), ('9P4-3', '9P4', -2,  0, FALSE), -- Hàng ngang sườn trái
('9P4-4', '9P4',  1,  0, FALSE), ('9P4-5', '9P4',  2,  0, FALSE), -- Hàng ngang sườn phải
('9P4-6', '9P4', -2,  1, FALSE), ('9P4-7', '9P4', -1,  1, FALSE), -- Nhô lên phía trước bên trái
('9P4-8', '9P4',  1,  1, FALSE), ('9P4-9', '9P4',  2,  1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P8', '9_Cells_Shield_U_South',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P8-1', '9P8',  0,  0, TRUE), 
('9P8-2', '9P8', -1,  0, FALSE), ('9P8-3', '9P8', -2,  0, FALSE), 
('9P8-4', '9P8',  1,  0, FALSE), ('9P8-5', '9P8',  2,  0, FALSE), 
('9P8-6', '9P8', -2, -1, FALSE), ('9P8-7', '9P8', -1, -1, FALSE), -- Nhô xuống dưới bên trái
('9P8-8', '9P8',  1, -1, FALSE), ('9P8-9', '9P8',  2, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P9', '9_Cells_Shield_U_East',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P9-1', '9P9',  0,  0, TRUE), 
('9P9-2', '9P9',  0,  1, FALSE), ('9P9-3', '9P9',  0,  2, FALSE), -- Trục dọc sườn trên
('9P9-4', '9P9',  0, -1, FALSE), ('9P9-5', '9P9',  0, -2, FALSE), -- Trục dọc sườn dưới
('9P9-6', '9P9',  1,  2, FALSE), ('9P9-7', '9P9',  1,  1, FALSE), -- Nhô sang phải sườn trên
('9P9-8', '9P9',  1, -1, FALSE), ('9P9-9', '9P9',  1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('9P10', '9_Cells_Shield_U_West',9);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('9P10-1', '9P10',  0,  0, TRUE), 
('9P10-2', '9P10',  0,  1, FALSE), ('9P10-3', '9P10',  0,  2, FALSE), 
('9P10-4', '9P10',  0, -1, FALSE), ('9P10-5', '9P10',  0, -2, FALSE), 
('9P10-6', '9P10', -1,  2, FALSE), ('9P10-7', '9P10', -1,  1, FALSE), -- Nhô sang trái sườn trên
('9P10-8', '9P10', -1, -1, FALSE), ('9P10-9', '9P10', -1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P1', '10_Cells_Rectangle_2x5_North',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P1-1', '10P1',  0,  0, TRUE),   -- Main nằm chính giữa hàng dưới
('10P1-2', '10P1', -2,  0, FALSE), ('10P1-3', '10P1', -1,  0, FALSE), ('10P1-4', '10P1',  1,  0, FALSE), ('10P1-5', '10P1',  2,  0, FALSE), -- Hàng dưới (Y=0)
('10P1-6', '10P1', -2,  1, FALSE), ('10P1-7', '10P1', -1,  1, FALSE), ('10P1-8', '10P1',  0,  1, FALSE), ('10P1-9', '10P1',  1,  1, FALSE), ('10P1-10', '10P1',  2,  1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P5', '10_Cells_Rectangle_2x5_South',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P5-1', '10P5',  0,  0, TRUE),   -- Main nằm chính giữa hàng trên
('10P5-2', '10P5', -2,  0, FALSE), ('10P5-3', '10P5', -1,  0, FALSE), ('10P5-4', '10P5',  1,  0, FALSE), ('10P5-5', '10P5',  2,  0, FALSE), -- Hàng trên (Y=0)
('10P5-6', '10P5', -2, -1, FALSE), ('10P5-7', '10P5', -1, -1, FALSE), ('10P5-8', '10P5',  0, -1, FALSE), ('10P5-9', '10P5',  1, -1, FALSE), ('10P5-10', '10P5',  2, -1, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P2', '10_Cells_Rectangle_5x2_East',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P2-1', '10P2',  0,  0, TRUE),   -- Main nằm chính giữa cột bên trái
('10P2-2', '10P2',  0,  2, FALSE), ('10P2-3', '10P2',  0,  1, FALSE), ('10P2-4', '10P2',  0, -1, FALSE), ('10P2-5', '10P2',  0, -2, FALSE), -- Cột trái (X=0)
('10P2-6', '10P2',  1,  2, FALSE), ('10P2-7', '10P2',  1,  1, FALSE), ('10P2-8', '10P2',  1,  0, FALSE), ('10P2-9', '10P2',  1, -1, FALSE), ('10P2-10', '10P2',  1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P6', '10_Cells_Rectangle_5x2_West',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P6-1', '10P6',  0,  0, TRUE),   -- Main nằm chính giữa cột bên phải
('10P6-2', '10P6',  0,  2, FALSE), ('10P6-3', '10P6',  0,  1, FALSE), ('10P6-4', '10P6',  0, -1, FALSE), ('10P6-5', '10P6',  0, -2, FALSE), -- Cột phải (X=0)
('10P6-6', '10P6', -1,  2, FALSE), ('10P6-7', '10P6', -1,  1, FALSE), ('10P6-8', '10P6', -1,  0, FALSE), ('10P6-9', '10P6', -1, -1, FALSE), ('10P6-10', '10P6', -1, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P3', '10_Cells_Square_Plus_Tip_North',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P3-1', '10P3',  0,  0, TRUE),   -- Tâm nằm giữa khối vuông 3x3
('10P3-2', '10P3', -1,  1, FALSE), ('10P3-3', '10P3',  0,  1, FALSE), ('10P3-4', '10P3',  1,  1, FALSE), -- Hàng trên khối 3x3
('10P3-5', '10P3', -1,  0, FALSE), ('10P3-6', '10P3',  1,  0, FALSE), -- Hàng giữa khối 3x3
('10P3-7', '10P3', -1, -1, FALSE), ('10P3-8', '10P3',  0, -1, FALSE), ('10P3-9', '10P3',  1, -1, FALSE), -- Hàng dưới khối 3x3
('10P3-10','10P3',  0,  2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P7', '10_Cells_Square_Plus_Tip_South',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P7-1', '10P7',  0,  0, TRUE), 
('10P7-2', '10P7', -1,  1, FALSE), ('10P7-3', '10P7',  0,  1, FALSE), ('10P7-4', '10P7',  1,  1, FALSE), 
('10P7-5', '10P7', -1,  0, FALSE), ('10P7-6', '10P7',  1,  0, FALSE), 
('10P7-7', '10P7', -1, -1, FALSE), ('10P7-8', '10P7',  0, -1, FALSE), ('10P7-9', '10P7',  1, -1, FALSE), 
('10P7-10','10P7',  0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P8', '10_Cells_Square_Plus_Tip_East',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P8-1', '10P8',  0,  0, TRUE), 
('10P8-2', '10P8', -1,  1, FALSE), ('10P8-3', '10P8',  0,  1, FALSE), ('10P8-4', '10P8',  1,  1, FALSE), 
('10P8-5', '10P8', -1,  0, FALSE), ('10P8-6', '10P8',  1,  0, FALSE), 
('10P8-7', '10P8', -1, -1, FALSE), ('10P8-8', '10P8',  0, -1, FALSE), ('10P8-9', '10P8',  1, -1, FALSE), 
('10P8-10','10P8',  2,  0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P9', '10_Cells_Square_Plus_Tip_West',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P9-1', '10P9',  0,  0, TRUE), 
('10P9-2', '10P9', -1,  1, FALSE), ('10P9-3', '10P9',  0,  1, FALSE), ('10P9-4', '10P9',  1,  1, FALSE), 
('10P9-5', '10P9', -1,  0, FALSE), ('10P9-6', '10P9',  1,  0, FALSE), 
('10P9-7', '10P9', -1, -1, FALSE), ('10P9-8', '10P9',  0, -1, FALSE), ('10P9-9', '10P9',  1, -1, FALSE), 
('10P9-10','10P9', -2,  0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P4', '10_Cells_Double_Ring_Vertical',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P4-1', '10P4', -1,  1, FALSE), ('10P4-2', '10P4',  0,  1, FALSE), ('10P4-3', '10P4',  1,  1, FALSE), -- Nhẫn vòng 1 (Hàng trên)
('10P4-4', '10P4', -1,  0, FALSE), ('10P4-5', '10P4',  1,  0, FALSE), -- Nhẫn vòng 1 (Hàng giữa - Khuyết tâm 0,0)
('10P4-6', '10P4', -1, -1, FALSE), ('10P4-7', '10P4',  0, -1, FALSE), ('10P4-8', '10P4',  1, -1, FALSE), -- Nhẫn vòng 1 (Hàng dưới)
('10P4-9', '10P4',  0,  2, FALSE),                                                                -- Tai nhô phía trên (Y=2)
('10P4-10','10P4',  0, -2, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('10P10', '10_Cells_Double_Ring_Horizontal',10);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
('10P10-1', '10P10', -1,  1, FALSE), ('10P10-2', '10P10',  0,  1, FALSE), ('10P10-3', '10P10',  1,  1, FALSE), -- Nhẫn vòng 1 (Hàng trên)
('10P10-4', '10P10', -1,  0, FALSE), ('10P10-5', '10P10',  1,  0, FALSE), -- Nhẫn vòng 1 (Hàng giữa - Khuyết tâm 0,0)
('10P10-6', '10P10', -1, -1, FALSE), ('10P10-7', '10P10',  0, -1, FALSE), ('10P10-8', '10P10',  1, -1, FALSE), -- Nhẫn vòng 1 (Hàng dưới)
('10P10-9', '10P10', -2,  0, FALSE),                                                                  -- Tai nhô phía trái (X=-2)
('10P10-10','10P10',  2,  0, FALSE);

INSERT INTO patterns (id, name, cell_number) VALUES ('144P_ALL', 'Full_Map_Coverage_23x23', 529);

INSERT INTO pattern_cells (id, pattern_id, offset_x, offset_y, is_main) VALUES 
-- Hàng Y = -11
('ALL-1', '144P_ALL', -11, -11, FALSE), ('ALL-2', '144P_ALL', -10, -11, FALSE), ('ALL-3', '144P_ALL', -9, -11, FALSE), ('ALL-4', '144P_ALL', -8, -11, FALSE), ('ALL-5', '144P_ALL', -7, -11, FALSE), ('ALL-6', '144P_ALL', -6, -11, FALSE), ('ALL-7', '144P_ALL', -5, -11, FALSE), ('ALL-8', '144P_ALL', -4, -11, FALSE), ('ALL-9', '144P_ALL', -3, -11, FALSE), ('ALL-10', '144P_ALL', -2, -11, FALSE), ('ALL-11', '144P_ALL', -1, -11, FALSE), ('ALL-12', '144P_ALL', 0, -11, FALSE), ('ALL-13', '144P_ALL', 1, -11, FALSE), ('ALL-14', '144P_ALL', 2, -11, FALSE), ('ALL-15', '144P_ALL', 3, -11, FALSE), ('ALL-16', '144P_ALL', 4, -11, FALSE), ('ALL-17', '144P_ALL', 5, -11, FALSE), ('ALL-18', '144P_ALL', 6, -11, FALSE), ('ALL-19', '144P_ALL', 7, -11, FALSE), ('ALL-20', '144P_ALL', 8, -11, FALSE), ('ALL-21', '144P_ALL', 9, -11, FALSE), ('ALL-22', '144P_ALL', 10, -11, FALSE), ('ALL-23', '144P_ALL', 11, -11, FALSE),
-- Hàng Y = -10
('ALL-24', '144P_ALL', -11, -10, FALSE), ('ALL-25', '144P_ALL', -10, -10, FALSE), ('ALL-26', '144P_ALL', -9, -10, FALSE), ('ALL-27', '144P_ALL', -8, -10, FALSE), ('ALL-28', '144P_ALL', -7, -10, FALSE), ('ALL-29', '144P_ALL', -6, -10, FALSE), ('ALL-30', '144P_ALL', -5, -10, FALSE), ('ALL-31', '144P_ALL', -4, -10, FALSE), ('ALL-32', '144P_ALL', -3, -10, FALSE), ('ALL-33', '144P_ALL', -2, -10, FALSE), ('ALL-34', '144P_ALL', -1, -10, FALSE), ('ALL-35', '144P_ALL', 0, -10, FALSE), ('ALL-36', '144P_ALL', 1, -10, FALSE), ('ALL-37', '144P_ALL', 2, -10, FALSE), ('ALL-38', '144P_ALL', 3, -10, FALSE), ('ALL-39', '144P_ALL', 4, -10, FALSE), ('ALL-40', '144P_ALL', 5, -10, FALSE), ('ALL-41', '144P_ALL', 6, -10, FALSE), ('ALL-42', '144P_ALL', 7, -10, FALSE), ('ALL-43', '144P_ALL', 8, -10, FALSE), ('ALL-44', '144P_ALL', 9, -10, FALSE), ('ALL-45', '144P_ALL', 10, -10, FALSE), ('ALL-46', '144P_ALL', 11, -10, FALSE),
-- Hàng Y = -9
('ALL-47', '144P_ALL', -11, -9, FALSE), ('ALL-48', '144P_ALL', -10, -9, FALSE), ('ALL-49', '144P_ALL', -9, -9, FALSE), ('ALL-50', '144P_ALL', -8, -9, FALSE), ('ALL-51', '144P_ALL', -7, -9, FALSE), ('ALL-52', '144P_ALL', -6, -9, FALSE), ('ALL-53', '144P_ALL', -5, -9, FALSE), ('ALL-54', '144P_ALL', -4, -9, FALSE), ('ALL-55', '144P_ALL', -3, -9, FALSE), ('ALL-56', '144P_ALL', -2, -9, FALSE), ('ALL-57', '144P_ALL', -1, -9, FALSE), ('ALL-58', '144P_ALL', 0, -9, FALSE), ('ALL-59', '144P_ALL', 1, -9, FALSE), ('ALL-60', '144P_ALL', 2, -9, FALSE), ('ALL-61', '144P_ALL', 3, -9, FALSE), ('ALL-62', '144P_ALL', 4, -9, FALSE), ('ALL-63', '144P_ALL', 5, -9, FALSE), ('ALL-64', '144P_ALL', 6, -9, FALSE), ('ALL-65', '144P_ALL', 7, -9, FALSE), ('ALL-66', '144P_ALL', 8, -9, FALSE), ('ALL-67', '144P_ALL', 9, -9, FALSE), ('ALL-68', '144P_ALL', 10, -9, FALSE), ('ALL-69', '144P_ALL', 11, -9, FALSE),
-- Hàng Y = -8
('ALL-70', '144P_ALL', -11, -8, FALSE), ('ALL-71', '144P_ALL', -10, -8, FALSE), ('ALL-72', '144P_ALL', -9, -8, FALSE), ('ALL-73', '144P_ALL', -8, -8, FALSE), ('ALL-74', '144P_ALL', -7, -8, FALSE), ('ALL-75', '144P_ALL', -6, -8, FALSE), ('ALL-76', '144P_ALL', -5, -8, FALSE), ('ALL-77', '144P_ALL', -4, -8, FALSE), ('ALL-78', '144P_ALL', -3, -8, FALSE), ('ALL-79', '144P_ALL', -2, -8, FALSE), ('ALL-80', '144P_ALL', -1, -8, FALSE), ('ALL-81', '144P_ALL', 0, -8, FALSE), ('ALL-82', '144P_ALL', 1, -8, FALSE), ('ALL-83', '144P_ALL', 2, -8, FALSE), ('ALL-84', '144P_ALL', 3, -8, FALSE), ('ALL-85', '144P_ALL', 4, -8, FALSE), ('ALL-86', '144P_ALL', 5, -8, FALSE), ('ALL-87', '144P_ALL', 6, -8, FALSE), ('ALL-88', '144P_ALL', 7, -8, FALSE), ('ALL-89', '144P_ALL', 8, -8, FALSE), ('ALL-90', '144P_ALL', 9, -8, FALSE), ('ALL-91', '144P_ALL', 10, -8, FALSE), ('ALL-92', '144P_ALL', 11, -8, FALSE),
-- Hàng Y = -7
('ALL-93', '144P_ALL', -11, -7, FALSE), ('ALL-94', '144P_ALL', -10, -7, FALSE), ('ALL-95', '144P_ALL', -9, -7, FALSE), ('ALL-96', '144P_ALL', -8, -7, FALSE), ('ALL-97', '144P_ALL', -7, -7, FALSE), ('ALL-98', '144P_ALL', -6, -7, FALSE), ('ALL-99', '144P_ALL', -5, -7, FALSE), ('ALL-100', '144P_ALL', -4, -7, FALSE), ('ALL-101', '144P_ALL', -3, -7, FALSE), ('ALL-102', '144P_ALL', -2, -7, FALSE), ('ALL-103', '144P_ALL', -1, -7, FALSE), ('ALL-104', '144P_ALL', 0, -7, FALSE), ('ALL-105', '144P_ALL', 1, -7, FALSE), ('ALL-106', '144P_ALL', 2, -7, FALSE), ('ALL-107', '144P_ALL', 3, -7, FALSE), ('ALL-108', '144P_ALL', 4, -7, FALSE), ('ALL-109', '144P_ALL', 5, -7, FALSE), ('ALL-110', '144P_ALL', 6, -7, FALSE), ('ALL-111', '144P_ALL', 7, -7, FALSE), ('ALL-112', '144P_ALL', 8, -7, FALSE), ('ALL-113', '144P_ALL', 9, -7, FALSE), ('ALL-114', '144P_ALL', 10, -7, FALSE), ('ALL-115', '144P_ALL', 11, -7, FALSE),
-- Hàng Y = -6
('ALL-116', '144P_ALL', -11, -6, FALSE), ('ALL-117', '144P_ALL', -10, -6, FALSE), ('ALL-118', '144P_ALL', -9, -6, FALSE), ('ALL-119', '144P_ALL', -8, -6, FALSE), ('ALL-120', '144P_ALL', -7, -6, FALSE), ('ALL-121', '144P_ALL', -6, -6, FALSE), ('ALL-122', '144P_ALL', -5, -6, FALSE), ('ALL-123', '144P_ALL', -4, -6, FALSE), ('ALL-124', '144P_ALL', -3, -6, FALSE), ('ALL-125', '144P_ALL', -2, -6, FALSE), ('ALL-126', '144P_ALL', -1, -6, FALSE), ('ALL-127', '144P_ALL', 0, -6, FALSE), ('ALL-128', '144P_ALL', 1, -6, FALSE), ('ALL-129', '144P_ALL', 2, -6, FALSE), ('ALL-130', '144P_ALL', 3, -6, FALSE), ('ALL-131', '144P_ALL', 4, -6, FALSE), ('ALL-132', '144P_ALL', 5, -6, FALSE), ('ALL-133', '144P_ALL', 6, -6, FALSE), ('ALL-134', '144P_ALL', 7, -6, FALSE), ('ALL-135', '144P_ALL', 8, -6, FALSE), ('ALL-136', '144P_ALL', 9, -6, FALSE), ('ALL-137', '144P_ALL', 10, -6, FALSE), ('ALL-138', '144P_ALL', 11, -6, FALSE),
-- Hàng Y = -5
('ALL-139', '144P_ALL', -11, -5, FALSE), ('ALL-140', '144P_ALL', -10, -5, FALSE), ('ALL-141', '144P_ALL', -9, -5, FALSE), ('ALL-142', '144P_ALL', -8, -5, FALSE), ('ALL-143', '144P_ALL', -7, -5, FALSE), ('ALL-144', '144P_ALL', -6, -5, FALSE), ('ALL-145', '144P_ALL', -5, -5, FALSE), ('ALL-146', '144P_ALL', -4, -5, FALSE), ('ALL-147', '144P_ALL', -3, -5, FALSE), ('ALL-148', '144P_ALL', -2, -5, FALSE), ('ALL-149', '144P_ALL', -1, -5, FALSE), ('ALL-150', '144P_ALL', 0, -5, FALSE), ('ALL-151', '144P_ALL', 1, -5, FALSE), ('ALL-152', '144P_ALL', 2, -5, FALSE), ('ALL-153', '144P_ALL', 3, -5, FALSE), ('ALL-154', '144P_ALL', 4, -5, FALSE), ('ALL-155', '144P_ALL', 5, -5, FALSE), ('ALL-156', '144P_ALL', 6, -5, FALSE), ('ALL-157', '144P_ALL', 7, -5, FALSE), ('ALL-158', '144P_ALL', 8, -5, FALSE), ('ALL-159', '144P_ALL', 9, -5, FALSE), ('ALL-160', '144P_ALL', 10, -5, FALSE), ('ALL-161', '144P_ALL', 11, -5, FALSE),
-- Hàng Y = -4
('ALL-162', '144P_ALL', -11, -4, FALSE), ('ALL-163', '144P_ALL', -10, -4, FALSE), ('ALL-164', '144P_ALL', -9, -4, FALSE), ('ALL-165', '144P_ALL', -8, -4, FALSE), ('ALL-166', '144P_ALL', -7, -4, FALSE), ('ALL-167', '144P_ALL', -6, -4, FALSE), ('ALL-168', '144P_ALL', -5, -4, FALSE), ('ALL-169', '144P_ALL', -4, -4, FALSE), ('ALL-170', '144P_ALL', -3, -4, FALSE), ('ALL-171', '144P_ALL', -2, -4, FALSE), ('ALL-172', '144P_ALL', -1, -4, FALSE), ('ALL-173', '144P_ALL', 0, -4, FALSE), ('ALL-174', '144P_ALL', 1, -4, FALSE), ('ALL-175', '144P_ALL', 2, -4, FALSE), ('ALL-176', '144P_ALL', 3, -4, FALSE), ('ALL-177', '144P_ALL', 4, -4, FALSE), ('ALL-178', '144P_ALL', 5, -4, FALSE), ('ALL-179', '144P_ALL', 6, -4, FALSE), ('ALL-180', '144P_ALL', 7, -4, FALSE), ('ALL-181', '144P_ALL', 8, -4, FALSE), ('ALL-182', '144P_ALL', 9, -4, FALSE), ('ALL-183', '144P_ALL', 10, -4, FALSE), ('ALL-184', '144P_ALL', 11, -4, FALSE),
-- Hàng Y = -3
('ALL-185', '144P_ALL', -11, -3, FALSE), ('ALL-186', '144P_ALL', -10, -3, FALSE), ('ALL-187', '144P_ALL', -9, -3, FALSE), ('ALL-188', '144P_ALL', -8, -3, FALSE), ('ALL-189', '144P_ALL', -7, -3, FALSE), ('ALL-190', '144P_ALL', -6, -3, FALSE), ('ALL-191', '144P_ALL', -5, -3, FALSE), ('ALL-192', '144P_ALL', -4, -3, FALSE), ('ALL-193', '144P_ALL', -3, -3, FALSE), ('ALL-194', '144P_ALL', -2, -3, FALSE), ('ALL-195', '144P_ALL', -1, -3, FALSE), ('ALL-196', '144P_ALL', 0, -3, FALSE), ('ALL-197', '144P_ALL', 1, -3, FALSE), ('ALL-198', '144P_ALL', 2, -3, FALSE), ('ALL-199', '144P_ALL', 3, -3, FALSE), ('ALL-200', '144P_ALL', 4, -3, FALSE), ('ALL-201', '144P_ALL', 5, -3, FALSE), ('ALL-202', '144P_ALL', 6, -3, FALSE), ('ALL-203', '144P_ALL', 7, -3, FALSE), ('ALL-204', '144P_ALL', 8, -3, FALSE), ('ALL-205', '144P_ALL', 9, -3, FALSE), ('ALL-206', '144P_ALL', 10, -3, FALSE), ('ALL-207', '144P_ALL', 11, -3, FALSE),
-- Hàng Y = -2
('ALL-208', '144P_ALL', -11, -2, FALSE), ('ALL-209', '144P_ALL', -10, -2, FALSE), ('ALL-210', '144P_ALL', -9, -2, FALSE), ('ALL-211', '144P_ALL', -8, -2, FALSE), ('ALL-212', '144P_ALL', -7, -2, FALSE), ('ALL-213', '144P_ALL', -6, -2, FALSE), ('ALL-214', '144P_ALL', -5, -2, FALSE), ('ALL-215', '144P_ALL', -4, -2, FALSE), ('ALL-216', '144P_ALL', -3, -2, FALSE), ('ALL-217', '144P_ALL', -2, -2, FALSE), ('ALL-218', '144P_ALL', -1, -2, FALSE), ('ALL-219', '144P_ALL', 0, -2, FALSE), ('ALL-220', '144P_ALL', 1, -2, FALSE), ('ALL-221', '144P_ALL', 2, -2, FALSE), ('ALL-222', '144P_ALL', 3, -2, FALSE), ('ALL-223', '144P_ALL', 4, -2, FALSE), ('ALL-224', '144P_ALL', 5, -2, FALSE), ('ALL-225', '144P_ALL', 6, -2, FALSE), ('ALL-226', '144P_ALL', 7, -2, FALSE), ('ALL-227', '144P_ALL', 8, -2, FALSE), ('ALL-228', '144P_ALL', 9, -2, FALSE), ('ALL-229', '144P_ALL', 10, -2, FALSE), ('ALL-230', '144P_ALL', 11, -2, FALSE),
-- Hàng Y = -1
('ALL-231', '144P_ALL', -11, -1, FALSE), ('ALL-232', '144P_ALL', -10, -1, FALSE), ('ALL-233', '144P_ALL', -9, -1, FALSE), ('ALL-234', '144P_ALL', -8, -1, FALSE), ('ALL-235', '144P_ALL', -7, -1, FALSE), ('ALL-236', '144P_ALL', -6, -1, FALSE), ('ALL-237', '144P_ALL', -5, -1, FALSE), ('ALL-238', '144P_ALL', -4, -1, FALSE), ('ALL-239', '144P_ALL', -3, -1, FALSE), ('ALL-240', '144P_ALL', -2, -1, FALSE), ('ALL-241', '144P_ALL', -1, -1, FALSE), ('ALL-242', '144P_ALL', 0, -1, FALSE), ('ALL-243', '144P_ALL', 1, -1, FALSE), ('ALL-244', '144P_ALL', 2, -1, FALSE), ('ALL-245', '144P_ALL', 3, -1, FALSE), ('ALL-246', '144P_ALL', 4, -1, FALSE), ('ALL-247', '144P_ALL', 5, -1, FALSE), ('ALL-248', '144P_ALL', 6, -1, FALSE), ('ALL-249', '144P_ALL', 7, -1, FALSE), ('ALL-250', '144P_ALL', 8, -1, FALSE), ('ALL-251', '144P_ALL', 9, -1, FALSE), ('ALL-252', '144P_ALL', 10, -1, FALSE), ('ALL-253', '144P_ALL', 11, -1, FALSE),
-- Hàng Y = 0 (Lưu ý ô có tọa độ 0,0 là TRUE)
('ALL-254', '144P_ALL', -11, 0, FALSE), ('ALL-255', '144P_ALL', -10, 0, FALSE), ('ALL-256', '144P_ALL', -9, 0, FALSE), ('ALL-257', '144P_ALL', -8, 0, FALSE), ('ALL-258', '144P_ALL', -7, 0, FALSE), ('ALL-259', '144P_ALL', -6, 0, FALSE), ('ALL-260', '144P_ALL', -5, 0, FALSE), ('ALL-261', '144P_ALL', -4, 0, FALSE), ('ALL-262', '144P_ALL', -3, 0, FALSE), ('ALL-263', '144P_ALL', -2, 0, FALSE), ('ALL-264', '144P_ALL', -1, 0, FALSE), 
('ALL-265', '144P_ALL', 0, 0, TRUE), -- Ô GỐC TÂM NGẮM CHÍNH (MAIN CELL)
('ALL-266', '144P_ALL', 1, 0, FALSE), ('ALL-267', '144P_ALL', 2, 0, FALSE), ('ALL-268', '144P_ALL', 3, 0, FALSE), ('ALL-269', '144P_ALL', 4, 0, FALSE), ('ALL-270', '144P_ALL', 5, 0, FALSE), ('ALL-271', '144P_ALL', 6, 0, FALSE), ('ALL-272', '144P_ALL', 7, 0, FALSE), ('ALL-273', '144P_ALL', 8, 0, FALSE), ('ALL-274', '144P_ALL', 9, 0, FALSE), ('ALL-275', '144P_ALL', 10, 0, FALSE), ('ALL-276', '144P_ALL', 11, 0, FALSE),
-- Hàng Y = 1
('ALL-277', '144P_ALL', -11, 1, FALSE), ('ALL-278', '144P_ALL', -10, 1, FALSE), ('ALL-279', '144P_ALL', -9, 1, FALSE), ('ALL-280', '144P_ALL', -8, 1, FALSE), ('ALL-281', '144P_ALL', -7, 1, FALSE), ('ALL-282', '144P_ALL', -6, 1, FALSE), ('ALL-283', '144P_ALL', -5, 1, FALSE), ('ALL-284', '144P_ALL', -4, 1, FALSE), ('ALL-285', '144P_ALL', -3, 1, FALSE), ('ALL-286', '144P_ALL', -2, 1, FALSE), ('ALL-287', '144P_ALL', -1, 1, FALSE), ('ALL-288', '144P_ALL', 0, 1, FALSE), ('ALL-289', '144P_ALL', 1, 1, FALSE), ('ALL-290', '144P_ALL', 2, 1, FALSE), ('ALL-291', '144P_ALL', 3, 1, FALSE), ('ALL-292', '144P_ALL', 4, 1, FALSE), ('ALL-293', '144P_ALL', 5, 1, FALSE), ('ALL-294', '144P_ALL', 6, 1, FALSE), ('ALL-295', '144P_ALL', 7, 1, FALSE), ('ALL-296', '144P_ALL', 8, 1, FALSE), ('ALL-297', '144P_ALL', 9, 1, FALSE), ('ALL-298', '144P_ALL', 10, 1, FALSE), ('ALL-299', '144P_ALL', 11, 1, FALSE),
-- Hàng Y = 2
('ALL-300', '144P_ALL', -11, 2, FALSE), ('ALL-301', '144P_ALL', -10, 2, FALSE), ('ALL-302', '144P_ALL', -9, 2, FALSE), ('ALL-303', '144P_ALL', -8, 2, FALSE), ('ALL-304', '144P_ALL', -7, 2, FALSE), ('ALL-305', '144P_ALL', -6, 2, FALSE), ('ALL-306', '144P_ALL', -5, 2, FALSE), ('ALL-307', '144P_ALL', -4, 2, FALSE), ('ALL-308', '144P_ALL', -3, 2, FALSE), ('ALL-309', '144P_ALL', -2, 2, FALSE), ('ALL-310', '144P_ALL', -1, 2, FALSE), ('ALL-311', '144P_ALL', 0, 2, FALSE), ('ALL-312', '144P_ALL', 1, 2, FALSE), ('ALL-313', '144P_ALL', 2, 2, FALSE), ('ALL-314', '144P_ALL', 3, 2, FALSE), ('ALL-315', '144P_ALL', 4, 2, FALSE), ('ALL-316', '144P_ALL', 5, 2, FALSE), ('ALL-317', '144P_ALL', 6, 2, FALSE), ('ALL-318', '144P_ALL', 7, 2, FALSE), ('ALL-319', '144P_ALL', 8, 2, FALSE), ('ALL-320', '144P_ALL', 9, 2, FALSE), ('ALL-321', '144P_ALL', 10, 2, FALSE), ('ALL-322', '144P_ALL', 11, 2, FALSE),
-- Hàng Y = 3
('ALL-323', '144P_ALL', -11, 3, FALSE), ('ALL-324', '144P_ALL', -10, 3, FALSE), ('ALL-325', '144P_ALL', -9, 3, FALSE), ('ALL-326', '144P_ALL', -8, 3, FALSE), ('ALL-327', '144P_ALL', -7, 3, FALSE), ('ALL-328', '144P_ALL', -6, 3, FALSE), ('ALL-329', '144P_ALL', -5, 3, FALSE), ('ALL-330', '144P_ALL', -4, 3, FALSE), ('ALL-331', '144P_ALL', -3, 3, FALSE), ('ALL-332', '144P_ALL', -2, 3, FALSE), ('ALL-333', '144P_ALL', -1, 3, FALSE), ('ALL-334', '144P_ALL', 0, 3, FALSE), ('ALL-335', '144P_ALL', 1, 3, FALSE), ('ALL-336', '144P_ALL', 2, 3, FALSE), ('ALL-337', '144P_ALL', 3, 3, FALSE), ('ALL-338', '144P_ALL', 4, 3, FALSE), ('ALL-339', '144P_ALL', 5, 3, FALSE), ('ALL-340', '144P_ALL', 6, 3, FALSE), ('ALL-341', '144P_ALL', 7, 3, FALSE), ('ALL-342', '144P_ALL', 8, 3, FALSE), ('ALL-343', '144P_ALL', 9, 3, FALSE), ('ALL-344', '144P_ALL', 10, 3, FALSE), ('ALL-345', '144P_ALL', 11, 3, FALSE),
-- Hàng Y = 4
('ALL-346', '144P_ALL', -11, 4, FALSE), ('ALL-347', '144P_ALL', -10, 4, FALSE), ('ALL-348', '144P_ALL', -9, 4, FALSE), ('ALL-349', '144P_ALL', -8, 4, FALSE), ('ALL-350', '144P_ALL', -7, 4, FALSE), ('ALL-351', '144P_ALL', -6, 4, FALSE), ('ALL-352', '144P_ALL', -5, 4, FALSE), ('ALL-353', '144P_ALL', -4, 4, FALSE), ('ALL-354', '144P_ALL', -3, 4, FALSE), ('ALL-355', '144P_ALL', -2, 4, FALSE), ('ALL-356', '144P_ALL', -1, 4, FALSE), ('ALL-357', '144P_ALL', 0, 4, FALSE), ('ALL-358', '144P_ALL', 1, 4, FALSE), ('ALL-359', '144P_ALL', 2, 4, FALSE), ('ALL-360', '144P_ALL', 3, 4, FALSE), ('ALL-361', '144P_ALL', 4, 4, FALSE), ('ALL-362', '144P_ALL', 5, 4, FALSE), ('ALL-363', '144P_ALL', 6, 4, FALSE), ('ALL-364', '144P_ALL', 7, 4, FALSE), ('ALL-365', '144P_ALL', 8, 4, FALSE), ('ALL-366', '144P_ALL', 9, 4, FALSE), ('ALL-367', '144P_ALL', 10, 4, FALSE), ('ALL-368', '144P_ALL', 11, 4, FALSE),
-- Hàng Y = 5
('ALL-369', '144P_ALL', -11, 5, FALSE), ('ALL-370', '144P_ALL', -10, 5, FALSE), ('ALL-371', '144P_ALL', -9, 5, FALSE), ('ALL-372', '144P_ALL', -8, 5, FALSE), ('ALL-373', '144P_ALL', -7, 5, FALSE), ('ALL-374', '144P_ALL', -6, 5, FALSE), ('ALL-375', '144P_ALL', -5, 5, FALSE), ('ALL-376', '144P_ALL', -4, 5, FALSE), ('ALL-377', '144P_ALL', -3, 5, FALSE), ('ALL-378', '144P_ALL', -2, 5, FALSE), ('ALL-379', '144P_ALL', -1, 5, FALSE), ('ALL-380', '144P_ALL', 0, 5, FALSE), ('ALL-381', '144P_ALL', 1, 5, FALSE), ('ALL-382', '144P_ALL', 2, 5, FALSE), ('ALL-383', '144P_ALL', 3, 5, FALSE), ('ALL-384', '144P_ALL', 4, 5, FALSE), ('ALL-385', '144P_ALL', 5, 5, FALSE), ('ALL-386', '144P_ALL', 6, 5, FALSE), ('ALL-387', '144P_ALL', 7, 5, FALSE), ('ALL-388', '144P_ALL', 8, 5, FALSE), ('ALL-389', '144P_ALL', 9, 5, FALSE), ('ALL-390', '144P_ALL', 10, 5, FALSE), ('ALL-391', '144P_ALL', 11, 5, FALSE),
-- Hàng Y = 6
('ALL-392', '144P_ALL', -11, 6, FALSE), ('ALL-393', '144P_ALL', -10, 6, FALSE), ('ALL-394', '144P_ALL', -9, 6, FALSE), ('ALL-395', '144P_ALL', -8, 6, FALSE), ('ALL-396', '144P_ALL', -7, 6, FALSE), ('ALL-397', '144P_ALL', -6, 6, FALSE), ('ALL-398', '144P_ALL', -5, 6, FALSE), ('ALL-399', '144P_ALL', -4, 6, FALSE), ('ALL-400', '144P_ALL', -3, 6, FALSE), ('ALL-401', '144P_ALL', -2, 6, FALSE), ('ALL-402', '144P_ALL', -1, 6, FALSE), ('ALL-403', '144P_ALL', 0, 6, FALSE), ('ALL-404', '144P_ALL', 1, 6, FALSE), ('ALL-405', '144P_ALL', 2, 6, FALSE), ('ALL-406', '144P_ALL', 3, 6, FALSE), ('ALL-407', '144P_ALL', 4, 6, FALSE), ('ALL-408', '144P_ALL', 5, 6, FALSE), ('ALL-409', '144P_ALL', 6, 6, FALSE), ('ALL-410', '144P_ALL', 7, 6, FALSE), ('ALL-411', '144P_ALL', 8, 6, FALSE), ('ALL-412', '144P_ALL', 9, 6, FALSE), ('ALL-413', '144P_ALL', 10, 6, FALSE), ('ALL-414', '144P_ALL', 11, 6, FALSE),
-- Hàng Y = 7
('ALL-415', '144P_ALL', -11, 7, FALSE), ('ALL-416', '144P_ALL', -10, 7, FALSE), ('ALL-417', '144P_ALL', -9, 7, FALSE), ('ALL-418', '144P_ALL', -8, 7, FALSE), ('ALL-419', '144P_ALL', -7, 7, FALSE), ('ALL-420', '144P_ALL', -6, 7, FALSE), ('ALL-421', '144P_ALL', -5, 7, FALSE), ('ALL-422', '144P_ALL', -4, 7, FALSE), ('ALL-423', '144P_ALL', -3, 7, FALSE), ('ALL-424', '144P_ALL', -2, 7, FALSE), ('ALL-425', '144P_ALL', -1, 7, FALSE), ('ALL-426', '144P_ALL', 0, 7, FALSE), ('ALL-427', '144P_ALL', 1, 7, FALSE), ('ALL-428', '144P_ALL', 2, 7, FALSE), ('ALL-429', '144P_ALL', 3, 7, FALSE), ('ALL-430', '144P_ALL', 4, 7, FALSE), ('ALL-431', '144P_ALL', 5, 7, FALSE), ('ALL-432', '144P_ALL', 6, 7, FALSE), ('ALL-433', '144P_ALL', 7, 7, FALSE), ('ALL-434', '144P_ALL', 8, 7, FALSE), ('ALL-435', '144P_ALL', 9, 7, FALSE), ('ALL-436', '144P_ALL', 10, 7, FALSE), ('ALL-437', '144P_ALL', 11, 7, FALSE),
-- Hàng Y = 8
('ALL-438', '144P_ALL', -11, 8, FALSE), ('ALL-439', '144P_ALL', -10, 8, FALSE), ('ALL-440', '144P_ALL', -9, 8, FALSE), ('ALL-441', '144P_ALL', -8, 8, FALSE), ('ALL-442', '144P_ALL', -7, 8, FALSE), ('ALL-443', '144P_ALL', -6, 8, FALSE), ('ALL-444', '144P_ALL', -5, 8, FALSE), ('ALL-445', '144P_ALL', -4, 8, FALSE), ('ALL-446', '144P_ALL', -3, 8, FALSE), ('ALL-447', '144P_ALL', -2, 8, FALSE), ('ALL-448', '144P_ALL', -1, 8, FALSE), ('ALL-449', '144P_ALL', 0, 8, FALSE), ('ALL-450', '144P_ALL', 1, 8, FALSE), ('ALL-451', '144P_ALL', 2, 8, FALSE), ('ALL-452', '144P_ALL', 3, 8, FALSE), ('ALL-453', '144P_ALL', 4, 8, FALSE), ('ALL-454', '144P_ALL', 5, 8, FALSE), ('ALL-455', '144P_ALL', 6, 8, FALSE), ('ALL-456', '144P_ALL', 7, 8, FALSE), ('ALL-457', '144P_ALL', 8, 8, FALSE), ('ALL-458', '144P_ALL', 9, 8, FALSE), ('ALL-459', '144P_ALL', 10, 8, FALSE), ('ALL-460', '144P_ALL', 11, 8, FALSE),
-- Hàng Y = 9
('ALL-461', '144P_ALL', -11, 9, FALSE), ('ALL-462', '144P_ALL', -10, 9, FALSE), ('ALL-463', '144P_ALL', -9, 9, FALSE), ('ALL-464', '144P_ALL', -8, 9, FALSE), ('ALL-465', '144P_ALL', -7, 9, FALSE), ('ALL-466', '144P_ALL', -6, 9, FALSE), ('ALL-467', '144P_ALL', -5, 9, FALSE), ('ALL-468', '144P_ALL', -4, 9, FALSE), ('ALL-469', '144P_ALL', -3, 9, FALSE), ('ALL-470', '144P_ALL', -2, 9, FALSE), ('ALL-471', '144P_ALL', -1, 9, FALSE), ('ALL-472', '144P_ALL', 0, 9, FALSE), ('ALL-473', '144P_ALL', 1, 9, FALSE), ('ALL-474', '144P_ALL', 2, 9, FALSE), ('ALL-475', '144P_ALL', 3, 9, FALSE), ('ALL-476', '144P_ALL', 4, 9, FALSE), ('ALL-477', '144P_ALL', 5, 9, FALSE), ('ALL-478', '144P_ALL', 6, 9, FALSE), ('ALL-479', '144P_ALL', 7, 9, FALSE), ('ALL-480', '144P_ALL', 8, 9, FALSE), ('ALL-481', '144P_ALL', 9, 9, FALSE), ('ALL-482', '144P_ALL', 10, 9, FALSE), ('ALL-483', '144P_ALL', 11, 9, FALSE),
-- Hàng Y = 10
('ALL-484', '144P_ALL', -11, 10, FALSE), ('ALL-485', '144P_ALL', -10, 10, FALSE), ('ALL-486', '144P_ALL', -9, 10, FALSE), ('ALL-487', '144P_ALL', -8, 10, FALSE), ('ALL-488', '144P_ALL', -7, 10, FALSE), ('ALL-489', '144P_ALL', -6, 10, FALSE), ('ALL-490', '144P_ALL', -5, 10, FALSE), ('ALL-491', '144P_ALL', -4, 10, FALSE), ('ALL-492', '144P_ALL', -3, 10, FALSE), ('ALL-493', '144P_ALL', -2, 10, FALSE), ('ALL-494', '144P_ALL', -1, 10, FALSE), ('ALL-495', '144P_ALL', 0, 10, FALSE), ('ALL-496', '144P_ALL', 1, 10, FALSE), ('ALL-497', '144P_ALL', 2, 10, FALSE), ('ALL-498', '144P_ALL', 3, 10, FALSE), ('ALL-499', '144P_ALL', 4, 10, FALSE), ('ALL-500', '144P_ALL', 5, 10, FALSE), ('ALL-501', '144P_ALL', 6, 10, FALSE), ('ALL-502', '144P_ALL', 7, 10, FALSE), ('ALL-503', '144P_ALL', 8, 10, FALSE), ('ALL-504', '144P_ALL', 9, 10, FALSE), ('ALL-505', '144P_ALL', 10, 10, FALSE), ('ALL-506', '144P_ALL', 11, 10, FALSE),
-- Hàng Y = 11
('ALL-507', '144P_ALL', -11, 11, FALSE), ('ALL-508', '144P_ALL', -10, 11, FALSE), ('ALL-509', '144P_ALL', -9, 11, FALSE), ('ALL-510', '144P_ALL', -8, 11, FALSE), ('ALL-511', '144P_ALL', -7, 11, FALSE), ('ALL-512', '144P_ALL', -6, 11, FALSE), ('ALL-513', '144P_ALL', -5, 11, FALSE), ('ALL-514', '144P_ALL', -4, 11, FALSE), ('ALL-515', '144P_ALL', -3, 11, FALSE), ('ALL-516', '144P_ALL', -2, 11, FALSE), ('ALL-517', '144P_ALL', -1, 11, FALSE), ('ALL-518', '144P_ALL', 0, 11, FALSE), ('ALL-519', '144P_ALL', 1, 11, FALSE), ('ALL-520', '144P_ALL', 2, 11, FALSE), ('ALL-521', '144P_ALL', 3, 11, FALSE), ('ALL-522', '144P_ALL', 4, 11, FALSE), ('ALL-523', '144P_ALL', 5, 11, FALSE), ('ALL-524', '144P_ALL', 6, 11, FALSE), ('ALL-525', '144P_ALL', 7, 11, FALSE), ('ALL-526', '144P_ALL', 8, 11, FALSE), ('ALL-527', '144P_ALL', 9, 11, FALSE), ('ALL-528', '144P_ALL', 10, 11, FALSE), ('ALL-529', '144P_ALL', 11, 11, FALSE);

INSERT INTO `targets` (`id`, `name`, `description`) 
VALUES
('PATTERN_MAIN', 'Ô chính (Main)', 'Chỉ áp dụng lên mục tiêu nằm ở ô chính (Main) của Pattern.'),
('PATTERN_SPLASH', 'Các ô phụ (Splash)', 'Chỉ áp dụng lên các mục tiêu nằm ở các ô phụ (Splash) của Pattern, không bao gồm ô chính.'),
('PATTERN_ALL', 'Toàn bộ Pattern', 'Áp dụng lên tất cả mục tiêu trong Pattern, bao gồm cả ô chính (Main) và các ô phụ (Splash).')
AS new_data 
ON DUPLICATE KEY UPDATE 
    `name` = new_data.`name`, 
    `description` = new_data.`description`,
    `is_active` = TRUE;

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL1','Blast Caster','Class/Caster/Blast_Caster.png','Caster','Class/Caster.png', 2, 4, 3), -- Bắn đường thẳng xa
('CL2','Chain Caster','Class/Caster/Chain_Caster.png','Caster','Class/Caster.png', 2, 4, 3), -- Giật sét lan
('CL3','Core Caster','Class/Caster/Core_Caster.png','Caster','Class/Caster.png', 2, 4, 3), -- Caster đơn mục tiêu chuẩn
('CL4','Mech-Accord Caster','Class/Caster/Mech-Accord_Caster.png','Caster','Class/Caster.png', 2, 4, 3), -- Điều khiển drone
('CL5','Mystic Caster','Class/Caster/Mystic_Caster.png','Caster','Class/Caster.png', 2, 4, 3), -- Tích vận công
('CL6','Phalanx Caster','Class/Caster/Phalanx_Caster.png','Caster','Class/Caster.png', 2, 4, 2), -- Đánh diện rộng xung quanh mình
('CL7','Primal Caster','Class/Caster/Primal_Caster.png','Caster','Class/Caster.png', 2, 4, 3), -- Gây hiệu ứng nguyên tố
('CL8','Shaper Caster','Class/Caster/Shaper_Caster.png','Caster','Class/Caster.png', 2, 4, 3),
('CL9','Splash Caster','Class/Caster/Splash_Caster.png','Caster','Class/Caster.png', 2, 4,3);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL10','Arts Protector Defender','Class/Defender/Arts_Protector_Defender.png','Defender','Class/Defender.png', 2, 3, 1),
('CL11','Duelist Defender','Class/Defender/Duelist_Defender.png','Defender','Class/Defender.png', 2, 3, 1),
('CL12','Fortress Defender','Class/Defender/Fortress_Defender.png','Defender','Class/Defender.png', 1, 2, 4), -- Bắn pháo tầm xa khi không chặn địch
('CL13','Guardian Defender','Class/Defender/Guardian_Defender.png','Defender','Class/Defender.png', 2, 3, 1),
('CL14','Juggernaut Defender','Class/Defender/Juggernaut_Defender.png','Defender','Class/Defender.png', 1, 2, 1),
('CL15','Protector Defender','Class/Defender/Protector_Defender.png','Defender','Class/Defender.png', 1, 2, 1),
('CL16','Sentinel Protector Defender','Class/Defender/Sentinel_Protector_Defender.png','Defender','Class/Defender.png', 2, 3,2);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL17','Arts Fighter Guard','Class/Guard/Arts_Fighter_Guard.png','Guard','Class/Guard.png', 2, 4, 1),
('CL18','Centurion Guard','Class/Guard/Centurion_Guard.png','Guard','Class/Guard.png', 2, 4, 1), -- Đánh lan các ô trước mặt
('CL19','Crusher Guard','Class/Guard/Crusher_Guard.png','Guard','Class/Guard.png', 2, 4, 1),
('CL20','Dreadnought Guard','Class/Guard/Dreadnought_Guard.png','Guard','Class/Guard.png', 2, 4, 1),
('CL21','Fighter Guard','Class/Guard/Fighter_Guard.png','Guard','Class/Guard.png', 3, 5, 1), -- Đấm tay đôi
('CL22','Instructor Guard','Class/Guard/Instructor_Guard.png','Guard','Class/Guard.png', 2, 4, 2), -- Đứng sau gank hộ tank
('CL23','Liberator Guard','Class/Guard/Liberator_Guard.png','Guard','Class/Guard.png', 2, 4, 2), -- Tích kiếm đánh lan
('CL24','Lord Guard','Class/Guard/Lord_Guard.png','Guard','Class/Guard.png', 2, 4, 2), -- Guard bắn kiếm tầm xa
('CL25','Musha Guard','Class/Guard/Musha_Guard.png','Guard','Class/Guard.png', 2, 4, 1),
('CL26','Reaper Guard','Class/Guard/Reaper_Guard.png','Guard','Class/Guard.png', 2, 4, 1),
('CL27','Swordmaster Guard','Class/Guard/Swordmaster_Guard.png','Guard','Class/Guard.png', 2, 4,1);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL28','Chain Medic','Class/Medic/Chain_Medic.png','Medic','Class/Medic.png', 2, 4, 3),
('CL29','Incantation Medic','Class/Medic/Incantation_Medic.png','Medic','Class/Medic.png', 2, 4, 3), -- Medic thực chất là Caster hút máu
('CL30','Medic Medic','Class/Medic/Medic_Medic.png','Medic','Class/Medic.png', 2, 4, 3),
('CL31','Multi-target Medic','Class/Medic/Multi-target_Medic.png','Medic','Class/Medic.png', 2, 4, 3),
('CL32','Therapist Medic','Class/Medic/Therapist_Medic.png','Medic','Class/Medic.png', 3, 5, 4), -- Tầm buff rất xa
('CL33','Wandering Medic','Class/Medic/Wandering_Medic.png','Medic','Class/Medic.png', 2, 4,3);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL34','Artilleryman Sniper','Class/Sniper/Artilleryman_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 4), -- Bắn AOE siêu xa
('CL35','Besieger Sniper','Class/Sniper/Besieger_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 4), -- Bắn hạng nặng ưu tiên địch nặng
('CL36','Deadeye Sniper','Class/Sniper/Deadeye_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 4), -- Bắn tỉa tầm xa nhất cơ bản
('CL37','Flinger Sniper','Class/Sniper/Flinger_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 3),
('CL38','Heavyshooter Sniper','Class/Sniper/Heavyshooter_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 2), -- Sát thương cao nhưng tầm ngắn
('CL39','Hunter Sniper','Class/Sniper/Hunter_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 3),
('CL40','Marksman Sniper','Class/Sniper/Marksman_Sniper.png','Sniper','Class/Sniper.png', 2, 4, 3), -- Diệt drone tiêu chuẩn
('CL41','Spreadshooter Sniper','Class/Sniper/Spreadshooter_Sniper.png','Sniper','Class/Sniper.png', 2, 4,2);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL42','Ambusher Specialist','Class/Specialist/Ambusher_Specialist.png','Specialist','Class/Specialist.png', 3, 5, 2), -- Đánh AOE quanh mình
('CL43','Dollkeeper Specialist','Class/Specialist/Dollkeeper_Specialist.png','Specialist','Class/Specialist.png', 3, 5, 1),
('CL44','Executor Specialist','Class/Specialist/Executor_Specialist.png','Specialist','Class/Specialist.png', 4, 6, 1), -- Ám sát nhanh
('CL45','Geek Specialist','Class/Specialist/Geek_Specialist.png','Specialist','Class/Specialist.png', 3, 5, 3), -- Bắn tầm xa gây hiệu ứng tự hại
('CL46','Hookmaster Specialist','Class/Specialist/Hookmaster_Specialist.png','Specialist','Class/Specialist.png', 2, 4, 3), -- Kéo địch từ xa
('CL47','Merchant Specialist','Class/Specialist/Merchant_Specialist.png','Specialist','Class/Specialist.png', 3, 5, 1),
('CL48','Push Stroker Specialist','Class/Specialist/Push_Stroker_Specialist.png','Specialist','Class/Specialist.png', 2, 4, 1), -- Đẩy địch trước mặt
('CL49','Trapmaster Specialist','Class/Specialist/Trapmaster_Specialist.png','Specialist','Class/Specialist.png', 3, 5,3);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL50','Abjurer Supporter','Class/Supporter/Abjurer_Supporter.png','Supporter','Class/Supporter.png', 2, 4, 3),
('CL51','Artificer Supporter','Class/Supporter/Artificer_Supporter.png','Supporter','Class/Supporter.png', 2, 4, 1), -- Trợ chiến cận chiến
('CL52','Bard Supporter','Class/Supporter/Bard_Supporter.png','Supporter','Class/Supporter.png', 2, 4, 2), -- Aura xung quanh bản thân
('CL53','Decel Binder Supporter','Class/Supporter/Decel_Binder_Supporter.png','Supporter','Class/Supporter.png', 2, 4, 3), -- Làm chậm tầm xa
('CL54','Hexer Supporter','Class/Supporter/Hexer_Supporter.png','Supporter','Class/Supporter.png', 2, 4, 3), -- Nguyền rủa tầm xa
('CL55','Ritualist Supporter','Class/Supporter/Ritualist_Supporter.png','Supporter','Class/Supporter.png', 2, 4, 3),
('CL56','Summoner Supporter','Class/Supporter/Summoner_Supporter.png','Supporter','Class/Supporter.png', 3, 5,3);

INSERT INTO CLASSES (id, sub_type, sub_image, main_type, main_image, movement_range, movement_poINT, attack_range) values 
('CL57','Agent_Vanguard','Class/Vanguard/Agent_Vanguard.png','Vanguard','Class/Vanguard.png', 4, 6, 2), -- Vừa cận chiến vừa ném xa kiếm DP
('CL58','Charger_Vanguard','Class/Vanguard/Charger_Vanguard.png','Vanguard','Class/Vanguard.png', 3, 5, 1),
('CL59','Pioneer_Vanguard','Class/Vanguard/Pioneer_Vanguard.png','Vanguard','Class/Vanguard.png', 3, 5, 1),
('CL60','Standard_Bearer_Vanguard','Class/Vanguard/Standard_Bearer_Vanguard.png','Vanguard','Class/Vanguard.png', 2, 4, 0), -- Cầm cờ không thể tấn công khi bật kỹ năng
('CL61','Tactician_Vanguard','Class/Vanguard/Tactician_Vanguard.png','Vanguard','Class/Vanguard.png', 2, 4,3);

INSERT INTO stats (name) VALUES
('health'),
('physical_attack'),
('physical_defense'),
('magical_attack'),
('magical_defense'),
('chemical_attack'),
('chemical_defense'),
('atomic_attack'),
('atomic_defense'),
('mental_attack'),
('mental_defense'),
('speed'),
('critical_damage_rate'),
('critical_rate'),
('critical_resistance_rate'),
('ignore_critical_rate'),
('penetration_rate'),
('penetration_resistance_rate'),
('evasion_rate'),
('damage_absorption_rate'),
('ignore_damage_absorption_rate'),
('absorbed_damage_rate'),
('vitality_regeneration_rate'),
('vitality_regeneration_resistance_rate'),
('accuracy_rate'),
('lifesteal_rate'),
('shield_strength'),
('tenacity'),
('resistance_rate'),
('combo_rate'),
('ignore_combo_rate'),
('combo_damage_rate'),
('combo_resistance_rate'),
('stun_rate'),
('ignore_stun_rate'),
('reflection_rate'),
('ignore_reflection_rate'),
('reflection_damage_rate'),
('reflection_resistance_rate'),
('mana'),
('mana_regeneration_rate'),
('damage_to_different_faction_rate'),
('resistance_to_different_faction_rate'),
('damage_to_same_faction_rate'),
('resistance_to_same_faction_rate'),
('normal_damage_rate'),
('normal_resistance_rate'),
('skill_damage_rate'),
('skill_resistance_rate');

INSERT INTO `skill_sub_types` (`sub_type_code`, `name`, `description`) 
VALUES
('DAMAGE',   'Tấn công',         'Kỹ năng chuyên gây sát thương trực tiếp lên mục tiêu.'),
('HEAL',     'Hồi máu',          'Kỹ năng phục hồi sinh lực (HP/Máu) cho mục tiêu.'),
('BUFF',     'Hỗ trợ (Tốt)',     'Tăng chỉ số thuộc tính, tạo khiên hoặc ban hiệu ứng có lợi.'),
('DEBUFF',   'Nguyền rủa (Xấu)', 'Giảm chỉ số thuộc tính hoặc gieo các hiệu ứng bất lợi cho địch.'),
('CONTROL',  'Khống chế',        'Gây các trạng thái làm mất quyền hành động (Choáng, Đóng băng, Câm lặng).'),
('CLEANSE',  'Giải hiệu ứng',    'Xóa bỏ các hiệu ứng bất lợi cho đồng đội hoặc xóa buff tốt của địch.'),
('SUMMON',   'Triệu hồi',        'Tạo ra đệ tử, quái vật hoặc vật thể hỗ trợ trên sân đấu.')
AS new_data
ON DUPLICATE KEY UPDATE 
    `name` = new_data.`name`, 
    `description` = new_data.`description`;

INSERT INTO realm_steps (id, order_index, code_name, display_name) VALUES
(1, 1, 'TRANSCENDENT', 'Transcendent'),
(2, 2, 'DETACHED', 'Detached'),
(3, 3, 'SUPREME_POWER', 'Supreme Power'),
(4, 4, 'SOVEREIGN', 'Sovereign'),
(5, 5, 'FLAWLESS', 'Flawless'),
(6, 6, 'PINNACLE', 'Pinnacle'),
(7, 7, 'ULTIMATE_DAO', 'Ultimate Dao'),
(8, 8, 'ORIGIN_SOURCE', 'Origin Source'),
(9, 9, 'PRIMORDIAL', 'Primordial'),
(10, 10, 'MYSTIC', 'Mystic'),
(11, 11, 'SAINT', 'SaINT'),
(12, 12, 'HEAVENLY_FATE', 'Heavenly Fate'),
(13, 13, 'DAO_EMBODIMENT', 'Dao Embodiment'),
(14, 14, 'MYRIAD_DAOS', 'Myriad Daos'),
(15, 15, 'DIVINE', 'Divine'),
(16, 16, 'APOCALYPSE', 'Apocalypse'),
(17, 17, 'MYRIAD_PHENOMENA', 'Myriad Phenomena'),
(18, 18, 'CREATION_LORD', 'Creation Lord'),
(19, 19, 'IMMORTAL', 'Immortal'),
(20, 20, 'ETERNAL', 'Eternal');

INSERT INTO realm_ascensions (order_index, code_name, display_name) VALUES
(1, 'APPRENTICE', 'Apprentice'),
(2, 'MARTIAL_WARRIOR', 'Martial Warrior'),
(3, 'SPIRIT_MASTER', 'Spirit Master'),
(4, 'GRANDMASTER', 'Grandmaster'),
(5, 'MARTIAL_MASTER', 'Martial Master'),
(6, 'KING', 'King'),
(7, 'EMPEROR', 'Emperor'),
(8, 'HEAVENLY_KING', 'Heavenly King'),
(9, 'HEAVENLY_EMPEROR', 'Heavenly Emperor'),
(10, 'HEAVENLY_MONARCH', 'Heavenly Monarch'),
(11, 'HEAVENLY_VENERABLE', 'Heavenly Venerable'),
(12, 'SOVEREIGN_EMPEROR', 'Sovereign Emperor'),
(13, 'GREAT_EMPEROR', 'Great Emperor'),
(14, 'ANCIENT_EMPEROR', 'Ancient Emperor'),
(15, 'ANCESTRAL_EMPEROR', 'Ancestral Emperor'),
(16, 'SUPREME', 'Supreme'),
(17, 'PARAMOUNT', 'Paramount'),
(18, 'ULTIMATE_DAO', 'Ultimate Dao'),
(19, 'DAO_MONARCH', 'Dao Monarch'),
(20, 'DAO_VENERABLE', 'Dao Venerable'),
(21, 'DAO_ANCESTOR', 'Dao Ancestor'),
(22, 'DIVINE_KING', 'Divine King'),
(23, 'DIVINE_SAINT', 'Divine SaINT'),
(24, 'DIVINE_EMPEROR', 'Divine Emperor'),
(25, 'DIVINE_ANCESTOR', 'Divine Ancestor'),
(26, 'FINALITY', 'Finality');

INSERT INTO realm_majors (order_index, code_name, display_name) VALUES
(1, 'LUMLIA', 'Lumlia (Perceiver)'),
(2, 'NYXLIA', 'Nyxlia (Controller)'),
(3, 'SOLTHLIA', 'Solthlia (Master)'),
(4, 'DRAVLIA', 'Dravlia (Tamer)'),
(5, 'PYTHERLIA', 'Pytherlia (Wielder)'),
(6, 'FAYLIA', 'Faylia (Stabilizer)'),
(7, 'OBLIVIA', 'Oblivia (Synchronizer)'),
(8, 'MYTHLIA', 'Mythlia (Refiner)'),
(9, 'KYTHERLIA', 'Kytherlia (Suppressor)'),
(10, 'AELLIA', 'Aellia (Coordinator)'),
(11, 'VYLORIA', 'Vyloria (Enhancer)'),
(12, 'ZERLIA', 'Zerlia (Adapter)'),
(13, 'QUENLIA', 'Quenlia (Specialist)'),
(14, 'THYRLIA', 'Thyrlia (Optimizer)'),
(15, 'ORVALIA', 'Orvalia (Ruler)'),
(16, 'CYRALIA', 'Cyralia (Supreme Sovereign)'),
(17, 'EPHILIA', 'Ephilia (Transcender)'),
(18, 'ROVLIA', 'Rovlia (Limit Breaker)'),
(19, 'SYLPHLIA', 'Sylphlia (Omnipotent)'),
(20, 'NYVALIA', 'Nyvalia (Perfect One)'),
(21, 'RINELIA', 'Rinelia (True Perfectionist)'),
(22, 'VELOLIA', 'Velolia (Exquisite Perfectionist)'),
(23, 'SERALIA', 'Seralia (Pure Perfectionist)'),
(24, 'AURELIA', 'Aurelia (Sublime Perfectionist)'),
(25, 'ELALIA', 'Elalia (Mystic Perfectionist)'),
(26, 'THALOLIA', 'Thalolia (Ultimate Perfectionist)'),
(27, 'VALELIA', 'Valelia (Flawless One)'),
(28, 'CAELIA', 'Caelia (Immaculate One)'),
(29, 'AETHERLIA', 'Aetherlia (Unblemished One)'),
(30, 'ARTALIA', 'Artalia (Micro-Inceptionist)'),
(31, 'MICRALIA', 'Micralia (Micro-Observer)'),
(32, 'ATOMELIA', 'Atomelia (Micro-Cognizant)'),
(33, 'PARTELIA', 'Partelia (Micro-Penetrator)'),
(34, 'QUANTILIA', 'Quantilia (Micro-Enlightened)'),
(35, 'ESSELIA', 'Esselia (Micro-Truth Seeker)'),
(36, 'SUBTERIA', 'Subteria (Micro-Mystic)'),
(37, 'FUNDALIA', 'Fundalia (Micro-Originator)'),
(38, 'PRIMELIA', 'Primelia (Micro-Extreme)'),
(39, 'ARCHELIA', 'Archelia (Non-Actionist)'),
(40, 'BERTALIA', 'Bertalia (Formless One)'),
(41, 'FORMELIA', 'Formelia (Form-Detached One)'),
(42, 'ASTERLIA', 'Asterlia (Form-Breaker)'),
(43, 'VELTHLIA', 'Velthlia (Form-Concealer)'),
(44, 'EIDORLIA', 'Eidorlia (Form-Illusionist)'),
(45, 'NORELIA', 'Norelia (Void-Formed One)'),
(46, 'CAELORLIA', 'Caelorlia (Ethereal-Formed One)'),
(47, 'ABYSSLIA', 'Abysslia (True-Formed One)'),
(48, 'ORINERLIA', 'Orinerlia (Origin-Formed One)'),
(49, 'ZENITHLIA', 'Zenithlia (Shadowless One)'),
(50, 'MATELIA', 'Matelia (Assimilator)'),
(51, 'CORLIA', 'Corlia (Fuser)'),
(52, 'SYNLIAN', 'Synlia (Unifier)'),
(53, 'MERLIA', 'Merlia (Converger)'),
(54, 'UNILIA', 'Unilia (Oneness Integrator)'),
(55, 'ASSIMLIA', 'Assimlia (Deep Integrator)'),
(56, 'HOMELIA', 'Homelia (Same-Origin One)'),
(57, 'AEQULIA', 'Aequlia (Same-Substance One)'),
(58, 'OMNILIA', 'Omnilia (Same-Body One)'),
(59, 'TOTALLIA', 'Totallia (Great Harmony One)'),
(60, 'NAMELIA', 'Namelia (True Will One)'),
(61, 'MENTHALIA', 'Menthalia (Will Igniter)'),
(62, 'VOLUNTLIA', 'Voluntlia (Will Mover)'),
(63, 'CLARILIA', 'Clarilia (Will Enlightened)'),
(64, 'VERILIA', 'Verilia (True Will Practitioner)'),
(65, 'DEEPLIA', 'Deeplia (Deep Will Master)'),
(66, 'MYSTLIA', 'Mystlia (Mystic Will Master)'),
(67, 'VERITIA', 'Veritia (Origin Will Master)'),
(68, 'ABSOLIA', 'Absolia (Extreme Will Master)'),
(69, 'TRUTHLIA', 'Truthlia (Grand Will Master)'),
(70, 'PHETALIA', 'Phetalia (Selfless One)'),
(71, 'EGOLIA', 'Egolia (Ego-Detached One)'),
(72, 'NULLIA', 'Nullia (Null-Self One)'),
(73, 'ZENLIA', 'Zenlia (Tranquil-Self One)'),
(74, 'SILENCLIA', 'Silenclia (Silent-Self One)'),
(75, 'VACULIA', 'Vaculia (Void-Self One)'),
(76, 'OBLIA', 'Oblia (Forgotten-Self One)'),
(77, 'UNLIA', 'Unlia (One-Self One)'),
(78, 'VOIDLIA', 'Voidlia (Mindless One)'),
(79, 'NIRLIA', 'Nirlia (Great Void One)'),
(80, 'DETALIA', 'Detalia (Return-to-Simplicity One)'),
(81, 'SOURLIA', 'Sourlia (Return-to-Origin One)'),
(82, 'INILIA', 'Inilia (Initial-Simplicity One)'),
(83, 'NATURLIA', 'Naturlia (Natural One)'),
(84, 'RUSTLIA', 'Rustlia (Pure-Simplicity One)'),
(85, 'ORIGINLIA', 'Originlia (True-Essence One)'),
(86, 'ROOTLIA', 'Rootlia (Origin-Root One)'),
(87, 'ANCILIA', 'Ancilia (Ancient-Simplicity One)'),
(88, 'PURILIA', 'Purilia (Utmost-Simplicity One)'),
(89, 'TRUELIA', 'Truelia (Grand-Simplicity One)'),
(90, 'FERNALIA', 'Fernalia (Absolute One)'),
(91, 'DOMINLIA', 'Dominlia (Absolute Sovereign)'),
(92, 'IMPERLIA', 'Imperlia (Absolute Ruler)'),
(93, 'SOVERELIA', 'Soverelia (Absolute Master)'),
(94, 'OMNIALIA', 'Omnialia (Absolute Omnipresent)'),
(95, 'ULTILIA', 'Ultilia (Absolute Extreme)'),
(96, 'PARALIA', 'Paralia (Absolute Pinnacle)'),
(97, 'EXCELLIA', 'Excellia (Absolute Supreme)'),
(98, 'INFILIA', 'Infilia (Absolute Infinite)'),
(99, 'TRANSLIA', 'Translia (Absolute Eternal)'),
(100, 'ETERLIA', 'Eterlia (Finality Master)');

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL1', 0, 1000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL2', 1001, 2000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL3', 2001, 3000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL4', 3001, 4000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL5', 4001, 5000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL6', 5001, 6000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL7', 6001, 7000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL8', 7001, 8000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL9', 8001, 9000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL10', 9001, 10000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RL0', 0, 100000000000000000);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS1', 0,10);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS2', 11, 20);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS3', 21, 30);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS4', 31, 40);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS5', 41, 50);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS6', 51, 60);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS7', 61, 70);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS8', 71, 80);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS9', 81, 90);

INSERT INTO recipe_levels (id, min_level, max_level) Value ('RLS10', 91, 100);

INSERT INTO `game_config` (`object_type`, `object_column`, `min_value`, `max_value`, `description`) VALUES
-- 0. USERS (PLAYER)
('USERS', 'LEVEL', '0', '100000', 'Cấp độ cho Player'),

-- 1. ACHIEVEMENTS
('ACHIEVEMENTS', 'LEVEL', '0', '100000', 'Cấp độ cho Achievements'),
('ACHIEVEMENTS', 'STAR', '0', '100', 'Số sao cho Achievements'),
('ACHIEVEMENTS', 'AFFINITY', '0', '100', 'Số thân mật cho Achievements'),

-- 2. CARD_HEROES
('CARD_HEROES', 'LEVEL', '0', '100000', 'Cấp độ cho Card Heroes'),
('CARD_HEROES', 'STAR', '0', '100', 'Số sao cho Card Heroes'),
('CARD_HEROES', 'AFFINITY', '0', '100', 'Số thân mật cho Card Heroes'),

-- 3. BOOKS
('BOOKS', 'LEVEL', '0', '100000', 'Cấp độ cho Books'),
('BOOKS', 'STAR', '0', '100', 'Số sao cho Books'),
('BOOKS', 'AFFINITY', '0', '100', 'Số thân mật cho Books'),

-- 4. PETS
('PETS', 'LEVEL', '0', '100000', 'Cấp độ cho Pets'),
('PETS', 'STAR', '0', '100', 'Số sao cho Pets'),
('PETS', 'AFFINITY', '0', '100', 'Số thân mật cho Pets'),

-- 5. CARD_CAPTAINS
('CARD_CAPTAINS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Captains'),
('CARD_CAPTAINS', 'STAR', '0', '100', 'Số sao cho Card Captains'),
('CARD_CAPTAINS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Captains'),

-- 6. COLLABORATION_EQUIPMENTS
('COLLABORATION_EQUIPMENTS', 'LEVEL', '0', '100000', 'Cấp độ cho Collaboration Equipments'),
('COLLABORATION_EQUIPMENTS', 'STAR', '0', '100', 'Số sao cho Collaboration Equipments'),
('COLLABORATION_EQUIPMENTS', 'AFFINITY', '0', '100', 'Số thân mật cho Collaboration Equipments'),

-- 7. CARD_MILITARIES
('CARD_MILITARIES', 'LEVEL', '0', '100000', 'Cấp độ cho Card Military'),
('CARD_MILITARIES', 'STAR', '0', '100', 'Số sao cho Card Military'),
('CARD_MILITARIES', 'AFFINITY', '0', '100', 'Số thân mật cho Card Military'),

-- 8. CARD_SPELLS
('CARD_SPELLS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Spell'),
('CARD_SPELLS', 'STAR', '0', '100', 'Số sao cho Card Spell'),
('CARD_SPELLS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Spell'),

-- 9. COLLABORATIONS
('COLLABORATIONS', 'LEVEL', '0', '100000', 'Cấp độ cho Collaborations'),
('COLLABORATIONS', 'STAR', '0', '100', 'Số sao cho Collaborations'),
('COLLABORATIONS', 'AFFINITY', '0', '100', 'Số thân mật cho Collaborations'),

-- 10. CARD_MONSTERS
('CARD_MONSTERS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Monsters'),
('CARD_MONSTERS', 'STAR', '0', '100', 'Số sao cho Card Monsters'),
('CARD_MONSTERS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Monsters'),

-- 11. EQUIPMENTS
('EQUIPMENTS', 'LEVEL', '0', '100000', 'Cấp độ cho Equipments'),
('EQUIPMENTS', 'STAR', '0', '100', 'Số sao cho Equipments'),
('EQUIPMENTS', 'AFFINITY', '0', '100', 'Số thân mật cho Equipments'),

-- 12. MEDALS
('MEDALS', 'LEVEL', '0', '100000', 'Cấp độ cho Medals'),
('MEDALS', 'STAR', '0', '100', 'Số sao cho Medals'),
('MEDALS', 'AFFINITY', '0', '100', 'Số thân mật cho Medals'),

-- 13. SKILLS
('SKILLS', 'LEVEL', '0', '100000', 'Cấp độ cho Skills'),
('SKILLS', 'STAR', '0', '100', 'Số sao cho Skills'),
('SKILLS', 'AFFINITY', '0', '100', 'Số thân mật cho Skills'),

-- 14. SYMBOLS
('SYMBOLS', 'LEVEL', '0', '100000', 'Cấp độ cho Symbols'),
('SYMBOLS', 'STAR', '0', '100', 'Số sao cho Symbols'),
('SYMBOLS', 'AFFINITY', '0', '100', 'Số thân mật cho Symbols'),

-- 15. TITLES
('TITLES', 'LEVEL', '0', '100000', 'Cấp độ cho Titles'),
('TITLES', 'STAR', '0', '100', 'Số sao cho Titles'),
('TITLES', 'AFFINITY', '0', '100', 'Số thân mật cho Titles'),

-- 16. MAGIC_FORMATION_CIRCLES
('MAGIC_FORMATION_CIRCLES', 'LEVEL', '0', '100000', 'Cấp độ cho Magic Formation Circle'),
('MAGIC_FORMATION_CIRCLES', 'STAR', '0', '100', 'Số sao cho Magic Formation Circle'),
('MAGIC_FORMATION_CIRCLES', 'AFFINITY', '0', '100', 'Số thân mật cho Magic Formation Circle'),

-- 17. RELICS
('RELICS', 'LEVEL', '0', '100000', 'Cấp độ cho Relics'),
('RELICS', 'STAR', '0', '100', 'Số sao cho Relics'),
('RELICS', 'AFFINITY', '0', '100', 'Số thân mật cho Relics'),

-- 18. CARD_COLONELS
('CARD_COLONELS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Colonels'),
('CARD_COLONELS', 'STAR', '0', '100', 'Số sao cho Card Colonels'),
('CARD_COLONELS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Colonels'),

-- 19. CARD_GENERALS
('CARD_GENERALS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Generals'),
('CARD_GENERALS', 'STAR', '0', '100', 'Số sao cho Card Generals'),
('CARD_GENERALS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Generals'),

-- 20. CARD_ADMIRALS
('CARD_ADMIRALS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Admirals'),
('CARD_ADMIRALS', 'STAR', '0', '100', 'Số sao cho Card Admirals'),
('CARD_ADMIRALS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Admirals'),

-- 21. CARD_SOLDIERS
('CARD_SOLDIERS', 'LEVEL', '0', '100000', 'Cấp độ cho Card Soldiers'),
('CARD_SOLDIERS', 'STAR', '0', '100', 'Số sao cho Card Soldiers'),
('CARD_SOLDIERS', 'AFFINITY', '0', '100', 'Số thân mật cho Card Soldiers'),

-- 22. BORDERS
('BORDERS', 'LEVEL', '0', '100000', 'Cấp độ cho Borders'),
('BORDERS', 'STAR', '0', '100', 'Số sao cho Borders'),
('BORDERS', 'AFFINITY', '0', '100', 'Số thân mật cho Borders'),

-- 23. TALISMANS
('TALISMANS', 'LEVEL', '0', '100000', 'Cấp độ cho Talisman'),
('TALISMANS', 'STAR', '0', '100', 'Số sao cho Talisman'),
('TALISMANS', 'AFFINITY', '0', '100', 'Số thân mật cho Talisman'),

-- 24. PUPPETS
('PUPPETS', 'LEVEL', '0', '100000', 'Cấp độ cho Puppet'),
('PUPPETS', 'STAR', '0', '100', 'Số sao cho Puppet'),
('PUPPETS', 'AFFINITY', '0', '100', 'Số thân mật cho Puppet'),

-- 25. ALCHEMIES
('ALCHEMIES', 'LEVEL', '0', '100000', 'Cấp độ cho Alchemy'),
('ALCHEMIES', 'STAR', '0', '100', 'Số sao cho Alchemy'),
('ALCHEMIES', 'AFFINITY', '0', '100', 'Số thân mật cho Alchemy'),

-- 26. FORGES
('FORGES', 'LEVEL', '0', '100000', 'Cấp độ cho Forge'),
('FORGES', 'STAR', '0', '100', 'Số sao cho Forge'),
('FORGES', 'AFFINITY', '0', '100', 'Số thân mật cho Forge'),

-- 27. CARD_LIVES
('CARD_LIVES', 'LEVEL', '0', '100000', 'Cấp độ cho Life'),
('CARD_LIVES', 'STAR', '0', '100', 'Số sao cho Life'),
('CARD_LIVES', 'AFFINITY', '0', '100', 'Số thân mật cho Life'),

-- 28. ARTWORKS
('ARTWORKS', 'LEVEL', '0', '100000', 'Cấp độ cho Artwork'),
('ARTWORKS', 'STAR', '0', '100', 'Số sao cho Artwork'),
('ARTWORKS', 'AFFINITY', '0', '100', 'Số thân mật cho Artwork'),

-- 29. SPIRIT_BEASTS
('SPIRIT_BEASTS', 'LEVEL', '0', '100000', 'Cấp độ cho Spirit Beast'),
('SPIRIT_BEASTS', 'STAR', '0', '100', 'Số sao cho Spirit Beast'),
('SPIRIT_BEASTS', 'AFFINITY', '0', '100', 'Số thân mật cho Spirit Beast'),

-- 30. AVATARS
('AVATARS', 'LEVEL', '0', '100000', 'Cấp độ cho Avatars'),
('AVATARS', 'STAR', '0', '100', 'Số sao cho Avatars'),
('AVATARS', 'AFFINITY', '0', '100', 'Số thân mật cho Avatars'),

-- 31. SPIRIT_CARDS
('SPIRIT_CARDS', 'LEVEL', '0', '100000', 'Cấp độ cho Spirit Card'),
('SPIRIT_CARDS', 'STAR', '0', '100', 'Số sao cho Spirit Card'),
('SPIRIT_CARDS', 'AFFINITY', '0', '100', 'Số thân mật cho Spirit Card'),

-- 32. ARTIFACTS
('ARTIFACTS', 'LEVEL', '0', '100000', 'Cấp độ cho Artifact'),
('ARTIFACTS', 'STAR', '0', '100', 'Số sao cho Artifact'),
('ARTIFACTS', 'AFFINITY', '0', '100', 'Số thân mật cho Artifact'),

-- 33. ARCHITECTURES
('ARCHITECTURES', 'LEVEL', '0', '100000', 'Cấp độ cho Architectures'),
('ARCHITECTURES', 'STAR', '0', '100', 'Số sao cho Architectures'),
('ARCHITECTURES', 'AFFINITY', '0', '100', 'Số thân mật cho Architectures'),

-- 34. TECHNOLOGIES
('TECHNOLOGIES', 'LEVEL', '0', '100000', 'Cấp độ cho Technologies'),
('TECHNOLOGIES', 'STAR', '0', '100', 'Số sao cho Technologies'),
('TECHNOLOGIES', 'AFFINITY', '0', '100', 'Số thân mật cho Technologies'),

-- 35. VEHICLES
('VEHICLES', 'LEVEL', '0', '100000', 'Cấp độ cho Vehicles'),
('VEHICLES', 'STAR', '0', '100', 'Số sao cho Vehicles'),
('VEHICLES', 'AFFINITY', '0', '100', 'Số thân mật cho Vehicles'),

-- 36. CORES
('CORES', 'LEVEL', '0', '100000', 'Cấp độ cho Cores'),
('CORES', 'STAR', '0', '100', 'Số sao cho Cores'),
('CORES', 'AFFINITY', '0', '100', 'Số thân mật cho Cores'),

-- 37. WEAPONS
('WEAPONS', 'LEVEL', '0', '100000', 'Cấp độ cho Weapons'),
('WEAPONS', 'STAR', '0', '100', 'Số sao cho Weapons'),
('WEAPONS', 'AFFINITY', '0', '100', 'Số thân mật cho Weapons'),

-- 38. ROBOTS
('ROBOTS', 'LEVEL', '0', '100000', 'Cấp độ cho Robots'),
('ROBOTS', 'STAR', '0', '100', 'Số sao cho Robots'),
('ROBOTS', 'AFFINITY', '0', '100', 'Số thân mật cho Robots'),

-- 39. BADGES
('BADGES', 'LEVEL', '0', '100000', 'Cấp độ cho Badges'),
('BADGES', 'STAR', '0', '100', 'Số sao cho Badges'),
('BADGES', 'AFFINITY', '0', '100', 'Số thân mật cho Badges'),

-- 40. MECHA_BEASTS
('MECHA_BEASTS', 'LEVEL', '0', '100000', 'Cấp độ cho Mecha Beasts'),
('MECHA_BEASTS', 'STAR', '0', '100', 'Số sao cho Mecha Beasts'),
('MECHA_BEASTS', 'AFFINITY', '0', '100', 'Số thân mật cho Mecha Beasts'),

-- 41. RUNES
('RUNES', 'LEVEL', '0', '100000', 'Cấp độ cho Runes'),
('RUNES', 'STAR', '0', '100', 'Số sao cho Runes'),
('RUNES', 'AFFINITY', '0', '100', 'Số thân mật cho Runes'),

-- 42. FURNITURES
('FURNITURES', 'LEVEL', '0', '100000', 'Cấp độ cho Furnitures'),
('FURNITURES', 'STAR', '0', '100', 'Số sao cho Furnitures'),
('FURNITURES', 'AFFINITY', '0', '100', 'Số thân mật cho Furnitures'),

-- 43. FOODS
('FOODS', 'LEVEL', '0', '100000', 'Cấp độ cho Foods'),
('FOODS', 'STAR', '0', '100', 'Số sao cho Foods'),
('FOODS', 'AFFINITY', '0', '100', 'Số thân mật cho Foods'),

-- 44. BEVERAGES
('BEVERAGES', 'LEVEL', '0', '100000', 'Cấp độ cho Beverages'),
('BEVERAGES', 'STAR', '0', '100', 'Số sao cho Beverages'),
('BEVERAGES', 'AFFINITY', '0', '100', 'Số thân mật cho Beverages'),

-- 45. BUILDINGS
('BUILDINGS', 'LEVEL', '0', '100000', 'Cấp độ cho Buildings'),
('BUILDINGS', 'STAR', '0', '100', 'Số sao cho Buildings'),
('BUILDINGS', 'AFFINITY', '0', '100', 'Số thân mật cho Buildings'),

-- 46. PLANTS
('PLANTS', 'LEVEL', '0', '100000', 'Cấp độ cho Plants'),
('PLANTS', 'STAR', '0', '100', 'Số sao cho Plants'),
('PLANTS', 'AFFINITY', '0', '100', 'Số thân mật cho Plants'),

-- 47. FASHIONS
('FASHIONS', 'LEVEL', '0', '100000', 'Cấp độ cho Fashions'),
('FASHIONS', 'STAR', '0', '100', 'Số sao cho Fashions'),
('FASHIONS', 'AFFINITY', '0', '100', 'Số thân mật cho Fashions'),

-- 48. EMOJIS
('EMOJIS', 'LEVEL', '0', '100000', 'Cấp độ cho Emojis'),
('EMOJIS', 'STAR', '0', '100', 'Số sao cho Emojis'),
('EMOJIS', 'AFFINITY', '0', '100', 'Số thân mật cho Emojis'),

-- 49. OUTFITS
('OUTFITS', 'LEVEL', '0', '100000', 'Cấp độ cho Outfits'),
('OUTFITS', 'STAR', '0', '100', 'Số sao cho Outfits'),
('OUTFITS', 'AFFINITY', '0', '100', 'Số thân mật cho Outfits')

ON DUPLICATE KEY UPDATE 
    `min_value` = VALUES(`min_value`),
    `max_value` = VALUES(`max_value`),
    `description` = VALUES(`description`);

INSERT INTO arena_mode (id, mode) VALUES
(1, 'Arena 1vs1'),
(2, 'Arena 3vs3'),
(3, 'Arena 5vs5'),
(4, 'Arena 7vs7'),
(5, 'Arena 9vs9'),
(6, 'Arena 11vs11'),
(7, 'Arena 13vs13'),
(8, 'Arena 15vs15'),
(9, 'Arena 17vs17'),
(10, 'Arena 19vs19'),
(11, 'Chronoverse Arena'),
(12, 'Xenoverse Arena'),
(13, 'Omniverse Arena'),
(14, 'Aetherion Arena'),
(15, 'Astralis Arena'),
(16, 'Thalorix Arena'),
(17, 'Vortexus Arena'),
(18, 'Zephyros Arena');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (1, 1, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (2, 2, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (3, 3, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (4, 4, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (5, 5, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (6, 6, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (7, 7, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (8, 8, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (9, 9, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (10, 10, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (11, 11, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (12, 12, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (13, 13, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (14, 14, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (15, 15, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (16, 16, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (17, 17, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO arena (id, mode_id, start_time, end_time) VALUES (18, 18, '2025-01-01 00:00:00', '2125-12-31 23:59:59');

INSERT INTO equipment_type (type, slot_value, can_use_border_effect) VALUES
('Amnitus_Equipment', 4, 1),
('Angelis_Equipment', 1, 0),
('Bellion_Equipment', 16, 1),
('Benzamin_Equipment', 4, 0),
('Celestial_Equipment', 4, 1),
('Ceverus_Equipment', 10, 1),
('Delius_Equipment', 10, 1),
('Domitius_Equipment', 8, 1),
('Everlyn_Equipment', 6, 1),
('Extra_Equipment', 4, 1),
('Faltus_Equipment', 16, 1),
('Fealan_Equipment', 16, 1),
('Gamma_Equipment', 8, 1),
('Gem_Equipment', 8, 1),
('Hagoro_Equipment', 8, 1),
('Hakalite_Equipment', 8, 1),
('Ignis_Equipment', 16, 0),
('Ivitus_Equipment', 14, 1),
('Jorvan_Equipment', 10, 0),
('Jullian_Equipment', 10, 1),
('Karis_Equipment', 8, 1),
('Karmus_Equipment', 8, 0),
('Lotus_Equipment', 16, 0),
('Luminius_Equipment', 1, 0),
('Macus_Equipment', 14, 0),
('Morganis_Equipment', 12, 1),
('Nimigazin_Equipment', 14, 1),
('Nova_Equipment', 4, 1),
('Omonitus_Equipment', 4, 1),
('Omega_Equipment', 8, 0),
('Parius_Equipment', 6, 1),
('Pyros_Equipment', 16, 1),
('Qiyantus_Equipment', 16, 0),
('Quasar_Equipment', 6, 0),
('Rainbow_Equipment', 4, 1),
('Redvenger_Equipment', 6, 1),
('Souls_Equipment', 10, 0),
('Syncroharon_Equipment', 16, 1),
('Tarian_Equipment', 1, 0),
('Teyric_Equipment', 16, 1),
('Uni_Equipment', 16, 1),
('Ultrion_Equipment', 4, 0),
('Varethion_Equipment', 16, 1),
('Velmira_Equipment', 12, 1),
('Wenlithar_Equipment', 8, 1),
('Wyrmora_Equipment', 16, 1),
('Xaltheon_Equipment', 16, 1),
('Xyralis_Equipment', 10, 0),
('Yloran_Equipment', 16, 1),
('Yvarion_Equipment', 10, 0),
('Zodiac_Equipment', 12, 0),
('Zerox_Equipment', 16, 0);

INSERT INTO `effect_property` (`property_id`, `property_code`, `property_name`, `property_type`, `description`) VALUES
('EP1', 'HEALTH', 'Health', 'CARD_STATS', 'Lượng máu hiện tại hoặc tối đa của nhân vật'),
('EP2', 'PHYSICAL_ATTACK', 'Physical Attack', 'CARD_STATS', 'Sức tấn công vật lý'),
('EP3', 'PHYSICAL_DEFENSE', 'Physical Defense', 'CARD_STATS', 'Khả năng phòng thủ vật lý'),
('EP4', 'MAGICAL_ATTACK', 'Magical Attack', 'CARD_STATS', 'Sức tấn công phép thuật'),
('EP5', 'MAGICAL_DEFENSE', 'Magical Defense', 'CARD_STATS', 'Khả năng phòng thủ phép thuật'),
('EP6', 'CHEMICAL_ATTACK', 'Chemical Attack', 'CARD_STATS', 'Sức tấn công hóa học'),
('EP7', 'CHEMICAL_DEFENSE', 'Chemical Defense', 'CARD_STATS', 'Khả năng phòng thủ hóa học'),
('EP8', 'ATOMIC_ATTACK', 'Atomic Attack', 'CARD_STATS', 'Sức tấn công nguyên tử'),
('EP9', 'ATOMIC_DEFENSE', 'Atomic Defense', 'CARD_STATS', 'Khả năng phòng thủ nguyên tử'),
('EP10', 'MENTAL_ATTACK', 'Mental Attack', 'CARD_STATS', 'Sức tấn công tinh thần'),
('EP11', 'MENTAL_DEFENSE', 'Mental Defense', 'CARD_STATS', 'Khả năng phòng thủ tinh thần'),
('EP12', 'SPEED', 'Speed', 'CARD_STATS', 'Tốc độ hành động hoặc di chuyển'),
('EP13', 'CRITICAL_DAMAGE_RATE', 'Critical Damage Rate', 'CARD_STATS', 'Tỷ lệ sát thương bạo kích'),
('EP14', 'CRITICAL_RATE', 'Critical Rate', 'CARD_STATS', 'Tỷ lệ ra đòn bạo kích'),
('EP15', 'CRITICAL_RESISTANCE_RATE', 'Critical Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng bạo kích'),
('EP16', 'IGNORE_CRITICAL_RATE', 'Ignore Critical Rate', 'CARD_STATS', 'Tỷ lệ bỏ qua kháng bạo kích'),
('EP17', 'PENETRATION_RATE', 'Penetration Rate', 'CARD_STATS', 'Tỷ lệ xuyên giáp hoặc xuyên kháng'),
('EP18', 'PENETRATION_RESISTANCE_RATE', 'Penetration Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng xuyên giáp hoặc xuyên kháng'),
('EP19', 'EVASION_RATE', 'Evasion Rate', 'CARD_STATS', 'Tỷ lệ né tránh'),
('EP20', 'DAMAGE_ABSORPTION_RATE', 'Damage Absorption Rate', 'CARD_STATS', 'Tỷ lệ hấp thụ sát thương'),
('EP21', 'IGNORE_DAMAGE_ABSORPTION_RATE', 'Ignore Damage Absorption Rate', 'CARD_STATS', 'Tỷ lệ bỏ qua hấp thụ sát thương'),
('EP22', 'ABSORBED_DAMAGE_RATE', 'Absorbed Damage Rate', 'CARD_STATS', 'Tỷ lệ sát thương đã hấp thụ'),
('EP23', 'VITALITY_REGENERATION_RATE', 'Vitality Regeneration Rate', 'CARD_STATS', 'Tỷ lệ hồi phục sinh lực'),
('EP24', 'VITALITY_REGENERATION_RESISTANCE_RATE', 'Vitality Regeneration Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng hồi phục sinh lực'),
('EP25', 'ACCURACY_RATE', 'Accuracy Rate', 'CARD_STATS', 'Tỷ lệ chính xác'),
('EP26', 'LIFESTEAL_RATE', 'Lifesteal Rate', 'CARD_STATS', 'Tỷ lệ hút máu'),
('EP27', 'MANA', 'Mana', 'CARD_STATS', 'Năng lượng sử dụng kỹ năng'),
('EP28', 'MANA_REGENERATION_RATE', 'Mana Regeneration Rate', 'CARD_STATS', 'Tỷ lệ hồi năng lượng'),
('EP29', 'SHIELD_STRENGTH', 'Shield Strength', 'CARD_STATS', 'Sức mạnh lá chắn'),
('EP30', 'TENACITY', 'Tenacity', 'CARD_STATS', 'Chỉ số kiên cường hoặc giảm thời gian hiệu ứng bất lợi'),
('EP31', 'RESISTANCE_RATE', 'Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng tất cả loại sát thương hoặc hiệu ứng'),
('EP32', 'COMBO_RATE', 'Combo Rate', 'CARD_STATS', 'Tỷ lệ kích hoạt đòn liên hoàn'),
('EP33', 'IGNORE_COMBO_RATE', 'Ignore Combo Rate', 'CARD_STATS', 'Tỷ lệ bỏ qua khả năng combo của đối thủ'),
('EP34', 'COMBO_DAMAGE_RATE', 'Combo Damage Rate', 'CARD_STATS', 'Tỷ lệ sát thương từ đòn combo'),
('EP35', 'COMBO_RESISTANCE_RATE', 'Combo Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng sát thương combo'),
('EP36', 'STUN_RATE', 'Stun Rate', 'CARD_STATS', 'Tỷ lệ gây choáng'),
('EP37', 'IGNORE_STUN_RATE', 'Ignore Stun Rate', 'CARD_STATS', 'Tỷ lệ bỏ qua kháng choáng'),
('EP38', 'REFLECTION_RATE', 'Reflection Rate', 'CARD_STATS', 'Tỷ lệ phản đòn hoặc phản sát thương'),
('EP39', 'IGNORE_REFLECTION_RATE', 'Ignore Reflection Rate', 'CARD_STATS', 'Tỷ lệ bỏ qua khả năng phản đòn của đối thủ'),
('EP40', 'REFLECTION_DAMAGE_RATE', 'Reflection Damage Rate', 'CARD_STATS', 'Tỷ lệ sát thương phản lại'),
('EP41', 'REFLECTION_RESISTANCE_RATE', 'Reflection Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng sát thương phản lại'),
('EP42', 'DAMAGE_TO_DIFFERENT_FACTION_RATE', 'Damage to Different Faction Rate', 'CARD_STATS', 'Tỷ lệ sát thương gây lên phe khác'),
('EP43', 'RESISTANCE_TO_DIFFERENT_FACTION_RATE', 'Resistance to Different Faction Rate', 'CARD_STATS', 'Tỷ lệ kháng sát thương từ phe khác'),
('EP44', 'DAMAGE_TO_SAME_FACTION_RATE', 'Damage to Same Faction Rate', 'CARD_STATS', 'Tỷ lệ sát thương gây lên cùng phe'),
('EP45', 'RESISTANCE_TO_SAME_FACTION_RATE', 'Resistance to Same Faction Rate', 'CARD_STATS', 'Tỷ lệ kháng sát thương từ cùng phe'),
('EP46', 'NORMAL_DAMAGE_RATE', 'Normal Damage Rate', 'CARD_STATS', 'Tỷ lệ sát thương từ đòn đánh thường'),
('EP47', 'NORMAL_RESISTANCE_RATE', 'Normal Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng sát thương từ đòn đánh thường'),
('EP48', 'SKILL_DAMAGE_RATE', 'Skill Damage Rate', 'CARD_STATS', 'Tỷ lệ sát thương từ kỹ năng'),
('EP49', 'SKILL_RESISTANCE_RATE', 'Skill Resistance Rate', 'CARD_STATS', 'Tỷ lệ kháng sát thương từ kỹ năng'),
('EP50', 'PHYSICAL', 'Physical', 'ELEMENT_STATS', 'Thuộc tính vật lý.'),
('EP51', 'MAGICAL', 'Magical', 'ELEMENT_STATS', 'Thuộc tính phép thuật.'),
('EP52', 'CHEMICAL', 'Chemical', 'ELEMENT_STATS', 'Thuộc tính hóa học.'),
('EP53', 'ATOMIC', 'Atomic', 'ELEMENT_STATS', 'Thuộc tính nguyên tử.'),
('EP54', 'MENTAL', 'Mental', 'ELEMENT_STATS', 'Thuộc tính tinh thần.'),
('EP55', 'CONTROL_STATE', 'Control State', 'CONTROL_STATS', 'Trạng thái khống chế hoặc giới hạn hành động của mục tiêu.');

INSERT INTO `effect_action` (`action_id`, `action_code`, `action_name`, `description`) VALUES
('EC1', 'INCREASE', 'Increase', 'Tăng giá trị property.'),
('EC2', 'DECREASE', 'Decrease', 'Giảm giá trị property.'),
('EC3', 'RESTORE', 'Restore', 'Hồi phục giá trị property.'),
('EC4', 'LOCK', 'Lock', 'Khóa hoặc vô hiệu hóa property.'),
('EC5', 'BREAK', 'Break', 'Phá hoặc xóa trạng thái liên quan đến property.'),
('EC6', 'CONVERT', 'Convert', 'Chuyển đổi sang property khác, đổi ngẫu nhiên sau property khác.'),
('EC7', 'PREVENT', 'Prevent', 'Ngăn không cho thay đổi property.'),
('EC8', 'SET', 'Set', 'Đặt property thành giá trị cố định, ví dụ: 0.'),
('EC9', 'IMMUNITY', 'Immunity', 'Tạo trạng thái miễn nhiễm tác động vào property.'),
('EC10', 'STEAL', 'Steal', 'Lấy property từ mục tiêu và cộng vào bản thân.'),
('EC11', 'COPY', 'Copy', 'Sao chép property từ mục tiêu sang bản thân.'),
('EC12', 'TRANSFER', 'Transfer', 'Chuyển property từ mục tiêu A sang mục tiêu B.'),
('EC13', 'REVERSE', 'Reverse', 'Đảo ngược trạng thái property.'),
('EC14', 'REFLECT', 'Reflect', 'Phản lại tác động vào property.'),
('EC15', 'APPLY', 'Apply', 'Áp dụng trạng thái khống chế hoặc hiệu ứng vào mục tiêu.'),
('EC16', 'REMOVE', 'Remove', 'Gỡ bỏ trạng thái khống chế hoặc hiệu ứng khỏi mục tiêu.'),
('EC17', 'EXTEND', 'Extend', 'Kéo dài thời gian trạng thái khống chế hoặc hiệu ứng.'),
('EC18', 'SHORTEN', 'Shorten', 'Giảm thời gian trạng thái khống chế hoặc hiệu ứng.'),
('EC19', 'LIMIT_ACTION', 'Limit Action', 'Giới hạn một hoặc nhiều loại hành động của mục tiêu.'),
('EC20', 'DAMAGE', 'Damage', 'Gây sát thương dựa trên giá trị property hoặc công thức tính.'),
('EC21', 'HEAL', 'Heal', 'Hồi máu dựa trên giá trị property hoặc công thức tính.');
