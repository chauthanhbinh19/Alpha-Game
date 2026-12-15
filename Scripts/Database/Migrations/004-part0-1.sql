

-- 1. ACHIEVEMENTS
CREATE TRIGGER trg_after_update_achievements AFTER UPDATE ON achievements FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ACHIEVEMENTS';
END;

-- 2. ALCHEMIES
CREATE TRIGGER trg_after_update_alchemies AFTER UPDATE ON alchemies FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ALCHEMIES';
END;

-- 3. ARCHITECTURES
CREATE TRIGGER trg_after_update_architectures AFTER UPDATE ON architectures FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ARCHITECTURES';
END;

-- 4. ARTIFACTS
CREATE TRIGGER trg_after_update_artifacts AFTER UPDATE ON artifacts FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ARTIFACTS';
END;

-- 5. ARTWORKS
CREATE TRIGGER trg_after_update_artworks AFTER UPDATE ON artworks FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ARTWORKS';
END;

-- 6. AVATARS
CREATE TRIGGER trg_after_update_avatars AFTER UPDATE ON avatars FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'AVATARS';
END;

-- 7. BADGES
CREATE TRIGGER trg_after_update_badges AFTER UPDATE ON badges FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'BADGES';
END;

-- 8. BEVERAGES
CREATE TRIGGER trg_after_update_beverages AFTER UPDATE ON beverages FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'BEVERAGES';
END;

-- 9. BOOKS
CREATE TRIGGER trg_after_update_books AFTER UPDATE ON books FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'BOOKS';
END;

-- 10. BORDERS
CREATE TRIGGER trg_after_update_borders AFTER UPDATE ON borders FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'BORDERS';
END;

-- 11. BUILDINGS
CREATE TRIGGER trg_after_update_buildings AFTER UPDATE ON buildings FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'BUILDINGS';
END;

-- 12. CARD_ADMIRALS
CREATE TRIGGER trg_after_update_card_admirals AFTER UPDATE ON card_admirals FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_ADMIRALS';
END;

-- 13. CARD_CAPTAINS
CREATE TRIGGER trg_after_update_card_captains AFTER UPDATE ON card_captains FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_CAPTAINS';
END;

-- 14. CARD_COLONELS
CREATE TRIGGER trg_after_update_card_colonels AFTER UPDATE ON card_colonels FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_COLONELS';
END;

-- 15. CARD_GENERALS
CREATE TRIGGER trg_after_update_card_generals AFTER UPDATE ON card_generals FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_GENERALS';
END;

-- 16. CARD_HEROES
CREATE TRIGGER trg_after_update_card_heroes AFTER UPDATE ON card_heroes FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_HEROES';
END;

-- 17. CARD_LIVES
CREATE TRIGGER trg_after_update_card_lives AFTER UPDATE ON card_lives FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_LIVES';
END;

-- 18. CARD_MILITARIES
CREATE TRIGGER trg_after_update_card_militaries AFTER UPDATE ON card_militaries FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_MILITARIES';
END;

-- 19. CARD_MONSTERS
CREATE TRIGGER trg_after_update_card_monsters AFTER UPDATE ON card_monsters FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_MONSTERS';
END;

-- 20. CARD_SOLDIERS
CREATE TRIGGER trg_after_update_card_soldiers AFTER UPDATE ON card_soldiers FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_SOLDIERS';
END;

-- 21. CARD_SPELLS
CREATE TRIGGER trg_after_update_card_spells AFTER UPDATE ON card_spells FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CARD_SPELLS';
END;

-- 22. COLLABORATION_EQUIPMENTS
CREATE TRIGGER trg_after_update_collaboration_equipments AFTER UPDATE ON collaboration_equipments FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'COLLABORATION_EQUIPMENTS';
END;

-- 23. COLLABORATIONS
CREATE TRIGGER trg_after_update_collaborations AFTER UPDATE ON collaborations FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'COLLABORATIONS';
END;

-- 24. CORES
CREATE TRIGGER trg_after_update_cores AFTER UPDATE ON cores FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CORES';
END;

-- 25. EMOJIS
CREATE TRIGGER trg_after_update_emojis AFTER UPDATE ON emojis FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'EMOJIS';
END;

-- 26. EQUIPMENTS
CREATE TRIGGER trg_after_update_equipments AFTER UPDATE ON equipments FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'EQUIPMENTS';
END;

-- 27. FASHIONS
CREATE TRIGGER trg_after_update_fashions AFTER UPDATE ON fashions FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'FASHIONS';
END;

-- 28. FOODS
CREATE TRIGGER trg_after_update_foods AFTER UPDATE ON foods FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'FOODS';
END;

-- 29. FORGES
CREATE TRIGGER trg_after_update_forges AFTER UPDATE ON forges FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'FORGES';
END;

-- 30. FURNITURES
CREATE TRIGGER trg_after_update_furnitures AFTER UPDATE ON furnitures FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'FURNITURES';
END;

-- 31. MAGIC_FORMATION_CIRCLES
CREATE TRIGGER trg_after_update_magic_formation_circles AFTER UPDATE ON magic_formation_circles FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'MAGIC_FORMATION_CIRCLES';
END;

-- 32. MECHA_BEASTS
CREATE TRIGGER trg_after_update_mecha_beasts AFTER UPDATE ON mecha_beasts FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'MECHA_BEASTS';
END;

-- 33. MEDALS
CREATE TRIGGER trg_after_update_medals AFTER UPDATE ON medals FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'MEDALS';
END;

-- 34. PETS
CREATE TRIGGER trg_after_update_pets AFTER UPDATE ON pets FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'PETS';
END;

-- 35. PLANTS
CREATE TRIGGER trg_after_update_plants AFTER UPDATE ON plants FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'PLANTS';
END;

-- 36. PUPPETS
CREATE TRIGGER trg_after_update_puppets AFTER UPDATE ON puppets FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'PUPPETS';
END;

-- 37. RELICS
CREATE TRIGGER trg_after_update_relics AFTER UPDATE ON relics FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'RELICS';
END;

-- 38. ROBOTS
CREATE TRIGGER trg_after_update_robots AFTER UPDATE ON robots FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ROBOTS';
END;

-- 39. RUNES
CREATE TRIGGER trg_after_update_runes AFTER UPDATE ON runes FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'RUNES';
END;

-- 40. SKILLS
CREATE TRIGGER trg_after_update_skills AFTER UPDATE ON skills FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'SKILLS';
END;

-- 41. SPIRIT_BEASTS
CREATE TRIGGER trg_after_update_spirit_beasts AFTER UPDATE ON spirit_beasts FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'SPIRIT_BEASTS';
END;

-- 42. SPIRIT_CARDS
CREATE TRIGGER trg_after_update_spirit_cards AFTER UPDATE ON spirit_cards FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'SPIRIT_CARDS';
END;

-- 43. SYMBOLS
CREATE TRIGGER trg_after_update_symbols AFTER UPDATE ON symbols FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'SYMBOLS';
END;

-- 44. TALISMANS
CREATE TRIGGER trg_after_update_talismans AFTER UPDATE ON talismans FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'TALISMANS';
END;

-- 45. TECHNOLOGIES
CREATE TRIGGER trg_after_update_technologies AFTER UPDATE ON technologies FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'TECHNOLOGIES';
END;

-- 46. TITLES
CREATE TRIGGER trg_after_update_titles AFTER UPDATE ON titles FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'TITLES';
END;

-- 47. VEHICLES
CREATE TRIGGER trg_after_update_vehicles AFTER UPDATE ON vehicles FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'VEHICLES';
END;

-- 48. WEAPONS
CREATE TRIGGER trg_after_update_weapons AFTER UPDATE ON weapons FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'WEAPONS';
END;

-- 49. OUTFITS
CREATE TRIGGER trg_after_update_outfits AFTER UPDATE ON outfits FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image, rare = NEW.rare, quality = NEW.quality, power = NEW.power,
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
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'OUTFITS';
END;

-- 50. ITEMS
CREATE TRIGGER trg_after_update_items AFTER UPDATE ON items FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'ITEMS';
END;

-- 51. CURRENCIES
CREATE TRIGGER trg_after_update_currencies AFTER UPDATE ON currencies FOR EACH ROW BEGIN
    UPDATE game_item_catalog SET
        name = NEW.name, image = NEW.image,
        created_at = NEW.created_at, updated_at = NEW.updated_at, is_deleted = NEW.is_deleted, is_active = NEW.is_active
    WHERE object_id = CAST(NEW.id AS CHAR) AND object_type = 'CURRENCIES';
END;




-- 1. ACHIEVEMENTS
CREATE TRIGGER trg_after_insert_achievements AFTER INSERT ON achievements FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ACHIEVEMENTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_alchemies AFTER INSERT ON alchemies FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ALCHEMIES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_architectures AFTER INSERT ON architectures FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ARCHITECTURES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_artifacts AFTER INSERT ON artifacts FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ARTIFACTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_artworks AFTER INSERT ON artworks FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ARTWORKS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_avatars AFTER INSERT ON avatars FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'AVATARS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_badges AFTER INSERT ON badges FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'BADGES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_beverages AFTER INSERT ON beverages FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'BEVERAGES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_books AFTER INSERT ON books FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'BOOKS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_borders AFTER INSERT ON borders FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'BORDERS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_buildings AFTER INSERT ON buildings FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'BUILDINGS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_admirals AFTER INSERT ON card_admirals FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_ADMIRALS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_captains AFTER INSERT ON card_captains FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_CAPTAINS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_colonels AFTER INSERT ON card_colonels FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_COLONELS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_generals AFTER INSERT ON card_generals FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_GENERALS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_heroes AFTER INSERT ON card_heroes FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_HEROES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_lives AFTER INSERT ON card_lives FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_LIVES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_militaries AFTER INSERT ON card_militaries FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_MILITARIES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_monsters AFTER INSERT ON card_monsters FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_MONSTERS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_soldiers AFTER INSERT ON card_soldiers FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_SOLDIERS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_card_spells AFTER INSERT ON card_spells FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CARD_SPELLS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_collaboration_equipments AFTER INSERT ON collaboration_equipments FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'COLLABORATION_EQUIPMENTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_collaborations AFTER INSERT ON collaborations FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'COLLABORATIONS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_cores AFTER INSERT ON cores FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CORES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_emojis AFTER INSERT ON emojis FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'EMOJIS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_equipments AFTER INSERT ON equipments FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'EQUIPMENTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_fashions AFTER INSERT ON fashions FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'FASHIONS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_foods AFTER INSERT ON foods FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'FOODS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_forges AFTER INSERT ON forges FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'FORGES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_furnitures AFTER INSERT ON furnitures FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'FURNITURES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_magic_formation_circles AFTER INSERT ON magic_formation_circles FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'MAGIC_FORMATION_CIRCLES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_mecha_beasts AFTER INSERT ON mecha_beasts FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'MECHA_BEASTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_medals AFTER INSERT ON medals FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'MEDALS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_pets AFTER INSERT ON pets FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'PETS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_plants AFTER INSERT ON plants FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'PLANTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_puppets AFTER INSERT ON puppets FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'PUPPETS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_relics AFTER INSERT ON relics FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'RELICS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_robots AFTER INSERT ON robots FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ROBOTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_runes AFTER INSERT ON runes FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'RUNES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_skills AFTER INSERT ON skills FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'SKILLS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_spirit_beasts AFTER INSERT ON spirit_beasts FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'SPIRIT_BEASTS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_spirit_cards AFTER INSERT ON spirit_cards FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'SPIRIT_CARDS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_symbols AFTER INSERT ON symbols FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'SYMBOLS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_talismans AFTER INSERT ON talismans FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'TALISMANS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_technologies AFTER INSERT ON technologies FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'TECHNOLOGIES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_titles AFTER INSERT ON titles FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'TITLES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_vehicles AFTER INSERT ON vehicles FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'VEHICLES', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_weapons AFTER INSERT ON weapons FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'WEAPONS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_outfits AFTER INSERT ON outfits FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'OUTFITS', NEW.name, NEW.image, NEW.rare, NEW.quality, NEW.power, NEW.health,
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
CREATE TRIGGER trg_after_insert_items AFTER INSERT ON items FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'ITEMS', NEW.name, NEW.image, '', 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0,
        0, 0, 0,
        0, 0, 0, 0, 0, 0,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

-- 51. CURRENCIES
CREATE TRIGGER trg_after_insert_currencies AFTER INSERT ON currencies FOR EACH ROW BEGIN
    INSERT INTO game_item_catalog (
        object_id, object_type, name, image, rare, quality, power, health, physical_attack, physical_defense,
        magical_attack, magical_defense, chemical_attack, chemical_defense, atomic_attack, atomic_defense,
        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate, critical_resistance_rate,
        ignore_critical_rate, penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate,
        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
        reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
        resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
        created_at, updated_at, is_deleted, is_active
    ) VALUES (
        CAST(NEW.id AS CHAR), 'CURRENCIES', NEW.name, NEW.image, '', 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0, 0,
        0, 0, 0, 0,
        0, 0, 0,
        0, 0, 0,
        0, 0, 0, 0, 0, 0,
        NEW.created_at, NEW.updated_at, NEW.is_deleted, NEW.is_active
    );
END;

