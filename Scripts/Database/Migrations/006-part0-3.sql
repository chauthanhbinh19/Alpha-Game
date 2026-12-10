

-- 1. user_achievements <- achievements (achievement_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_achievements;
CREATE TRIGGER trg_before_insert_user_achievements
BEFORE INSERT ON user_achievements
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM achievements
    WHERE id = NEW.achievement_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 2. user_alchemies <- alchemies (alchemy_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_alchemies;
CREATE TRIGGER trg_before_insert_user_alchemies
BEFORE INSERT ON user_alchemies
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM alchemies
    WHERE id = NEW.alchemy_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 3. user_architectures <- architectures (architecture_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_architectures;
CREATE TRIGGER trg_before_insert_user_architectures
BEFORE INSERT ON user_architectures
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM architectures
    WHERE id = NEW.architecture_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 4. user_artifacts <- artifacts (artifact_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_artifacts;
CREATE TRIGGER trg_before_insert_user_artifacts
BEFORE INSERT ON user_artifacts
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM artifacts
    WHERE id = NEW.artifact_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 5. user_artworks <- artworks (artwork_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_artworks;
CREATE TRIGGER trg_before_insert_user_artworks
BEFORE INSERT ON user_artworks
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM artworks
    WHERE id = NEW.artwork_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 6. user_avatars <- avatars (avatar_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_avatars;
CREATE TRIGGER trg_before_insert_user_avatars
BEFORE INSERT ON user_avatars
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM avatars
    WHERE id = NEW.avatar_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 7. user_badges <- badges (badge_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_badges;
CREATE TRIGGER trg_before_insert_user_badges
BEFORE INSERT ON user_badges
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM badges
    WHERE id = NEW.badge_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 8. user_beverages <- beverages (beverage_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_beverages;
CREATE TRIGGER trg_before_insert_user_beverages
BEFORE INSERT ON user_beverages
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM beverages
    WHERE id = NEW.beverage_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 9. user_books <- books (book_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_books;
CREATE TRIGGER trg_before_insert_user_books
BEFORE INSERT ON user_books
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM books
    WHERE id = NEW.book_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 10. user_borders <- borders (border_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_borders;
CREATE TRIGGER trg_before_insert_user_borders
BEFORE INSERT ON user_borders
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM borders
    WHERE id = NEW.border_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 11. user_buildings <- buildings (building_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_buildings;
CREATE TRIGGER trg_before_insert_user_buildings
BEFORE INSERT ON user_buildings
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM buildings
    WHERE id = NEW.building_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 12. user_card_admirals <- card_admirals (card_admiral_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_admirals;
CREATE TRIGGER trg_before_insert_user_card_admirals
BEFORE INSERT ON user_card_admirals
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_admirals
    WHERE id = NEW.card_admiral_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 13. user_card_captains <- card_captains (card_captain_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_captains;
CREATE TRIGGER trg_before_insert_user_card_captains
BEFORE INSERT ON user_card_captains
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_captains
    WHERE id = NEW.card_captain_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 14. user_card_colonels <- card_colonels (card_colonel_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_colonels;
CREATE TRIGGER trg_before_insert_user_card_colonels
BEFORE INSERT ON user_card_colonels
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_colonels
    WHERE id = NEW.card_colonel_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 15. user_card_generals <- card_generals (card_general_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_generals;
CREATE TRIGGER trg_before_insert_user_card_generals
BEFORE INSERT ON user_card_generals
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_generals
    WHERE id = NEW.card_general_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 16. user_card_heroes <- card_heroes (card_hero_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_heroes;
CREATE TRIGGER trg_before_insert_user_card_heroes
BEFORE INSERT ON user_card_heroes
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_heroes
    WHERE id = NEW.card_hero_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 17. user_card_lives <- card_lives (card_life_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_lives;
CREATE TRIGGER trg_before_insert_user_card_lives
BEFORE INSERT ON user_card_lives
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_lives
    WHERE id = NEW.card_life_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 18. user_card_militaries <- card_militaries (card_military_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_militaries;
CREATE TRIGGER trg_before_insert_user_card_militaries
BEFORE INSERT ON user_card_militaries
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_militaries
    WHERE id = NEW.card_military_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 19. user_card_monsters <- card_monsters (card_monster_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_monsters;
CREATE TRIGGER trg_before_insert_user_card_monsters
BEFORE INSERT ON user_card_monsters
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_monsters
    WHERE id = NEW.card_monster_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 20. user_card_soldiers <- card_soldiers (card_soldier_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_soldiers;
CREATE TRIGGER trg_before_insert_user_card_soldiers
BEFORE INSERT ON user_card_soldiers
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_soldiers
    WHERE id = NEW.card_soldier_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 21. user_card_spells <- card_spells (card_spell_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_card_spells;
CREATE TRIGGER trg_before_insert_user_card_spells
BEFORE INSERT ON user_card_spells
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM card_spells
    WHERE id = NEW.card_spell_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 22. user_collaboration_equipments <- collaboration_equipments (collaboration_equipment_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_collaboration_equipments;
CREATE TRIGGER trg_before_insert_user_collaboration_equipments
BEFORE INSERT ON user_collaboration_equipments
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM collaboration_equipments
    WHERE id = NEW.collaboration_equipment_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 23. user_collaborations <- collaborations (collaboration_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_collaborations;
CREATE TRIGGER trg_before_insert_user_collaborations
BEFORE INSERT ON user_collaborations
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM collaborations
    WHERE id = NEW.collaboration_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 24. user_cores <- cores (core_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_cores;
CREATE TRIGGER trg_before_insert_user_cores
BEFORE INSERT ON user_cores
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM cores
    WHERE id = NEW.core_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 25. user_emojis <- emojis (emoji_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_emojis;
CREATE TRIGGER trg_before_insert_user_emojis
BEFORE INSERT ON user_emojis
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM emojis
    WHERE id = NEW.emoji_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 26. user_equipments <- equipments (equipment_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_equipments;
CREATE TRIGGER trg_before_insert_user_equipments
BEFORE INSERT ON user_equipments
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM equipments
    WHERE id = NEW.equipment_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 27. user_fashions <- fashions (fashion_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_fashions;
CREATE TRIGGER trg_before_insert_user_fashions
BEFORE INSERT ON user_fashions
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM fashions
    WHERE id = NEW.fashion_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 28. user_foods <- foods (food_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_foods;
CREATE TRIGGER trg_before_insert_user_foods
BEFORE INSERT ON user_foods
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM foods
    WHERE id = NEW.food_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 29. user_forges <- forges (forge_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_forges;
CREATE TRIGGER trg_before_insert_user_forges
BEFORE INSERT ON user_forges
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM forges
    WHERE id = NEW.forge_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 30. user_furnitures <- furnitures (furniture_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_furnitures;
CREATE TRIGGER trg_before_insert_user_furnitures
BEFORE INSERT ON user_furnitures
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM furnitures
    WHERE id = NEW.furniture_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 31. user_magic_formation_circles <- magic_formation_circles (mfc_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_magic_formation_circles;
CREATE TRIGGER trg_before_insert_user_magic_formation_circles
BEFORE INSERT ON user_magic_formation_circles
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM magic_formation_circles
    WHERE id = NEW.mfc_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 32. user_mecha_beasts <- mecha_beasts (mecha_beast_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_mecha_beasts;
CREATE TRIGGER trg_before_insert_user_mecha_beasts
BEFORE INSERT ON user_mecha_beasts
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM mecha_beasts
    WHERE id = NEW.mecha_beast_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 33. user_medals <- medals (medal_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_medals;
CREATE TRIGGER trg_before_insert_user_medals
BEFORE INSERT ON user_medals
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM medals
    WHERE id = NEW.medal_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 34. user_pets <- pets (pet_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_pets;
CREATE TRIGGER trg_before_insert_user_pets
BEFORE INSERT ON user_pets
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM pets
    WHERE id = NEW.pet_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 35. user_plants <- plants (plant_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_plants;
CREATE TRIGGER trg_before_insert_user_plants
BEFORE INSERT ON user_plants
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM plants
    WHERE id = NEW.plant_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 36. user_puppets <- puppets (puppet_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_puppets;
CREATE TRIGGER trg_before_insert_user_puppets
BEFORE INSERT ON user_puppets
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM puppets
    WHERE id = NEW.puppet_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 37. user_relics <- relics (relic_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_relics;
CREATE TRIGGER trg_before_insert_user_relics
BEFORE INSERT ON user_relics
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM relics
    WHERE id = NEW.relic_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 38. user_robots <- robots (robot_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_robots;
CREATE TRIGGER trg_before_insert_user_robots
BEFORE INSERT ON user_robots
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM robots
    WHERE id = NEW.robot_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 39. user_runes <- runes (rune_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_runes;
CREATE TRIGGER trg_before_insert_user_runes
BEFORE INSERT ON user_runes
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM runes
    WHERE id = NEW.rune_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 40. user_skills <- skills (skill_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_skills;
CREATE TRIGGER trg_before_insert_user_skills
BEFORE INSERT ON user_skills
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM skills
    WHERE id = NEW.skill_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 41. user_spirit_beasts <- spirit_beasts (spirit_beast_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_spirit_beasts;
CREATE TRIGGER trg_before_insert_user_spirit_beasts
BEFORE INSERT ON user_spirit_beasts
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM spirit_beasts
    WHERE id = NEW.spirit_beast_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 42. user_spirit_cards <- spirit_cards (spirit_card_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_spirit_cards;
CREATE TRIGGER trg_before_insert_user_spirit_cards
BEFORE INSERT ON user_spirit_cards
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM spirit_cards
    WHERE id = NEW.spirit_card_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 43. user_symbols <- symbols (symbol_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_symbols;
CREATE TRIGGER trg_before_insert_user_symbols
BEFORE INSERT ON user_symbols
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM symbols
    WHERE id = NEW.symbol_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 44. user_talismans <- talismans (talisman_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_talismans;
CREATE TRIGGER trg_before_insert_user_talismans
BEFORE INSERT ON user_talismans
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM talismans
    WHERE id = NEW.talisman_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 45. user_technologies <- technologies (technology_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_technologies;
CREATE TRIGGER trg_before_insert_user_technologies
BEFORE INSERT ON user_technologies
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM technologies
    WHERE id = NEW.technology_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 46. user_titles <- titles (title_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_titles;
CREATE TRIGGER trg_before_insert_user_titles
BEFORE INSERT ON user_titles
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM titles
    WHERE id = NEW.title_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 47. user_vehicles <- vehicles (vehicle_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_vehicles;
CREATE TRIGGER trg_before_insert_user_vehicles
BEFORE INSERT ON user_vehicles
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM vehicles
    WHERE id = NEW.vehicle_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 48. user_weapons <- weapons (weapon_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_weapons;
CREATE TRIGGER trg_before_insert_user_weapons
BEFORE INSERT ON user_weapons
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM weapons
    WHERE id = NEW.weapon_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;

-- 49. user_outfits <- outfits (outfit_id)
DROP TRIGGER IF EXISTS trg_before_insert_user_outfits;
CREATE TRIGGER trg_before_insert_user_outfits
BEFORE INSERT ON user_outfits
FOR EACH ROW
BEGIN
    DECLARE v_rare VARCHAR(32) DEFAULT '';
    DECLARE v_quality DOUBLE DEFAULT 1;
    DECLARE v_level INT DEFAULT 0;
    DECLARE v_experience DOUBLE DEFAULT 0;
    DECLARE v_star INT DEFAULT 0;
    DECLARE v_position VARCHAR(50) DEFAULT NULL;
    DECLARE v_affinity_level INT DEFAULT 0;
    DECLARE v_affinity_experience DOUBLE DEFAULT 0;
    DECLARE v_found TINYINT DEFAULT 0;
    DECLARE v_power, v_health, v_physical_attack, v_physical_defense DOUBLE DEFAULT 0;
    DECLARE v_magical_attack, v_magical_defense, v_chemical_attack, v_chemical_defense DOUBLE DEFAULT 0;
    DECLARE v_atomic_attack, v_atomic_defense, v_mental_attack, v_mental_defense DOUBLE DEFAULT 0;
    DECLARE v_speed, v_critical_damage_rate, v_critical_rate, v_critical_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate, v_evasion_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate, v_vitality_regeneration_rate DOUBLE DEFAULT 0;
    DECLARE v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate, v_shield_strength DOUBLE DEFAULT 0;
    DECLARE v_tenacity, v_resistance_rate, v_combo_rate, v_ignore_combo_rate DOUBLE DEFAULT 0;
    DECLARE v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate, v_ignore_stun_rate DOUBLE DEFAULT 0;
    DECLARE v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate, v_reflection_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate, v_resistance_to_different_faction_rate DOUBLE DEFAULT 0;
    DECLARE v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate, v_normal_resistance_rate DOUBLE DEFAULT 0;
    DECLARE v_skill_damage_rate, v_skill_resistance_rate DOUBLE DEFAULT 0;

    SELECT
        1, IFNULL(rare, ''), 0, 0, 0,
        NULL, 0, 0,
        IFNULL(power, 0), IFNULL(health, 0), IFNULL(physical_attack, 0), IFNULL(physical_defense, 0),
        IFNULL(magical_attack, 0), IFNULL(magical_defense, 0), IFNULL(chemical_attack, 0), IFNULL(chemical_defense, 0),
        IFNULL(atomic_attack, 0), IFNULL(atomic_defense, 0), IFNULL(mental_attack, 0), IFNULL(mental_defense, 0),
        IFNULL(speed, 0), IFNULL(critical_damage_rate, 0), IFNULL(critical_rate, 0), IFNULL(critical_resistance_rate, 0),
        IFNULL(ignore_critical_rate, 0), IFNULL(penetration_rate, 0), IFNULL(penetration_resistance_rate, 0), IFNULL(evasion_rate, 0),
        IFNULL(damage_absorption_rate, 0), IFNULL(ignore_damage_absorption_rate, 0), IFNULL(absorbed_damage_rate, 0), IFNULL(vitality_regeneration_rate, 0),
        IFNULL(vitality_regeneration_resistance_rate, 0), IFNULL(accuracy_rate, 0), IFNULL(lifesteal_rate, 0), IFNULL(shield_strength, 0),
        IFNULL(tenacity, 0), IFNULL(resistance_rate, 0), IFNULL(combo_rate, 0), IFNULL(ignore_combo_rate, 0),
        IFNULL(combo_damage_rate, 0), IFNULL(combo_resistance_rate, 0), IFNULL(stun_rate, 0), IFNULL(ignore_stun_rate, 0),
        IFNULL(reflection_rate, 0), IFNULL(ignore_reflection_rate, 0), IFNULL(reflection_damage_rate, 0), IFNULL(reflection_resistance_rate, 0),
        IFNULL(vital_energy, 0), IFNULL(vital_energy_regeneration_rate, 0), IFNULL(spirit_energy, 0), IFNULL(spirit_energy_regeneration_rate, 0), IFNULL(arcane_energy, 0), IFNULL(arcane_energy_regeneration_rate, 0), IFNULL(damage_to_different_faction_rate, 0), IFNULL(resistance_to_different_faction_rate, 0),
        IFNULL(damage_to_same_faction_rate, 0), IFNULL(resistance_to_same_faction_rate, 0), IFNULL(normal_damage_rate, 0), IFNULL(normal_resistance_rate, 0),
        IFNULL(skill_damage_rate, 0), IFNULL(skill_resistance_rate, 0)
    INTO
        v_found, v_rare, v_level, v_experience,
        v_star, v_position, v_affinity_level, v_affinity_experience,
        v_power, v_health, v_physical_attack,
        v_physical_defense, v_magical_attack, v_magical_defense, v_chemical_attack,
        v_chemical_defense, v_atomic_attack, v_atomic_defense, v_mental_attack,
        v_mental_defense, v_speed, v_critical_damage_rate, v_critical_rate,
        v_critical_resistance_rate, v_ignore_critical_rate, v_penetration_rate, v_penetration_resistance_rate,
        v_evasion_rate, v_damage_absorption_rate, v_ignore_damage_absorption_rate, v_absorbed_damage_rate,
        v_vitality_regeneration_rate, v_vitality_regeneration_resistance_rate, v_accuracy_rate, v_lifesteal_rate,
        v_shield_strength, v_tenacity, v_resistance_rate, v_combo_rate,
        v_ignore_combo_rate, v_combo_damage_rate, v_combo_resistance_rate, v_stun_rate,
        v_ignore_stun_rate, v_reflection_rate, v_ignore_reflection_rate, v_reflection_damage_rate,
        v_reflection_resistance_rate, v_vital_energy, v_vital_energy_regeneration_rate, v_spirit_energy, v_spirit_energy_regeneration_rate, v_arcane_energy, v_arcane_energy_regeneration_rate, v_damage_to_different_faction_rate,
        v_resistance_to_different_faction_rate, v_damage_to_same_faction_rate, v_resistance_to_same_faction_rate, v_normal_damage_rate,
        v_normal_resistance_rate, v_skill_damage_rate, v_skill_resistance_rate
    FROM outfits
    WHERE id = NEW.outfit_id
    LIMIT 1;

    -- Gán chỉ số vào NEW (không thể SELECT ... INTO NEW.cột)
    IF v_found = 1 THEN
        SET
            NEW.power = v_power,
            NEW.health = v_health,
            NEW.physical_attack = v_physical_attack,
            NEW.physical_defense = v_physical_defense,
            NEW.magical_attack = v_magical_attack,
            NEW.magical_defense = v_magical_defense,
            NEW.chemical_attack = v_chemical_attack,
            NEW.chemical_defense = v_chemical_defense,
            NEW.atomic_attack = v_atomic_attack,
            NEW.atomic_defense = v_atomic_defense,
            NEW.mental_attack = v_mental_attack,
            NEW.mental_defense = v_mental_defense,
            NEW.speed = v_speed,
            NEW.critical_damage_rate = v_critical_damage_rate,
            NEW.critical_rate = v_critical_rate,
            NEW.critical_resistance_rate = v_critical_resistance_rate,
            NEW.ignore_critical_rate = v_ignore_critical_rate,
            NEW.penetration_rate = v_penetration_rate,
            NEW.penetration_resistance_rate = v_penetration_resistance_rate,
            NEW.evasion_rate = v_evasion_rate,
            NEW.damage_absorption_rate = v_damage_absorption_rate,
            NEW.ignore_damage_absorption_rate = v_ignore_damage_absorption_rate,
            NEW.absorbed_damage_rate = v_absorbed_damage_rate,
            NEW.vitality_regeneration_rate = v_vitality_regeneration_rate,
            NEW.vitality_regeneration_resistance_rate = v_vitality_regeneration_resistance_rate,
            NEW.accuracy_rate = v_accuracy_rate,
            NEW.lifesteal_rate = v_lifesteal_rate,
            NEW.shield_strength = v_shield_strength,
            NEW.tenacity = v_tenacity,
            NEW.resistance_rate = v_resistance_rate,
            NEW.combo_rate = v_combo_rate,
            NEW.ignore_combo_rate = v_ignore_combo_rate,
            NEW.combo_damage_rate = v_combo_damage_rate,
            NEW.combo_resistance_rate = v_combo_resistance_rate,
            NEW.stun_rate = v_stun_rate,
            NEW.ignore_stun_rate = v_ignore_stun_rate,
            NEW.reflection_rate = v_reflection_rate,
            NEW.ignore_reflection_rate = v_ignore_reflection_rate,
            NEW.reflection_damage_rate = v_reflection_damage_rate,
            NEW.reflection_resistance_rate = v_reflection_resistance_rate,
            NEW.vital_energy = v_vital_energy,
            NEW.vital_energy_regeneration_rate = v_vital_energy_regeneration_rate,
            NEW.spirit_energy = v_spirit_energy,
            NEW.spirit_energy_regeneration_rate = v_spirit_energy_regeneration_rate,
            NEW.arcane_energy = v_arcane_energy,
            NEW.arcane_energy_regeneration_rate = v_arcane_energy_regeneration_rate,
            NEW.damage_to_different_faction_rate = v_damage_to_different_faction_rate,
            NEW.resistance_to_different_faction_rate = v_resistance_to_different_faction_rate,
            NEW.damage_to_same_faction_rate = v_damage_to_same_faction_rate,
            NEW.resistance_to_same_faction_rate = v_resistance_to_same_faction_rate,
            NEW.normal_damage_rate = v_normal_damage_rate,
            NEW.normal_resistance_rate = v_normal_resistance_rate,
            NEW.skill_damage_rate = v_skill_damage_rate,
            NEW.skill_resistance_rate = v_skill_resistance_rate;
    END IF;

    IF v_rare = '' AND NEW.rare IS NOT NULL AND NEW.rare <> '' THEN
        SET v_rare = NEW.rare;
    END IF;
    SET NEW.rare = v_rare;

    SELECT IFNULL(value, 1) INTO v_quality FROM rarity WHERE name = v_rare LIMIT 1;
    SET NEW.quality = IFNULL(v_quality, 1);

    IF IFNULL(NEW.level, 0) = 0 THEN SET NEW.level = v_level; END IF;
    IF IFNULL(NEW.experience, 0) = 0 THEN SET NEW.experience = v_experience; END IF;
    IF IFNULL(NEW.star, 0) = 0 THEN SET NEW.star = v_star; END IF;
    IF NEW.position IS NULL OR NEW.position = '' THEN SET NEW.position = v_position; END IF;
    IF IFNULL(NEW.affinity_level, 0) = 0 THEN SET NEW.affinity_level = v_affinity_level; END IF;
    IF IFNULL(NEW.affinity_experience, 0) = 0 THEN SET NEW.affinity_experience = v_affinity_experience; END IF;
    IF NEW.block IS NULL THEN SET NEW.block = FALSE; END IF;
END;
