-------------------------------------------------------
-- Seed Upgrade Level Recipes (49 Objects)
-------------------------------------------------------

-- 0. USERS (PLAYER)
SET @recipeId   = 'UPGLR1';
SET @recipeName = 'Upgrade Users Level Recipe';
SET @items      = JSON_ARRAY('Exp Users');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 1. ACHIEVEMENTS
SET @recipeId   = 'UPGLR2';
SET @recipeName = 'Upgrade Achievements Level Recipe';
SET @items      = JSON_ARRAY('Exp Achievements');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 2. CARD_HEROES
SET @recipeId   = 'UPGLR3';
SET @recipeName = 'Upgrade Card Heroes Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Heroes');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 3. BOOKS
SET @recipeId   = 'UPGLR4';
SET @recipeName = 'Upgrade Books Level Recipe';
SET @items      = JSON_ARRAY('Exp Books');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 4. PETS
SET @recipeId   = 'UPGLR5';
SET @recipeName = 'Upgrade Pets Level Recipe';
SET @items      = JSON_ARRAY('Exp Pets');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 5. CARD_CAPTAINS
SET @recipeId   = 'UPGLR6';
SET @recipeName = 'Upgrade Card Captains Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Captains');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 6. COLLABORATION_EQUIPMENTS
SET @recipeId   = 'UPGLR7';
SET @recipeName = 'Upgrade Collaboration Equipments Level Recipe';
SET @items      = JSON_ARRAY('Exp Collaboration Equipments');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 7. CARD_MILITARIES
SET @recipeId   = 'UPGLR8';
SET @recipeName = 'Upgrade Card Militaries Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Militaries');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 8. CARD_SPELLS
SET @recipeId   = 'UPGLR9';
SET @recipeName = 'Upgrade Card Spells Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Spells');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 9. COLLABORATIONS
SET @recipeId   = 'UPGLR10';
SET @recipeName = 'Upgrade Collaborations Level Recipe';
SET @items      = JSON_ARRAY('Exp Collaborations');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 10. CARD_MONSTERS
SET @recipeId   = 'UPGLR11';
SET @recipeName = 'Upgrade Card Monsters Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Monsters');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 11. EQUIPMENTS
SET @recipeId   = 'UPGLR12';
SET @recipeName = 'Upgrade Equipments Level Recipe';
SET @items      = JSON_ARRAY('Exp Equipments');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 12. MEDALS
SET @recipeId   = 'UPGLR13';
SET @recipeName = 'Upgrade Medals Level Recipe';
SET @items      = JSON_ARRAY('Exp Medals');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 13. SKILLS
SET @recipeId   = 'UPGLR14';
SET @recipeName = 'Upgrade Skills Level Recipe';
SET @items      = JSON_ARRAY('Exp Skills');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 14. SYMBOLS
SET @recipeId   = 'UPGLR15';
SET @recipeName = 'Upgrade Symbols Level Recipe';
SET @items      = JSON_ARRAY('Exp Symbols');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 15. TITLES
SET @recipeId   = 'UPGLR16';
SET @recipeName = 'Upgrade Titles Level Recipe';
SET @items      = JSON_ARRAY('Exp Titles');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 16. MAGIC_FORMATION_CIRCLES
SET @recipeId   = 'UPGLR17';
SET @recipeName = 'Upgrade Magic Formation Circles Level Recipe';
SET @items      = JSON_ARRAY('Exp Magic Formation Circles');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 17. RELICS
SET @recipeId   = 'UPGLR18';
SET @recipeName = 'Upgrade Relics Level Recipe';
SET @items      = JSON_ARRAY('Exp Relics');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 18. CARD_COLONELS
SET @recipeId   = 'UPGLR19';
SET @recipeName = 'Upgrade Card Colonels Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Colonels');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 19. CARD_GENERALS
SET @recipeId   = 'UPGLR20';
SET @recipeName = 'Upgrade Card Generals Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Generals');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 20. CARD_ADMIRALS
SET @recipeId   = 'UPGLR21';
SET @recipeName = 'Upgrade Card Admirals Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Admirals');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 21. CARD_SOLDIERS
SET @recipeId   = 'UPGLR22';
SET @recipeName = 'Upgrade Card Soldiers Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Soldiers');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 22. BORDERS
SET @recipeId   = 'UPGLR23';
SET @recipeName = 'Upgrade Borders Level Recipe';
SET @items      = JSON_ARRAY('Exp Borders');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 23. TALISMANS
SET @recipeId   = 'UPGLR24';
SET @recipeName = 'Upgrade Talismans Level Recipe';
SET @items      = JSON_ARRAY('Exp Talismans');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 24. PUPPETS
SET @recipeId   = 'UPGLR25';
SET @recipeName = 'Upgrade Puppets Level Recipe';
SET @items      = JSON_ARRAY('Exp Puppets');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 25. ALCHEMIES
SET @recipeId   = 'UPGLR26';
SET @recipeName = 'Upgrade Alchemies Level Recipe';
SET @items      = JSON_ARRAY('Exp Alchemies');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 26. FORGES
SET @recipeId   = 'UPGLR27';
SET @recipeName = 'Upgrade Forges Level Recipe';
SET @items      = JSON_ARRAY('Exp Forges');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 27. CARD_LIVES
SET @recipeId   = 'UPGLR28';
SET @recipeName = 'Upgrade Card Lives Level Recipe';
SET @items      = JSON_ARRAY('Exp Card Lives');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 28. ARTWORKS
SET @recipeId   = 'UPGLR29';
SET @recipeName = 'Upgrade Artworks Level Recipe';
SET @items      = JSON_ARRAY('Exp Artworks');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 29. SPIRIT_BEASTS
SET @recipeId   = 'UPGLR30';
SET @recipeName = 'Upgrade Spirit Beasts Level Recipe';
SET @items      = JSON_ARRAY('Exp Spirit Beasts');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 30. AVATARS
SET @recipeId   = 'UPGLR31';
SET @recipeName = 'Upgrade Avatars Level Recipe';
SET @items      = JSON_ARRAY('Exp Avatars');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 31. SPIRIT_CARDS
SET @recipeId   = 'UPGLR32';
SET @recipeName = 'Upgrade Spirit Cards Level Recipe';
SET @items      = JSON_ARRAY('Exp Spirit Cards');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 32. ARTIFACTS
SET @recipeId   = 'UPGLR33';
SET @recipeName = 'Upgrade Artifacts Level Recipe';
SET @items      = JSON_ARRAY('Exp Artifacts');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 33. ARCHITECTURES
SET @recipeId   = 'UPGLR34';
SET @recipeName = 'Upgrade Architectures Level Recipe';
SET @items      = JSON_ARRAY('Exp Architectures');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 34. TECHNOLOGIES
SET @recipeId   = 'UPGLR35';
SET @recipeName = 'Upgrade Technologies Level Recipe';
SET @items      = JSON_ARRAY('Exp Technologies');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 35. VEHICLES
SET @recipeId   = 'UPGLR36';
SET @recipeName = 'Upgrade Vehicles Level Recipe';
SET @items      = JSON_ARRAY('Exp Vehicles');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 36. CORES
SET @recipeId   = 'UPGLR37';
SET @recipeName = 'Upgrade Cores Level Recipe';
SET @items      = JSON_ARRAY('Exp Cores');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 37. WEAPONS
SET @recipeId   = 'UPGLR38';
SET @recipeName = 'Upgrade Weapons Level Recipe';
SET @items      = JSON_ARRAY('Exp Weapons');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 38. ROBOTS
SET @recipeId   = 'UPGLR39';
SET @recipeName = 'Upgrade Robots Level Recipe';
SET @items      = JSON_ARRAY('Exp Robots');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 39. BADGES
SET @recipeId   = 'UPGLR40';
SET @recipeName = 'Upgrade Badges Level Recipe';
SET @items      = JSON_ARRAY('Exp Badges');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 40. MECHA_BEASTS
SET @recipeId   = 'UPGLR41';
SET @recipeName = 'Upgrade Mecha Beasts Level Recipe';
SET @items      = JSON_ARRAY('Exp Mecha Beasts');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 41. RUNES
SET @recipeId   = 'UPGLR42';
SET @recipeName = 'Upgrade Runes Level Recipe';
SET @items      = JSON_ARRAY('Exp Runes');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 42. FURNITURES
SET @recipeId   = 'UPGLR43';
SET @recipeName = 'Upgrade Furnitures Level Recipe';
SET @items      = JSON_ARRAY('Exp Furnitures');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 43. FOODS
SET @recipeId   = 'UPGLR44';
SET @recipeName = 'Upgrade Foods Level Recipe';
SET @items      = JSON_ARRAY('Exp Foods');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 44. BEVERAGES
SET @recipeId   = 'UPGLR45';
SET @recipeName = 'Upgrade Beverages Level Recipe';
SET @items      = JSON_ARRAY('Exp Beverages');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 45. BUILDINGS
SET @recipeId   = 'UPGLR46';
SET @recipeName = 'Upgrade Buildings Level Recipe';
SET @items      = JSON_ARRAY('Exp Buildings');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 46. PLANTS
SET @recipeId   = 'UPGLR47';
SET @recipeName = 'Upgrade Plants Level Recipe';
SET @items      = JSON_ARRAY('Exp Plants');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 47. FASHIONS
SET @recipeId   = 'UPGLR48';
SET @recipeName = 'Upgrade Fashions Level Recipe';
SET @items      = JSON_ARRAY('Exp Fashions');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 48. EMOJIS
SET @recipeId   = 'UPGLR49';
SET @recipeName = 'Upgrade Emojis Level Recipe';
SET @items      = JSON_ARRAY('Exp Emojis');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 49. OUTFITS
SET @recipeId   = 'UPGLR50';
SET @recipeName = 'Upgrade Outfits Level Recipe';
SET @items      = JSON_ARRAY('Exp Outfits');
CALL SeedRecipeLevelItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-------------------------------------------------------
-- Seed Upgrade Affinity Recipes (49 Objects)
-------------------------------------------------------

-- 0. USERS (PLAYER)
SET @recipeId   = 'UPGAR1';
SET @recipeName = 'Upgrade Users Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Users');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 1. ACHIEVEMENTS
SET @recipeId   = 'UPGAR2';
SET @recipeName = 'Upgrade Achievements Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Achievements');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 2. CARD_HEROES
SET @recipeId   = 'UPGAR3';
SET @recipeName = 'Upgrade Card Heroes Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Heroes');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 3. BOOKS
SET @recipeId   = 'UPGAR4';
SET @recipeName = 'Upgrade Books Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Books');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 4. PETS
SET @recipeId   = 'UPGAR5';
SET @recipeName = 'Upgrade Pets Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Pets');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 5. CARD_CAPTAINS
SET @recipeId   = 'UPGAR6';
SET @recipeName = 'Upgrade Card Captains Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Captains');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 6. COLLABORATION_EQUIPMENTS
SET @recipeId   = 'UPGAR7';
SET @recipeName = 'Upgrade Collaboration Equipments Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Collaboration Equipments');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 7. CARD_MILITARIES
SET @recipeId   = 'UPGAR8';
SET @recipeName = 'Upgrade Card Militaries Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Militaries');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 8. CARD_SPELLS
SET @recipeId   = 'UPGAR9';
SET @recipeName = 'Upgrade Card Spells Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Spells');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 9. COLLABORATIONS
SET @recipeId   = 'UPGAR10';
SET @recipeName = 'Upgrade Collaborations Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Collaborations');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 10. CARD_MONSTERS
SET @recipeId   = 'UPGAR11';
SET @recipeName = 'Upgrade Card Monsters Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Monsters');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 11. EQUIPMENTS
SET @recipeId   = 'UPGAR12';
SET @recipeName = 'Upgrade Equipments Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Equipments');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 12. MEDALS
SET @recipeId   = 'UPGAR13';
SET @recipeName = 'Upgrade Medals Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Medals');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 13. SKILLS
SET @recipeId   = 'UPGAR14';
SET @recipeName = 'Upgrade Skills Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Skills');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 14. SYMBOLS
SET @recipeId   = 'UPGAR15';
SET @recipeName = 'Upgrade Symbols Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Symbols');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 15. TITLES
SET @recipeId   = 'UPGAR16';
SET @recipeName = 'Upgrade Titles Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Titles');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 16. MAGIC_FORMATION_CIRCLES
SET @recipeId   = 'UPGAR17';
SET @recipeName = 'Upgrade Magic Formation Circles Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Magic Formation Circles');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 17. RELICS
SET @recipeId   = 'UPGAR18';
SET @recipeName = 'Upgrade Relics Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Relics');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 18. CARD_COLONELS
SET @recipeId   = 'UPGAR19';
SET @recipeName = 'Upgrade Card Colonels Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Colonels');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 19. CARD_GENERALS
SET @recipeId   = 'UPGAR20';
SET @recipeName = 'Upgrade Card Generals Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Generals');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 20. CARD_ADMIRALS
SET @recipeId   = 'UPGAR21';
SET @recipeName = 'Upgrade Card Admirals Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Admirals');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 21. CARD_SOLDIERS
SET @recipeId   = 'UPGAR22';
SET @recipeName = 'Upgrade Card Soldiers Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Soldiers');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 22. BORDERS
SET @recipeId   = 'UPGAR23';
SET @recipeName = 'Upgrade Borders Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Borders');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 23. TALISMANS
SET @recipeId   = 'UPGAR24';
SET @recipeName = 'Upgrade Talismans Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Talismans');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 24. PUPPETS
SET @recipeId   = 'UPGAR25';
SET @recipeName = 'Upgrade Puppets Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Puppets');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 25. ALCHEMIES
SET @recipeId   = 'UPGAR26';
SET @recipeName = 'Upgrade Alchemies Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Alchemies');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 26. FORGES
SET @recipeId   = 'UPGAR27';
SET @recipeName = 'Upgrade Forges Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Forges');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 27. CARD_LIVES
SET @recipeId   = 'UPGAR28';
SET @recipeName = 'Upgrade Card Lives Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Card Lives');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 28. ARTWORKS
SET @recipeId   = 'UPGAR29';
SET @recipeName = 'Upgrade Artworks Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Artworks');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 29. SPIRIT_BEASTS
SET @recipeId   = 'UPGAR30';
SET @recipeName = 'Upgrade Spirit Beasts Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Spirit Beasts');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 30. AVATARS
SET @recipeId   = 'UPGAR31';
SET @recipeName = 'Upgrade Avatars Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Avatars');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 31. SPIRIT_CARDS
SET @recipeId   = 'UPGAR32';
SET @recipeName = 'Upgrade Spirit Cards Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Spirit Cards');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 32. ARTIFACTS
SET @recipeId   = 'UPGAR33';
SET @recipeName = 'Upgrade Artifacts Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Artifacts');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 33. ARCHITECTURES
SET @recipeId   = 'UPGAR34';
SET @recipeName = 'Upgrade Architectures Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Architectures');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 34. TECHNOLOGIES
SET @recipeId   = 'UPGAR35';
SET @recipeName = 'Upgrade Technologies Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Technologies');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 35. VEHICLES
SET @recipeId   = 'UPGAR36';
SET @recipeName = 'Upgrade Vehicles Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Vehicles');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 36. CORES
SET @recipeId   = 'UPGAR37';
SET @recipeName = 'Upgrade Cores Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Cores');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 37. WEAPONS
SET @recipeId   = 'UPGAR38';
SET @recipeName = 'Upgrade Weapons Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Weapons');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 38. ROBOTS
SET @recipeId   = 'UPGAR39';
SET @recipeName = 'Upgrade Robots Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Robots');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 39. BADGES
SET @recipeId   = 'UPGAR40';
SET @recipeName = 'Upgrade Badges Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Badges');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 40. MECHA_BEASTS
SET @recipeId   = 'UPGAR41';
SET @recipeName = 'Upgrade Mecha Beasts Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Mecha Beasts');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 41. RUNES
SET @recipeId   = 'UPGAR42';
SET @recipeName = 'Upgrade Runes Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Runes');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 42. FURNITURES
SET @recipeId   = 'UPGAR43';
SET @recipeName = 'Upgrade Furnitures Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Furnitures');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 43. FOODS
SET @recipeId   = 'UPGAR44';
SET @recipeName = 'Upgrade Foods Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Foods');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 44. BEVERAGES
SET @recipeId   = 'UPGAR45';
SET @recipeName = 'Upgrade Beverages Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Beverages');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 45. BUILDINGS
SET @recipeId   = 'UPGAR46';
SET @recipeName = 'Upgrade Buildings Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Buildings');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 46. PLANTS
SET @recipeId   = 'UPGAR47';
SET @recipeName = 'Upgrade Plants Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Plants');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 47. FASHIONS
SET @recipeId   = 'UPGAR48';
SET @recipeName = 'Upgrade Fashions Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Fashions');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 48. EMOJIS
SET @recipeId   = 'UPGAR49';
SET @recipeName = 'Upgrade Emojis Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Emojis');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

-- 49. OUTFITS
SET @recipeId   = 'UPGAR50';
SET @recipeName = 'Upgrade Outfits Affinity Recipe';
SET @items      = JSON_ARRAY('Exp Outfits');
CALL SeedRecipeAffinityItems(@recipeId, @recipeName, 'RL0', @items, 1, 1000);

