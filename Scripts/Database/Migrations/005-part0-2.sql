

-- 1. ACHIEVEMENTS
CREATE TRIGGER trg_after_update_user_achievements AFTER UPDATE ON user_achievements FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.achievement_id AS CHAR) AND object_type = 'ACHIEVEMENTS' AND user_id = NEW.user_id;
END;

-- 2. ALCHEMIES
CREATE TRIGGER trg_after_update_user_alchemies AFTER UPDATE ON user_alchemies FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.alchemy_id AS CHAR) AND object_type = 'ALCHEMIES' AND user_id = NEW.user_id;
END;

-- 3. ARCHITECTURES
CREATE TRIGGER trg_after_update_user_architectures AFTER UPDATE ON user_architectures FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.architecture_id AS CHAR) AND object_type = 'ARCHITECTURES' AND user_id = NEW.user_id;
END;

-- 4. ARTIFACTS
CREATE TRIGGER trg_after_update_user_artifacts AFTER UPDATE ON user_artifacts FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.artifact_id AS CHAR) AND object_type = 'ARTIFACTS' AND user_id = NEW.user_id;
END;

-- 5. ARTWORKS
CREATE TRIGGER trg_after_update_user_artworks AFTER UPDATE ON user_artworks FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.artwork_id AS CHAR) AND object_type = 'ARTWORKS' AND user_id = NEW.user_id;
END;

-- 6. AVATARS
CREATE TRIGGER trg_after_update_user_avatars AFTER UPDATE ON user_avatars FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.avatar_id AS CHAR) AND object_type = 'AVATARS' AND user_id = NEW.user_id;
END;

-- 7. BADGES
CREATE TRIGGER trg_after_update_user_badges AFTER UPDATE ON user_badges FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.badge_id AS CHAR) AND object_type = 'BADGES' AND user_id = NEW.user_id;
END;

-- 8. BEVERAGES
CREATE TRIGGER trg_after_update_user_beverages AFTER UPDATE ON user_beverages FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.beverage_id AS CHAR) AND object_type = 'BEVERAGES' AND user_id = NEW.user_id;
END;

-- 9. BOOKS
CREATE TRIGGER trg_after_update_user_books AFTER UPDATE ON user_books FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.book_id AS CHAR) AND object_type = 'BOOKS' AND user_id = NEW.user_id;
END;

-- 10. BORDERS
CREATE TRIGGER trg_after_update_user_borders AFTER UPDATE ON user_borders FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.border_id AS CHAR) AND object_type = 'BORDERS' AND user_id = NEW.user_id;
END;

-- 11. BUILDINGS
CREATE TRIGGER trg_after_update_user_buildings AFTER UPDATE ON user_buildings FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.building_id AS CHAR) AND object_type = 'BUILDINGS' AND user_id = NEW.user_id;
END;

-- 12. CARD_ADMIRALS
CREATE TRIGGER trg_after_update_user_card_admirals AFTER UPDATE ON user_card_admirals FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_admiral_id AS CHAR) AND object_type = 'CARD_ADMIRALS' AND user_id = NEW.user_id;
END;

-- 13. CARD_CAPTAINS
CREATE TRIGGER trg_after_update_user_card_captains AFTER UPDATE ON user_card_captains FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_captain_id AS CHAR) AND object_type = 'CARD_CAPTAINS' AND user_id = NEW.user_id;
END;

-- 14. CARD_COLONELS
CREATE TRIGGER trg_after_update_user_card_colonels AFTER UPDATE ON user_card_colonels FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_colonel_id AS CHAR) AND object_type = 'CARD_COLONELS' AND user_id = NEW.user_id;
END;

-- 15. CARD_GENERALS
CREATE TRIGGER trg_after_update_user_card_generals AFTER UPDATE ON user_card_generals FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_general_id AS CHAR) AND object_type = 'CARD_GENERALS' AND user_id = NEW.user_id;
END;

-- 16. CARD_HEROES
CREATE TRIGGER trg_after_update_user_card_heroes AFTER UPDATE ON user_card_heroes FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_hero_id AS CHAR) AND object_type = 'CARD_HEROES' AND user_id = NEW.user_id;
END;

-- 17. CARD_LIVES
CREATE TRIGGER trg_after_update_user_card_lives AFTER UPDATE ON user_card_lives FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_life_id AS CHAR) AND object_type = 'CARD_LIVES' AND user_id = NEW.user_id;
END;

-- 18. CARD_MILITARIES
CREATE TRIGGER trg_after_update_user_card_militaries AFTER UPDATE ON user_card_militaries FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_military_id AS CHAR) AND object_type = 'CARD_MILITARIES' AND user_id = NEW.user_id;
END;

-- 19. CARD_MONSTERS
CREATE TRIGGER trg_after_update_user_card_monsters AFTER UPDATE ON user_card_monsters FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_monster_id AS CHAR) AND object_type = 'CARD_MONSTERS' AND user_id = NEW.user_id;
END;

-- 20. CARD_SOLDIERS
CREATE TRIGGER trg_after_update_user_card_soldiers AFTER UPDATE ON user_card_soldiers FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_soldier_id AS CHAR) AND object_type = 'CARD_SOLDIERS' AND user_id = NEW.user_id;
END;

-- 21. CARD_SPELLS
CREATE TRIGGER trg_after_update_user_card_spells AFTER UPDATE ON user_card_spells FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.card_spell_id AS CHAR) AND object_type = 'CARD_SPELLS' AND user_id = NEW.user_id;
END;

-- 22. COLLABORATION_EQUIPMENTS
CREATE TRIGGER trg_after_update_user_collaboration_equipments AFTER UPDATE ON user_collaboration_equipments FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.collaboration_equipment_id AS CHAR) AND object_type = 'COLLABORATION_EQUIPMENTS' AND user_id = NEW.user_id;
END;

-- 23. COLLABORATIONS
CREATE TRIGGER trg_after_update_user_collaborations AFTER UPDATE ON user_collaborations FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.collaboration_id AS CHAR) AND object_type = 'COLLABORATIONS' AND user_id = NEW.user_id;
END;

-- 24. CORES
CREATE TRIGGER trg_after_update_user_cores AFTER UPDATE ON user_cores FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.core_id AS CHAR) AND object_type = 'CORES' AND user_id = NEW.user_id;
END;

-- 25. EMOJIS
CREATE TRIGGER trg_after_update_user_emojis AFTER UPDATE ON user_emojis FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.emoji_id AS CHAR) AND object_type = 'EMOJIS' AND user_id = NEW.user_id;
END;

-- 26. EQUIPMENTS
CREATE TRIGGER trg_after_update_user_equipments AFTER UPDATE ON user_equipments FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.equipment_id AS CHAR) AND object_type = 'EQUIPMENTS' AND user_id = NEW.user_id;
END;

-- 27. FASHIONS
CREATE TRIGGER trg_after_update_user_fashions AFTER UPDATE ON user_fashions FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.fashion_id AS CHAR) AND object_type = 'FASHIONS' AND user_id = NEW.user_id;
END;

-- 28. FOODS
CREATE TRIGGER trg_after_update_user_foods AFTER UPDATE ON user_foods FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.food_id AS CHAR) AND object_type = 'FOODS' AND user_id = NEW.user_id;
END;

-- 29. FORGES
CREATE TRIGGER trg_after_update_user_forges AFTER UPDATE ON user_forges FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.forge_id AS CHAR) AND object_type = 'FORGES' AND user_id = NEW.user_id;
END;

-- 30. FURNITURES
CREATE TRIGGER trg_after_update_user_furnitures AFTER UPDATE ON user_furnitures FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.furniture_id AS CHAR) AND object_type = 'FURNITURES' AND user_id = NEW.user_id;
END;

-- 31. MAGIC_FORMATION_CIRCLES
CREATE TRIGGER trg_after_update_user_magic_formation_circles AFTER UPDATE ON user_magic_formation_circles FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.mfc_id AS CHAR) AND object_type = 'MAGIC_FORMATION_CIRCLES' AND user_id = NEW.user_id;
END;

-- 32. MECHA_BEASTS
CREATE TRIGGER trg_after_update_user_mecha_beasts AFTER UPDATE ON user_mecha_beasts FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.mecha_beast_id AS CHAR) AND object_type = 'MECHA_BEASTS' AND user_id = NEW.user_id;
END;

-- 33. MEDALS
CREATE TRIGGER trg_after_update_user_medals AFTER UPDATE ON user_medals FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.medal_id AS CHAR) AND object_type = 'MEDALS' AND user_id = NEW.user_id;
END;

-- 34. PETS
CREATE TRIGGER trg_after_update_user_pets AFTER UPDATE ON user_pets FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.pet_id AS CHAR) AND object_type = 'PETS' AND user_id = NEW.user_id;
END;

-- 35. PLANTS
CREATE TRIGGER trg_after_update_user_plants AFTER UPDATE ON user_plants FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.plant_id AS CHAR) AND object_type = 'PLANTS' AND user_id = NEW.user_id;
END;

-- 36. PUPPETS
CREATE TRIGGER trg_after_update_user_puppets AFTER UPDATE ON user_puppets FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.puppet_id AS CHAR) AND object_type = 'PUPPETS' AND user_id = NEW.user_id;
END;

-- 37. RELICS
CREATE TRIGGER trg_after_update_user_relics AFTER UPDATE ON user_relics FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.relic_id AS CHAR) AND object_type = 'RELICS' AND user_id = NEW.user_id;
END;

-- 38. ROBOTS
CREATE TRIGGER trg_after_update_user_robots AFTER UPDATE ON user_robots FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.robot_id AS CHAR) AND object_type = 'ROBOTS' AND user_id = NEW.user_id;
END;

-- 39. RUNES
CREATE TRIGGER trg_after_update_user_runes AFTER UPDATE ON user_runes FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.rune_id AS CHAR) AND object_type = 'RUNES' AND user_id = NEW.user_id;
END;

-- 40. SKILLS
CREATE TRIGGER trg_after_update_user_skills AFTER UPDATE ON user_skills FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.skill_id AS CHAR) AND object_type = 'SKILLS' AND user_id = NEW.user_id;
END;

-- 41. SPIRIT_BEASTS
CREATE TRIGGER trg_after_update_user_spirit_beasts AFTER UPDATE ON user_spirit_beasts FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.spirit_beast_id AS CHAR) AND object_type = 'SPIRIT_BEASTS' AND user_id = NEW.user_id;
END;

-- 42. SPIRIT_CARDS
CREATE TRIGGER trg_after_update_user_spirit_cards AFTER UPDATE ON user_spirit_cards FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.spirit_card_id AS CHAR) AND object_type = 'SPIRIT_CARDS' AND user_id = NEW.user_id;
END;

-- 43. SYMBOLS
CREATE TRIGGER trg_after_update_user_symbols AFTER UPDATE ON user_symbols FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.symbol_id AS CHAR) AND object_type = 'SYMBOLS' AND user_id = NEW.user_id;
END;

-- 44. TALISMANS
CREATE TRIGGER trg_after_update_user_talismans AFTER UPDATE ON user_talismans FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.talisman_id AS CHAR) AND object_type = 'TALISMANS' AND user_id = NEW.user_id;
END;

-- 45. TECHNOLOGIES
CREATE TRIGGER trg_after_update_user_technologies AFTER UPDATE ON user_technologies FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.technology_id AS CHAR) AND object_type = 'TECHNOLOGIES' AND user_id = NEW.user_id;
END;

-- 46. TITLES
CREATE TRIGGER trg_after_update_user_titles AFTER UPDATE ON user_titles FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.title_id AS CHAR) AND object_type = 'TITLES' AND user_id = NEW.user_id;
END;

-- 47. VEHICLES
CREATE TRIGGER trg_after_update_user_vehicles AFTER UPDATE ON user_vehicles FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.vehicle_id AS CHAR) AND object_type = 'VEHICLES' AND user_id = NEW.user_id;
END;

-- 48. WEAPONS
CREATE TRIGGER trg_after_update_user_weapons AFTER UPDATE ON user_weapons FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.weapon_id AS CHAR) AND object_type = 'WEAPONS' AND user_id = NEW.user_id;
END;

-- 49. OUTFITS
CREATE TRIGGER trg_after_update_user_outfits AFTER UPDATE ON user_outfits FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        rare = NEW.rare, quality = NEW.quality, level = NEW.level, star = NEW.star, quantity = NEW.quantity, power = NEW.power,
        health = NEW.health, physical_attack = NEW.physical_attack, physical_defense = NEW.physical_defense,
        magical_attack = NEW.magical_attack, magical_defense = NEW.magical_defense, chemical_attack = NEW.chemical_attack,
        chemical_defense = NEW.chemical_defense, atomic_attack = NEW.atomic_attack, atomic_defense = NEW.atomic_defense,
        mental_attack = NEW.mental_attack, mental_defense = NEW.mental_defense, speed = NEW.speed,
        critical_damage_rate = NEW.critical_damage_rate, critical_rate = NEW.critical_rate,
        critical_resistance_rate = NEW.critical_resistance_rate, ignore_critical_rate = NEW.ignore_critical_rate,
        penetration_rate = NEW.penetration_rate, penetration_resistance_rate = NEW.penetration_resistance_rate,
        evasion_rate = NEW.evasion_rate, damage_absorption_rate = NEW.damage_absorption_rate,
        ignore_damage_absorption_rate = NEW.ignore_damage_absorption_rate, absorbed_damage_rate = NEW.absorbed_damage_rate,
        vitality_regeneration_rate = NEW.vitality_regeneration_rate, vitality_regeneration_resistance_rate = NEW.vitality_regeneration_resistance_rate,
        accuracy_rate = NEW.accuracy_rate, lifesteal_rate = NEW.lifesteal_rate, shield_strength = NEW.shield_strength,
        tenacity = NEW.tenacity, resistance_rate = NEW.resistance_rate, combo_rate = NEW.combo_rate,
        ignore_combo_rate = NEW.ignore_combo_rate, combo_damage_rate = NEW.combo_damage_rate,
        combo_resistance_rate = NEW.combo_resistance_rate, stun_rate = NEW.stun_rate, ignore_stun_rate = NEW.ignore_stun_rate,
        reflection_rate = NEW.reflection_rate, ignore_reflection_rate = NEW.ignore_reflection_rate,
        reflection_damage_rate = NEW.reflection_damage_rate, reflection_resistance_rate = NEW.reflection_resistance_rate,
        vital_energy = NEW.vital_energy, vital_energy_regeneration_rate = NEW.vital_energy_regeneration_rate,
        spirit_energy = NEW.spirit_energy, spirit_energy_regeneration_rate = NEW.spirit_energy_regeneration_rate,
        arcane_energy = NEW.arcane_energy, arcane_energy_regeneration_rate = NEW.arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = NEW.damage_to_different_faction_rate,
        resistance_to_different_faction_rate = NEW.resistance_to_different_faction_rate,
        damage_to_same_faction_rate = NEW.damage_to_same_faction_rate,
        resistance_to_same_faction_rate = NEW.resistance_to_same_faction_rate,
        normal_damage_rate = NEW.normal_damage_rate, normal_resistance_rate = NEW.normal_resistance_rate,
        skill_damage_rate = NEW.skill_damage_rate, skill_resistance_rate = NEW.skill_resistance_rate,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.outfit_id AS CHAR) AND object_type = 'OUTFITS' AND user_id = NEW.user_id;
END;

-- 50. ITEMS
CREATE TRIGGER trg_after_update_user_items AFTER UPDATE ON user_items FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        quantity = NEW.quantity,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.item_id AS CHAR) AND object_type = 'ITEMS' AND user_id = NEW.user_id;
END;

-- 51. CURRENCIES
CREATE TRIGGER trg_after_update_user_currencies AFTER UPDATE ON user_currencies FOR EACH ROW BEGIN
    UPDATE user_game_item_catalog SET
        quantity = NEW.quantity,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.currency_id AS CHAR) AND object_type = 'CURRENCIES' AND user_id = NEW.user_id;
END;




-- 1. ACHIEVEMENTS
CREATE TRIGGER trg_after_insert_user_achievements AFTER INSERT ON user_achievements FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.achievement_id AS CHAR), 'ACHIEVEMENTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 2. ALCHEMIES
CREATE TRIGGER trg_after_insert_user_alchemies AFTER INSERT ON user_alchemies FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.alchemy_id AS CHAR), 'ALCHEMIES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 3. ARCHITECTURES
CREATE TRIGGER trg_after_insert_user_architectures AFTER INSERT ON user_architectures FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.architecture_id AS CHAR), 'ARCHITECTURES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 4. ARTIFACTS
CREATE TRIGGER trg_after_insert_user_artifacts AFTER INSERT ON user_artifacts FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.artifact_id AS CHAR), 'ARTIFACTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 5. ARTWORKS
CREATE TRIGGER trg_after_insert_user_artworks AFTER INSERT ON user_artworks FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.artwork_id AS CHAR), 'ARTWORKS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 6. AVATARS
CREATE TRIGGER trg_after_insert_user_avatars AFTER INSERT ON user_avatars FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.avatar_id AS CHAR), 'AVATARS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 7. BADGES
CREATE TRIGGER trg_after_insert_user_badges AFTER INSERT ON user_badges FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.badge_id AS CHAR), 'BADGES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 8. BEVERAGES
CREATE TRIGGER trg_after_insert_user_beverages AFTER INSERT ON user_beverages FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.beverage_id AS CHAR), 'BEVERAGES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 9. BOOKS
CREATE TRIGGER trg_after_insert_user_books AFTER INSERT ON user_books FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.book_id AS CHAR), 'BOOKS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 10. BORDERS
CREATE TRIGGER trg_after_insert_user_borders AFTER INSERT ON user_borders FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.border_id AS CHAR), 'BORDERS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 11. BUILDINGS
CREATE TRIGGER trg_after_insert_user_buildings AFTER INSERT ON user_buildings FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.building_id AS CHAR), 'BUILDINGS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 12. CARD_ADMIRALS
CREATE TRIGGER trg_after_insert_user_card_admirals AFTER INSERT ON user_card_admirals FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_admiral_id AS CHAR), 'CARD_ADMIRALS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 13. CARD_CAPTAINS
CREATE TRIGGER trg_after_insert_user_card_captains AFTER INSERT ON user_card_captains FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_captain_id AS CHAR), 'CARD_CAPTAINS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 14. CARD_COLONELS
CREATE TRIGGER trg_after_insert_user_card_colonels AFTER INSERT ON user_card_colonels FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_colonel_id AS CHAR), 'CARD_COLONELS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 15. CARD_GENERALS
CREATE TRIGGER trg_after_insert_user_card_generals AFTER INSERT ON user_card_generals FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_general_id AS CHAR), 'CARD_GENERALS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 16. CARD_HEROES
CREATE TRIGGER trg_after_insert_user_card_heroes AFTER INSERT ON user_card_heroes FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_hero_id AS CHAR), 'CARD_HEROES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 17. CARD_LIVES
CREATE TRIGGER trg_after_insert_user_card_lives AFTER INSERT ON user_card_lives FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_life_id AS CHAR), 'CARD_LIVES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 18. CARD_MILITARIES
CREATE TRIGGER trg_after_insert_user_card_militaries AFTER INSERT ON user_card_militaries FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_military_id AS CHAR), 'CARD_MILITARIES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 19. CARD_MONSTERS
CREATE TRIGGER trg_after_insert_user_card_monsters AFTER INSERT ON user_card_monsters FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_monster_id AS CHAR), 'CARD_MONSTERS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 20. CARD_SOLDIERS
CREATE TRIGGER trg_after_insert_user_card_soldiers AFTER INSERT ON user_card_soldiers FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_soldier_id AS CHAR), 'CARD_SOLDIERS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 21. CARD_SPELLS
CREATE TRIGGER trg_after_insert_user_card_spells AFTER INSERT ON user_card_spells FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.card_spell_id AS CHAR), 'CARD_SPELLS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 22. COLLABORATION_EQUIPMENTS
CREATE TRIGGER trg_after_insert_user_collaboration_equipments AFTER INSERT ON user_collaboration_equipments FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.collaboration_equipment_id AS CHAR), 'COLLABORATION_EQUIPMENTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 23. COLLABORATIONS
CREATE TRIGGER trg_after_insert_user_collaborations AFTER INSERT ON user_collaborations FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.collaboration_id AS CHAR), 'COLLABORATIONS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 24. CORES
CREATE TRIGGER trg_after_insert_user_cores AFTER INSERT ON user_cores FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.core_id AS CHAR), 'CORES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 25. EMOJIS
CREATE TRIGGER trg_after_insert_user_emojis AFTER INSERT ON user_emojis FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.emoji_id AS CHAR), 'EMOJIS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 26. EQUIPMENTS
CREATE TRIGGER trg_after_insert_user_equipments AFTER INSERT ON user_equipments FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.equipment_id AS CHAR), 'EQUIPMENTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 27. FASHIONS
CREATE TRIGGER trg_after_insert_user_fashions AFTER INSERT ON user_fashions FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.fashion_id AS CHAR), 'FASHIONS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 28. FOODS
CREATE TRIGGER trg_after_insert_user_foods AFTER INSERT ON user_foods FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.food_id AS CHAR), 'FOODS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 29. FORGES
CREATE TRIGGER trg_after_insert_user_forges AFTER INSERT ON user_forges FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.forge_id AS CHAR), 'FORGES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 30. FURNITURES
CREATE TRIGGER trg_after_insert_user_furnitures AFTER INSERT ON user_furnitures FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.furniture_id AS CHAR), 'FURNITURES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 31. MAGIC_FORMATION_CIRCLES
CREATE TRIGGER trg_after_insert_user_magic_formation_circles AFTER INSERT ON user_magic_formation_circles FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.mfc_id AS CHAR), 'MAGIC_FORMATION_CIRCLES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 32. MECHA_BEASTS
CREATE TRIGGER trg_after_insert_user_mecha_beasts AFTER INSERT ON user_mecha_beasts FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.mecha_beast_id AS CHAR), 'MECHA_BEASTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 33. MEDALS
CREATE TRIGGER trg_after_insert_user_medals AFTER INSERT ON user_medals FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.medal_id AS CHAR), 'MEDALS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 34. PETS
CREATE TRIGGER trg_after_insert_user_pets AFTER INSERT ON user_pets FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.pet_id AS CHAR), 'PETS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 35. PLANTS
CREATE TRIGGER trg_after_insert_user_plants AFTER INSERT ON user_plants FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.plant_id AS CHAR), 'PLANTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 36. PUPPETS
CREATE TRIGGER trg_after_insert_user_puppets AFTER INSERT ON user_puppets FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.puppet_id AS CHAR), 'PUPPETS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 37. RELICS
CREATE TRIGGER trg_after_insert_user_relics AFTER INSERT ON user_relics FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.relic_id AS CHAR), 'RELICS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 38. ROBOTS
CREATE TRIGGER trg_after_insert_user_robots AFTER INSERT ON user_robots FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.robot_id AS CHAR), 'ROBOTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 39. RUNES
CREATE TRIGGER trg_after_insert_user_runes AFTER INSERT ON user_runes FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.rune_id AS CHAR), 'RUNES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 40. SKILLS
CREATE TRIGGER trg_after_insert_user_skills AFTER INSERT ON user_skills FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.skill_id AS CHAR), 'SKILLS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 41. SPIRIT_BEASTS
CREATE TRIGGER trg_after_insert_user_spirit_beasts AFTER INSERT ON user_spirit_beasts FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.spirit_beast_id AS CHAR), 'SPIRIT_BEASTS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 42. SPIRIT_CARDS
CREATE TRIGGER trg_after_insert_user_spirit_cards AFTER INSERT ON user_spirit_cards FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.spirit_card_id AS CHAR), 'SPIRIT_CARDS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 43. SYMBOLS
CREATE TRIGGER trg_after_insert_user_symbols AFTER INSERT ON user_symbols FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.symbol_id AS CHAR), 'SYMBOLS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 44. TALISMANS
CREATE TRIGGER trg_after_insert_user_talismans AFTER INSERT ON user_talismans FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.talisman_id AS CHAR), 'TALISMANS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 45. TECHNOLOGIES
CREATE TRIGGER trg_after_insert_user_technologies AFTER INSERT ON user_technologies FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.technology_id AS CHAR), 'TECHNOLOGIES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 46. TITLES
CREATE TRIGGER trg_after_insert_user_titles AFTER INSERT ON user_titles FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.title_id AS CHAR), 'TITLES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 47. VEHICLES
CREATE TRIGGER trg_after_insert_user_vehicles AFTER INSERT ON user_vehicles FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.vehicle_id AS CHAR), 'VEHICLES', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 48. WEAPONS
CREATE TRIGGER trg_after_insert_user_weapons AFTER INSERT ON user_weapons FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.weapon_id AS CHAR), 'WEAPONS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 49. OUTFITS
CREATE TRIGGER trg_after_insert_user_outfits AFTER INSERT ON user_outfits FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.outfit_id AS CHAR), 'OUTFITS', NEW.rare, NEW.quality, NEW.level, NEW.star, NEW.quantity, NEW.power, NEW.health,
        NEW.physical_attack, NEW.physical_defense, NEW.magical_attack, NEW.magical_defense, NEW.chemical_attack,
        NEW.chemical_defense, NEW.atomic_attack, NEW.atomic_defense, NEW.mental_attack, NEW.mental_defense, NEW.speed,
        NEW.critical_damage_rate, NEW.critical_rate, NEW.critical_resistance_rate, NEW.ignore_critical_rate,
        NEW.penetration_rate, NEW.penetration_resistance_rate, NEW.evasion_rate, NEW.damage_absorption_rate,
        NEW.ignore_damage_absorption_rate, NEW.absorbed_damage_rate, NEW.vitality_regeneration_rate,
        NEW.vitality_regeneration_resistance_rate, NEW.accuracy_rate, NEW.lifesteal_rate, NEW.shield_strength,
        NEW.tenacity, NEW.resistance_rate, NEW.combo_rate, NEW.ignore_combo_rate, NEW.combo_damage_rate,
        NEW.combo_resistance_rate, NEW.stun_rate, NEW.ignore_stun_rate, NEW.reflection_rate, NEW.ignore_reflection_rate,
        NEW.reflection_damage_rate, NEW.reflection_resistance_rate, NEW.vital_energy, NEW.vital_energy_regeneration_rate, NEW.spirit_energy, NEW.spirit_energy_regeneration_rate, NEW.arcane_energy, NEW.arcane_energy_regeneration_rate,
        NEW.damage_to_different_faction_rate, NEW.resistance_to_different_faction_rate, NEW.damage_to_same_faction_rate,
        NEW.resistance_to_same_faction_rate, NEW.normal_damage_rate, NEW.normal_resistance_rate,
        NEW.skill_damage_rate, NEW.skill_resistance_rate,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 50. ITEMS
CREATE TRIGGER trg_after_insert_user_items AFTER INSERT ON user_items FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy,
        spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        damage_to_different_faction_rate, resistance_to_different_faction_rate, damage_to_same_faction_rate,
        resistance_to_same_faction_rate, normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.item_id AS CHAR), 'ITEMS', '', 0, 0, 0, NEW.quantity, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0,
        0, 0, 0, 0, 0,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 51. CURRENCIES
CREATE TRIGGER trg_after_insert_user_currencies AFTER INSERT ON user_currencies FOR EACH ROW BEGIN
    INSERT INTO user_game_item_catalog (
        user_id, object_id, object_type, rare, quality, level, star, quantity, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy,
        spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        damage_to_different_faction_rate, resistance_to_different_faction_rate, damage_to_same_faction_rate,
        resistance_to_same_faction_rate, normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        NEW.user_id, CAST(NEW.currency_id AS CHAR), 'CURRENCIES', '', 0, 0, 0, NEW.quantity, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0,
        0, 0, 0, 0, 0,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;
