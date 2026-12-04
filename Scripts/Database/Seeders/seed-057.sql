-- =====================================================
-- Achievements
-- =====================================================
SET @name = 'Synthetic Reverie Achievement Coin';

INSERT INTO achievement_trade(achievement_id, currency_id, price)
SELECT a.id, c.id, 1000
FROM achievements a
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Alchemies
-- =====================================================
SET @name = 'Synthetic Reverie Alchemy Coin';

INSERT INTO alchemy_trade(alchemy_id, currency_id, price)
SELECT a.id, c.id, 1000
FROM alchemies a
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Architectures
-- =====================================================
SET @name = 'Synthetic Reverie Architecture Coin';

INSERT INTO architecture_trade(architecture_id, currency_id, price)
SELECT a.id, c.id, 1000
FROM architectures a
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Artifacts
-- =====================================================
SET @name = 'Synthetic Reverie Artifact Coin';

INSERT INTO artifact_trade(artifact_id, currency_id, price)
SELECT a.id, c.id, 1000
FROM artifacts a
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Artworks
-- =====================================================
SET @name = 'Synthetic Reverie Artwork Coin';

INSERT INTO artwork_trade(artwork_id, currency_id, price)
SELECT a.id, c.id, 1000
FROM artworks a
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Avatars
-- =====================================================
SET @name = 'Synthetic Reverie Avatar Coin';

INSERT INTO avatar_trade(avatar_id, currency_id, price)
SELECT a.id, c.id, 1000
FROM avatars a
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Badges
-- =====================================================
SET @name = 'Synthetic Reverie Badge Coin';

INSERT INTO badge_trade(badge_id, currency_id, price)
SELECT b.id, c.id, 1000
FROM badges b
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Beverages
-- =====================================================
SET @name = 'Synthetic Reverie Beverage Coin';

INSERT INTO beverage_trade(beverage_id, currency_id, price)
SELECT b.id, c.id, 1000
FROM beverages b
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Books
-- =====================================================
SET @name = 'Synthetic Reverie Book Coin';

INSERT INTO book_trade(book_id, currency_id, price)
SELECT b.id, c.id, 1000
FROM books b
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Borders
-- =====================================================
SET @name = 'Synthetic Reverie Border Coin';

INSERT INTO border_trade(border_id, currency_id, price)
SELECT b.id, c.id, 1000
FROM borders b
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Buildings
-- =====================================================
SET @name = 'Synthetic Reverie Building Coin';

INSERT INTO building_trade(building_id, currency_id, price)
SELECT b.id, c.id, 1000
FROM buildings b
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Admirals
-- =====================================================
SET @name = 'Synthetic Reverie Card Admiral Coin';

INSERT INTO card_admiral_trade(card_admiral_id, currency_id, price)
SELECT ca.id, c.id, 1000
FROM card_admirals ca
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Captains
-- =====================================================
SET @name = 'Synthetic Reverie Card Captain Coin';

INSERT INTO card_captain_trade(card_captain_id, currency_id, price)
SELECT cc.id, c.id, 1000
FROM card_captains cc
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Colonels
-- =====================================================
SET @name = 'Synthetic Reverie Card Colonel Coin';

INSERT INTO card_colonel_trade(card_colonel_id, currency_id, price)
SELECT cc.id, c.id, 1000
FROM card_colonels cc
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Generals
-- =====================================================
SET @name = 'Synthetic Reverie Card General Coin';

INSERT INTO card_general_trade(card_general_id, currency_id, price)
SELECT cg.id, c.id, 1000
FROM card_generals cg
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Heroes
-- =====================================================
SET @name = 'Synthetic Reverie Card Hero Coin';

INSERT INTO card_hero_trade(card_hero_id, currency_id, price)
SELECT ch.id, c.id, 1000
FROM card_heroes ch
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Lives
-- =====================================================
SET @name = 'Synthetic Reverie Card Life Coin';

INSERT INTO card_life_trade(card_life_id, currency_id, price)
SELECT cl.id, c.id, 1000
FROM card_lives cl
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Militaries
-- =====================================================
SET @name = 'Synthetic Reverie Card Military Coin';

INSERT INTO card_military_trade(card_military_id, currency_id, price)
SELECT cm.id, c.id, 1000
FROM card_militaries cm
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Monsters
-- =====================================================
SET @name = 'Synthetic Reverie Card Monster Coin';

INSERT INTO card_monster_trade(card_monster_id, currency_id, price)
SELECT cm.id, c.id, 1000
FROM card_monsters cm
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Soldiers
-- =====================================================
SET @name = 'Synthetic Reverie Card Soldier Coin';

INSERT INTO card_soldier_trade(card_soldier_id, currency_id, price)
SELECT cs.id, c.id, 1000
FROM card_soldiers cs
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Card Spells
-- =====================================================
SET @name = 'Synthetic Reverie Card Spell Coin';

INSERT INTO card_spell_trade(card_spell_id, currency_id, price)
SELECT cs.id, c.id, 1000
FROM card_spells cs
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Collaboration Equipments
-- =====================================================
SET @name = 'Synthetic Reverie Collaboration Equipment Coin';

INSERT INTO collaboration_equipment_trade(collaboration_equipment_id, currency_id, price)
SELECT ce.id, c.id, 1000
FROM collaboration_equipments ce
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Collaborations
-- =====================================================
SET @name = 'Synthetic Reverie Collaboration Coin';

INSERT INTO collaboration_trade(collaboration_id, currency_id, price)
SELECT co.id, c.id, 1000
FROM collaborations co
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Cores
-- =====================================================
SET @name = 'Synthetic Reverie Core Coin';

INSERT INTO core_trade(core_id, currency_id, price)
SELECT co.id, c.id, 1000
FROM cores co
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Emojis
-- =====================================================
SET @name = 'Synthetic Reverie Emoji Coin';

INSERT INTO emoji_trade(emoji_id, currency_id, price)
SELECT e.id, c.id, 1000
FROM emojis e
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Equipments
-- =====================================================
SET @name = 'Synthetic Reverie Equipment Coin';

INSERT INTO equipment_trade(equipment_id, currency_id, price)
SELECT e.id, c.id, 1000
FROM equipments e
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Fashions
-- =====================================================
SET @name = 'Synthetic Reverie Fashion Coin';

INSERT INTO fashion_trade(fashion_id, currency_id, price)
SELECT f.id, c.id, 1000
FROM fashions f
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Foods
-- =====================================================
SET @name = 'Synthetic Reverie Food Coin';

INSERT INTO food_trade(food_id, currency_id, price)
SELECT f.id, c.id, 1000
FROM foods f
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Forges
-- =====================================================
SET @name = 'Synthetic Reverie Forge Coin';

INSERT INTO forge_trade(forge_id, currency_id, price)
SELECT f.id, c.id, 1000
FROM forges f
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Furnitures
-- =====================================================
SET @name = 'Synthetic Reverie Furniture Coin';

INSERT INTO furniture_trade(furniture_id, currency_id, price)
SELECT f.id, c.id, 1000
FROM furnitures f
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Magic Formation Circles
-- =====================================================
SET @name = 'Synthetic Reverie Magic Formation Circle Coin';

INSERT INTO magic_formation_circle_trade(mfc_id, currency_id, price)
SELECT m.id, c.id, 1000
FROM magic_formation_circles m
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Mecha Beasts
-- =====================================================
SET @name = 'Synthetic Reverie Mecha Beast Coin';

INSERT INTO mecha_beast_trade(mecha_beast_id, currency_id, price)
SELECT m.id, c.id, 1000
FROM mecha_beasts m
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Medals
-- =====================================================
SET @name = 'Synthetic Reverie Medal Coin';

INSERT INTO medal_trade(medal_id, currency_id, price)
SELECT m.id, c.id, 1000
FROM medals m
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Pets
-- =====================================================
SET @name = 'Synthetic Reverie Pet Coin';

INSERT INTO pet_trade(pet_id, currency_id, price)
SELECT p.id, c.id, 1000
FROM pets p
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Plants
-- =====================================================
SET @name = 'Synthetic Reverie Plant Coin';

INSERT INTO plant_trade(plant_id, currency_id, price)
SELECT p.id, c.id, 1000
FROM plants p
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Puppets
-- =====================================================
SET @name = 'Synthetic Reverie Puppet Coin';

INSERT INTO puppet_trade(puppet_id, currency_id, price)
SELECT p.id, c.id, 1000
FROM puppets p
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Relics
-- =====================================================
SET @name = 'Synthetic Reverie Relic Coin';

INSERT INTO relic_trade(relic_id, currency_id, price)
SELECT r.id, c.id, 1000
FROM relics r
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Robots
-- =====================================================
SET @name = 'Synthetic Reverie Robot Coin';

INSERT INTO robot_trade(robot_id, currency_id, price)
SELECT r.id, c.id, 1000
FROM robots r
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Runes
-- =====================================================
SET @name = 'Synthetic Reverie Rune Coin';

INSERT INTO rune_trade(rune_id, currency_id, price)
SELECT r.id, c.id, 1000
FROM runes r
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Skills
-- =====================================================
SET @name = 'Synthetic Reverie Skill Coin';

INSERT INTO skill_trade(skill_id, currency_id, price)
SELECT s.id, c.id, 1000
FROM skills s
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Spirit Beasts
-- =====================================================
SET @name = 'Synthetic Reverie Spirit Beast Coin';

INSERT INTO spirit_beast_trade(spirit_beast_id, currency_id, price)
SELECT s.id, c.id, 1000
FROM spirit_beasts s
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Spirit Cards
-- =====================================================
SET @name = 'Synthetic Reverie Spirit Card Coin';

INSERT INTO spirit_card_trade(spirit_card_id, currency_id, price)
SELECT s.id, c.id, 1000
FROM spirit_cards s
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Symbols
-- =====================================================
SET @name = 'Synthetic Reverie Symbol Coin';

INSERT INTO symbol_trade(symbol_id, currency_id, price)
SELECT s.id, c.id, 1000
FROM symbols s
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Talismans
-- =====================================================
SET @name = 'Synthetic Reverie Talisman Coin';

INSERT INTO talisman_trade(talisman_id, currency_id, price)
SELECT t.id, c.id, 1000
FROM talismans t
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Technologies
-- =====================================================
SET @name = 'Synthetic Reverie Technology Coin';

INSERT INTO technology_trade(technology_id, currency_id, price)
SELECT t.id, c.id, 1000
FROM technologies t
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Titles
-- =====================================================
SET @name = 'Synthetic Reverie Title Coin';

INSERT INTO title_trade(title_id, currency_id, price)
SELECT t.id, c.id, 1000
FROM titles t
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Vehicles
-- =====================================================
SET @name = 'Synthetic Reverie Vehicle Coin';

INSERT INTO vehicle_trade(vehicle_id, currency_id, price)
SELECT v.id, c.id, 1000
FROM vehicles v
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Weapons
-- =====================================================
SET @name = 'Synthetic Reverie Weapon Coin';

INSERT INTO weapon_trade(weapon_id, currency_id, price)
SELECT w.id, c.id, 1000
FROM weapons w
CROSS JOIN currencies c
WHERE c.name = @name;

-- =====================================================
-- Outfits
-- =====================================================
SET @name = 'Synthetic Reverie Outfit Coin';

INSERT INTO outfit_trade(outfit_id, currency_id, price)
SELECT o.id, c.id, 1000
FROM outfits o
CROSS JOIN currencies c
WHERE c.name = @name;
