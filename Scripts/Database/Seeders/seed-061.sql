-- ========================================================
-- 1. ACHIEVEMENTS
-- ========================================================

-- 1. Game Architecture (ACHIEVEMENTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_achievement_1', 'Crafting Achievements', 'CRAFTING', 'ACHIEVEMENTS', 'Achievement and Artifact Crafting Systems',
    -- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE
);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ach_design', 'arch_achievement_1', 'Design Tools'),
('cat_ach_mat_process', 'arch_achievement_1', 'Material Processing Tools'),
('cat_ach_refining', 'arch_achievement_1', 'Refining Tools'),
('cat_ach_machining', 'arch_achievement_1', 'Machining Tools'),
('cat_ach_rune_engrave', 'arch_achievement_1', 'Ancient Rune Engraving Tools'),
('cat_ach_assembly', 'arch_achievement_1', 'Assembly Tools'),
('cat_ach_energy', 'arch_achievement_1', 'Energy Tools'),
('cat_ach_testing', 'arch_achievement_1', 'Testing Tools'),
('cat_ach_finishing', 'arch_achievement_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_ach_design_table', 'cat_ach_design', 'Achievement Design Table'),
('tool_ach_struct_board', 'cat_ach_design', 'Achievement Structure Board'),
('tool_ach_model_projector', 'cat_ach_design', 'Achievement Model Projector'),
('tool_ach_struct_calculator', 'cat_ach_design', 'Structure Calculator'),
('tool_ach_energy_router', 'cat_ach_design', 'Energy Routing Machine'),
('tool_ach_struct_optimizer', 'cat_ach_design', 'Structure Optimizer Machine'),
('tool_ach_simulator', 'cat_ach_design', 'Achievement Simulator'),

-- 2. Material Processing Tools
('tool_ach_mat_table', 'cat_ach_mat_process', 'Material Processing Table'),
('tool_ach_mat_cutter', 'cat_ach_mat_process', 'Material Cutter Machine'),
('tool_ach_mat_grinder', 'cat_ach_mat_process', 'Material Grinding Machine'),
('tool_ach_mat_separator', 'cat_ach_mat_process', 'Material Separator Machine'),
('tool_ach_mat_purifier', 'cat_ach_mat_process', 'Material Purifying Machine'),
('tool_ach_mat_roaster', 'cat_ach_mat_process', 'Material Roasting Machine'),
('tool_ach_mat_cooler', 'cat_ach_mat_process', 'Material Cooling Machine'),
('tool_ach_mat_press', 'cat_ach_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_ach_refining_furnace', 'cat_ach_refining', 'Achievement Refining Furnace'),
('tool_ach_precision_furnace', 'cat_ach_refining', 'Precision Thermal Furnace'),
('tool_ach_multi_temp_furnace', 'cat_ach_refining', 'Multi-Temperature Furnace'),
('tool_ach_forging_hammer', 'cat_ach_refining', 'Refining Forging Hammer'),
('tool_ach_forging_machine', 'cat_ach_refining', 'Achievement Forging Machine'),
('tool_ach_refining_press', 'cat_ach_refining', 'Refining Press Machine'),
('tool_ach_quenching_machine', 'cat_ach_refining', 'Achievement Quenching Machine'),
('tool_ach_mat_stabilizer', 'cat_ach_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_ach_lathe', 'cat_ach_machining', 'Achievement Lathe Machine'),
('tool_ach_milling_machine', 'cat_ach_machining', 'Achievement Milling Machine'),
('tool_ach_drilling_machine', 'cat_ach_machining', 'Achievement Drilling Machine'),
('tool_ach_micro_cutter', 'cat_ach_machining', 'Micro Cutting Machine'),
('tool_ach_polishing_machine', 'cat_ach_machining', 'Achievement Polishing Machine'),
('tool_ach_struct_aligner', 'cat_ach_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_ach_rune_table', 'cat_ach_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_ach_rune_pen', 'cat_ach_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_ach_rune_chisel', 'cat_ach_rune_engrave', 'Ancient Rune Chisel'),
('tool_ach_rune_mold_set', 'cat_ach_rune_engrave', 'Ancient Rune Mold Set'),
('tool_ach_rune_engraver', 'cat_ach_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_ach_micro_engraver', 'cat_ach_rune_engrave', 'Micro Engraving Machine'),
('tool_ach_internal_engraver', 'cat_ach_rune_engrave', 'Internal Engraving Machine'),
('tool_ach_rune_analyzer', 'cat_ach_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_ach_assembly_table', 'cat_ach_assembly', 'Achievement Assembly Table'),
('tool_ach_component_positioner', 'cat_ach_assembly', 'Component Positioner'),
('tool_ach_energy_welder', 'cat_ach_assembly', 'Energy Welding Machine'),
('tool_ach_mat_linker', 'cat_ach_assembly', 'Material Bonding Machine'),
('tool_ach_core_installer', 'cat_ach_assembly', 'Core Installation Machine'),
('tool_ach_circuit_installer', 'cat_ach_assembly', 'Circuit Installation Machine'),
('tool_ach_rune_installer', 'cat_ach_assembly', 'Rune Installation Machine'),
('tool_ach_struct_fastener', 'cat_ach_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_ach_energy_tank', 'cat_ach_energy', 'Achievement Energy Tank'),
('tool_ach_energy_converter', 'cat_ach_energy', 'Energy Converter Unit'),
('tool_ach_energy_controller', 'cat_ach_energy', 'Energy Controller Unit'),
('tool_ach_energy_distributor', 'cat_ach_energy', 'Energy Distribution Unit'),
('tool_ach_energy_amplifier', 'cat_ach_energy', 'Energy Amplifier Unit'),
('tool_ach_pressure_reducer', 'cat_ach_energy', 'Energy Pressure Reducer'),
('tool_ach_energy_stabilizer', 'cat_ach_energy', 'Energy Stabilizer Unit'),
('tool_ach_energy_charger', 'cat_ach_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_ach_scanner', 'cat_ach_testing', 'Achievement Structure Scanner'),
('tool_ach_mat_analyzer', 'cat_ach_testing', 'Material Testing Analyzer'),
('tool_ach_durability_tester', 'cat_ach_testing', 'Durability Tester'),
('tool_ach_conduction_tester', 'cat_ach_testing', 'Energy Conduction Tester'),
('tool_ach_rune_tester', 'cat_ach_testing', 'Rune Structure Tester'),
('tool_ach_core_tester', 'cat_ach_testing', 'Core Operation Tester'),
('tool_ach_leak_detector', 'cat_ach_testing', 'Energy Leak Detector'),
('tool_ach_sync_tester', 'cat_ach_testing', 'Synchronization Tester'),
('tool_ach_combat_simulator', 'cat_ach_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_ach_protective_coater', 'cat_ach_finishing', 'Protective Coating Machine'),
('tool_ach_finishing_polisher', 'cat_ach_finishing', 'Surface Finishing Polisher'),
('tool_ach_marking_machine', 'cat_ach_finishing', 'Marking & Stamping Machine'),
('tool_ach_sealing_machine', 'cat_ach_finishing', 'Achievement Sealing Machine'),
('tool_ach_synchronizer', 'cat_ach_finishing', 'Achievement Synchronizer Device'),
('tool_ach_packaging_machine', 'cat_ach_finishing', 'Achievement Packaging Machine');

-- ========================================================
-- 2. ALCHEMIES
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_alchemy_1', 'Crafting Alchemies', 'CRAFTING', 'ALCHEMIES', 'Alchemy and Pill Refining Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE
    );

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_alc_prep', 'arch_alchemy_1', 'Preparation Tools'),
('cat_alc_refine', 'arch_alchemy_1', 'Refining Tools'),
('cat_alc_temp', 'arch_alchemy_1', 'Thermal Control Tools'),
('cat_alc_press', 'arch_alchemy_1', 'Pressure Tools'),
('cat_alc_rune', 'arch_alchemy_1', 'Ancient Rune Tools'),
('cat_alc_energy', 'arch_alchemy_1', 'Energy Tools'),
('cat_alc_form', 'arch_alchemy_1', 'Pill Formation Tools'),
('cat_alc_inspect', 'arch_alchemy_1', 'Inspection Tools'),
('cat_alc_finish', 'arch_alchemy_1', 'Finishing Tools');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Preparation Tools
('tool_alc_craft_table', 'cat_alc_prep', 'Alchemy Crafting Table'),
('tool_alc_herb_tray', 'cat_alc_prep', 'Herb Sorting Tray'),
('tool_alc_herb_scale', 'cat_alc_prep', 'Herb Measuring Scale'),
('tool_alc_herb_glass', 'cat_alc_prep', 'Herb Magnifying Glass'),
('tool_alc_herb_analyzer', 'cat_alc_prep', 'Herb Analyzer'),
('tool_alc_property_sorter', 'cat_alc_prep', 'Medicinal Property Sorter'),

-- 2. Refining Tools
('tool_alc_grinder', 'cat_alc_refine', 'Medicinal Grinder'),
('tool_alc_cutter', 'cat_alc_refine', 'Medicinal Cutter'),
('tool_alc_dryer', 'cat_alc_refine', 'Medicinal Dryer'),
('tool_alc_extractor', 'cat_alc_refine', 'Property Extractor'),
('tool_alc_filter', 'cat_alc_refine', 'Property Filter'),
('tool_alc_concentrator', 'cat_alc_refine', 'Property Concentrator'),
('tool_alc_refiner', 'cat_alc_refine', 'Property Refiner'),
('tool_alc_separator', 'cat_alc_refine', 'Property Separator'),

-- 3. Thermal Control Tools
('tool_alc_furnace', 'cat_alc_temp', 'Alchemy Furnace'),
('tool_alc_precision_furnace', 'cat_alc_temp', 'Precision Thermal Furnace'),
('tool_alc_multizone_furnace', 'cat_alc_temp', 'Multi-Zone Thermal Furnace'),
('tool_alc_temp_controller', 'cat_alc_temp', 'Thermal Controller'),
('tool_alc_temp_monitor', 'cat_alc_temp', 'Thermal Monitor'),
('tool_alc_temp_stabilizer', 'cat_alc_temp', 'Thermal Stabilizer'),

-- 4. Pressure Tools
('tool_alc_press_chamber', 'cat_alc_press', 'Pressurized Alchemy Chamber'),
('tool_alc_booster', 'cat_alc_press', 'Pressure Booster'),
('tool_alc_reducer', 'cat_alc_press', 'Pressure Reducer'),
('tool_alc_press_stabilizer', 'cat_alc_press', 'Pressure Stabilizer'),
('tool_alc_press_gauge', 'cat_alc_press', 'Property Pressure Gauge'),

-- 5. Ancient Rune Tools
('tool_alc_rune_engraver', 'cat_alc_rune', 'Property Rune Engraving Table'),
('tool_alc_rune_pen', 'cat_alc_rune', 'Medicinal Rune Pen'),
('tool_alc_rune_machine', 'cat_alc_rune', 'Automated Rune Engraver'),
('tool_alc_micro_rune_machine', 'cat_alc_rune', 'Micro-Rune Engraver'),
('tool_alc_rune_analyzer', 'cat_alc_rune', 'Rune Analyzer'),
('tool_alc_rune_synchronizer', 'cat_alc_rune', 'Rune Synchronizer'),

-- 6. Energy Tools
('tool_alc_energy_container', 'cat_alc_energy', 'Medicinal Energy Container'),
('tool_alc_energy_converter', 'cat_alc_energy', 'Energy Converter'),
('tool_alc_energy_controller', 'cat_alc_energy', 'Energy Controller'),
('tool_alc_energy_distributor', 'cat_alc_energy', 'Energy Distributor'),
('tool_alc_energy_stabilizer', 'cat_alc_energy', 'Energy Stabilizer'),
('tool_alc_energy_meter', 'cat_alc_energy', 'Energy Meter'),
('tool_alc_property_activator', 'cat_alc_energy', 'Property Activator'),

-- 7. Pill Formation Tools
('tool_alc_pill_former', 'cat_alc_form', 'Pill Formation Machine'),
('tool_alc_property_compressor', 'cat_alc_form', 'Property Compressor'),
('tool_alc_pill_shaper', 'cat_alc_form', 'Pill Shaper'),
('tool_alc_core_maker', 'cat_alc_form', 'Pill Core Injector'),
('tool_alc_homogenizer', 'cat_alc_form', 'Property Homogenizer'),
('tool_alc_pill_stabilizer', 'cat_alc_form', 'Pill Structure Stabilizer'),

-- 8. Inspection Tools
('tool_alc_pill_scanner', 'cat_alc_inspect', 'Pill Structure Scanner'),
('tool_alc_component_analyzer', 'cat_alc_inspect', 'Component Analyzer'),
('tool_alc_potency_meter', 'cat_alc_inspect', 'Potency Meter'),
('tool_alc_purity_meter', 'cat_alc_inspect', 'Purity Meter'),
('tool_alc_stability_tester', 'cat_alc_inspect', 'Stability Tester'),
('tool_alc_compatibility_tester', 'cat_alc_inspect', 'Compatibility Tester'),
('tool_alc_absorption_simulator', 'cat_alc_inspect', 'Absorption Simulator'),
('tool_alc_release_simulator', 'cat_alc_inspect', 'Release Rate Simulator'),

-- 9. Finishing Tools
('tool_alc_coater', 'cat_alc_finish', 'Pill Coating Machine'),
('tool_alc_rune_coater', 'cat_alc_finish', 'Rune Coating Machine'),
('tool_alc_sealer', 'cat_alc_finish', 'Pill Sealer'),
('tool_alc_marker', 'cat_alc_finish', 'Pill Marking Machine'),
('tool_alc_packager', 'cat_alc_finish', 'Pill Packaging Machine');

-- ========================================================
-- 3. ARCHITECTURES
-- ========================================================

-- 1. Game Architecture (ARCHITECTURES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_architecture_1', 'Crafting Architectures', 'CRAFTING', 'ARCHITECTURES', 'Architecture and Artifact Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_arc_design', 'arch_architecture_1', 'Design Tools'),
('cat_arc_mat_process', 'arch_architecture_1', 'Material Processing Tools'),
('cat_arc_refining', 'arch_architecture_1', 'Refining Tools'),
('cat_arc_machining', 'arch_architecture_1', 'Machining Tools'),
('cat_arc_rune_engrave', 'arch_architecture_1', 'Ancient Rune Engraving Tools'),
('cat_arc_assembly', 'arch_architecture_1', 'Assembly Tools'),
('cat_arc_energy', 'arch_architecture_1', 'Energy Tools'),
('cat_arc_testing', 'arch_architecture_1', 'Testing Tools'),
('cat_arc_finishing', 'arch_architecture_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_arc_design_table', 'cat_arc_design', 'Architecture Design Table'),
('tool_arc_struct_board', 'cat_arc_design', 'Architecture Structure Board'),
('tool_arc_model_projector', 'cat_arc_design', 'Architecture Model Projector'),
('tool_arc_struct_calculator', 'cat_arc_design', 'Structure Calculator'),
('tool_arc_energy_router', 'cat_arc_design', 'Energy Routing Machine'),
('tool_arc_struct_optimizer', 'cat_arc_design', 'Structure Optimizer Machine'),
('tool_arc_simulator', 'cat_arc_design', 'Architecture Simulator'),

-- 2. Material Processing Tools
('tool_arc_mat_table', 'cat_arc_mat_process', 'Material Processing Table'),
('tool_arc_mat_cutter', 'cat_arc_mat_process', 'Material Cutter Machine'),
('tool_arc_mat_grinder', 'cat_arc_mat_process', 'Material Grinding Machine'),
('tool_arc_mat_separator', 'cat_arc_mat_process', 'Material Separator Machine'),
('tool_arc_mat_purifier', 'cat_arc_mat_process', 'Material Purifying Machine'),
('tool_arc_mat_roaster', 'cat_arc_mat_process', 'Material Roasting Machine'),
('tool_arc_mat_cooler', 'cat_arc_mat_process', 'Material Cooling Machine'),
('tool_arc_mat_press', 'cat_arc_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_arc_refining_furnace', 'cat_arc_refining', 'Architecture Refining Furnace'),
('tool_arc_precision_furnace', 'cat_arc_refining', 'Precision Thermal Furnace'),
('tool_arc_multi_temp_furnace', 'cat_arc_refining', 'Multi-Temperature Furnace'),
('tool_arc_forging_hammer', 'cat_arc_refining', 'Refining Forging Hammer'),
('tool_arc_forging_machine', 'cat_arc_refining', 'Architecture Forging Machine'),
('tool_arc_refining_press', 'cat_arc_refining', 'Refining Press Machine'),
('tool_arc_quenching_machine', 'cat_arc_refining', 'Architecture Quenching Machine'),
('tool_arc_mat_stabilizer', 'cat_arc_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_arc_lathe', 'cat_arc_machining', 'Architecture Lathe Machine'),
('tool_arc_milling_machine', 'cat_arc_machining', 'Architecture Milling Machine'),
('tool_arc_drilling_machine', 'cat_arc_machining', 'Architecture Drilling Machine'),
('tool_arc_micro_cutter', 'cat_arc_machining', 'Micro Cutting Machine'),
('tool_arc_polishing_machine', 'cat_arc_machining', 'Architecture Polishing Machine'),
('tool_arc_struct_aligner', 'cat_arc_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_arc_rune_table', 'cat_arc_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_arc_rune_pen', 'cat_arc_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_arc_rune_chisel', 'cat_arc_rune_engrave', 'Ancient Rune Chisel'),
('tool_arc_rune_mold_set', 'cat_arc_rune_engrave', 'Ancient Rune Mold Set'),
('tool_arc_rune_engraver', 'cat_arc_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_arc_micro_engraver', 'cat_arc_rune_engrave', 'Micro Engraving Machine'),
('tool_arc_internal_engraver', 'cat_arc_rune_engrave', 'Internal Engraving Machine'),
('tool_arc_rune_analyzer', 'cat_arc_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_arc_assembly_table', 'cat_arc_assembly', 'Architecture Assembly Table'),
('tool_arc_component_positioner', 'cat_arc_assembly', 'Component Positioner'),
('tool_arc_energy_welder', 'cat_arc_assembly', 'Energy Welding Machine'),
('tool_arc_mat_linker', 'cat_arc_assembly', 'Material Bonding Machine'),
('tool_arc_core_installer', 'cat_arc_assembly', 'Core Installation Machine'),
('tool_arc_circuit_installer', 'cat_arc_assembly', 'Circuit Installation Machine'),
('tool_arc_rune_installer', 'cat_arc_assembly', 'Rune Installation Machine'),
('tool_arc_struct_fastener', 'cat_arc_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_arc_energy_tank', 'cat_arc_energy', 'Architecture Energy Tank'),
('tool_arc_energy_converter', 'cat_arc_energy', 'Energy Converter Unit'),
('tool_arc_energy_controller', 'cat_arc_energy', 'Energy Controller Unit'),
('tool_arc_energy_distributor', 'cat_arc_energy', 'Energy Distribution Unit'),
('tool_arc_energy_amplifier', 'cat_arc_energy', 'Energy Amplifier Unit'),
('tool_arc_pressure_reducer', 'cat_arc_energy', 'Energy Pressure Reducer'),
('tool_arc_energy_stabilizer', 'cat_arc_energy', 'Energy Stabilizer Unit'),
('tool_arc_energy_charger', 'cat_arc_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_arc_scanner', 'cat_arc_testing', 'Architecture Structure Scanner'),
('tool_arc_mat_analyzer', 'cat_arc_testing', 'Material Testing Analyzer'),
('tool_arc_durability_tester', 'cat_arc_testing', 'Durability Tester'),
('tool_arc_conduction_tester', 'cat_arc_testing', 'Energy Conduction Tester'),
('tool_arc_rune_tester', 'cat_arc_testing', 'Rune Structure Tester'),
('tool_arc_core_tester', 'cat_arc_testing', 'Core Operation Tester'),
('tool_arc_leak_detector', 'cat_arc_testing', 'Energy Leak Detector'),
('tool_arc_sync_tester', 'cat_arc_testing', 'Synchronization Tester'),
('tool_arc_combat_simulator', 'cat_arc_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_arc_protective_coater', 'cat_arc_finishing', 'Protective Coating Machine'),
('tool_arc_finishing_polisher', 'cat_arc_finishing', 'Surface Finishing Polisher'),
('tool_arc_marking_machine', 'cat_arc_finishing', 'Marking & Stamping Machine'),
('tool_arc_sealing_machine', 'cat_arc_finishing', 'Architecture Sealing Machine'),
('tool_arc_synchronizer', 'cat_arc_finishing', 'Architecture Synchronizer Device'),
('tool_arc_packaging_machine', 'cat_arc_finishing', 'Architecture Packaging Machine');

-- ========================================================
-- 4. ARTIFACTS
-- ========================================================

-- 1. Game Architecture (ARTIFACTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_artifact_1', 'Crafting Artifacts', 'CRAFTING', 'ARTIFACTS', 'Artifact Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_art_design', 'arch_artifact_1', 'Design Tools'),
('cat_art_mat_process', 'arch_artifact_1', 'Material Processing Tools'),
('cat_art_refining', 'arch_artifact_1', 'Refining Tools'),
('cat_art_machining', 'arch_artifact_1', 'Machining Tools'),
('cat_art_rune_engrave', 'arch_artifact_1', 'Ancient Rune Engraving Tools'),
('cat_art_assembly', 'arch_artifact_1', 'Assembly Tools'),
('cat_art_energy', 'arch_artifact_1', 'Energy Tools'),
('cat_art_testing', 'arch_artifact_1', 'Testing Tools'),
('cat_art_finishing', 'arch_artifact_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_art_design_table', 'cat_art_design', 'Artifact Design Table'),
('tool_art_struct_board', 'cat_art_design', 'Artifact Structure Board'),
('tool_art_model_projector', 'cat_art_design', 'Artifact Model Projector'),
('tool_art_struct_calculator', 'cat_art_design', 'Structure Calculator'),
('tool_art_energy_router', 'cat_art_design', 'Energy Routing Machine'),
('tool_art_struct_optimizer', 'cat_art_design', 'Structure Optimizer Machine'),
('tool_art_simulator', 'cat_art_design', 'Artifact Simulator'),

-- 2. Material Processing Tools
('tool_art_mat_table', 'cat_art_mat_process', 'Material Processing Table'),
('tool_art_mat_cutter', 'cat_art_mat_process', 'Material Cutter Machine'),
('tool_art_mat_grinder', 'cat_art_mat_process', 'Material Grinding Machine'),
('tool_art_mat_separator', 'cat_art_mat_process', 'Material Separator Machine'),
('tool_art_mat_purifier', 'cat_art_mat_process', 'Material Purifying Machine'),
('tool_art_mat_roaster', 'cat_art_mat_process', 'Material Roasting Machine'),
('tool_art_mat_cooler', 'cat_art_mat_process', 'Material Cooling Machine'),
('tool_art_mat_press', 'cat_art_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_art_refining_furnace', 'cat_art_refining', 'Artifact Refining Furnace'),
('tool_art_precision_furnace', 'cat_art_refining', 'Precision Thermal Furnace'),
('tool_art_multi_temp_furnace', 'cat_art_refining', 'Multi-Temperature Furnace'),
('tool_art_forging_hammer', 'cat_art_refining', 'Refining Forging Hammer'),
('tool_art_forging_machine', 'cat_art_refining', 'Artifact Forging Machine'),
('tool_art_refining_press', 'cat_art_refining', 'Refining Press Machine'),
('tool_art_quenching_machine', 'cat_art_refining', 'Artifact Quenching Machine'),
('tool_art_mat_stabilizer', 'cat_art_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_art_lathe', 'cat_art_machining', 'Artifact Lathe Machine'),
('tool_art_milling_machine', 'cat_art_machining', 'Artifact Milling Machine'),
('tool_art_drilling_machine', 'cat_art_machining', 'Artifact Drilling Machine'),
('tool_art_micro_cutter', 'cat_art_machining', 'Micro Cutting Machine'),
('tool_art_polishing_machine', 'cat_art_machining', 'Artifact Polishing Machine'),
('tool_art_struct_aligner', 'cat_art_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_art_rune_table', 'cat_art_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_art_rune_pen', 'cat_art_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_art_rune_chisel', 'cat_art_rune_engrave', 'Ancient Rune Chisel'),
('tool_art_rune_mold_set', 'cat_art_rune_engrave', 'Ancient Rune Mold Set'),
('tool_art_rune_engraver', 'cat_art_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_art_micro_engraver', 'cat_art_rune_engrave', 'Micro Engraving Machine'),
('tool_art_internal_engraver', 'cat_art_rune_engrave', 'Internal Engraving Machine'),
('tool_art_rune_analyzer', 'cat_art_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_art_assembly_table', 'cat_art_assembly', 'Artifact Assembly Table'),
('tool_art_component_positioner', 'cat_art_assembly', 'Component Positioner'),
('tool_art_energy_welder', 'cat_art_assembly', 'Energy Welding Machine'),
('tool_art_mat_linker', 'cat_art_assembly', 'Material Bonding Machine'),
('tool_art_core_installer', 'cat_art_assembly', 'Core Installation Machine'),
('tool_art_circuit_installer', 'cat_art_assembly', 'Circuit Installation Machine'),
('tool_art_rune_installer', 'cat_art_assembly', 'Rune Installation Machine'),
('tool_art_struct_fastener', 'cat_art_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_art_energy_tank', 'cat_art_energy', 'Artifact Energy Tank'),
('tool_art_energy_converter', 'cat_art_energy', 'Energy Converter Unit'),
('tool_art_energy_controller', 'cat_art_energy', 'Energy Controller Unit'),
('tool_art_energy_distributor', 'cat_art_energy', 'Energy Distribution Unit'),
('tool_art_energy_amplifier', 'cat_art_energy', 'Energy Amplifier Unit'),
('tool_art_pressure_reducer', 'cat_art_energy', 'Energy Pressure Reducer'),
('tool_art_energy_stabilizer', 'cat_art_energy', 'Energy Stabilizer Unit'),
('tool_art_energy_charger', 'cat_art_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_art_scanner', 'cat_art_testing', 'Artifact Structure Scanner'),
('tool_art_mat_analyzer', 'cat_art_testing', 'Material Testing Analyzer'),
('tool_art_durability_tester', 'cat_art_testing', 'Durability Tester'),
('tool_art_conduction_tester', 'cat_art_testing', 'Energy Conduction Tester'),
('tool_art_rune_tester', 'cat_art_testing', 'Rune Structure Tester'),
('tool_art_core_tester', 'cat_art_testing', 'Core Operation Tester'),
('tool_art_leak_detector', 'cat_art_testing', 'Energy Leak Detector'),
('tool_art_sync_tester', 'cat_art_testing', 'Synchronization Tester'),
('tool_art_combat_simulator', 'cat_art_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_art_protective_coater', 'cat_art_finishing', 'Protective Coating Machine'),
('tool_art_finishing_polisher', 'cat_art_finishing', 'Surface Finishing Polisher'),
('tool_art_marking_machine', 'cat_art_finishing', 'Marking & Stamping Machine'),
('tool_art_sealing_machine', 'cat_art_finishing', 'Artifact Sealing Machine'),
('tool_art_synchronizer', 'cat_art_finishing', 'Artifact Synchronizer Device'),
('tool_art_packaging_machine', 'cat_art_finishing', 'Artifact Packaging Machine');

-- ========================================================
-- 5. ARTWORKS
-- ========================================================

-- 1. Game Architecture (ARTWORKS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_artwork_1', 'Crafting Artworks', 'CRAFTING', 'ARTWORKS', 'Artwork Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_arw_design', 'arch_artwork_1', 'Design Tools'),
('cat_arw_mat_process', 'arch_artwork_1', 'Material Processing Tools'),
('cat_arw_refining', 'arch_artwork_1', 'Refining Tools'),
('cat_arw_machining', 'arch_artwork_1', 'Machining Tools'),
('cat_arw_rune_engrave', 'arch_artwork_1', 'Ancient Rune Engraving Tools'),
('cat_arw_assembly', 'arch_artwork_1', 'Assembly Tools'),
('cat_arw_energy', 'arch_artwork_1', 'Energy Tools'),
('cat_arw_testing', 'arch_artwork_1', 'Testing Tools'),
('cat_arw_finishing', 'arch_artwork_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_arw_design_table', 'cat_arw_design', 'Artwork Design Table'),
('tool_arw_struct_board', 'cat_arw_design', 'Artwork Structure Board'),
('tool_arw_model_projector', 'cat_arw_design', 'Artwork Model Projector'),
('tool_arw_struct_calculator', 'cat_arw_design', 'Structure Calculator'),
('tool_arw_energy_router', 'cat_arw_design', 'Energy Routing Machine'),
('tool_arw_struct_optimizer', 'cat_arw_design', 'Structure Optimizer Machine'),
('tool_arw_simulator', 'cat_arw_design', 'Artwork Simulator'),

-- 2. Material Processing Tools
('tool_arw_mat_table', 'cat_arw_mat_process', 'Material Processing Table'),
('tool_arw_mat_cutter', 'cat_arw_mat_process', 'Material Cutter Machine'),
('tool_arw_mat_grinder', 'cat_arw_mat_process', 'Material Grinding Machine'),
('tool_arw_mat_separator', 'cat_arw_mat_process', 'Material Separator Machine'),
('tool_arw_mat_purifier', 'cat_arw_mat_process', 'Material Purifying Machine'),
('tool_arw_mat_roaster', 'cat_arw_mat_process', 'Material Roasting Machine'),
('tool_arw_mat_cooler', 'cat_arw_mat_process', 'Material Cooling Machine'),
('tool_arw_mat_press', 'cat_arw_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_arw_refining_furnace', 'cat_arw_refining', 'Artwork Refining Furnace'),
('tool_arw_precision_furnace', 'cat_arw_refining', 'Precision Thermal Furnace'),
('tool_arw_multi_temp_furnace', 'cat_arw_refining', 'Multi-Temperature Furnace'),
('tool_arw_forging_hammer', 'cat_arw_refining', 'Refining Forging Hammer'),
('tool_arw_forging_machine', 'cat_arw_refining', 'Artwork Forging Machine'),
('tool_arw_refining_press', 'cat_arw_refining', 'Refining Press Machine'),
('tool_arw_quenching_machine', 'cat_arw_refining', 'Artwork Quenching Machine'),
('tool_arw_mat_stabilizer', 'cat_arw_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_arw_lathe', 'cat_arw_machining', 'Artwork Lathe Machine'),
('tool_arw_milling_machine', 'cat_arw_machining', 'Artwork Milling Machine'),
('tool_arw_drilling_machine', 'cat_arw_machining', 'Artwork Drilling Machine'),
('tool_arw_micro_cutter', 'cat_arw_machining', 'Micro Cutting Machine'),
('tool_arw_polishing_machine', 'cat_arw_machining', 'Artwork Polishing Machine'),
('tool_arw_struct_aligner', 'cat_arw_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_arw_rune_table', 'cat_arw_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_arw_rune_pen', 'cat_arw_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_arw_rune_chisel', 'cat_arw_rune_engrave', 'Ancient Rune Chisel'),
('tool_arw_rune_mold_set', 'cat_arw_rune_engrave', 'Ancient Rune Mold Set'),
('tool_arw_rune_engraver', 'cat_arw_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_arw_micro_engraver', 'cat_arw_rune_engrave', 'Micro Engraving Machine'),
('tool_arw_internal_engraver', 'cat_arw_rune_engrave', 'Internal Engraving Machine'),
('tool_arw_rune_analyzer', 'cat_arw_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_arw_assembly_table', 'cat_arw_assembly', 'Artwork Assembly Table'),
('tool_arw_component_positioner', 'cat_arw_assembly', 'Component Positioner'),
('tool_arw_energy_welder', 'cat_arw_assembly', 'Energy Welding Machine'),
('tool_arw_mat_linker', 'cat_arw_assembly', 'Material Bonding Machine'),
('tool_arw_core_installer', 'cat_arw_assembly', 'Core Installation Machine'),
('tool_arw_circuit_installer', 'cat_arw_assembly', 'Circuit Installation Machine'),
('tool_arw_rune_installer', 'cat_arw_assembly', 'Rune Installation Machine'),
('tool_arw_struct_fastener', 'cat_arw_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_arw_energy_tank', 'cat_arw_energy', 'Artwork Energy Tank'),
('tool_arw_energy_converter', 'cat_arw_energy', 'Energy Converter Unit'),
('tool_arw_energy_controller', 'cat_arw_energy', 'Energy Controller Unit'),
('tool_arw_energy_distributor', 'cat_arw_energy', 'Energy Distribution Unit'),
('tool_arw_energy_amplifier', 'cat_arw_energy', 'Energy Amplifier Unit'),
('tool_arw_pressure_reducer', 'cat_arw_energy', 'Energy Pressure Reducer'),
('tool_arw_energy_stabilizer', 'cat_arw_energy', 'Energy Stabilizer Unit'),
('tool_arw_energy_charger', 'cat_arw_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_arw_scanner', 'cat_arw_testing', 'Artwork Structure Scanner'),
('tool_arw_mat_analyzer', 'cat_arw_testing', 'Material Testing Analyzer'),
('tool_arw_durability_tester', 'cat_arw_testing', 'Durability Tester'),
('tool_arw_conduction_tester', 'cat_arw_testing', 'Energy Conduction Tester'),
('tool_arw_rune_tester', 'cat_arw_testing', 'Rune Structure Tester'),
('tool_arw_core_tester', 'cat_arw_testing', 'Core Operation Tester'),
('tool_arw_leak_detector', 'cat_arw_testing', 'Energy Leak Detector'),
('tool_arw_sync_tester', 'cat_arw_testing', 'Synchronization Tester'),
('tool_arw_combat_simulator', 'cat_arw_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_arw_protective_coater', 'cat_arw_finishing', 'Protective Coating Machine'),
('tool_arw_finishing_polisher', 'cat_arw_finishing', 'Surface Finishing Polisher'),
('tool_arw_marking_machine', 'cat_arw_finishing', 'Marking & Stamping Machine'),
('tool_arw_sealing_machine', 'cat_arw_finishing', 'Artwork Sealing Machine'),
('tool_arw_synchronizer', 'cat_arw_finishing', 'Artwork Synchronizer Device'),
('tool_arw_packaging_machine', 'cat_arw_finishing', 'Artwork Packaging Machine');

-- ========================================================
-- 6. AVATARS
-- ========================================================

-- 1. Game Architecture (AVATARS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_avatar_1', 'Crafting Avatars', 'CRAFTING', 'AVATARS', 'Avatar Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ava_design', 'arch_avatar_1', 'Design Tools'),
('cat_ava_mat_process', 'arch_avatar_1', 'Material Processing Tools'),
('cat_ava_refining', 'arch_avatar_1', 'Refining Tools'),
('cat_ava_machining', 'arch_avatar_1', 'Machining Tools'),
('cat_ava_rune_engrave', 'arch_avatar_1', 'Ancient Rune Engraving Tools'),
('cat_ava_assembly', 'arch_avatar_1', 'Assembly Tools'),
('cat_ava_energy', 'arch_avatar_1', 'Energy Tools'),
('cat_ava_testing', 'arch_avatar_1', 'Testing Tools'),
('cat_ava_finishing', 'arch_avatar_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_ava_design_table', 'cat_ava_design', 'Avatar Design Table'),
('tool_ava_struct_board', 'cat_ava_design', 'Avatar Structure Board'),
('tool_ava_model_projector', 'cat_ava_design', 'Avatar Model Projector'),
('tool_ava_struct_calculator', 'cat_ava_design', 'Structure Calculator'),
('tool_ava_energy_router', 'cat_ava_design', 'Energy Routing Machine'),
('tool_ava_struct_optimizer', 'cat_ava_design', 'Structure Optimizer Machine'),
('tool_ava_simulator', 'cat_ava_design', 'Avatar Simulator'),

-- 2. Material Processing Tools
('tool_ava_mat_table', 'cat_ava_mat_process', 'Material Processing Table'),
('tool_ava_mat_cutter', 'cat_ava_mat_process', 'Material Cutter Machine'),
('tool_ava_mat_grinder', 'cat_ava_mat_process', 'Material Grinding Machine'),
('tool_ava_mat_separator', 'cat_ava_mat_process', 'Material Separator Machine'),
('tool_ava_mat_purifier', 'cat_ava_mat_process', 'Material Purifying Machine'),
('tool_ava_mat_roaster', 'cat_ava_mat_process', 'Material Roasting Machine'),
('tool_ava_mat_cooler', 'cat_ava_mat_process', 'Material Cooling Machine'),
('tool_ava_mat_press', 'cat_ava_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_ava_refining_furnace', 'cat_ava_refining', 'Avatar Refining Furnace'),
('tool_ava_precision_furnace', 'cat_ava_refining', 'Precision Thermal Furnace'),
('tool_ava_multi_temp_furnace', 'cat_ava_refining', 'Multi-Temperature Furnace'),
('tool_ava_forging_hammer', 'cat_ava_refining', 'Refining Forging Hammer'),
('tool_ava_forging_machine', 'cat_ava_refining', 'Avatar Forging Machine'),
('tool_ava_refining_press', 'cat_ava_refining', 'Refining Press Machine'),
('tool_ava_quenching_machine', 'cat_ava_refining', 'Avatar Quenching Machine'),
('tool_ava_mat_stabilizer', 'cat_ava_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_ava_lathe', 'cat_ava_machining', 'Avatar Lathe Machine'),
('tool_ava_milling_machine', 'cat_ava_machining', 'Avatar Milling Machine'),
('tool_ava_drilling_machine', 'cat_ava_machining', 'Avatar Drilling Machine'),
('tool_ava_micro_cutter', 'cat_ava_machining', 'Micro Cutting Machine'),
('tool_ava_polishing_machine', 'cat_ava_machining', 'Avatar Polishing Machine'),
('tool_ava_struct_aligner', 'cat_ava_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_ava_rune_table', 'cat_ava_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_ava_rune_pen', 'cat_ava_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_ava_rune_chisel', 'cat_ava_rune_engrave', 'Ancient Rune Chisel'),
('tool_ava_rune_mold_set', 'cat_ava_rune_engrave', 'Ancient Rune Mold Set'),
('tool_ava_rune_engraver', 'cat_ava_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_ava_micro_engraver', 'cat_ava_rune_engrave', 'Micro Engraving Machine'),
('tool_ava_internal_engraver', 'cat_ava_rune_engrave', 'Internal Engraving Machine'),
('tool_ava_rune_analyzer', 'cat_ava_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_ava_assembly_table', 'cat_ava_assembly', 'Avatar Assembly Table'),
('tool_ava_component_positioner', 'cat_ava_assembly', 'Component Positioner'),
('tool_ava_energy_welder', 'cat_ava_assembly', 'Energy Welding Machine'),
('tool_ava_mat_linker', 'cat_ava_assembly', 'Material Bonding Machine'),
('tool_ava_core_installer', 'cat_ava_assembly', 'Core Installation Machine'),
('tool_ava_circuit_installer', 'cat_ava_assembly', 'Circuit Installation Machine'),
('tool_ava_rune_installer', 'cat_ava_assembly', 'Rune Installation Machine'),
('tool_ava_struct_fastener', 'cat_ava_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_ava_energy_tank', 'cat_ava_energy', 'Avatar Energy Tank'),
('tool_ava_energy_converter', 'cat_ava_energy', 'Energy Converter Unit'),
('tool_ava_energy_controller', 'cat_ava_energy', 'Energy Controller Unit'),
('tool_ava_energy_distributor', 'cat_ava_energy', 'Energy Distribution Unit'),
('tool_ava_energy_amplifier', 'cat_ava_energy', 'Energy Amplifier Unit'),
('tool_ava_pressure_reducer', 'cat_ava_energy', 'Energy Pressure Reducer'),
('tool_ava_energy_stabilizer', 'cat_ava_energy', 'Energy Stabilizer Unit'),
('tool_ava_energy_charger', 'cat_ava_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_ava_scanner', 'cat_ava_testing', 'Avatar Structure Scanner'),
('tool_ava_mat_analyzer', 'cat_ava_testing', 'Material Testing Analyzer'),
('tool_ava_durability_tester', 'cat_ava_testing', 'Durability Tester'),
('tool_ava_conduction_tester', 'cat_ava_testing', 'Energy Conduction Tester'),
('tool_ava_rune_tester', 'cat_ava_testing', 'Rune Structure Tester'),
('tool_ava_core_tester', 'cat_ava_testing', 'Core Operation Tester'),
('tool_ava_leak_detector', 'cat_ava_testing', 'Energy Leak Detector'),
('tool_ava_sync_tester', 'cat_ava_testing', 'Synchronization Tester'),
('tool_ava_combat_simulator', 'cat_ava_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_ava_protective_coater', 'cat_ava_finishing', 'Protective Coating Machine'),
('tool_ava_finishing_polisher', 'cat_ava_finishing', 'Surface Finishing Polisher'),
('tool_ava_marking_machine', 'cat_ava_finishing', 'Marking & Stamping Machine'),
('tool_ava_sealing_machine', 'cat_ava_finishing', 'Avatar Sealing Machine'),
('tool_ava_synchronizer', 'cat_ava_finishing', 'Avatar Synchronizer Device'),
('tool_ava_packaging_machine', 'cat_ava_finishing', 'Avatar Packaging Machine');

-- ========================================================
-- 7. BADGES
-- ========================================================

-- 1. Game Architecture (BADGES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_badge_1', 'Crafting Badges', 'CRAFTING', 'BADGES', 'Badge Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bad_design', 'arch_badge_1', 'Design Tools'),
('cat_bad_mat_process', 'arch_badge_1', 'Material Processing Tools'),
('cat_bad_refining', 'arch_badge_1', 'Refining Tools'),
('cat_bad_machining', 'arch_badge_1', 'Machining Tools'),
('cat_bad_rune_engrave', 'arch_badge_1', 'Ancient Rune Engraving Tools'),
('cat_bad_assembly', 'arch_badge_1', 'Assembly Tools'),
('cat_bad_energy', 'arch_badge_1', 'Energy Tools'),
('cat_bad_testing', 'arch_badge_1', 'Testing Tools'),
('cat_bad_finishing', 'arch_badge_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_bad_design_table', 'cat_bad_design', 'Badge Design Table'),
('tool_bad_struct_board', 'cat_bad_design', 'Badge Structure Board'),
('tool_bad_model_projector', 'cat_bad_design', 'Badge Model Projector'),
('tool_bad_struct_calculator', 'cat_bad_design', 'Structure Calculator'),
('tool_bad_energy_router', 'cat_bad_design', 'Energy Routing Machine'),
('tool_bad_struct_optimizer', 'cat_bad_design', 'Structure Optimizer Machine'),
('tool_bad_simulator', 'cat_bad_design', 'Badge Simulator'),

-- 2. Material Processing Tools
('tool_bad_mat_table', 'cat_bad_mat_process', 'Material Processing Table'),
('tool_bad_mat_cutter', 'cat_bad_mat_process', 'Material Cutter Machine'),
('tool_bad_mat_grinder', 'cat_bad_mat_process', 'Material Grinding Machine'),
('tool_bad_mat_separator', 'cat_bad_mat_process', 'Material Separator Machine'),
('tool_bad_mat_purifier', 'cat_bad_mat_process', 'Material Purifying Machine'),
('tool_bad_mat_roaster', 'cat_bad_mat_process', 'Material Roasting Machine'),
('tool_bad_mat_cooler', 'cat_bad_mat_process', 'Material Cooling Machine'),
('tool_bad_mat_press', 'cat_bad_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_bad_refining_furnace', 'cat_bad_refining', 'Badge Refining Furnace'),
('tool_bad_precision_furnace', 'cat_bad_refining', 'Precision Thermal Furnace'),
('tool_bad_multi_temp_furnace', 'cat_bad_refining', 'Multi-Temperature Furnace'),
('tool_bad_forging_hammer', 'cat_bad_refining', 'Refining Forging Hammer'),
('tool_bad_forging_machine', 'cat_bad_refining', 'Badge Forging Machine'),
('tool_bad_refining_press', 'cat_bad_refining', 'Refining Press Machine'),
('tool_bad_quenching_machine', 'cat_bad_refining', 'Badge Quenching Machine'),
('tool_bad_mat_stabilizer', 'cat_bad_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_bad_lathe', 'cat_bad_machining', 'Badge Lathe Machine'),
('tool_bad_milling_machine', 'cat_bad_machining', 'Badge Milling Machine'),
('tool_bad_drilling_machine', 'cat_bad_machining', 'Badge Drilling Machine'),
('tool_bad_micro_cutter', 'cat_bad_machining', 'Micro Cutting Machine'),
('tool_bad_polishing_machine', 'cat_bad_machining', 'Badge Polishing Machine'),
('tool_bad_struct_aligner', 'cat_bad_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_bad_rune_table', 'cat_bad_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_bad_rune_pen', 'cat_bad_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_bad_rune_chisel', 'cat_bad_rune_engrave', 'Ancient Rune Chisel'),
('tool_bad_rune_mold_set', 'cat_bad_rune_engrave', 'Ancient Rune Mold Set'),
('tool_bad_rune_engraver', 'cat_bad_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_bad_micro_engraver', 'cat_bad_rune_engrave', 'Micro Engraving Machine'),
('tool_bad_internal_engraver', 'cat_bad_rune_engrave', 'Internal Engraving Machine'),
('tool_bad_rune_analyzer', 'cat_bad_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_bad_assembly_table', 'cat_bad_assembly', 'Badge Assembly Table'),
('tool_bad_component_positioner', 'cat_bad_assembly', 'Component Positioner'),
('tool_bad_energy_welder', 'cat_bad_assembly', 'Energy Welding Machine'),
('tool_bad_mat_linker', 'cat_bad_assembly', 'Material Bonding Machine'),
('tool_bad_core_installer', 'cat_bad_assembly', 'Core Installation Machine'),
('tool_bad_circuit_installer', 'cat_bad_assembly', 'Circuit Installation Machine'),
('tool_bad_rune_installer', 'cat_bad_assembly', 'Rune Installation Machine'),
('tool_bad_struct_fastener', 'cat_bad_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_bad_energy_tank', 'cat_bad_energy', 'Badge Energy Tank'),
('tool_bad_energy_converter', 'cat_bad_energy', 'Energy Converter Unit'),
('tool_bad_energy_controller', 'cat_bad_energy', 'Energy Controller Unit'),
('tool_bad_energy_distributor', 'cat_bad_energy', 'Energy Distribution Unit'),
('tool_bad_energy_amplifier', 'cat_bad_energy', 'Energy Amplifier Unit'),
('tool_bad_pressure_reducer', 'cat_bad_energy', 'Energy Pressure Reducer'),
('tool_bad_energy_stabilizer', 'cat_bad_energy', 'Energy Stabilizer Unit'),
('tool_bad_energy_charger', 'cat_bad_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_bad_scanner', 'cat_bad_testing', 'Badge Structure Scanner'),
('tool_bad_mat_analyzer', 'cat_bad_testing', 'Material Testing Analyzer'),
('tool_bad_durability_tester', 'cat_bad_testing', 'Durability Tester'),
('tool_bad_conduction_tester', 'cat_bad_testing', 'Energy Conduction Tester'),
('tool_bad_rune_tester', 'cat_bad_testing', 'Rune Structure Tester'),
('tool_bad_core_tester', 'cat_bad_testing', 'Core Operation Tester'),
('tool_bad_leak_detector', 'cat_bad_testing', 'Energy Leak Detector'),
('tool_bad_sync_tester', 'cat_bad_testing', 'Synchronization Tester'),
('tool_bad_combat_simulator', 'cat_bad_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_bad_protective_coater', 'cat_bad_finishing', 'Protective Coating Machine'),
('tool_bad_finishing_polisher', 'cat_bad_finishing', 'Surface Finishing Polisher'),
('tool_bad_marking_machine', 'cat_bad_finishing', 'Marking & Stamping Machine'),
('tool_bad_sealing_machine', 'cat_bad_finishing', 'Badge Sealing Machine'),
('tool_bad_synchronizer', 'cat_bad_finishing', 'Badge Synchronizer Device'),
('tool_bad_packaging_machine', 'cat_bad_finishing', 'Badge Packaging Machine');

-- ========================================================
-- 8. BEVERAGES
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_beverage_1', 'Crafting Beverages', 'CRAFTING', 'BEVERAGES', 'Beverage and Drink Production Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bev_prep', 'arch_beverage_1', 'Preparation Tools'),
('cat_bev_refine', 'arch_beverage_1', 'Refining Tools'),
('cat_bev_temp', 'arch_beverage_1', 'Thermal Control Tools'),
('cat_bev_press', 'arch_beverage_1', 'Pressure Tools'),
('cat_bev_rune', 'arch_beverage_1', 'Ancient Rune Tools'),
('cat_bev_energy', 'arch_beverage_1', 'Energy Tools'),
('cat_bev_form', 'arch_beverage_1', 'Pill Formation Tools'),
('cat_bev_inspect', 'arch_beverage_1', 'Inspection Tools'),
('cat_bev_finish', 'arch_beverage_1', 'Finishing Tools');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Preparation Tools
('tool_bev_craft_table', 'cat_bev_prep', 'Beverage Crafting Table'),
('tool_bev_herb_tray', 'cat_bev_prep', 'Ingredient Sorting Tray'),
('tool_bev_herb_scale', 'cat_bev_prep', 'Ingredient Measuring Scale'),
('tool_bev_herb_glass', 'cat_bev_prep', 'Ingredient Magnifying Glass'),
('tool_bev_herb_analyzer', 'cat_bev_prep', 'Ingredient Analyzer'),
('tool_bev_property_sorter', 'cat_bev_prep', 'Beverage Property Sorter'),

-- 2. Refining Tools
('tool_bev_grinder', 'cat_bev_refine', 'Ingredient Grinder'),
('tool_bev_cutter', 'cat_bev_refine', 'Ingredient Cutter'),
('tool_bev_dryer', 'cat_bev_refine', 'Ingredient Dryer'),
('tool_bev_extractor', 'cat_bev_refine', 'Flavor Extractor'),
('tool_bev_filter', 'cat_bev_refine', 'Beverage Filter'),
('tool_bev_concentrator', 'cat_bev_refine', 'Flavor Concentrator'),
('tool_bev_refiner', 'cat_bev_refine', 'Liquid Refiner'),
('tool_bev_separator', 'cat_bev_refine', 'Liquid Separator'),

-- 3. Thermal Control Tools
('tool_bev_furnace', 'cat_bev_temp', 'Brewing Furnace'),
('tool_bev_precision_furnace', 'cat_bev_temp', 'Precision Thermal Heater'),
('tool_bev_multizone_furnace', 'cat_bev_temp', 'Multi-Zone Thermal Heater'),
('tool_bev_temp_controller', 'cat_bev_temp', 'Thermal Controller'),
('tool_bev_temp_monitor', 'cat_bev_temp', 'Thermal Monitor'),
('tool_bev_temp_stabilizer', 'cat_bev_temp', 'Thermal Stabilizer'),

-- 4. Pressure Tools
('tool_bev_press_chamber', 'cat_bev_press', 'Pressurized Brewing Chamber'),
('tool_bev_booster', 'cat_bev_press', 'Pressure Booster'),
('tool_bev_reducer', 'cat_bev_press', 'Pressure Reducer'),
('tool_bev_press_stabilizer', 'cat_bev_press', 'Pressure Stabilizer'),
('tool_bev_press_gauge', 'cat_bev_press', 'Beverage Pressure Gauge'),

-- 5. Ancient Rune Tools
('tool_bev_rune_engraver', 'cat_bev_rune', 'Property Rune Engraving Table'),
('tool_bev_rune_pen', 'cat_bev_rune', 'Beverage Rune Pen'),
('tool_bev_rune_machine', 'cat_bev_rune', 'Automated Rune Engraver'),
('tool_bev_micro_rune_machine', 'cat_bev_rune', 'Micro-Rune Engraver'),
('tool_bev_rune_analyzer', 'cat_bev_rune', 'Rune Analyzer'),
('tool_bev_rune_synchronizer', 'cat_bev_rune', 'Rune Synchronizer'),

-- 6. Energy Tools
('tool_bev_energy_container', 'cat_bev_energy', 'Beverage Energy Container'),
('tool_bev_energy_converter', 'cat_bev_energy', 'Energy Converter'),
('tool_bev_energy_controller', 'cat_bev_energy', 'Energy Controller'),
('tool_bev_energy_distributor', 'cat_bev_energy', 'Energy Distributor'),
('tool_bev_energy_stabilizer', 'cat_bev_energy', 'Energy Stabilizer'),
('tool_bev_energy_meter', 'cat_bev_energy', 'Energy Meter'),
('tool_bev_property_activator', 'cat_bev_energy', 'Property Activator'),

-- 7. Pill Formation Tools
('tool_bev_pill_former', 'cat_bev_form', 'Beverage Formation Machine'),
('tool_bev_property_compressor', 'cat_bev_form', 'Liquid Compressor'),
('tool_bev_pill_shaper', 'cat_bev_form', 'Beverage Shaper'),
('tool_bev_core_maker', 'cat_bev_form', 'Beverage Core Injector'),
('tool_bev_homogenizer', 'cat_bev_form', 'Liquid Homogenizer'),
('tool_bev_pill_stabilizer', 'cat_bev_form', 'Beverage Structure Stabilizer'),

-- 8. Inspection Tools
('tool_bev_pill_scanner', 'cat_bev_inspect', 'Beverage Structure Scanner'),
('tool_bev_component_analyzer', 'cat_bev_inspect', 'Component Analyzer'),
('tool_bev_potency_meter', 'cat_bev_inspect', 'Potency Meter'),
('tool_bev_purity_meter', 'cat_bev_inspect', 'Purity Meter'),
('tool_bev_stability_tester', 'cat_bev_inspect', 'Stability Tester'),
('tool_bev_compatibility_tester', 'cat_bev_inspect', 'Compatibility Tester'),
('tool_bev_absorption_simulator', 'cat_bev_inspect', 'Absorption Simulator'),
('tool_bev_release_simulator', 'cat_bev_inspect', 'Release Rate Simulator'),

-- 9. Finishing Tools
('tool_bev_coater', 'cat_bev_finish', 'Beverage Coating Machine'),
('tool_bev_rune_coater', 'cat_bev_finish', 'Rune Coating Machine'),
('tool_bev_sealer', 'cat_bev_finish', 'Beverage Sealer'),
('tool_bev_marker', 'cat_bev_finish', 'Beverage Marking Machine'),
('tool_bev_packager', 'cat_bev_finish', 'Beverage Packaging Machine');

-- ========================================================
-- 9. BOOKS
-- ========================================================

-- 1. Game Architecture (BOOKS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_book_1', 'Crafting Books', 'CRAFTING', 'BOOKS', 'Book Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bok_design', 'arch_book_1', 'Design Tools'),
('cat_bok_mat_process', 'arch_book_1', 'Material Processing Tools'),
('cat_bok_refining', 'arch_book_1', 'Refining Tools'),
('cat_bok_machining', 'arch_book_1', 'Machining Tools'),
('cat_bok_rune_engrave', 'arch_book_1', 'Ancient Rune Engraving Tools'),
('cat_bok_assembly', 'arch_book_1', 'Assembly Tools'),
('cat_bok_energy', 'arch_book_1', 'Energy Tools'),
('cat_bok_testing', 'arch_book_1', 'Testing Tools'),
('cat_bok_finishing', 'arch_book_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_bok_design_table', 'cat_bok_design', 'Book Design Table'),
('tool_bok_struct_board', 'cat_bok_design', 'Book Structure Board'),
('tool_bok_model_projector', 'cat_bok_design', 'Book Model Projector'),
('tool_bok_struct_calculator', 'cat_bok_design', 'Structure Calculator'),
('tool_bok_energy_router', 'cat_bok_design', 'Energy Routing Machine'),
('tool_bok_struct_optimizer', 'cat_bok_design', 'Structure Optimizer Machine'),
('tool_bok_simulator', 'cat_bok_design', 'Book Simulator'),

-- 2. Material Processing Tools
('tool_bok_mat_table', 'cat_bok_mat_process', 'Material Processing Table'),
('tool_bok_mat_cutter', 'cat_bok_mat_process', 'Material Cutter Machine'),
('tool_bok_mat_grinder', 'cat_bok_mat_process', 'Material Grinding Machine'),
('tool_bok_mat_separator', 'cat_bok_mat_process', 'Material Separator Machine'),
('tool_bok_mat_purifier', 'cat_bok_mat_process', 'Material Purifying Machine'),
('tool_bok_mat_roaster', 'cat_bok_mat_process', 'Material Roasting Machine'),
('tool_bok_mat_cooler', 'cat_bok_mat_process', 'Material Cooling Machine'),
('tool_bok_mat_press', 'cat_bok_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_bok_refining_furnace', 'cat_bok_refining', 'Book Refining Furnace'),
('tool_bok_precision_furnace', 'cat_bok_refining', 'Precision Thermal Furnace'),
('tool_bok_multi_temp_furnace', 'cat_bok_refining', 'Multi-Temperature Furnace'),
('tool_bok_forging_hammer', 'cat_bok_refining', 'Refining Forging Hammer'),
('tool_bok_forging_machine', 'cat_bok_refining', 'Book Forging Machine'),
('tool_bok_refining_press', 'cat_bok_refining', 'Refining Press Machine'),
('tool_bok_quenching_machine', 'cat_bok_refining', 'Book Quenching Machine'),
('tool_bok_mat_stabilizer', 'cat_bok_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_bok_lathe', 'cat_bok_machining', 'Book Lathe Machine'),
('tool_bok_milling_machine', 'cat_bok_machining', 'Book Milling Machine'),
('tool_bok_drilling_machine', 'cat_bok_machining', 'Book Drilling Machine'),
('tool_bok_micro_cutter', 'cat_bok_machining', 'Micro Cutting Machine'),
('tool_bok_polishing_machine', 'cat_bok_machining', 'Book Polishing Machine'),
('tool_bok_struct_aligner', 'cat_bok_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_bok_rune_table', 'cat_bok_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_bok_rune_pen', 'cat_bok_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_bok_rune_chisel', 'cat_bok_rune_engrave', 'Ancient Rune Chisel'),
('tool_bok_rune_mold_set', 'cat_bok_rune_engrave', 'Ancient Rune Mold Set'),
('tool_bok_rune_engraver', 'cat_bok_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_bok_micro_engraver', 'cat_bok_rune_engrave', 'Micro Engraving Machine'),
('tool_bok_internal_engraver', 'cat_bok_rune_engrave', 'Internal Engraving Machine'),
('tool_bok_rune_analyzer', 'cat_bok_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_bok_assembly_table', 'cat_bok_assembly', 'Book Assembly Table'),
('tool_bok_component_positioner', 'cat_bok_assembly', 'Component Positioner'),
('tool_bok_energy_welder', 'cat_bok_assembly', 'Energy Welding Machine'),
('tool_bok_mat_linker', 'cat_bok_assembly', 'Material Bonding Machine'),
('tool_bok_core_installer', 'cat_bok_assembly', 'Core Installation Machine'),
('tool_bok_circuit_installer', 'cat_bok_assembly', 'Circuit Installation Machine'),
('tool_bok_rune_installer', 'cat_bok_assembly', 'Rune Installation Machine'),
('tool_bok_struct_fastener', 'cat_bok_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_bok_energy_tank', 'cat_bok_energy', 'Book Energy Tank'),
('tool_bok_energy_converter', 'cat_bok_energy', 'Energy Converter Unit'),
('tool_bok_energy_controller', 'cat_bok_energy', 'Energy Controller Unit'),
('tool_bok_energy_distributor', 'cat_bok_energy', 'Energy Distribution Unit'),
('tool_bok_energy_amplifier', 'cat_bok_energy', 'Energy Amplifier Unit'),
('tool_bok_pressure_reducer', 'cat_bok_energy', 'Energy Pressure Reducer'),
('tool_bok_energy_stabilizer', 'cat_bok_energy', 'Energy Stabilizer Unit'),
('tool_bok_energy_charger', 'cat_bok_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_bok_scanner', 'cat_bok_testing', 'Book Structure Scanner'),
('tool_bok_mat_analyzer', 'cat_bok_testing', 'Material Testing Analyzer'),
('tool_bok_durability_tester', 'cat_bok_testing', 'Durability Tester'),
('tool_bok_conduction_tester', 'cat_bok_testing', 'Energy Conduction Tester'),
('tool_bok_rune_tester', 'cat_bok_testing', 'Rune Structure Tester'),
('tool_bok_core_tester', 'cat_bok_testing', 'Core Operation Tester'),
('tool_bok_leak_detector', 'cat_bok_testing', 'Energy Leak Detector'),
('tool_bok_sync_tester', 'cat_bok_testing', 'Synchronization Tester'),
('tool_bok_combat_simulator', 'cat_bok_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_bok_protective_coater', 'cat_bok_finishing', 'Protective Coating Machine'),
('tool_bok_finishing_polisher', 'cat_bok_finishing', 'Surface Finishing Polisher'),
('tool_bok_marking_machine', 'cat_bok_finishing', 'Marking & Stamping Machine'),
('tool_bok_sealing_machine', 'cat_bok_finishing', 'Book Sealing Machine'),
('tool_bok_synchronizer', 'cat_bok_finishing', 'Book Synchronizer Device'),
('tool_bok_packaging_machine', 'cat_bok_finishing', 'Book Packaging Machine');

-- ========================================================
-- 10. BORDERS
-- ========================================================

-- 1. Game Architecture (BORDERS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_border_1', 'Crafting Borders', 'CRAFTING', 'BORDERS', 'Border Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bor_design', 'arch_border_1', 'Design Tools'),
('cat_bor_mat_process', 'arch_border_1', 'Material Processing Tools'),
('cat_bor_refining', 'arch_border_1', 'Refining Tools'),
('cat_bor_machining', 'arch_border_1', 'Machining Tools'),
('cat_bor_rune_engrave', 'arch_border_1', 'Ancient Rune Engraving Tools'),
('cat_bor_assembly', 'arch_border_1', 'Assembly Tools'),
('cat_bor_energy', 'arch_border_1', 'Energy Tools'),
('cat_bor_testing', 'arch_border_1', 'Testing Tools'),
('cat_bor_finishing', 'arch_border_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_bor_design_table', 'cat_bor_design', 'Border Design Table'),
('tool_bor_struct_board', 'cat_bor_design', 'Border Structure Board'),
('tool_bor_model_projector', 'cat_bor_design', 'Border Model Projector'),
('tool_bor_struct_calculator', 'cat_bor_design', 'Structure Calculator'),
('tool_bor_energy_router', 'cat_bor_design', 'Energy Routing Machine'),
('tool_bor_struct_optimizer', 'cat_bor_design', 'Structure Optimizer Machine'),
('tool_bor_simulator', 'cat_bor_design', 'Border Simulator'),

-- 2. Material Processing Tools
('tool_bor_mat_table', 'cat_bor_mat_process', 'Material Processing Table'),
('tool_bor_mat_cutter', 'cat_bor_mat_process', 'Material Cutter Machine'),
('tool_bor_mat_grinder', 'cat_bor_mat_process', 'Material Grinding Machine'),
('tool_bor_mat_separator', 'cat_bor_mat_process', 'Material Separator Machine'),
('tool_bor_mat_purifier', 'cat_bor_mat_process', 'Material Purifying Machine'),
('tool_bor_mat_roaster', 'cat_bor_mat_process', 'Material Roasting Machine'),
('tool_bor_mat_cooler', 'cat_bor_mat_process', 'Material Cooling Machine'),
('tool_bor_mat_press', 'cat_bor_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_bor_refining_furnace', 'cat_bor_refining', 'Border Refining Furnace'),
('tool_bor_precision_furnace', 'cat_bor_refining', 'Precision Thermal Furnace'),
('tool_bor_multi_temp_furnace', 'cat_bor_refining', 'Multi-Temperature Furnace'),
('tool_bor_forging_hammer', 'cat_bor_refining', 'Refining Forging Hammer'),
('tool_bor_forging_machine', 'cat_bor_refining', 'Border Forging Machine'),
('tool_bor_refining_press', 'cat_bor_refining', 'Refining Press Machine'),
('tool_bor_quenching_machine', 'cat_bor_refining', 'Border Quenching Machine'),
('tool_bor_mat_stabilizer', 'cat_bor_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_bor_lathe', 'cat_bor_machining', 'Border Lathe Machine'),
('tool_bor_milling_machine', 'cat_bor_machining', 'Border Milling Machine'),
('tool_bor_drilling_machine', 'cat_bor_machining', 'Border Drilling Machine'),
('tool_bor_micro_cutter', 'cat_bor_machining', 'Micro Cutting Machine'),
('tool_bor_polishing_machine', 'cat_bor_machining', 'Border Polishing Machine'),
('tool_bor_struct_aligner', 'cat_bor_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_bor_rune_table', 'cat_bor_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_bor_rune_pen', 'cat_bor_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_bor_rune_chisel', 'cat_bor_rune_engrave', 'Ancient Rune Chisel'),
('tool_bor_rune_mold_set', 'cat_bor_rune_engrave', 'Ancient Rune Mold Set'),
('tool_bor_rune_engraver', 'cat_bor_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_bor_micro_engraver', 'cat_bor_rune_engrave', 'Micro Engraving Machine'),
('tool_bor_internal_engraver', 'cat_bor_rune_engrave', 'Internal Engraving Machine'),
('tool_bor_rune_analyzer', 'cat_bor_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_bor_assembly_table', 'cat_bor_assembly', 'Border Assembly Table'),
('tool_bor_component_positioner', 'cat_bor_assembly', 'Component Positioner'),
('tool_bor_energy_welder', 'cat_bor_assembly', 'Energy Welding Machine'),
('tool_bor_mat_linker', 'cat_bor_assembly', 'Material Bonding Machine'),
('tool_bor_core_installer', 'cat_bor_assembly', 'Core Installation Machine'),
('tool_bor_circuit_installer', 'cat_bor_assembly', 'Circuit Installation Machine'),
('tool_bor_rune_installer', 'cat_bor_assembly', 'Rune Installation Machine'),
('tool_bor_struct_fastener', 'cat_bor_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_bor_energy_tank', 'cat_bor_energy', 'Border Energy Tank'),
('tool_bor_energy_converter', 'cat_bor_energy', 'Energy Converter Unit'),
('tool_bor_energy_controller', 'cat_bor_energy', 'Energy Controller Unit'),
('tool_bor_energy_distributor', 'cat_bor_energy', 'Energy Distribution Unit'),
('tool_bor_energy_amplifier', 'cat_bor_energy', 'Energy Amplifier Unit'),
('tool_bor_pressure_reducer', 'cat_bor_energy', 'Energy Pressure Reducer'),
('tool_bor_energy_stabilizer', 'cat_bor_energy', 'Energy Stabilizer Unit'),
('tool_bor_energy_charger', 'cat_bor_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_bor_scanner', 'cat_bor_testing', 'Border Structure Scanner'),
('tool_bor_mat_analyzer', 'cat_bor_testing', 'Material Testing Analyzer'),
('tool_bor_durability_tester', 'cat_bor_testing', 'Durability Tester'),
('tool_bor_conduction_tester', 'cat_bor_testing', 'Energy Conduction Tester'),
('tool_bor_rune_tester', 'cat_bor_testing', 'Rune Structure Tester'),
('tool_bor_core_tester', 'cat_bor_testing', 'Core Operation Tester'),
('tool_bor_leak_detector', 'cat_bor_testing', 'Energy Leak Detector'),
('tool_bor_sync_tester', 'cat_bor_testing', 'Synchronization Tester'),
('tool_bor_combat_simulator', 'cat_bor_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_bor_protective_coater', 'cat_bor_finishing', 'Protective Coating Machine'),
('tool_bor_finishing_polisher', 'cat_bor_finishing', 'Surface Finishing Polisher'),
('tool_bor_marking_machine', 'cat_bor_finishing', 'Marking & Stamping Machine'),
('tool_bor_sealing_machine', 'cat_bor_finishing', 'Border Sealing Machine'),
('tool_bor_synchronizer', 'cat_bor_finishing', 'Border Synchronizer Device'),
('tool_bor_packaging_machine', 'cat_bor_finishing', 'Border Packaging Machine');

-- ========================================================
-- 11. BUILDINGS
-- ========================================================

-- 1. Game Architecture (BUILDINGS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_building_1', 'Crafting Buildings', 'CRAFTING', 'BUILDINGS', 'Building Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bui_design', 'arch_building_1', 'Design Tools'),
('cat_bui_mat_process', 'arch_building_1', 'Material Processing Tools'),
('cat_bui_refining', 'arch_building_1', 'Refining Tools'),
('cat_bui_machining', 'arch_building_1', 'Machining Tools'),
('cat_bui_rune_engrave', 'arch_building_1', 'Ancient Rune Engraving Tools'),
('cat_bui_assembly', 'arch_building_1', 'Assembly Tools'),
('cat_bui_energy', 'arch_building_1', 'Energy Tools'),
('cat_bui_testing', 'arch_building_1', 'Testing Tools'),
('cat_bui_finishing', 'arch_building_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_bui_design_table', 'cat_bui_design', 'Building Design Table'),
('tool_bui_struct_board', 'cat_bui_design', 'Building Structure Board'),
('tool_bui_model_projector', 'cat_bui_design', 'Building Model Projector'),
('tool_bui_struct_calculator', 'cat_bui_design', 'Structure Calculator'),
('tool_bui_energy_router', 'cat_bui_design', 'Energy Routing Machine'),
('tool_bui_struct_optimizer', 'cat_bui_design', 'Structure Optimizer Machine'),
('tool_bui_simulator', 'cat_bui_design', 'Building Simulator'),

-- 2. Material Processing Tools
('tool_bui_mat_table', 'cat_bui_mat_process', 'Material Processing Table'),
('tool_bui_mat_cutter', 'cat_bui_mat_process', 'Material Cutter Machine'),
('tool_bui_mat_grinder', 'cat_bui_mat_process', 'Material Grinding Machine'),
('tool_bui_mat_separator', 'cat_bui_mat_process', 'Material Separator Machine'),
('tool_bui_mat_purifier', 'cat_bui_mat_process', 'Material Purifying Machine'),
('tool_bui_mat_roaster', 'cat_bui_mat_process', 'Material Roasting Machine'),
('tool_bui_mat_cooler', 'cat_bui_mat_process', 'Material Cooling Machine'),
('tool_bui_mat_press', 'cat_bui_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_bui_refining_furnace', 'cat_bui_refining', 'Building Refining Furnace'),
('tool_bui_precision_furnace', 'cat_bui_refining', 'Precision Thermal Furnace'),
('tool_bui_multi_temp_furnace', 'cat_bui_refining', 'Multi-Temperature Furnace'),
('tool_bui_forging_hammer', 'cat_bui_refining', 'Refining Forging Hammer'),
('tool_bui_forging_machine', 'cat_bui_refining', 'Building Forging Machine'),
('tool_bui_refining_press', 'cat_bui_refining', 'Refining Press Machine'),
('tool_bui_quenching_machine', 'cat_bui_refining', 'Building Quenching Machine'),
('tool_bui_mat_stabilizer', 'cat_bui_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_bui_lathe', 'cat_bui_machining', 'Building Lathe Machine'),
('tool_bui_milling_machine', 'cat_bui_machining', 'Building Milling Machine'),
('tool_bui_drilling_machine', 'cat_bui_machining', 'Building Drilling Machine'),
('tool_bui_micro_cutter', 'cat_bui_machining', 'Micro Cutting Machine'),
('tool_bui_polishing_machine', 'cat_bui_machining', 'Building Polishing Machine'),
('tool_bui_struct_aligner', 'cat_bui_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_bui_rune_table', 'cat_bui_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_bui_rune_pen', 'cat_bui_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_bui_rune_chisel', 'cat_bui_rune_engrave', 'Ancient Rune Chisel'),
('tool_bui_rune_mold_set', 'cat_bui_rune_engrave', 'Ancient Rune Mold Set'),
('tool_bui_rune_engraver', 'cat_bui_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_bui_micro_engraver', 'cat_bui_rune_engrave', 'Micro Engraving Machine'),
('tool_bui_internal_engraver', 'cat_bui_rune_engrave', 'Internal Engraving Machine'),
('tool_bui_rune_analyzer', 'cat_bui_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_bui_assembly_table', 'cat_bui_assembly', 'Building Assembly Table'),
('tool_bui_component_positioner', 'cat_bui_assembly', 'Component Positioner'),
('tool_bui_energy_welder', 'cat_bui_assembly', 'Energy Welding Machine'),
('tool_bui_mat_linker', 'cat_bui_assembly', 'Material Bonding Machine'),
('tool_bui_core_installer', 'cat_bui_assembly', 'Core Installation Machine'),
('tool_bui_circuit_installer', 'cat_bui_assembly', 'Circuit Installation Machine'),
('tool_bui_rune_installer', 'cat_bui_assembly', 'Rune Installation Machine'),
('tool_bui_struct_fastener', 'cat_bui_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_bui_energy_tank', 'cat_bui_energy', 'Building Energy Tank'),
('tool_bui_energy_converter', 'cat_bui_energy', 'Energy Converter Unit'),
('tool_bui_energy_controller', 'cat_bui_energy', 'Energy Controller Unit'),
('tool_bui_energy_distributor', 'cat_bui_energy', 'Energy Distribution Unit'),
('tool_bui_energy_amplifier', 'cat_bui_energy', 'Energy Amplifier Unit'),
('tool_bui_pressure_reducer', 'cat_bui_energy', 'Energy Pressure Reducer'),
('tool_bui_energy_stabilizer', 'cat_bui_energy', 'Energy Stabilizer Unit'),
('tool_bui_energy_charger', 'cat_bui_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_bui_scanner', 'cat_bui_testing', 'Building Structure Scanner'),
('tool_bui_mat_analyzer', 'cat_bui_testing', 'Material Testing Analyzer'),
('tool_bui_durability_tester', 'cat_bui_testing', 'Durability Tester'),
('tool_bui_conduction_tester', 'cat_bui_testing', 'Energy Conduction Tester'),
('tool_bui_rune_tester', 'cat_bui_testing', 'Rune Structure Tester'),
('tool_bui_core_tester', 'cat_bui_testing', 'Core Operation Tester'),
('tool_bui_leak_detector', 'cat_bui_testing', 'Energy Leak Detector'),
('tool_bui_sync_tester', 'cat_bui_testing', 'Synchronization Tester'),
('tool_bui_combat_simulator', 'cat_bui_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_bui_protective_coater', 'cat_bui_finishing', 'Protective Coating Machine'),
('tool_bui_finishing_polisher', 'cat_bui_finishing', 'Surface Finishing Polisher'),
('tool_bui_marking_machine', 'cat_bui_finishing', 'Marking & Stamping Machine'),
('tool_bui_sealing_machine', 'cat_bui_finishing', 'Building Sealing Machine'),
('tool_bui_synchronizer', 'cat_bui_finishing', 'Building Synchronizer Device'),
('tool_bui_packaging_machine', 'cat_bui_finishing', 'Building Packaging Machine');

-- ========================================================
-- 12. CARD ADMIRALS
-- ========================================================

-- 1. Game Architecture (CARD_ADMIRALS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_admiral_1', 'Crafting Card Admirals', 'CRAFTING', 'CARD_ADMIRALS', 'Card Admiral Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cad_design', 'arch_card_admiral_1', 'Design Tools'),
('cat_cad_mat_process', 'arch_card_admiral_1', 'Material Processing Tools'),
('cat_cad_refining', 'arch_card_admiral_1', 'Refining Tools'),
('cat_cad_machining', 'arch_card_admiral_1', 'Machining Tools'),
('cat_cad_rune_engrave', 'arch_card_admiral_1', 'Ancient Rune Engraving Tools'),
('cat_cad_assembly', 'arch_card_admiral_1', 'Assembly Tools'),
('cat_cad_energy', 'arch_card_admiral_1', 'Energy Tools'),
('cat_cad_testing', 'arch_card_admiral_1', 'Testing Tools'),
('cat_cad_finishing', 'arch_card_admiral_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cad_design_table', 'cat_cad_design', 'Card Admiral Design Table'),
('tool_cad_struct_board', 'cat_cad_design', 'Card Admiral Structure Board'),
('tool_cad_model_projector', 'cat_cad_design', 'Card Admiral Model Projector'),
('tool_cad_struct_calculator', 'cat_cad_design', 'Structure Calculator'),
('tool_cad_energy_router', 'cat_cad_design', 'Energy Routing Machine'),
('tool_cad_struct_optimizer', 'cat_cad_design', 'Structure Optimizer Machine'),
('tool_cad_simulator', 'cat_cad_design', 'Card Admiral Simulator'),

-- 2. Material Processing Tools
('tool_cad_mat_table', 'cat_cad_mat_process', 'Material Processing Table'),
('tool_cad_mat_cutter', 'cat_cad_mat_process', 'Material Cutter Machine'),
('tool_cad_mat_grinder', 'cat_cad_mat_process', 'Material Grinding Machine'),
('tool_cad_mat_separator', 'cat_cad_mat_process', 'Material Separator Machine'),
('tool_cad_mat_purifier', 'cat_cad_mat_process', 'Material Purifying Machine'),
('tool_cad_mat_roaster', 'cat_cad_mat_process', 'Material Roasting Machine'),
('tool_cad_mat_cooler', 'cat_cad_mat_process', 'Material Cooling Machine'),
('tool_cad_mat_press', 'cat_cad_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cad_refining_furnace', 'cat_cad_refining', 'Card Admiral Refining Furnace'),
('tool_cad_precision_furnace', 'cat_cad_refining', 'Precision Thermal Furnace'),
('tool_cad_multi_temp_furnace', 'cat_cad_refining', 'Multi-Temperature Furnace'),
('tool_cad_forging_hammer', 'cat_cad_refining', 'Refining Forging Hammer'),
('tool_cad_forging_machine', 'cat_cad_refining', 'Card Admiral Forging Machine'),
('tool_cad_refining_press', 'cat_cad_refining', 'Refining Press Machine'),
('tool_cad_quenching_machine', 'cat_cad_refining', 'Card Admiral Quenching Machine'),
('tool_cad_mat_stabilizer', 'cat_cad_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cad_lathe', 'cat_cad_machining', 'Card Admiral Lathe Machine'),
('tool_cad_milling_machine', 'cat_cad_machining', 'Card Admiral Milling Machine'),
('tool_cad_drilling_machine', 'cat_cad_machining', 'Card Admiral Drilling Machine'),
('tool_cad_micro_cutter', 'cat_cad_machining', 'Micro Cutting Machine'),
('tool_cad_polishing_machine', 'cat_cad_machining', 'Card Admiral Polishing Machine'),
('tool_cad_struct_aligner', 'cat_cad_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cad_rune_table', 'cat_cad_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cad_rune_pen', 'cat_cad_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cad_rune_chisel', 'cat_cad_rune_engrave', 'Ancient Rune Chisel'),
('tool_cad_rune_mold_set', 'cat_cad_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cad_rune_engraver', 'cat_cad_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cad_micro_engraver', 'cat_cad_rune_engrave', 'Micro Engraving Machine'),
('tool_cad_internal_engraver', 'cat_cad_rune_engrave', 'Internal Engraving Machine'),
('tool_cad_rune_analyzer', 'cat_cad_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cad_assembly_table', 'cat_cad_assembly', 'Card Admiral Assembly Table'),
('tool_cad_component_positioner', 'cat_cad_assembly', 'Component Positioner'),
('tool_cad_energy_welder', 'cat_cad_assembly', 'Energy Welding Machine'),
('tool_cad_mat_linker', 'cat_cad_assembly', 'Material Bonding Machine'),
('tool_cad_core_installer', 'cat_cad_assembly', 'Core Installation Machine'),
('tool_cad_circuit_installer', 'cat_cad_assembly', 'Circuit Installation Machine'),
('tool_cad_rune_installer', 'cat_cad_assembly', 'Rune Installation Machine'),
('tool_cad_struct_fastener', 'cat_cad_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cad_energy_tank', 'cat_cad_energy', 'Card Admiral Energy Tank'),
('tool_cad_energy_converter', 'cat_cad_energy', 'Energy Converter Unit'),
('tool_cad_energy_controller', 'cat_cad_energy', 'Energy Controller Unit'),
('tool_cad_energy_distributor', 'cat_cad_energy', 'Energy Distribution Unit'),
('tool_cad_energy_amplifier', 'cat_cad_energy', 'Energy Amplifier Unit'),
('tool_cad_pressure_reducer', 'cat_cad_energy', 'Energy Pressure Reducer'),
('tool_cad_energy_stabilizer', 'cat_cad_energy', 'Energy Stabilizer Unit'),
('tool_cad_energy_charger', 'cat_cad_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cad_scanner', 'cat_cad_testing', 'Card Admiral Structure Scanner'),
('tool_cad_mat_analyzer', 'cat_cad_testing', 'Material Testing Analyzer'),
('tool_cad_durability_tester', 'cat_cad_testing', 'Durability Tester'),
('tool_cad_conduction_tester', 'cat_cad_testing', 'Energy Conduction Tester'),
('tool_cad_rune_tester', 'cat_cad_testing', 'Rune Structure Tester'),
('tool_cad_core_tester', 'cat_cad_testing', 'Core Operation Tester'),
('tool_cad_leak_detector', 'cat_cad_testing', 'Energy Leak Detector'),
('tool_cad_sync_tester', 'cat_cad_testing', 'Synchronization Tester'),
('tool_cad_combat_simulator', 'cat_cad_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cad_protective_coater', 'cat_cad_finishing', 'Protective Coating Machine'),
('tool_cad_finishing_polisher', 'cat_cad_finishing', 'Surface Finishing Polisher'),
('tool_cad_marking_machine', 'cat_cad_finishing', 'Marking & Stamping Machine'),
('tool_cad_sealing_machine', 'cat_cad_finishing', 'Card Admiral Sealing Machine'),
('tool_cad_synchronizer', 'cat_cad_finishing', 'Card Admiral Synchronizer Device'),
('tool_cad_packaging_machine', 'cat_cad_finishing', 'Card Admiral Packaging Machine');

-- ========================================================
-- 13. CARD CAPTAINS
-- ========================================================

-- 1. Game Architecture (CARD_CAPTAINS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_captain_1', 'Crafting card Captains', 'CRAFTING', 'CARD_CAPTAINS', 'Card Captain Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cca_design', 'arch_card_captain_1', 'Design Tools'),
('cat_cca_mat_process', 'arch_card_captain_1', 'Material Processing Tools'),
('cat_cca_refining', 'arch_card_captain_1', 'Refining Tools'),
('cat_cca_machining', 'arch_card_captain_1', 'Machining Tools'),
('cat_cca_rune_engrave', 'arch_card_captain_1', 'Ancient Rune Engraving Tools'),
('cat_cca_assembly', 'arch_card_captain_1', 'Assembly Tools'),
('cat_cca_energy', 'arch_card_captain_1', 'Energy Tools'),
('cat_cca_testing', 'arch_card_captain_1', 'Testing Tools'),
('cat_cca_finishing', 'arch_card_captain_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cca_design_table', 'cat_cca_design', 'Card Captain Design Table'),
('tool_cca_struct_board', 'cat_cca_design', 'Card Captain Structure Board'),
('tool_cca_model_projector', 'cat_cca_design', 'Card Captain Model Projector'),
('tool_cca_struct_calculator', 'cat_cca_design', 'Structure Calculator'),
('tool_cca_energy_router', 'cat_cca_design', 'Energy Routing Machine'),
('tool_cca_struct_optimizer', 'cat_cca_design', 'Structure Optimizer Machine'),
('tool_cca_simulator', 'cat_cca_design', 'Card Captain Simulator'),

-- 2. Material Processing Tools
('tool_cca_mat_table', 'cat_cca_mat_process', 'Material Processing Table'),
('tool_cca_mat_cutter', 'cat_cca_mat_process', 'Material Cutter Machine'),
('tool_cca_mat_grinder', 'cat_cca_mat_process', 'Material Grinding Machine'),
('tool_cca_mat_separator', 'cat_cca_mat_process', 'Material Separator Machine'),
('tool_cca_mat_purifier', 'cat_cca_mat_process', 'Material Purifying Machine'),
('tool_cca_mat_roaster', 'cat_cca_mat_process', 'Material Roasting Machine'),
('tool_cca_mat_cooler', 'cat_cca_mat_process', 'Material Cooling Machine'),
('tool_cca_mat_press', 'cat_cca_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cca_refining_furnace', 'cat_cca_refining', 'Card Captain Refining Furnace'),
('tool_cca_precision_furnace', 'cat_cca_refining', 'Precision Thermal Furnace'),
('tool_cca_multi_temp_furnace', 'cat_cca_refining', 'Multi-Temperature Furnace'),
('tool_cca_forging_hammer', 'cat_cca_refining', 'Refining Forging Hammer'),
('tool_cca_forging_machine', 'cat_cca_refining', 'Card Captain Forging Machine'),
('tool_cca_refining_press', 'cat_cca_refining', 'Refining Press Machine'),
('tool_cca_quenching_machine', 'cat_cca_refining', 'Card Captain Quenching Machine'),
('tool_cca_mat_stabilizer', 'cat_cca_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cca_lathe', 'cat_cca_machining', 'Card Captain Lathe Machine'),
('tool_cca_milling_machine', 'cat_cca_machining', 'Card Captain Milling Machine'),
('tool_cca_drilling_machine', 'cat_cca_machining', 'Card Captain Drilling Machine'),
('tool_cca_micro_cutter', 'cat_cca_machining', 'Micro Cutting Machine'),
('tool_cca_polishing_machine', 'cat_cca_machining', 'Card Captain Polishing Machine'),
('tool_cca_struct_aligner', 'cat_cca_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cca_rune_table', 'cat_cca_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cca_rune_pen', 'cat_cca_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cca_rune_chisel', 'cat_cca_rune_engrave', 'Ancient Rune Chisel'),
('tool_cca_rune_mold_set', 'cat_cca_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cca_rune_engraver', 'cat_cca_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cca_micro_engraver', 'cat_cca_rune_engrave', 'Micro Engraving Machine'),
('tool_cca_internal_engraver', 'cat_cca_rune_engrave', 'Internal Engraving Machine'),
('tool_cca_rune_analyzer', 'cat_cca_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cca_assembly_table', 'cat_cca_assembly', 'Card Captain Assembly Table'),
('tool_cca_component_positioner', 'cat_cca_assembly', 'Component Positioner'),
('tool_cca_energy_welder', 'cat_cca_assembly', 'Energy Welding Machine'),
('tool_cca_mat_linker', 'cat_cca_assembly', 'Material Bonding Machine'),
('tool_cca_core_installer', 'cat_cca_assembly', 'Core Installation Machine'),
('tool_cca_circuit_installer', 'cat_cca_assembly', 'Circuit Installation Machine'),
('tool_cca_rune_installer', 'cat_cca_assembly', 'Rune Installation Machine'),
('tool_cca_struct_fastener', 'cat_cca_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cca_energy_tank', 'cat_cca_energy', 'Card Captain Energy Tank'),
('tool_cca_energy_converter', 'cat_cca_energy', 'Energy Converter Unit'),
('tool_cca_energy_controller', 'cat_cca_energy', 'Energy Controller Unit'),
('tool_cca_energy_distributor', 'cat_cca_energy', 'Energy Distribution Unit'),
('tool_cca_energy_amplifier', 'cat_cca_energy', 'Energy Amplifier Unit'),
('tool_cca_pressure_reducer', 'cat_cca_energy', 'Energy Pressure Reducer'),
('tool_cca_energy_stabilizer', 'cat_cca_energy', 'Energy Stabilizer Unit'),
('tool_cca_energy_charger', 'cat_cca_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cca_scanner', 'cat_cca_testing', 'Card Captain Structure Scanner'),
('tool_cca_mat_analyzer', 'cat_cca_testing', 'Material Testing Analyzer'),
('tool_cca_durability_tester', 'cat_cca_testing', 'Durability Tester'),
('tool_cca_conduction_tester', 'cat_cca_testing', 'Energy Conduction Tester'),
('tool_cca_rune_tester', 'cat_cca_testing', 'Rune Structure Tester'),
('tool_cca_core_tester', 'cat_cca_testing', 'Core Operation Tester'),
('tool_cca_leak_detector', 'cat_cca_testing', 'Energy Leak Detector'),
('tool_cca_sync_tester', 'cat_cca_testing', 'Synchronization Tester'),
('tool_cca_combat_simulator', 'cat_cca_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cca_protective_coater', 'cat_cca_finishing', 'Protective Coating Machine'),
('tool_cca_finishing_polisher', 'cat_cca_finishing', 'Surface Finishing Polisher'),
('tool_cca_marking_machine', 'cat_cca_finishing', 'Marking & Stamping Machine'),
('tool_cca_sealing_machine', 'cat_cca_finishing', 'Card Captain Sealing Machine'),
('tool_cca_synchronizer', 'cat_cca_finishing', 'Card Captain Synchronizer Device'),
('tool_cca_packaging_machine', 'cat_cca_finishing', 'Card Captain Packaging Machine');

-- ========================================================
-- 14. CARD COLONELS
-- ========================================================

-- 1. Game Architecture (CARD_COLONELS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_colonel_1', 'Crafting Card Colonels', 'CRAFTING', 'CARD_COLONELS', 'Card Colonel Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cco_design', 'arch_card_colonel_1', 'Design Tools'),
('cat_cco_mat_process', 'arch_card_colonel_1', 'Material Processing Tools'),
('cat_cco_refining', 'arch_card_colonel_1', 'Refining Tools'),
('cat_cco_machining', 'arch_card_colonel_1', 'Machining Tools'),
('cat_cco_rune_engrave', 'arch_card_colonel_1', 'Ancient Rune Engraving Tools'),
('cat_cco_assembly', 'arch_card_colonel_1', 'Assembly Tools'),
('cat_cco_energy', 'arch_card_colonel_1', 'Energy Tools'),
('cat_cco_testing', 'arch_card_colonel_1', 'Testing Tools'),
('cat_cco_finishing', 'arch_card_colonel_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cco_design_table', 'cat_cco_design', 'Card Colonel Design Table'),
('tool_cco_struct_board', 'cat_cco_design', 'Card Colonel Structure Board'),
('tool_cco_model_projector', 'cat_cco_design', 'Card Colonel Model Projector'),
('tool_cco_struct_calculator', 'cat_cco_design', 'Structure Calculator'),
('tool_cco_energy_router', 'cat_cco_design', 'Energy Routing Machine'),
('tool_cco_struct_optimizer', 'cat_cco_design', 'Structure Optimizer Machine'),
('tool_cco_simulator', 'cat_cco_design', 'Card Colonel Simulator'),

-- 2. Material Processing Tools
('tool_cco_mat_table', 'cat_cco_mat_process', 'Material Processing Table'),
('tool_cco_mat_cutter', 'cat_cco_mat_process', 'Material Cutter Machine'),
('tool_cco_mat_grinder', 'cat_cco_mat_process', 'Material Grinding Machine'),
('tool_cco_mat_separator', 'cat_cco_mat_process', 'Material Separator Machine'),
('tool_cco_mat_purifier', 'cat_cco_mat_process', 'Material Purifying Machine'),
('tool_cco_mat_roaster', 'cat_cco_mat_process', 'Material Roasting Machine'),
('tool_cco_mat_cooler', 'cat_cco_mat_process', 'Material Cooling Machine'),
('tool_cco_mat_press', 'cat_cco_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cco_refining_furnace', 'cat_cco_refining', 'Card Colonel Refining Furnace'),
('tool_cco_precision_furnace', 'cat_cco_refining', 'Precision Thermal Furnace'),
('tool_cco_multi_temp_furnace', 'cat_cco_refining', 'Multi-Temperature Furnace'),
('tool_cco_forging_hammer', 'cat_cco_refining', 'Refining Forging Hammer'),
('tool_cco_forging_machine', 'cat_cco_refining', 'Card Colonel Forging Machine'),
('tool_cco_refining_press', 'cat_cco_refining', 'Refining Press Machine'),
('tool_cco_quenching_machine', 'cat_cco_refining', 'Card Colonel Quenching Machine'),
('tool_cco_mat_stabilizer', 'cat_cco_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cco_lathe', 'cat_cco_machining', 'Card Colonel Lathe Machine'),
('tool_cco_milling_machine', 'cat_cco_machining', 'Card Colonel Milling Machine'),
('tool_cco_drilling_machine', 'cat_cco_machining', 'Card Colonel Drilling Machine'),
('tool_cco_micro_cutter', 'cat_cco_machining', 'Micro Cutting Machine'),
('tool_cco_polishing_machine', 'cat_cco_machining', 'Card Colonel Polishing Machine'),
('tool_cco_struct_aligner', 'cat_cco_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cco_rune_table', 'cat_cco_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cco_rune_pen', 'cat_cco_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cco_rune_chisel', 'cat_cco_rune_engrave', 'Ancient Rune Chisel'),
('tool_cco_rune_mold_set', 'cat_cco_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cco_rune_engraver', 'cat_cco_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cco_micro_engraver', 'cat_cco_rune_engrave', 'Micro Engraving Machine'),
('tool_cco_internal_engraver', 'cat_cco_rune_engrave', 'Internal Engraving Machine'),
('tool_cco_rune_analyzer', 'cat_cco_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cco_assembly_table', 'cat_cco_assembly', 'Card Colonel Assembly Table'),
('tool_cco_component_positioner', 'cat_cco_assembly', 'Component Positioner'),
('tool_cco_energy_welder', 'cat_cco_assembly', 'Energy Welding Machine'),
('tool_cco_mat_linker', 'cat_cco_assembly', 'Material Bonding Machine'),
('tool_cco_core_installer', 'cat_cco_assembly', 'Core Installation Machine'),
('tool_cco_circuit_installer', 'cat_cco_assembly', 'Circuit Installation Machine'),
('tool_cco_rune_installer', 'cat_cco_assembly', 'Rune Installation Machine'),
('tool_cco_struct_fastener', 'cat_cco_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cco_energy_tank', 'cat_cco_energy', 'Card Colonel Energy Tank'),
('tool_cco_energy_converter', 'cat_cco_energy', 'Energy Converter Unit'),
('tool_cco_energy_controller', 'cat_cco_energy', 'Energy Controller Unit'),
('tool_cco_energy_distributor', 'cat_cco_energy', 'Energy Distribution Unit'),
('tool_cco_energy_amplifier', 'cat_cco_energy', 'Energy Amplifier Unit'),
('tool_cco_pressure_reducer', 'cat_cco_energy', 'Energy Pressure Reducer'),
('tool_cco_energy_stabilizer', 'cat_cco_energy', 'Energy Stabilizer Unit'),
('tool_cco_energy_charger', 'cat_cco_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cco_scanner', 'cat_cco_testing', 'Card Colonel Structure Scanner'),
('tool_cco_mat_analyzer', 'cat_cco_testing', 'Material Testing Analyzer'),
('tool_cco_durability_tester', 'cat_cco_testing', 'Durability Tester'),
('tool_cco_conduction_tester', 'cat_cco_testing', 'Energy Conduction Tester'),
('tool_cco_rune_tester', 'cat_cco_testing', 'Rune Structure Tester'),
('tool_cco_core_tester', 'cat_cco_testing', 'Core Operation Tester'),
('tool_cco_leak_detector', 'cat_cco_testing', 'Energy Leak Detector'),
('tool_cco_sync_tester', 'cat_cco_testing', 'Synchronization Tester'),
('tool_cco_combat_simulator', 'cat_cco_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cco_protective_coater', 'cat_cco_finishing', 'Protective Coating Machine'),
('tool_cco_finishing_polisher', 'cat_cco_finishing', 'Surface Finishing Polisher'),
('tool_cco_marking_machine', 'cat_cco_finishing', 'Marking & Stamping Machine'),
('tool_cco_sealing_machine', 'cat_cco_finishing', 'Card Colonel Sealing Machine'),
('tool_cco_synchronizer', 'cat_cco_finishing', 'Card Colonel Synchronizer Device'),
('tool_cco_packaging_machine', 'cat_cco_finishing', 'Card Colonel Packaging Machine');

-- ========================================================
-- 15. CARD GENERALS
-- ========================================================

-- 1. Game Architecture (CARD_GENERALS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_general_1', 'Crafting Card Generals', 'CRAFTING', 'CARD_GENERALS', 'Card General Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cge_design', 'arch_card_general_1', 'Design Tools'),
('cat_cge_mat_process', 'arch_card_general_1', 'Material Processing Tools'),
('cat_cge_refining', 'arch_card_general_1', 'Refining Tools'),
('cat_cge_machining', 'arch_card_general_1', 'Machining Tools'),
('cat_cge_rune_engrave', 'arch_card_general_1', 'Ancient Rune Engraving Tools'),
('cat_cge_assembly', 'arch_card_general_1', 'Assembly Tools'),
('cat_cge_energy', 'arch_card_general_1', 'Energy Tools'),
('cat_cge_testing', 'arch_card_general_1', 'Testing Tools'),
('cat_cge_finishing', 'arch_card_general_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cge_design_table', 'cat_cge_design', 'Card General Design Table'),
('tool_cge_struct_board', 'cat_cge_design', 'Card General Structure Board'),
('tool_cge_model_projector', 'cat_cge_design', 'Card General Model Projector'),
('tool_cge_struct_calculator', 'cat_cge_design', 'Structure Calculator'),
('tool_cge_energy_router', 'cat_cge_design', 'Energy Routing Machine'),
('tool_cge_struct_optimizer', 'cat_cge_design', 'Structure Optimizer Machine'),
('tool_cge_simulator', 'cat_cge_design', 'Card General Simulator'),

-- 2. Material Processing Tools
('tool_cge_mat_table', 'cat_cge_mat_process', 'Material Processing Table'),
('tool_cge_mat_cutter', 'cat_cge_mat_process', 'Material Cutter Machine'),
('tool_cge_mat_grinder', 'cat_cge_mat_process', 'Material Grinding Machine'),
('tool_cge_mat_separator', 'cat_cge_mat_process', 'Material Separator Machine'),
('tool_cge_mat_purifier', 'cat_cge_mat_process', 'Material Purifying Machine'),
('tool_cge_mat_roaster', 'cat_cge_mat_process', 'Material Roasting Machine'),
('tool_cge_mat_cooler', 'cat_cge_mat_process', 'Material Cooling Machine'),
('tool_cge_mat_press', 'cat_cge_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cge_refining_furnace', 'cat_cge_refining', 'Card General Refining Furnace'),
('tool_cge_precision_furnace', 'cat_cge_refining', 'Precision Thermal Furnace'),
('tool_cge_multi_temp_furnace', 'cat_cge_refining', 'Multi-Temperature Furnace'),
('tool_cge_forging_hammer', 'cat_cge_refining', 'Refining Forging Hammer'),
('tool_cge_forging_machine', 'cat_cge_refining', 'Card General Forging Machine'),
('tool_cge_refining_press', 'cat_cge_refining', 'Refining Press Machine'),
('tool_cge_quenching_machine', 'cat_cge_refining', 'Card General Quenching Machine'),
('tool_cge_mat_stabilizer', 'cat_cge_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cge_lathe', 'cat_cge_machining', 'Card General Lathe Machine'),
('tool_cge_milling_machine', 'cat_cge_machining', 'Card General Milling Machine'),
('tool_cge_drilling_machine', 'cat_cge_machining', 'Card General Drilling Machine'),
('tool_cge_micro_cutter', 'cat_cge_machining', 'Micro Cutting Machine'),
('tool_cge_polishing_machine', 'cat_cge_machining', 'Card General Polishing Machine'),
('tool_cge_struct_aligner', 'cat_cge_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cge_rune_table', 'cat_cge_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cge_rune_pen', 'cat_cge_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cge_rune_chisel', 'cat_cge_rune_engrave', 'Ancient Rune Chisel'),
('tool_cge_rune_mold_set', 'cat_cge_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cge_rune_engraver', 'cat_cge_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cge_micro_engraver', 'cat_cge_rune_engrave', 'Micro Engraving Machine'),
('tool_cge_internal_engraver', 'cat_cge_rune_engrave', 'Internal Engraving Machine'),
('tool_cge_rune_analyzer', 'cat_cge_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cge_assembly_table', 'cat_cge_assembly', 'Card General Assembly Table'),
('tool_cge_component_positioner', 'cat_cge_assembly', 'Component Positioner'),
('tool_cge_energy_welder', 'cat_cge_assembly', 'Energy Welding Machine'),
('tool_cge_mat_linker', 'cat_cge_assembly', 'Material Bonding Machine'),
('tool_cge_core_installer', 'cat_cge_assembly', 'Core Installation Machine'),
('tool_cge_circuit_installer', 'cat_cge_assembly', 'Circuit Installation Machine'),
('tool_cge_rune_installer', 'cat_cge_assembly', 'Rune Installation Machine'),
('tool_cge_struct_fastener', 'cat_cge_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cge_energy_tank', 'cat_cge_energy', 'Card General Energy Tank'),
('tool_cge_energy_converter', 'cat_cge_energy', 'Energy Converter Unit'),
('tool_cge_energy_controller', 'cat_cge_energy', 'Energy Controller Unit'),
('tool_cge_energy_distributor', 'cat_cge_energy', 'Energy Distribution Unit'),
('tool_cge_energy_amplifier', 'cat_cge_energy', 'Energy Amplifier Unit'),
('tool_cge_pressure_reducer', 'cat_cge_energy', 'Energy Pressure Reducer'),
('tool_cge_energy_stabilizer', 'cat_cge_energy', 'Energy Stabilizer Unit'),
('tool_cge_energy_charger', 'cat_cge_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cge_scanner', 'cat_cge_testing', 'Card General Structure Scanner'),
('tool_cge_mat_analyzer', 'cat_cge_testing', 'Material Testing Analyzer'),
('tool_cge_durability_tester', 'cat_cge_testing', 'Durability Tester'),
('tool_cge_conduction_tester', 'cat_cge_testing', 'Energy Conduction Tester'),
('tool_cge_rune_tester', 'cat_cge_testing', 'Rune Structure Tester'),
('tool_cge_core_tester', 'cat_cge_testing', 'Core Operation Tester'),
('tool_cge_leak_detector', 'cat_cge_testing', 'Energy Leak Detector'),
('tool_cge_sync_tester', 'cat_cge_testing', 'Synchronization Tester'),
('tool_cge_combat_simulator', 'cat_cge_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cge_protective_coater', 'cat_cge_finishing', 'Protective Coating Machine'),
('tool_cge_finishing_polisher', 'cat_cge_finishing', 'Surface Finishing Polisher'),
('tool_cge_marking_machine', 'cat_cge_finishing', 'Marking & Stamping Machine'),
('tool_cge_sealing_machine', 'cat_cge_finishing', 'Card General Sealing Machine'),
('tool_cge_synchronizer', 'cat_cge_finishing', 'Card General Synchronizer Device'),
('tool_cge_packaging_machine', 'cat_cge_finishing', 'Card General Packaging Machine');

-- ========================================================
-- 16. CARD HEROES
-- ========================================================

-- 1. Game Architecture (CARD_HEROES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_hero_1', 'Crafting Card Heroes', 'CRAFTING', 'CARD_HEROES', 'Card Hero Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_che_design', 'arch_card_hero_1', 'Design Tools'),
('cat_che_mat_process', 'arch_card_hero_1', 'Material Processing Tools'),
('cat_che_refining', 'arch_card_hero_1', 'Refining Tools'),
('cat_che_machining', 'arch_card_hero_1', 'Machining Tools'),
('cat_che_rune_engrave', 'arch_card_hero_1', 'Ancient Rune Engraving Tools'),
('cat_che_assembly', 'arch_card_hero_1', 'Assembly Tools'),
('cat_che_energy', 'arch_card_hero_1', 'Energy Tools'),
('cat_che_testing', 'arch_card_hero_1', 'Testing Tools'),
('cat_che_finishing', 'arch_card_hero_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_che_design_table', 'cat_che_design', 'Card Hero Design Table'),
('tool_che_struct_board', 'cat_che_design', 'Card Hero Structure Board'),
('tool_che_model_projector', 'cat_che_design', 'Card Hero Model Projector'),
('tool_che_struct_calculator', 'cat_che_design', 'Structure Calculator'),
('tool_che_energy_router', 'cat_che_design', 'Energy Routing Machine'),
('tool_che_struct_optimizer', 'cat_che_design', 'Structure Optimizer Machine'),
('tool_che_simulator', 'cat_che_design', 'Card Hero Simulator'),

-- 2. Material Processing Tools
('tool_che_mat_table', 'cat_che_mat_process', 'Material Processing Table'),
('tool_che_mat_cutter', 'cat_che_mat_process', 'Material Cutter Machine'),
('tool_che_mat_grinder', 'cat_che_mat_process', 'Material Grinding Machine'),
('tool_che_mat_separator', 'cat_che_mat_process', 'Material Separator Machine'),
('tool_che_mat_purifier', 'cat_che_mat_process', 'Material Purifying Machine'),
('tool_che_mat_roaster', 'cat_che_mat_process', 'Material Roasting Machine'),
('tool_che_mat_cooler', 'cat_che_mat_process', 'Material Cooling Machine'),
('tool_che_mat_press', 'cat_che_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_che_refining_furnace', 'cat_che_refining', 'Card Hero Refining Furnace'),
('tool_che_precision_furnace', 'cat_che_refining', 'Precision Thermal Furnace'),
('tool_che_multi_temp_furnace', 'cat_che_refining', 'Multi-Temperature Furnace'),
('tool_che_forging_hammer', 'cat_che_refining', 'Refining Forging Hammer'),
('tool_che_forging_machine', 'cat_che_refining', 'Card Hero Forging Machine'),
('tool_che_refining_press', 'cat_che_refining', 'Refining Press Machine'),
('tool_che_quenching_machine', 'cat_che_refining', 'Card Hero Quenching Machine'),
('tool_che_mat_stabilizer', 'cat_che_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_che_lathe', 'cat_che_machining', 'Card Hero Lathe Machine'),
('tool_che_milling_machine', 'cat_che_machining', 'Card Hero Milling Machine'),
('tool_che_drilling_machine', 'cat_che_machining', 'Card Hero Drilling Machine'),
('tool_che_micro_cutter', 'cat_che_machining', 'Micro Cutting Machine'),
('tool_che_polishing_machine', 'cat_che_machining', 'Card Hero Polishing Machine'),
('tool_che_struct_aligner', 'cat_che_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_che_rune_table', 'cat_che_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_che_rune_pen', 'cat_che_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_che_rune_chisel', 'cat_che_rune_engrave', 'Ancient Rune Chisel'),
('tool_che_rune_mold_set', 'cat_che_rune_engrave', 'Ancient Rune Mold Set'),
('tool_che_rune_engraver', 'cat_che_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_che_micro_engraver', 'cat_che_rune_engrave', 'Micro Engraving Machine'),
('tool_che_internal_engraver', 'cat_che_rune_engrave', 'Internal Engraving Machine'),
('tool_che_rune_analyzer', 'cat_che_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_che_assembly_table', 'cat_che_assembly', 'Card Hero Assembly Table'),
('tool_che_component_positioner', 'cat_che_assembly', 'Component Positioner'),
('tool_che_energy_welder', 'cat_che_assembly', 'Energy Welding Machine'),
('tool_che_mat_linker', 'cat_che_assembly', 'Material Bonding Machine'),
('tool_che_core_installer', 'cat_che_assembly', 'Core Installation Machine'),
('tool_che_circuit_installer', 'cat_che_assembly', 'Circuit Installation Machine'),
('tool_che_rune_installer', 'cat_che_assembly', 'Rune Installation Machine'),
('tool_che_struct_fastener', 'cat_che_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_che_energy_tank', 'cat_che_energy', 'Card Hero Energy Tank'),
('tool_che_energy_converter', 'cat_che_energy', 'Energy Converter Unit'),
('tool_che_energy_controller', 'cat_che_energy', 'Energy Controller Unit'),
('tool_che_energy_distributor', 'cat_che_energy', 'Energy Distribution Unit'),
('tool_che_energy_amplifier', 'cat_che_energy', 'Energy Amplifier Unit'),
('tool_che_pressure_reducer', 'cat_che_energy', 'Energy Pressure Reducer'),
('tool_che_energy_stabilizer', 'cat_che_energy', 'Energy Stabilizer Unit'),
('tool_che_energy_charger', 'cat_che_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_che_scanner', 'cat_che_testing', 'Card Hero Structure Scanner'),
('tool_che_mat_analyzer', 'cat_che_testing', 'Material Testing Analyzer'),
('tool_che_durability_tester', 'cat_che_testing', 'Durability Tester'),
('tool_che_conduction_tester', 'cat_che_testing', 'Energy Conduction Tester'),
('tool_che_rune_tester', 'cat_che_testing', 'Rune Structure Tester'),
('tool_che_core_tester', 'cat_che_testing', 'Core Operation Tester'),
('tool_che_leak_detector', 'cat_che_testing', 'Energy Leak Detector'),
('tool_che_sync_tester', 'cat_che_testing', 'Synchronization Tester'),
('tool_che_combat_simulator', 'cat_che_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_che_protective_coater', 'cat_che_finishing', 'Protective Coating Machine'),
('tool_che_finishing_polisher', 'cat_che_finishing', 'Surface Finishing Polisher'),
('tool_che_marking_machine', 'cat_che_finishing', 'Marking & Stamping Machine'),
('tool_che_sealing_machine', 'cat_che_finishing', 'Card Hero Sealing Machine'),
('tool_che_synchronizer', 'cat_che_finishing', 'Card Hero Synchronizer Device'),
('tool_che_packaging_machine', 'cat_che_finishing', 'Card Hero Packaging Machine');

-- ========================================================
-- 17. CARD LIVES
-- ========================================================

-- 1. Game Architecture (CARD_LIVES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_live_1', 'Crafting Card Lives', 'CRAFTING', 'CARD_LIVES', 'Card Live Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cli_design', 'arch_card_live_1', 'Design Tools'),
('cat_cli_mat_process', 'arch_card_live_1', 'Material Processing Tools'),
('cat_cli_refining', 'arch_card_live_1', 'Refining Tools'),
('cat_cli_machining', 'arch_card_live_1', 'Machining Tools'),
('cat_cli_rune_engrave', 'arch_card_live_1', 'Ancient Rune Engraving Tools'),
('cat_cli_assembly', 'arch_card_live_1', 'Assembly Tools'),
('cat_cli_energy', 'arch_card_live_1', 'Energy Tools'),
('cat_cli_testing', 'arch_card_live_1', 'Testing Tools'),
('cat_cli_finishing', 'arch_card_live_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cli_design_table', 'cat_cli_design', 'Card Live Design Table'),
('tool_cli_struct_board', 'cat_cli_design', 'Card Live Structure Board'),
('tool_cli_model_projector', 'cat_cli_design', 'Card Live Model Projector'),
('tool_cli_struct_calculator', 'cat_cli_design', 'Structure Calculator'),
('tool_cli_energy_router', 'cat_cli_design', 'Energy Routing Machine'),
('tool_cli_struct_optimizer', 'cat_cli_design', 'Structure Optimizer Machine'),
('tool_cli_simulator', 'cat_cli_design', 'Card Live Simulator'),

-- 2. Material Processing Tools
('tool_cli_mat_table', 'cat_cli_mat_process', 'Material Processing Table'),
('tool_cli_mat_cutter', 'cat_cli_mat_process', 'Material Cutter Machine'),
('tool_cli_mat_grinder', 'cat_cli_mat_process', 'Material Grinding Machine'),
('tool_cli_mat_separator', 'cat_cli_mat_process', 'Material Separator Machine'),
('tool_cli_mat_purifier', 'cat_cli_mat_process', 'Material Purifying Machine'),
('tool_cli_mat_roaster', 'cat_cli_mat_process', 'Material Roasting Machine'),
('tool_cli_mat_cooler', 'cat_cli_mat_process', 'Material Cooling Machine'),
('tool_cli_mat_press', 'cat_cli_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cli_refining_furnace', 'cat_cli_refining', 'Card Live Refining Furnace'),
('tool_cli_precision_furnace', 'cat_cli_refining', 'Precision Thermal Furnace'),
('tool_cli_multi_temp_furnace', 'cat_cli_refining', 'Multi-Temperature Furnace'),
('tool_cli_forging_hammer', 'cat_cli_refining', 'Refining Forging Hammer'),
('tool_cli_forging_machine', 'cat_cli_refining', 'Card Live Forging Machine'),
('tool_cli_refining_press', 'cat_cli_refining', 'Refining Press Machine'),
('tool_cli_quenching_machine', 'cat_cli_refining', 'Card Live Quenching Machine'),
('tool_cli_mat_stabilizer', 'cat_cli_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cli_lathe', 'cat_cli_machining', 'Card Live Lathe Machine'),
('tool_cli_milling_machine', 'cat_cli_machining', 'Card Live Milling Machine'),
('tool_cli_drilling_machine', 'cat_cli_machining', 'Card Live Drilling Machine'),
('tool_cli_micro_cutter', 'cat_cli_machining', 'Micro Cutting Machine'),
('tool_cli_polishing_machine', 'cat_cli_machining', 'Card Live Polishing Machine'),
('tool_cli_struct_aligner', 'cat_cli_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cli_rune_table', 'cat_cli_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cli_rune_pen', 'cat_cli_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cli_rune_chisel', 'cat_cli_rune_engrave', 'Ancient Rune Chisel'),
('tool_cli_rune_mold_set', 'cat_cli_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cli_rune_engraver', 'cat_cli_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cli_micro_engraver', 'cat_cli_rune_engrave', 'Micro Engraving Machine'),
('tool_cli_internal_engraver', 'cat_cli_rune_engrave', 'Internal Engraving Machine'),
('tool_cli_rune_analyzer', 'cat_cli_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cli_assembly_table', 'cat_cli_assembly', 'Card Live Assembly Table'),
('tool_cli_component_positioner', 'cat_cli_assembly', 'Component Positioner'),
('tool_cli_energy_welder', 'cat_cli_assembly', 'Energy Welding Machine'),
('tool_cli_mat_linker', 'cat_cli_assembly', 'Material Bonding Machine'),
('tool_cli_core_installer', 'cat_cli_assembly', 'Core Installation Machine'),
('tool_cli_circuit_installer', 'cat_cli_assembly', 'Circuit Installation Machine'),
('tool_cli_rune_installer', 'cat_cli_assembly', 'Rune Installation Machine'),
('tool_cli_struct_fastener', 'cat_cli_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cli_energy_tank', 'cat_cli_energy', 'Card Live Energy Tank'),
('tool_cli_energy_converter', 'cat_cli_energy', 'Energy Converter Unit'),
('tool_cli_energy_controller', 'cat_cli_energy', 'Energy Controller Unit'),
('tool_cli_energy_distributor', 'cat_cli_energy', 'Energy Distribution Unit'),
('tool_cli_energy_amplifier', 'cat_cli_energy', 'Energy Amplifier Unit'),
('tool_cli_pressure_reducer', 'cat_cli_energy', 'Energy Pressure Reducer'),
('tool_cli_energy_stabilizer', 'cat_cli_energy', 'Energy Stabilizer Unit'),
('tool_cli_energy_charger', 'cat_cli_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cli_scanner', 'cat_cli_testing', 'Card Live Structure Scanner'),
('tool_cli_mat_analyzer', 'cat_cli_testing', 'Material Testing Analyzer'),
('tool_cli_durability_tester', 'cat_cli_testing', 'Durability Tester'),
('tool_cli_conduction_tester', 'cat_cli_testing', 'Energy Conduction Tester'),
('tool_cli_rune_tester', 'cat_cli_testing', 'Rune Structure Tester'),
('tool_cli_core_tester', 'cat_cli_testing', 'Core Operation Tester'),
('tool_cli_leak_detector', 'cat_cli_testing', 'Energy Leak Detector'),
('tool_cli_sync_tester', 'cat_cli_testing', 'Synchronization Tester'),
('tool_cli_combat_simulator', 'cat_cli_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cli_protective_coater', 'cat_cli_finishing', 'Protective Coating Machine'),
('tool_cli_finishing_polisher', 'cat_cli_finishing', 'Surface Finishing Polisher'),
('tool_cli_marking_machine', 'cat_cli_finishing', 'Marking & Stamping Machine'),
('tool_cli_sealing_machine', 'cat_cli_finishing', 'Card Live Sealing Machine'),
('tool_cli_synchronizer', 'cat_cli_finishing', 'Card Live Synchronizer Device'),
('tool_cli_packaging_machine', 'cat_cli_finishing', 'Card Live Packaging Machine');

-- ========================================================
-- 18. CARD MILITARIES
-- ========================================================

-- 1. Game Architecture (CARD_MILITARIES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_military_1', 'Crafting Card Militaries', 'CRAFTING', 'CARD_MILITARIES', 'Card Military Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cmi_design', 'arch_card_military_1', 'Design Tools'),
('cat_cmi_mat_process', 'arch_card_military_1', 'Material Processing Tools'),
('cat_cmi_refining', 'arch_card_military_1', 'Refining Tools'),
('cat_cmi_machining', 'arch_card_military_1', 'Machining Tools'),
('cat_cmi_rune_engrave', 'arch_card_military_1', 'Ancient Rune Engraving Tools'),
('cat_cmi_assembly', 'arch_card_military_1', 'Assembly Tools'),
('cat_cmi_energy', 'arch_card_military_1', 'Energy Tools'),
('cat_cmi_testing', 'arch_card_military_1', 'Testing Tools'),
('cat_cmi_finishing', 'arch_card_military_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cmi_design_table', 'cat_cmi_design', 'Card Military Design Table'),
('tool_cmi_struct_board', 'cat_cmi_design', 'Card Military Structure Board'),
('tool_cmi_model_projector', 'cat_cmi_design', 'Card Military Model Projector'),
('tool_cmi_struct_calculator', 'cat_cmi_design', 'Structure Calculator'),
('tool_cmi_energy_router', 'cat_cmi_design', 'Energy Routing Machine'),
('tool_cmi_struct_optimizer', 'cat_cmi_design', 'Structure Optimizer Machine'),
('tool_cmi_simulator', 'cat_cmi_design', 'Card Military Simulator'),

-- 2. Material Processing Tools
('tool_cmi_mat_table', 'cat_cmi_mat_process', 'Material Processing Table'),
('tool_cmi_mat_cutter', 'cat_cmi_mat_process', 'Material Cutter Machine'),
('tool_cmi_mat_grinder', 'cat_cmi_mat_process', 'Material Grinding Machine'),
('tool_cmi_mat_separator', 'cat_cmi_mat_process', 'Material Separator Machine'),
('tool_cmi_mat_purifier', 'cat_cmi_mat_process', 'Material Purifying Machine'),
('tool_cmi_mat_roaster', 'cat_cmi_mat_process', 'Material Roasting Machine'),
('tool_cmi_mat_cooler', 'cat_cmi_mat_process', 'Material Cooling Machine'),
('tool_cmi_mat_press', 'cat_cmi_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cmi_refining_furnace', 'cat_cmi_refining', 'Card Military Refining Furnace'),
('tool_cmi_precision_furnace', 'cat_cmi_refining', 'Precision Thermal Furnace'),
('tool_cmi_multi_temp_furnace', 'cat_cmi_refining', 'Multi-Temperature Furnace'),
('tool_cmi_forging_hammer', 'cat_cmi_refining', 'Refining Forging Hammer'),
('tool_cmi_forging_machine', 'cat_cmi_refining', 'Card Military Forging Machine'),
('tool_cmi_refining_press', 'cat_cmi_refining', 'Refining Press Machine'),
('tool_cmi_quenching_machine', 'cat_cmi_refining', 'Card Military Quenching Machine'),
('tool_cmi_mat_stabilizer', 'cat_cmi_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cmi_lathe', 'cat_cmi_machining', 'Card Military Lathe Machine'),
('tool_cmi_milling_machine', 'cat_cmi_machining', 'Card Military Milling Machine'),
('tool_cmi_drilling_machine', 'cat_cmi_machining', 'Card Military Drilling Machine'),
('tool_cmi_micro_cutter', 'cat_cmi_machining', 'Micro Cutting Machine'),
('tool_cmi_polishing_machine', 'cat_cmi_machining', 'Card Military Polishing Machine'),
('tool_cmi_struct_aligner', 'cat_cmi_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cmi_rune_table', 'cat_cmi_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cmi_rune_pen', 'cat_cmi_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cmi_rune_chisel', 'cat_cmi_rune_engrave', 'Ancient Rune Chisel'),
('tool_cmi_rune_mold_set', 'cat_cmi_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cmi_rune_engraver', 'cat_cmi_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cmi_micro_engraver', 'cat_cmi_rune_engrave', 'Micro Engraving Machine'),
('tool_cmi_internal_engraver', 'cat_cmi_rune_engrave', 'Internal Engraving Machine'),
('tool_cmi_rune_analyzer', 'cat_cmi_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cmi_assembly_table', 'cat_cmi_assembly', 'Card Military Assembly Table'),
('tool_cmi_component_positioner', 'cat_cmi_assembly', 'Component Positioner'),
('tool_cmi_energy_welder', 'cat_cmi_assembly', 'Energy Welding Machine'),
('tool_cmi_mat_linker', 'cat_cmi_assembly', 'Material Bonding Machine'),
('tool_cmi_core_installer', 'cat_cmi_assembly', 'Core Installation Machine'),
('tool_cmi_circuit_installer', 'cat_cmi_assembly', 'Circuit Installation Machine'),
('tool_cmi_rune_installer', 'cat_cmi_assembly', 'Rune Installation Machine'),
('tool_cmi_struct_fastener', 'cat_cmi_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cmi_energy_tank', 'cat_cmi_energy', 'Card Military Energy Tank'),
('tool_cmi_energy_converter', 'cat_cmi_energy', 'Energy Converter Unit'),
('tool_cmi_energy_controller', 'cat_cmi_energy', 'Energy Controller Unit'),
('tool_cmi_energy_distributor', 'cat_cmi_energy', 'Energy Distribution Unit'),
('tool_cmi_energy_amplifier', 'cat_cmi_energy', 'Energy Amplifier Unit'),
('tool_cmi_pressure_reducer', 'cat_cmi_energy', 'Energy Pressure Reducer'),
('tool_cmi_energy_stabilizer', 'cat_cmi_energy', 'Energy Stabilizer Unit'),
('tool_cmi_energy_charger', 'cat_cmi_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cmi_scanner', 'cat_cmi_testing', 'Card Military Structure Scanner'),
('tool_cmi_mat_analyzer', 'cat_cmi_testing', 'Material Testing Analyzer'),
('tool_cmi_durability_tester', 'cat_cmi_testing', 'Durability Tester'),
('tool_cmi_conduction_tester', 'cat_cmi_testing', 'Energy Conduction Tester'),
('tool_cmi_rune_tester', 'cat_cmi_testing', 'Rune Structure Tester'),
('tool_cmi_core_tester', 'cat_cmi_testing', 'Core Operation Tester'),
('tool_cmi_leak_detector', 'cat_cmi_testing', 'Energy Leak Detector'),
('tool_cmi_sync_tester', 'cat_cmi_testing', 'Synchronization Tester'),
('tool_cmi_combat_simulator', 'cat_cmi_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cmi_protective_coater', 'cat_cmi_finishing', 'Protective Coating Machine'),
('tool_cmi_finishing_polisher', 'cat_cmi_finishing', 'Surface Finishing Polisher'),
('tool_cmi_marking_machine', 'cat_cmi_finishing', 'Marking & Stamping Machine'),
('tool_cmi_sealing_machine', 'cat_cmi_finishing', 'Card Military Sealing Machine'),
('tool_cmi_synchronizer', 'cat_cmi_finishing', 'Card Military Synchronizer Device'),
('tool_cmi_packaging_machine', 'cat_cmi_finishing', 'Card Military Packaging Machine');

-- ========================================================
-- 19. CARD MONSTERS
-- ========================================================

-- 1. Game Architecture (CARD_MONSTERS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_monster_1', 'Crafting Card Monsters', 'CRAFTING', 'CARD_MONSTERS', 'Card Monster Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cmo_design', 'arch_card_monster_1', 'Design Tools'),
('cat_cmo_mat_process', 'arch_card_monster_1', 'Material Processing Tools'),
('cat_cmo_refining', 'arch_card_monster_1', 'Refining Tools'),
('cat_cmo_machining', 'arch_card_monster_1', 'Machining Tools'),
('cat_cmo_rune_engrave', 'arch_card_monster_1', 'Ancient Rune Engraving Tools'),
('cat_cmo_assembly', 'arch_card_monster_1', 'Assembly Tools'),
('cat_cmo_energy', 'arch_card_monster_1', 'Energy Tools'),
('cat_cmo_testing', 'arch_card_monster_1', 'Testing Tools'),
('cat_cmo_finishing', 'arch_card_monster_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cmo_design_table', 'cat_cmo_design', 'Card Monster Design Table'),
('tool_cmo_struct_board', 'cat_cmo_design', 'Card Monster Structure Board'),
('tool_cmo_model_projector', 'cat_cmo_design', 'Card Monster Model Projector'),
('tool_cmo_struct_calculator', 'cat_cmo_design', 'Structure Calculator'),
('tool_cmo_energy_router', 'cat_cmo_design', 'Energy Routing Machine'),
('tool_cmo_struct_optimizer', 'cat_cmo_design', 'Structure Optimizer Machine'),
('tool_cmo_simulator', 'cat_cmo_design', 'Card Monster Simulator'),

-- 2. Material Processing Tools
('tool_cmo_mat_table', 'cat_cmo_mat_process', 'Material Processing Table'),
('tool_cmo_mat_cutter', 'cat_cmo_mat_process', 'Material Cutter Machine'),
('tool_cmo_mat_grinder', 'cat_cmo_mat_process', 'Material Grinding Machine'),
('tool_cmo_mat_separator', 'cat_cmo_mat_process', 'Material Separator Machine'),
('tool_cmo_mat_purifier', 'cat_cmo_mat_process', 'Material Purifying Machine'),
('tool_cmo_mat_roaster', 'cat_cmo_mat_process', 'Material Roasting Machine'),
('tool_cmo_mat_cooler', 'cat_cmo_mat_process', 'Material Cooling Machine'),
('tool_cmo_mat_press', 'cat_cmo_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cmo_refining_furnace', 'cat_cmo_refining', 'Card Monster Refining Furnace'),
('tool_cmo_precision_furnace', 'cat_cmo_refining', 'Precision Thermal Furnace'),
('tool_cmo_multi_temp_furnace', 'cat_cmo_refining', 'Multi-Temperature Furnace'),
('tool_cmo_forging_hammer', 'cat_cmo_refining', 'Refining Forging Hammer'),
('tool_cmo_forging_machine', 'cat_cmo_refining', 'Card Monster Forging Machine'),
('tool_cmo_refining_press', 'cat_cmo_refining', 'Refining Press Machine'),
('tool_cmo_quenching_machine', 'cat_cmo_refining', 'Card Monster Quenching Machine'),
('tool_cmo_mat_stabilizer', 'cat_cmo_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cmo_lathe', 'cat_cmo_machining', 'Card Monster Lathe Machine'),
('tool_cmo_milling_machine', 'cat_cmo_machining', 'Card Monster Milling Machine'),
('tool_cmo_drilling_machine', 'cat_cmo_machining', 'Card Monster Drilling Machine'),
('tool_cmo_micro_cutter', 'cat_cmo_machining', 'Micro Cutting Machine'),
('tool_cmo_polishing_machine', 'cat_cmo_machining', 'Card Monster Polishing Machine'),
('tool_cmo_struct_aligner', 'cat_cmo_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cmo_rune_table', 'cat_cmo_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cmo_rune_pen', 'cat_cmo_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cmo_rune_chisel', 'cat_cmo_rune_engrave', 'Ancient Rune Chisel'),
('tool_cmo_rune_mold_set', 'cat_cmo_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cmo_rune_engraver', 'cat_cmo_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cmo_micro_engraver', 'cat_cmo_rune_engrave', 'Micro Engraving Machine'),
('tool_cmo_internal_engraver', 'cat_cmo_rune_engrave', 'Internal Engraving Machine'),
('tool_cmo_rune_analyzer', 'cat_cmo_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cmo_assembly_table', 'cat_cmo_assembly', 'Card Monster Assembly Table'),
('tool_cmo_component_positioner', 'cat_cmo_assembly', 'Component Positioner'),
('tool_cmo_energy_welder', 'cat_cmo_assembly', 'Energy Welding Machine'),
('tool_cmo_mat_linker', 'cat_cmo_assembly', 'Material Bonding Machine'),
('tool_cmo_core_installer', 'cat_cmo_assembly', 'Core Installation Machine'),
('tool_cmo_circuit_installer', 'cat_cmo_assembly', 'Circuit Installation Machine'),
('tool_cmo_rune_installer', 'cat_cmo_assembly', 'Rune Installation Machine'),
('tool_cmo_struct_fastener', 'cat_cmo_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cmo_energy_tank', 'cat_cmo_energy', 'Card Monster Energy Tank'),
('tool_cmo_energy_converter', 'cat_cmo_energy', 'Energy Converter Unit'),
('tool_cmo_energy_controller', 'cat_cmo_energy', 'Energy Controller Unit'),
('tool_cmo_energy_distributor', 'cat_cmo_energy', 'Energy Distribution Unit'),
('tool_cmo_energy_amplifier', 'cat_cmo_energy', 'Energy Amplifier Unit'),
('tool_cmo_pressure_reducer', 'cat_cmo_energy', 'Energy Pressure Reducer'),
('tool_cmo_energy_stabilizer', 'cat_cmo_energy', 'Energy Stabilizer Unit'),
('tool_cmo_energy_charger', 'cat_cmo_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cmo_scanner', 'cat_cmo_testing', 'Card Monster Structure Scanner'),
('tool_cmo_mat_analyzer', 'cat_cmo_testing', 'Material Testing Analyzer'),
('tool_cmo_durability_tester', 'cat_cmo_testing', 'Durability Tester'),
('tool_cmo_conduction_tester', 'cat_cmo_testing', 'Energy Conduction Tester'),
('tool_cmo_rune_tester', 'cat_cmo_testing', 'Rune Structure Tester'),
('tool_cmo_core_tester', 'cat_cmo_testing', 'Core Operation Tester'),
('tool_cmo_leak_detector', 'cat_cmo_testing', 'Energy Leak Detector'),
('tool_cmo_sync_tester', 'cat_cmo_testing', 'Synchronization Tester'),
('tool_cmo_combat_simulator', 'cat_cmo_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cmo_protective_coater', 'cat_cmo_finishing', 'Protective Coating Machine'),
('tool_cmo_finishing_polisher', 'cat_cmo_finishing', 'Surface Finishing Polisher'),
('tool_cmo_marking_machine', 'cat_cmo_finishing', 'Marking & Stamping Machine'),
('tool_cmo_sealing_machine', 'cat_cmo_finishing', 'Card Monster Sealing Machine'),
('tool_cmo_synchronizer', 'cat_cmo_finishing', 'Card Monster Synchronizer Device'),
('tool_cmo_packaging_machine', 'cat_cmo_finishing', 'Card Monster Packaging Machine');

-- ========================================================
-- 20. CARD SOLDIERS
-- ========================================================

-- 1. Game Architecture (CARD_SOLDIERS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_soldier_1', 'Crafting Card Soldiers', 'CRAFTING', 'CARD_SOLDIERS', 'Card Soldier Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cso_design', 'arch_card_soldier_1', 'Design Tools'),
('cat_cso_mat_process', 'arch_card_soldier_1', 'Material Processing Tools'),
('cat_cso_refining', 'arch_card_soldier_1', 'Refining Tools'),
('cat_cso_machining', 'arch_card_soldier_1', 'Machining Tools'),
('cat_cso_rune_engrave', 'arch_card_soldier_1', 'Ancient Rune Engraving Tools'),
('cat_cso_assembly', 'arch_card_soldier_1', 'Assembly Tools'),
('cat_cso_energy', 'arch_card_soldier_1', 'Energy Tools'),
('cat_cso_testing', 'arch_card_soldier_1', 'Testing Tools'),
('cat_cso_finishing', 'arch_card_soldier_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cso_design_table', 'cat_cso_design', 'Card Soldier Design Table'),
('tool_cso_struct_board', 'cat_cso_design', 'Card Soldier Structure Board'),
('tool_cso_model_projector', 'cat_cso_design', 'Card Soldier Model Projector'),
('tool_cso_struct_calculator', 'cat_cso_design', 'Structure Calculator'),
('tool_cso_energy_router', 'cat_cso_design', 'Energy Routing Machine'),
('tool_cso_struct_optimizer', 'cat_cso_design', 'Structure Optimizer Machine'),
('tool_cso_simulator', 'cat_cso_design', 'Card Soldier Simulator'),

-- 2. Material Processing Tools
('tool_cso_mat_table', 'cat_cso_mat_process', 'Material Processing Table'),
('tool_cso_mat_cutter', 'cat_cso_mat_process', 'Material Cutter Machine'),
('tool_cso_mat_grinder', 'cat_cso_mat_process', 'Material Grinding Machine'),
('tool_cso_mat_separator', 'cat_cso_mat_process', 'Material Separator Machine'),
('tool_cso_mat_purifier', 'cat_cso_mat_process', 'Material Purifying Machine'),
('tool_cso_mat_roaster', 'cat_cso_mat_process', 'Material Roasting Machine'),
('tool_cso_mat_cooler', 'cat_cso_mat_process', 'Material Cooling Machine'),
('tool_cso_mat_press', 'cat_cso_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cso_refining_furnace', 'cat_cso_refining', 'Card Soldier Refining Furnace'),
('tool_cso_precision_furnace', 'cat_cso_refining', 'Precision Thermal Furnace'),
('tool_cso_multi_temp_furnace', 'cat_cso_refining', 'Multi-Temperature Furnace'),
('tool_cso_forging_hammer', 'cat_cso_refining', 'Refining Forging Hammer'),
('tool_cso_forging_machine', 'cat_cso_refining', 'Card Soldier Forging Machine'),
('tool_cso_refining_press', 'cat_cso_refining', 'Refining Press Machine'),
('tool_cso_quenching_machine', 'cat_cso_refining', 'Card Soldier Quenching Machine'),
('tool_cso_mat_stabilizer', 'cat_cso_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cso_lathe', 'cat_cso_machining', 'Card Soldier Lathe Machine'),
('tool_cso_milling_machine', 'cat_cso_machining', 'Card Soldier Milling Machine'),
('tool_cso_drilling_machine', 'cat_cso_machining', 'Card Soldier Drilling Machine'),
('tool_cso_micro_cutter', 'cat_cso_machining', 'Micro Cutting Machine'),
('tool_cso_polishing_machine', 'cat_cso_machining', 'Card Soldier Polishing Machine'),
('tool_cso_struct_aligner', 'cat_cso_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cso_rune_table', 'cat_cso_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cso_rune_pen', 'cat_cso_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cso_rune_chisel', 'cat_cso_rune_engrave', 'Ancient Rune Chisel'),
('tool_cso_rune_mold_set', 'cat_cso_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cso_rune_engraver', 'cat_cso_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cso_micro_engraver', 'cat_cso_rune_engrave', 'Micro Engraving Machine'),
('tool_cso_internal_engraver', 'cat_cso_rune_engrave', 'Internal Engraving Machine'),
('tool_cso_rune_analyzer', 'cat_cso_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cso_assembly_table', 'cat_cso_assembly', 'Card Soldier Assembly Table'),
('tool_cso_component_positioner', 'cat_cso_assembly', 'Component Positioner'),
('tool_cso_energy_welder', 'cat_cso_assembly', 'Energy Welding Machine'),
('tool_cso_mat_linker', 'cat_cso_assembly', 'Material Bonding Machine'),
('tool_cso_core_installer', 'cat_cso_assembly', 'Core Installation Machine'),
('tool_cso_circuit_installer', 'cat_cso_assembly', 'Circuit Installation Machine'),
('tool_cso_rune_installer', 'cat_cso_assembly', 'Rune Installation Machine'),
('tool_cso_struct_fastener', 'cat_cso_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cso_energy_tank', 'cat_cso_energy', 'Card Soldier Energy Tank'),
('tool_cso_energy_converter', 'cat_cso_energy', 'Energy Converter Unit'),
('tool_cso_energy_controller', 'cat_cso_energy', 'Energy Controller Unit'),
('tool_cso_energy_distributor', 'cat_cso_energy', 'Energy Distribution Unit'),
('tool_cso_energy_amplifier', 'cat_cso_energy', 'Energy Amplifier Unit'),
('tool_cso_pressure_reducer', 'cat_cso_energy', 'Energy Pressure Reducer'),
('tool_cso_energy_stabilizer', 'cat_cso_energy', 'Energy Stabilizer Unit'),
('tool_cso_energy_charger', 'cat_cso_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cso_scanner', 'cat_cso_testing', 'Card Soldier Structure Scanner'),
('tool_cso_mat_analyzer', 'cat_cso_testing', 'Material Testing Analyzer'),
('tool_cso_durability_tester', 'cat_cso_testing', 'Durability Tester'),
('tool_cso_conduction_tester', 'cat_cso_testing', 'Energy Conduction Tester'),
('tool_cso_rune_tester', 'cat_cso_testing', 'Rune Structure Tester'),
('tool_cso_core_tester', 'cat_cso_testing', 'Core Operation Tester'),
('tool_cso_leak_detector', 'cat_cso_testing', 'Energy Leak Detector'),
('tool_cso_sync_tester', 'cat_cso_testing', 'Synchronization Tester'),
('tool_cso_combat_simulator', 'cat_cso_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cso_protective_coater', 'cat_cso_finishing', 'Protective Coating Machine'),
('tool_cso_finishing_polisher', 'cat_cso_finishing', 'Surface Finishing Polisher'),
('tool_cso_marking_machine', 'cat_cso_finishing', 'Marking & Stamping Machine'),
('tool_cso_sealing_machine', 'cat_cso_finishing', 'Card Soldier Sealing Machine'),
('tool_cso_synchronizer', 'cat_cso_finishing', 'Card Soldier Synchronizer Device'),
('tool_cso_packaging_machine', 'cat_cso_finishing', 'Card Soldier Packaging Machine');

-- ========================================================
-- 21. CARD SPELS
-- ========================================================

-- 1. Game Architecture (CARD_SPELLS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_spell_1', 'Crafting Card Spells', 'CRAFTING', 'CARD_SPELLS', 'Card Spell Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_csp_design', 'arch_card_spell_1', 'Design Tools'),
('cat_csp_mat_process', 'arch_card_spell_1', 'Material Processing Tools'),
('cat_csp_refining', 'arch_card_spell_1', 'Refining Tools'),
('cat_csp_machining', 'arch_card_spell_1', 'Machining Tools'),
('cat_csp_rune_engrave', 'arch_card_spell_1', 'Ancient Rune Engraving Tools'),
('cat_csp_assembly', 'arch_card_spell_1', 'Assembly Tools'),
('cat_csp_energy', 'arch_card_spell_1', 'Energy Tools'),
('cat_csp_testing', 'arch_card_spell_1', 'Testing Tools'),
('cat_csp_finishing', 'arch_card_spell_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_csp_design_table', 'cat_csp_design', 'Card Spell Design Table'),
('tool_csp_struct_board', 'cat_csp_design', 'Card Spell Structure Board'),
('tool_csp_model_projector', 'cat_csp_design', 'Card Spell Model Projector'),
('tool_csp_struct_calculator', 'cat_csp_design', 'Structure Calculator'),
('tool_csp_energy_router', 'cat_csp_design', 'Energy Routing Machine'),
('tool_csp_struct_optimizer', 'cat_csp_design', 'Structure Optimizer Machine'),
('tool_csp_simulator', 'cat_csp_design', 'Card Spell Simulator'),

-- 2. Material Processing Tools
('tool_csp_mat_table', 'cat_csp_mat_process', 'Material Processing Table'),
('tool_csp_mat_cutter', 'cat_csp_mat_process', 'Material Cutter Machine'),
('tool_csp_mat_grinder', 'cat_csp_mat_process', 'Material Grinding Machine'),
('tool_csp_mat_separator', 'cat_csp_mat_process', 'Material Separator Machine'),
('tool_csp_mat_purifier', 'cat_csp_mat_process', 'Material Purifying Machine'),
('tool_csp_mat_roaster', 'cat_csp_mat_process', 'Material Roasting Machine'),
('tool_csp_mat_cooler', 'cat_csp_mat_process', 'Material Cooling Machine'),
('tool_csp_mat_press', 'cat_csp_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_csp_refining_furnace', 'cat_csp_refining', 'Card Spell Refining Furnace'),
('tool_csp_precision_furnace', 'cat_csp_refining', 'Precision Thermal Furnace'),
('tool_csp_multi_temp_furnace', 'cat_csp_refining', 'Multi-Temperature Furnace'),
('tool_csp_forging_hammer', 'cat_csp_refining', 'Refining Forging Hammer'),
('tool_csp_forging_machine', 'cat_csp_refining', 'Card Spell Forging Machine'),
('tool_csp_refining_press', 'cat_csp_refining', 'Refining Press Machine'),
('tool_csp_quenching_machine', 'cat_csp_refining', 'Card Spell Quenching Machine'),
('tool_csp_mat_stabilizer', 'cat_csp_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_csp_lathe', 'cat_csp_machining', 'Card Spell Lathe Machine'),
('tool_csp_milling_machine', 'cat_csp_machining', 'Card Spell Milling Machine'),
('tool_csp_drilling_machine', 'cat_csp_machining', 'Card Spell Drilling Machine'),
('tool_csp_micro_cutter', 'cat_csp_machining', 'Micro Cutting Machine'),
('tool_csp_polishing_machine', 'cat_csp_machining', 'Card Spell Polishing Machine'),
('tool_csp_struct_aligner', 'cat_csp_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_csp_rune_table', 'cat_csp_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_csp_rune_pen', 'cat_csp_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_csp_rune_chisel', 'cat_csp_rune_engrave', 'Ancient Rune Chisel'),
('tool_csp_rune_mold_set', 'cat_csp_rune_engrave', 'Ancient Rune Mold Set'),
('tool_csp_rune_engraver', 'cat_csp_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_csp_micro_engraver', 'cat_csp_rune_engrave', 'Micro Engraving Machine'),
('tool_csp_internal_engraver', 'cat_csp_rune_engrave', 'Internal Engraving Machine'),
('tool_csp_rune_analyzer', 'cat_csp_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_csp_assembly_table', 'cat_csp_assembly', 'Card Spell Assembly Table'),
('tool_csp_component_positioner', 'cat_csp_assembly', 'Component Positioner'),
('tool_csp_energy_welder', 'cat_csp_assembly', 'Energy Welding Machine'),
('tool_csp_mat_linker', 'cat_csp_assembly', 'Material Bonding Machine'),
('tool_csp_core_installer', 'cat_csp_assembly', 'Core Installation Machine'),
('tool_csp_circuit_installer', 'cat_csp_assembly', 'Circuit Installation Machine'),
('tool_csp_rune_installer', 'cat_csp_assembly', 'Rune Installation Machine'),
('tool_csp_struct_fastener', 'cat_csp_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_csp_energy_tank', 'cat_csp_energy', 'Card Spell Energy Tank'),
('tool_csp_energy_converter', 'cat_csp_energy', 'Energy Converter Unit'),
('tool_csp_energy_controller', 'cat_csp_energy', 'Energy Controller Unit'),
('tool_csp_energy_distributor', 'cat_csp_energy', 'Energy Distribution Unit'),
('tool_csp_energy_amplifier', 'cat_csp_energy', 'Energy Amplifier Unit'),
('tool_csp_pressure_reducer', 'cat_csp_energy', 'Energy Pressure Reducer'),
('tool_csp_energy_stabilizer', 'cat_csp_energy', 'Energy Stabilizer Unit'),
('tool_csp_energy_charger', 'cat_csp_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_csp_scanner', 'cat_csp_testing', 'Card Spell Structure Scanner'),
('tool_csp_mat_analyzer', 'cat_csp_testing', 'Material Testing Analyzer'),
('tool_csp_durability_tester', 'cat_csp_testing', 'Durability Tester'),
('tool_csp_conduction_tester', 'cat_csp_testing', 'Energy Conduction Tester'),
('tool_csp_rune_tester', 'cat_csp_testing', 'Rune Structure Tester'),
('tool_csp_core_tester', 'cat_csp_testing', 'Core Operation Tester'),
('tool_csp_leak_detector', 'cat_csp_testing', 'Energy Leak Detector'),
('tool_csp_sync_tester', 'cat_csp_testing', 'Synchronization Tester'),
('tool_csp_combat_simulator', 'cat_csp_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_csp_protective_coater', 'cat_csp_finishing', 'Protective Coating Machine'),
('tool_csp_finishing_polisher', 'cat_csp_finishing', 'Surface Finishing Polisher'),
('tool_csp_marking_machine', 'cat_csp_finishing', 'Marking & Stamping Machine'),
('tool_csp_sealing_machine', 'cat_csp_finishing', 'Card Spell Sealing Machine'),
('tool_csp_synchronizer', 'cat_csp_finishing', 'Card Spell Synchronizer Device'),
('tool_csp_packaging_machine', 'cat_csp_finishing', 'Card Spell Packaging Machine');

-- ========================================================
-- 22. COLLABORATION EQUIPMENTS
-- ========================================================

-- 1. Game Architecture (COLLABORATION_EQUIPMENTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_collaboration_equipment_1', 'Crafting Collaboration Equipments', 'CRAFTING', 'COLLABORATION_EQUIPMENTS', 'Collaboration Equipment Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ceq_design', 'arch_collaboration_equipment_1', 'Design Tools'),
('cat_ceq_mat_process', 'arch_collaboration_equipment_1', 'Material Processing Tools'),
('cat_ceq_refining', 'arch_collaboration_equipment_1', 'Refining Tools'),
('cat_ceq_machining', 'arch_collaboration_equipment_1', 'Machining Tools'),
('cat_ceq_rune_engrave', 'arch_collaboration_equipment_1', 'Ancient Rune Engraving Tools'),
('cat_ceq_assembly', 'arch_collaboration_equipment_1', 'Assembly Tools'),
('cat_ceq_energy', 'arch_collaboration_equipment_1', 'Energy Tools'),
('cat_ceq_testing', 'arch_collaboration_equipment_1', 'Testing Tools'),
('cat_ceq_finishing', 'arch_collaboration_equipment_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_ceq_design_table', 'cat_ceq_design', 'Collaboration Equipment Design Table'),
('tool_ceq_struct_board', 'cat_ceq_design', 'Collaboration Equipment Structure Board'),
('tool_ceq_model_projector', 'cat_ceq_design', 'Collaboration Equipment Model Projector'),
('tool_ceq_struct_calculator', 'cat_ceq_design', 'Structure Calculator'),
('tool_ceq_energy_router', 'cat_ceq_design', 'Energy Routing Machine'),
('tool_ceq_struct_optimizer', 'cat_ceq_design', 'Structure Optimizer Machine'),
('tool_ceq_simulator', 'cat_ceq_design', 'Collaboration Equipment Simulator'),

-- 2. Material Processing Tools
('tool_ceq_mat_table', 'cat_ceq_mat_process', 'Material Processing Table'),
('tool_ceq_mat_cutter', 'cat_ceq_mat_process', 'Material Cutter Machine'),
('tool_ceq_mat_grinder', 'cat_ceq_mat_process', 'Material Grinding Machine'),
('tool_ceq_mat_separator', 'cat_ceq_mat_process', 'Material Separator Machine'),
('tool_ceq_mat_purifier', 'cat_ceq_mat_process', 'Material Purifying Machine'),
('tool_ceq_mat_roaster', 'cat_ceq_mat_process', 'Material Roasting Machine'),
('tool_ceq_mat_cooler', 'cat_ceq_mat_process', 'Material Cooling Machine'),
('tool_ceq_mat_press', 'cat_ceq_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_ceq_refining_furnace', 'cat_ceq_refining', 'Collaboration Equipment Refining Furnace'),
('tool_ceq_precision_furnace', 'cat_ceq_refining', 'Precision Thermal Furnace'),
('tool_ceq_multi_temp_furnace', 'cat_ceq_refining', 'Multi-Temperature Furnace'),
('tool_ceq_forging_hammer', 'cat_ceq_refining', 'Refining Forging Hammer'),
('tool_ceq_forging_machine', 'cat_ceq_refining', 'Collaboration Equipment Forging Machine'),
('tool_ceq_refining_press', 'cat_ceq_refining', 'Refining Press Machine'),
('tool_ceq_quenching_machine', 'cat_ceq_refining', 'Collaboration Equipment Quenching Machine'),
('tool_ceq_mat_stabilizer', 'cat_ceq_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_ceq_lathe', 'cat_ceq_machining', 'Collaboration Equipment Lathe Machine'),
('tool_ceq_milling_machine', 'cat_ceq_machining', 'Collaboration Equipment Milling Machine'),
('tool_ceq_drilling_machine', 'cat_ceq_machining', 'Collaboration Equipment Drilling Machine'),
('tool_ceq_micro_cutter', 'cat_ceq_machining', 'Micro Cutting Machine'),
('tool_ceq_polishing_machine', 'cat_ceq_machining', 'Collaboration Equipment Polishing Machine'),
('tool_ceq_struct_aligner', 'cat_ceq_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_ceq_rune_table', 'cat_ceq_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_ceq_rune_pen', 'cat_ceq_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_ceq_rune_chisel', 'cat_ceq_rune_engrave', 'Ancient Rune Chisel'),
('tool_ceq_rune_mold_set', 'cat_ceq_rune_engrave', 'Ancient Rune Mold Set'),
('tool_ceq_rune_engraver', 'cat_ceq_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_ceq_micro_engraver', 'cat_ceq_rune_engrave', 'Micro Engraving Machine'),
('tool_ceq_internal_engraver', 'cat_ceq_rune_engrave', 'Internal Engraving Machine'),
('tool_ceq_rune_analyzer', 'cat_ceq_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_ceq_assembly_table', 'cat_ceq_assembly', 'Collaboration Equipment Assembly Table'),
('tool_ceq_component_positioner', 'cat_ceq_assembly', 'Component Positioner'),
('tool_ceq_energy_welder', 'cat_ceq_assembly', 'Energy Welding Machine'),
('tool_ceq_mat_linker', 'cat_ceq_assembly', 'Material Bonding Machine'),
('tool_ceq_core_installer', 'cat_ceq_assembly', 'Core Installation Machine'),
('tool_ceq_circuit_installer', 'cat_ceq_assembly', 'Circuit Installation Machine'),
('tool_ceq_rune_installer', 'cat_ceq_assembly', 'Rune Installation Machine'),
('tool_ceq_struct_fastener', 'cat_ceq_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_ceq_energy_tank', 'cat_ceq_energy', 'Collaboration Equipment Energy Tank'),
('tool_ceq_energy_converter', 'cat_ceq_energy', 'Energy Converter Unit'),
('tool_ceq_energy_controller', 'cat_ceq_energy', 'Energy Controller Unit'),
('tool_ceq_energy_distributor', 'cat_ceq_energy', 'Energy Distribution Unit'),
('tool_ceq_energy_amplifier', 'cat_ceq_energy', 'Energy Amplifier Unit'),
('tool_ceq_pressure_reducer', 'cat_ceq_energy', 'Energy Pressure Reducer'),
('tool_ceq_energy_stabilizer', 'cat_ceq_energy', 'Energy Stabilizer Unit'),
('tool_ceq_energy_charger', 'cat_ceq_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_ceq_scanner', 'cat_ceq_testing', 'Collaboration Equipment Structure Scanner'),
('tool_ceq_mat_analyzer', 'cat_ceq_testing', 'Material Testing Analyzer'),
('tool_ceq_durability_tester', 'cat_ceq_testing', 'Durability Tester'),
('tool_ceq_conduction_tester', 'cat_ceq_testing', 'Energy Conduction Tester'),
('tool_ceq_rune_tester', 'cat_ceq_testing', 'Rune Structure Tester'),
('tool_ceq_core_tester', 'cat_ceq_testing', 'Core Operation Tester'),
('tool_ceq_leak_detector', 'cat_ceq_testing', 'Energy Leak Detector'),
('tool_ceq_sync_tester', 'cat_ceq_testing', 'Synchronization Tester'),
('tool_ceq_combat_simulator', 'cat_ceq_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_ceq_protective_coater', 'cat_ceq_finishing', 'Protective Coating Machine'),
('tool_ceq_finishing_polisher', 'cat_ceq_finishing', 'Surface Finishing Polisher'),
('tool_ceq_marking_machine', 'cat_ceq_finishing', 'Marking & Stamping Machine'),
('tool_ceq_sealing_machine', 'cat_ceq_finishing', 'Collaboration Equipment Sealing Machine'),
('tool_ceq_synchronizer', 'cat_ceq_finishing', 'Collaboration Equipment Synchronizer Device'),
('tool_ceq_packaging_machine', 'cat_ceq_finishing', 'Collaboration Equipment Packaging Machine');

-- ========================================================
-- 23. COLLABORATIONS
-- ========================================================

-- 1. Game Architecture (COLLABORATIONS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_collaboration_1', 'Crafting Collaborations', 'CRAFTING', 'COLLABORATIONS', 'Collaboration Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_col_design', 'arch_collaboration_1', 'Design Tools'),
('cat_col_mat_process', 'arch_collaboration_1', 'Material Processing Tools'),
('cat_col_refining', 'arch_collaboration_1', 'Refining Tools'),
('cat_col_machining', 'arch_collaboration_1', 'Machining Tools'),
('cat_col_rune_engrave', 'arch_collaboration_1', 'Ancient Rune Engraving Tools'),
('cat_col_assembly', 'arch_collaboration_1', 'Assembly Tools'),
('cat_col_energy', 'arch_collaboration_1', 'Energy Tools'),
('cat_col_testing', 'arch_collaboration_1', 'Testing Tools'),
('cat_col_finishing', 'arch_collaboration_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_col_design_table', 'cat_col_design', 'Collaboration Design Table'),
('tool_col_struct_board', 'cat_col_design', 'Collaboration Structure Board'),
('tool_col_model_projector', 'cat_col_design', 'Collaboration Model Projector'),
('tool_col_struct_calculator', 'cat_col_design', 'Structure Calculator'),
('tool_col_energy_router', 'cat_col_design', 'Energy Routing Machine'),
('tool_col_struct_optimizer', 'cat_col_design', 'Structure Optimizer Machine'),
('tool_col_simulator', 'cat_col_design', 'Collaboration Simulator'),

-- 2. Material Processing Tools
('tool_col_mat_table', 'cat_col_mat_process', 'Material Processing Table'),
('tool_col_mat_cutter', 'cat_col_mat_process', 'Material Cutter Machine'),
('tool_col_mat_grinder', 'cat_col_mat_process', 'Material Grinding Machine'),
('tool_col_mat_separator', 'cat_col_mat_process', 'Material Separator Machine'),
('tool_col_mat_purifier', 'cat_col_mat_process', 'Material Purifying Machine'),
('tool_col_mat_roaster', 'cat_col_mat_process', 'Material Roasting Machine'),
('tool_col_mat_cooler', 'cat_col_mat_process', 'Material Cooling Machine'),
('tool_col_mat_press', 'cat_col_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_col_refining_furnace', 'cat_col_refining', 'Collaboration Refining Furnace'),
('tool_col_precision_furnace', 'cat_col_refining', 'Precision Thermal Furnace'),
('tool_col_multi_temp_furnace', 'cat_col_refining', 'Multi-Temperature Furnace'),
('tool_col_forging_hammer', 'cat_col_refining', 'Refining Forging Hammer'),
('tool_col_forging_machine', 'cat_col_refining', 'Collaboration Forging Machine'),
('tool_col_refining_press', 'cat_col_refining', 'Refining Press Machine'),
('tool_col_quenching_machine', 'cat_col_refining', 'Collaboration Quenching Machine'),
('tool_col_mat_stabilizer', 'cat_col_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_col_lathe', 'cat_col_machining', 'Collaboration Lathe Machine'),
('tool_col_milling_machine', 'cat_col_machining', 'Collaboration Milling Machine'),
('tool_col_drilling_machine', 'cat_col_machining', 'Collaboration Drilling Machine'),
('tool_col_micro_cutter', 'cat_col_machining', 'Micro Cutting Machine'),
('tool_col_polishing_machine', 'cat_col_machining', 'Collaboration Polishing Machine'),
('tool_col_struct_aligner', 'cat_col_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_col_rune_table', 'cat_col_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_col_rune_pen', 'cat_col_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_col_rune_chisel', 'cat_col_rune_engrave', 'Ancient Rune Chisel'),
('tool_col_rune_mold_set', 'cat_col_rune_engrave', 'Ancient Rune Mold Set'),
('tool_col_rune_engraver', 'cat_col_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_col_micro_engraver', 'cat_col_rune_engrave', 'Micro Engraving Machine'),
('tool_col_internal_engraver', 'cat_col_rune_engrave', 'Internal Engraving Machine'),
('tool_col_rune_analyzer', 'cat_col_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_col_assembly_table', 'cat_col_assembly', 'Collaboration Assembly Table'),
('tool_col_component_positioner', 'cat_col_assembly', 'Component Positioner'),
('tool_col_energy_welder', 'cat_col_assembly', 'Energy Welding Machine'),
('tool_col_mat_linker', 'cat_col_assembly', 'Material Bonding Machine'),
('tool_col_core_installer', 'cat_col_assembly', 'Core Installation Machine'),
('tool_col_circuit_installer', 'cat_col_assembly', 'Circuit Installation Machine'),
('tool_col_rune_installer', 'cat_col_assembly', 'Rune Installation Machine'),
('tool_col_struct_fastener', 'cat_col_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_col_energy_tank', 'cat_col_energy', 'Collaboration Energy Tank'),
('tool_col_energy_converter', 'cat_col_energy', 'Energy Converter Unit'),
('tool_col_energy_controller', 'cat_col_energy', 'Energy Controller Unit'),
('tool_col_energy_distributor', 'cat_col_energy', 'Energy Distribution Unit'),
('tool_col_energy_amplifier', 'cat_col_energy', 'Energy Amplifier Unit'),
('tool_col_pressure_reducer', 'cat_col_energy', 'Energy Pressure Reducer'),
('tool_col_energy_stabilizer', 'cat_col_energy', 'Energy Stabilizer Unit'),
('tool_col_energy_charger', 'cat_col_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_col_scanner', 'cat_col_testing', 'Collaboration Structure Scanner'),
('tool_col_mat_analyzer', 'cat_col_testing', 'Material Testing Analyzer'),
('tool_col_durability_tester', 'cat_col_testing', 'Durability Tester'),
('tool_col_conduction_tester', 'cat_col_testing', 'Energy Conduction Tester'),
('tool_col_rune_tester', 'cat_col_testing', 'Rune Structure Tester'),
('tool_col_core_tester', 'cat_col_testing', 'Core Operation Tester'),
('tool_col_leak_detector', 'cat_col_testing', 'Energy Leak Detector'),
('tool_col_sync_tester', 'cat_col_testing', 'Synchronization Tester'),
('tool_col_combat_simulator', 'cat_col_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_col_protective_coater', 'cat_col_finishing', 'Protective Coating Machine'),
('tool_col_finishing_polisher', 'cat_col_finishing', 'Surface Finishing Polisher'),
('tool_col_marking_machine', 'cat_col_finishing', 'Marking & Stamping Machine'),
('tool_col_sealing_machine', 'cat_col_finishing', 'Collaboration Sealing Machine'),
('tool_col_synchronizer', 'cat_col_finishing', 'Collaboration Synchronizer Device'),
('tool_col_packaging_machine', 'cat_col_finishing', 'Collaboration Packaging Machine');

-- ========================================================
-- 24. CORES
-- ========================================================

-- 1. Game Architecture (CORES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_core_1', 'Crafting Cores', 'CRAFTING', 'CORES', 'Core Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cor_design', 'arch_core_1', 'Design Tools'),
('cat_cor_mat_process', 'arch_core_1', 'Material Processing Tools'),
('cat_cor_refining', 'arch_core_1', 'Refining Tools'),
('cat_cor_machining', 'arch_core_1', 'Machining Tools'),
('cat_cor_rune_engrave', 'arch_core_1', 'Ancient Rune Engraving Tools'),
('cat_cor_assembly', 'arch_core_1', 'Assembly Tools'),
('cat_cor_energy', 'arch_core_1', 'Energy Tools'),
('cat_cor_testing', 'arch_core_1', 'Testing Tools'),
('cat_cor_finishing', 'arch_core_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_cor_design_table', 'cat_cor_design', 'Core Design Table'),
('tool_cor_struct_board', 'cat_cor_design', 'Core Structure Board'),
('tool_cor_model_projector', 'cat_cor_design', 'Core Model Projector'),
('tool_cor_struct_calculator', 'cat_cor_design', 'Structure Calculator'),
('tool_cor_energy_router', 'cat_cor_design', 'Energy Routing Machine'),
('tool_cor_struct_optimizer', 'cat_cor_design', 'Structure Optimizer Machine'),
('tool_cor_simulator', 'cat_cor_design', 'Core Simulator'),

-- 2. Material Processing Tools
('tool_cor_mat_table', 'cat_cor_mat_process', 'Material Processing Table'),
('tool_cor_mat_cutter', 'cat_cor_mat_process', 'Material Cutter Machine'),
('tool_cor_mat_grinder', 'cat_cor_mat_process', 'Material Grinding Machine'),
('tool_cor_mat_separator', 'cat_cor_mat_process', 'Material Separator Machine'),
('tool_cor_mat_purifier', 'cat_cor_mat_process', 'Material Purifying Machine'),
('tool_cor_mat_roaster', 'cat_cor_mat_process', 'Material Roasting Machine'),
('tool_cor_mat_cooler', 'cat_cor_mat_process', 'Material Cooling Machine'),
('tool_cor_mat_press', 'cat_cor_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_cor_refining_furnace', 'cat_cor_refining', 'Core Refining Furnace'),
('tool_cor_precision_furnace', 'cat_cor_refining', 'Precision Thermal Furnace'),
('tool_cor_multi_temp_furnace', 'cat_cor_refining', 'Multi-Temperature Furnace'),
('tool_cor_forging_hammer', 'cat_cor_refining', 'Refining Forging Hammer'),
('tool_cor_forging_machine', 'cat_cor_refining', 'Core Forging Machine'),
('tool_cor_refining_press', 'cat_cor_refining', 'Refining Press Machine'),
('tool_cor_quenching_machine', 'cat_cor_refining', 'Core Quenching Machine'),
('tool_cor_mat_stabilizer', 'cat_cor_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_cor_lathe', 'cat_cor_machining', 'Core Lathe Machine'),
('tool_cor_milling_machine', 'cat_cor_machining', 'Core Milling Machine'),
('tool_cor_drilling_machine', 'cat_cor_machining', 'Core Drilling Machine'),
('tool_cor_micro_cutter', 'cat_cor_machining', 'Micro Cutting Machine'),
('tool_cor_polishing_machine', 'cat_cor_machining', 'Core Polishing Machine'),
('tool_cor_struct_aligner', 'cat_cor_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_cor_rune_table', 'cat_cor_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_cor_rune_pen', 'cat_cor_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_cor_rune_chisel', 'cat_cor_rune_engrave', 'Ancient Rune Chisel'),
('tool_cor_rune_mold_set', 'cat_cor_rune_engrave', 'Ancient Rune Mold Set'),
('tool_cor_rune_engraver', 'cat_cor_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_cor_micro_engraver', 'cat_cor_rune_engrave', 'Micro Engraving Machine'),
('tool_cor_internal_engraver', 'cat_cor_rune_engrave', 'Internal Engraving Machine'),
('tool_cor_rune_analyzer', 'cat_cor_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_cor_assembly_table', 'cat_cor_assembly', 'Core Assembly Table'),
('tool_cor_component_positioner', 'cat_cor_assembly', 'Component Positioner'),
('tool_cor_energy_welder', 'cat_cor_assembly', 'Energy Welding Machine'),
('tool_cor_mat_linker', 'cat_cor_assembly', 'Material Bonding Machine'),
('tool_cor_core_installer', 'cat_cor_assembly', 'Core Installation Machine'),
('tool_cor_circuit_installer', 'cat_cor_assembly', 'Circuit Installation Machine'),
('tool_cor_rune_installer', 'cat_cor_assembly', 'Rune Installation Machine'),
('tool_cor_struct_fastener', 'cat_cor_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_cor_energy_tank', 'cat_cor_energy', 'Core Energy Tank'),
('tool_cor_energy_converter', 'cat_cor_energy', 'Energy Converter Unit'),
('tool_cor_energy_controller', 'cat_cor_energy', 'Energy Controller Unit'),
('tool_cor_energy_distributor', 'cat_cor_energy', 'Energy Distribution Unit'),
('tool_cor_energy_amplifier', 'cat_cor_energy', 'Energy Amplifier Unit'),
('tool_cor_pressure_reducer', 'cat_cor_energy', 'Energy Pressure Reducer'),
('tool_cor_energy_stabilizer', 'cat_cor_energy', 'Energy Stabilizer Unit'),
('tool_cor_energy_charger', 'cat_cor_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_cor_scanner', 'cat_cor_testing', 'Core Structure Scanner'),
('tool_cor_mat_analyzer', 'cat_cor_testing', 'Material Testing Analyzer'),
('tool_cor_durability_tester', 'cat_cor_testing', 'Durability Tester'),
('tool_cor_conduction_tester', 'cat_cor_testing', 'Energy Conduction Tester'),
('tool_cor_rune_tester', 'cat_cor_testing', 'Rune Structure Tester'),
('tool_cor_core_tester', 'cat_cor_testing', 'Core Operation Tester'),
('tool_cor_leak_detector', 'cat_cor_testing', 'Energy Leak Detector'),
('tool_cor_sync_tester', 'cat_cor_testing', 'Synchronization Tester'),
('tool_cor_combat_simulator', 'cat_cor_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_cor_protective_coater', 'cat_cor_finishing', 'Protective Coating Machine'),
('tool_cor_finishing_polisher', 'cat_cor_finishing', 'Surface Finishing Polisher'),
('tool_cor_marking_machine', 'cat_cor_finishing', 'Marking & Stamping Machine'),
('tool_cor_sealing_machine', 'cat_cor_finishing', 'Core Sealing Machine'),
('tool_cor_synchronizer', 'cat_cor_finishing', 'Core Synchronizer Device'),
('tool_cor_packaging_machine', 'cat_cor_finishing', 'Core Packaging Machine');

-- ========================================================
-- 25. EMOJIS
-- ========================================================

-- 1. Game Architecture (EMOJIS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_emoji_1', 'Crafting Emojis', 'CRAFTING', 'EMOJIS', 'Emoji Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_emo_design', 'arch_emoji_1', 'Design Tools'),
('cat_emo_mat_process', 'arch_emoji_1', 'Material Processing Tools'),
('cat_emo_refining', 'arch_emoji_1', 'Refining Tools'),
('cat_emo_machining', 'arch_emoji_1', 'Machining Tools'),
('cat_emo_rune_engrave', 'arch_emoji_1', 'Ancient Rune Engraving Tools'),
('cat_emo_assembly', 'arch_emoji_1', 'Assembly Tools'),
('cat_emo_energy', 'arch_emoji_1', 'Energy Tools'),
('cat_emo_testing', 'arch_emoji_1', 'Testing Tools'),
('cat_emo_finishing', 'arch_emoji_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_emo_design_table', 'cat_emo_design', 'Emoji Design Table'),
('tool_emo_struct_board', 'cat_emo_design', 'Emoji Structure Board'),
('tool_emo_model_projector', 'cat_emo_design', 'Emoji Model Projector'),
('tool_emo_struct_calculator', 'cat_emo_design', 'Structure Calculator'),
('tool_emo_energy_router', 'cat_emo_design', 'Energy Routing Machine'),
('tool_emo_struct_optimizer', 'cat_emo_design', 'Structure Optimizer Machine'),
('tool_emo_simulator', 'cat_emo_design', 'Emoji Simulator'),

-- 2. Material Processing Tools
('tool_emo_mat_table', 'cat_emo_mat_process', 'Material Processing Table'),
('tool_emo_mat_cutter', 'cat_emo_mat_process', 'Material Cutter Machine'),
('tool_emo_mat_grinder', 'cat_emo_mat_process', 'Material Grinding Machine'),
('tool_emo_mat_separator', 'cat_emo_mat_process', 'Material Separator Machine'),
('tool_emo_mat_purifier', 'cat_emo_mat_process', 'Material Purifying Machine'),
('tool_emo_mat_roaster', 'cat_emo_mat_process', 'Material Roasting Machine'),
('tool_emo_mat_cooler', 'cat_emo_mat_process', 'Material Cooling Machine'),
('tool_emo_mat_press', 'cat_emo_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_emo_refining_furnace', 'cat_emo_refining', 'Emoji Refining Furnace'),
('tool_emo_precision_furnace', 'cat_emo_refining', 'Precision Thermal Furnace'),
('tool_emo_multi_temp_furnace', 'cat_emo_refining', 'Multi-Temperature Furnace'),
('tool_emo_forging_hammer', 'cat_emo_refining', 'Refining Forging Hammer'),
('tool_emo_forging_machine', 'cat_emo_refining', 'Emoji Forging Machine'),
('tool_emo_refining_press', 'cat_emo_refining', 'Refining Press Machine'),
('tool_emo_quenching_machine', 'cat_emo_refining', 'Emoji Quenching Machine'),
('tool_emo_mat_stabilizer', 'cat_emo_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_emo_lathe', 'cat_emo_machining', 'Emoji Lathe Machine'),
('tool_emo_milling_machine', 'cat_emo_machining', 'Emoji Milling Machine'),
('tool_emo_drilling_machine', 'cat_emo_machining', 'Emoji Drilling Machine'),
('tool_emo_micro_cutter', 'cat_emo_machining', 'Micro Cutting Machine'),
('tool_emo_polishing_machine', 'cat_emo_machining', 'Emoji Polishing Machine'),
('tool_emo_struct_aligner', 'cat_emo_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_emo_rune_table', 'cat_emo_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_emo_rune_pen', 'cat_emo_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_emo_rune_chisel', 'cat_emo_rune_engrave', 'Ancient Rune Chisel'),
('tool_emo_rune_mold_set', 'cat_emo_rune_engrave', 'Ancient Rune Mold Set'),
('tool_emo_rune_engraver', 'cat_emo_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_emo_micro_engraver', 'cat_emo_rune_engrave', 'Micro Engraving Machine'),
('tool_emo_internal_engraver', 'cat_emo_rune_engrave', 'Internal Engraving Machine'),
('tool_emo_rune_analyzer', 'cat_emo_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_emo_assembly_table', 'cat_emo_assembly', 'Emoji Assembly Table'),
('tool_emo_component_positioner', 'cat_emo_assembly', 'Component Positioner'),
('tool_emo_energy_welder', 'cat_emo_assembly', 'Energy Welding Machine'),
('tool_emo_mat_linker', 'cat_emo_assembly', 'Material Bonding Machine'),
('tool_emo_core_installer', 'cat_emo_assembly', 'Core Installation Machine'),
('tool_emo_circuit_installer', 'cat_emo_assembly', 'Circuit Installation Machine'),
('tool_emo_rune_installer', 'cat_emo_assembly', 'Rune Installation Machine'),
('tool_emo_struct_fastener', 'cat_emo_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_emo_energy_tank', 'cat_emo_energy', 'Emoji Energy Tank'),
('tool_emo_energy_converter', 'cat_emo_energy', 'Energy Converter Unit'),
('tool_emo_energy_controller', 'cat_emo_energy', 'Energy Controller Unit'),
('tool_emo_energy_distributor', 'cat_emo_energy', 'Energy Distribution Unit'),
('tool_emo_energy_amplifier', 'cat_emo_energy', 'Energy Amplifier Unit'),
('tool_emo_pressure_reducer', 'cat_emo_energy', 'Energy Pressure Reducer'),
('tool_emo_energy_stabilizer', 'cat_emo_energy', 'Energy Stabilizer Unit'),
('tool_emo_energy_charger', 'cat_emo_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_emo_scanner', 'cat_emo_testing', 'Emoji Structure Scanner'),
('tool_emo_mat_analyzer', 'cat_emo_testing', 'Material Testing Analyzer'),
('tool_emo_durability_tester', 'cat_emo_testing', 'Durability Tester'),
('tool_emo_conduction_tester', 'cat_emo_testing', 'Energy Conduction Tester'),
('tool_emo_rune_tester', 'cat_emo_testing', 'Rune Structure Tester'),
('tool_emo_core_tester', 'cat_emo_testing', 'Core Operation Tester'),
('tool_emo_leak_detector', 'cat_emo_testing', 'Energy Leak Detector'),
('tool_emo_sync_tester', 'cat_emo_testing', 'Synchronization Tester'),
('tool_emo_combat_simulator', 'cat_emo_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_emo_protective_coater', 'cat_emo_finishing', 'Protective Coating Machine'),
('tool_emo_finishing_polisher', 'cat_emo_finishing', 'Surface Finishing Polisher'),
('tool_emo_marking_machine', 'cat_emo_finishing', 'Marking & Stamping Machine'),
('tool_emo_sealing_machine', 'cat_emo_finishing', 'Emoji Sealing Machine'),
('tool_emo_synchronizer', 'cat_emo_finishing', 'Emoji Synchronizer Device'),
('tool_emo_packaging_machine', 'cat_emo_finishing', 'Emoji Packaging Machine');

-- ========================================================
-- 26. EQUIPMENTS
-- ========================================================

-- 1. Game Architecture (EQUIPMENTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_equipment_1', 'Crafting Equipments', 'CRAFTING', 'EQUIPMENTS', 'Equipment and Artifact Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_equ_design', 'arch_equipment_1', 'Design Tools'),
('cat_equ_mat_process', 'arch_equipment_1', 'Material Processing Tools'),
('cat_equ_refining', 'arch_equipment_1', 'Refining Tools'),
('cat_equ_machining', 'arch_equipment_1', 'Machining Tools'),
('cat_equ_rune_engrave', 'arch_equipment_1', 'Ancient Rune Engraving Tools'),
('cat_equ_assembly', 'arch_equipment_1', 'Assembly Tools'),
('cat_equ_energy', 'arch_equipment_1', 'Energy Tools'),
('cat_equ_testing', 'arch_equipment_1', 'Testing Tools'),
('cat_equ_finishing', 'arch_equipment_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_equ_design_table', 'cat_equ_design', 'Equipment Design Table'),
('tool_equ_struct_board', 'cat_equ_design', 'Equipment Structure Board'),
('tool_equ_model_projector', 'cat_equ_design', 'Equipment Model Projector'),
('tool_equ_struct_calculator', 'cat_equ_design', 'Structure Calculator'),
('tool_equ_energy_router', 'cat_equ_design', 'Energy Routing Machine'),
('tool_equ_struct_optimizer', 'cat_equ_design', 'Structure Optimizer Machine'),
('tool_equ_simulator', 'cat_equ_design', 'Equipment Simulator'),

-- 2. Material Processing Tools
('tool_equ_mat_table', 'cat_equ_mat_process', 'Material Processing Table'),
('tool_equ_mat_cutter', 'cat_equ_mat_process', 'Material Cutter Machine'),
('tool_equ_mat_grinder', 'cat_equ_mat_process', 'Material Grinding Machine'),
('tool_equ_mat_separator', 'cat_equ_mat_process', 'Material Separator Machine'),
('tool_equ_mat_purifier', 'cat_equ_mat_process', 'Material Purifying Machine'),
('tool_equ_mat_roaster', 'cat_equ_mat_process', 'Material Roasting Machine'),
('tool_equ_mat_cooler', 'cat_equ_mat_process', 'Material Cooling Machine'),
('tool_equ_mat_press', 'cat_equ_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_equ_refining_furnace', 'cat_equ_refining', 'Equipment Refining Furnace'),
('tool_equ_precision_furnace', 'cat_equ_refining', 'Precision Thermal Furnace'),
('tool_equ_multi_temp_furnace', 'cat_equ_refining', 'Multi-Temperature Furnace'),
('tool_equ_forging_hammer', 'cat_equ_refining', 'Refining Forging Hammer'),
('tool_equ_forging_machine', 'cat_equ_refining', 'Equipment Forging Machine'),
('tool_equ_refining_press', 'cat_equ_refining', 'Refining Press Machine'),
('tool_equ_quenching_machine', 'cat_equ_refining', 'Equipment Quenching Machine'),
('tool_equ_mat_stabilizer', 'cat_equ_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_equ_lathe', 'cat_equ_machining', 'Equipment Lathe Machine'),
('tool_equ_milling_machine', 'cat_equ_machining', 'Equipment Milling Machine'),
('tool_equ_drilling_machine', 'cat_equ_machining', 'Equipment Drilling Machine'),
('tool_equ_micro_cutter', 'cat_equ_machining', 'Micro Cutting Machine'),
('tool_equ_polishing_machine', 'cat_equ_machining', 'Equipment Polishing Machine'),
('tool_equ_struct_aligner', 'cat_equ_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_equ_rune_table', 'cat_equ_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_equ_rune_pen', 'cat_equ_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_equ_rune_chisel', 'cat_equ_rune_engrave', 'Ancient Rune Chisel'),
('tool_equ_rune_mold_set', 'cat_equ_rune_engrave', 'Ancient Rune Mold Set'),
('tool_equ_rune_engraver', 'cat_equ_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_equ_micro_engraver', 'cat_equ_rune_engrave', 'Micro Engraving Machine'),
('tool_equ_internal_engraver', 'cat_equ_rune_engrave', 'Internal Engraving Machine'),
('tool_equ_rune_analyzer', 'cat_equ_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_equ_assembly_table', 'cat_equ_assembly', 'Equipment Assembly Table'),
('tool_equ_component_positioner', 'cat_equ_assembly', 'Component Positioner'),
('tool_equ_energy_welder', 'cat_equ_assembly', 'Energy Welding Machine'),
('tool_equ_mat_linker', 'cat_equ_assembly', 'Material Bonding Machine'),
('tool_equ_core_installer', 'cat_equ_assembly', 'Core Installation Machine'),
('tool_equ_circuit_installer', 'cat_equ_assembly', 'Circuit Installation Machine'),
('tool_equ_rune_installer', 'cat_equ_assembly', 'Rune Installation Machine'),
('tool_equ_struct_fastener', 'cat_equ_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_equ_energy_tank', 'cat_equ_energy', 'Equipment Energy Tank'),
('tool_equ_energy_converter', 'cat_equ_energy', 'Energy Converter Unit'),
('tool_equ_energy_controller', 'cat_equ_energy', 'Energy Controller Unit'),
('tool_equ_energy_distributor', 'cat_equ_energy', 'Energy Distribution Unit'),
('tool_equ_energy_amplifier', 'cat_equ_energy', 'Energy Amplifier Unit'),
('tool_equ_pressure_reducer', 'cat_equ_energy', 'Energy Pressure Reducer'),
('tool_equ_energy_stabilizer', 'cat_equ_energy', 'Energy Stabilizer Unit'),
('tool_equ_energy_charger', 'cat_equ_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_equ_scanner', 'cat_equ_testing', 'Equipment Structure Scanner'),
('tool_equ_mat_analyzer', 'cat_equ_testing', 'Material Testing Analyzer'),
('tool_equ_durability_tester', 'cat_equ_testing', 'Durability Tester'),
('tool_equ_conduction_tester', 'cat_equ_testing', 'Energy Conduction Tester'),
('tool_equ_rune_tester', 'cat_equ_testing', 'Rune Structure Tester'),
('tool_equ_core_tester', 'cat_equ_testing', 'Core Operation Tester'),
('tool_equ_leak_detector', 'cat_equ_testing', 'Energy Leak Detector'),
('tool_equ_sync_tester', 'cat_equ_testing', 'Synchronization Tester'),
('tool_equ_combat_simulator', 'cat_equ_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_equ_protective_coater', 'cat_equ_finishing', 'Protective Coating Machine'),
('tool_equ_finishing_polisher', 'cat_equ_finishing', 'Surface Finishing Polisher'),
('tool_equ_marking_machine', 'cat_equ_finishing', 'Marking & Stamping Machine'),
('tool_equ_sealing_machine', 'cat_equ_finishing', 'Equipment Sealing Machine'),
('tool_equ_synchronizer', 'cat_equ_finishing', 'Equipment Synchronizer Device'),
('tool_equ_packaging_machine', 'cat_equ_finishing', 'Equipment Packaging Machine');

-- ========================================================
-- 27. FASHIONS
-- ========================================================

-- 1. Game Architecture (FASHIONS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_fashion_1', 'Crafting Fashions', 'CRAFTING', 'FASHIONS', 'Fashion Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_fas_design', 'arch_fashion_1', 'Design Tools'),
('cat_fas_mat_process', 'arch_fashion_1', 'Material Processing Tools'),
('cat_fas_refining', 'arch_fashion_1', 'Refining Tools'),
('cat_fas_machining', 'arch_fashion_1', 'Machining Tools'),
('cat_fas_rune_engrave', 'arch_fashion_1', 'Ancient Rune Engraving Tools'),
('cat_fas_assembly', 'arch_fashion_1', 'Assembly Tools'),
('cat_fas_energy', 'arch_fashion_1', 'Energy Tools'),
('cat_fas_testing', 'arch_fashion_1', 'Testing Tools'),
('cat_fas_finishing', 'arch_fashion_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_fas_design_table', 'cat_fas_design', 'Fashion Design Table'),
('tool_fas_struct_board', 'cat_fas_design', 'Fashion Structure Board'),
('tool_fas_model_projector', 'cat_fas_design', 'Fashion Model Projector'),
('tool_fas_struct_calculator', 'cat_fas_design', 'Structure Calculator'),
('tool_fas_energy_router', 'cat_fas_design', 'Energy Routing Machine'),
('tool_fas_struct_optimizer', 'cat_fas_design', 'Structure Optimizer Machine'),
('tool_fas_simulator', 'cat_fas_design', 'Fashion Simulator'),

-- 2. Material Processing Tools
('tool_fas_mat_table', 'cat_fas_mat_process', 'Material Processing Table'),
('tool_fas_mat_cutter', 'cat_fas_mat_process', 'Material Cutter Machine'),
('tool_fas_mat_grinder', 'cat_fas_mat_process', 'Material Grinding Machine'),
('tool_fas_mat_separator', 'cat_fas_mat_process', 'Material Separator Machine'),
('tool_fas_mat_purifier', 'cat_fas_mat_process', 'Material Purifying Machine'),
('tool_fas_mat_roaster', 'cat_fas_mat_process', 'Material Roasting Machine'),
('tool_fas_mat_cooler', 'cat_fas_mat_process', 'Material Cooling Machine'),
('tool_fas_mat_press', 'cat_fas_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_fas_refining_furnace', 'cat_fas_refining', 'Fashion Refining Furnace'),
('tool_fas_precision_furnace', 'cat_fas_refining', 'Precision Thermal Furnace'),
('tool_fas_multi_temp_furnace', 'cat_fas_refining', 'Multi-Temperature Furnace'),
('tool_fas_forging_hammer', 'cat_fas_refining', 'Refining Forging Hammer'),
('tool_fas_forging_machine', 'cat_fas_refining', 'Fashion Forging Machine'),
('tool_fas_refining_press', 'cat_fas_refining', 'Refining Press Machine'),
('tool_fas_quenching_machine', 'cat_fas_refining', 'Fashion Quenching Machine'),
('tool_fas_mat_stabilizer', 'cat_fas_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_fas_lathe', 'cat_fas_machining', 'Fashion Lathe Machine'),
('tool_fas_milling_machine', 'cat_fas_machining', 'Fashion Milling Machine'),
('tool_fas_drilling_machine', 'cat_fas_machining', 'Fashion Drilling Machine'),
('tool_fas_micro_cutter', 'cat_fas_machining', 'Micro Cutting Machine'),
('tool_fas_polishing_machine', 'cat_fas_machining', 'Fashion Polishing Machine'),
('tool_fas_struct_aligner', 'cat_fas_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_fas_rune_table', 'cat_fas_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_fas_rune_pen', 'cat_fas_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_fas_rune_chisel', 'cat_fas_rune_engrave', 'Ancient Rune Chisel'),
('tool_fas_rune_mold_set', 'cat_fas_rune_engrave', 'Ancient Rune Mold Set'),
('tool_fas_rune_engraver', 'cat_fas_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_fas_micro_engraver', 'cat_fas_rune_engrave', 'Micro Engraving Machine'),
('tool_fas_internal_engraver', 'cat_fas_rune_engrave', 'Internal Engraving Machine'),
('tool_fas_rune_analyzer', 'cat_fas_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_fas_assembly_table', 'cat_fas_assembly', 'Fashion Assembly Table'),
('tool_fas_component_positioner', 'cat_fas_assembly', 'Component Positioner'),
('tool_fas_energy_welder', 'cat_fas_assembly', 'Energy Welding Machine'),
('tool_fas_mat_linker', 'cat_fas_assembly', 'Material Bonding Machine'),
('tool_fas_core_installer', 'cat_fas_assembly', 'Core Installation Machine'),
('tool_fas_circuit_installer', 'cat_fas_assembly', 'Circuit Installation Machine'),
('tool_fas_rune_installer', 'cat_fas_assembly', 'Rune Installation Machine'),
('tool_fas_struct_fastener', 'cat_fas_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_fas_energy_tank', 'cat_fas_energy', 'Fashion Energy Tank'),
('tool_fas_energy_converter', 'cat_fas_energy', 'Energy Converter Unit'),
('tool_fas_energy_controller', 'cat_fas_energy', 'Energy Controller Unit'),
('tool_fas_energy_distributor', 'cat_fas_energy', 'Energy Distribution Unit'),
('tool_fas_energy_amplifier', 'cat_fas_energy', 'Energy Amplifier Unit'),
('tool_fas_pressure_reducer', 'cat_fas_energy', 'Energy Pressure Reducer'),
('tool_fas_energy_stabilizer', 'cat_fas_energy', 'Energy Stabilizer Unit'),
('tool_fas_energy_charger', 'cat_fas_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_fas_scanner', 'cat_fas_testing', 'Fashion Structure Scanner'),
('tool_fas_mat_analyzer', 'cat_fas_testing', 'Material Testing Analyzer'),
('tool_fas_durability_tester', 'cat_fas_testing', 'Durability Tester'),
('tool_fas_conduction_tester', 'cat_fas_testing', 'Energy Conduction Tester'),
('tool_fas_rune_tester', 'cat_fas_testing', 'Rune Structure Tester'),
('tool_fas_core_tester', 'cat_fas_testing', 'Core Operation Tester'),
('tool_fas_leak_detector', 'cat_fas_testing', 'Energy Leak Detector'),
('tool_fas_sync_tester', 'cat_fas_testing', 'Synchronization Tester'),
('tool_fas_combat_simulator', 'cat_fas_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_fas_protective_coater', 'cat_fas_finishing', 'Protective Coating Machine'),
('tool_fas_finishing_polisher', 'cat_fas_finishing', 'Surface Finishing Polisher'),
('tool_fas_marking_machine', 'cat_fas_finishing', 'Marking & Stamping Machine'),
('tool_fas_sealing_machine', 'cat_fas_finishing', 'Fashion Sealing Machine'),
('tool_fas_synchronizer', 'cat_fas_finishing', 'Fashion Synchronizer Device'),
('tool_fas_packaging_machine', 'cat_fas_finishing', 'Fashion Packaging Machine');

-- ========================================================
-- 28. FOODS
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_food_1', 'Crafting Foods', 'CRAFTING', 'FOODS', 'Food and Drink Production Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_foo_prep', 'arch_food_1', 'Preparation Tools'),
('cat_foo_refine', 'arch_food_1', 'Refining Tools'),
('cat_foo_temp', 'arch_food_1', 'Thermal Control Tools'),
('cat_foo_press', 'arch_food_1', 'Pressure Tools'),
('cat_foo_rune', 'arch_food_1', 'Ancient Rune Tools'),
('cat_foo_energy', 'arch_food_1', 'Energy Tools'),
('cat_foo_form', 'arch_food_1', 'Pill Formation Tools'),
('cat_foo_inspect', 'arch_food_1', 'Inspection Tools'),
('cat_foo_finish', 'arch_food_1', 'Finishing Tools');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Preparation Tools
('tool_foo_craft_table', 'cat_foo_prep', 'Food Crafting Table'),
('tool_foo_herb_tray', 'cat_foo_prep', 'Ingredient Sorting Tray'),
('tool_foo_herb_scale', 'cat_foo_prep', 'Ingredient Measuring Scale'),
('tool_foo_herb_glass', 'cat_foo_prep', 'Ingredient Magnifying Glass'),
('tool_foo_herb_analyzer', 'cat_foo_prep', 'Ingredient Analyzer'),
('tool_foo_property_sorter', 'cat_foo_prep', 'Food Property Sorter'),

-- 2. Refining Tools
('tool_foo_grinder', 'cat_foo_refine', 'Ingredient Grinder'),
('tool_foo_cutter', 'cat_foo_refine', 'Ingredient Cutter'),
('tool_foo_dryer', 'cat_foo_refine', 'Ingredient Dryer'),
('tool_foo_extractor', 'cat_foo_refine', 'Flavor Extractor'),
('tool_foo_filter', 'cat_foo_refine', 'Food Filter'),
('tool_foo_concentrator', 'cat_foo_refine', 'Flavor Concentrator'),
('tool_foo_refiner', 'cat_foo_refine', 'Liquid Refiner'),
('tool_foo_separator', 'cat_foo_refine', 'Liquid Separator'),

-- 3. Thermal Control Tools
('tool_foo_furnace', 'cat_foo_temp', 'Brewing Furnace'),
('tool_foo_precision_furnace', 'cat_foo_temp', 'Precision Thermal Heater'),
('tool_foo_multizone_furnace', 'cat_foo_temp', 'Multi-Zone Thermal Heater'),
('tool_foo_temp_controller', 'cat_foo_temp', 'Thermal Controller'),
('tool_foo_temp_monitor', 'cat_foo_temp', 'Thermal Monitor'),
('tool_foo_temp_stabilizer', 'cat_foo_temp', 'Thermal Stabilizer'),

-- 4. Pressure Tools
('tool_foo_press_chamber', 'cat_foo_press', 'Pressurized Brewing Chamber'),
('tool_foo_booster', 'cat_foo_press', 'Pressure Booster'),
('tool_foo_reducer', 'cat_foo_press', 'Pressure Reducer'),
('tool_foo_press_stabilizer', 'cat_foo_press', 'Pressure Stabilizer'),
('tool_foo_press_gauge', 'cat_foo_press', 'Food Pressure Gauge'),

-- 5. Ancient Rune Tools
('tool_foo_rune_engraver', 'cat_foo_rune', 'Property Rune Engraving Table'),
('tool_foo_rune_pen', 'cat_foo_rune', 'Food Rune Pen'),
('tool_foo_rune_machine', 'cat_foo_rune', 'Automated Rune Engraver'),
('tool_foo_micro_rune_machine', 'cat_foo_rune', 'Micro-Rune Engraver'),
('tool_foo_rune_analyzer', 'cat_foo_rune', 'Rune Analyzer'),
('tool_foo_rune_synchronizer', 'cat_foo_rune', 'Rune Synchronizer'),

-- 6. Energy Tools
('tool_foo_energy_container', 'cat_foo_energy', 'Food Energy Container'),
('tool_foo_energy_converter', 'cat_foo_energy', 'Energy Converter'),
('tool_foo_energy_controller', 'cat_foo_energy', 'Energy Controller'),
('tool_foo_energy_distributor', 'cat_foo_energy', 'Energy Distributor'),
('tool_foo_energy_stabilizer', 'cat_foo_energy', 'Energy Stabilizer'),
('tool_foo_energy_meter', 'cat_foo_energy', 'Energy Meter'),
('tool_foo_property_activator', 'cat_foo_energy', 'Property Activator'),

-- 7. Pill Formation Tools
('tool_foo_pill_former', 'cat_foo_form', 'Food Formation Machine'),
('tool_foo_property_compressor', 'cat_foo_form', 'Liquid Compressor'),
('tool_foo_pill_shaper', 'cat_foo_form', 'Food Shaper'),
('tool_foo_cor_maker', 'cat_foo_form', 'Food Core Injector'),
('tool_foo_homogenizer', 'cat_foo_form', 'Liquid Homogenizer'),
('tool_foo_pill_stabilizer', 'cat_foo_form', 'Food Structure Stabilizer'),

-- 8. Inspection Tools
('tool_foo_pill_scanner', 'cat_foo_inspect', 'Food Structure Scanner'),
('tool_foo_component_analyzer', 'cat_foo_inspect', 'Component Analyzer'),
('tool_foo_potency_meter', 'cat_foo_inspect', 'Potency Meter'),
('tool_foo_purity_meter', 'cat_foo_inspect', 'Purity Meter'),
('tool_foo_stability_tester', 'cat_foo_inspect', 'Stability Tester'),
('tool_foo_compatibility_tester', 'cat_foo_inspect', 'Compatibility Tester'),
('tool_foo_absorption_simulator', 'cat_foo_inspect', 'Absorption Simulator'),
('tool_foo_release_simulator', 'cat_foo_inspect', 'Release Rate Simulator'),

-- 9. Finishing Tools
('tool_foo_coater', 'cat_foo_finish', 'Food Coating Machine'),
('tool_foo_rune_coater', 'cat_foo_finish', 'Rune Coating Machine'),
('tool_foo_sealer', 'cat_foo_finish', 'Food Sealer'),
('tool_foo_marker', 'cat_foo_finish', 'Food Marking Machine'),
('tool_foo_packager', 'cat_foo_finish', 'Food Packaging Machine');

-- ========================================================
-- 29. FORGES
-- ========================================================

-- 1. Game Architecture (FORGES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_forge_1', 'Crafting Forges', 'CRAFTING', 'FORGES', 'Forge Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_for_design', 'arch_forge_1', 'Design Tools'),
('cat_for_mat_process', 'arch_forge_1', 'Material Processing Tools'),
('cat_for_refining', 'arch_forge_1', 'Refining Tools'),
('cat_for_machining', 'arch_forge_1', 'Machining Tools'),
('cat_for_rune_engrave', 'arch_forge_1', 'Ancient Rune Engraving Tools'),
('cat_for_assembly', 'arch_forge_1', 'Assembly Tools'),
('cat_for_energy', 'arch_forge_1', 'Energy Tools'),
('cat_for_testing', 'arch_forge_1', 'Testing Tools'),
('cat_for_finishing', 'arch_forge_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_for_design_table', 'cat_for_design', 'Forge Design Table'),
('tool_for_struct_board', 'cat_for_design', 'Forge Structure Board'),
('tool_for_model_projector', 'cat_for_design', 'Forge Model Projector'),
('tool_for_struct_calculator', 'cat_for_design', 'Structure Calculator'),
('tool_for_energy_router', 'cat_for_design', 'Energy Routing Machine'),
('tool_for_struct_optimizer', 'cat_for_design', 'Structure Optimizer Machine'),
('tool_for_simulator', 'cat_for_design', 'Forge Simulator'),

-- 2. Material Processing Tools
('tool_for_mat_table', 'cat_for_mat_process', 'Material Processing Table'),
('tool_for_mat_cutter', 'cat_for_mat_process', 'Material Cutter Machine'),
('tool_for_mat_grinder', 'cat_for_mat_process', 'Material Grinding Machine'),
('tool_for_mat_separator', 'cat_for_mat_process', 'Material Separator Machine'),
('tool_for_mat_purifier', 'cat_for_mat_process', 'Material Purifying Machine'),
('tool_for_mat_roaster', 'cat_for_mat_process', 'Material Roasting Machine'),
('tool_for_mat_cooler', 'cat_for_mat_process', 'Material Cooling Machine'),
('tool_for_mat_press', 'cat_for_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_for_refining_furnace', 'cat_for_refining', 'Forge Refining Furnace'),
('tool_for_precision_furnace', 'cat_for_refining', 'Precision Thermal Furnace'),
('tool_for_multi_temp_furnace', 'cat_for_refining', 'Multi-Temperature Furnace'),
('tool_for_forging_hammer', 'cat_for_refining', 'Refining Forging Hammer'),
('tool_for_forging_machine', 'cat_for_refining', 'Forge Forging Machine'),
('tool_for_refining_press', 'cat_for_refining', 'Refining Press Machine'),
('tool_for_quenching_machine', 'cat_for_refining', 'Forge Quenching Machine'),
('tool_for_mat_stabilizer', 'cat_for_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_for_lathe', 'cat_for_machining', 'Forge Lathe Machine'),
('tool_for_milling_machine', 'cat_for_machining', 'Forge Milling Machine'),
('tool_for_drilling_machine', 'cat_for_machining', 'Forge Drilling Machine'),
('tool_for_micro_cutter', 'cat_for_machining', 'Micro Cutting Machine'),
('tool_for_polishing_machine', 'cat_for_machining', 'Forge Polishing Machine'),
('tool_for_struct_aligner', 'cat_for_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_for_rune_table', 'cat_for_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_for_rune_pen', 'cat_for_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_for_rune_chisel', 'cat_for_rune_engrave', 'Ancient Rune Chisel'),
('tool_for_rune_mold_set', 'cat_for_rune_engrave', 'Ancient Rune Mold Set'),
('tool_for_rune_engraver', 'cat_for_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_for_micro_engraver', 'cat_for_rune_engrave', 'Micro Engraving Machine'),
('tool_for_internal_engraver', 'cat_for_rune_engrave', 'Internal Engraving Machine'),
('tool_for_rune_analyzer', 'cat_for_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_for_assembly_table', 'cat_for_assembly', 'Forge Assembly Table'),
('tool_for_component_positioner', 'cat_for_assembly', 'Component Positioner'),
('tool_for_energy_welder', 'cat_for_assembly', 'Energy Welding Machine'),
('tool_for_mat_linker', 'cat_for_assembly', 'Material Bonding Machine'),
('tool_for_core_installer', 'cat_for_assembly', 'Core Installation Machine'),
('tool_for_circuit_installer', 'cat_for_assembly', 'Circuit Installation Machine'),
('tool_for_rune_installer', 'cat_for_assembly', 'Rune Installation Machine'),
('tool_for_struct_fastener', 'cat_for_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_for_energy_tank', 'cat_for_energy', 'Forge Energy Tank'),
('tool_for_energy_converter', 'cat_for_energy', 'Energy Converter Unit'),
('tool_for_energy_controller', 'cat_for_energy', 'Energy Controller Unit'),
('tool_for_energy_distributor', 'cat_for_energy', 'Energy Distribution Unit'),
('tool_for_energy_amplifier', 'cat_for_energy', 'Energy Amplifier Unit'),
('tool_for_pressure_reducer', 'cat_for_energy', 'Energy Pressure Reducer'),
('tool_for_energy_stabilizer', 'cat_for_energy', 'Energy Stabilizer Unit'),
('tool_for_energy_charger', 'cat_for_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_for_scanner', 'cat_for_testing', 'Forge Structure Scanner'),
('tool_for_mat_analyzer', 'cat_for_testing', 'Material Testing Analyzer'),
('tool_for_durability_tester', 'cat_for_testing', 'Durability Tester'),
('tool_for_conduction_tester', 'cat_for_testing', 'Energy Conduction Tester'),
('tool_for_rune_tester', 'cat_for_testing', 'Rune Structure Tester'),
('tool_for_core_tester', 'cat_for_testing', 'Core Operation Tester'),
('tool_for_leak_detector', 'cat_for_testing', 'Energy Leak Detector'),
('tool_for_sync_tester', 'cat_for_testing', 'Synchronization Tester'),
('tool_for_combat_simulator', 'cat_for_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_for_protective_coater', 'cat_for_finishing', 'Protective Coating Machine'),
('tool_for_finishing_polisher', 'cat_for_finishing', 'Surface Finishing Polisher'),
('tool_for_marking_machine', 'cat_for_finishing', 'Marking & Stamping Machine'),
('tool_for_sealing_machine', 'cat_for_finishing', 'Forge Sealing Machine'),
('tool_for_synchronizer', 'cat_for_finishing', 'Forge Synchronizer Device'),
('tool_for_packaging_machine', 'cat_for_finishing', 'Forge Packaging Machine');

-- ========================================================
-- 30. FURNITURES
-- ========================================================

-- 1. Game Architecture (FURNITURES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_furniture_1', 'Crafting Furnitures', 'CRAFTING', 'FURNITURES', 'Furniture Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_fur_design', 'arch_furniture_1', 'Design Tools'),
('cat_fur_mat_process', 'arch_furniture_1', 'Material Processing Tools'),
('cat_fur_refining', 'arch_furniture_1', 'Refining Tools'),
('cat_fur_machining', 'arch_furniture_1', 'Machining Tools'),
('cat_fur_rune_engrave', 'arch_furniture_1', 'Ancient Rune Engraving Tools'),
('cat_fur_assembly', 'arch_furniture_1', 'Assembly Tools'),
('cat_fur_energy', 'arch_furniture_1', 'Energy Tools'),
('cat_fur_testing', 'arch_furniture_1', 'Testing Tools'),
('cat_fur_finishing', 'arch_furniture_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_fur_design_table', 'cat_fur_design', 'Furniture Design Table'),
('tool_fur_struct_board', 'cat_fur_design', 'Furniture Structure Board'),
('tool_fur_model_projector', 'cat_fur_design', 'Furniture Model Projector'),
('tool_fur_struct_calculator', 'cat_fur_design', 'Structure Calculator'),
('tool_fur_energy_router', 'cat_fur_design', 'Energy Routing Machine'),
('tool_fur_struct_optimizer', 'cat_fur_design', 'Structure Optimizer Machine'),
('tool_fur_simulator', 'cat_fur_design', 'Furniture Simulator'),

-- 2. Material Processing Tools
('tool_fur_mat_table', 'cat_fur_mat_process', 'Material Processing Table'),
('tool_fur_mat_cutter', 'cat_fur_mat_process', 'Material Cutter Machine'),
('tool_fur_mat_grinder', 'cat_fur_mat_process', 'Material Grinding Machine'),
('tool_fur_mat_separator', 'cat_fur_mat_process', 'Material Separator Machine'),
('tool_fur_mat_purifier', 'cat_fur_mat_process', 'Material Purifying Machine'),
('tool_fur_mat_roaster', 'cat_fur_mat_process', 'Material Roasting Machine'),
('tool_fur_mat_cooler', 'cat_fur_mat_process', 'Material Cooling Machine'),
('tool_fur_mat_press', 'cat_fur_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_fur_refining_furnace', 'cat_fur_refining', 'Furniture Refining Furnace'),
('tool_fur_precision_furnace', 'cat_fur_refining', 'Precision Thermal Furnace'),
('tool_fur_multi_temp_furnace', 'cat_fur_refining', 'Multi-Temperature Furnace'),
('tool_fur_forging_hammer', 'cat_fur_refining', 'Refining Forging Hammer'),
('tool_fur_forging_machine', 'cat_fur_refining', 'Furniture Forging Machine'),
('tool_fur_refining_press', 'cat_fur_refining', 'Refining Press Machine'),
('tool_fur_quenching_machine', 'cat_fur_refining', 'Furniture Quenching Machine'),
('tool_fur_mat_stabilizer', 'cat_fur_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_fur_lathe', 'cat_fur_machining', 'Furniture Lathe Machine'),
('tool_fur_milling_machine', 'cat_fur_machining', 'Furniture Milling Machine'),
('tool_fur_drilling_machine', 'cat_fur_machining', 'Furniture Drilling Machine'),
('tool_fur_micro_cutter', 'cat_fur_machining', 'Micro Cutting Machine'),
('tool_fur_polishing_machine', 'cat_fur_machining', 'Furniture Polishing Machine'),
('tool_fur_struct_aligner', 'cat_fur_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_fur_rune_table', 'cat_fur_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_fur_rune_pen', 'cat_fur_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_fur_rune_chisel', 'cat_fur_rune_engrave', 'Ancient Rune Chisel'),
('tool_fur_rune_mold_set', 'cat_fur_rune_engrave', 'Ancient Rune Mold Set'),
('tool_fur_rune_engraver', 'cat_fur_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_fur_micro_engraver', 'cat_fur_rune_engrave', 'Micro Engraving Machine'),
('tool_fur_internal_engraver', 'cat_fur_rune_engrave', 'Internal Engraving Machine'),
('tool_fur_rune_analyzer', 'cat_fur_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_fur_assembly_table', 'cat_fur_assembly', 'Furniture Assembly Table'),
('tool_fur_component_positioner', 'cat_fur_assembly', 'Component Positioner'),
('tool_fur_energy_welder', 'cat_fur_assembly', 'Energy Welding Machine'),
('tool_fur_mat_linker', 'cat_fur_assembly', 'Material Bonding Machine'),
('tool_fur_core_installer', 'cat_fur_assembly', 'Core Installation Machine'),
('tool_fur_circuit_installer', 'cat_fur_assembly', 'Circuit Installation Machine'),
('tool_fur_rune_installer', 'cat_fur_assembly', 'Rune Installation Machine'),
('tool_fur_struct_fastener', 'cat_fur_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_fur_energy_tank', 'cat_fur_energy', 'Furniture Energy Tank'),
('tool_fur_energy_converter', 'cat_fur_energy', 'Energy Converter Unit'),
('tool_fur_energy_controller', 'cat_fur_energy', 'Energy Controller Unit'),
('tool_fur_energy_distributor', 'cat_fur_energy', 'Energy Distribution Unit'),
('tool_fur_energy_amplifier', 'cat_fur_energy', 'Energy Amplifier Unit'),
('tool_fur_pressure_reducer', 'cat_fur_energy', 'Energy Pressure Reducer'),
('tool_fur_energy_stabilizer', 'cat_fur_energy', 'Energy Stabilizer Unit'),
('tool_fur_energy_charger', 'cat_fur_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_fur_scanner', 'cat_fur_testing', 'Furniture Structure Scanner'),
('tool_fur_mat_analyzer', 'cat_fur_testing', 'Material Testing Analyzer'),
('tool_fur_durability_tester', 'cat_fur_testing', 'Durability Tester'),
('tool_fur_conduction_tester', 'cat_fur_testing', 'Energy Conduction Tester'),
('tool_fur_rune_tester', 'cat_fur_testing', 'Rune Structure Tester'),
('tool_fur_core_tester', 'cat_fur_testing', 'Core Operation Tester'),
('tool_fur_leak_detector', 'cat_fur_testing', 'Energy Leak Detector'),
('tool_fur_sync_tester', 'cat_fur_testing', 'Synchronization Tester'),
('tool_fur_combat_simulator', 'cat_fur_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_fur_protective_coater', 'cat_fur_finishing', 'Protective Coating Machine'),
('tool_fur_finishing_polisher', 'cat_fur_finishing', 'Surface Finishing Polisher'),
('tool_fur_marking_machine', 'cat_fur_finishing', 'Marking & Stamping Machine'),
('tool_fur_sealing_machine', 'cat_fur_finishing', 'Furniture Sealing Machine'),
('tool_fur_synchronizer', 'cat_fur_finishing', 'Furniture Synchronizer Device'),
('tool_fur_packaging_machine', 'cat_fur_finishing', 'Furniture Packaging Machine');

-- ========================================================
-- 31. MAGIC FORMATION CIRCLES
-- ========================================================

-- 1. Game Architecture (MAGIC_FORMATION_CIRCLE)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_magic_formation_circle_1', 'Crafting Magic Formation Circles', 'CRAFTING', 'MAGIC_FORMATION_CIRCLES', 'Magic Formation Circle Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (10 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_mfc_design', 'arch_magic_formation_circle_1', 'Design & Analysis Tools'),
('cat_mfc_prep_mat', 'arch_magic_formation_circle_1', 'Material Preparation Tools'),
('cat_mfc_node_craft', 'arch_magic_formation_circle_1', 'Formation Node Crafting Tools'),
('cat_mfc_rune_engrave', 'arch_magic_formation_circle_1', 'Ancient Rune Engraving Tools'),
('cat_mfc_circuit', 'arch_magic_formation_circle_1', 'Formation Circuit Tools'),
('cat_mfc_core_install', 'arch_magic_formation_circle_1', 'Formation Core Installation Tools'),
('cat_mfc_energy_ctrl', 'arch_magic_formation_circle_1', 'Energy Supply & Control Tools'),
('cat_mfc_test_calib', 'arch_magic_formation_circle_1', 'Testing & Calibration Tools'),
('cat_mfc_simulate', 'arch_magic_formation_circle_1', 'Simulation & Trial Tools'),
('cat_mfc_protect_finish', 'arch_magic_formation_circle_1', 'Finishing & Protection Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design & Analysis Tools
('tool_mfc_design_table', 'cat_mfc_design', 'Formation Design Table'),
('tool_mfc_simulator', 'cat_mfc_design', 'Formation Simulator'),
('tool_mfc_analyzer', 'cat_mfc_design', 'Formation Analyzer'),
('tool_mfc_node_calculator', 'cat_mfc_design', 'Node Point Calculator'),
('tool_mfc_energy_simulator', 'cat_mfc_design', 'Energy Flow Simulator'),

-- 2. Material Preparation Tools
('tool_mfc_mat_analyzer', 'cat_mfc_prep_mat', 'Material Analyzer'),
('tool_mfc_mat_cutter', 'cat_mfc_prep_mat', 'Formation Material Cutter'),
('tool_mfc_mat_grinder', 'cat_mfc_prep_mat', 'Formation Material Grinder'),
('tool_mfc_mat_refiner', 'cat_mfc_prep_mat', 'Material Refining Furnace'),
('tool_mfc_crystal_refiner', 'cat_mfc_prep_mat', 'Crystal Refining Machine'),
('tool_mfc_shaping_press', 'cat_mfc_prep_mat', 'Shaping Press Machine'),

-- 3. Formation Node Crafting Tools
('tool_mfc_node_machining', 'cat_mfc_node_craft', 'Node Machining Device'),
('tool_mfc_struct_engraver', 'cat_mfc_node_craft', 'Structure Engraving Machine'),
('tool_mfc_node_aligner', 'cat_mfc_node_craft', 'Node Alignment Device'),
('tool_mfc_node_tester', 'cat_mfc_node_craft', 'Node Testing Device'),

-- 4. Ancient Rune Engraving Tools
('tool_mfc_rune_table', 'cat_mfc_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_mfc_rune_engraver', 'cat_mfc_rune_engrave', 'Ancient Rune Engraver'),
('tool_mfc_rune_pen', 'cat_mfc_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_mfc_rune_adjuster', 'cat_mfc_rune_engrave', 'Rune Adjustment Device'),
('tool_mfc_rune_tester', 'cat_mfc_rune_engrave', 'Rune Inspection Device'),

-- 5. Formation Circuit Tools
('tool_mfc_circuit_table', 'cat_mfc_circuit', 'Circuit Assembly Table'),
('tool_mfc_circuit_linker', 'cat_mfc_circuit', 'Circuit Linking Device'),
('tool_mfc_circuit_maker', 'cat_mfc_circuit', 'Energy Circuit Generator'),
('tool_mfc_circuit_aligner', 'cat_mfc_circuit', 'Circuit Alignment Device'),
('tool_mfc_circuit_tester', 'cat_mfc_circuit', 'Circuit Testing Device'),

-- 6. Formation Core Installation Tools
('tool_mfc_assembly_table', 'cat_mfc_core_install', 'Formation Assembly Table'),
('tool_mfc_core_installer', 'cat_mfc_core_install', 'Formation Core Installer'),
('tool_mfc_ctrl_installer', 'cat_mfc_core_install', 'Control Core Installer'),
('tool_mfc_core_synchronizer', 'cat_mfc_core_install', 'Core Synchronizing Device'),
('tool_mfc_connection_tester', 'cat_mfc_core_install', 'Connection Tester'),

-- 7. Energy Supply & Control Tools
('tool_mfc_energy_feeder', 'cat_mfc_energy_ctrl', 'Energy Supply Machine'),
('tool_mfc_energy_container', 'cat_mfc_energy_ctrl', 'Energy Storage Container'),
('tool_mfc_pressure_regulator', 'cat_mfc_energy_ctrl', 'Energy Pressure Regulator'),
('tool_mfc_energy_distributor', 'cat_mfc_energy_ctrl', 'Energy Distribution Device'),
('tool_mfc_energy_stabilizer', 'cat_mfc_energy_ctrl', 'Energy Stabilizer Unit'),
('tool_mfc_energy_amplifier', 'cat_mfc_energy_ctrl', 'Energy Amplifier Unit'),

-- 8. Testing & Calibration Tools
('tool_mfc_scanner', 'cat_mfc_test_calib', 'Formation Structure Scanner'),
('tool_mfc_leak_detector', 'cat_mfc_test_calib', 'Energy Leak Detector'),
('tool_mfc_stability_tester', 'cat_mfc_test_calib', 'Stability Testing Device'),
('tool_mfc_range_tester', 'cat_mfc_test_calib', 'Effective Range Tester'),
('tool_mfc_calibrator', 'cat_mfc_test_calib', 'Formation Calibration Device'),
('tool_mfc_error_analyzer', 'cat_mfc_test_calib', 'Error Analysis Device'),

-- 9. Simulation & Trial Tools
('tool_mfc_impact_simulator', 'cat_mfc_simulate', 'Impact Simulator'),
('tool_mfc_attack_simulator', 'cat_mfc_simulate', 'Attack Impact Simulator'),
('tool_mfc_energy_test_sim', 'cat_mfc_simulate', 'Energy Flow Trial Device'),
('tool_mfc_spatial_simulator', 'cat_mfc_simulate', 'Spatial Impact Simulator'),
('tool_mfc_power_tester', 'cat_mfc_simulate', 'Power Capacity Tester'),
('tool_mfc_duration_tester', 'cat_mfc_simulate', 'Operating Duration Tester'),

-- 10. Finishing & Protection Tools
('tool_mfc_coating_machine', 'cat_mfc_protect_finish', 'Protective Coating Machine'),
('tool_mfc_node_reinforcer', 'cat_mfc_protect_finish', 'Node Reinforcement Device'),
('tool_mfc_energy_isolator', 'cat_mfc_protect_finish', 'Energy Isolation Device'),
('tool_mfc_sealing_machine', 'cat_mfc_protect_finish', 'Formation Sealing Machine'),
('tool_mfc_final_inspector', 'cat_mfc_protect_finish', 'Final Quality Inspector');

-- ========================================================
-- 32. MECHA BEASTS
-- ========================================================

-- 1. Game Architecture (MECHA BEASTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_mecha_beast_1', 'Crafting Mecha Beasts', 'CRAFTING', 'MECHA_BEASTS', 'Mecha Beast Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_meb_design', 'arch_mecha_beast_1', 'Design Tools'),
('cat_meb_mat_process', 'arch_mecha_beast_1', 'Material Processing Tools'),
('cat_meb_refining', 'arch_mecha_beast_1', 'Refining Tools'),
('cat_meb_machining', 'arch_mecha_beast_1', 'Machining Tools'),
('cat_meb_rune_engrave', 'arch_mecha_beast_1', 'Ancient Rune Engraving Tools'),
('cat_meb_assembly', 'arch_mecha_beast_1', 'Assembly Tools'),
('cat_meb_energy', 'arch_mecha_beast_1', 'Energy Tools'),
('cat_meb_testing', 'arch_mecha_beast_1', 'Testing Tools'),
('cat_meb_finishing', 'arch_mecha_beast_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_meb_design_table', 'cat_meb_design', 'Mecha Beast Design Table'),
('tool_meb_struct_board', 'cat_meb_design', 'Mecha Beast Structure Board'),
('tool_meb_model_projector', 'cat_meb_design', 'Mecha Beast Model Projector'),
('tool_meb_struct_calculator', 'cat_meb_design', 'Structure Calculator'),
('tool_meb_energy_router', 'cat_meb_design', 'Energy Routing Machine'),
('tool_meb_struct_optimizer', 'cat_meb_design', 'Structure Optimizer Machine'),
('tool_meb_simulator', 'cat_meb_design', 'Mecha Beast Simulator'),

-- 2. Material Processing Tools
('tool_meb_mat_table', 'cat_meb_mat_process', 'Material Processing Table'),
('tool_meb_mat_cutter', 'cat_meb_mat_process', 'Material Cutter Machine'),
('tool_meb_mat_grinder', 'cat_meb_mat_process', 'Material Grinding Machine'),
('tool_meb_mat_separator', 'cat_meb_mat_process', 'Material Separator Machine'),
('tool_meb_mat_purifier', 'cat_meb_mat_process', 'Material Purifying Machine'),
('tool_meb_mat_roaster', 'cat_meb_mat_process', 'Material Roasting Machine'),
('tool_meb_mat_cooler', 'cat_meb_mat_process', 'Material Cooling Machine'),
('tool_meb_mat_press', 'cat_meb_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_meb_refining_furnace', 'cat_meb_refining', 'Mecha Beast Refining Furnace'),
('tool_meb_precision_furnace', 'cat_meb_refining', 'Precision Thermal Furnace'),
('tool_meb_multi_temp_furnace', 'cat_meb_refining', 'Multi-Temperature Furnace'),
('tool_meb_forging_hammer', 'cat_meb_refining', 'Refining Forging Hammer'),
('tool_meb_forging_machine', 'cat_meb_refining', 'Mecha Beast Forging Machine'),
('tool_meb_refining_press', 'cat_meb_refining', 'Refining Press Machine'),
('tool_meb_quenching_machine', 'cat_meb_refining', 'Mecha Beast Quenching Machine'),
('tool_meb_mat_stabilizer', 'cat_meb_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_meb_lathe', 'cat_meb_machining', 'Mecha Beast Lathe Machine'),
('tool_meb_milling_machine', 'cat_meb_machining', 'Mecha Beast Milling Machine'),
('tool_meb_drilling_machine', 'cat_meb_machining', 'Mecha Beast Drilling Machine'),
('tool_meb_micro_cutter', 'cat_meb_machining', 'Micro Cutting Machine'),
('tool_meb_polishing_machine', 'cat_meb_machining', 'Mecha Beast Polishing Machine'),
('tool_meb_struct_aligner', 'cat_meb_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_meb_rune_table', 'cat_meb_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_meb_rune_pen', 'cat_meb_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_meb_rune_chisel', 'cat_meb_rune_engrave', 'Ancient Rune Chisel'),
('tool_meb_rune_mold_set', 'cat_meb_rune_engrave', 'Ancient Rune Mold Set'),
('tool_meb_rune_engraver', 'cat_meb_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_meb_micro_engraver', 'cat_meb_rune_engrave', 'Micro Engraving Machine'),
('tool_meb_internal_engraver', 'cat_meb_rune_engrave', 'Internal Engraving Machine'),
('tool_meb_rune_analyzer', 'cat_meb_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_meb_assembly_table', 'cat_meb_assembly', 'Mecha Beast Assembly Table'),
('tool_meb_component_positioner', 'cat_meb_assembly', 'Component Positioner'),
('tool_meb_energy_welder', 'cat_meb_assembly', 'Energy Welding Machine'),
('tool_meb_mat_linker', 'cat_meb_assembly', 'Material Bonding Machine'),
('tool_meb_core_installer', 'cat_meb_assembly', 'Core Installation Machine'),
('tool_meb_circuit_installer', 'cat_meb_assembly', 'Circuit Installation Machine'),
('tool_meb_rune_installer', 'cat_meb_assembly', 'Rune Installation Machine'),
('tool_meb_struct_fastener', 'cat_meb_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_meb_energy_tank', 'cat_meb_energy', 'Mecha Beast Energy Tank'),
('tool_meb_energy_converter', 'cat_meb_energy', 'Energy Converter Unit'),
('tool_meb_energy_controller', 'cat_meb_energy', 'Energy Controller Unit'),
('tool_meb_energy_distributor', 'cat_meb_energy', 'Energy Distribution Unit'),
('tool_meb_energy_amplifier', 'cat_meb_energy', 'Energy Amplifier Unit'),
('tool_meb_pressure_reducer', 'cat_meb_energy', 'Energy Pressure Reducer'),
('tool_meb_energy_stabilizer', 'cat_meb_energy', 'Energy Stabilizer Unit'),
('tool_meb_energy_charger', 'cat_meb_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_meb_scanner', 'cat_meb_testing', 'Mecha Beast Structure Scanner'),
('tool_meb_mat_analyzer', 'cat_meb_testing', 'Material Testing Analyzer'),
('tool_meb_durability_tester', 'cat_meb_testing', 'Durability Tester'),
('tool_meb_conduction_tester', 'cat_meb_testing', 'Energy Conduction Tester'),
('tool_meb_rune_tester', 'cat_meb_testing', 'Rune Structure Tester'),
('tool_meb_core_tester', 'cat_meb_testing', 'Core Operation Tester'),
('tool_meb_leak_detector', 'cat_meb_testing', 'Energy Leak Detector'),
('tool_meb_sync_tester', 'cat_meb_testing', 'Synchronization Tester'),
('tool_meb_combat_simulator', 'cat_meb_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_meb_protective_coater', 'cat_meb_finishing', 'Protective Coating Machine'),
('tool_meb_finishing_polisher', 'cat_meb_finishing', 'Surface Finishing Polisher'),
('tool_meb_marking_machine', 'cat_meb_finishing', 'Marking & Stamping Machine'),
('tool_meb_sealing_machine', 'cat_meb_finishing', 'Mecha Beast Sealing Machine'),
('tool_meb_synchronizer', 'cat_meb_finishing', 'Mecha Beast Synchronizer Device'),
('tool_meb_packaging_machine', 'cat_meb_finishing', 'Mecha Beast Packaging Machine');

-- ========================================================
-- 33. MEDALS
-- ========================================================

-- 1. Game Architecture (MEDALS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_medal_1', 'Crafting Medals', 'CRAFTING', 'MEDALS', 'Medal Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_med_design', 'arch_medal_1', 'Design Tools'),
('cat_med_mat_process', 'arch_medal_1', 'Material Processing Tools'),
('cat_med_refining', 'arch_medal_1', 'Refining Tools'),
('cat_med_machining', 'arch_medal_1', 'Machining Tools'),
('cat_med_rune_engrave', 'arch_medal_1', 'Ancient Rune Engraving Tools'),
('cat_med_assembly', 'arch_medal_1', 'Assembly Tools'),
('cat_med_energy', 'arch_medal_1', 'Energy Tools'),
('cat_med_testing', 'arch_medal_1', 'Testing Tools'),
('cat_med_finishing', 'arch_medal_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_med_design_table', 'cat_med_design', 'Medal Design Table'),
('tool_med_struct_board', 'cat_med_design', 'Medal Structure Board'),
('tool_med_model_projector', 'cat_med_design', 'Medal Model Projector'),
('tool_med_struct_calculator', 'cat_med_design', 'Structure Calculator'),
('tool_med_energy_router', 'cat_med_design', 'Energy Routing Machine'),
('tool_med_struct_optimizer', 'cat_med_design', 'Structure Optimizer Machine'),
('tool_med_simulator', 'cat_med_design', 'Medal Simulator'),

-- 2. Material Processing Tools
('tool_med_mat_table', 'cat_med_mat_process', 'Material Processing Table'),
('tool_med_mat_cutter', 'cat_med_mat_process', 'Material Cutter Machine'),
('tool_med_mat_grinder', 'cat_med_mat_process', 'Material Grinding Machine'),
('tool_med_mat_separator', 'cat_med_mat_process', 'Material Separator Machine'),
('tool_med_mat_purifier', 'cat_med_mat_process', 'Material Purifying Machine'),
('tool_med_mat_roaster', 'cat_med_mat_process', 'Material Roasting Machine'),
('tool_med_mat_cooler', 'cat_med_mat_process', 'Material Cooling Machine'),
('tool_med_mat_press', 'cat_med_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_med_refining_furnace', 'cat_med_refining', 'Medal Refining Furnace'),
('tool_med_precision_furnace', 'cat_med_refining', 'Precision Thermal Furnace'),
('tool_med_multi_temp_furnace', 'cat_med_refining', 'Multi-Temperature Furnace'),
('tool_med_forging_hammer', 'cat_med_refining', 'Refining Forging Hammer'),
('tool_med_forging_machine', 'cat_med_refining', 'Medal Forging Machine'),
('tool_med_refining_press', 'cat_med_refining', 'Refining Press Machine'),
('tool_med_quenching_machine', 'cat_med_refining', 'Medal Quenching Machine'),
('tool_med_mat_stabilizer', 'cat_med_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_med_lathe', 'cat_med_machining', 'Medal Lathe Machine'),
('tool_med_milling_machine', 'cat_med_machining', 'Medal Milling Machine'),
('tool_med_drilling_machine', 'cat_med_machining', 'Medal Drilling Machine'),
('tool_med_micro_cutter', 'cat_med_machining', 'Micro Cutting Machine'),
('tool_med_polishing_machine', 'cat_med_machining', 'Medal Polishing Machine'),
('tool_med_struct_aligner', 'cat_med_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_med_rune_table', 'cat_med_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_med_rune_pen', 'cat_med_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_med_rune_chisel', 'cat_med_rune_engrave', 'Ancient Rune Chisel'),
('tool_med_rune_mold_set', 'cat_med_rune_engrave', 'Ancient Rune Mold Set'),
('tool_med_rune_engraver', 'cat_med_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_med_micro_engraver', 'cat_med_rune_engrave', 'Micro Engraving Machine'),
('tool_med_internal_engraver', 'cat_med_rune_engrave', 'Internal Engraving Machine'),
('tool_med_rune_analyzer', 'cat_med_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_med_assembly_table', 'cat_med_assembly', 'Medal Assembly Table'),
('tool_med_component_positioner', 'cat_med_assembly', 'Component Positioner'),
('tool_med_energy_welder', 'cat_med_assembly', 'Energy Welding Machine'),
('tool_med_mat_linker', 'cat_med_assembly', 'Material Bonding Machine'),
('tool_med_core_installer', 'cat_med_assembly', 'Core Installation Machine'),
('tool_med_circuit_installer', 'cat_med_assembly', 'Circuit Installation Machine'),
('tool_med_rune_installer', 'cat_med_assembly', 'Rune Installation Machine'),
('tool_med_struct_fastener', 'cat_med_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_med_energy_tank', 'cat_med_energy', 'Medal Energy Tank'),
('tool_med_energy_converter', 'cat_med_energy', 'Energy Converter Unit'),
('tool_med_energy_controller', 'cat_med_energy', 'Energy Controller Unit'),
('tool_med_energy_distributor', 'cat_med_energy', 'Energy Distribution Unit'),
('tool_med_energy_amplifier', 'cat_med_energy', 'Energy Amplifier Unit'),
('tool_med_pressure_reducer', 'cat_med_energy', 'Energy Pressure Reducer'),
('tool_med_energy_stabilizer', 'cat_med_energy', 'Energy Stabilizer Unit'),
('tool_med_energy_charger', 'cat_med_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_med_scanner', 'cat_med_testing', 'Medal Structure Scanner'),
('tool_med_mat_analyzer', 'cat_med_testing', 'Material Testing Analyzer'),
('tool_med_durability_tester', 'cat_med_testing', 'Durability Tester'),
('tool_med_conduction_tester', 'cat_med_testing', 'Energy Conduction Tester'),
('tool_med_rune_tester', 'cat_med_testing', 'Rune Structure Tester'),
('tool_med_core_tester', 'cat_med_testing', 'Core Operation Tester'),
('tool_med_leak_detector', 'cat_med_testing', 'Energy Leak Detector'),
('tool_med_sync_tester', 'cat_med_testing', 'Synchronization Tester'),
('tool_med_combat_simulator', 'cat_med_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_med_protective_coater', 'cat_med_finishing', 'Protective Coating Machine'),
('tool_med_finishing_polisher', 'cat_med_finishing', 'Surface Finishing Polisher'),
('tool_med_marking_machine', 'cat_med_finishing', 'Marking & Stamping Machine'),
('tool_med_sealing_machine', 'cat_med_finishing', 'Medal Sealing Machine'),
('tool_med_synchronizer', 'cat_med_finishing', 'Medal Synchronizer Device'),
('tool_med_packaging_machine', 'cat_med_finishing', 'Medal Packaging Machine');

-- ========================================================
-- 34. OUTFITS
-- ========================================================

-- 1. Game Architecture (OUTFITS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_outfit_1', 'Crafting Outfits', 'CRAFTING', 'OUTFITS', 'Outfit Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_out_design', 'arch_outfit_1', 'Design Tools'),
('cat_out_mat_process', 'arch_outfit_1', 'Material Processing Tools'),
('cat_out_refining', 'arch_outfit_1', 'Refining Tools'),
('cat_out_machining', 'arch_outfit_1', 'Machining Tools'),
('cat_out_rune_engrave', 'arch_outfit_1', 'Ancient Rune Engraving Tools'),
('cat_out_assembly', 'arch_outfit_1', 'Assembly Tools'),
('cat_out_energy', 'arch_outfit_1', 'Energy Tools'),
('cat_out_testing', 'arch_outfit_1', 'Testing Tools'),
('cat_out_finishing', 'arch_outfit_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_out_design_table', 'cat_out_design', 'Outfit Design Table'),
('tool_out_struct_board', 'cat_out_design', 'Outfit Structure Board'),
('tool_out_model_projector', 'cat_out_design', 'Outfit Model Projector'),
('tool_out_struct_calculator', 'cat_out_design', 'Structure Calculator'),
('tool_out_energy_router', 'cat_out_design', 'Energy Routing Machine'),
('tool_out_struct_optimizer', 'cat_out_design', 'Structure Optimizer Machine'),
('tool_out_simulator', 'cat_out_design', 'Outfit Simulator'),

-- 2. Material Processing Tools
('tool_out_mat_table', 'cat_out_mat_process', 'Material Processing Table'),
('tool_out_mat_cutter', 'cat_out_mat_process', 'Material Cutter Machine'),
('tool_out_mat_grinder', 'cat_out_mat_process', 'Material Grinding Machine'),
('tool_out_mat_separator', 'cat_out_mat_process', 'Material Separator Machine'),
('tool_out_mat_purifier', 'cat_out_mat_process', 'Material Purifying Machine'),
('tool_out_mat_roaster', 'cat_out_mat_process', 'Material Roasting Machine'),
('tool_out_mat_cooler', 'cat_out_mat_process', 'Material Cooling Machine'),
('tool_out_mat_press', 'cat_out_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_out_refining_furnace', 'cat_out_refining', 'Outfit Refining Furnace'),
('tool_out_precision_furnace', 'cat_out_refining', 'Precision Thermal Furnace'),
('tool_out_multi_temp_furnace', 'cat_out_refining', 'Multi-Temperature Furnace'),
('tool_out_forging_hammer', 'cat_out_refining', 'Refining Forging Hammer'),
('tool_out_forging_machine', 'cat_out_refining', 'Outfit Forging Machine'),
('tool_out_refining_press', 'cat_out_refining', 'Refining Press Machine'),
('tool_out_quenching_machine', 'cat_out_refining', 'Outfit Quenching Machine'),
('tool_out_mat_stabilizer', 'cat_out_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_out_lathe', 'cat_out_machining', 'Outfit Lathe Machine'),
('tool_out_milling_machine', 'cat_out_machining', 'Outfit Milling Machine'),
('tool_out_drilling_machine', 'cat_out_machining', 'Outfit Drilling Machine'),
('tool_out_micro_cutter', 'cat_out_machining', 'Micro Cutting Machine'),
('tool_out_polishing_machine', 'cat_out_machining', 'Outfit Polishing Machine'),
('tool_out_struct_aligner', 'cat_out_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_out_rune_table', 'cat_out_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_out_rune_pen', 'cat_out_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_out_rune_chisel', 'cat_out_rune_engrave', 'Ancient Rune Chisel'),
('tool_out_rune_mold_set', 'cat_out_rune_engrave', 'Ancient Rune Mold Set'),
('tool_out_rune_engraver', 'cat_out_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_out_micro_engraver', 'cat_out_rune_engrave', 'Micro Engraving Machine'),
('tool_out_internal_engraver', 'cat_out_rune_engrave', 'Internal Engraving Machine'),
('tool_out_rune_analyzer', 'cat_out_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_out_assembly_table', 'cat_out_assembly', 'Outfit Assembly Table'),
('tool_out_component_positioner', 'cat_out_assembly', 'Component Positioner'),
('tool_out_energy_welder', 'cat_out_assembly', 'Energy Welding Machine'),
('tool_out_mat_linker', 'cat_out_assembly', 'Material Bonding Machine'),
('tool_out_core_installer', 'cat_out_assembly', 'Core Installation Machine'),
('tool_out_circuit_installer', 'cat_out_assembly', 'Circuit Installation Machine'),
('tool_out_rune_installer', 'cat_out_assembly', 'Rune Installation Machine'),
('tool_out_struct_fastener', 'cat_out_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_out_energy_tank', 'cat_out_energy', 'Outfit Energy Tank'),
('tool_out_energy_converter', 'cat_out_energy', 'Energy Converter Unit'),
('tool_out_energy_controller', 'cat_out_energy', 'Energy Controller Unit'),
('tool_out_energy_distributor', 'cat_out_energy', 'Energy Distribution Unit'),
('tool_out_energy_amplifier', 'cat_out_energy', 'Energy Amplifier Unit'),
('tool_out_pressure_reducer', 'cat_out_energy', 'Energy Pressure Reducer'),
('tool_out_energy_stabilizer', 'cat_out_energy', 'Energy Stabilizer Unit'),
('tool_out_energy_charger', 'cat_out_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_out_scanner', 'cat_out_testing', 'Outfit Structure Scanner'),
('tool_out_mat_analyzer', 'cat_out_testing', 'Material Testing Analyzer'),
('tool_out_durability_tester', 'cat_out_testing', 'Durability Tester'),
('tool_out_conduction_tester', 'cat_out_testing', 'Energy Conduction Tester'),
('tool_out_rune_tester', 'cat_out_testing', 'Rune Structure Tester'),
('tool_out_core_tester', 'cat_out_testing', 'Core Operation Tester'),
('tool_out_leak_detector', 'cat_out_testing', 'Energy Leak Detector'),
('tool_out_sync_tester', 'cat_out_testing', 'Synchronization Tester'),
('tool_out_combat_simulator', 'cat_out_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_out_protective_coater', 'cat_out_finishing', 'Protective Coating Machine'),
('tool_out_finishing_polisher', 'cat_out_finishing', 'Surface Finishing Polisher'),
('tool_out_marking_machine', 'cat_out_finishing', 'Marking & Stamping Machine'),
('tool_out_sealing_machine', 'cat_out_finishing', 'Outfit Sealing Machine'),
('tool_out_synchronizer', 'cat_out_finishing', 'Outfit Synchronizer Device'),
('tool_out_packaging_machine', 'cat_out_finishing', 'Outfit Packaging Machine');

-- ========================================================
-- 35. PETS
-- ========================================================

-- 1. Game Architecture (PETS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_pet_1', 'Crafting Pets', 'CRAFTING', 'PETS', 'Pet Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_pet_design', 'arch_pet_1', 'Design Tools'),
('cat_pet_mat_process', 'arch_pet_1', 'Material Processing Tools'),
('cat_pet_refining', 'arch_pet_1', 'Refining Tools'),
('cat_pet_machining', 'arch_pet_1', 'Machining Tools'),
('cat_pet_rune_engrave', 'arch_pet_1', 'Ancient Rune Engraving Tools'),
('cat_pet_assembly', 'arch_pet_1', 'Assembly Tools'),
('cat_pet_energy', 'arch_pet_1', 'Energy Tools'),
('cat_pet_testing', 'arch_pet_1', 'Testing Tools'),
('cat_pet_finishing', 'arch_pet_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_pet_design_table', 'cat_pet_design', 'Pet Design Table'),
('tool_pet_struct_board', 'cat_pet_design', 'Pet Structure Board'),
('tool_pet_model_projector', 'cat_pet_design', 'Pet Model Projector'),
('tool_pet_struct_calculator', 'cat_pet_design', 'Structure Calculator'),
('tool_pet_energy_router', 'cat_pet_design', 'Energy Routing Machine'),
('tool_pet_struct_optimizer', 'cat_pet_design', 'Structure Optimizer Machine'),
('tool_pet_simulator', 'cat_pet_design', 'Pet Simulator'),

-- 2. Material Processing Tools
('tool_pet_mat_table', 'cat_pet_mat_process', 'Material Processing Table'),
('tool_pet_mat_cutter', 'cat_pet_mat_process', 'Material Cutter Machine'),
('tool_pet_mat_grinder', 'cat_pet_mat_process', 'Material Grinding Machine'),
('tool_pet_mat_separator', 'cat_pet_mat_process', 'Material Separator Machine'),
('tool_pet_mat_purifier', 'cat_pet_mat_process', 'Material Purifying Machine'),
('tool_pet_mat_roaster', 'cat_pet_mat_process', 'Material Roasting Machine'),
('tool_pet_mat_cooler', 'cat_pet_mat_process', 'Material Cooling Machine'),
('tool_pet_mat_press', 'cat_pet_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_pet_refining_furnace', 'cat_pet_refining', 'Pet Refining Furnace'),
('tool_pet_precision_furnace', 'cat_pet_refining', 'Precision Thermal Furnace'),
('tool_pet_multi_temp_furnace', 'cat_pet_refining', 'Multi-Temperature Furnace'),
('tool_pet_forging_hammer', 'cat_pet_refining', 'Refining Forging Hammer'),
('tool_pet_forging_machine', 'cat_pet_refining', 'Pet Forging Machine'),
('tool_pet_refining_press', 'cat_pet_refining', 'Refining Press Machine'),
('tool_pet_quenching_machine', 'cat_pet_refining', 'Pet Quenching Machine'),
('tool_pet_mat_stabilizer', 'cat_pet_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_pet_lathe', 'cat_pet_machining', 'Pet Lathe Machine'),
('tool_pet_milling_machine', 'cat_pet_machining', 'Pet Milling Machine'),
('tool_pet_drilling_machine', 'cat_pet_machining', 'Pet Drilling Machine'),
('tool_pet_micro_cutter', 'cat_pet_machining', 'Micro Cutting Machine'),
('tool_pet_polishing_machine', 'cat_pet_machining', 'Pet Polishing Machine'),
('tool_pet_struct_aligner', 'cat_pet_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_pet_rune_table', 'cat_pet_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_pet_rune_pen', 'cat_pet_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_pet_rune_chisel', 'cat_pet_rune_engrave', 'Ancient Rune Chisel'),
('tool_pet_rune_mold_set', 'cat_pet_rune_engrave', 'Ancient Rune Mold Set'),
('tool_pet_rune_engraver', 'cat_pet_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_pet_micro_engraver', 'cat_pet_rune_engrave', 'Micro Engraving Machine'),
('tool_pet_internal_engraver', 'cat_pet_rune_engrave', 'Internal Engraving Machine'),
('tool_pet_rune_analyzer', 'cat_pet_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_pet_assembly_table', 'cat_pet_assembly', 'Pet Assembly Table'),
('tool_pet_component_positioner', 'cat_pet_assembly', 'Component Positioner'),
('tool_pet_energy_welder', 'cat_pet_assembly', 'Energy Welding Machine'),
('tool_pet_mat_linker', 'cat_pet_assembly', 'Material Bonding Machine'),
('tool_pet_core_installer', 'cat_pet_assembly', 'Core Installation Machine'),
('tool_pet_circuit_installer', 'cat_pet_assembly', 'Circuit Installation Machine'),
('tool_pet_rune_installer', 'cat_pet_assembly', 'Rune Installation Machine'),
('tool_pet_struct_fastener', 'cat_pet_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_pet_energy_tank', 'cat_pet_energy', 'Pet Energy Tank'),
('tool_pet_energy_converter', 'cat_pet_energy', 'Energy Converter Unit'),
('tool_pet_energy_controller', 'cat_pet_energy', 'Energy Controller Unit'),
('tool_pet_energy_distributor', 'cat_pet_energy', 'Energy Distribution Unit'),
('tool_pet_energy_amplifier', 'cat_pet_energy', 'Energy Amplifier Unit'),
('tool_pet_pressure_reducer', 'cat_pet_energy', 'Energy Pressure Reducer'),
('tool_pet_energy_stabilizer', 'cat_pet_energy', 'Energy Stabilizer Unit'),
('tool_pet_energy_charger', 'cat_pet_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_pet_scanner', 'cat_pet_testing', 'Pet Structure Scanner'),
('tool_pet_mat_analyzer', 'cat_pet_testing', 'Material Testing Analyzer'),
('tool_pet_durability_tester', 'cat_pet_testing', 'Durability Tester'),
('tool_pet_conduction_tester', 'cat_pet_testing', 'Energy Conduction Tester'),
('tool_pet_rune_tester', 'cat_pet_testing', 'Rune Structure Tester'),
('tool_pet_core_tester', 'cat_pet_testing', 'Core Operation Tester'),
('tool_pet_leak_detector', 'cat_pet_testing', 'Energy Leak Detector'),
('tool_pet_sync_tester', 'cat_pet_testing', 'Synchronization Tester'),
('tool_pet_combat_simulator', 'cat_pet_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_pet_protective_coater', 'cat_pet_finishing', 'Protective Coating Machine'),
('tool_pet_finishing_polisher', 'cat_pet_finishing', 'Surface Finishing Polisher'),
('tool_pet_marking_machine', 'cat_pet_finishing', 'Marking & Stamping Machine'),
('tool_pet_sealing_machine', 'cat_pet_finishing', 'Pet Sealing Machine'),
('tool_pet_synchronizer', 'cat_pet_finishing', 'Pet Synchronizer Device'),
('tool_pet_packaging_machine', 'cat_pet_finishing', 'Pet Packaging Machine');

-- ========================================================
-- 36. PLANTS
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_plant_1', 'Crafting Plants', 'CRAFTING', 'PLANTS', 'Plant Production Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_pla_prep', 'arch_plant_1', 'Preparation Tools'),
('cat_pla_refine', 'arch_plant_1', 'Refining Tools'),
('cat_pla_temp', 'arch_plant_1', 'Thermal Control Tools'),
('cat_pla_press', 'arch_plant_1', 'Pressure Tools'),
('cat_pla_rune', 'arch_plant_1', 'Ancient Rune Tools'),
('cat_pla_energy', 'arch_plant_1', 'Energy Tools'),
('cat_pla_form', 'arch_plant_1', 'Pill Formation Tools'),
('cat_pla_inspect', 'arch_plant_1', 'Inspection Tools'),
('cat_pla_finish', 'arch_plant_1', 'Finishing Tools');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Preparation Tools
('tool_pla_craft_table', 'cat_pla_prep', 'Plant Crafting Table'),
('tool_pla_herb_tray', 'cat_pla_prep', 'Ingredient Sorting Tray'),
('tool_pla_herb_scale', 'cat_pla_prep', 'Ingredient Measuring Scale'),
('tool_pla_herb_glass', 'cat_pla_prep', 'Ingredient Magnifying Glass'),
('tool_pla_herb_analyzer', 'cat_pla_prep', 'Ingredient Analyzer'),
('tool_pla_property_sorter', 'cat_pla_prep', 'Plant Property Sorter'),

-- 2. Refining Tools
('tool_pla_grinder', 'cat_pla_refine', 'Ingredient Grinder'),
('tool_pla_cutter', 'cat_pla_refine', 'Ingredient Cutter'),
('tool_pla_dryer', 'cat_pla_refine', 'Ingredient Dryer'),
('tool_pla_extractor', 'cat_pla_refine', 'Flavor Extractor'),
('tool_pla_filter', 'cat_pla_refine', 'Plant Filter'),
('tool_pla_concentrator', 'cat_pla_refine', 'Flavor Concentrator'),
('tool_pla_refiner', 'cat_pla_refine', 'Liquid Refiner'),
('tool_pla_separator', 'cat_pla_refine', 'Liquid Separator'),

-- 3. Thermal Control Tools
('tool_pla_furnace', 'cat_pla_temp', 'Brewing Furnace'),
('tool_pla_precision_furnace', 'cat_pla_temp', 'Precision Thermal Heater'),
('tool_pla_multizone_furnace', 'cat_pla_temp', 'Multi-Zone Thermal Heater'),
('tool_pla_temp_controller', 'cat_pla_temp', 'Thermal Controller'),
('tool_pla_temp_monitor', 'cat_pla_temp', 'Thermal Monitor'),
('tool_pla_temp_stabilizer', 'cat_pla_temp', 'Thermal Stabilizer'),

-- 4. Pressure Tools
('tool_pla_press_chamber', 'cat_pla_press', 'Pressurized Brewing Chamber'),
('tool_pla_booster', 'cat_pla_press', 'Pressure Booster'),
('tool_pla_reducer', 'cat_pla_press', 'Pressure Reducer'),
('tool_pla_press_stabilizer', 'cat_pla_press', 'Pressure Stabilizer'),
('tool_pla_press_gauge', 'cat_pla_press', 'Plant Pressure Gauge'),

-- 5. Ancient Rune Tools
('tool_pla_rune_engraver', 'cat_pla_rune', 'Property Rune Engraving Table'),
('tool_pla_rune_pen', 'cat_pla_rune', 'Plant Rune Pen'),
('tool_pla_rune_machine', 'cat_pla_rune', 'Automated Rune Engraver'),
('tool_pla_micro_rune_machine', 'cat_pla_rune', 'Micro-Rune Engraver'),
('tool_pla_rune_analyzer', 'cat_pla_rune', 'Rune Analyzer'),
('tool_pla_rune_synchronizer', 'cat_pla_rune', 'Rune Synchronizer'),

-- 6. Energy Tools
('tool_pla_energy_container', 'cat_pla_energy', 'Plant Energy Container'),
('tool_pla_energy_converter', 'cat_pla_energy', 'Energy Converter'),
('tool_pla_energy_controller', 'cat_pla_energy', 'Energy Controller'),
('tool_pla_energy_distributor', 'cat_pla_energy', 'Energy Distributor'),
('tool_pla_energy_stabilizer', 'cat_pla_energy', 'Energy Stabilizer'),
('tool_pla_energy_meter', 'cat_pla_energy', 'Energy Meter'),
('tool_pla_property_activator', 'cat_pla_energy', 'Property Activator'),

-- 7. Pill Formation Tools
('tool_pla_pill_former', 'cat_pla_form', 'Plant Formation Machine'),
('tool_pla_property_compressor', 'cat_pla_form', 'Liquid Compressor'),
('tool_pla_pill_shaper', 'cat_pla_form', 'Plant Shaper'),
('tool_pla_cor_maker', 'cat_pla_form', 'Plant Core Injector'),
('tool_pla_homogenizer', 'cat_pla_form', 'Liquid Homogenizer'),
('tool_pla_pill_stabilizer', 'cat_pla_form', 'Plant Structure Stabilizer'),

-- 8. Inspection Tools
('tool_pla_pill_scanner', 'cat_pla_inspect', 'Plant Structure Scanner'),
('tool_pla_component_analyzer', 'cat_pla_inspect', 'Component Analyzer'),
('tool_pla_potency_meter', 'cat_pla_inspect', 'Potency Meter'),
('tool_pla_purity_meter', 'cat_pla_inspect', 'Purity Meter'),
('tool_pla_stability_tester', 'cat_pla_inspect', 'Stability Tester'),
('tool_pla_compatibility_tester', 'cat_pla_inspect', 'Compatibility Tester'),
('tool_pla_absorption_simulator', 'cat_pla_inspect', 'Absorption Simulator'),
('tool_pla_release_simulator', 'cat_pla_inspect', 'Release Rate Simulator'),

-- 9. Finishing Tools
('tool_pla_coater', 'cat_pla_finish', 'Plant Coating Machine'),
('tool_pla_rune_coater', 'cat_pla_finish', 'Rune Coating Machine'),
('tool_pla_sealer', 'cat_pla_finish', 'Plant Sealer'),
('tool_pla_marker', 'cat_pla_finish', 'Plant Marking Machine'),
('tool_pla_packager', 'cat_pla_finish', 'Plant Packaging Machine');

-- ========================================================
-- 37. PUPPETS
-- ========================================================

-- 1. Game Architecture (PUPPETS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_puppet_1', 'Crafting Puppets', 'CRAFTING', 'PUPPETS', 'Puppet Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_pup_design', 'arch_puppet_1', 'Design Tools'),
('cat_pup_mat_process', 'arch_puppet_1', 'Material Processing Tools'),
('cat_pup_refining', 'arch_puppet_1', 'Refining Tools'),
('cat_pup_machining', 'arch_puppet_1', 'Machining Tools'),
('cat_pup_rune_engrave', 'arch_puppet_1', 'Ancient Rune Engraving Tools'),
('cat_pup_assembly', 'arch_puppet_1', 'Assembly Tools'),
('cat_pup_energy', 'arch_puppet_1', 'Energy Tools'),
('cat_pup_testing', 'arch_puppet_1', 'Testing Tools'),
('cat_pup_finishing', 'arch_puppet_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_pup_design_table', 'cat_pup_design', 'Puppet Design Table'),
('tool_pup_struct_board', 'cat_pup_design', 'Puppet Structure Board'),
('tool_pup_model_projector', 'cat_pup_design', 'Puppet Model Projector'),
('tool_pup_struct_calculator', 'cat_pup_design', 'Structure Calculator'),
('tool_pup_energy_router', 'cat_pup_design', 'Energy Routing Machine'),
('tool_pup_struct_optimizer', 'cat_pup_design', 'Structure Optimizer Machine'),
('tool_pup_simulator', 'cat_pup_design', 'Puppet Simulator'),

-- 2. Material Processing Tools
('tool_pup_mat_table', 'cat_pup_mat_process', 'Material Processing Table'),
('tool_pup_mat_cutter', 'cat_pup_mat_process', 'Material Cutter Machine'),
('tool_pup_mat_grinder', 'cat_pup_mat_process', 'Material Grinding Machine'),
('tool_pup_mat_separator', 'cat_pup_mat_process', 'Material Separator Machine'),
('tool_pup_mat_purifier', 'cat_pup_mat_process', 'Material Purifying Machine'),
('tool_pup_mat_roaster', 'cat_pup_mat_process', 'Material Roasting Machine'),
('tool_pup_mat_cooler', 'cat_pup_mat_process', 'Material Cooling Machine'),
('tool_pup_mat_press', 'cat_pup_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_pup_refining_furnace', 'cat_pup_refining', 'Puppet Refining Furnace'),
('tool_pup_precision_furnace', 'cat_pup_refining', 'Precision Thermal Furnace'),
('tool_pup_multi_temp_furnace', 'cat_pup_refining', 'Multi-Temperature Furnace'),
('tool_pup_forging_hammer', 'cat_pup_refining', 'Refining Forging Hammer'),
('tool_pup_forging_machine', 'cat_pup_refining', 'Puppet Forging Machine'),
('tool_pup_refining_press', 'cat_pup_refining', 'Refining Press Machine'),
('tool_pup_quenching_machine', 'cat_pup_refining', 'Puppet Quenching Machine'),
('tool_pup_mat_stabilizer', 'cat_pup_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_pup_lathe', 'cat_pup_machining', 'Puppet Lathe Machine'),
('tool_pup_milling_machine', 'cat_pup_machining', 'Puppet Milling Machine'),
('tool_pup_drilling_machine', 'cat_pup_machining', 'Puppet Drilling Machine'),
('tool_pup_micro_cutter', 'cat_pup_machining', 'Micro Cutting Machine'),
('tool_pup_polishing_machine', 'cat_pup_machining', 'Puppet Polishing Machine'),
('tool_pup_struct_aligner', 'cat_pup_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_pup_rune_table', 'cat_pup_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_pup_rune_pen', 'cat_pup_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_pup_rune_chisel', 'cat_pup_rune_engrave', 'Ancient Rune Chisel'),
('tool_pup_rune_mold_set', 'cat_pup_rune_engrave', 'Ancient Rune Mold Set'),
('tool_pup_rune_engraver', 'cat_pup_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_pup_micro_engraver', 'cat_pup_rune_engrave', 'Micro Engraving Machine'),
('tool_pup_internal_engraver', 'cat_pup_rune_engrave', 'Internal Engraving Machine'),
('tool_pup_rune_analyzer', 'cat_pup_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_pup_assembly_table', 'cat_pup_assembly', 'Puppet Assembly Table'),
('tool_pup_component_positioner', 'cat_pup_assembly', 'Component Positioner'),
('tool_pup_energy_welder', 'cat_pup_assembly', 'Energy Welding Machine'),
('tool_pup_mat_linker', 'cat_pup_assembly', 'Material Bonding Machine'),
('tool_pup_core_installer', 'cat_pup_assembly', 'Core Installation Machine'),
('tool_pup_circuit_installer', 'cat_pup_assembly', 'Circuit Installation Machine'),
('tool_pup_rune_installer', 'cat_pup_assembly', 'Rune Installation Machine'),
('tool_pup_struct_fastener', 'cat_pup_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_pup_energy_tank', 'cat_pup_energy', 'Puppet Energy Tank'),
('tool_pup_energy_converter', 'cat_pup_energy', 'Energy Converter Unit'),
('tool_pup_energy_controller', 'cat_pup_energy', 'Energy Controller Unit'),
('tool_pup_energy_distributor', 'cat_pup_energy', 'Energy Distribution Unit'),
('tool_pup_energy_amplifier', 'cat_pup_energy', 'Energy Amplifier Unit'),
('tool_pup_pressure_reducer', 'cat_pup_energy', 'Energy Pressure Reducer'),
('tool_pup_energy_stabilizer', 'cat_pup_energy', 'Energy Stabilizer Unit'),
('tool_pup_energy_charger', 'cat_pup_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_pup_scanner', 'cat_pup_testing', 'Puppet Structure Scanner'),
('tool_pup_mat_analyzer', 'cat_pup_testing', 'Material Testing Analyzer'),
('tool_pup_durability_tester', 'cat_pup_testing', 'Durability Tester'),
('tool_pup_conduction_tester', 'cat_pup_testing', 'Energy Conduction Tester'),
('tool_pup_rune_tester', 'cat_pup_testing', 'Rune Structure Tester'),
('tool_pup_core_tester', 'cat_pup_testing', 'Core Operation Tester'),
('tool_pup_leak_detector', 'cat_pup_testing', 'Energy Leak Detector'),
('tool_pup_sync_tester', 'cat_pup_testing', 'Synchronization Tester'),
('tool_pup_combat_simulator', 'cat_pup_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_pup_protective_coater', 'cat_pup_finishing', 'Protective Coating Machine'),
('tool_pup_finishing_polisher', 'cat_pup_finishing', 'Surface Finishing Polisher'),
('tool_pup_marking_machine', 'cat_pup_finishing', 'Marking & Stamping Machine'),
('tool_pup_sealing_machine', 'cat_pup_finishing', 'Puppet Sealing Machine'),
('tool_pup_synchronizer', 'cat_pup_finishing', 'Puppet Synchronizer Device'),
('tool_pup_packaging_machine', 'cat_pup_finishing', 'Puppet Packaging Machine');

-- ========================================================
-- 38. RELICS
-- ========================================================

-- 1. Game Architecture (RELICS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_relic_1', 'Crafting Relics', 'CRAFTING', 'RELICS', 'Relic Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_rel_design', 'arch_relic_1', 'Design Tools'),
('cat_rel_mat_process', 'arch_relic_1', 'Material Processing Tools'),
('cat_rel_refining', 'arch_relic_1', 'Refining Tools'),
('cat_rel_machining', 'arch_relic_1', 'Machining Tools'),
('cat_rel_rune_engrave', 'arch_relic_1', 'Ancient Rune Engraving Tools'),
('cat_rel_assembly', 'arch_relic_1', 'Assembly Tools'),
('cat_rel_energy', 'arch_relic_1', 'Energy Tools'),
('cat_rel_testing', 'arch_relic_1', 'Testing Tools'),
('cat_rel_finishing', 'arch_relic_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_rel_design_table', 'cat_rel_design', 'Relic Design Table'),
('tool_rel_struct_board', 'cat_rel_design', 'Relic Structure Board'),
('tool_rel_model_projector', 'cat_rel_design', 'Relic Model Projector'),
('tool_rel_struct_calculator', 'cat_rel_design', 'Structure Calculator'),
('tool_rel_energy_router', 'cat_rel_design', 'Energy Routing Machine'),
('tool_rel_struct_optimizer', 'cat_rel_design', 'Structure Optimizer Machine'),
('tool_rel_simulator', 'cat_rel_design', 'Relic Simulator'),

-- 2. Material Processing Tools
('tool_rel_mat_table', 'cat_rel_mat_process', 'Material Processing Table'),
('tool_rel_mat_cutter', 'cat_rel_mat_process', 'Material Cutter Machine'),
('tool_rel_mat_grinder', 'cat_rel_mat_process', 'Material Grinding Machine'),
('tool_rel_mat_separator', 'cat_rel_mat_process', 'Material Separator Machine'),
('tool_rel_mat_purifier', 'cat_rel_mat_process', 'Material Purifying Machine'),
('tool_rel_mat_roaster', 'cat_rel_mat_process', 'Material Roasting Machine'),
('tool_rel_mat_cooler', 'cat_rel_mat_process', 'Material Cooling Machine'),
('tool_rel_mat_press', 'cat_rel_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_rel_refining_furnace', 'cat_rel_refining', 'Relic Refining Furnace'),
('tool_rel_precision_furnace', 'cat_rel_refining', 'Precision Thermal Furnace'),
('tool_rel_multi_temp_furnace', 'cat_rel_refining', 'Multi-Temperature Furnace'),
('tool_rel_forging_hammer', 'cat_rel_refining', 'Refining Forging Hammer'),
('tool_rel_forging_machine', 'cat_rel_refining', 'Relic Forging Machine'),
('tool_rel_refining_press', 'cat_rel_refining', 'Refining Press Machine'),
('tool_rel_quenching_machine', 'cat_rel_refining', 'Relic Quenching Machine'),
('tool_rel_mat_stabilizer', 'cat_rel_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_rel_lathe', 'cat_rel_machining', 'Relic Lathe Machine'),
('tool_rel_milling_machine', 'cat_rel_machining', 'Relic Milling Machine'),
('tool_rel_drilling_machine', 'cat_rel_machining', 'Relic Drilling Machine'),
('tool_rel_micro_cutter', 'cat_rel_machining', 'Micro Cutting Machine'),
('tool_rel_polishing_machine', 'cat_rel_machining', 'Relic Polishing Machine'),
('tool_rel_struct_aligner', 'cat_rel_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_rel_rune_table', 'cat_rel_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_rel_rune_pen', 'cat_rel_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_rel_rune_chisel', 'cat_rel_rune_engrave', 'Ancient Rune Chisel'),
('tool_rel_rune_mold_set', 'cat_rel_rune_engrave', 'Ancient Rune Mold Set'),
('tool_rel_rune_engraver', 'cat_rel_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_rel_micro_engraver', 'cat_rel_rune_engrave', 'Micro Engraving Machine'),
('tool_rel_internal_engraver', 'cat_rel_rune_engrave', 'Internal Engraving Machine'),
('tool_rel_rune_analyzer', 'cat_rel_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_rel_assembly_table', 'cat_rel_assembly', 'Relic Assembly Table'),
('tool_rel_component_positioner', 'cat_rel_assembly', 'Component Positioner'),
('tool_rel_energy_welder', 'cat_rel_assembly', 'Energy Welding Machine'),
('tool_rel_mat_linker', 'cat_rel_assembly', 'Material Bonding Machine'),
('tool_rel_core_installer', 'cat_rel_assembly', 'Core Installation Machine'),
('tool_rel_circuit_installer', 'cat_rel_assembly', 'Circuit Installation Machine'),
('tool_rel_rune_installer', 'cat_rel_assembly', 'Rune Installation Machine'),
('tool_rel_struct_fastener', 'cat_rel_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_rel_energy_tank', 'cat_rel_energy', 'Relic Energy Tank'),
('tool_rel_energy_converter', 'cat_rel_energy', 'Energy Converter Unit'),
('tool_rel_energy_controller', 'cat_rel_energy', 'Energy Controller Unit'),
('tool_rel_energy_distributor', 'cat_rel_energy', 'Energy Distribution Unit'),
('tool_rel_energy_amplifier', 'cat_rel_energy', 'Energy Amplifier Unit'),
('tool_rel_pressure_reducer', 'cat_rel_energy', 'Energy Pressure Reducer'),
('tool_rel_energy_stabilizer', 'cat_rel_energy', 'Energy Stabilizer Unit'),
('tool_rel_energy_charger', 'cat_rel_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_rel_scanner', 'cat_rel_testing', 'Relic Structure Scanner'),
('tool_rel_mat_analyzer', 'cat_rel_testing', 'Material Testing Analyzer'),
('tool_rel_durability_tester', 'cat_rel_testing', 'Durability Tester'),
('tool_rel_conduction_tester', 'cat_rel_testing', 'Energy Conduction Tester'),
('tool_rel_rune_tester', 'cat_rel_testing', 'Rune Structure Tester'),
('tool_rel_core_tester', 'cat_rel_testing', 'Core Operation Tester'),
('tool_rel_leak_detector', 'cat_rel_testing', 'Energy Leak Detector'),
('tool_rel_sync_tester', 'cat_rel_testing', 'Synchronization Tester'),
('tool_rel_combat_simulator', 'cat_rel_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_rel_protective_coater', 'cat_rel_finishing', 'Protective Coating Machine'),
('tool_rel_finishing_polisher', 'cat_rel_finishing', 'Surface Finishing Polisher'),
('tool_rel_marking_machine', 'cat_rel_finishing', 'Marking & Stamping Machine'),
('tool_rel_sealing_machine', 'cat_rel_finishing', 'Relic Sealing Machine'),
('tool_rel_synchronizer', 'cat_rel_finishing', 'Relic Synchronizer Device'),
('tool_rel_packaging_machine', 'cat_rel_finishing', 'Relic Packaging Machine');

-- ========================================================
-- 39. ROBOTS
-- ========================================================

-- 1. Game Architecture (ROBOTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_robot_1', 'Crafting Robots', 'CRAFTING', 'ROBOTS', 'Robot Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_rob_design', 'arch_robot_1', 'Design Tools'),
('cat_rob_mat_process', 'arch_robot_1', 'Material Processing Tools'),
('cat_rob_refining', 'arch_robot_1', 'Refining Tools'),
('cat_rob_machining', 'arch_robot_1', 'Machining Tools'),
('cat_rob_rune_engrave', 'arch_robot_1', 'Ancient Rune Engraving Tools'),
('cat_rob_assembly', 'arch_robot_1', 'Assembly Tools'),
('cat_rob_energy', 'arch_robot_1', 'Energy Tools'),
('cat_rob_testing', 'arch_robot_1', 'Testing Tools'),
('cat_rob_finishing', 'arch_robot_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_rob_design_table', 'cat_rob_design', 'Robot Design Table'),
('tool_rob_struct_board', 'cat_rob_design', 'Robot Structure Board'),
('tool_rob_model_projector', 'cat_rob_design', 'Robot Model Projector'),
('tool_rob_struct_calculator', 'cat_rob_design', 'Structure Calculator'),
('tool_rob_energy_router', 'cat_rob_design', 'Energy Routing Machine'),
('tool_rob_struct_optimizer', 'cat_rob_design', 'Structure Optimizer Machine'),
('tool_rob_simulator', 'cat_rob_design', 'Robot Simulator'),

-- 2. Material Processing Tools
('tool_rob_mat_table', 'cat_rob_mat_process', 'Material Processing Table'),
('tool_rob_mat_cutter', 'cat_rob_mat_process', 'Material Cutter Machine'),
('tool_rob_mat_grinder', 'cat_rob_mat_process', 'Material Grinding Machine'),
('tool_rob_mat_separator', 'cat_rob_mat_process', 'Material Separator Machine'),
('tool_rob_mat_purifier', 'cat_rob_mat_process', 'Material Purifying Machine'),
('tool_rob_mat_roaster', 'cat_rob_mat_process', 'Material Roasting Machine'),
('tool_rob_mat_cooler', 'cat_rob_mat_process', 'Material Cooling Machine'),
('tool_rob_mat_press', 'cat_rob_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_rob_refining_furnace', 'cat_rob_refining', 'Robot Refining Furnace'),
('tool_rob_precision_furnace', 'cat_rob_refining', 'Precision Thermal Furnace'),
('tool_rob_multi_temp_furnace', 'cat_rob_refining', 'Multi-Temperature Furnace'),
('tool_rob_forging_hammer', 'cat_rob_refining', 'Refining Forging Hammer'),
('tool_rob_forging_machine', 'cat_rob_refining', 'Robot Forging Machine'),
('tool_rob_refining_press', 'cat_rob_refining', 'Refining Press Machine'),
('tool_rob_quenching_machine', 'cat_rob_refining', 'Robot Quenching Machine'),
('tool_rob_mat_stabilizer', 'cat_rob_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_rob_lathe', 'cat_rob_machining', 'Robot Lathe Machine'),
('tool_rob_milling_machine', 'cat_rob_machining', 'Robot Milling Machine'),
('tool_rob_drilling_machine', 'cat_rob_machining', 'Robot Drilling Machine'),
('tool_rob_micro_cutter', 'cat_rob_machining', 'Micro Cutting Machine'),
('tool_rob_polishing_machine', 'cat_rob_machining', 'Robot Polishing Machine'),
('tool_rob_struct_aligner', 'cat_rob_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_rob_rune_table', 'cat_rob_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_rob_rune_pen', 'cat_rob_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_rob_rune_chisel', 'cat_rob_rune_engrave', 'Ancient Rune Chisel'),
('tool_rob_rune_mold_set', 'cat_rob_rune_engrave', 'Ancient Rune Mold Set'),
('tool_rob_rune_engraver', 'cat_rob_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_rob_micro_engraver', 'cat_rob_rune_engrave', 'Micro Engraving Machine'),
('tool_rob_internal_engraver', 'cat_rob_rune_engrave', 'Internal Engraving Machine'),
('tool_rob_rune_analyzer', 'cat_rob_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_rob_assembly_table', 'cat_rob_assembly', 'Robot Assembly Table'),
('tool_rob_component_positioner', 'cat_rob_assembly', 'Component Positioner'),
('tool_rob_energy_welder', 'cat_rob_assembly', 'Energy Welding Machine'),
('tool_rob_mat_linker', 'cat_rob_assembly', 'Material Bonding Machine'),
('tool_rob_core_installer', 'cat_rob_assembly', 'Core Installation Machine'),
('tool_rob_circuit_installer', 'cat_rob_assembly', 'Circuit Installation Machine'),
('tool_rob_rune_installer', 'cat_rob_assembly', 'Rune Installation Machine'),
('tool_rob_struct_fastener', 'cat_rob_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_rob_energy_tank', 'cat_rob_energy', 'Robot Energy Tank'),
('tool_rob_energy_converter', 'cat_rob_energy', 'Energy Converter Unit'),
('tool_rob_energy_controller', 'cat_rob_energy', 'Energy Controller Unit'),
('tool_rob_energy_distributor', 'cat_rob_energy', 'Energy Distribution Unit'),
('tool_rob_energy_amplifier', 'cat_rob_energy', 'Energy Amplifier Unit'),
('tool_rob_pressure_reducer', 'cat_rob_energy', 'Energy Pressure Reducer'),
('tool_rob_energy_stabilizer', 'cat_rob_energy', 'Energy Stabilizer Unit'),
('tool_rob_energy_charger', 'cat_rob_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_rob_scanner', 'cat_rob_testing', 'Robot Structure Scanner'),
('tool_rob_mat_analyzer', 'cat_rob_testing', 'Material Testing Analyzer'),
('tool_rob_durability_tester', 'cat_rob_testing', 'Durability Tester'),
('tool_rob_conduction_tester', 'cat_rob_testing', 'Energy Conduction Tester'),
('tool_rob_rune_tester', 'cat_rob_testing', 'Rune Structure Tester'),
('tool_rob_core_tester', 'cat_rob_testing', 'Core Operation Tester'),
('tool_rob_leak_detector', 'cat_rob_testing', 'Energy Leak Detector'),
('tool_rob_sync_tester', 'cat_rob_testing', 'Synchronization Tester'),
('tool_rob_combat_simulator', 'cat_rob_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_rob_protective_coater', 'cat_rob_finishing', 'Protective Coating Machine'),
('tool_rob_finishing_polisher', 'cat_rob_finishing', 'Surface Finishing Polisher'),
('tool_rob_marking_machine', 'cat_rob_finishing', 'Marking & Stamping Machine'),
('tool_rob_sealing_machine', 'cat_rob_finishing', 'Robot Sealing Machine'),
('tool_rob_synchronizer', 'cat_rob_finishing', 'Robot Synchronizer Device'),
('tool_rob_packaging_machine', 'cat_rob_finishing', 'Robot Packaging Machine');

-- ========================================================
-- 40. RUNES
-- ========================================================

-- 1. Game Architecture (RUNES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_rune_1', 'Crafting Runes', 'CRAFTING', 'RUNES', 'Rune Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_run_design', 'arch_rune_1', 'Design Tools'),
('cat_run_mat_process', 'arch_rune_1', 'Material Processing Tools'),
('cat_run_refining', 'arch_rune_1', 'Refining Tools'),
('cat_run_machining', 'arch_rune_1', 'Machining Tools'),
('cat_run_rune_engrave', 'arch_rune_1', 'Ancient Rune Engraving Tools'),
('cat_run_assembly', 'arch_rune_1', 'Assembly Tools'),
('cat_run_energy', 'arch_rune_1', 'Energy Tools'),
('cat_run_testing', 'arch_rune_1', 'Testing Tools'),
('cat_run_finishing', 'arch_rune_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_run_design_table', 'cat_run_design', 'Rune Design Table'),
('tool_run_struct_board', 'cat_run_design', 'Rune Structure Board'),
('tool_run_model_projector', 'cat_run_design', 'Rune Model Projector'),
('tool_run_struct_calculator', 'cat_run_design', 'Structure Calculator'),
('tool_run_energy_router', 'cat_run_design', 'Energy Routing Machine'),
('tool_run_struct_optimizer', 'cat_run_design', 'Structure Optimizer Machine'),
('tool_run_simulator', 'cat_run_design', 'Rune Simulator'),

-- 2. Material Processing Tools
('tool_run_mat_table', 'cat_run_mat_process', 'Material Processing Table'),
('tool_run_mat_cutter', 'cat_run_mat_process', 'Material Cutter Machine'),
('tool_run_mat_grinder', 'cat_run_mat_process', 'Material Grinding Machine'),
('tool_run_mat_separator', 'cat_run_mat_process', 'Material Separator Machine'),
('tool_run_mat_purifier', 'cat_run_mat_process', 'Material Purifying Machine'),
('tool_run_mat_roaster', 'cat_run_mat_process', 'Material Roasting Machine'),
('tool_run_mat_cooler', 'cat_run_mat_process', 'Material Cooling Machine'),
('tool_run_mat_press', 'cat_run_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_run_refining_furnace', 'cat_run_refining', 'Rune Refining Furnace'),
('tool_run_precision_furnace', 'cat_run_refining', 'Precision Thermal Furnace'),
('tool_run_multi_temp_furnace', 'cat_run_refining', 'Multi-Temperature Furnace'),
('tool_run_forging_hammer', 'cat_run_refining', 'Refining Forging Hammer'),
('tool_run_forging_machine', 'cat_run_refining', 'Rune Forging Machine'),
('tool_run_refining_press', 'cat_run_refining', 'Refining Press Machine'),
('tool_run_quenching_machine', 'cat_run_refining', 'Rune Quenching Machine'),
('tool_run_mat_stabilizer', 'cat_run_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_run_lathe', 'cat_run_machining', 'Rune Lathe Machine'),
('tool_run_milling_machine', 'cat_run_machining', 'Rune Milling Machine'),
('tool_run_drilling_machine', 'cat_run_machining', 'Rune Drilling Machine'),
('tool_run_micro_cutter', 'cat_run_machining', 'Micro Cutting Machine'),
('tool_run_polishing_machine', 'cat_run_machining', 'Rune Polishing Machine'),
('tool_run_struct_aligner', 'cat_run_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_run_rune_table', 'cat_run_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_run_rune_pen', 'cat_run_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_run_rune_chisel', 'cat_run_rune_engrave', 'Ancient Rune Chisel'),
('tool_run_rune_mold_set', 'cat_run_rune_engrave', 'Ancient Rune Mold Set'),
('tool_run_rune_engraver', 'cat_run_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_run_micro_engraver', 'cat_run_rune_engrave', 'Micro Engraving Machine'),
('tool_run_internal_engraver', 'cat_run_rune_engrave', 'Internal Engraving Machine'),
('tool_run_rune_analyzer', 'cat_run_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_run_assembly_table', 'cat_run_assembly', 'Rune Assembly Table'),
('tool_run_component_positioner', 'cat_run_assembly', 'Component Positioner'),
('tool_run_energy_welder', 'cat_run_assembly', 'Energy Welding Machine'),
('tool_run_mat_linker', 'cat_run_assembly', 'Material Bonding Machine'),
('tool_run_core_installer', 'cat_run_assembly', 'Core Installation Machine'),
('tool_run_circuit_installer', 'cat_run_assembly', 'Circuit Installation Machine'),
('tool_run_rune_installer', 'cat_run_assembly', 'Rune Installation Machine'),
('tool_run_struct_fastener', 'cat_run_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_run_energy_tank', 'cat_run_energy', 'Rune Energy Tank'),
('tool_run_energy_converter', 'cat_run_energy', 'Energy Converter Unit'),
('tool_run_energy_controller', 'cat_run_energy', 'Energy Controller Unit'),
('tool_run_energy_distributor', 'cat_run_energy', 'Energy Distribution Unit'),
('tool_run_energy_amplifier', 'cat_run_energy', 'Energy Amplifier Unit'),
('tool_run_pressure_reducer', 'cat_run_energy', 'Energy Pressure Reducer'),
('tool_run_energy_stabilizer', 'cat_run_energy', 'Energy Stabilizer Unit'),
('tool_run_energy_charger', 'cat_run_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_run_scanner', 'cat_run_testing', 'Rune Structure Scanner'),
('tool_run_mat_analyzer', 'cat_run_testing', 'Material Testing Analyzer'),
('tool_run_durability_tester', 'cat_run_testing', 'Durability Tester'),
('tool_run_conduction_tester', 'cat_run_testing', 'Energy Conduction Tester'),
('tool_run_rune_tester', 'cat_run_testing', 'Rune Structure Tester'),
('tool_run_core_tester', 'cat_run_testing', 'Core Operation Tester'),
('tool_run_leak_detector', 'cat_run_testing', 'Energy Leak Detector'),
('tool_run_sync_tester', 'cat_run_testing', 'Synchronization Tester'),
('tool_run_combat_simulator', 'cat_run_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_run_protective_coater', 'cat_run_finishing', 'Protective Coating Machine'),
('tool_run_finishing_polisher', 'cat_run_finishing', 'Surface Finishing Polisher'),
('tool_run_marking_machine', 'cat_run_finishing', 'Marking & Stamping Machine'),
('tool_run_sealing_machine', 'cat_run_finishing', 'Rune Sealing Machine'),
('tool_run_synchronizer', 'cat_run_finishing', 'Rune Synchronizer Device'),
('tool_run_packaging_machine', 'cat_run_finishing', 'Rune Packaging Machine');

-- ========================================================
-- 41. SKILLS
-- ========================================================

-- 1. Game Architecture (SKILLS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_skill_1', 'Crafting Skills', 'CRAFTING', 'SKILLS', 'Skill Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ski_design', 'arch_skill_1', 'Design Tools'),
('cat_ski_mat_process', 'arch_skill_1', 'Material Processing Tools'),
('cat_ski_refining', 'arch_skill_1', 'Refining Tools'),
('cat_ski_machining', 'arch_skill_1', 'Machining Tools'),
('cat_ski_rune_engrave', 'arch_skill_1', 'Ancient Rune Engraving Tools'),
('cat_ski_assembly', 'arch_skill_1', 'Assembly Tools'),
('cat_ski_energy', 'arch_skill_1', 'Energy Tools'),
('cat_ski_testing', 'arch_skill_1', 'Testing Tools'),
('cat_ski_finishing', 'arch_skill_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_ski_design_table', 'cat_ski_design', 'Skill Design Table'),
('tool_ski_struct_board', 'cat_ski_design', 'Skill Structure Board'),
('tool_ski_model_projector', 'cat_ski_design', 'Skill Model Projector'),
('tool_ski_struct_calculator', 'cat_ski_design', 'Structure Calculator'),
('tool_ski_energy_router', 'cat_ski_design', 'Energy Routing Machine'),
('tool_ski_struct_optimizer', 'cat_ski_design', 'Structure Optimizer Machine'),
('tool_ski_simulator', 'cat_ski_design', 'Skill Simulator'),

-- 2. Material Processing Tools
('tool_ski_mat_table', 'cat_ski_mat_process', 'Material Processing Table'),
('tool_ski_mat_cutter', 'cat_ski_mat_process', 'Material Cutter Machine'),
('tool_ski_mat_grinder', 'cat_ski_mat_process', 'Material Grinding Machine'),
('tool_ski_mat_separator', 'cat_ski_mat_process', 'Material Separator Machine'),
('tool_ski_mat_purifier', 'cat_ski_mat_process', 'Material Purifying Machine'),
('tool_ski_mat_roaster', 'cat_ski_mat_process', 'Material Roasting Machine'),
('tool_ski_mat_cooler', 'cat_ski_mat_process', 'Material Cooling Machine'),
('tool_ski_mat_press', 'cat_ski_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_ski_refining_furnace', 'cat_ski_refining', 'Skill Refining Furnace'),
('tool_ski_precision_furnace', 'cat_ski_refining', 'Precision Thermal Furnace'),
('tool_ski_multi_temp_furnace', 'cat_ski_refining', 'Multi-Temperature Furnace'),
('tool_ski_forging_hammer', 'cat_ski_refining', 'Refining Forging Hammer'),
('tool_ski_forging_machine', 'cat_ski_refining', 'Skill Forging Machine'),
('tool_ski_refining_press', 'cat_ski_refining', 'Refining Press Machine'),
('tool_ski_quenching_machine', 'cat_ski_refining', 'Skill Quenching Machine'),
('tool_ski_mat_stabilizer', 'cat_ski_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_ski_lathe', 'cat_ski_machining', 'Skill Lathe Machine'),
('tool_ski_milling_machine', 'cat_ski_machining', 'Skill Milling Machine'),
('tool_ski_drilling_machine', 'cat_ski_machining', 'Skill Drilling Machine'),
('tool_ski_micro_cutter', 'cat_ski_machining', 'Micro Cutting Machine'),
('tool_ski_polishing_machine', 'cat_ski_machining', 'Skill Polishing Machine'),
('tool_ski_struct_aligner', 'cat_ski_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_ski_rune_table', 'cat_ski_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_ski_rune_pen', 'cat_ski_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_ski_rune_chisel', 'cat_ski_rune_engrave', 'Ancient Rune Chisel'),
('tool_ski_rune_mold_set', 'cat_ski_rune_engrave', 'Ancient Rune Mold Set'),
('tool_ski_rune_engraver', 'cat_ski_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_ski_micro_engraver', 'cat_ski_rune_engrave', 'Micro Engraving Machine'),
('tool_ski_internal_engraver', 'cat_ski_rune_engrave', 'Internal Engraving Machine'),
('tool_ski_rune_analyzer', 'cat_ski_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_ski_assembly_table', 'cat_ski_assembly', 'Skill Assembly Table'),
('tool_ski_component_positioner', 'cat_ski_assembly', 'Component Positioner'),
('tool_ski_energy_welder', 'cat_ski_assembly', 'Energy Welding Machine'),
('tool_ski_mat_linker', 'cat_ski_assembly', 'Material Bonding Machine'),
('tool_ski_core_installer', 'cat_ski_assembly', 'Core Installation Machine'),
('tool_ski_circuit_installer', 'cat_ski_assembly', 'Circuit Installation Machine'),
('tool_ski_rune_installer', 'cat_ski_assembly', 'Rune Installation Machine'),
('tool_ski_struct_fastener', 'cat_ski_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_ski_energy_tank', 'cat_ski_energy', 'Skill Energy Tank'),
('tool_ski_energy_converter', 'cat_ski_energy', 'Energy Converter Unit'),
('tool_ski_energy_controller', 'cat_ski_energy', 'Energy Controller Unit'),
('tool_ski_energy_distributor', 'cat_ski_energy', 'Energy Distribution Unit'),
('tool_ski_energy_amplifier', 'cat_ski_energy', 'Energy Amplifier Unit'),
('tool_ski_pressure_reducer', 'cat_ski_energy', 'Energy Pressure Reducer'),
('tool_ski_energy_stabilizer', 'cat_ski_energy', 'Energy Stabilizer Unit'),
('tool_ski_energy_charger', 'cat_ski_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_ski_scanner', 'cat_ski_testing', 'Skill Structure Scanner'),
('tool_ski_mat_analyzer', 'cat_ski_testing', 'Material Testing Analyzer'),
('tool_ski_durability_tester', 'cat_ski_testing', 'Durability Tester'),
('tool_ski_conduction_tester', 'cat_ski_testing', 'Energy Conduction Tester'),
('tool_ski_rune_tester', 'cat_ski_testing', 'Rune Structure Tester'),
('tool_ski_core_tester', 'cat_ski_testing', 'Core Operation Tester'),
('tool_ski_leak_detector', 'cat_ski_testing', 'Energy Leak Detector'),
('tool_ski_sync_tester', 'cat_ski_testing', 'Synchronization Tester'),
('tool_ski_combat_simulator', 'cat_ski_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_ski_protective_coater', 'cat_ski_finishing', 'Protective Coating Machine'),
('tool_ski_finishing_polisher', 'cat_ski_finishing', 'Surface Finishing Polisher'),
('tool_ski_marking_machine', 'cat_ski_finishing', 'Marking & Stamping Machine'),
('tool_ski_sealing_machine', 'cat_ski_finishing', 'Skill Sealing Machine'),
('tool_ski_synchronizer', 'cat_ski_finishing', 'Skill Synchronizer Device'),
('tool_ski_packaging_machine', 'cat_ski_finishing', 'Skill Packaging Machine');

-- ========================================================
-- 42. SPIRIT BEASTS
-- ========================================================

-- 1. Game Architecture (SPIRIT_BEASTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_spirit_beast_1', 'Crafting Spirit Beasts', 'CRAFTING', 'SPIRIT_BEASTS', 'Spirit Beast Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_sbe_design', 'arch_spirit_beast_1', 'Design Tools'),
('cat_sbe_mat_process', 'arch_spirit_beast_1', 'Material Processing Tools'),
('cat_sbe_refining', 'arch_spirit_beast_1', 'Refining Tools'),
('cat_sbe_machining', 'arch_spirit_beast_1', 'Machining Tools'),
('cat_sbe_rune_engrave', 'arch_spirit_beast_1', 'Ancient Rune Engraving Tools'),
('cat_sbe_assembly', 'arch_spirit_beast_1', 'Assembly Tools'),
('cat_sbe_energy', 'arch_spirit_beast_1', 'Energy Tools'),
('cat_sbe_testing', 'arch_spirit_beast_1', 'Testing Tools'),
('cat_sbe_finishing', 'arch_spirit_beast_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_sbe_design_table', 'cat_sbe_design', 'Spirit Beast Design Table'),
('tool_sbe_struct_board', 'cat_sbe_design', 'Spirit Beast Structure Board'),
('tool_sbe_model_projector', 'cat_sbe_design', 'Spirit Beast Model Projector'),
('tool_sbe_struct_calculator', 'cat_sbe_design', 'Structure Calculator'),
('tool_sbe_energy_router', 'cat_sbe_design', 'Energy Routing Machine'),
('tool_sbe_struct_optimizer', 'cat_sbe_design', 'Structure Optimizer Machine'),
('tool_sbe_simulator', 'cat_sbe_design', 'Spirit Beast Simulator'),

-- 2. Material Processing Tools
('tool_sbe_mat_table', 'cat_sbe_mat_process', 'Material Processing Table'),
('tool_sbe_mat_cutter', 'cat_sbe_mat_process', 'Material Cutter Machine'),
('tool_sbe_mat_grinder', 'cat_sbe_mat_process', 'Material Grinding Machine'),
('tool_sbe_mat_separator', 'cat_sbe_mat_process', 'Material Separator Machine'),
('tool_sbe_mat_purifier', 'cat_sbe_mat_process', 'Material Purifying Machine'),
('tool_sbe_mat_roaster', 'cat_sbe_mat_process', 'Material Roasting Machine'),
('tool_sbe_mat_cooler', 'cat_sbe_mat_process', 'Material Cooling Machine'),
('tool_sbe_mat_press', 'cat_sbe_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_sbe_refining_furnace', 'cat_sbe_refining', 'Spirit Beast Refining Furnace'),
('tool_sbe_precision_furnace', 'cat_sbe_refining', 'Precision Thermal Furnace'),
('tool_sbe_multi_temp_furnace', 'cat_sbe_refining', 'Multi-Temperature Furnace'),
('tool_sbe_forging_hammer', 'cat_sbe_refining', 'Refining Forging Hammer'),
('tool_sbe_forging_machine', 'cat_sbe_refining', 'Spirit Beast Forging Machine'),
('tool_sbe_refining_press', 'cat_sbe_refining', 'Refining Press Machine'),
('tool_sbe_quenching_machine', 'cat_sbe_refining', 'Spirit Beast Quenching Machine'),
('tool_sbe_mat_stabilizer', 'cat_sbe_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_sbe_lathe', 'cat_sbe_machining', 'Spirit Beast Lathe Machine'),
('tool_sbe_milling_machine', 'cat_sbe_machining', 'Spirit Beast Milling Machine'),
('tool_sbe_drilling_machine', 'cat_sbe_machining', 'Spirit Beast Drilling Machine'),
('tool_sbe_micro_cutter', 'cat_sbe_machining', 'Micro Cutting Machine'),
('tool_sbe_polishing_machine', 'cat_sbe_machining', 'Spirit Beast Polishing Machine'),
('tool_sbe_struct_aligner', 'cat_sbe_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_sbe_rune_table', 'cat_sbe_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_sbe_rune_pen', 'cat_sbe_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_sbe_rune_chisel', 'cat_sbe_rune_engrave', 'Ancient Rune Chisel'),
('tool_sbe_rune_mold_set', 'cat_sbe_rune_engrave', 'Ancient Rune Mold Set'),
('tool_sbe_rune_engraver', 'cat_sbe_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_sbe_micro_engraver', 'cat_sbe_rune_engrave', 'Micro Engraving Machine'),
('tool_sbe_internal_engraver', 'cat_sbe_rune_engrave', 'Internal Engraving Machine'),
('tool_sbe_rune_analyzer', 'cat_sbe_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_sbe_assembly_table', 'cat_sbe_assembly', 'Spirit Beast Assembly Table'),
('tool_sbe_component_positioner', 'cat_sbe_assembly', 'Component Positioner'),
('tool_sbe_energy_welder', 'cat_sbe_assembly', 'Energy Welding Machine'),
('tool_sbe_mat_linker', 'cat_sbe_assembly', 'Material Bonding Machine'),
('tool_sbe_core_installer', 'cat_sbe_assembly', 'Core Installation Machine'),
('tool_sbe_circuit_installer', 'cat_sbe_assembly', 'Circuit Installation Machine'),
('tool_sbe_rune_installer', 'cat_sbe_assembly', 'Rune Installation Machine'),
('tool_sbe_struct_fastener', 'cat_sbe_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_sbe_energy_tank', 'cat_sbe_energy', 'Spirit Beast Energy Tank'),
('tool_sbe_energy_converter', 'cat_sbe_energy', 'Energy Converter Unit'),
('tool_sbe_energy_controller', 'cat_sbe_energy', 'Energy Controller Unit'),
('tool_sbe_energy_distributor', 'cat_sbe_energy', 'Energy Distribution Unit'),
('tool_sbe_energy_amplifier', 'cat_sbe_energy', 'Energy Amplifier Unit'),
('tool_sbe_pressure_reducer', 'cat_sbe_energy', 'Energy Pressure Reducer'),
('tool_sbe_energy_stabilizer', 'cat_sbe_energy', 'Energy Stabilizer Unit'),
('tool_sbe_energy_charger', 'cat_sbe_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_sbe_scanner', 'cat_sbe_testing', 'Spirit Beast Structure Scanner'),
('tool_sbe_mat_analyzer', 'cat_sbe_testing', 'Material Testing Analyzer'),
('tool_sbe_durability_tester', 'cat_sbe_testing', 'Durability Tester'),
('tool_sbe_conduction_tester', 'cat_sbe_testing', 'Energy Conduction Tester'),
('tool_sbe_rune_tester', 'cat_sbe_testing', 'Rune Structure Tester'),
('tool_sbe_core_tester', 'cat_sbe_testing', 'Core Operation Tester'),
('tool_sbe_leak_detector', 'cat_sbe_testing', 'Energy Leak Detector'),
('tool_sbe_sync_tester', 'cat_sbe_testing', 'Synchronization Tester'),
('tool_sbe_combat_simulator', 'cat_sbe_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_sbe_protective_coater', 'cat_sbe_finishing', 'Protective Coating Machine'),
('tool_sbe_finishing_polisher', 'cat_sbe_finishing', 'Surface Finishing Polisher'),
('tool_sbe_marking_machine', 'cat_sbe_finishing', 'Marking & Stamping Machine'),
('tool_sbe_sealing_machine', 'cat_sbe_finishing', 'Spirit Beast Sealing Machine'),
('tool_sbe_synchronizer', 'cat_sbe_finishing', 'Spirit Beast Synchronizer Device'),
('tool_sbe_packaging_machine', 'cat_sbe_finishing', 'Spirit Beast Packaging Machine');

-- ========================================================
-- 43. SPIRIT CARDS
-- ========================================================

-- 1. Game Architecture (SPIRIT_CARDS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_spirit_card_1', 'Crafting Spirit Card', 'CRAFTING', 'SPIRIT_CARDS', 'Spirit Card Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_sca_design', 'arch_spirit_card_1', 'Design Tools'),
('cat_sca_mat_process', 'arch_spirit_card_1', 'Material Processing Tools'),
('cat_sca_refining', 'arch_spirit_card_1', 'Refining Tools'),
('cat_sca_machining', 'arch_spirit_card_1', 'Machining Tools'),
('cat_sca_rune_engrave', 'arch_spirit_card_1', 'Ancient Rune Engraving Tools'),
('cat_sca_assembly', 'arch_spirit_card_1', 'Assembly Tools'),
('cat_sca_energy', 'arch_spirit_card_1', 'Energy Tools'),
('cat_sca_testing', 'arch_spirit_card_1', 'Testing Tools'),
('cat_sca_finishing', 'arch_spirit_card_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_sca_design_table', 'cat_sca_design', 'Spirit Card Design Table'),
('tool_sca_struct_board', 'cat_sca_design', 'Spirit Card Structure Board'),
('tool_sca_model_projector', 'cat_sca_design', 'Spirit Card Model Projector'),
('tool_sca_struct_calculator', 'cat_sca_design', 'Structure Calculator'),
('tool_sca_energy_router', 'cat_sca_design', 'Energy Routing Machine'),
('tool_sca_struct_optimizer', 'cat_sca_design', 'Structure Optimizer Machine'),
('tool_sca_simulator', 'cat_sca_design', 'Spirit Card Simulator'),

-- 2. Material Processing Tools
('tool_sca_mat_table', 'cat_sca_mat_process', 'Material Processing Table'),
('tool_sca_mat_cutter', 'cat_sca_mat_process', 'Material Cutter Machine'),
('tool_sca_mat_grinder', 'cat_sca_mat_process', 'Material Grinding Machine'),
('tool_sca_mat_separator', 'cat_sca_mat_process', 'Material Separator Machine'),
('tool_sca_mat_purifier', 'cat_sca_mat_process', 'Material Purifying Machine'),
('tool_sca_mat_roaster', 'cat_sca_mat_process', 'Material Roasting Machine'),
('tool_sca_mat_cooler', 'cat_sca_mat_process', 'Material Cooling Machine'),
('tool_sca_mat_press', 'cat_sca_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_sca_refining_furnace', 'cat_sca_refining', 'Spirit Card Refining Furnace'),
('tool_sca_precision_furnace', 'cat_sca_refining', 'Precision Thermal Furnace'),
('tool_sca_multi_temp_furnace', 'cat_sca_refining', 'Multi-Temperature Furnace'),
('tool_sca_forging_hammer', 'cat_sca_refining', 'Refining Forging Hammer'),
('tool_sca_forging_machine', 'cat_sca_refining', 'Spirit Card Forging Machine'),
('tool_sca_refining_press', 'cat_sca_refining', 'Refining Press Machine'),
('tool_sca_quenching_machine', 'cat_sca_refining', 'Spirit Card Quenching Machine'),
('tool_sca_mat_stabilizer', 'cat_sca_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_sca_lathe', 'cat_sca_machining', 'Spirit Card Lathe Machine'),
('tool_sca_milling_machine', 'cat_sca_machining', 'Spirit Card Milling Machine'),
('tool_sca_drilling_machine', 'cat_sca_machining', 'Spirit Card Drilling Machine'),
('tool_sca_micro_cutter', 'cat_sca_machining', 'Micro Cutting Machine'),
('tool_sca_polishing_machine', 'cat_sca_machining', 'Spirit Card Polishing Machine'),
('tool_sca_struct_aligner', 'cat_sca_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_sca_rune_table', 'cat_sca_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_sca_rune_pen', 'cat_sca_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_sca_rune_chisel', 'cat_sca_rune_engrave', 'Ancient Rune Chisel'),
('tool_sca_rune_mold_set', 'cat_sca_rune_engrave', 'Ancient Rune Mold Set'),
('tool_sca_rune_engraver', 'cat_sca_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_sca_micro_engraver', 'cat_sca_rune_engrave', 'Micro Engraving Machine'),
('tool_sca_internal_engraver', 'cat_sca_rune_engrave', 'Internal Engraving Machine'),
('tool_sca_rune_analyzer', 'cat_sca_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_sca_assembly_table', 'cat_sca_assembly', 'Spirit Card Assembly Table'),
('tool_sca_component_positioner', 'cat_sca_assembly', 'Component Positioner'),
('tool_sca_energy_welder', 'cat_sca_assembly', 'Energy Welding Machine'),
('tool_sca_mat_linker', 'cat_sca_assembly', 'Material Bonding Machine'),
('tool_sca_core_installer', 'cat_sca_assembly', 'Core Installation Machine'),
('tool_sca_circuit_installer', 'cat_sca_assembly', 'Circuit Installation Machine'),
('tool_sca_rune_installer', 'cat_sca_assembly', 'Rune Installation Machine'),
('tool_sca_struct_fastener', 'cat_sca_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_sca_energy_tank', 'cat_sca_energy', 'Spirit Card Energy Tank'),
('tool_sca_energy_converter', 'cat_sca_energy', 'Energy Converter Unit'),
('tool_sca_energy_controller', 'cat_sca_energy', 'Energy Controller Unit'),
('tool_sca_energy_distributor', 'cat_sca_energy', 'Energy Distribution Unit'),
('tool_sca_energy_amplifier', 'cat_sca_energy', 'Energy Amplifier Unit'),
('tool_sca_pressure_reducer', 'cat_sca_energy', 'Energy Pressure Reducer'),
('tool_sca_energy_stabilizer', 'cat_sca_energy', 'Energy Stabilizer Unit'),
('tool_sca_energy_charger', 'cat_sca_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_sca_scanner', 'cat_sca_testing', 'Spirit Card Structure Scanner'),
('tool_sca_mat_analyzer', 'cat_sca_testing', 'Material Testing Analyzer'),
('tool_sca_durability_tester', 'cat_sca_testing', 'Durability Tester'),
('tool_sca_conduction_tester', 'cat_sca_testing', 'Energy Conduction Tester'),
('tool_sca_rune_tester', 'cat_sca_testing', 'Rune Structure Tester'),
('tool_sca_core_tester', 'cat_sca_testing', 'Core Operation Tester'),
('tool_sca_leak_detector', 'cat_sca_testing', 'Energy Leak Detector'),
('tool_sca_sync_tester', 'cat_sca_testing', 'Synchronization Tester'),
('tool_sca_combat_simulator', 'cat_sca_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_sca_protective_coater', 'cat_sca_finishing', 'Protective Coating Machine'),
('tool_sca_finishing_polisher', 'cat_sca_finishing', 'Surface Finishing Polisher'),
('tool_sca_marking_machine', 'cat_sca_finishing', 'Marking & Stamping Machine'),
('tool_sca_sealing_machine', 'cat_sca_finishing', 'Spirit Card Sealing Machine'),
('tool_sca_synchronizer', 'cat_sca_finishing', 'Spirit Card Synchronizer Device'),
('tool_sca_packaging_machine', 'cat_sca_finishing', 'Spirit Card Packaging Machine');

-- ========================================================
-- 44. SYMBOLS
-- ========================================================

-- 1. Game Architecture (SYMBOLS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_symbol_1', 'Crafting Symbols', 'CRAFTING', 'SYMBOLS', 'Symbol Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_sym_design', 'arch_symbol_1', 'Design Tools'),
('cat_sym_mat_process', 'arch_symbol_1', 'Material Processing Tools'),
('cat_sym_refining', 'arch_symbol_1', 'Refining Tools'),
('cat_sym_machining', 'arch_symbol_1', 'Machining Tools'),
('cat_sym_rune_engrave', 'arch_symbol_1', 'Ancient Rune Engraving Tools'),
('cat_sym_assembly', 'arch_symbol_1', 'Assembly Tools'),
('cat_sym_energy', 'arch_symbol_1', 'Energy Tools'),
('cat_sym_testing', 'arch_symbol_1', 'Testing Tools'),
('cat_sym_finishing', 'arch_symbol_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_sym_design_table', 'cat_sym_design', 'Symbol Design Table'),
('tool_sym_struct_board', 'cat_sym_design', 'Symbol Structure Board'),
('tool_sym_model_projector', 'cat_sym_design', 'Symbol Model Projector'),
('tool_sym_struct_calculator', 'cat_sym_design', 'Structure Calculator'),
('tool_sym_energy_router', 'cat_sym_design', 'Energy Routing Machine'),
('tool_sym_struct_optimizer', 'cat_sym_design', 'Structure Optimizer Machine'),
('tool_sym_simulator', 'cat_sym_design', 'Symbol Simulator'),

-- 2. Material Processing Tools
('tool_sym_mat_table', 'cat_sym_mat_process', 'Material Processing Table'),
('tool_sym_mat_cutter', 'cat_sym_mat_process', 'Material Cutter Machine'),
('tool_sym_mat_grinder', 'cat_sym_mat_process', 'Material Grinding Machine'),
('tool_sym_mat_separator', 'cat_sym_mat_process', 'Material Separator Machine'),
('tool_sym_mat_purifier', 'cat_sym_mat_process', 'Material Purifying Machine'),
('tool_sym_mat_roaster', 'cat_sym_mat_process', 'Material Roasting Machine'),
('tool_sym_mat_cooler', 'cat_sym_mat_process', 'Material Cooling Machine'),
('tool_sym_mat_press', 'cat_sym_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_sym_refining_furnace', 'cat_sym_refining', 'Symbol Refining Furnace'),
('tool_sym_precision_furnace', 'cat_sym_refining', 'Precision Thermal Furnace'),
('tool_sym_multi_temp_furnace', 'cat_sym_refining', 'Multi-Temperature Furnace'),
('tool_sym_forging_hammer', 'cat_sym_refining', 'Refining Forging Hammer'),
('tool_sym_forging_machine', 'cat_sym_refining', 'Symbol Forging Machine'),
('tool_sym_refining_press', 'cat_sym_refining', 'Refining Press Machine'),
('tool_sym_quenching_machine', 'cat_sym_refining', 'Symbol Quenching Machine'),
('tool_sym_mat_stabilizer', 'cat_sym_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_sym_lathe', 'cat_sym_machining', 'Symbol Lathe Machine'),
('tool_sym_milling_machine', 'cat_sym_machining', 'Symbol Milling Machine'),
('tool_sym_drilling_machine', 'cat_sym_machining', 'Symbol Drilling Machine'),
('tool_sym_micro_cutter', 'cat_sym_machining', 'Micro Cutting Machine'),
('tool_sym_polishing_machine', 'cat_sym_machining', 'Symbol Polishing Machine'),
('tool_sym_struct_aligner', 'cat_sym_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_sym_rune_table', 'cat_sym_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_sym_rune_pen', 'cat_sym_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_sym_rune_chisel', 'cat_sym_rune_engrave', 'Ancient Rune Chisel'),
('tool_sym_rune_mold_set', 'cat_sym_rune_engrave', 'Ancient Rune Mold Set'),
('tool_sym_rune_engraver', 'cat_sym_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_sym_micro_engraver', 'cat_sym_rune_engrave', 'Micro Engraving Machine'),
('tool_sym_internal_engraver', 'cat_sym_rune_engrave', 'Internal Engraving Machine'),
('tool_sym_rune_analyzer', 'cat_sym_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_sym_assembly_table', 'cat_sym_assembly', 'Symbol Assembly Table'),
('tool_sym_component_positioner', 'cat_sym_assembly', 'Component Positioner'),
('tool_sym_energy_welder', 'cat_sym_assembly', 'Energy Welding Machine'),
('tool_sym_mat_linker', 'cat_sym_assembly', 'Material Bonding Machine'),
('tool_sym_core_installer', 'cat_sym_assembly', 'Core Installation Machine'),
('tool_sym_circuit_installer', 'cat_sym_assembly', 'Circuit Installation Machine'),
('tool_sym_rune_installer', 'cat_sym_assembly', 'Rune Installation Machine'),
('tool_sym_struct_fastener', 'cat_sym_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_sym_energy_tank', 'cat_sym_energy', 'Symbol Energy Tank'),
('tool_sym_energy_converter', 'cat_sym_energy', 'Energy Converter Unit'),
('tool_sym_energy_controller', 'cat_sym_energy', 'Energy Controller Unit'),
('tool_sym_energy_distributor', 'cat_sym_energy', 'Energy Distribution Unit'),
('tool_sym_energy_amplifier', 'cat_sym_energy', 'Energy Amplifier Unit'),
('tool_sym_pressure_reducer', 'cat_sym_energy', 'Energy Pressure Reducer'),
('tool_sym_energy_stabilizer', 'cat_sym_energy', 'Energy Stabilizer Unit'),
('tool_sym_energy_charger', 'cat_sym_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_sym_scanner', 'cat_sym_testing', 'Symbol Structure Scanner'),
('tool_sym_mat_analyzer', 'cat_sym_testing', 'Material Testing Analyzer'),
('tool_sym_durability_tester', 'cat_sym_testing', 'Durability Tester'),
('tool_sym_conduction_tester', 'cat_sym_testing', 'Energy Conduction Tester'),
('tool_sym_rune_tester', 'cat_sym_testing', 'Rune Structure Tester'),
('tool_sym_core_tester', 'cat_sym_testing', 'Core Operation Tester'),
('tool_sym_leak_detector', 'cat_sym_testing', 'Energy Leak Detector'),
('tool_sym_sync_tester', 'cat_sym_testing', 'Synchronization Tester'),
('tool_sym_combat_simulator', 'cat_sym_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_sym_protective_coater', 'cat_sym_finishing', 'Protective Coating Machine'),
('tool_sym_finishing_polisher', 'cat_sym_finishing', 'Surface Finishing Polisher'),
('tool_sym_marking_machine', 'cat_sym_finishing', 'Marking & Stamping Machine'),
('tool_sym_sealing_machine', 'cat_sym_finishing', 'Symbol Sealing Machine'),
('tool_sym_synchronizer', 'cat_sym_finishing', 'Symbol Synchronizer Device'),
('tool_sym_packaging_machine', 'cat_sym_finishing', 'Symbol Packaging Machine');

-- ========================================================
-- 45. TALISMANS
-- ========================================================

-- 1. Game Architecture (TALISMANS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_talisman_1', 'Crafting Talismans', 'CRAFTING', 'TALISMANS', 'Talisman and Rune Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (10 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_tal_design', 'arch_talisman_1', 'Design & Analysis Tools'),
('cat_tal_prep_mat', 'arch_talisman_1', 'Material Preparation Tools'),
('cat_tal_prep_eng', 'arch_talisman_1', 'Energy Preparation Tools'),
('cat_tal_layer', 'arch_talisman_1', 'Layer Processing Tools'),
('cat_tal_run_engrave', 'arch_talisman_1', 'Rune Engraving Tools'),
('cat_tal_circuit', 'arch_talisman_1', 'Energy Conduction Tools'),
('cat_tal_protect', 'arch_talisman_1', 'Coating & Protection Tools'),
('cat_tal_activate', 'arch_talisman_1', 'Activation & Testing Tools'),
('cat_tal_simulate', 'arch_talisman_1', 'Simulation & Trial Tools'),
('cat_tal_seal', 'arch_talisman_1', 'Finishing & Sealing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design and Analysis Tools
('tool_tal_talisman_design_table', 'cat_tal_design', 'Talisman Design Table'),
('tool_tal_talisman_simulator', 'cat_tal_design', 'Talisman Simulator'),
('tool_tal_run_analyzer', 'cat_tal_design', 'Rune Analyzer'),
('tool_tal_energy_calculator', 'cat_tal_design', 'Energy Calculator'),
('tool_tal_structural_designer', 'cat_tal_design', 'Structural Design Device'),

-- 2. Material Preparation Tools
('tool_tal_mat_analyzer', 'cat_tal_prep_mat', 'Material Analyzer'),
('tool_tal_paper_cutter', 'cat_tal_prep_mat', 'Talisman Paper Cutter'),
('tool_tal_paper_processor', 'cat_tal_prep_mat', 'Paper Processing Machine'),
('tool_tal_energy_refiner', 'cat_tal_prep_mat', 'Energy Refining Machine'),
('tool_tal_mat_stabilizer', 'cat_tal_prep_mat', 'Material Stabilizer'),

-- 3. Energy Preparation Tools
('tool_tal_energy_container', 'cat_tal_prep_eng', 'Talisman Energy Container'),
('tool_tal_energy_feeder', 'cat_tal_prep_eng', 'Energy Feeder'),
('tool_tal_energy_adjuster', 'cat_tal_prep_eng', 'Energy Adjustment Device'),
('tool_tal_energy_stabilizer', 'cat_tal_prep_eng', 'Energy Stabilizer Unit'),
('tool_tal_energy_tester', 'cat_tal_prep_eng', 'Energy Testing Device'),

-- 4. Layer Separation and Processing Tools
('tool_tal_layer_sep_table', 'cat_tal_layer', 'Talisman Layer Separation Table'),
('tool_tal_mat_separator', 'cat_tal_layer', 'Material Separator'),
('tool_tal_layer_press', 'cat_tal_layer', 'Layer Pressing Machine'),
('tool_tal_layer_aligner', 'cat_tal_layer', 'Layer Alignment Device'),
('tool_tal_bond_tester', 'cat_tal_layer', 'Bonding Tester'),

-- 5. Ancient Rune Engraving Tools
('tool_tal_engraving_table', 'cat_tal_run_engrave', 'Talisman Engraving Table'),
('tool_tal_talisman_pen', 'cat_tal_run_engrave', 'Talisman Drawing Pen'),
('tool_tal_run_engraver', 'cat_tal_run_engrave', 'Rune Engraving Machine'),
('tool_tal_engraving_template', 'cat_tal_run_engrave', 'Engraving Template Frame'),
('tool_tal_talisman_magnifier', 'cat_tal_run_engrave', 'Talisman Magnifying Glass'),
('tool_tal_talisman_ruler', 'cat_tal_run_engrave', 'Talisman Measuring Ruler'),
('tool_tal_run_adjuster', 'cat_tal_run_engrave', 'Rune Adjustment Device'),

-- 6. Energy Circuit and Conduction Tools
('tool_tal_circuit_maker', 'cat_tal_circuit', 'Energy Circuit Generator'),
('tool_tal_energy_conductor', 'cat_tal_circuit', 'Energy Conduction Device'),
('tool_tal_energy_distributor', 'cat_tal_circuit', 'Energy Distribution Device'),
('tool_tal_circuit_stabilizer', 'cat_tal_circuit', 'Circuit Stabilizer Unit'),
('tool_tal_circuit_tester', 'cat_tal_circuit', 'Circuit Testing Device'),

-- 7. Coating and Protection Tools
('tool_tal_wax_container', 'cat_tal_protect', 'Talisman Wax Container'),
('tool_tal_wax_coater', 'cat_tal_protect', 'Wax Coating Device'),
('tool_tal_protective_coater', 'cat_tal_protect', 'Protective Coating Machine'),
('tool_tal_protective_press', 'cat_tal_protect', 'Protective Pressing Device'),
('tool_tal_drying_device', 'cat_tal_protect', 'Drying Device'),

-- 8. Activation and Testing Tools
('tool_tal_activator', 'cat_tal_activate', 'Talisman Activation Device'),
('tool_tal_talisman_scanner', 'cat_tal_activate', 'Talisman Structure Scanner'),
('tool_tal_run_tester', 'cat_tal_activate', 'Rune Testing Device'),
('tool_tal_leak_detector', 'cat_tal_activate', 'Energy Leak Detector'),
('tool_tal_stability_tester', 'cat_tal_activate', 'Structural Stability Tester'),
('tool_tal_efficiency_meter', 'cat_tal_activate', 'Efficiency Meter'),

-- 9. Simulation and Trial Tools
('tool_tal_effect_simulator', 'cat_tal_simulate', 'Effect Simulator'),
('tool_tal_offense_simulator', 'cat_tal_simulate', 'Offensive Effect Simulator'),
('tool_tal_defense_simulator', 'cat_tal_simulate', 'Defensive Effect Simulator'),
('tool_tal_support_simulator', 'cat_tal_simulate', 'Support Effect Simulator'),
('tool_tal_power_tester', 'cat_tal_simulate', 'Power Capacity Tester'),
('tool_tal_duration_tester', 'cat_tal_simulate', 'Duration Tester'),

-- 10. Finishing and Sealing Tools
('tool_tal_finishing_table', 'cat_tal_seal', 'Talisman Finishing Table'),
('tool_tal_final_aligner', 'cat_tal_seal', 'Final Alignment Device'),
('tool_tal_sealing_machine', 'cat_tal_seal', 'Talisman Sealing Machine'),
('tool_tal_marking_device', 'cat_tal_seal', 'Talisman Marking Device'),
('tool_tal_final_inspector', 'cat_tal_seal', 'Final Inspection Device');

-- ========================================================
-- 46. TECHNOLOGIES
-- ========================================================

-- 1. Game Architecture (TECHNOLOGIES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_technology_1', 'Crafting Technologies', 'CRAFTING', 'TECHNOLOGIES', 'Technology Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_tec_design', 'arch_technology_1', 'Design Tools'),
('cat_tec_mat_process', 'arch_technology_1', 'Material Processing Tools'),
('cat_tec_refining', 'arch_technology_1', 'Refining Tools'),
('cat_tec_machining', 'arch_technology_1', 'Machining Tools'),
('cat_tec_rune_engrave', 'arch_technology_1', 'Ancient Rune Engraving Tools'),
('cat_tec_assembly', 'arch_technology_1', 'Assembly Tools'),
('cat_tec_energy', 'arch_technology_1', 'Energy Tools'),
('cat_tec_testing', 'arch_technology_1', 'Testing Tools'),
('cat_tec_finishing', 'arch_technology_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_tec_design_table', 'cat_tec_design', 'Technology Design Table'),
('tool_tec_struct_board', 'cat_tec_design', 'Technology Structure Board'),
('tool_tec_model_projector', 'cat_tec_design', 'Technology Model Projector'),
('tool_tec_struct_calculator', 'cat_tec_design', 'Structure Calculator'),
('tool_tec_energy_router', 'cat_tec_design', 'Energy Routing Machine'),
('tool_tec_struct_optimizer', 'cat_tec_design', 'Structure Optimizer Machine'),
('tool_tec_simulator', 'cat_tec_design', 'Technology Simulator'),

-- 2. Material Processing Tools
('tool_tec_mat_table', 'cat_tec_mat_process', 'Material Processing Table'),
('tool_tec_mat_cutter', 'cat_tec_mat_process', 'Material Cutter Machine'),
('tool_tec_mat_grinder', 'cat_tec_mat_process', 'Material Grinding Machine'),
('tool_tec_mat_separator', 'cat_tec_mat_process', 'Material Separator Machine'),
('tool_tec_mat_purifier', 'cat_tec_mat_process', 'Material Purifying Machine'),
('tool_tec_mat_roaster', 'cat_tec_mat_process', 'Material Roasting Machine'),
('tool_tec_mat_cooler', 'cat_tec_mat_process', 'Material Cooling Machine'),
('tool_tec_mat_press', 'cat_tec_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_tec_refining_furnace', 'cat_tec_refining', 'Technology Refining Furnace'),
('tool_tec_precision_furnace', 'cat_tec_refining', 'Precision Thermal Furnace'),
('tool_tec_multi_temp_furnace', 'cat_tec_refining', 'Multi-Temperature Furnace'),
('tool_tec_forging_hammer', 'cat_tec_refining', 'Refining Forging Hammer'),
('tool_tec_forging_machine', 'cat_tec_refining', 'Technology Forging Machine'),
('tool_tec_refining_press', 'cat_tec_refining', 'Refining Press Machine'),
('tool_tec_quenching_machine', 'cat_tec_refining', 'Technology Quenching Machine'),
('tool_tec_mat_stabilizer', 'cat_tec_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_tec_lathe', 'cat_tec_machining', 'Technology Lathe Machine'),
('tool_tec_milling_machine', 'cat_tec_machining', 'Technology Milling Machine'),
('tool_tec_drilling_machine', 'cat_tec_machining', 'Technology Drilling Machine'),
('tool_tec_micro_cutter', 'cat_tec_machining', 'Micro Cutting Machine'),
('tool_tec_polishing_machine', 'cat_tec_machining', 'Technology Polishing Machine'),
('tool_tec_struct_aligner', 'cat_tec_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_tec_rune_table', 'cat_tec_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_tec_rune_pen', 'cat_tec_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_tec_rune_chisel', 'cat_tec_rune_engrave', 'Ancient Rune Chisel'),
('tool_tec_rune_mold_set', 'cat_tec_rune_engrave', 'Ancient Rune Mold Set'),
('tool_tec_rune_engraver', 'cat_tec_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_tec_micro_engraver', 'cat_tec_rune_engrave', 'Micro Engraving Machine'),
('tool_tec_internal_engraver', 'cat_tec_rune_engrave', 'Internal Engraving Machine'),
('tool_tec_rune_analyzer', 'cat_tec_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_tec_assembly_table', 'cat_tec_assembly', 'Technology Assembly Table'),
('tool_tec_component_positioner', 'cat_tec_assembly', 'Component Positioner'),
('tool_tec_energy_welder', 'cat_tec_assembly', 'Energy Welding Machine'),
('tool_tec_mat_linker', 'cat_tec_assembly', 'Material Bonding Machine'),
('tool_tec_core_installer', 'cat_tec_assembly', 'Core Installation Machine'),
('tool_tec_circuit_installer', 'cat_tec_assembly', 'Circuit Installation Machine'),
('tool_tec_rune_installer', 'cat_tec_assembly', 'Rune Installation Machine'),
('tool_tec_struct_fastener', 'cat_tec_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_tec_energy_tank', 'cat_tec_energy', 'Technology Energy Tank'),
('tool_tec_energy_converter', 'cat_tec_energy', 'Energy Converter Unit'),
('tool_tec_energy_controller', 'cat_tec_energy', 'Energy Controller Unit'),
('tool_tec_energy_distributor', 'cat_tec_energy', 'Energy Distribution Unit'),
('tool_tec_energy_amplifier', 'cat_tec_energy', 'Energy Amplifier Unit'),
('tool_tec_pressure_reducer', 'cat_tec_energy', 'Energy Pressure Reducer'),
('tool_tec_energy_stabilizer', 'cat_tec_energy', 'Energy Stabilizer Unit'),
('tool_tec_energy_charger', 'cat_tec_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_tec_scanner', 'cat_tec_testing', 'Technology Structure Scanner'),
('tool_tec_mat_analyzer', 'cat_tec_testing', 'Material Testing Analyzer'),
('tool_tec_durability_tester', 'cat_tec_testing', 'Durability Tester'),
('tool_tec_conduction_tester', 'cat_tec_testing', 'Energy Conduction Tester'),
('tool_tec_rune_tester', 'cat_tec_testing', 'Rune Structure Tester'),
('tool_tec_core_tester', 'cat_tec_testing', 'Core Operation Tester'),
('tool_tec_leak_detector', 'cat_tec_testing', 'Energy Leak Detector'),
('tool_tec_sync_tester', 'cat_tec_testing', 'Synchronization Tester'),
('tool_tec_combat_simulator', 'cat_tec_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_tec_protective_coater', 'cat_tec_finishing', 'Protective Coating Machine'),
('tool_tec_finishing_polisher', 'cat_tec_finishing', 'Surface Finishing Polisher'),
('tool_tec_marking_machine', 'cat_tec_finishing', 'Marking & Stamping Machine'),
('tool_tec_sealing_machine', 'cat_tec_finishing', 'Technology Sealing Machine'),
('tool_tec_synchronizer', 'cat_tec_finishing', 'Technology Synchronizer Device'),
('tool_tec_packaging_machine', 'cat_tec_finishing', 'Technology Packaging Machine');

-- ========================================================
-- 47. TITLES
-- ========================================================

-- 1. Game Architecture (TITLES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_title_1', 'Crafting Titles', 'CRAFTING', 'TITLES', 'Title Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_tit_design', 'arch_title_1', 'Design Tools'),
('cat_tit_mat_process', 'arch_title_1', 'Material Processing Tools'),
('cat_tit_refining', 'arch_title_1', 'Refining Tools'),
('cat_tit_machining', 'arch_title_1', 'Machining Tools'),
('cat_tit_rune_engrave', 'arch_title_1', 'Ancient Rune Engraving Tools'),
('cat_tit_assembly', 'arch_title_1', 'Assembly Tools'),
('cat_tit_energy', 'arch_title_1', 'Energy Tools'),
('cat_tit_testing', 'arch_title_1', 'Testing Tools'),
('cat_tit_finishing', 'arch_title_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_tit_design_table', 'cat_tit_design', 'Title Design Table'),
('tool_tit_struct_board', 'cat_tit_design', 'Title Structure Board'),
('tool_tit_model_projector', 'cat_tit_design', 'Title Model Projector'),
('tool_tit_struct_calculator', 'cat_tit_design', 'Structure Calculator'),
('tool_tit_energy_router', 'cat_tit_design', 'Energy Routing Machine'),
('tool_tit_struct_optimizer', 'cat_tit_design', 'Structure Optimizer Machine'),
('tool_tit_simulator', 'cat_tit_design', 'Title Simulator'),

-- 2. Material Processing Tools
('tool_tit_mat_table', 'cat_tit_mat_process', 'Material Processing Table'),
('tool_tit_mat_cutter', 'cat_tit_mat_process', 'Material Cutter Machine'),
('tool_tit_mat_grinder', 'cat_tit_mat_process', 'Material Grinding Machine'),
('tool_tit_mat_separator', 'cat_tit_mat_process', 'Material Separator Machine'),
('tool_tit_mat_purifier', 'cat_tit_mat_process', 'Material Purifying Machine'),
('tool_tit_mat_roaster', 'cat_tit_mat_process', 'Material Roasting Machine'),
('tool_tit_mat_cooler', 'cat_tit_mat_process', 'Material Cooling Machine'),
('tool_tit_mat_press', 'cat_tit_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_tit_refining_furnace', 'cat_tit_refining', 'Title Refining Furnace'),
('tool_tit_precision_furnace', 'cat_tit_refining', 'Precision Thermal Furnace'),
('tool_tit_multi_temp_furnace', 'cat_tit_refining', 'Multi-Temperature Furnace'),
('tool_tit_forging_hammer', 'cat_tit_refining', 'Refining Forging Hammer'),
('tool_tit_forging_machine', 'cat_tit_refining', 'Title Forging Machine'),
('tool_tit_refining_press', 'cat_tit_refining', 'Refining Press Machine'),
('tool_tit_quenching_machine', 'cat_tit_refining', 'Title Quenching Machine'),
('tool_tit_mat_stabilizer', 'cat_tit_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_tit_lathe', 'cat_tit_machining', 'Title Lathe Machine'),
('tool_tit_milling_machine', 'cat_tit_machining', 'Title Milling Machine'),
('tool_tit_drilling_machine', 'cat_tit_machining', 'Title Drilling Machine'),
('tool_tit_micro_cutter', 'cat_tit_machining', 'Micro Cutting Machine'),
('tool_tit_polishing_machine', 'cat_tit_machining', 'Title Polishing Machine'),
('tool_tit_struct_aligner', 'cat_tit_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_tit_rune_table', 'cat_tit_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_tit_rune_pen', 'cat_tit_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_tit_rune_chisel', 'cat_tit_rune_engrave', 'Ancient Rune Chisel'),
('tool_tit_rune_mold_set', 'cat_tit_rune_engrave', 'Ancient Rune Mold Set'),
('tool_tit_rune_engraver', 'cat_tit_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_tit_micro_engraver', 'cat_tit_rune_engrave', 'Micro Engraving Machine'),
('tool_tit_internal_engraver', 'cat_tit_rune_engrave', 'Internal Engraving Machine'),
('tool_tit_rune_analyzer', 'cat_tit_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_tit_assembly_table', 'cat_tit_assembly', 'Title Assembly Table'),
('tool_tit_component_positioner', 'cat_tit_assembly', 'Component Positioner'),
('tool_tit_energy_welder', 'cat_tit_assembly', 'Energy Welding Machine'),
('tool_tit_mat_linker', 'cat_tit_assembly', 'Material Bonding Machine'),
('tool_tit_core_installer', 'cat_tit_assembly', 'Core Installation Machine'),
('tool_tit_circuit_installer', 'cat_tit_assembly', 'Circuit Installation Machine'),
('tool_tit_rune_installer', 'cat_tit_assembly', 'Rune Installation Machine'),
('tool_tit_struct_fastener', 'cat_tit_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_tit_energy_tank', 'cat_tit_energy', 'Title Energy Tank'),
('tool_tit_energy_converter', 'cat_tit_energy', 'Energy Converter Unit'),
('tool_tit_energy_controller', 'cat_tit_energy', 'Energy Controller Unit'),
('tool_tit_energy_distributor', 'cat_tit_energy', 'Energy Distribution Unit'),
('tool_tit_energy_amplifier', 'cat_tit_energy', 'Energy Amplifier Unit'),
('tool_tit_pressure_reducer', 'cat_tit_energy', 'Energy Pressure Reducer'),
('tool_tit_energy_stabilizer', 'cat_tit_energy', 'Energy Stabilizer Unit'),
('tool_tit_energy_charger', 'cat_tit_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_tit_scanner', 'cat_tit_testing', 'Title Structure Scanner'),
('tool_tit_mat_analyzer', 'cat_tit_testing', 'Material Testing Analyzer'),
('tool_tit_durability_tester', 'cat_tit_testing', 'Durability Tester'),
('tool_tit_conduction_tester', 'cat_tit_testing', 'Energy Conduction Tester'),
('tool_tit_rune_tester', 'cat_tit_testing', 'Rune Structure Tester'),
('tool_tit_core_tester', 'cat_tit_testing', 'Core Operation Tester'),
('tool_tit_leak_detector', 'cat_tit_testing', 'Energy Leak Detector'),
('tool_tit_sync_tester', 'cat_tit_testing', 'Synchronization Tester'),
('tool_tit_combat_simulator', 'cat_tit_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_tit_protective_coater', 'cat_tit_finishing', 'Protective Coating Machine'),
('tool_tit_finishing_polisher', 'cat_tit_finishing', 'Surface Finishing Polisher'),
('tool_tit_marking_machine', 'cat_tit_finishing', 'Marking & Stamping Machine'),
('tool_tit_sealing_machine', 'cat_tit_finishing', 'Title Sealing Machine'),
('tool_tit_synchronizer', 'cat_tit_finishing', 'Title Synchronizer Device'),
('tool_tit_packaging_machine', 'cat_tit_finishing', 'Title Packaging Machine');

-- ========================================================
-- 48. VEHICLES
-- ========================================================

-- 1. Game Architecture (VEHICLES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_vehicle_1', 'Crafting Vehicles', 'CRAFTING', 'VEHICLES', 'Vehicle Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_veh_design', 'arch_vehicle_1', 'Design Tools'),
('cat_veh_mat_process', 'arch_vehicle_1', 'Material Processing Tools'),
('cat_veh_refining', 'arch_vehicle_1', 'Refining Tools'),
('cat_veh_machining', 'arch_vehicle_1', 'Machining Tools'),
('cat_veh_rune_engrave', 'arch_vehicle_1', 'Ancient Rune Engraving Tools'),
('cat_veh_assembly', 'arch_vehicle_1', 'Assembly Tools'),
('cat_veh_energy', 'arch_vehicle_1', 'Energy Tools'),
('cat_veh_testing', 'arch_vehicle_1', 'Testing Tools'),
('cat_veh_finishing', 'arch_vehicle_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_veh_design_table', 'cat_veh_design', 'Vehicle Design Table'),
('tool_veh_struct_board', 'cat_veh_design', 'Vehicle Structure Board'),
('tool_veh_model_projector', 'cat_veh_design', 'Vehicle Model Projector'),
('tool_veh_struct_calculator', 'cat_veh_design', 'Structure Calculator'),
('tool_veh_energy_router', 'cat_veh_design', 'Energy Routing Machine'),
('tool_veh_struct_optimizer', 'cat_veh_design', 'Structure Optimizer Machine'),
('tool_veh_simulator', 'cat_veh_design', 'Vehicle Simulator'),

-- 2. Material Processing Tools
('tool_veh_mat_table', 'cat_veh_mat_process', 'Material Processing Table'),
('tool_veh_mat_cutter', 'cat_veh_mat_process', 'Material Cutter Machine'),
('tool_veh_mat_grinder', 'cat_veh_mat_process', 'Material Grinding Machine'),
('tool_veh_mat_separator', 'cat_veh_mat_process', 'Material Separator Machine'),
('tool_veh_mat_purifier', 'cat_veh_mat_process', 'Material Purifying Machine'),
('tool_veh_mat_roaster', 'cat_veh_mat_process', 'Material Roasting Machine'),
('tool_veh_mat_cooler', 'cat_veh_mat_process', 'Material Cooling Machine'),
('tool_veh_mat_press', 'cat_veh_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_veh_refining_furnace', 'cat_veh_refining', 'Vehicle Refining Furnace'),
('tool_veh_precision_furnace', 'cat_veh_refining', 'Precision Thermal Furnace'),
('tool_veh_multi_temp_furnace', 'cat_veh_refining', 'Multi-Temperature Furnace'),
('tool_veh_forging_hammer', 'cat_veh_refining', 'Refining Forging Hammer'),
('tool_veh_forging_machine', 'cat_veh_refining', 'Vehicle Forging Machine'),
('tool_veh_refining_press', 'cat_veh_refining', 'Refining Press Machine'),
('tool_veh_quenching_machine', 'cat_veh_refining', 'Vehicle Quenching Machine'),
('tool_veh_mat_stabilizer', 'cat_veh_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_veh_lathe', 'cat_veh_machining', 'Vehicle Lathe Machine'),
('tool_veh_milling_machine', 'cat_veh_machining', 'Vehicle Milling Machine'),
('tool_veh_drilling_machine', 'cat_veh_machining', 'Vehicle Drilling Machine'),
('tool_veh_micro_cutter', 'cat_veh_machining', 'Micro Cutting Machine'),
('tool_veh_polishing_machine', 'cat_veh_machining', 'Vehicle Polishing Machine'),
('tool_veh_struct_aligner', 'cat_veh_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_veh_rune_table', 'cat_veh_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_veh_rune_pen', 'cat_veh_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_veh_rune_chisel', 'cat_veh_rune_engrave', 'Ancient Rune Chisel'),
('tool_veh_rune_mold_set', 'cat_veh_rune_engrave', 'Ancient Rune Mold Set'),
('tool_veh_rune_engraver', 'cat_veh_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_veh_micro_engraver', 'cat_veh_rune_engrave', 'Micro Engraving Machine'),
('tool_veh_internal_engraver', 'cat_veh_rune_engrave', 'Internal Engraving Machine'),
('tool_veh_rune_analyzer', 'cat_veh_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_veh_assembly_table', 'cat_veh_assembly', 'Vehicle Assembly Table'),
('tool_veh_component_positioner', 'cat_veh_assembly', 'Component Positioner'),
('tool_veh_energy_welder', 'cat_veh_assembly', 'Energy Welding Machine'),
('tool_veh_mat_linker', 'cat_veh_assembly', 'Material Bonding Machine'),
('tool_veh_core_installer', 'cat_veh_assembly', 'Core Installation Machine'),
('tool_veh_circuit_installer', 'cat_veh_assembly', 'Circuit Installation Machine'),
('tool_veh_rune_installer', 'cat_veh_assembly', 'Rune Installation Machine'),
('tool_veh_struct_fastener', 'cat_veh_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_veh_energy_tank', 'cat_veh_energy', 'Vehicle Energy Tank'),
('tool_veh_energy_converter', 'cat_veh_energy', 'Energy Converter Unit'),
('tool_veh_energy_controller', 'cat_veh_energy', 'Energy Controller Unit'),
('tool_veh_energy_distributor', 'cat_veh_energy', 'Energy Distribution Unit'),
('tool_veh_energy_amplifier', 'cat_veh_energy', 'Energy Amplifier Unit'),
('tool_veh_pressure_reducer', 'cat_veh_energy', 'Energy Pressure Reducer'),
('tool_veh_energy_stabilizer', 'cat_veh_energy', 'Energy Stabilizer Unit'),
('tool_veh_energy_charger', 'cat_veh_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_veh_scanner', 'cat_veh_testing', 'Vehicle Structure Scanner'),
('tool_veh_mat_analyzer', 'cat_veh_testing', 'Material Testing Analyzer'),
('tool_veh_durability_tester', 'cat_veh_testing', 'Durability Tester'),
('tool_veh_conduction_tester', 'cat_veh_testing', 'Energy Conduction Tester'),
('tool_veh_rune_tester', 'cat_veh_testing', 'Rune Structure Tester'),
('tool_veh_core_tester', 'cat_veh_testing', 'Core Operation Tester'),
('tool_veh_leak_detector', 'cat_veh_testing', 'Energy Leak Detector'),
('tool_veh_sync_tester', 'cat_veh_testing', 'Synchronization Tester'),
('tool_veh_combat_simulator', 'cat_veh_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_veh_protective_coater', 'cat_veh_finishing', 'Protective Coating Machine'),
('tool_veh_finishing_polisher', 'cat_veh_finishing', 'Surface Finishing Polisher'),
('tool_veh_marking_machine', 'cat_veh_finishing', 'Marking & Stamping Machine'),
('tool_veh_sealing_machine', 'cat_veh_finishing', 'Vehicle Sealing Machine'),
('tool_veh_synchronizer', 'cat_veh_finishing', 'Vehicle Synchronizer Device'),
('tool_veh_packaging_machine', 'cat_veh_finishing', 'Vehicle Packaging Machine');

-- ========================================================
-- 49. WEAPONS
-- ========================================================

-- 1. Game Architecture (WEAPONS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_weapon_1', 'Crafting Weapons', 'CRAFTING', 'WEAPONS', 'Weapon Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_wea_design', 'arch_weapon_1', 'Design Tools'),
('cat_wea_mat_process', 'arch_weapon_1', 'Material Processing Tools'),
('cat_wea_refining', 'arch_weapon_1', 'Refining Tools'),
('cat_wea_machining', 'arch_weapon_1', 'Machining Tools'),
('cat_wea_rune_engrave', 'arch_weapon_1', 'Ancient Rune Engraving Tools'),
('cat_wea_assembly', 'arch_weapon_1', 'Assembly Tools'),
('cat_wea_energy', 'arch_weapon_1', 'Energy Tools'),
('cat_wea_testing', 'arch_weapon_1', 'Testing Tools'),
('cat_wea_finishing', 'arch_weapon_1', 'Finishing Tools');

-- 3. Game Architecture Tools 
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Design Tools
('tool_wea_design_table', 'cat_wea_design', 'Weapon Design Table'),
('tool_wea_struct_board', 'cat_wea_design', 'Weapon Structure Board'),
('tool_wea_model_projector', 'cat_wea_design', 'Weapon Model Projector'),
('tool_wea_struct_calculator', 'cat_wea_design', 'Structure Calculator'),
('tool_wea_energy_router', 'cat_wea_design', 'Energy Routing Machine'),
('tool_wea_struct_optimizer', 'cat_wea_design', 'Structure Optimizer Machine'),
('tool_wea_simulator', 'cat_wea_design', 'Weapon Simulator'),

-- 2. Material Processing Tools
('tool_wea_mat_table', 'cat_wea_mat_process', 'Material Processing Table'),
('tool_wea_mat_cutter', 'cat_wea_mat_process', 'Material Cutter Machine'),
('tool_wea_mat_grinder', 'cat_wea_mat_process', 'Material Grinding Machine'),
('tool_wea_mat_separator', 'cat_wea_mat_process', 'Material Separator Machine'),
('tool_wea_mat_purifier', 'cat_wea_mat_process', 'Material Purifying Machine'),
('tool_wea_mat_roaster', 'cat_wea_mat_process', 'Material Roasting Machine'),
('tool_wea_mat_cooler', 'cat_wea_mat_process', 'Material Cooling Machine'),
('tool_wea_mat_press', 'cat_wea_mat_process', 'Material Pressing Machine'),

-- 3. Refining Tools
('tool_wea_refining_furnace', 'cat_wea_refining', 'Weapon Refining Furnace'),
('tool_wea_precision_furnace', 'cat_wea_refining', 'Precision Thermal Furnace'),
('tool_wea_multi_temp_furnace', 'cat_wea_refining', 'Multi-Temperature Furnace'),
('tool_wea_forging_hammer', 'cat_wea_refining', 'Refining Forging Hammer'),
('tool_wea_forging_machine', 'cat_wea_refining', 'Weapon Forging Machine'),
('tool_wea_refining_press', 'cat_wea_refining', 'Refining Press Machine'),
('tool_wea_quenching_machine', 'cat_wea_refining', 'Weapon Quenching Machine'),
('tool_wea_mat_stabilizer', 'cat_wea_refining', 'Material Stabilizing Machine'),

-- 4. Machining Tools
('tool_wea_lathe', 'cat_wea_machining', 'Weapon Lathe Machine'),
('tool_wea_milling_machine', 'cat_wea_machining', 'Weapon Milling Machine'),
('tool_wea_drilling_machine', 'cat_wea_machining', 'Weapon Drilling Machine'),
('tool_wea_micro_cutter', 'cat_wea_machining', 'Micro Cutting Machine'),
('tool_wea_polishing_machine', 'cat_wea_machining', 'Weapon Polishing Machine'),
('tool_wea_struct_aligner', 'cat_wea_machining', 'Structure Alignment Machine'),

-- 5. Ancient Rune Engraving Tools
('tool_wea_rune_table', 'cat_wea_rune_engrave', 'Ancient Rune Engraving Table'),
('tool_wea_rune_pen', 'cat_wea_rune_engrave', 'Ancient Rune Engraving Pen'),
('tool_wea_rune_chisel', 'cat_wea_rune_engrave', 'Ancient Rune Chisel'),
('tool_wea_rune_mold_set', 'cat_wea_rune_engrave', 'Ancient Rune Mold Set'),
('tool_wea_rune_engraver', 'cat_wea_rune_engrave', 'Ancient Rune Engraving Machine'),
('tool_wea_micro_engraver', 'cat_wea_rune_engrave', 'Micro Engraving Machine'),
('tool_wea_internal_engraver', 'cat_wea_rune_engrave', 'Internal Engraving Machine'),
('tool_wea_rune_analyzer', 'cat_wea_rune_engrave', 'Rune Analysis Device'),

-- 6. Assembly Tools
('tool_wea_assembly_table', 'cat_wea_assembly', 'Weapon Assembly Table'),
('tool_wea_component_positioner', 'cat_wea_assembly', 'Component Positioner'),
('tool_wea_energy_welder', 'cat_wea_assembly', 'Energy Welding Machine'),
('tool_wea_mat_linker', 'cat_wea_assembly', 'Material Bonding Machine'),
('tool_wea_core_installer', 'cat_wea_assembly', 'Core Installation Machine'),
('tool_wea_circuit_installer', 'cat_wea_assembly', 'Circuit Installation Machine'),
('tool_wea_rune_installer', 'cat_wea_assembly', 'Rune Installation Machine'),
('tool_wea_struct_fastener', 'cat_wea_assembly', 'Structural Fastener Machine'),

-- 7. Energy Tools
('tool_wea_energy_tank', 'cat_wea_energy', 'Weapon Energy Tank'),
('tool_wea_energy_converter', 'cat_wea_energy', 'Energy Converter Unit'),
('tool_wea_energy_controller', 'cat_wea_energy', 'Energy Controller Unit'),
('tool_wea_energy_distributor', 'cat_wea_energy', 'Energy Distribution Unit'),
('tool_wea_energy_amplifier', 'cat_wea_energy', 'Energy Amplifier Unit'),
('tool_wea_pressure_reducer', 'cat_wea_energy', 'Energy Pressure Reducer'),
('tool_wea_energy_stabilizer', 'cat_wea_energy', 'Energy Stabilizer Unit'),
('tool_wea_energy_charger', 'cat_wea_energy', 'Energy Charger Device'),

-- 8. Testing Tools
('tool_wea_scanner', 'cat_wea_testing', 'Weapon Structure Scanner'),
('tool_wea_mat_analyzer', 'cat_wea_testing', 'Material Testing Analyzer'),
('tool_wea_durability_tester', 'cat_wea_testing', 'Durability Tester'),
('tool_wea_conduction_tester', 'cat_wea_testing', 'Energy Conduction Tester'),
('tool_wea_rune_tester', 'cat_wea_testing', 'Rune Structure Tester'),
('tool_wea_core_tester', 'cat_wea_testing', 'Core Operation Tester'),
('tool_wea_leak_detector', 'cat_wea_testing', 'Energy Leak Detector'),
('tool_wea_sync_tester', 'cat_wea_testing', 'Synchronization Tester'),
('tool_wea_combat_simulator', 'cat_wea_testing', 'Combat Simulation Device'),

-- 9. Finishing Tools
('tool_wea_protective_coater', 'cat_wea_finishing', 'Protective Coating Machine'),
('tool_wea_finishing_polisher', 'cat_wea_finishing', 'Surface Finishing Polisher'),
('tool_wea_marking_machine', 'cat_wea_finishing', 'Marking & Stamping Machine'),
('tool_wea_sealing_machine', 'cat_wea_finishing', 'Weapon Sealing Machine'),
('tool_wea_synchronizer', 'cat_wea_finishing', 'Weapon Synchronizer Device'),
('tool_wea_packaging_machine', 'cat_wea_finishing', 'Weapon Packaging Machine');

-- ========================================================
-- 1. ACHIEVEMENTS
-- ========================================================

-- 1. Game Architecture (ACHIEVEMENTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_achievement_2', 'Upgrade Realm Achievements', 'UPGRADE_REALM', 'ACHIEVEMENTS', 'Achievement and Artifact Crafting Systems',
    -- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE
);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ach_tribulation_1', 'arch_achievement_2', 'Tribulation 1'),
('cat_ach_tribulation_2', 'arch_achievement_2', 'Tribulation 2'),
('cat_ach_tribulation_3', 'arch_achievement_2', 'Tribulation 3'),
('cat_ach_tribulation_4', 'arch_achievement_2', 'Tribulation 4'),
('cat_ach_tribulation_5', 'arch_achievement_2', 'Tribulation 5'),
('cat_ach_tribulation_6', 'arch_achievement_2', 'Tribulation 6'),
('cat_ach_tribulation_7', 'arch_achievement_2', 'Tribulation 7'),
('cat_ach_general_ritual', 'arch_achievement_2', 'General Ritual'),
('cat_ach_exclusive_ritual', 'arch_achievement_2', 'Exclusive Ritual'),
('cat_ach_herbal_medicine', 'arch_achievement_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_ach_tribulation_1_1', 'cat_ach_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_ach_tribulation_1_2', 'cat_ach_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_ach_tribulation_1_3', 'cat_ach_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_ach_tribulation_1_4', 'cat_ach_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_ach_tribulation_1_5', 'cat_ach_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_ach_tribulation_2_1', 'cat_ach_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_ach_tribulation_2_2', 'cat_ach_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_ach_tribulation_2_3', 'cat_ach_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_ach_tribulation_2_4', 'cat_ach_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_ach_tribulation_2_5', 'cat_ach_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_ach_tribulation_3_1', 'cat_ach_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_ach_tribulation_3_2', 'cat_ach_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_ach_tribulation_3_3', 'cat_ach_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_ach_tribulation_3_4', 'cat_ach_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_ach_tribulation_3_5', 'cat_ach_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_ach_tribulation_4_1', 'cat_ach_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_ach_tribulation_4_2', 'cat_ach_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_ach_tribulation_4_3', 'cat_ach_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_ach_tribulation_4_4', 'cat_ach_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_ach_tribulation_4_5', 'cat_ach_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_ach_tribulation_5_1', 'cat_ach_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_ach_tribulation_5_2', 'cat_ach_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_ach_tribulation_5_3', 'cat_ach_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_ach_tribulation_5_4', 'cat_ach_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_ach_tribulation_5_5', 'cat_ach_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_ach_tribulation_6_1', 'cat_ach_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_ach_tribulation_6_2', 'cat_ach_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_ach_tribulation_6_3', 'cat_ach_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_ach_tribulation_6_4', 'cat_ach_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_ach_tribulation_6_5', 'cat_ach_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_ach_tribulation_7_1', 'cat_ach_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_ach_tribulation_7_2', 'cat_ach_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_ach_tribulation_7_3', 'cat_ach_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_ach_tribulation_7_4', 'cat_ach_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_ach_tribulation_7_5', 'cat_ach_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_ach_general_ritual_1', 'cat_ach_general_ritual', 'General Ritual Tool 1'),
('tool_ach_general_ritual_2', 'cat_ach_general_ritual', 'General Ritual Tool 2'),
('tool_ach_general_ritual_3', 'cat_ach_general_ritual', 'General Ritual Tool 3'),
('tool_ach_general_ritual_4', 'cat_ach_general_ritual', 'General Ritual Tool 4'),
('tool_ach_general_ritual_5', 'cat_ach_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_ach_exclusive_ritual_1', 'cat_ach_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_ach_exclusive_ritual_2', 'cat_ach_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_ach_exclusive_ritual_3', 'cat_ach_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_ach_exclusive_ritual_4', 'cat_ach_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_ach_exclusive_ritual_5', 'cat_ach_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_ach_herbal_medicine_1', 'cat_ach_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_ach_herbal_medicine_2', 'cat_ach_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_ach_herbal_medicine_3', 'cat_ach_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_ach_herbal_medicine_4', 'cat_ach_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_ach_herbal_medicine_5', 'cat_ach_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 2. ALCHEMIES
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_alchemy_2', 'Upgrade Realm Alchemies', 'UPGRADE_REALM', 'ALCHEMIES', 'Alchemy and Pill Refining Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE
    );

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_alc_tribulation_1', 'arch_alchemy_2', 'Tribulation 1'),
('cat_alc_tribulation_2', 'arch_alchemy_2', 'Tribulation 2'),
('cat_alc_tribulation_3', 'arch_alchemy_2', 'Tribulation 3'),
('cat_alc_tribulation_4', 'arch_alchemy_2', 'Tribulation 4'),
('cat_alc_tribulation_5', 'arch_alchemy_2', 'Tribulation 5'),
('cat_alc_tribulation_6', 'arch_alchemy_2', 'Tribulation 6'),
('cat_alc_tribulation_7', 'arch_alchemy_2', 'Tribulation 7'),
('cat_alc_general_ritual', 'arch_alchemy_2', 'General Ritual'),
('cat_alc_exclusive_ritual', 'arch_alchemy_2', 'Exclusive Ritual'),
('cat_alc_herbal_medicine', 'arch_alchemy_2', 'Herbal Medicine');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_alc_tribulation_1_1', 'cat_alc_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_alc_tribulation_1_2', 'cat_alc_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_alc_tribulation_1_3', 'cat_alc_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_alc_tribulation_1_4', 'cat_alc_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_alc_tribulation_1_5', 'cat_alc_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_alc_tribulation_2_1', 'cat_alc_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_alc_tribulation_2_2', 'cat_alc_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_alc_tribulation_2_3', 'cat_alc_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_alc_tribulation_2_4', 'cat_alc_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_alc_tribulation_2_5', 'cat_alc_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_alc_tribulation_3_1', 'cat_alc_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_alc_tribulation_3_2', 'cat_alc_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_alc_tribulation_3_3', 'cat_alc_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_alc_tribulation_3_4', 'cat_alc_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_alc_tribulation_3_5', 'cat_alc_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_alc_tribulation_4_1', 'cat_alc_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_alc_tribulation_4_2', 'cat_alc_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_alc_tribulation_4_3', 'cat_alc_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_alc_tribulation_4_4', 'cat_alc_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_alc_tribulation_4_5', 'cat_alc_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_alc_tribulation_5_1', 'cat_alc_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_alc_tribulation_5_2', 'cat_alc_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_alc_tribulation_5_3', 'cat_alc_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_alc_tribulation_5_4', 'cat_alc_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_alc_tribulation_5_5', 'cat_alc_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_alc_tribulation_6_1', 'cat_alc_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_alc_tribulation_6_2', 'cat_alc_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_alc_tribulation_6_3', 'cat_alc_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_alc_tribulation_6_4', 'cat_alc_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_alc_tribulation_6_5', 'cat_alc_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_alc_tribulation_7_1', 'cat_alc_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_alc_tribulation_7_2', 'cat_alc_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_alc_tribulation_7_3', 'cat_alc_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_alc_tribulation_7_4', 'cat_alc_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_alc_tribulation_7_5', 'cat_alc_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_alc_general_ritual_1', 'cat_alc_general_ritual', 'General Ritual Tool 1'),
('tool_alc_general_ritual_2', 'cat_alc_general_ritual', 'General Ritual Tool 2'),
('tool_alc_general_ritual_3', 'cat_alc_general_ritual', 'General Ritual Tool 3'),
('tool_alc_general_ritual_4', 'cat_alc_general_ritual', 'General Ritual Tool 4'),
('tool_alc_general_ritual_5', 'cat_alc_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_alc_exclusive_ritual_1', 'cat_alc_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_alc_exclusive_ritual_2', 'cat_alc_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_alc_exclusive_ritual_3', 'cat_alc_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_alc_exclusive_ritual_4', 'cat_alc_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_alc_exclusive_ritual_5', 'cat_alc_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_alc_herbal_medicine_1', 'cat_alc_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_alc_herbal_medicine_2', 'cat_alc_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_alc_herbal_medicine_3', 'cat_alc_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_alc_herbal_medicine_4', 'cat_alc_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_alc_herbal_medicine_5', 'cat_alc_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 3. ARCHITECTURES
-- ========================================================

-- 1. Game Architecture (ARCHITECTURES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_architecture_2', 'Upgrade Realm Architectures', 'UPGRADE_REALM', 'ARCHITECTURES', 'Architecture and Artifact Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_arc_tribulation_1', 'arch_architecture_2', 'Tribulation 1'),
('cat_arc_tribulation_2', 'arch_architecture_2', 'Tribulation 2'),
('cat_arc_tribulation_3', 'arch_architecture_2', 'Tribulation 3'),
('cat_arc_tribulation_4', 'arch_architecture_2', 'Tribulation 4'),
('cat_arc_tribulation_5', 'arch_architecture_2', 'Tribulation 5'),
('cat_arc_tribulation_6', 'arch_architecture_2', 'Tribulation 6'),
('cat_arc_tribulation_7', 'arch_architecture_2', 'Tribulation 7'),
('cat_arc_general_ritual', 'arch_architecture_2', 'General Ritual'),
('cat_arc_exclusive_ritual', 'arch_architecture_2', 'Exclusive Ritual'),
('cat_arc_herbal_medicine', 'arch_architecture_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_arc_tribulation_1_1', 'cat_arc_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_arc_tribulation_1_2', 'cat_arc_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_arc_tribulation_1_3', 'cat_arc_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_arc_tribulation_1_4', 'cat_arc_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_arc_tribulation_1_5', 'cat_arc_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_arc_tribulation_2_1', 'cat_arc_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_arc_tribulation_2_2', 'cat_arc_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_arc_tribulation_2_3', 'cat_arc_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_arc_tribulation_2_4', 'cat_arc_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_arc_tribulation_2_5', 'cat_arc_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_arc_tribulation_3_1', 'cat_arc_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_arc_tribulation_3_2', 'cat_arc_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_arc_tribulation_3_3', 'cat_arc_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_arc_tribulation_3_4', 'cat_arc_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_arc_tribulation_3_5', 'cat_arc_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_arc_tribulation_4_1', 'cat_arc_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_arc_tribulation_4_2', 'cat_arc_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_arc_tribulation_4_3', 'cat_arc_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_arc_tribulation_4_4', 'cat_arc_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_arc_tribulation_4_5', 'cat_arc_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_arc_tribulation_5_1', 'cat_arc_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_arc_tribulation_5_2', 'cat_arc_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_arc_tribulation_5_3', 'cat_arc_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_arc_tribulation_5_4', 'cat_arc_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_arc_tribulation_5_5', 'cat_arc_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_arc_tribulation_6_1', 'cat_arc_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_arc_tribulation_6_2', 'cat_arc_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_arc_tribulation_6_3', 'cat_arc_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_arc_tribulation_6_4', 'cat_arc_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_arc_tribulation_6_5', 'cat_arc_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_arc_tribulation_7_1', 'cat_arc_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_arc_tribulation_7_2', 'cat_arc_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_arc_tribulation_7_3', 'cat_arc_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_arc_tribulation_7_4', 'cat_arc_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_arc_tribulation_7_5', 'cat_arc_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_arc_general_ritual_1', 'cat_arc_general_ritual', 'General Ritual Tool 1'),
('tool_arc_general_ritual_2', 'cat_arc_general_ritual', 'General Ritual Tool 2'),
('tool_arc_general_ritual_3', 'cat_arc_general_ritual', 'General Ritual Tool 3'),
('tool_arc_general_ritual_4', 'cat_arc_general_ritual', 'General Ritual Tool 4'),
('tool_arc_general_ritual_5', 'cat_arc_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_arc_exclusive_ritual_1', 'cat_arc_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_arc_exclusive_ritual_2', 'cat_arc_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_arc_exclusive_ritual_3', 'cat_arc_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_arc_exclusive_ritual_4', 'cat_arc_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_arc_exclusive_ritual_5', 'cat_arc_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_arc_herbal_medicine_1', 'cat_arc_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_arc_herbal_medicine_2', 'cat_arc_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_arc_herbal_medicine_3', 'cat_arc_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_arc_herbal_medicine_4', 'cat_arc_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_arc_herbal_medicine_5', 'cat_arc_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 4. ARTIFACTS
-- ========================================================

-- 1. Game Architecture (ARTIFACTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_artifact_2', 'Upgrade Realm Artifacts', 'UPGRADE_REALM', 'ARTIFACTS', 'Artifact Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_art_tribulation_1', 'arch_artifact_2', 'Tribulation 1'),
('cat_art_tribulation_2', 'arch_artifact_2', 'Tribulation 2'),
('cat_art_tribulation_3', 'arch_artifact_2', 'Tribulation 3'),
('cat_art_tribulation_4', 'arch_artifact_2', 'Tribulation 4'),
('cat_art_tribulation_5', 'arch_artifact_2', 'Tribulation 5'),
('cat_art_tribulation_6', 'arch_artifact_2', 'Tribulation 6'),
('cat_art_tribulation_7', 'arch_artifact_2', 'Tribulation 7'),
('cat_art_general_ritual', 'arch_artifact_2', 'General Ritual'),
('cat_art_exclusive_ritual', 'arch_artifact_2', 'Exclusive Ritual'),
('cat_art_herbal_medicine', 'arch_artifact_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_art_tribulation_1_1', 'cat_art_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_art_tribulation_1_2', 'cat_art_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_art_tribulation_1_3', 'cat_art_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_art_tribulation_1_4', 'cat_art_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_art_tribulation_1_5', 'cat_art_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_art_tribulation_2_1', 'cat_art_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_art_tribulation_2_2', 'cat_art_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_art_tribulation_2_3', 'cat_art_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_art_tribulation_2_4', 'cat_art_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_art_tribulation_2_5', 'cat_art_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_art_tribulation_3_1', 'cat_art_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_art_tribulation_3_2', 'cat_art_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_art_tribulation_3_3', 'cat_art_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_art_tribulation_3_4', 'cat_art_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_art_tribulation_3_5', 'cat_art_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_art_tribulation_4_1', 'cat_art_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_art_tribulation_4_2', 'cat_art_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_art_tribulation_4_3', 'cat_art_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_art_tribulation_4_4', 'cat_art_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_art_tribulation_4_5', 'cat_art_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_art_tribulation_5_1', 'cat_art_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_art_tribulation_5_2', 'cat_art_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_art_tribulation_5_3', 'cat_art_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_art_tribulation_5_4', 'cat_art_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_art_tribulation_5_5', 'cat_art_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_art_tribulation_6_1', 'cat_art_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_art_tribulation_6_2', 'cat_art_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_art_tribulation_6_3', 'cat_art_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_art_tribulation_6_4', 'cat_art_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_art_tribulation_6_5', 'cat_art_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_art_tribulation_7_1', 'cat_art_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_art_tribulation_7_2', 'cat_art_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_art_tribulation_7_3', 'cat_art_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_art_tribulation_7_4', 'cat_art_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_art_tribulation_7_5', 'cat_art_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_art_general_ritual_1', 'cat_art_general_ritual', 'General Ritual Tool 1'),
('tool_art_general_ritual_2', 'cat_art_general_ritual', 'General Ritual Tool 2'),
('tool_art_general_ritual_3', 'cat_art_general_ritual', 'General Ritual Tool 3'),
('tool_art_general_ritual_4', 'cat_art_general_ritual', 'General Ritual Tool 4'),
('tool_art_general_ritual_5', 'cat_art_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_art_exclusive_ritual_1', 'cat_art_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_art_exclusive_ritual_2', 'cat_art_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_art_exclusive_ritual_3', 'cat_art_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_art_exclusive_ritual_4', 'cat_art_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_art_exclusive_ritual_5', 'cat_art_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_art_herbal_medicine_1', 'cat_art_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_art_herbal_medicine_2', 'cat_art_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_art_herbal_medicine_3', 'cat_art_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_art_herbal_medicine_4', 'cat_art_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_art_herbal_medicine_5', 'cat_art_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 5. ARTWORKS
-- ========================================================

-- 1. Game Architecture (ARTWORKS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_artwork_2', 'Upgrade Realm Artworks', 'UPGRADE_REALM', 'ARTWORKS', 'Artwork Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_arw_tribulation_1', 'arch_artwork_2', 'Tribulation 1'),
('cat_arw_tribulation_2', 'arch_artwork_2', 'Tribulation 2'),
('cat_arw_tribulation_3', 'arch_artwork_2', 'Tribulation 3'),
('cat_arw_tribulation_4', 'arch_artwork_2', 'Tribulation 4'),
('cat_arw_tribulation_5', 'arch_artwork_2', 'Tribulation 5'),
('cat_arw_tribulation_6', 'arch_artwork_2', 'Tribulation 6'),
('cat_arw_tribulation_7', 'arch_artwork_2', 'Tribulation 7'),
('cat_arw_general_ritual', 'arch_artwork_2', 'General Ritual'),
('cat_arw_exclusive_ritual', 'arch_artwork_2', 'Exclusive Ritual'),
('cat_arw_herbal_medicine', 'arch_artwork_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_arw_tribulation_1_1', 'cat_arw_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_arw_tribulation_1_2', 'cat_arw_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_arw_tribulation_1_3', 'cat_arw_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_arw_tribulation_1_4', 'cat_arw_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_arw_tribulation_1_5', 'cat_arw_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_arw_tribulation_2_1', 'cat_arw_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_arw_tribulation_2_2', 'cat_arw_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_arw_tribulation_2_3', 'cat_arw_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_arw_tribulation_2_4', 'cat_arw_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_arw_tribulation_2_5', 'cat_arw_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_arw_tribulation_3_1', 'cat_arw_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_arw_tribulation_3_2', 'cat_arw_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_arw_tribulation_3_3', 'cat_arw_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_arw_tribulation_3_4', 'cat_arw_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_arw_tribulation_3_5', 'cat_arw_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_arw_tribulation_4_1', 'cat_arw_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_arw_tribulation_4_2', 'cat_arw_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_arw_tribulation_4_3', 'cat_arw_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_arw_tribulation_4_4', 'cat_arw_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_arw_tribulation_4_5', 'cat_arw_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_arw_tribulation_5_1', 'cat_arw_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_arw_tribulation_5_2', 'cat_arw_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_arw_tribulation_5_3', 'cat_arw_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_arw_tribulation_5_4', 'cat_arw_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_arw_tribulation_5_5', 'cat_arw_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_arw_tribulation_6_1', 'cat_arw_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_arw_tribulation_6_2', 'cat_arw_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_arw_tribulation_6_3', 'cat_arw_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_arw_tribulation_6_4', 'cat_arw_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_arw_tribulation_6_5', 'cat_arw_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_arw_tribulation_7_1', 'cat_arw_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_arw_tribulation_7_2', 'cat_arw_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_arw_tribulation_7_3', 'cat_arw_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_arw_tribulation_7_4', 'cat_arw_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_arw_tribulation_7_5', 'cat_arw_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_arw_general_ritual_1', 'cat_arw_general_ritual', 'General Ritual Tool 1'),
('tool_arw_general_ritual_2', 'cat_arw_general_ritual', 'General Ritual Tool 2'),
('tool_arw_general_ritual_3', 'cat_arw_general_ritual', 'General Ritual Tool 3'),
('tool_arw_general_ritual_4', 'cat_arw_general_ritual', 'General Ritual Tool 4'),
('tool_arw_general_ritual_5', 'cat_arw_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_arw_exclusive_ritual_1', 'cat_arw_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_arw_exclusive_ritual_2', 'cat_arw_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_arw_exclusive_ritual_3', 'cat_arw_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_arw_exclusive_ritual_4', 'cat_arw_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_arw_exclusive_ritual_5', 'cat_arw_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_arw_herbal_medicine_1', 'cat_arw_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_arw_herbal_medicine_2', 'cat_arw_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_arw_herbal_medicine_3', 'cat_arw_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_arw_herbal_medicine_4', 'cat_arw_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_arw_herbal_medicine_5', 'cat_arw_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 6. AVATARS
-- ========================================================

-- 1. Game Architecture (AVATARS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_avatar_2', 'Upgrade Realm Avatars', 'UPGRADE_REALM', 'AVATARS', 'Avatar Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ava_tribulation_1', 'arch_avatar_2', 'Tribulation 1'),
('cat_ava_tribulation_2', 'arch_avatar_2', 'Tribulation 2'),
('cat_ava_tribulation_3', 'arch_avatar_2', 'Tribulation 3'),
('cat_ava_tribulation_4', 'arch_avatar_2', 'Tribulation 4'),
('cat_ava_tribulation_5', 'arch_avatar_2', 'Tribulation 5'),
('cat_ava_tribulation_6', 'arch_avatar_2', 'Tribulation 6'),
('cat_ava_tribulation_7', 'arch_avatar_2', 'Tribulation 7'),
('cat_ava_general_ritual', 'arch_avatar_2', 'General Ritual'),
('cat_ava_exclusive_ritual', 'arch_avatar_2', 'Exclusive Ritual'),
('cat_ava_herbal_medicine', 'arch_avatar_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_ava_tribulation_1_1', 'cat_ava_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_ava_tribulation_1_2', 'cat_ava_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_ava_tribulation_1_3', 'cat_ava_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_ava_tribulation_1_4', 'cat_ava_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_ava_tribulation_1_5', 'cat_ava_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_ava_tribulation_2_1', 'cat_ava_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_ava_tribulation_2_2', 'cat_ava_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_ava_tribulation_2_3', 'cat_ava_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_ava_tribulation_2_4', 'cat_ava_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_ava_tribulation_2_5', 'cat_ava_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_ava_tribulation_3_1', 'cat_ava_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_ava_tribulation_3_2', 'cat_ava_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_ava_tribulation_3_3', 'cat_ava_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_ava_tribulation_3_4', 'cat_ava_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_ava_tribulation_3_5', 'cat_ava_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_ava_tribulation_4_1', 'cat_ava_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_ava_tribulation_4_2', 'cat_ava_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_ava_tribulation_4_3', 'cat_ava_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_ava_tribulation_4_4', 'cat_ava_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_ava_tribulation_4_5', 'cat_ava_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_ava_tribulation_5_1', 'cat_ava_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_ava_tribulation_5_2', 'cat_ava_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_ava_tribulation_5_3', 'cat_ava_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_ava_tribulation_5_4', 'cat_ava_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_ava_tribulation_5_5', 'cat_ava_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_ava_tribulation_6_1', 'cat_ava_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_ava_tribulation_6_2', 'cat_ava_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_ava_tribulation_6_3', 'cat_ava_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_ava_tribulation_6_4', 'cat_ava_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_ava_tribulation_6_5', 'cat_ava_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_ava_tribulation_7_1', 'cat_ava_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_ava_tribulation_7_2', 'cat_ava_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_ava_tribulation_7_3', 'cat_ava_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_ava_tribulation_7_4', 'cat_ava_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_ava_tribulation_7_5', 'cat_ava_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_ava_general_ritual_1', 'cat_ava_general_ritual', 'General Ritual Tool 1'),
('tool_ava_general_ritual_2', 'cat_ava_general_ritual', 'General Ritual Tool 2'),
('tool_ava_general_ritual_3', 'cat_ava_general_ritual', 'General Ritual Tool 3'),
('tool_ava_general_ritual_4', 'cat_ava_general_ritual', 'General Ritual Tool 4'),
('tool_ava_general_ritual_5', 'cat_ava_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_ava_exclusive_ritual_1', 'cat_ava_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_ava_exclusive_ritual_2', 'cat_ava_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_ava_exclusive_ritual_3', 'cat_ava_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_ava_exclusive_ritual_4', 'cat_ava_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_ava_exclusive_ritual_5', 'cat_ava_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_ava_herbal_medicine_1', 'cat_ava_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_ava_herbal_medicine_2', 'cat_ava_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_ava_herbal_medicine_3', 'cat_ava_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_ava_herbal_medicine_4', 'cat_ava_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_ava_herbal_medicine_5', 'cat_ava_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 7. BADGES
-- ========================================================

-- 1. Game Architecture (BADGES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_badge_2', 'Upgrade Realm Badges', 'UPGRADE_REALM', 'BADGES', 'Badge Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bad_tribulation_1', 'arch_badge_2', 'Tribulation 1'),
('cat_bad_tribulation_2', 'arch_badge_2', 'Tribulation 2'),
('cat_bad_tribulation_3', 'arch_badge_2', 'Tribulation 3'),
('cat_bad_tribulation_4', 'arch_badge_2', 'Tribulation 4'),
('cat_bad_tribulation_5', 'arch_badge_2', 'Tribulation 5'),
('cat_bad_tribulation_6', 'arch_badge_2', 'Tribulation 6'),
('cat_bad_tribulation_7', 'arch_badge_2', 'Tribulation 7'),
('cat_bad_general_ritual', 'arch_badge_2', 'General Ritual'),
('cat_bad_exclusive_ritual', 'arch_badge_2', 'Exclusive Ritual'),
('cat_bad_herbal_medicine', 'arch_badge_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_bad_tribulation_1_1', 'cat_bad_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_bad_tribulation_1_2', 'cat_bad_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_bad_tribulation_1_3', 'cat_bad_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_bad_tribulation_1_4', 'cat_bad_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_bad_tribulation_1_5', 'cat_bad_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_bad_tribulation_2_1', 'cat_bad_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_bad_tribulation_2_2', 'cat_bad_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_bad_tribulation_2_3', 'cat_bad_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_bad_tribulation_2_4', 'cat_bad_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_bad_tribulation_2_5', 'cat_bad_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_bad_tribulation_3_1', 'cat_bad_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_bad_tribulation_3_2', 'cat_bad_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_bad_tribulation_3_3', 'cat_bad_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_bad_tribulation_3_4', 'cat_bad_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_bad_tribulation_3_5', 'cat_bad_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_bad_tribulation_4_1', 'cat_bad_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_bad_tribulation_4_2', 'cat_bad_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_bad_tribulation_4_3', 'cat_bad_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_bad_tribulation_4_4', 'cat_bad_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_bad_tribulation_4_5', 'cat_bad_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_bad_tribulation_5_1', 'cat_bad_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_bad_tribulation_5_2', 'cat_bad_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_bad_tribulation_5_3', 'cat_bad_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_bad_tribulation_5_4', 'cat_bad_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_bad_tribulation_5_5', 'cat_bad_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_bad_tribulation_6_1', 'cat_bad_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_bad_tribulation_6_2', 'cat_bad_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_bad_tribulation_6_3', 'cat_bad_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_bad_tribulation_6_4', 'cat_bad_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_bad_tribulation_6_5', 'cat_bad_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_bad_tribulation_7_1', 'cat_bad_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_bad_tribulation_7_2', 'cat_bad_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_bad_tribulation_7_3', 'cat_bad_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_bad_tribulation_7_4', 'cat_bad_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_bad_tribulation_7_5', 'cat_bad_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_bad_general_ritual_1', 'cat_bad_general_ritual', 'General Ritual Tool 1'),
('tool_bad_general_ritual_2', 'cat_bad_general_ritual', 'General Ritual Tool 2'),
('tool_bad_general_ritual_3', 'cat_bad_general_ritual', 'General Ritual Tool 3'),
('tool_bad_general_ritual_4', 'cat_bad_general_ritual', 'General Ritual Tool 4'),
('tool_bad_general_ritual_5', 'cat_bad_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_bad_exclusive_ritual_1', 'cat_bad_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_bad_exclusive_ritual_2', 'cat_bad_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_bad_exclusive_ritual_3', 'cat_bad_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_bad_exclusive_ritual_4', 'cat_bad_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_bad_exclusive_ritual_5', 'cat_bad_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_bad_herbal_medicine_1', 'cat_bad_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_bad_herbal_medicine_2', 'cat_bad_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_bad_herbal_medicine_3', 'cat_bad_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_bad_herbal_medicine_4', 'cat_bad_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_bad_herbal_medicine_5', 'cat_bad_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 8. BEVERAGES
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_beverage_2', 'Upgrade Realm Beverages', 'UPGRADE_REALM', 'BEVERAGES', 'Beverage and Drink Production Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bev_tribulation_1', 'arch_beverage_2', 'Tribulation 1'),
('cat_bev_tribulation_2', 'arch_beverage_2', 'Tribulation 2'),
('cat_bev_tribulation_3', 'arch_beverage_2', 'Tribulation 3'),
('cat_bev_tribulation_4', 'arch_beverage_2', 'Tribulation 4'),
('cat_bev_tribulation_5', 'arch_beverage_2', 'Tribulation 5'),
('cat_bev_tribulation_6', 'arch_beverage_2', 'Tribulation 6'),
('cat_bev_tribulation_7', 'arch_beverage_2', 'Tribulation 7'),
('cat_bev_general_ritual', 'arch_beverage_2', 'General Ritual'),
('cat_bev_exclusive_ritual', 'arch_beverage_2', 'Exclusive Ritual'),
('cat_bev_herbal_medicine', 'arch_beverage_2', 'Herbal Medicine');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_bev_tribulation_1_1', 'cat_bev_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_bev_tribulation_1_2', 'cat_bev_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_bev_tribulation_1_3', 'cat_bev_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_bev_tribulation_1_4', 'cat_bev_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_bev_tribulation_1_5', 'cat_bev_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_bev_tribulation_2_1', 'cat_bev_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_bev_tribulation_2_2', 'cat_bev_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_bev_tribulation_2_3', 'cat_bev_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_bev_tribulation_2_4', 'cat_bev_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_bev_tribulation_2_5', 'cat_bev_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_bev_tribulation_3_1', 'cat_bev_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_bev_tribulation_3_2', 'cat_bev_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_bev_tribulation_3_3', 'cat_bev_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_bev_tribulation_3_4', 'cat_bev_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_bev_tribulation_3_5', 'cat_bev_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_bev_tribulation_4_1', 'cat_bev_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_bev_tribulation_4_2', 'cat_bev_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_bev_tribulation_4_3', 'cat_bev_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_bev_tribulation_4_4', 'cat_bev_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_bev_tribulation_4_5', 'cat_bev_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_bev_tribulation_5_1', 'cat_bev_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_bev_tribulation_5_2', 'cat_bev_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_bev_tribulation_5_3', 'cat_bev_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_bev_tribulation_5_4', 'cat_bev_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_bev_tribulation_5_5', 'cat_bev_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_bev_tribulation_6_1', 'cat_bev_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_bev_tribulation_6_2', 'cat_bev_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_bev_tribulation_6_3', 'cat_bev_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_bev_tribulation_6_4', 'cat_bev_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_bev_tribulation_6_5', 'cat_bev_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_bev_tribulation_7_1', 'cat_bev_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_bev_tribulation_7_2', 'cat_bev_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_bev_tribulation_7_3', 'cat_bev_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_bev_tribulation_7_4', 'cat_bev_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_bev_tribulation_7_5', 'cat_bev_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_bev_general_ritual_1', 'cat_bev_general_ritual', 'General Ritual Tool 1'),
('tool_bev_general_ritual_2', 'cat_bev_general_ritual', 'General Ritual Tool 2'),
('tool_bev_general_ritual_3', 'cat_bev_general_ritual', 'General Ritual Tool 3'),
('tool_bev_general_ritual_4', 'cat_bev_general_ritual', 'General Ritual Tool 4'),
('tool_bev_general_ritual_5', 'cat_bev_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_bev_exclusive_ritual_1', 'cat_bev_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_bev_exclusive_ritual_2', 'cat_bev_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_bev_exclusive_ritual_3', 'cat_bev_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_bev_exclusive_ritual_4', 'cat_bev_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_bev_exclusive_ritual_5', 'cat_bev_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_bev_herbal_medicine_1', 'cat_bev_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_bev_herbal_medicine_2', 'cat_bev_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_bev_herbal_medicine_3', 'cat_bev_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_bev_herbal_medicine_4', 'cat_bev_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_bev_herbal_medicine_5', 'cat_bev_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 9. BOOKS
-- ========================================================

-- 1. Game Architecture (BOOKS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_book_2', 'Upgrade Realm Books', 'UPGRADE_REALM', 'BOOKS', 'Book Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bok_tribulation_1', 'arch_book_2', 'Tribulation 1'),
('cat_bok_tribulation_2', 'arch_book_2', 'Tribulation 2'),
('cat_bok_tribulation_3', 'arch_book_2', 'Tribulation 3'),
('cat_bok_tribulation_4', 'arch_book_2', 'Tribulation 4'),
('cat_bok_tribulation_5', 'arch_book_2', 'Tribulation 5'),
('cat_bok_tribulation_6', 'arch_book_2', 'Tribulation 6'),
('cat_bok_tribulation_7', 'arch_book_2', 'Tribulation 7'),
('cat_bok_general_ritual', 'arch_book_2', 'General Ritual'),
('cat_bok_exclusive_ritual', 'arch_book_2', 'Exclusive Ritual'),
('cat_bok_herbal_medicine', 'arch_book_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_bok_tribulation_1_1', 'cat_bok_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_bok_tribulation_1_2', 'cat_bok_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_bok_tribulation_1_3', 'cat_bok_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_bok_tribulation_1_4', 'cat_bok_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_bok_tribulation_1_5', 'cat_bok_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_bok_tribulation_2_1', 'cat_bok_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_bok_tribulation_2_2', 'cat_bok_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_bok_tribulation_2_3', 'cat_bok_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_bok_tribulation_2_4', 'cat_bok_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_bok_tribulation_2_5', 'cat_bok_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_bok_tribulation_3_1', 'cat_bok_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_bok_tribulation_3_2', 'cat_bok_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_bok_tribulation_3_3', 'cat_bok_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_bok_tribulation_3_4', 'cat_bok_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_bok_tribulation_3_5', 'cat_bok_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_bok_tribulation_4_1', 'cat_bok_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_bok_tribulation_4_2', 'cat_bok_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_bok_tribulation_4_3', 'cat_bok_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_bok_tribulation_4_4', 'cat_bok_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_bok_tribulation_4_5', 'cat_bok_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_bok_tribulation_5_1', 'cat_bok_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_bok_tribulation_5_2', 'cat_bok_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_bok_tribulation_5_3', 'cat_bok_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_bok_tribulation_5_4', 'cat_bok_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_bok_tribulation_5_5', 'cat_bok_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_bok_tribulation_6_1', 'cat_bok_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_bok_tribulation_6_2', 'cat_bok_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_bok_tribulation_6_3', 'cat_bok_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_bok_tribulation_6_4', 'cat_bok_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_bok_tribulation_6_5', 'cat_bok_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_bok_tribulation_7_1', 'cat_bok_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_bok_tribulation_7_2', 'cat_bok_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_bok_tribulation_7_3', 'cat_bok_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_bok_tribulation_7_4', 'cat_bok_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_bok_tribulation_7_5', 'cat_bok_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_bok_general_ritual_1', 'cat_bok_general_ritual', 'General Ritual Tool 1'),
('tool_bok_general_ritual_2', 'cat_bok_general_ritual', 'General Ritual Tool 2'),
('tool_bok_general_ritual_3', 'cat_bok_general_ritual', 'General Ritual Tool 3'),
('tool_bok_general_ritual_4', 'cat_bok_general_ritual', 'General Ritual Tool 4'),
('tool_bok_general_ritual_5', 'cat_bok_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_bok_exclusive_ritual_1', 'cat_bok_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_bok_exclusive_ritual_2', 'cat_bok_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_bok_exclusive_ritual_3', 'cat_bok_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_bok_exclusive_ritual_4', 'cat_bok_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_bok_exclusive_ritual_5', 'cat_bok_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_bok_herbal_medicine_1', 'cat_bok_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_bok_herbal_medicine_2', 'cat_bok_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_bok_herbal_medicine_3', 'cat_bok_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_bok_herbal_medicine_4', 'cat_bok_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_bok_herbal_medicine_5', 'cat_bok_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 10. BORDERS
-- ========================================================

-- 1. Game Architecture (BORDERS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_border_2', 'Upgrade Realm Borders', 'UPGRADE_REALM', 'BORDERS', 'Border Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bor_tribulation_1', 'arch_border_2', 'Tribulation 1'),
('cat_bor_tribulation_2', 'arch_border_2', 'Tribulation 2'),
('cat_bor_tribulation_3', 'arch_border_2', 'Tribulation 3'),
('cat_bor_tribulation_4', 'arch_border_2', 'Tribulation 4'),
('cat_bor_tribulation_5', 'arch_border_2', 'Tribulation 5'),
('cat_bor_tribulation_6', 'arch_border_2', 'Tribulation 6'),
('cat_bor_tribulation_7', 'arch_border_2', 'Tribulation 7'),
('cat_bor_general_ritual', 'arch_border_2', 'General Ritual'),
('cat_bor_exclusive_ritual', 'arch_border_2', 'Exclusive Ritual'),
('cat_bor_herbal_medicine', 'arch_border_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_bor_tribulation_1_1', 'cat_bor_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_bor_tribulation_1_2', 'cat_bor_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_bor_tribulation_1_3', 'cat_bor_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_bor_tribulation_1_4', 'cat_bor_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_bor_tribulation_1_5', 'cat_bor_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_bor_tribulation_2_1', 'cat_bor_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_bor_tribulation_2_2', 'cat_bor_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_bor_tribulation_2_3', 'cat_bor_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_bor_tribulation_2_4', 'cat_bor_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_bor_tribulation_2_5', 'cat_bor_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_bor_tribulation_3_1', 'cat_bor_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_bor_tribulation_3_2', 'cat_bor_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_bor_tribulation_3_3', 'cat_bor_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_bor_tribulation_3_4', 'cat_bor_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_bor_tribulation_3_5', 'cat_bor_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_bor_tribulation_4_1', 'cat_bor_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_bor_tribulation_4_2', 'cat_bor_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_bor_tribulation_4_3', 'cat_bor_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_bor_tribulation_4_4', 'cat_bor_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_bor_tribulation_4_5', 'cat_bor_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_bor_tribulation_5_1', 'cat_bor_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_bor_tribulation_5_2', 'cat_bor_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_bor_tribulation_5_3', 'cat_bor_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_bor_tribulation_5_4', 'cat_bor_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_bor_tribulation_5_5', 'cat_bor_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_bor_tribulation_6_1', 'cat_bor_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_bor_tribulation_6_2', 'cat_bor_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_bor_tribulation_6_3', 'cat_bor_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_bor_tribulation_6_4', 'cat_bor_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_bor_tribulation_6_5', 'cat_bor_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_bor_tribulation_7_1', 'cat_bor_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_bor_tribulation_7_2', 'cat_bor_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_bor_tribulation_7_3', 'cat_bor_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_bor_tribulation_7_4', 'cat_bor_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_bor_tribulation_7_5', 'cat_bor_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_bor_general_ritual_1', 'cat_bor_general_ritual', 'General Ritual Tool 1'),
('tool_bor_general_ritual_2', 'cat_bor_general_ritual', 'General Ritual Tool 2'),
('tool_bor_general_ritual_3', 'cat_bor_general_ritual', 'General Ritual Tool 3'),
('tool_bor_general_ritual_4', 'cat_bor_general_ritual', 'General Ritual Tool 4'),
('tool_bor_general_ritual_5', 'cat_bor_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_bor_exclusive_ritual_1', 'cat_bor_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_bor_exclusive_ritual_2', 'cat_bor_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_bor_exclusive_ritual_3', 'cat_bor_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_bor_exclusive_ritual_4', 'cat_bor_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_bor_exclusive_ritual_5', 'cat_bor_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_bor_herbal_medicine_1', 'cat_bor_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_bor_herbal_medicine_2', 'cat_bor_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_bor_herbal_medicine_3', 'cat_bor_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_bor_herbal_medicine_4', 'cat_bor_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_bor_herbal_medicine_5', 'cat_bor_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 11. BUILDINGS
-- ========================================================

-- 1. Game Architecture (BUILDINGS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_building_2', 'Upgrade Realm Buildings', 'UPGRADE_REALM', 'BUILDINGS', 'Building Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_bui_tribulation_1', 'arch_building_2', 'Tribulation 1'),
('cat_bui_tribulation_2', 'arch_building_2', 'Tribulation 2'),
('cat_bui_tribulation_3', 'arch_building_2', 'Tribulation 3'),
('cat_bui_tribulation_4', 'arch_building_2', 'Tribulation 4'),
('cat_bui_tribulation_5', 'arch_building_2', 'Tribulation 5'),
('cat_bui_tribulation_6', 'arch_building_2', 'Tribulation 6'),
('cat_bui_tribulation_7', 'arch_building_2', 'Tribulation 7'),
('cat_bui_general_ritual', 'arch_building_2', 'General Ritual'),
('cat_bui_exclusive_ritual', 'arch_building_2', 'Exclusive Ritual'),
('cat_bui_herbal_medicine', 'arch_building_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_bui_tribulation_1_1', 'cat_bui_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_bui_tribulation_1_2', 'cat_bui_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_bui_tribulation_1_3', 'cat_bui_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_bui_tribulation_1_4', 'cat_bui_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_bui_tribulation_1_5', 'cat_bui_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_bui_tribulation_2_1', 'cat_bui_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_bui_tribulation_2_2', 'cat_bui_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_bui_tribulation_2_3', 'cat_bui_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_bui_tribulation_2_4', 'cat_bui_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_bui_tribulation_2_5', 'cat_bui_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_bui_tribulation_3_1', 'cat_bui_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_bui_tribulation_3_2', 'cat_bui_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_bui_tribulation_3_3', 'cat_bui_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_bui_tribulation_3_4', 'cat_bui_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_bui_tribulation_3_5', 'cat_bui_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_bui_tribulation_4_1', 'cat_bui_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_bui_tribulation_4_2', 'cat_bui_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_bui_tribulation_4_3', 'cat_bui_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_bui_tribulation_4_4', 'cat_bui_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_bui_tribulation_4_5', 'cat_bui_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_bui_tribulation_5_1', 'cat_bui_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_bui_tribulation_5_2', 'cat_bui_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_bui_tribulation_5_3', 'cat_bui_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_bui_tribulation_5_4', 'cat_bui_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_bui_tribulation_5_5', 'cat_bui_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_bui_tribulation_6_1', 'cat_bui_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_bui_tribulation_6_2', 'cat_bui_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_bui_tribulation_6_3', 'cat_bui_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_bui_tribulation_6_4', 'cat_bui_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_bui_tribulation_6_5', 'cat_bui_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_bui_tribulation_7_1', 'cat_bui_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_bui_tribulation_7_2', 'cat_bui_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_bui_tribulation_7_3', 'cat_bui_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_bui_tribulation_7_4', 'cat_bui_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_bui_tribulation_7_5', 'cat_bui_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_bui_general_ritual_1', 'cat_bui_general_ritual', 'General Ritual Tool 1'),
('tool_bui_general_ritual_2', 'cat_bui_general_ritual', 'General Ritual Tool 2'),
('tool_bui_general_ritual_3', 'cat_bui_general_ritual', 'General Ritual Tool 3'),
('tool_bui_general_ritual_4', 'cat_bui_general_ritual', 'General Ritual Tool 4'),
('tool_bui_general_ritual_5', 'cat_bui_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_bui_exclusive_ritual_1', 'cat_bui_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_bui_exclusive_ritual_2', 'cat_bui_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_bui_exclusive_ritual_3', 'cat_bui_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_bui_exclusive_ritual_4', 'cat_bui_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_bui_exclusive_ritual_5', 'cat_bui_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_bui_herbal_medicine_1', 'cat_bui_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_bui_herbal_medicine_2', 'cat_bui_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_bui_herbal_medicine_3', 'cat_bui_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_bui_herbal_medicine_4', 'cat_bui_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_bui_herbal_medicine_5', 'cat_bui_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 12. CARD ADMIRALS
-- ========================================================

-- 1. Game Architecture (CARD_ADMIRALS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_admiral_2', 'Upgarde Realm Card Admirals', 'UPGRADE_REALM', 'CARD_ADMIRALS', 'Card Admiral Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cad_tribulation_1', 'arch_card_admiral_2', 'Tribulation 1'),
('cat_cad_tribulation_2', 'arch_card_admiral_2', 'Tribulation 2'),
('cat_cad_tribulation_3', 'arch_card_admiral_2', 'Tribulation 3'),
('cat_cad_tribulation_4', 'arch_card_admiral_2', 'Tribulation 4'),
('cat_cad_tribulation_5', 'arch_card_admiral_2', 'Tribulation 5'),
('cat_cad_tribulation_6', 'arch_card_admiral_2', 'Tribulation 6'),
('cat_cad_tribulation_7', 'arch_card_admiral_2', 'Tribulation 7'),
('cat_cad_general_ritual', 'arch_card_admiral_2', 'General Ritual'),
('cat_cad_exclusive_ritual', 'arch_card_admiral_2', 'Exclusive Ritual'),
('cat_cad_herbal_medicine', 'arch_card_admiral_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cad_tribulation_1_1', 'cat_cad_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cad_tribulation_1_2', 'cat_cad_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cad_tribulation_1_3', 'cat_cad_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cad_tribulation_1_4', 'cat_cad_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cad_tribulation_1_5', 'cat_cad_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cad_tribulation_2_1', 'cat_cad_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cad_tribulation_2_2', 'cat_cad_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cad_tribulation_2_3', 'cat_cad_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cad_tribulation_2_4', 'cat_cad_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cad_tribulation_2_5', 'cat_cad_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cad_tribulation_3_1', 'cat_cad_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cad_tribulation_3_2', 'cat_cad_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cad_tribulation_3_3', 'cat_cad_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cad_tribulation_3_4', 'cat_cad_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cad_tribulation_3_5', 'cat_cad_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cad_tribulation_4_1', 'cat_cad_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cad_tribulation_4_2', 'cat_cad_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cad_tribulation_4_3', 'cat_cad_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cad_tribulation_4_4', 'cat_cad_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cad_tribulation_4_5', 'cat_cad_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cad_tribulation_5_1', 'cat_cad_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cad_tribulation_5_2', 'cat_cad_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cad_tribulation_5_3', 'cat_cad_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cad_tribulation_5_4', 'cat_cad_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cad_tribulation_5_5', 'cat_cad_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cad_tribulation_6_1', 'cat_cad_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cad_tribulation_6_2', 'cat_cad_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cad_tribulation_6_3', 'cat_cad_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cad_tribulation_6_4', 'cat_cad_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cad_tribulation_6_5', 'cat_cad_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cad_tribulation_7_1', 'cat_cad_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cad_tribulation_7_2', 'cat_cad_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cad_tribulation_7_3', 'cat_cad_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cad_tribulation_7_4', 'cat_cad_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cad_tribulation_7_5', 'cat_cad_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cad_general_ritual_1', 'cat_cad_general_ritual', 'General Ritual Tool 1'),
('tool_cad_general_ritual_2', 'cat_cad_general_ritual', 'General Ritual Tool 2'),
('tool_cad_general_ritual_3', 'cat_cad_general_ritual', 'General Ritual Tool 3'),
('tool_cad_general_ritual_4', 'cat_cad_general_ritual', 'General Ritual Tool 4'),
('tool_cad_general_ritual_5', 'cat_cad_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cad_exclusive_ritual_1', 'cat_cad_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cad_exclusive_ritual_2', 'cat_cad_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cad_exclusive_ritual_3', 'cat_cad_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cad_exclusive_ritual_4', 'cat_cad_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cad_exclusive_ritual_5', 'cat_cad_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cad_herbal_medicine_1', 'cat_cad_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cad_herbal_medicine_2', 'cat_cad_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cad_herbal_medicine_3', 'cat_cad_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cad_herbal_medicine_4', 'cat_cad_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cad_herbal_medicine_5', 'cat_cad_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 13. CARD CAPTAINS
-- ========================================================

-- 1. Game Architecture (CARD_CAPTAINS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_captain_2', 'Upgrade Realm card Captains', 'UPGRADE_REALM', 'CARD_CAPTAINS', 'Card Captain Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cca_tribulation_1', 'arch_card_captain_2', 'Tribulation 1'),
('cat_cca_tribulation_2', 'arch_card_captain_2', 'Tribulation 2'),
('cat_cca_tribulation_3', 'arch_card_captain_2', 'Tribulation 3'),
('cat_cca_tribulation_4', 'arch_card_captain_2', 'Tribulation 4'),
('cat_cca_tribulation_5', 'arch_card_captain_2', 'Tribulation 5'),
('cat_cca_tribulation_6', 'arch_card_captain_2', 'Tribulation 6'),
('cat_cca_tribulation_7', 'arch_card_captain_2', 'Tribulation 7'),
('cat_cca_general_ritual', 'arch_card_captain_2', 'General Ritual'),
('cat_cca_exclusive_ritual', 'arch_card_captain_2', 'Exclusive Ritual'),
('cat_cca_herbal_medicine', 'arch_card_captain_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cca_tribulation_1_1', 'cat_cca_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cca_tribulation_1_2', 'cat_cca_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cca_tribulation_1_3', 'cat_cca_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cca_tribulation_1_4', 'cat_cca_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cca_tribulation_1_5', 'cat_cca_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cca_tribulation_2_1', 'cat_cca_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cca_tribulation_2_2', 'cat_cca_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cca_tribulation_2_3', 'cat_cca_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cca_tribulation_2_4', 'cat_cca_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cca_tribulation_2_5', 'cat_cca_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cca_tribulation_3_1', 'cat_cca_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cca_tribulation_3_2', 'cat_cca_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cca_tribulation_3_3', 'cat_cca_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cca_tribulation_3_4', 'cat_cca_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cca_tribulation_3_5', 'cat_cca_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cca_tribulation_4_1', 'cat_cca_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cca_tribulation_4_2', 'cat_cca_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cca_tribulation_4_3', 'cat_cca_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cca_tribulation_4_4', 'cat_cca_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cca_tribulation_4_5', 'cat_cca_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cca_tribulation_5_1', 'cat_cca_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cca_tribulation_5_2', 'cat_cca_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cca_tribulation_5_3', 'cat_cca_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cca_tribulation_5_4', 'cat_cca_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cca_tribulation_5_5', 'cat_cca_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cca_tribulation_6_1', 'cat_cca_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cca_tribulation_6_2', 'cat_cca_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cca_tribulation_6_3', 'cat_cca_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cca_tribulation_6_4', 'cat_cca_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cca_tribulation_6_5', 'cat_cca_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cca_tribulation_7_1', 'cat_cca_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cca_tribulation_7_2', 'cat_cca_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cca_tribulation_7_3', 'cat_cca_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cca_tribulation_7_4', 'cat_cca_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cca_tribulation_7_5', 'cat_cca_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cca_general_ritual_1', 'cat_cca_general_ritual', 'General Ritual Tool 1'),
('tool_cca_general_ritual_2', 'cat_cca_general_ritual', 'General Ritual Tool 2'),
('tool_cca_general_ritual_3', 'cat_cca_general_ritual', 'General Ritual Tool 3'),
('tool_cca_general_ritual_4', 'cat_cca_general_ritual', 'General Ritual Tool 4'),
('tool_cca_general_ritual_5', 'cat_cca_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cca_exclusive_ritual_1', 'cat_cca_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cca_exclusive_ritual_2', 'cat_cca_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cca_exclusive_ritual_3', 'cat_cca_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cca_exclusive_ritual_4', 'cat_cca_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cca_exclusive_ritual_5', 'cat_cca_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cca_herbal_medicine_1', 'cat_cca_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cca_herbal_medicine_2', 'cat_cca_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cca_herbal_medicine_3', 'cat_cca_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cca_herbal_medicine_4', 'cat_cca_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cca_herbal_medicine_5', 'cat_cca_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 14. CARD COLONELS
-- ========================================================

-- 1. Game Architecture (CARD_COLONELS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_colonel_2', 'Upgrade Realm Card Colonels', 'UPGRADE_REALM', 'CARD_COLONELS', 'Card Colonel Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cco_tribulation_1', 'arch_card_colonel_2', 'Tribulation 1'),
('cat_cco_tribulation_2', 'arch_card_colonel_2', 'Tribulation 2'),
('cat_cco_tribulation_3', 'arch_card_colonel_2', 'Tribulation 3'),
('cat_cco_tribulation_4', 'arch_card_colonel_2', 'Tribulation 4'),
('cat_cco_tribulation_5', 'arch_card_colonel_2', 'Tribulation 5'),
('cat_cco_tribulation_6', 'arch_card_colonel_2', 'Tribulation 6'),
('cat_cco_tribulation_7', 'arch_card_colonel_2', 'Tribulation 7'),
('cat_cco_general_ritual', 'arch_card_colonel_2', 'General Ritual'),
('cat_cco_exclusive_ritual', 'arch_card_colonel_2', 'Exclusive Ritual'),
('cat_cco_herbal_medicine', 'arch_card_colonel_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cco_tribulation_1_1', 'cat_cco_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cco_tribulation_1_2', 'cat_cco_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cco_tribulation_1_3', 'cat_cco_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cco_tribulation_1_4', 'cat_cco_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cco_tribulation_1_5', 'cat_cco_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cco_tribulation_2_1', 'cat_cco_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cco_tribulation_2_2', 'cat_cco_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cco_tribulation_2_3', 'cat_cco_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cco_tribulation_2_4', 'cat_cco_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cco_tribulation_2_5', 'cat_cco_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cco_tribulation_3_1', 'cat_cco_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cco_tribulation_3_2', 'cat_cco_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cco_tribulation_3_3', 'cat_cco_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cco_tribulation_3_4', 'cat_cco_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cco_tribulation_3_5', 'cat_cco_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cco_tribulation_4_1', 'cat_cco_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cco_tribulation_4_2', 'cat_cco_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cco_tribulation_4_3', 'cat_cco_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cco_tribulation_4_4', 'cat_cco_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cco_tribulation_4_5', 'cat_cco_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cco_tribulation_5_1', 'cat_cco_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cco_tribulation_5_2', 'cat_cco_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cco_tribulation_5_3', 'cat_cco_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cco_tribulation_5_4', 'cat_cco_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cco_tribulation_5_5', 'cat_cco_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cco_tribulation_6_1', 'cat_cco_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cco_tribulation_6_2', 'cat_cco_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cco_tribulation_6_3', 'cat_cco_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cco_tribulation_6_4', 'cat_cco_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cco_tribulation_6_5', 'cat_cco_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cco_tribulation_7_1', 'cat_cco_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cco_tribulation_7_2', 'cat_cco_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cco_tribulation_7_3', 'cat_cco_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cco_tribulation_7_4', 'cat_cco_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cco_tribulation_7_5', 'cat_cco_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cco_general_ritual_1', 'cat_cco_general_ritual', 'General Ritual Tool 1'),
('tool_cco_general_ritual_2', 'cat_cco_general_ritual', 'General Ritual Tool 2'),
('tool_cco_general_ritual_3', 'cat_cco_general_ritual', 'General Ritual Tool 3'),
('tool_cco_general_ritual_4', 'cat_cco_general_ritual', 'General Ritual Tool 4'),
('tool_cco_general_ritual_5', 'cat_cco_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cco_exclusive_ritual_1', 'cat_cco_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cco_exclusive_ritual_2', 'cat_cco_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cco_exclusive_ritual_3', 'cat_cco_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cco_exclusive_ritual_4', 'cat_cco_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cco_exclusive_ritual_5', 'cat_cco_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cco_herbal_medicine_1', 'cat_cco_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cco_herbal_medicine_2', 'cat_cco_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cco_herbal_medicine_3', 'cat_cco_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cco_herbal_medicine_4', 'cat_cco_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cco_herbal_medicine_5', 'cat_cco_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 15. CARD GENERALS
-- ========================================================

-- 1. Game Architecture (CARD_GENERALS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_general_2', 'Upgrade Realm Card Generals', 'UPGRADE_REALM', 'CARD_GENERALS', 'Card General Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cge_tribulation_1', 'arch_card_general_2', 'Tribulation 1'),
('cat_cge_tribulation_2', 'arch_card_general_2', 'Tribulation 2'),
('cat_cge_tribulation_3', 'arch_card_general_2', 'Tribulation 3'),
('cat_cge_tribulation_4', 'arch_card_general_2', 'Tribulation 4'),
('cat_cge_tribulation_5', 'arch_card_general_2', 'Tribulation 5'),
('cat_cge_tribulation_6', 'arch_card_general_2', 'Tribulation 6'),
('cat_cge_tribulation_7', 'arch_card_general_2', 'Tribulation 7'),
('cat_cge_general_ritual', 'arch_card_general_2', 'General Ritual'),
('cat_cge_exclusive_ritual', 'arch_card_general_2', 'Exclusive Ritual'),
('cat_cge_herbal_medicine', 'arch_card_general_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cge_tribulation_1_1', 'cat_cge_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cge_tribulation_1_2', 'cat_cge_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cge_tribulation_1_3', 'cat_cge_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cge_tribulation_1_4', 'cat_cge_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cge_tribulation_1_5', 'cat_cge_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cge_tribulation_2_1', 'cat_cge_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cge_tribulation_2_2', 'cat_cge_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cge_tribulation_2_3', 'cat_cge_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cge_tribulation_2_4', 'cat_cge_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cge_tribulation_2_5', 'cat_cge_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cge_tribulation_3_1', 'cat_cge_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cge_tribulation_3_2', 'cat_cge_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cge_tribulation_3_3', 'cat_cge_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cge_tribulation_3_4', 'cat_cge_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cge_tribulation_3_5', 'cat_cge_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cge_tribulation_4_1', 'cat_cge_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cge_tribulation_4_2', 'cat_cge_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cge_tribulation_4_3', 'cat_cge_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cge_tribulation_4_4', 'cat_cge_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cge_tribulation_4_5', 'cat_cge_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cge_tribulation_5_1', 'cat_cge_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cge_tribulation_5_2', 'cat_cge_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cge_tribulation_5_3', 'cat_cge_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cge_tribulation_5_4', 'cat_cge_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cge_tribulation_5_5', 'cat_cge_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cge_tribulation_6_1', 'cat_cge_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cge_tribulation_6_2', 'cat_cge_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cge_tribulation_6_3', 'cat_cge_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cge_tribulation_6_4', 'cat_cge_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cge_tribulation_6_5', 'cat_cge_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cge_tribulation_7_1', 'cat_cge_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cge_tribulation_7_2', 'cat_cge_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cge_tribulation_7_3', 'cat_cge_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cge_tribulation_7_4', 'cat_cge_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cge_tribulation_7_5', 'cat_cge_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cge_general_ritual_1', 'cat_cge_general_ritual', 'General Ritual Tool 1'),
('tool_cge_general_ritual_2', 'cat_cge_general_ritual', 'General Ritual Tool 2'),
('tool_cge_general_ritual_3', 'cat_cge_general_ritual', 'General Ritual Tool 3'),
('tool_cge_general_ritual_4', 'cat_cge_general_ritual', 'General Ritual Tool 4'),
('tool_cge_general_ritual_5', 'cat_cge_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cge_exclusive_ritual_1', 'cat_cge_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cge_exclusive_ritual_2', 'cat_cge_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cge_exclusive_ritual_3', 'cat_cge_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cge_exclusive_ritual_4', 'cat_cge_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cge_exclusive_ritual_5', 'cat_cge_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cge_herbal_medicine_1', 'cat_cge_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cge_herbal_medicine_2', 'cat_cge_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cge_herbal_medicine_3', 'cat_cge_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cge_herbal_medicine_4', 'cat_cge_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cge_herbal_medicine_5', 'cat_cge_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 16. CARD HEROES
-- ========================================================

-- 1. Game Architecture (CARD_HEROES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_hero_2', 'Upgrade Realm Card Heroes', 'UPGRADE_REALM', 'CARD_HEROES', 'Card Hero Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_che_tribulation_1', 'arch_card_hero_2', 'Tribulation 1'),
('cat_che_tribulation_2', 'arch_card_hero_2', 'Tribulation 2'),
('cat_che_tribulation_3', 'arch_card_hero_2', 'Tribulation 3'),
('cat_che_tribulation_4', 'arch_card_hero_2', 'Tribulation 4'),
('cat_che_tribulation_5', 'arch_card_hero_2', 'Tribulation 5'),
('cat_che_tribulation_6', 'arch_card_hero_2', 'Tribulation 6'),
('cat_che_tribulation_7', 'arch_card_hero_2', 'Tribulation 7'),
('cat_che_general_ritual', 'arch_card_hero_2', 'General Ritual'),
('cat_che_exclusive_ritual', 'arch_card_hero_2', 'Exclusive Ritual'),
('cat_che_herbal_medicine', 'arch_card_hero_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_che_tribulation_1_1', 'cat_che_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_che_tribulation_1_2', 'cat_che_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_che_tribulation_1_3', 'cat_che_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_che_tribulation_1_4', 'cat_che_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_che_tribulation_1_5', 'cat_che_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_che_tribulation_2_1', 'cat_che_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_che_tribulation_2_2', 'cat_che_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_che_tribulation_2_3', 'cat_che_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_che_tribulation_2_4', 'cat_che_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_che_tribulation_2_5', 'cat_che_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_che_tribulation_3_1', 'cat_che_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_che_tribulation_3_2', 'cat_che_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_che_tribulation_3_3', 'cat_che_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_che_tribulation_3_4', 'cat_che_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_che_tribulation_3_5', 'cat_che_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_che_tribulation_4_1', 'cat_che_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_che_tribulation_4_2', 'cat_che_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_che_tribulation_4_3', 'cat_che_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_che_tribulation_4_4', 'cat_che_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_che_tribulation_4_5', 'cat_che_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_che_tribulation_5_1', 'cat_che_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_che_tribulation_5_2', 'cat_che_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_che_tribulation_5_3', 'cat_che_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_che_tribulation_5_4', 'cat_che_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_che_tribulation_5_5', 'cat_che_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_che_tribulation_6_1', 'cat_che_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_che_tribulation_6_2', 'cat_che_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_che_tribulation_6_3', 'cat_che_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_che_tribulation_6_4', 'cat_che_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_che_tribulation_6_5', 'cat_che_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_che_tribulation_7_1', 'cat_che_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_che_tribulation_7_2', 'cat_che_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_che_tribulation_7_3', 'cat_che_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_che_tribulation_7_4', 'cat_che_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_che_tribulation_7_5', 'cat_che_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_che_general_ritual_1', 'cat_che_general_ritual', 'General Ritual Tool 1'),
('tool_che_general_ritual_2', 'cat_che_general_ritual', 'General Ritual Tool 2'),
('tool_che_general_ritual_3', 'cat_che_general_ritual', 'General Ritual Tool 3'),
('tool_che_general_ritual_4', 'cat_che_general_ritual', 'General Ritual Tool 4'),
('tool_che_general_ritual_5', 'cat_che_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_che_exclusive_ritual_1', 'cat_che_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_che_exclusive_ritual_2', 'cat_che_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_che_exclusive_ritual_3', 'cat_che_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_che_exclusive_ritual_4', 'cat_che_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_che_exclusive_ritual_5', 'cat_che_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_che_herbal_medicine_1', 'cat_che_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_che_herbal_medicine_2', 'cat_che_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_che_herbal_medicine_3', 'cat_che_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_che_herbal_medicine_4', 'cat_che_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_che_herbal_medicine_5', 'cat_che_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 17. CARD LIVES
-- ========================================================

-- 1. Game Architecture (CARD_LIVES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_live_2', 'Upgrade Realm Card Lives', 'UPGRADE_REALM', 'CARD_LIVES', 'Card Live Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cli_tribulation_1', 'arch_card_live_2', 'Tribulation 1'),
('cat_cli_tribulation_2', 'arch_card_live_2', 'Tribulation 2'),
('cat_cli_tribulation_3', 'arch_card_live_2', 'Tribulation 3'),
('cat_cli_tribulation_4', 'arch_card_live_2', 'Tribulation 4'),
('cat_cli_tribulation_5', 'arch_card_live_2', 'Tribulation 5'),
('cat_cli_tribulation_6', 'arch_card_live_2', 'Tribulation 6'),
('cat_cli_tribulation_7', 'arch_card_live_2', 'Tribulation 7'),
('cat_cli_general_ritual', 'arch_card_live_2', 'General Ritual'),
('cat_cli_exclusive_ritual', 'arch_card_live_2', 'Exclusive Ritual'),
('cat_cli_herbal_medicine', 'arch_card_live_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cli_tribulation_1_1', 'cat_cli_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cli_tribulation_1_2', 'cat_cli_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cli_tribulation_1_3', 'cat_cli_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cli_tribulation_1_4', 'cat_cli_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cli_tribulation_1_5', 'cat_cli_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cli_tribulation_2_1', 'cat_cli_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cli_tribulation_2_2', 'cat_cli_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cli_tribulation_2_3', 'cat_cli_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cli_tribulation_2_4', 'cat_cli_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cli_tribulation_2_5', 'cat_cli_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cli_tribulation_3_1', 'cat_cli_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cli_tribulation_3_2', 'cat_cli_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cli_tribulation_3_3', 'cat_cli_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cli_tribulation_3_4', 'cat_cli_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cli_tribulation_3_5', 'cat_cli_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cli_tribulation_4_1', 'cat_cli_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cli_tribulation_4_2', 'cat_cli_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cli_tribulation_4_3', 'cat_cli_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cli_tribulation_4_4', 'cat_cli_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cli_tribulation_4_5', 'cat_cli_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cli_tribulation_5_1', 'cat_cli_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cli_tribulation_5_2', 'cat_cli_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cli_tribulation_5_3', 'cat_cli_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cli_tribulation_5_4', 'cat_cli_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cli_tribulation_5_5', 'cat_cli_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cli_tribulation_6_1', 'cat_cli_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cli_tribulation_6_2', 'cat_cli_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cli_tribulation_6_3', 'cat_cli_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cli_tribulation_6_4', 'cat_cli_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cli_tribulation_6_5', 'cat_cli_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cli_tribulation_7_1', 'cat_cli_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cli_tribulation_7_2', 'cat_cli_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cli_tribulation_7_3', 'cat_cli_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cli_tribulation_7_4', 'cat_cli_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cli_tribulation_7_5', 'cat_cli_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cli_general_ritual_1', 'cat_cli_general_ritual', 'General Ritual Tool 1'),
('tool_cli_general_ritual_2', 'cat_cli_general_ritual', 'General Ritual Tool 2'),
('tool_cli_general_ritual_3', 'cat_cli_general_ritual', 'General Ritual Tool 3'),
('tool_cli_general_ritual_4', 'cat_cli_general_ritual', 'General Ritual Tool 4'),
('tool_cli_general_ritual_5', 'cat_cli_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cli_exclusive_ritual_1', 'cat_cli_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cli_exclusive_ritual_2', 'cat_cli_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cli_exclusive_ritual_3', 'cat_cli_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cli_exclusive_ritual_4', 'cat_cli_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cli_exclusive_ritual_5', 'cat_cli_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cli_herbal_medicine_1', 'cat_cli_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cli_herbal_medicine_2', 'cat_cli_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cli_herbal_medicine_3', 'cat_cli_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cli_herbal_medicine_4', 'cat_cli_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cli_herbal_medicine_5', 'cat_cli_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 18. CARD MILITARIES
-- ========================================================

-- 1. Game Architecture (CARD_MILITARIES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_military_2', 'Upgrade Realm Card Militaries', 'UPGRADE_REALM', 'CARD_MILITARIES', 'Card Military Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cmi_tribulation_1', 'arch_card_military_2', 'Tribulation 1'),
('cat_cmi_tribulation_2', 'arch_card_military_2', 'Tribulation 2'),
('cat_cmi_tribulation_3', 'arch_card_military_2', 'Tribulation 3'),
('cat_cmi_tribulation_4', 'arch_card_military_2', 'Tribulation 4'),
('cat_cmi_tribulation_5', 'arch_card_military_2', 'Tribulation 5'),
('cat_cmi_tribulation_6', 'arch_card_military_2', 'Tribulation 6'),
('cat_cmi_tribulation_7', 'arch_card_military_2', 'Tribulation 7'),
('cat_cmi_general_ritual', 'arch_card_military_2', 'General Ritual'),
('cat_cmi_exclusive_ritual', 'arch_card_military_2', 'Exclusive Ritual'),
('cat_cmi_herbal_medicine', 'arch_card_military_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cmi_tribulation_1_1', 'cat_cmi_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cmi_tribulation_1_2', 'cat_cmi_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cmi_tribulation_1_3', 'cat_cmi_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cmi_tribulation_1_4', 'cat_cmi_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cmi_tribulation_1_5', 'cat_cmi_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cmi_tribulation_2_1', 'cat_cmi_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cmi_tribulation_2_2', 'cat_cmi_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cmi_tribulation_2_3', 'cat_cmi_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cmi_tribulation_2_4', 'cat_cmi_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cmi_tribulation_2_5', 'cat_cmi_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cmi_tribulation_3_1', 'cat_cmi_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cmi_tribulation_3_2', 'cat_cmi_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cmi_tribulation_3_3', 'cat_cmi_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cmi_tribulation_3_4', 'cat_cmi_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cmi_tribulation_3_5', 'cat_cmi_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cmi_tribulation_4_1', 'cat_cmi_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cmi_tribulation_4_2', 'cat_cmi_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cmi_tribulation_4_3', 'cat_cmi_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cmi_tribulation_4_4', 'cat_cmi_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cmi_tribulation_4_5', 'cat_cmi_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cmi_tribulation_5_1', 'cat_cmi_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cmi_tribulation_5_2', 'cat_cmi_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cmi_tribulation_5_3', 'cat_cmi_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cmi_tribulation_5_4', 'cat_cmi_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cmi_tribulation_5_5', 'cat_cmi_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cmi_tribulation_6_1', 'cat_cmi_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cmi_tribulation_6_2', 'cat_cmi_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cmi_tribulation_6_3', 'cat_cmi_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cmi_tribulation_6_4', 'cat_cmi_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cmi_tribulation_6_5', 'cat_cmi_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cmi_tribulation_7_1', 'cat_cmi_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cmi_tribulation_7_2', 'cat_cmi_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cmi_tribulation_7_3', 'cat_cmi_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cmi_tribulation_7_4', 'cat_cmi_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cmi_tribulation_7_5', 'cat_cmi_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cmi_general_ritual_1', 'cat_cmi_general_ritual', 'General Ritual Tool 1'),
('tool_cmi_general_ritual_2', 'cat_cmi_general_ritual', 'General Ritual Tool 2'),
('tool_cmi_general_ritual_3', 'cat_cmi_general_ritual', 'General Ritual Tool 3'),
('tool_cmi_general_ritual_4', 'cat_cmi_general_ritual', 'General Ritual Tool 4'),
('tool_cmi_general_ritual_5', 'cat_cmi_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cmi_exclusive_ritual_1', 'cat_cmi_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cmi_exclusive_ritual_2', 'cat_cmi_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cmi_exclusive_ritual_3', 'cat_cmi_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cmi_exclusive_ritual_4', 'cat_cmi_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cmi_exclusive_ritual_5', 'cat_cmi_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cmi_herbal_medicine_1', 'cat_cmi_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cmi_herbal_medicine_2', 'cat_cmi_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cmi_herbal_medicine_3', 'cat_cmi_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cmi_herbal_medicine_4', 'cat_cmi_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cmi_herbal_medicine_5', 'cat_cmi_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 19. CARD MONSTERS
-- ========================================================

-- 1. Game Architecture (CARD_MONSTERS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_monster_2', 'Upgrade Realm Card Monsters', 'UPGRADE_REALM', 'CARD_MONSTERS', 'Card Monster Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cmo_tribulation_1', 'arch_card_monster_2', 'Tribulation 1'),
('cat_cmo_tribulation_2', 'arch_card_monster_2', 'Tribulation 2'),
('cat_cmo_tribulation_3', 'arch_card_monster_2', 'Tribulation 3'),
('cat_cmo_tribulation_4', 'arch_card_monster_2', 'Tribulation 4'),
('cat_cmo_tribulation_5', 'arch_card_monster_2', 'Tribulation 5'),
('cat_cmo_tribulation_6', 'arch_card_monster_2', 'Tribulation 6'),
('cat_cmo_tribulation_7', 'arch_card_monster_2', 'Tribulation 7'),
('cat_cmo_general_ritual', 'arch_card_monster_2', 'General Ritual'),
('cat_cmo_exclusive_ritual', 'arch_card_monster_2', 'Exclusive Ritual'),
('cat_cmo_herbal_medicine', 'arch_card_monster_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cmo_tribulation_1_1', 'cat_cmo_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cmo_tribulation_1_2', 'cat_cmo_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cmo_tribulation_1_3', 'cat_cmo_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cmo_tribulation_1_4', 'cat_cmo_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cmo_tribulation_1_5', 'cat_cmo_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cmo_tribulation_2_1', 'cat_cmo_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cmo_tribulation_2_2', 'cat_cmo_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cmo_tribulation_2_3', 'cat_cmo_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cmo_tribulation_2_4', 'cat_cmo_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cmo_tribulation_2_5', 'cat_cmo_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cmo_tribulation_3_1', 'cat_cmo_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cmo_tribulation_3_2', 'cat_cmo_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cmo_tribulation_3_3', 'cat_cmo_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cmo_tribulation_3_4', 'cat_cmo_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cmo_tribulation_3_5', 'cat_cmo_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cmo_tribulation_4_1', 'cat_cmo_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cmo_tribulation_4_2', 'cat_cmo_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cmo_tribulation_4_3', 'cat_cmo_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cmo_tribulation_4_4', 'cat_cmo_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cmo_tribulation_4_5', 'cat_cmo_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cmo_tribulation_5_1', 'cat_cmo_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cmo_tribulation_5_2', 'cat_cmo_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cmo_tribulation_5_3', 'cat_cmo_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cmo_tribulation_5_4', 'cat_cmo_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cmo_tribulation_5_5', 'cat_cmo_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cmo_tribulation_6_1', 'cat_cmo_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cmo_tribulation_6_2', 'cat_cmo_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cmo_tribulation_6_3', 'cat_cmo_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cmo_tribulation_6_4', 'cat_cmo_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cmo_tribulation_6_5', 'cat_cmo_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cmo_tribulation_7_1', 'cat_cmo_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cmo_tribulation_7_2', 'cat_cmo_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cmo_tribulation_7_3', 'cat_cmo_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cmo_tribulation_7_4', 'cat_cmo_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cmo_tribulation_7_5', 'cat_cmo_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cmo_general_ritual_1', 'cat_cmo_general_ritual', 'General Ritual Tool 1'),
('tool_cmo_general_ritual_2', 'cat_cmo_general_ritual', 'General Ritual Tool 2'),
('tool_cmo_general_ritual_3', 'cat_cmo_general_ritual', 'General Ritual Tool 3'),
('tool_cmo_general_ritual_4', 'cat_cmo_general_ritual', 'General Ritual Tool 4'),
('tool_cmo_general_ritual_5', 'cat_cmo_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cmo_exclusive_ritual_1', 'cat_cmo_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cmo_exclusive_ritual_2', 'cat_cmo_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cmo_exclusive_ritual_3', 'cat_cmo_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cmo_exclusive_ritual_4', 'cat_cmo_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cmo_exclusive_ritual_5', 'cat_cmo_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cmo_herbal_medicine_1', 'cat_cmo_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cmo_herbal_medicine_2', 'cat_cmo_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cmo_herbal_medicine_3', 'cat_cmo_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cmo_herbal_medicine_4', 'cat_cmo_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cmo_herbal_medicine_5', 'cat_cmo_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 20. CARD SOLDIERS
-- ========================================================

-- 1. Game Architecture (CARD_SOLDIERS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_soldier_2', 'Upgrade Realm Card Soldiers', 'UPGRADE_REALM', 'CARD_SOLDIERS', 'Card Soldier Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cso_tribulation_1', 'arch_card_soldier_2', 'Tribulation 1'),
('cat_cso_tribulation_2', 'arch_card_soldier_2', 'Tribulation 2'),
('cat_cso_tribulation_3', 'arch_card_soldier_2', 'Tribulation 3'),
('cat_cso_tribulation_4', 'arch_card_soldier_2', 'Tribulation 4'),
('cat_cso_tribulation_5', 'arch_card_soldier_2', 'Tribulation 5'),
('cat_cso_tribulation_6', 'arch_card_soldier_2', 'Tribulation 6'),
('cat_cso_tribulation_7', 'arch_card_soldier_2', 'Tribulation 7'),
('cat_cso_general_ritual', 'arch_card_soldier_2', 'General Ritual'),
('cat_cso_exclusive_ritual', 'arch_card_soldier_2', 'Exclusive Ritual'),
('cat_cso_herbal_medicine', 'arch_card_soldier_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cso_tribulation_1_1', 'cat_cso_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cso_tribulation_1_2', 'cat_cso_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cso_tribulation_1_3', 'cat_cso_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cso_tribulation_1_4', 'cat_cso_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cso_tribulation_1_5', 'cat_cso_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cso_tribulation_2_1', 'cat_cso_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cso_tribulation_2_2', 'cat_cso_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cso_tribulation_2_3', 'cat_cso_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cso_tribulation_2_4', 'cat_cso_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cso_tribulation_2_5', 'cat_cso_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cso_tribulation_3_1', 'cat_cso_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cso_tribulation_3_2', 'cat_cso_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cso_tribulation_3_3', 'cat_cso_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cso_tribulation_3_4', 'cat_cso_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cso_tribulation_3_5', 'cat_cso_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cso_tribulation_4_1', 'cat_cso_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cso_tribulation_4_2', 'cat_cso_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cso_tribulation_4_3', 'cat_cso_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cso_tribulation_4_4', 'cat_cso_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cso_tribulation_4_5', 'cat_cso_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cso_tribulation_5_1', 'cat_cso_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cso_tribulation_5_2', 'cat_cso_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cso_tribulation_5_3', 'cat_cso_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cso_tribulation_5_4', 'cat_cso_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cso_tribulation_5_5', 'cat_cso_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cso_tribulation_6_1', 'cat_cso_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cso_tribulation_6_2', 'cat_cso_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cso_tribulation_6_3', 'cat_cso_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cso_tribulation_6_4', 'cat_cso_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cso_tribulation_6_5', 'cat_cso_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cso_tribulation_7_1', 'cat_cso_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cso_tribulation_7_2', 'cat_cso_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cso_tribulation_7_3', 'cat_cso_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cso_tribulation_7_4', 'cat_cso_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cso_tribulation_7_5', 'cat_cso_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cso_general_ritual_1', 'cat_cso_general_ritual', 'General Ritual Tool 1'),
('tool_cso_general_ritual_2', 'cat_cso_general_ritual', 'General Ritual Tool 2'),
('tool_cso_general_ritual_3', 'cat_cso_general_ritual', 'General Ritual Tool 3'),
('tool_cso_general_ritual_4', 'cat_cso_general_ritual', 'General Ritual Tool 4'),
('tool_cso_general_ritual_5', 'cat_cso_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cso_exclusive_ritual_1', 'cat_cso_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cso_exclusive_ritual_2', 'cat_cso_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cso_exclusive_ritual_3', 'cat_cso_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cso_exclusive_ritual_4', 'cat_cso_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cso_exclusive_ritual_5', 'cat_cso_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cso_herbal_medicine_1', 'cat_cso_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cso_herbal_medicine_2', 'cat_cso_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cso_herbal_medicine_3', 'cat_cso_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cso_herbal_medicine_4', 'cat_cso_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cso_herbal_medicine_5', 'cat_cso_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 21. CARD SPELS
-- ========================================================

-- 1. Game Architecture (CARD_SPELLS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_card_spell_2', 'Upgrade Realm Card Spells', 'UPGRADE_REALM', 'CARD_SPELLS', 'Card Spell Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_csp_tribulation_1', 'arch_card_spell_2', 'Tribulation 1'),
('cat_csp_tribulation_2', 'arch_card_spell_2', 'Tribulation 2'),
('cat_csp_tribulation_3', 'arch_card_spell_2', 'Tribulation 3'),
('cat_csp_tribulation_4', 'arch_card_spell_2', 'Tribulation 4'),
('cat_csp_tribulation_5', 'arch_card_spell_2', 'Tribulation 5'),
('cat_csp_tribulation_6', 'arch_card_spell_2', 'Tribulation 6'),
('cat_csp_tribulation_7', 'arch_card_spell_2', 'Tribulation 7'),
('cat_csp_general_ritual', 'arch_card_spell_2', 'General Ritual'),
('cat_csp_exclusive_ritual', 'arch_card_spell_2', 'Exclusive Ritual'),
('cat_csp_herbal_medicine', 'arch_card_spell_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_csp_tribulation_1_1', 'cat_csp_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_csp_tribulation_1_2', 'cat_csp_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_csp_tribulation_1_3', 'cat_csp_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_csp_tribulation_1_4', 'cat_csp_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_csp_tribulation_1_5', 'cat_csp_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_csp_tribulation_2_1', 'cat_csp_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_csp_tribulation_2_2', 'cat_csp_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_csp_tribulation_2_3', 'cat_csp_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_csp_tribulation_2_4', 'cat_csp_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_csp_tribulation_2_5', 'cat_csp_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_csp_tribulation_3_1', 'cat_csp_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_csp_tribulation_3_2', 'cat_csp_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_csp_tribulation_3_3', 'cat_csp_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_csp_tribulation_3_4', 'cat_csp_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_csp_tribulation_3_5', 'cat_csp_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_csp_tribulation_4_1', 'cat_csp_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_csp_tribulation_4_2', 'cat_csp_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_csp_tribulation_4_3', 'cat_csp_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_csp_tribulation_4_4', 'cat_csp_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_csp_tribulation_4_5', 'cat_csp_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_csp_tribulation_5_1', 'cat_csp_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_csp_tribulation_5_2', 'cat_csp_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_csp_tribulation_5_3', 'cat_csp_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_csp_tribulation_5_4', 'cat_csp_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_csp_tribulation_5_5', 'cat_csp_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_csp_tribulation_6_1', 'cat_csp_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_csp_tribulation_6_2', 'cat_csp_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_csp_tribulation_6_3', 'cat_csp_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_csp_tribulation_6_4', 'cat_csp_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_csp_tribulation_6_5', 'cat_csp_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_csp_tribulation_7_1', 'cat_csp_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_csp_tribulation_7_2', 'cat_csp_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_csp_tribulation_7_3', 'cat_csp_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_csp_tribulation_7_4', 'cat_csp_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_csp_tribulation_7_5', 'cat_csp_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_csp_general_ritual_1', 'cat_csp_general_ritual', 'General Ritual Tool 1'),
('tool_csp_general_ritual_2', 'cat_csp_general_ritual', 'General Ritual Tool 2'),
('tool_csp_general_ritual_3', 'cat_csp_general_ritual', 'General Ritual Tool 3'),
('tool_csp_general_ritual_4', 'cat_csp_general_ritual', 'General Ritual Tool 4'),
('tool_csp_general_ritual_5', 'cat_csp_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_csp_exclusive_ritual_1', 'cat_csp_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_csp_exclusive_ritual_2', 'cat_csp_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_csp_exclusive_ritual_3', 'cat_csp_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_csp_exclusive_ritual_4', 'cat_csp_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_csp_exclusive_ritual_5', 'cat_csp_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_csp_herbal_medicine_1', 'cat_csp_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_csp_herbal_medicine_2', 'cat_csp_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_csp_herbal_medicine_3', 'cat_csp_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_csp_herbal_medicine_4', 'cat_csp_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_csp_herbal_medicine_5', 'cat_csp_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 22. COLLABORATION EQUIPMENTS
-- ========================================================

-- 1. Game Architecture (COLLABORATION_EQUIPMENTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_collaboration_equipment_2', 'Upgrade Realm Collaboration Equipments', 'UPGRADE_REALM', 'COLLABORATION_EQUIPMENTS', 'Collaboration Equipment Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ceq_tribulation_1', 'arch_collaboration_equipment_2', 'Tribulation 1'),
('cat_ceq_tribulation_2', 'arch_collaboration_equipment_2', 'Tribulation 2'),
('cat_ceq_tribulation_3', 'arch_collaboration_equipment_2', 'Tribulation 3'),
('cat_ceq_tribulation_4', 'arch_collaboration_equipment_2', 'Tribulation 4'),
('cat_ceq_tribulation_5', 'arch_collaboration_equipment_2', 'Tribulation 5'),
('cat_ceq_tribulation_6', 'arch_collaboration_equipment_2', 'Tribulation 6'),
('cat_ceq_tribulation_7', 'arch_collaboration_equipment_2', 'Tribulation 7'),
('cat_ceq_general_ritual', 'arch_collaboration_equipment_2', 'General Ritual'),
('cat_ceq_exclusive_ritual', 'arch_collaboration_equipment_2', 'Exclusive Ritual'),
('cat_ceq_herbal_medicine', 'arch_collaboration_equipment_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_ceq_tribulation_1_1', 'cat_ceq_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_ceq_tribulation_1_2', 'cat_ceq_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_ceq_tribulation_1_3', 'cat_ceq_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_ceq_tribulation_1_4', 'cat_ceq_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_ceq_tribulation_1_5', 'cat_ceq_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_ceq_tribulation_2_1', 'cat_ceq_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_ceq_tribulation_2_2', 'cat_ceq_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_ceq_tribulation_2_3', 'cat_ceq_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_ceq_tribulation_2_4', 'cat_ceq_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_ceq_tribulation_2_5', 'cat_ceq_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_ceq_tribulation_3_1', 'cat_ceq_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_ceq_tribulation_3_2', 'cat_ceq_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_ceq_tribulation_3_3', 'cat_ceq_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_ceq_tribulation_3_4', 'cat_ceq_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_ceq_tribulation_3_5', 'cat_ceq_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_ceq_tribulation_4_1', 'cat_ceq_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_ceq_tribulation_4_2', 'cat_ceq_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_ceq_tribulation_4_3', 'cat_ceq_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_ceq_tribulation_4_4', 'cat_ceq_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_ceq_tribulation_4_5', 'cat_ceq_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_ceq_tribulation_5_1', 'cat_ceq_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_ceq_tribulation_5_2', 'cat_ceq_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_ceq_tribulation_5_3', 'cat_ceq_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_ceq_tribulation_5_4', 'cat_ceq_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_ceq_tribulation_5_5', 'cat_ceq_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_ceq_tribulation_6_1', 'cat_ceq_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_ceq_tribulation_6_2', 'cat_ceq_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_ceq_tribulation_6_3', 'cat_ceq_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_ceq_tribulation_6_4', 'cat_ceq_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_ceq_tribulation_6_5', 'cat_ceq_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_ceq_tribulation_7_1', 'cat_ceq_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_ceq_tribulation_7_2', 'cat_ceq_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_ceq_tribulation_7_3', 'cat_ceq_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_ceq_tribulation_7_4', 'cat_ceq_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_ceq_tribulation_7_5', 'cat_ceq_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_ceq_general_ritual_1', 'cat_ceq_general_ritual', 'General Ritual Tool 1'),
('tool_ceq_general_ritual_2', 'cat_ceq_general_ritual', 'General Ritual Tool 2'),
('tool_ceq_general_ritual_3', 'cat_ceq_general_ritual', 'General Ritual Tool 3'),
('tool_ceq_general_ritual_4', 'cat_ceq_general_ritual', 'General Ritual Tool 4'),
('tool_ceq_general_ritual_5', 'cat_ceq_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_ceq_exclusive_ritual_1', 'cat_ceq_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_ceq_exclusive_ritual_2', 'cat_ceq_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_ceq_exclusive_ritual_3', 'cat_ceq_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_ceq_exclusive_ritual_4', 'cat_ceq_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_ceq_exclusive_ritual_5', 'cat_ceq_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_ceq_herbal_medicine_1', 'cat_ceq_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_ceq_herbal_medicine_2', 'cat_ceq_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_ceq_herbal_medicine_3', 'cat_ceq_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_ceq_herbal_medicine_4', 'cat_ceq_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_ceq_herbal_medicine_5', 'cat_ceq_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 23. COLLABORATIONS
-- ========================================================

-- 1. Game Architecture (COLLABORATIONS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_collaboration_2', 'Upgrade Realm Collaborations', 'UPGRADE_REALM', 'COLLABORATIONS', 'Collaboration Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_col_tribulation_1', 'arch_collaboration_2', 'Tribulation 1'),
('cat_col_tribulation_2', 'arch_collaboration_2', 'Tribulation 2'),
('cat_col_tribulation_3', 'arch_collaboration_2', 'Tribulation 3'),
('cat_col_tribulation_4', 'arch_collaboration_2', 'Tribulation 4'),
('cat_col_tribulation_5', 'arch_collaboration_2', 'Tribulation 5'),
('cat_col_tribulation_6', 'arch_collaboration_2', 'Tribulation 6'),
('cat_col_tribulation_7', 'arch_collaboration_2', 'Tribulation 7'),
('cat_col_general_ritual', 'arch_collaboration_2', 'General Ritual'),
('cat_col_exclusive_ritual', 'arch_collaboration_2', 'Exclusive Ritual'),
('cat_col_herbal_medicine', 'arch_collaboration_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_col_tribulation_1_1', 'cat_col_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_col_tribulation_1_2', 'cat_col_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_col_tribulation_1_3', 'cat_col_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_col_tribulation_1_4', 'cat_col_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_col_tribulation_1_5', 'cat_col_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_col_tribulation_2_1', 'cat_col_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_col_tribulation_2_2', 'cat_col_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_col_tribulation_2_3', 'cat_col_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_col_tribulation_2_4', 'cat_col_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_col_tribulation_2_5', 'cat_col_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_col_tribulation_3_1', 'cat_col_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_col_tribulation_3_2', 'cat_col_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_col_tribulation_3_3', 'cat_col_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_col_tribulation_3_4', 'cat_col_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_col_tribulation_3_5', 'cat_col_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_col_tribulation_4_1', 'cat_col_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_col_tribulation_4_2', 'cat_col_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_col_tribulation_4_3', 'cat_col_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_col_tribulation_4_4', 'cat_col_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_col_tribulation_4_5', 'cat_col_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_col_tribulation_5_1', 'cat_col_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_col_tribulation_5_2', 'cat_col_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_col_tribulation_5_3', 'cat_col_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_col_tribulation_5_4', 'cat_col_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_col_tribulation_5_5', 'cat_col_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_col_tribulation_6_1', 'cat_col_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_col_tribulation_6_2', 'cat_col_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_col_tribulation_6_3', 'cat_col_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_col_tribulation_6_4', 'cat_col_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_col_tribulation_6_5', 'cat_col_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_col_tribulation_7_1', 'cat_col_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_col_tribulation_7_2', 'cat_col_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_col_tribulation_7_3', 'cat_col_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_col_tribulation_7_4', 'cat_col_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_col_tribulation_7_5', 'cat_col_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_col_general_ritual_1', 'cat_col_general_ritual', 'General Ritual Tool 1'),
('tool_col_general_ritual_2', 'cat_col_general_ritual', 'General Ritual Tool 2'),
('tool_col_general_ritual_3', 'cat_col_general_ritual', 'General Ritual Tool 3'),
('tool_col_general_ritual_4', 'cat_col_general_ritual', 'General Ritual Tool 4'),
('tool_col_general_ritual_5', 'cat_col_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_col_exclusive_ritual_1', 'cat_col_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_col_exclusive_ritual_2', 'cat_col_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_col_exclusive_ritual_3', 'cat_col_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_col_exclusive_ritual_4', 'cat_col_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_col_exclusive_ritual_5', 'cat_col_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_col_herbal_medicine_1', 'cat_col_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_col_herbal_medicine_2', 'cat_col_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_col_herbal_medicine_3', 'cat_col_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_col_herbal_medicine_4', 'cat_col_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_col_herbal_medicine_5', 'cat_col_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 24. CORES
-- ========================================================

-- 1. Game Architecture (CORES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_core_2', 'Upgrade Realm Cores', 'UPGRADE_REALM', 'CORES', 'Core Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_cor_tribulation_1', 'arch_core_2', 'Tribulation 1'),
('cat_cor_tribulation_2', 'arch_core_2', 'Tribulation 2'),
('cat_cor_tribulation_3', 'arch_core_2', 'Tribulation 3'),
('cat_cor_tribulation_4', 'arch_core_2', 'Tribulation 4'),
('cat_cor_tribulation_5', 'arch_core_2', 'Tribulation 5'),
('cat_cor_tribulation_6', 'arch_core_2', 'Tribulation 6'),
('cat_cor_tribulation_7', 'arch_core_2', 'Tribulation 7'),
('cat_cor_general_ritual', 'arch_core_2', 'General Ritual'),
('cat_cor_exclusive_ritual', 'arch_core_2', 'Exclusive Ritual'),
('cat_cor_herbal_medicine', 'arch_core_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_cor_tribulation_1_1', 'cat_cor_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_cor_tribulation_1_2', 'cat_cor_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_cor_tribulation_1_3', 'cat_cor_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_cor_tribulation_1_4', 'cat_cor_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_cor_tribulation_1_5', 'cat_cor_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_cor_tribulation_2_1', 'cat_cor_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_cor_tribulation_2_2', 'cat_cor_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_cor_tribulation_2_3', 'cat_cor_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_cor_tribulation_2_4', 'cat_cor_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_cor_tribulation_2_5', 'cat_cor_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_cor_tribulation_3_1', 'cat_cor_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_cor_tribulation_3_2', 'cat_cor_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_cor_tribulation_3_3', 'cat_cor_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_cor_tribulation_3_4', 'cat_cor_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_cor_tribulation_3_5', 'cat_cor_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_cor_tribulation_4_1', 'cat_cor_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_cor_tribulation_4_2', 'cat_cor_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_cor_tribulation_4_3', 'cat_cor_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_cor_tribulation_4_4', 'cat_cor_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_cor_tribulation_4_5', 'cat_cor_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_cor_tribulation_5_1', 'cat_cor_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_cor_tribulation_5_2', 'cat_cor_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_cor_tribulation_5_3', 'cat_cor_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_cor_tribulation_5_4', 'cat_cor_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_cor_tribulation_5_5', 'cat_cor_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_cor_tribulation_6_1', 'cat_cor_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_cor_tribulation_6_2', 'cat_cor_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_cor_tribulation_6_3', 'cat_cor_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_cor_tribulation_6_4', 'cat_cor_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_cor_tribulation_6_5', 'cat_cor_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_cor_tribulation_7_1', 'cat_cor_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_cor_tribulation_7_2', 'cat_cor_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_cor_tribulation_7_3', 'cat_cor_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_cor_tribulation_7_4', 'cat_cor_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_cor_tribulation_7_5', 'cat_cor_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_cor_general_ritual_1', 'cat_cor_general_ritual', 'General Ritual Tool 1'),
('tool_cor_general_ritual_2', 'cat_cor_general_ritual', 'General Ritual Tool 2'),
('tool_cor_general_ritual_3', 'cat_cor_general_ritual', 'General Ritual Tool 3'),
('tool_cor_general_ritual_4', 'cat_cor_general_ritual', 'General Ritual Tool 4'),
('tool_cor_general_ritual_5', 'cat_cor_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_cor_exclusive_ritual_1', 'cat_cor_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_cor_exclusive_ritual_2', 'cat_cor_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_cor_exclusive_ritual_3', 'cat_cor_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_cor_exclusive_ritual_4', 'cat_cor_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_cor_exclusive_ritual_5', 'cat_cor_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_cor_herbal_medicine_1', 'cat_cor_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_cor_herbal_medicine_2', 'cat_cor_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_cor_herbal_medicine_3', 'cat_cor_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_cor_herbal_medicine_4', 'cat_cor_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_cor_herbal_medicine_5', 'cat_cor_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 25. EMOJIS
-- ========================================================

-- 1. Game Architecture (EMOJIS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_emoji_2', 'Upgrade Realm Emojis', 'UPGRADE_REALM', 'EMOJIS', 'Emoji Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_emo_tribulation_1', 'arch_emoji_2', 'Tribulation 1'),
('cat_emo_tribulation_2', 'arch_emoji_2', 'Tribulation 2'),
('cat_emo_tribulation_3', 'arch_emoji_2', 'Tribulation 3'),
('cat_emo_tribulation_4', 'arch_emoji_2', 'Tribulation 4'),
('cat_emo_tribulation_5', 'arch_emoji_2', 'Tribulation 5'),
('cat_emo_tribulation_6', 'arch_emoji_2', 'Tribulation 6'),
('cat_emo_tribulation_7', 'arch_emoji_2', 'Tribulation 7'),
('cat_emo_general_ritual', 'arch_emoji_2', 'General Ritual'),
('cat_emo_exclusive_ritual', 'arch_emoji_2', 'Exclusive Ritual'),
('cat_emo_herbal_medicine', 'arch_emoji_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_emo_tribulation_1_1', 'cat_emo_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_emo_tribulation_1_2', 'cat_emo_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_emo_tribulation_1_3', 'cat_emo_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_emo_tribulation_1_4', 'cat_emo_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_emo_tribulation_1_5', 'cat_emo_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_emo_tribulation_2_1', 'cat_emo_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_emo_tribulation_2_2', 'cat_emo_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_emo_tribulation_2_3', 'cat_emo_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_emo_tribulation_2_4', 'cat_emo_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_emo_tribulation_2_5', 'cat_emo_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_emo_tribulation_3_1', 'cat_emo_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_emo_tribulation_3_2', 'cat_emo_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_emo_tribulation_3_3', 'cat_emo_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_emo_tribulation_3_4', 'cat_emo_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_emo_tribulation_3_5', 'cat_emo_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_emo_tribulation_4_1', 'cat_emo_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_emo_tribulation_4_2', 'cat_emo_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_emo_tribulation_4_3', 'cat_emo_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_emo_tribulation_4_4', 'cat_emo_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_emo_tribulation_4_5', 'cat_emo_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_emo_tribulation_5_1', 'cat_emo_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_emo_tribulation_5_2', 'cat_emo_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_emo_tribulation_5_3', 'cat_emo_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_emo_tribulation_5_4', 'cat_emo_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_emo_tribulation_5_5', 'cat_emo_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_emo_tribulation_6_1', 'cat_emo_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_emo_tribulation_6_2', 'cat_emo_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_emo_tribulation_6_3', 'cat_emo_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_emo_tribulation_6_4', 'cat_emo_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_emo_tribulation_6_5', 'cat_emo_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_emo_tribulation_7_1', 'cat_emo_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_emo_tribulation_7_2', 'cat_emo_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_emo_tribulation_7_3', 'cat_emo_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_emo_tribulation_7_4', 'cat_emo_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_emo_tribulation_7_5', 'cat_emo_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_emo_general_ritual_1', 'cat_emo_general_ritual', 'General Ritual Tool 1'),
('tool_emo_general_ritual_2', 'cat_emo_general_ritual', 'General Ritual Tool 2'),
('tool_emo_general_ritual_3', 'cat_emo_general_ritual', 'General Ritual Tool 3'),
('tool_emo_general_ritual_4', 'cat_emo_general_ritual', 'General Ritual Tool 4'),
('tool_emo_general_ritual_5', 'cat_emo_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_emo_exclusive_ritual_1', 'cat_emo_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_emo_exclusive_ritual_2', 'cat_emo_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_emo_exclusive_ritual_3', 'cat_emo_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_emo_exclusive_ritual_4', 'cat_emo_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_emo_exclusive_ritual_5', 'cat_emo_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_emo_herbal_medicine_1', 'cat_emo_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_emo_herbal_medicine_2', 'cat_emo_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_emo_herbal_medicine_3', 'cat_emo_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_emo_herbal_medicine_4', 'cat_emo_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_emo_herbal_medicine_5', 'cat_emo_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 26. EQUIPMENTS
-- ========================================================

-- 1. Game Architecture (EQUIPMENTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_equipment_2', 'Upgrade Realm Equipments', 'UPGRADE_REALM', 'EQUIPMENTS', 'Equipment and Artifact Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_equ_tribulation_1', 'arch_equipment_2', 'Tribulation 1'),
('cat_equ_tribulation_2', 'arch_equipment_2', 'Tribulation 2'),
('cat_equ_tribulation_3', 'arch_equipment_2', 'Tribulation 3'),
('cat_equ_tribulation_4', 'arch_equipment_2', 'Tribulation 4'),
('cat_equ_tribulation_5', 'arch_equipment_2', 'Tribulation 5'),
('cat_equ_tribulation_6', 'arch_equipment_2', 'Tribulation 6'),
('cat_equ_tribulation_7', 'arch_equipment_2', 'Tribulation 7'),
('cat_equ_general_ritual', 'arch_equipment_2', 'General Ritual'),
('cat_equ_exclusive_ritual', 'arch_equipment_2', 'Exclusive Ritual'),
('cat_equ_herbal_medicine', 'arch_equipment_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_equ_tribulation_1_1', 'cat_equ_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_equ_tribulation_1_2', 'cat_equ_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_equ_tribulation_1_3', 'cat_equ_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_equ_tribulation_1_4', 'cat_equ_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_equ_tribulation_1_5', 'cat_equ_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_equ_tribulation_2_1', 'cat_equ_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_equ_tribulation_2_2', 'cat_equ_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_equ_tribulation_2_3', 'cat_equ_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_equ_tribulation_2_4', 'cat_equ_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_equ_tribulation_2_5', 'cat_equ_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_equ_tribulation_3_1', 'cat_equ_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_equ_tribulation_3_2', 'cat_equ_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_equ_tribulation_3_3', 'cat_equ_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_equ_tribulation_3_4', 'cat_equ_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_equ_tribulation_3_5', 'cat_equ_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_equ_tribulation_4_1', 'cat_equ_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_equ_tribulation_4_2', 'cat_equ_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_equ_tribulation_4_3', 'cat_equ_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_equ_tribulation_4_4', 'cat_equ_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_equ_tribulation_4_5', 'cat_equ_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_equ_tribulation_5_1', 'cat_equ_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_equ_tribulation_5_2', 'cat_equ_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_equ_tribulation_5_3', 'cat_equ_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_equ_tribulation_5_4', 'cat_equ_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_equ_tribulation_5_5', 'cat_equ_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_equ_tribulation_6_1', 'cat_equ_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_equ_tribulation_6_2', 'cat_equ_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_equ_tribulation_6_3', 'cat_equ_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_equ_tribulation_6_4', 'cat_equ_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_equ_tribulation_6_5', 'cat_equ_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_equ_tribulation_7_1', 'cat_equ_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_equ_tribulation_7_2', 'cat_equ_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_equ_tribulation_7_3', 'cat_equ_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_equ_tribulation_7_4', 'cat_equ_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_equ_tribulation_7_5', 'cat_equ_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_equ_general_ritual_1', 'cat_equ_general_ritual', 'General Ritual Tool 1'),
('tool_equ_general_ritual_2', 'cat_equ_general_ritual', 'General Ritual Tool 2'),
('tool_equ_general_ritual_3', 'cat_equ_general_ritual', 'General Ritual Tool 3'),
('tool_equ_general_ritual_4', 'cat_equ_general_ritual', 'General Ritual Tool 4'),
('tool_equ_general_ritual_5', 'cat_equ_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_equ_exclusive_ritual_1', 'cat_equ_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_equ_exclusive_ritual_2', 'cat_equ_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_equ_exclusive_ritual_3', 'cat_equ_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_equ_exclusive_ritual_4', 'cat_equ_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_equ_exclusive_ritual_5', 'cat_equ_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_equ_herbal_medicine_1', 'cat_equ_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_equ_herbal_medicine_2', 'cat_equ_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_equ_herbal_medicine_3', 'cat_equ_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_equ_herbal_medicine_4', 'cat_equ_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_equ_herbal_medicine_5', 'cat_equ_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 27. FASHIONS
-- ========================================================

-- 1. Game Architecture (FASHIONS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_fashion_2', 'Upgrade Realm Fashions', 'UPGRADE_REALM', 'FASHIONS', 'Fashion Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_fas_tribulation_1', 'arch_fashion_2', 'Tribulation 1'),
('cat_fas_tribulation_2', 'arch_fashion_2', 'Tribulation 2'),
('cat_fas_tribulation_3', 'arch_fashion_2', 'Tribulation 3'),
('cat_fas_tribulation_4', 'arch_fashion_2', 'Tribulation 4'),
('cat_fas_tribulation_5', 'arch_fashion_2', 'Tribulation 5'),
('cat_fas_tribulation_6', 'arch_fashion_2', 'Tribulation 6'),
('cat_fas_tribulation_7', 'arch_fashion_2', 'Tribulation 7'),
('cat_fas_general_ritual', 'arch_fashion_2', 'General Ritual'),
('cat_fas_exclusive_ritual', 'arch_fashion_2', 'Exclusive Ritual'),
('cat_fas_herbal_medicine', 'arch_fashion_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_fas_tribulation_1_1', 'cat_fas_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_fas_tribulation_1_2', 'cat_fas_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_fas_tribulation_1_3', 'cat_fas_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_fas_tribulation_1_4', 'cat_fas_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_fas_tribulation_1_5', 'cat_fas_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_fas_tribulation_2_1', 'cat_fas_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_fas_tribulation_2_2', 'cat_fas_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_fas_tribulation_2_3', 'cat_fas_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_fas_tribulation_2_4', 'cat_fas_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_fas_tribulation_2_5', 'cat_fas_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_fas_tribulation_3_1', 'cat_fas_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_fas_tribulation_3_2', 'cat_fas_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_fas_tribulation_3_3', 'cat_fas_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_fas_tribulation_3_4', 'cat_fas_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_fas_tribulation_3_5', 'cat_fas_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_fas_tribulation_4_1', 'cat_fas_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_fas_tribulation_4_2', 'cat_fas_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_fas_tribulation_4_3', 'cat_fas_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_fas_tribulation_4_4', 'cat_fas_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_fas_tribulation_4_5', 'cat_fas_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_fas_tribulation_5_1', 'cat_fas_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_fas_tribulation_5_2', 'cat_fas_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_fas_tribulation_5_3', 'cat_fas_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_fas_tribulation_5_4', 'cat_fas_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_fas_tribulation_5_5', 'cat_fas_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_fas_tribulation_6_1', 'cat_fas_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_fas_tribulation_6_2', 'cat_fas_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_fas_tribulation_6_3', 'cat_fas_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_fas_tribulation_6_4', 'cat_fas_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_fas_tribulation_6_5', 'cat_fas_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_fas_tribulation_7_1', 'cat_fas_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_fas_tribulation_7_2', 'cat_fas_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_fas_tribulation_7_3', 'cat_fas_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_fas_tribulation_7_4', 'cat_fas_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_fas_tribulation_7_5', 'cat_fas_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_fas_general_ritual_1', 'cat_fas_general_ritual', 'General Ritual Tool 1'),
('tool_fas_general_ritual_2', 'cat_fas_general_ritual', 'General Ritual Tool 2'),
('tool_fas_general_ritual_3', 'cat_fas_general_ritual', 'General Ritual Tool 3'),
('tool_fas_general_ritual_4', 'cat_fas_general_ritual', 'General Ritual Tool 4'),
('tool_fas_general_ritual_5', 'cat_fas_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_fas_exclusive_ritual_1', 'cat_fas_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_fas_exclusive_ritual_2', 'cat_fas_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_fas_exclusive_ritual_3', 'cat_fas_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_fas_exclusive_ritual_4', 'cat_fas_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_fas_exclusive_ritual_5', 'cat_fas_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_fas_herbal_medicine_1', 'cat_fas_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_fas_herbal_medicine_2', 'cat_fas_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_fas_herbal_medicine_3', 'cat_fas_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_fas_herbal_medicine_4', 'cat_fas_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_fas_herbal_medicine_5', 'cat_fas_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 28. FOODS
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_food_2', 'Upgrade Realm Foods', 'UPGRADE_REALM', 'FOODS', 'Food and Drink Production Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_foo_tribulation_1', 'arch_food_2', 'Tribulation 1'),
('cat_foo_tribulation_2', 'arch_food_2', 'Tribulation 2'),
('cat_foo_tribulation_3', 'arch_food_2', 'Tribulation 3'),
('cat_foo_tribulation_4', 'arch_food_2', 'Tribulation 4'),
('cat_foo_tribulation_5', 'arch_food_2', 'Tribulation 5'),
('cat_foo_tribulation_6', 'arch_food_2', 'Tribulation 6'),
('cat_foo_tribulation_7', 'arch_food_2', 'Tribulation 7'),
('cat_foo_general_ritual', 'arch_food_2', 'General Ritual'),
('cat_foo_exclusive_ritual', 'arch_food_2', 'Exclusive Ritual'),
('cat_foo_herbal_medicine', 'arch_food_2', 'Herbal Medicine');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_foo_tribulation_1_1', 'cat_foo_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_foo_tribulation_1_2', 'cat_foo_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_foo_tribulation_1_3', 'cat_foo_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_foo_tribulation_1_4', 'cat_foo_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_foo_tribulation_1_5', 'cat_foo_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_foo_tribulation_2_1', 'cat_foo_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_foo_tribulation_2_2', 'cat_foo_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_foo_tribulation_2_3', 'cat_foo_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_foo_tribulation_2_4', 'cat_foo_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_foo_tribulation_2_5', 'cat_foo_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_foo_tribulation_3_1', 'cat_foo_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_foo_tribulation_3_2', 'cat_foo_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_foo_tribulation_3_3', 'cat_foo_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_foo_tribulation_3_4', 'cat_foo_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_foo_tribulation_3_5', 'cat_foo_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_foo_tribulation_4_1', 'cat_foo_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_foo_tribulation_4_2', 'cat_foo_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_foo_tribulation_4_3', 'cat_foo_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_foo_tribulation_4_4', 'cat_foo_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_foo_tribulation_4_5', 'cat_foo_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_foo_tribulation_5_1', 'cat_foo_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_foo_tribulation_5_2', 'cat_foo_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_foo_tribulation_5_3', 'cat_foo_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_foo_tribulation_5_4', 'cat_foo_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_foo_tribulation_5_5', 'cat_foo_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_foo_tribulation_6_1', 'cat_foo_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_foo_tribulation_6_2', 'cat_foo_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_foo_tribulation_6_3', 'cat_foo_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_foo_tribulation_6_4', 'cat_foo_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_foo_tribulation_6_5', 'cat_foo_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_foo_tribulation_7_1', 'cat_foo_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_foo_tribulation_7_2', 'cat_foo_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_foo_tribulation_7_3', 'cat_foo_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_foo_tribulation_7_4', 'cat_foo_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_foo_tribulation_7_5', 'cat_foo_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_foo_general_ritual_1', 'cat_foo_general_ritual', 'General Ritual Tool 1'),
('tool_foo_general_ritual_2', 'cat_foo_general_ritual', 'General Ritual Tool 2'),
('tool_foo_general_ritual_3', 'cat_foo_general_ritual', 'General Ritual Tool 3'),
('tool_foo_general_ritual_4', 'cat_foo_general_ritual', 'General Ritual Tool 4'),
('tool_foo_general_ritual_5', 'cat_foo_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_foo_exclusive_ritual_1', 'cat_foo_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_foo_exclusive_ritual_2', 'cat_foo_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_foo_exclusive_ritual_3', 'cat_foo_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_foo_exclusive_ritual_4', 'cat_foo_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_foo_exclusive_ritual_5', 'cat_foo_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_foo_herbal_medicine_1', 'cat_foo_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_foo_herbal_medicine_2', 'cat_foo_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_foo_herbal_medicine_3', 'cat_foo_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_foo_herbal_medicine_4', 'cat_foo_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_foo_herbal_medicine_5', 'cat_foo_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 29. FORGES
-- ========================================================

-- 1. Game Architecture (FORGES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_forge_2', 'Upgrade Realm Forges', 'UPGRADE_REALM', 'FORGES', 'Forge Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_for_tribulation_1', 'arch_forge_2', 'Tribulation 1'),
('cat_for_tribulation_2', 'arch_forge_2', 'Tribulation 2'),
('cat_for_tribulation_3', 'arch_forge_2', 'Tribulation 3'),
('cat_for_tribulation_4', 'arch_forge_2', 'Tribulation 4'),
('cat_for_tribulation_5', 'arch_forge_2', 'Tribulation 5'),
('cat_for_tribulation_6', 'arch_forge_2', 'Tribulation 6'),
('cat_for_tribulation_7', 'arch_forge_2', 'Tribulation 7'),
('cat_for_general_ritual', 'arch_forge_2', 'General Ritual'),
('cat_for_exclusive_ritual', 'arch_forge_2', 'Exclusive Ritual'),
('cat_for_herbal_medicine', 'arch_forge_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_for_tribulation_1_1', 'cat_for_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_for_tribulation_1_2', 'cat_for_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_for_tribulation_1_3', 'cat_for_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_for_tribulation_1_4', 'cat_for_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_for_tribulation_1_5', 'cat_for_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_for_tribulation_2_1', 'cat_for_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_for_tribulation_2_2', 'cat_for_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_for_tribulation_2_3', 'cat_for_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_for_tribulation_2_4', 'cat_for_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_for_tribulation_2_5', 'cat_for_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_for_tribulation_3_1', 'cat_for_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_for_tribulation_3_2', 'cat_for_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_for_tribulation_3_3', 'cat_for_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_for_tribulation_3_4', 'cat_for_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_for_tribulation_3_5', 'cat_for_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_for_tribulation_4_1', 'cat_for_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_for_tribulation_4_2', 'cat_for_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_for_tribulation_4_3', 'cat_for_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_for_tribulation_4_4', 'cat_for_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_for_tribulation_4_5', 'cat_for_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_for_tribulation_5_1', 'cat_for_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_for_tribulation_5_2', 'cat_for_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_for_tribulation_5_3', 'cat_for_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_for_tribulation_5_4', 'cat_for_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_for_tribulation_5_5', 'cat_for_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_for_tribulation_6_1', 'cat_for_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_for_tribulation_6_2', 'cat_for_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_for_tribulation_6_3', 'cat_for_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_for_tribulation_6_4', 'cat_for_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_for_tribulation_6_5', 'cat_for_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_for_tribulation_7_1', 'cat_for_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_for_tribulation_7_2', 'cat_for_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_for_tribulation_7_3', 'cat_for_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_for_tribulation_7_4', 'cat_for_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_for_tribulation_7_5', 'cat_for_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_for_general_ritual_1', 'cat_for_general_ritual', 'General Ritual Tool 1'),
('tool_for_general_ritual_2', 'cat_for_general_ritual', 'General Ritual Tool 2'),
('tool_for_general_ritual_3', 'cat_for_general_ritual', 'General Ritual Tool 3'),
('tool_for_general_ritual_4', 'cat_for_general_ritual', 'General Ritual Tool 4'),
('tool_for_general_ritual_5', 'cat_for_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_for_exclusive_ritual_1', 'cat_for_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_for_exclusive_ritual_2', 'cat_for_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_for_exclusive_ritual_3', 'cat_for_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_for_exclusive_ritual_4', 'cat_for_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_for_exclusive_ritual_5', 'cat_for_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_for_herbal_medicine_1', 'cat_for_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_for_herbal_medicine_2', 'cat_for_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_for_herbal_medicine_3', 'cat_for_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_for_herbal_medicine_4', 'cat_for_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_for_herbal_medicine_5', 'cat_for_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 30. FURNITURES
-- ========================================================

-- 1. Game Architecture (FURNITURES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_furniture_2', 'Upgrade Realm Furnitures', 'UPGRADE_REALM', 'FURNITURES', 'Furniture Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_fur_tribulation_1', 'arch_furniture_2', 'Tribulation 1'),
('cat_fur_tribulation_2', 'arch_furniture_2', 'Tribulation 2'),
('cat_fur_tribulation_3', 'arch_furniture_2', 'Tribulation 3'),
('cat_fur_tribulation_4', 'arch_furniture_2', 'Tribulation 4'),
('cat_fur_tribulation_5', 'arch_furniture_2', 'Tribulation 5'),
('cat_fur_tribulation_6', 'arch_furniture_2', 'Tribulation 6'),
('cat_fur_tribulation_7', 'arch_furniture_2', 'Tribulation 7'),
('cat_fur_general_ritual', 'arch_furniture_2', 'General Ritual'),
('cat_fur_exclusive_ritual', 'arch_furniture_2', 'Exclusive Ritual'),
('cat_fur_herbal_medicine', 'arch_furniture_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_fur_tribulation_1_1', 'cat_fur_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_fur_tribulation_1_2', 'cat_fur_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_fur_tribulation_1_3', 'cat_fur_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_fur_tribulation_1_4', 'cat_fur_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_fur_tribulation_1_5', 'cat_fur_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_fur_tribulation_2_1', 'cat_fur_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_fur_tribulation_2_2', 'cat_fur_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_fur_tribulation_2_3', 'cat_fur_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_fur_tribulation_2_4', 'cat_fur_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_fur_tribulation_2_5', 'cat_fur_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_fur_tribulation_3_1', 'cat_fur_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_fur_tribulation_3_2', 'cat_fur_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_fur_tribulation_3_3', 'cat_fur_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_fur_tribulation_3_4', 'cat_fur_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_fur_tribulation_3_5', 'cat_fur_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_fur_tribulation_4_1', 'cat_fur_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_fur_tribulation_4_2', 'cat_fur_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_fur_tribulation_4_3', 'cat_fur_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_fur_tribulation_4_4', 'cat_fur_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_fur_tribulation_4_5', 'cat_fur_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_fur_tribulation_5_1', 'cat_fur_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_fur_tribulation_5_2', 'cat_fur_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_fur_tribulation_5_3', 'cat_fur_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_fur_tribulation_5_4', 'cat_fur_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_fur_tribulation_5_5', 'cat_fur_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_fur_tribulation_6_1', 'cat_fur_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_fur_tribulation_6_2', 'cat_fur_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_fur_tribulation_6_3', 'cat_fur_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_fur_tribulation_6_4', 'cat_fur_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_fur_tribulation_6_5', 'cat_fur_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_fur_tribulation_7_1', 'cat_fur_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_fur_tribulation_7_2', 'cat_fur_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_fur_tribulation_7_3', 'cat_fur_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_fur_tribulation_7_4', 'cat_fur_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_fur_tribulation_7_5', 'cat_fur_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_fur_general_ritual_1', 'cat_fur_general_ritual', 'General Ritual Tool 1'),
('tool_fur_general_ritual_2', 'cat_fur_general_ritual', 'General Ritual Tool 2'),
('tool_fur_general_ritual_3', 'cat_fur_general_ritual', 'General Ritual Tool 3'),
('tool_fur_general_ritual_4', 'cat_fur_general_ritual', 'General Ritual Tool 4'),
('tool_fur_general_ritual_5', 'cat_fur_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_fur_exclusive_ritual_1', 'cat_fur_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_fur_exclusive_ritual_2', 'cat_fur_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_fur_exclusive_ritual_3', 'cat_fur_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_fur_exclusive_ritual_4', 'cat_fur_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_fur_exclusive_ritual_5', 'cat_fur_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_fur_herbal_medicine_1', 'cat_fur_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_fur_herbal_medicine_2', 'cat_fur_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_fur_herbal_medicine_3', 'cat_fur_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_fur_herbal_medicine_4', 'cat_fur_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_fur_herbal_medicine_5', 'cat_fur_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 31. MAGIC FORMATION CIRCLES
-- ========================================================

-- 1. Game Architecture (MAGIC_FORMATION_CIRCLE)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_magic_formation_circle_2', 'Upgrade Realm Magic Formation Circles', 'UPGRADE_REALM', 'MAGIC_FORMATION_CIRCLES', 'Magic Formation Circle Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (10 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_mfc_tribulation_1', 'arch_magic_formation_circle_2', 'Tribulation 1'),
('cat_mfc_tribulation_2', 'arch_magic_formation_circle_2', 'Tribulation 2'),
('cat_mfc_tribulation_3', 'arch_magic_formation_circle_2', 'Tribulation 3'),
('cat_mfc_tribulation_4', 'arch_magic_formation_circle_2', 'Tribulation 4'),
('cat_mfc_tribulation_5', 'arch_magic_formation_circle_2', 'Tribulation 5'),
('cat_mfc_tribulation_6', 'arch_magic_formation_circle_2', 'Tribulation 6'),
('cat_mfc_tribulation_7', 'arch_magic_formation_circle_2', 'Tribulation 7'),
('cat_mfc_general_ritual', 'arch_magic_formation_circle_2', 'General Ritual'),
('cat_mfc_exclusive_ritual', 'arch_magic_formation_circle_2', 'Exclusive Ritual'),
('cat_mfc_herbal_medicine', 'arch_magic_formation_circle_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_mfc_tribulation_1_1', 'cat_mfc_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_mfc_tribulation_1_2', 'cat_mfc_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_mfc_tribulation_1_3', 'cat_mfc_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_mfc_tribulation_1_4', 'cat_mfc_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_mfc_tribulation_1_5', 'cat_mfc_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_mfc_tribulation_2_1', 'cat_mfc_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_mfc_tribulation_2_2', 'cat_mfc_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_mfc_tribulation_2_3', 'cat_mfc_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_mfc_tribulation_2_4', 'cat_mfc_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_mfc_tribulation_2_5', 'cat_mfc_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_mfc_tribulation_3_1', 'cat_mfc_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_mfc_tribulation_3_2', 'cat_mfc_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_mfc_tribulation_3_3', 'cat_mfc_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_mfc_tribulation_3_4', 'cat_mfc_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_mfc_tribulation_3_5', 'cat_mfc_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_mfc_tribulation_4_1', 'cat_mfc_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_mfc_tribulation_4_2', 'cat_mfc_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_mfc_tribulation_4_3', 'cat_mfc_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_mfc_tribulation_4_4', 'cat_mfc_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_mfc_tribulation_4_5', 'cat_mfc_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_mfc_tribulation_5_1', 'cat_mfc_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_mfc_tribulation_5_2', 'cat_mfc_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_mfc_tribulation_5_3', 'cat_mfc_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_mfc_tribulation_5_4', 'cat_mfc_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_mfc_tribulation_5_5', 'cat_mfc_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_mfc_tribulation_6_1', 'cat_mfc_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_mfc_tribulation_6_2', 'cat_mfc_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_mfc_tribulation_6_3', 'cat_mfc_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_mfc_tribulation_6_4', 'cat_mfc_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_mfc_tribulation_6_5', 'cat_mfc_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_mfc_tribulation_7_1', 'cat_mfc_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_mfc_tribulation_7_2', 'cat_mfc_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_mfc_tribulation_7_3', 'cat_mfc_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_mfc_tribulation_7_4', 'cat_mfc_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_mfc_tribulation_7_5', 'cat_mfc_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_mfc_general_ritual_1', 'cat_mfc_general_ritual', 'General Ritual Tool 1'),
('tool_mfc_general_ritual_2', 'cat_mfc_general_ritual', 'General Ritual Tool 2'),
('tool_mfc_general_ritual_3', 'cat_mfc_general_ritual', 'General Ritual Tool 3'),
('tool_mfc_general_ritual_4', 'cat_mfc_general_ritual', 'General Ritual Tool 4'),
('tool_mfc_general_ritual_5', 'cat_mfc_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_mfc_exclusive_ritual_1', 'cat_mfc_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_mfc_exclusive_ritual_2', 'cat_mfc_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_mfc_exclusive_ritual_3', 'cat_mfc_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_mfc_exclusive_ritual_4', 'cat_mfc_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_mfc_exclusive_ritual_5', 'cat_mfc_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_mfc_herbal_medicine_1', 'cat_mfc_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_mfc_herbal_medicine_2', 'cat_mfc_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_mfc_herbal_medicine_3', 'cat_mfc_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_mfc_herbal_medicine_4', 'cat_mfc_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_mfc_herbal_medicine_5', 'cat_mfc_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 32. MECHA BEASTS
-- ========================================================

-- 1. Game Architecture (MECHA BEASTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_mecha_beast_2', 'Upgrade Realm Mecha Beasts', 'UPGRADE_REALM', 'MECHA_BEASTS', 'Mecha Beast Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_meb_tribulation_1', 'arch_mecha_beast_2', 'Tribulation 1'),
('cat_meb_tribulation_2', 'arch_mecha_beast_2', 'Tribulation 2'),
('cat_meb_tribulation_3', 'arch_mecha_beast_2', 'Tribulation 3'),
('cat_meb_tribulation_4', 'arch_mecha_beast_2', 'Tribulation 4'),
('cat_meb_tribulation_5', 'arch_mecha_beast_2', 'Tribulation 5'),
('cat_meb_tribulation_6', 'arch_mecha_beast_2', 'Tribulation 6'),
('cat_meb_tribulation_7', 'arch_mecha_beast_2', 'Tribulation 7'),
('cat_meb_general_ritual', 'arch_mecha_beast_2', 'General Ritual'),
('cat_meb_exclusive_ritual', 'arch_mecha_beast_2', 'Exclusive Ritual'),
('cat_meb_herbal_medicine', 'arch_mecha_beast_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_meb_tribulation_1_1', 'cat_meb_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_meb_tribulation_1_2', 'cat_meb_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_meb_tribulation_1_3', 'cat_meb_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_meb_tribulation_1_4', 'cat_meb_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_meb_tribulation_1_5', 'cat_meb_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_meb_tribulation_2_1', 'cat_meb_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_meb_tribulation_2_2', 'cat_meb_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_meb_tribulation_2_3', 'cat_meb_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_meb_tribulation_2_4', 'cat_meb_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_meb_tribulation_2_5', 'cat_meb_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_meb_tribulation_3_1', 'cat_meb_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_meb_tribulation_3_2', 'cat_meb_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_meb_tribulation_3_3', 'cat_meb_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_meb_tribulation_3_4', 'cat_meb_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_meb_tribulation_3_5', 'cat_meb_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_meb_tribulation_4_1', 'cat_meb_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_meb_tribulation_4_2', 'cat_meb_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_meb_tribulation_4_3', 'cat_meb_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_meb_tribulation_4_4', 'cat_meb_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_meb_tribulation_4_5', 'cat_meb_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_meb_tribulation_5_1', 'cat_meb_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_meb_tribulation_5_2', 'cat_meb_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_meb_tribulation_5_3', 'cat_meb_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_meb_tribulation_5_4', 'cat_meb_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_meb_tribulation_5_5', 'cat_meb_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_meb_tribulation_6_1', 'cat_meb_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_meb_tribulation_6_2', 'cat_meb_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_meb_tribulation_6_3', 'cat_meb_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_meb_tribulation_6_4', 'cat_meb_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_meb_tribulation_6_5', 'cat_meb_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_meb_tribulation_7_1', 'cat_meb_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_meb_tribulation_7_2', 'cat_meb_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_meb_tribulation_7_3', 'cat_meb_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_meb_tribulation_7_4', 'cat_meb_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_meb_tribulation_7_5', 'cat_meb_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_meb_general_ritual_1', 'cat_meb_general_ritual', 'General Ritual Tool 1'),
('tool_meb_general_ritual_2', 'cat_meb_general_ritual', 'General Ritual Tool 2'),
('tool_meb_general_ritual_3', 'cat_meb_general_ritual', 'General Ritual Tool 3'),
('tool_meb_general_ritual_4', 'cat_meb_general_ritual', 'General Ritual Tool 4'),
('tool_meb_general_ritual_5', 'cat_meb_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_meb_exclusive_ritual_1', 'cat_meb_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_meb_exclusive_ritual_2', 'cat_meb_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_meb_exclusive_ritual_3', 'cat_meb_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_meb_exclusive_ritual_4', 'cat_meb_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_meb_exclusive_ritual_5', 'cat_meb_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_meb_herbal_medicine_1', 'cat_meb_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_meb_herbal_medicine_2', 'cat_meb_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_meb_herbal_medicine_3', 'cat_meb_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_meb_herbal_medicine_4', 'cat_meb_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_meb_herbal_medicine_5', 'cat_meb_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 33. MEDALS
-- ========================================================

-- 1. Game Architecture (MEDALS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_medal_2', 'Upgrade Realm Medals', 'UPGRADE_REALM', 'MEDALS', 'Medal Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_med_tribulation_1', 'arch_medal_2', 'Tribulation 1'),
('cat_med_tribulation_2', 'arch_medal_2', 'Tribulation 2'),
('cat_med_tribulation_3', 'arch_medal_2', 'Tribulation 3'),
('cat_med_tribulation_4', 'arch_medal_2', 'Tribulation 4'),
('cat_med_tribulation_5', 'arch_medal_2', 'Tribulation 5'),
('cat_med_tribulation_6', 'arch_medal_2', 'Tribulation 6'),
('cat_med_tribulation_7', 'arch_medal_2', 'Tribulation 7'),
('cat_med_general_ritual', 'arch_medal_2', 'General Ritual'),
('cat_med_exclusive_ritual', 'arch_medal_2', 'Exclusive Ritual'),
('cat_med_herbal_medicine', 'arch_medal_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_med_tribulation_1_1', 'cat_med_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_med_tribulation_1_2', 'cat_med_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_med_tribulation_1_3', 'cat_med_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_med_tribulation_1_4', 'cat_med_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_med_tribulation_1_5', 'cat_med_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_med_tribulation_2_1', 'cat_med_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_med_tribulation_2_2', 'cat_med_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_med_tribulation_2_3', 'cat_med_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_med_tribulation_2_4', 'cat_med_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_med_tribulation_2_5', 'cat_med_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_med_tribulation_3_1', 'cat_med_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_med_tribulation_3_2', 'cat_med_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_med_tribulation_3_3', 'cat_med_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_med_tribulation_3_4', 'cat_med_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_med_tribulation_3_5', 'cat_med_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_med_tribulation_4_1', 'cat_med_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_med_tribulation_4_2', 'cat_med_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_med_tribulation_4_3', 'cat_med_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_med_tribulation_4_4', 'cat_med_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_med_tribulation_4_5', 'cat_med_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_med_tribulation_5_1', 'cat_med_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_med_tribulation_5_2', 'cat_med_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_med_tribulation_5_3', 'cat_med_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_med_tribulation_5_4', 'cat_med_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_med_tribulation_5_5', 'cat_med_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_med_tribulation_6_1', 'cat_med_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_med_tribulation_6_2', 'cat_med_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_med_tribulation_6_3', 'cat_med_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_med_tribulation_6_4', 'cat_med_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_med_tribulation_6_5', 'cat_med_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_med_tribulation_7_1', 'cat_med_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_med_tribulation_7_2', 'cat_med_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_med_tribulation_7_3', 'cat_med_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_med_tribulation_7_4', 'cat_med_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_med_tribulation_7_5', 'cat_med_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_med_general_ritual_1', 'cat_med_general_ritual', 'General Ritual Tool 1'),
('tool_med_general_ritual_2', 'cat_med_general_ritual', 'General Ritual Tool 2'),
('tool_med_general_ritual_3', 'cat_med_general_ritual', 'General Ritual Tool 3'),
('tool_med_general_ritual_4', 'cat_med_general_ritual', 'General Ritual Tool 4'),
('tool_med_general_ritual_5', 'cat_med_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_med_exclusive_ritual_1', 'cat_med_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_med_exclusive_ritual_2', 'cat_med_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_med_exclusive_ritual_3', 'cat_med_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_med_exclusive_ritual_4', 'cat_med_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_med_exclusive_ritual_5', 'cat_med_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_med_herbal_medicine_1', 'cat_med_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_med_herbal_medicine_2', 'cat_med_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_med_herbal_medicine_3', 'cat_med_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_med_herbal_medicine_4', 'cat_med_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_med_herbal_medicine_5', 'cat_med_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 34. OUTFITS
-- ========================================================

-- 1. Game Architecture (OUTFITS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_outfit_2', 'Upgrade Realm Outfits', 'UPGRADE_REALM', 'OUTFITS', 'Outfit Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_out_tribulation_1', 'arch_outfit_2', 'Tribulation 1'),
('cat_out_tribulation_2', 'arch_outfit_2', 'Tribulation 2'),
('cat_out_tribulation_3', 'arch_outfit_2', 'Tribulation 3'),
('cat_out_tribulation_4', 'arch_outfit_2', 'Tribulation 4'),
('cat_out_tribulation_5', 'arch_outfit_2', 'Tribulation 5'),
('cat_out_tribulation_6', 'arch_outfit_2', 'Tribulation 6'),
('cat_out_tribulation_7', 'arch_outfit_2', 'Tribulation 7'),
('cat_out_general_ritual', 'arch_outfit_2', 'General Ritual'),
('cat_out_exclusive_ritual', 'arch_outfit_2', 'Exclusive Ritual'),
('cat_out_herbal_medicine', 'arch_outfit_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_out_tribulation_1_1', 'cat_out_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_out_tribulation_1_2', 'cat_out_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_out_tribulation_1_3', 'cat_out_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_out_tribulation_1_4', 'cat_out_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_out_tribulation_1_5', 'cat_out_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_out_tribulation_2_1', 'cat_out_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_out_tribulation_2_2', 'cat_out_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_out_tribulation_2_3', 'cat_out_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_out_tribulation_2_4', 'cat_out_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_out_tribulation_2_5', 'cat_out_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_out_tribulation_3_1', 'cat_out_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_out_tribulation_3_2', 'cat_out_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_out_tribulation_3_3', 'cat_out_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_out_tribulation_3_4', 'cat_out_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_out_tribulation_3_5', 'cat_out_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_out_tribulation_4_1', 'cat_out_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_out_tribulation_4_2', 'cat_out_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_out_tribulation_4_3', 'cat_out_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_out_tribulation_4_4', 'cat_out_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_out_tribulation_4_5', 'cat_out_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_out_tribulation_5_1', 'cat_out_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_out_tribulation_5_2', 'cat_out_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_out_tribulation_5_3', 'cat_out_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_out_tribulation_5_4', 'cat_out_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_out_tribulation_5_5', 'cat_out_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_out_tribulation_6_1', 'cat_out_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_out_tribulation_6_2', 'cat_out_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_out_tribulation_6_3', 'cat_out_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_out_tribulation_6_4', 'cat_out_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_out_tribulation_6_5', 'cat_out_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_out_tribulation_7_1', 'cat_out_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_out_tribulation_7_2', 'cat_out_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_out_tribulation_7_3', 'cat_out_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_out_tribulation_7_4', 'cat_out_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_out_tribulation_7_5', 'cat_out_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_out_general_ritual_1', 'cat_out_general_ritual', 'General Ritual Tool 1'),
('tool_out_general_ritual_2', 'cat_out_general_ritual', 'General Ritual Tool 2'),
('tool_out_general_ritual_3', 'cat_out_general_ritual', 'General Ritual Tool 3'),
('tool_out_general_ritual_4', 'cat_out_general_ritual', 'General Ritual Tool 4'),
('tool_out_general_ritual_5', 'cat_out_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_out_exclusive_ritual_1', 'cat_out_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_out_exclusive_ritual_2', 'cat_out_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_out_exclusive_ritual_3', 'cat_out_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_out_exclusive_ritual_4', 'cat_out_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_out_exclusive_ritual_5', 'cat_out_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_out_herbal_medicine_1', 'cat_out_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_out_herbal_medicine_2', 'cat_out_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_out_herbal_medicine_3', 'cat_out_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_out_herbal_medicine_4', 'cat_out_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_out_herbal_medicine_5', 'cat_out_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 35. PETS
-- ========================================================

-- 1. Game Architecture (PETS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_pet_2', 'Upgrade Realm Pets', 'UPGRADE_REALM', 'PETS', 'Pet Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_pet_tribulation_1', 'arch_pet_2', 'Tribulation 1'),
('cat_pet_tribulation_2', 'arch_pet_2', 'Tribulation 2'),
('cat_pet_tribulation_3', 'arch_pet_2', 'Tribulation 3'),
('cat_pet_tribulation_4', 'arch_pet_2', 'Tribulation 4'),
('cat_pet_tribulation_5', 'arch_pet_2', 'Tribulation 5'),
('cat_pet_tribulation_6', 'arch_pet_2', 'Tribulation 6'),
('cat_pet_tribulation_7', 'arch_pet_2', 'Tribulation 7'),
('cat_pet_general_ritual', 'arch_pet_2', 'General Ritual'),
('cat_pet_exclusive_ritual', 'arch_pet_2', 'Exclusive Ritual'),
('cat_pet_herbal_medicine', 'arch_pet_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_pet_tribulation_1_1', 'cat_pet_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_pet_tribulation_1_2', 'cat_pet_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_pet_tribulation_1_3', 'cat_pet_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_pet_tribulation_1_4', 'cat_pet_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_pet_tribulation_1_5', 'cat_pet_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_pet_tribulation_2_1', 'cat_pet_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_pet_tribulation_2_2', 'cat_pet_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_pet_tribulation_2_3', 'cat_pet_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_pet_tribulation_2_4', 'cat_pet_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_pet_tribulation_2_5', 'cat_pet_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_pet_tribulation_3_1', 'cat_pet_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_pet_tribulation_3_2', 'cat_pet_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_pet_tribulation_3_3', 'cat_pet_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_pet_tribulation_3_4', 'cat_pet_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_pet_tribulation_3_5', 'cat_pet_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_pet_tribulation_4_1', 'cat_pet_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_pet_tribulation_4_2', 'cat_pet_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_pet_tribulation_4_3', 'cat_pet_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_pet_tribulation_4_4', 'cat_pet_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_pet_tribulation_4_5', 'cat_pet_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_pet_tribulation_5_1', 'cat_pet_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_pet_tribulation_5_2', 'cat_pet_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_pet_tribulation_5_3', 'cat_pet_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_pet_tribulation_5_4', 'cat_pet_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_pet_tribulation_5_5', 'cat_pet_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_pet_tribulation_6_1', 'cat_pet_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_pet_tribulation_6_2', 'cat_pet_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_pet_tribulation_6_3', 'cat_pet_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_pet_tribulation_6_4', 'cat_pet_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_pet_tribulation_6_5', 'cat_pet_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_pet_tribulation_7_1', 'cat_pet_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_pet_tribulation_7_2', 'cat_pet_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_pet_tribulation_7_3', 'cat_pet_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_pet_tribulation_7_4', 'cat_pet_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_pet_tribulation_7_5', 'cat_pet_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_pet_general_ritual_1', 'cat_pet_general_ritual', 'General Ritual Tool 1'),
('tool_pet_general_ritual_2', 'cat_pet_general_ritual', 'General Ritual Tool 2'),
('tool_pet_general_ritual_3', 'cat_pet_general_ritual', 'General Ritual Tool 3'),
('tool_pet_general_ritual_4', 'cat_pet_general_ritual', 'General Ritual Tool 4'),
('tool_pet_general_ritual_5', 'cat_pet_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_pet_exclusive_ritual_1', 'cat_pet_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_pet_exclusive_ritual_2', 'cat_pet_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_pet_exclusive_ritual_3', 'cat_pet_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_pet_exclusive_ritual_4', 'cat_pet_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_pet_exclusive_ritual_5', 'cat_pet_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_pet_herbal_medicine_1', 'cat_pet_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_pet_herbal_medicine_2', 'cat_pet_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_pet_herbal_medicine_3', 'cat_pet_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_pet_herbal_medicine_4', 'cat_pet_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_pet_herbal_medicine_5', 'cat_pet_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 36. PLANTS
-- ========================================================

INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_plant_2', 'Upgrade Realm Plants', 'UPGRADE_REALM', 'PLANTS', 'Plant Production Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_pla_tribulation_1', 'arch_plant_2', 'Tribulation 1'),
('cat_pla_tribulation_2', 'arch_plant_2', 'Tribulation 2'),
('cat_pla_tribulation_3', 'arch_plant_2', 'Tribulation 3'),
('cat_pla_tribulation_4', 'arch_plant_2', 'Tribulation 4'),
('cat_pla_tribulation_5', 'arch_plant_2', 'Tribulation 5'),
('cat_pla_tribulation_6', 'arch_plant_2', 'Tribulation 6'),
('cat_pla_tribulation_7', 'arch_plant_2', 'Tribulation 7'),
('cat_pla_general_ritual', 'arch_plant_2', 'General Ritual'),
('cat_pla_exclusive_ritual', 'arch_plant_2', 'Exclusive Ritual'),
('cat_pla_herbal_medicine', 'arch_plant_2', 'Herbal Medicine');

INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_pla_tribulation_1_1', 'cat_pla_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_pla_tribulation_1_2', 'cat_pla_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_pla_tribulation_1_3', 'cat_pla_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_pla_tribulation_1_4', 'cat_pla_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_pla_tribulation_1_5', 'cat_pla_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_pla_tribulation_2_1', 'cat_pla_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_pla_tribulation_2_2', 'cat_pla_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_pla_tribulation_2_3', 'cat_pla_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_pla_tribulation_2_4', 'cat_pla_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_pla_tribulation_2_5', 'cat_pla_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_pla_tribulation_3_1', 'cat_pla_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_pla_tribulation_3_2', 'cat_pla_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_pla_tribulation_3_3', 'cat_pla_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_pla_tribulation_3_4', 'cat_pla_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_pla_tribulation_3_5', 'cat_pla_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_pla_tribulation_4_1', 'cat_pla_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_pla_tribulation_4_2', 'cat_pla_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_pla_tribulation_4_3', 'cat_pla_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_pla_tribulation_4_4', 'cat_pla_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_pla_tribulation_4_5', 'cat_pla_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_pla_tribulation_5_1', 'cat_pla_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_pla_tribulation_5_2', 'cat_pla_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_pla_tribulation_5_3', 'cat_pla_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_pla_tribulation_5_4', 'cat_pla_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_pla_tribulation_5_5', 'cat_pla_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_pla_tribulation_6_1', 'cat_pla_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_pla_tribulation_6_2', 'cat_pla_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_pla_tribulation_6_3', 'cat_pla_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_pla_tribulation_6_4', 'cat_pla_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_pla_tribulation_6_5', 'cat_pla_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_pla_tribulation_7_1', 'cat_pla_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_pla_tribulation_7_2', 'cat_pla_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_pla_tribulation_7_3', 'cat_pla_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_pla_tribulation_7_4', 'cat_pla_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_pla_tribulation_7_5', 'cat_pla_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_pla_general_ritual_1', 'cat_pla_general_ritual', 'General Ritual Tool 1'),
('tool_pla_general_ritual_2', 'cat_pla_general_ritual', 'General Ritual Tool 2'),
('tool_pla_general_ritual_3', 'cat_pla_general_ritual', 'General Ritual Tool 3'),
('tool_pla_general_ritual_4', 'cat_pla_general_ritual', 'General Ritual Tool 4'),
('tool_pla_general_ritual_5', 'cat_pla_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_pla_exclusive_ritual_1', 'cat_pla_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_pla_exclusive_ritual_2', 'cat_pla_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_pla_exclusive_ritual_3', 'cat_pla_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_pla_exclusive_ritual_4', 'cat_pla_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_pla_exclusive_ritual_5', 'cat_pla_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_pla_herbal_medicine_1', 'cat_pla_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_pla_herbal_medicine_2', 'cat_pla_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_pla_herbal_medicine_3', 'cat_pla_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_pla_herbal_medicine_4', 'cat_pla_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_pla_herbal_medicine_5', 'cat_pla_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 37. PUPPETS
-- ========================================================

-- 1. Game Architecture (PUPPETS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_puppet_2', 'Upgrade Realm Puppets', 'UPGRADE_REALM', 'PUPPETS', 'Puppet Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_pup_tribulation_1', 'arch_puppet_2', 'Tribulation 1'),
('cat_pup_tribulation_2', 'arch_puppet_2', 'Tribulation 2'),
('cat_pup_tribulation_3', 'arch_puppet_2', 'Tribulation 3'),
('cat_pup_tribulation_4', 'arch_puppet_2', 'Tribulation 4'),
('cat_pup_tribulation_5', 'arch_puppet_2', 'Tribulation 5'),
('cat_pup_tribulation_6', 'arch_puppet_2', 'Tribulation 6'),
('cat_pup_tribulation_7', 'arch_puppet_2', 'Tribulation 7'),
('cat_pup_general_ritual', 'arch_puppet_2', 'General Ritual'),
('cat_pup_exclusive_ritual', 'arch_puppet_2', 'Exclusive Ritual'),
('cat_pup_herbal_medicine', 'arch_puppet_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_pup_tribulation_1_1', 'cat_pup_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_pup_tribulation_1_2', 'cat_pup_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_pup_tribulation_1_3', 'cat_pup_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_pup_tribulation_1_4', 'cat_pup_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_pup_tribulation_1_5', 'cat_pup_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_pup_tribulation_2_1', 'cat_pup_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_pup_tribulation_2_2', 'cat_pup_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_pup_tribulation_2_3', 'cat_pup_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_pup_tribulation_2_4', 'cat_pup_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_pup_tribulation_2_5', 'cat_pup_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_pup_tribulation_3_1', 'cat_pup_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_pup_tribulation_3_2', 'cat_pup_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_pup_tribulation_3_3', 'cat_pup_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_pup_tribulation_3_4', 'cat_pup_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_pup_tribulation_3_5', 'cat_pup_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_pup_tribulation_4_1', 'cat_pup_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_pup_tribulation_4_2', 'cat_pup_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_pup_tribulation_4_3', 'cat_pup_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_pup_tribulation_4_4', 'cat_pup_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_pup_tribulation_4_5', 'cat_pup_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_pup_tribulation_5_1', 'cat_pup_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_pup_tribulation_5_2', 'cat_pup_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_pup_tribulation_5_3', 'cat_pup_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_pup_tribulation_5_4', 'cat_pup_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_pup_tribulation_5_5', 'cat_pup_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_pup_tribulation_6_1', 'cat_pup_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_pup_tribulation_6_2', 'cat_pup_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_pup_tribulation_6_3', 'cat_pup_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_pup_tribulation_6_4', 'cat_pup_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_pup_tribulation_6_5', 'cat_pup_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_pup_tribulation_7_1', 'cat_pup_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_pup_tribulation_7_2', 'cat_pup_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_pup_tribulation_7_3', 'cat_pup_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_pup_tribulation_7_4', 'cat_pup_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_pup_tribulation_7_5', 'cat_pup_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_pup_general_ritual_1', 'cat_pup_general_ritual', 'General Ritual Tool 1'),
('tool_pup_general_ritual_2', 'cat_pup_general_ritual', 'General Ritual Tool 2'),
('tool_pup_general_ritual_3', 'cat_pup_general_ritual', 'General Ritual Tool 3'),
('tool_pup_general_ritual_4', 'cat_pup_general_ritual', 'General Ritual Tool 4'),
('tool_pup_general_ritual_5', 'cat_pup_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_pup_exclusive_ritual_1', 'cat_pup_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_pup_exclusive_ritual_2', 'cat_pup_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_pup_exclusive_ritual_3', 'cat_pup_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_pup_exclusive_ritual_4', 'cat_pup_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_pup_exclusive_ritual_5', 'cat_pup_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_pup_herbal_medicine_1', 'cat_pup_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_pup_herbal_medicine_2', 'cat_pup_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_pup_herbal_medicine_3', 'cat_pup_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_pup_herbal_medicine_4', 'cat_pup_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_pup_herbal_medicine_5', 'cat_pup_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 38. RELICS
-- ========================================================

-- 1. Game Architecture (RELICS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_relic_2', 'Upgrade Realm Relics', 'UPGRADE_REALM', 'RELICS', 'Relic Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_rel_tribulation_1', 'arch_relic_2', 'Tribulation 1'),
('cat_rel_tribulation_2', 'arch_relic_2', 'Tribulation 2'),
('cat_rel_tribulation_3', 'arch_relic_2', 'Tribulation 3'),
('cat_rel_tribulation_4', 'arch_relic_2', 'Tribulation 4'),
('cat_rel_tribulation_5', 'arch_relic_2', 'Tribulation 5'),
('cat_rel_tribulation_6', 'arch_relic_2', 'Tribulation 6'),
('cat_rel_tribulation_7', 'arch_relic_2', 'Tribulation 7'),
('cat_rel_general_ritual', 'arch_relic_2', 'General Ritual'),
('cat_rel_exclusive_ritual', 'arch_relic_2', 'Exclusive Ritual'),
('cat_rel_herbal_medicine', 'arch_relic_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_rel_tribulation_1_1', 'cat_rel_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_rel_tribulation_1_2', 'cat_rel_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_rel_tribulation_1_3', 'cat_rel_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_rel_tribulation_1_4', 'cat_rel_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_rel_tribulation_1_5', 'cat_rel_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_rel_tribulation_2_1', 'cat_rel_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_rel_tribulation_2_2', 'cat_rel_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_rel_tribulation_2_3', 'cat_rel_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_rel_tribulation_2_4', 'cat_rel_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_rel_tribulation_2_5', 'cat_rel_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_rel_tribulation_3_1', 'cat_rel_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_rel_tribulation_3_2', 'cat_rel_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_rel_tribulation_3_3', 'cat_rel_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_rel_tribulation_3_4', 'cat_rel_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_rel_tribulation_3_5', 'cat_rel_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_rel_tribulation_4_1', 'cat_rel_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_rel_tribulation_4_2', 'cat_rel_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_rel_tribulation_4_3', 'cat_rel_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_rel_tribulation_4_4', 'cat_rel_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_rel_tribulation_4_5', 'cat_rel_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_rel_tribulation_5_1', 'cat_rel_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_rel_tribulation_5_2', 'cat_rel_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_rel_tribulation_5_3', 'cat_rel_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_rel_tribulation_5_4', 'cat_rel_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_rel_tribulation_5_5', 'cat_rel_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_rel_tribulation_6_1', 'cat_rel_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_rel_tribulation_6_2', 'cat_rel_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_rel_tribulation_6_3', 'cat_rel_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_rel_tribulation_6_4', 'cat_rel_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_rel_tribulation_6_5', 'cat_rel_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_rel_tribulation_7_1', 'cat_rel_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_rel_tribulation_7_2', 'cat_rel_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_rel_tribulation_7_3', 'cat_rel_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_rel_tribulation_7_4', 'cat_rel_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_rel_tribulation_7_5', 'cat_rel_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_rel_general_ritual_1', 'cat_rel_general_ritual', 'General Ritual Tool 1'),
('tool_rel_general_ritual_2', 'cat_rel_general_ritual', 'General Ritual Tool 2'),
('tool_rel_general_ritual_3', 'cat_rel_general_ritual', 'General Ritual Tool 3'),
('tool_rel_general_ritual_4', 'cat_rel_general_ritual', 'General Ritual Tool 4'),
('tool_rel_general_ritual_5', 'cat_rel_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_rel_exclusive_ritual_1', 'cat_rel_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_rel_exclusive_ritual_2', 'cat_rel_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_rel_exclusive_ritual_3', 'cat_rel_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_rel_exclusive_ritual_4', 'cat_rel_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_rel_exclusive_ritual_5', 'cat_rel_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_rel_herbal_medicine_1', 'cat_rel_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_rel_herbal_medicine_2', 'cat_rel_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_rel_herbal_medicine_3', 'cat_rel_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_rel_herbal_medicine_4', 'cat_rel_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_rel_herbal_medicine_5', 'cat_rel_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 39. ROBOTS
-- ========================================================

-- 1. Game Architecture (ROBOTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_robot_2', 'Upgrade Realm Robots', 'UPGRADE_REALM', 'ROBOTS', 'Robot Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_rob_tribulation_1', 'arch_robot_2', 'Tribulation 1'),
('cat_rob_tribulation_2', 'arch_robot_2', 'Tribulation 2'),
('cat_rob_tribulation_3', 'arch_robot_2', 'Tribulation 3'),
('cat_rob_tribulation_4', 'arch_robot_2', 'Tribulation 4'),
('cat_rob_tribulation_5', 'arch_robot_2', 'Tribulation 5'),
('cat_rob_tribulation_6', 'arch_robot_2', 'Tribulation 6'),
('cat_rob_tribulation_7', 'arch_robot_2', 'Tribulation 7'),
('cat_rob_general_ritual', 'arch_robot_2', 'General Ritual'),
('cat_rob_exclusive_ritual', 'arch_robot_2', 'Exclusive Ritual'),
('cat_rob_herbal_medicine', 'arch_robot_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_rob_tribulation_1_1', 'cat_rob_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_rob_tribulation_1_2', 'cat_rob_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_rob_tribulation_1_3', 'cat_rob_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_rob_tribulation_1_4', 'cat_rob_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_rob_tribulation_1_5', 'cat_rob_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_rob_tribulation_2_1', 'cat_rob_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_rob_tribulation_2_2', 'cat_rob_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_rob_tribulation_2_3', 'cat_rob_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_rob_tribulation_2_4', 'cat_rob_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_rob_tribulation_2_5', 'cat_rob_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_rob_tribulation_3_1', 'cat_rob_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_rob_tribulation_3_2', 'cat_rob_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_rob_tribulation_3_3', 'cat_rob_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_rob_tribulation_3_4', 'cat_rob_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_rob_tribulation_3_5', 'cat_rob_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_rob_tribulation_4_1', 'cat_rob_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_rob_tribulation_4_2', 'cat_rob_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_rob_tribulation_4_3', 'cat_rob_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_rob_tribulation_4_4', 'cat_rob_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_rob_tribulation_4_5', 'cat_rob_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_rob_tribulation_5_1', 'cat_rob_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_rob_tribulation_5_2', 'cat_rob_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_rob_tribulation_5_3', 'cat_rob_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_rob_tribulation_5_4', 'cat_rob_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_rob_tribulation_5_5', 'cat_rob_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_rob_tribulation_6_1', 'cat_rob_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_rob_tribulation_6_2', 'cat_rob_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_rob_tribulation_6_3', 'cat_rob_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_rob_tribulation_6_4', 'cat_rob_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_rob_tribulation_6_5', 'cat_rob_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_rob_tribulation_7_1', 'cat_rob_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_rob_tribulation_7_2', 'cat_rob_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_rob_tribulation_7_3', 'cat_rob_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_rob_tribulation_7_4', 'cat_rob_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_rob_tribulation_7_5', 'cat_rob_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_rob_general_ritual_1', 'cat_rob_general_ritual', 'General Ritual Tool 1'),
('tool_rob_general_ritual_2', 'cat_rob_general_ritual', 'General Ritual Tool 2'),
('tool_rob_general_ritual_3', 'cat_rob_general_ritual', 'General Ritual Tool 3'),
('tool_rob_general_ritual_4', 'cat_rob_general_ritual', 'General Ritual Tool 4'),
('tool_rob_general_ritual_5', 'cat_rob_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_rob_exclusive_ritual_1', 'cat_rob_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_rob_exclusive_ritual_2', 'cat_rob_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_rob_exclusive_ritual_3', 'cat_rob_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_rob_exclusive_ritual_4', 'cat_rob_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_rob_exclusive_ritual_5', 'cat_rob_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_rob_herbal_medicine_1', 'cat_rob_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_rob_herbal_medicine_2', 'cat_rob_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_rob_herbal_medicine_3', 'cat_rob_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_rob_herbal_medicine_4', 'cat_rob_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_rob_herbal_medicine_5', 'cat_rob_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 40. RUNES
-- ========================================================

-- 1. Game Architecture (RUNES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_rune_2', 'Upgrade Realm Runes', 'UPGRADE_REALM', 'RUNES', 'Rune Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_run_tribulation_1', 'arch_rune_2', 'Tribulation 1'),
('cat_run_tribulation_2', 'arch_rune_2', 'Tribulation 2'),
('cat_run_tribulation_3', 'arch_rune_2', 'Tribulation 3'),
('cat_run_tribulation_4', 'arch_rune_2', 'Tribulation 4'),
('cat_run_tribulation_5', 'arch_rune_2', 'Tribulation 5'),
('cat_run_tribulation_6', 'arch_rune_2', 'Tribulation 6'),
('cat_run_tribulation_7', 'arch_rune_2', 'Tribulation 7'),
('cat_run_general_ritual', 'arch_rune_2', 'General Ritual'),
('cat_run_exclusive_ritual', 'arch_rune_2', 'Exclusive Ritual'),
('cat_run_herbal_medicine', 'arch_rune_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_run_tribulation_1_1', 'cat_run_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_run_tribulation_1_2', 'cat_run_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_run_tribulation_1_3', 'cat_run_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_run_tribulation_1_4', 'cat_run_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_run_tribulation_1_5', 'cat_run_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_run_tribulation_2_1', 'cat_run_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_run_tribulation_2_2', 'cat_run_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_run_tribulation_2_3', 'cat_run_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_run_tribulation_2_4', 'cat_run_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_run_tribulation_2_5', 'cat_run_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_run_tribulation_3_1', 'cat_run_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_run_tribulation_3_2', 'cat_run_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_run_tribulation_3_3', 'cat_run_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_run_tribulation_3_4', 'cat_run_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_run_tribulation_3_5', 'cat_run_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_run_tribulation_4_1', 'cat_run_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_run_tribulation_4_2', 'cat_run_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_run_tribulation_4_3', 'cat_run_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_run_tribulation_4_4', 'cat_run_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_run_tribulation_4_5', 'cat_run_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_run_tribulation_5_1', 'cat_run_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_run_tribulation_5_2', 'cat_run_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_run_tribulation_5_3', 'cat_run_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_run_tribulation_5_4', 'cat_run_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_run_tribulation_5_5', 'cat_run_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_run_tribulation_6_1', 'cat_run_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_run_tribulation_6_2', 'cat_run_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_run_tribulation_6_3', 'cat_run_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_run_tribulation_6_4', 'cat_run_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_run_tribulation_6_5', 'cat_run_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_run_tribulation_7_1', 'cat_run_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_run_tribulation_7_2', 'cat_run_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_run_tribulation_7_3', 'cat_run_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_run_tribulation_7_4', 'cat_run_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_run_tribulation_7_5', 'cat_run_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_run_general_ritual_1', 'cat_run_general_ritual', 'General Ritual Tool 1'),
('tool_run_general_ritual_2', 'cat_run_general_ritual', 'General Ritual Tool 2'),
('tool_run_general_ritual_3', 'cat_run_general_ritual', 'General Ritual Tool 3'),
('tool_run_general_ritual_4', 'cat_run_general_ritual', 'General Ritual Tool 4'),
('tool_run_general_ritual_5', 'cat_run_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_run_exclusive_ritual_1', 'cat_run_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_run_exclusive_ritual_2', 'cat_run_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_run_exclusive_ritual_3', 'cat_run_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_run_exclusive_ritual_4', 'cat_run_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_run_exclusive_ritual_5', 'cat_run_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_run_herbal_medicine_1', 'cat_run_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_run_herbal_medicine_2', 'cat_run_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_run_herbal_medicine_3', 'cat_run_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_run_herbal_medicine_4', 'cat_run_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_run_herbal_medicine_5', 'cat_run_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 41. SKILLS
-- ========================================================

-- 1. Game Architecture (SKILLS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_skill_2', 'Upgrade Realm Skills', 'UPGRADE_REALM', 'SKILLS', 'Skill Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_ski_tribulation_1', 'arch_skill_2', 'Tribulation 1'),
('cat_ski_tribulation_2', 'arch_skill_2', 'Tribulation 2'),
('cat_ski_tribulation_3', 'arch_skill_2', 'Tribulation 3'),
('cat_ski_tribulation_4', 'arch_skill_2', 'Tribulation 4'),
('cat_ski_tribulation_5', 'arch_skill_2', 'Tribulation 5'),
('cat_ski_tribulation_6', 'arch_skill_2', 'Tribulation 6'),
('cat_ski_tribulation_7', 'arch_skill_2', 'Tribulation 7'),
('cat_ski_general_ritual', 'arch_skill_2', 'General Ritual'),
('cat_ski_exclusive_ritual', 'arch_skill_2', 'Exclusive Ritual'),
('cat_ski_herbal_medicine', 'arch_skill_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_ski_tribulation_1_1', 'cat_ski_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_ski_tribulation_1_2', 'cat_ski_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_ski_tribulation_1_3', 'cat_ski_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_ski_tribulation_1_4', 'cat_ski_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_ski_tribulation_1_5', 'cat_ski_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_ski_tribulation_2_1', 'cat_ski_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_ski_tribulation_2_2', 'cat_ski_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_ski_tribulation_2_3', 'cat_ski_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_ski_tribulation_2_4', 'cat_ski_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_ski_tribulation_2_5', 'cat_ski_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_ski_tribulation_3_1', 'cat_ski_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_ski_tribulation_3_2', 'cat_ski_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_ski_tribulation_3_3', 'cat_ski_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_ski_tribulation_3_4', 'cat_ski_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_ski_tribulation_3_5', 'cat_ski_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_ski_tribulation_4_1', 'cat_ski_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_ski_tribulation_4_2', 'cat_ski_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_ski_tribulation_4_3', 'cat_ski_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_ski_tribulation_4_4', 'cat_ski_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_ski_tribulation_4_5', 'cat_ski_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_ski_tribulation_5_1', 'cat_ski_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_ski_tribulation_5_2', 'cat_ski_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_ski_tribulation_5_3', 'cat_ski_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_ski_tribulation_5_4', 'cat_ski_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_ski_tribulation_5_5', 'cat_ski_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_ski_tribulation_6_1', 'cat_ski_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_ski_tribulation_6_2', 'cat_ski_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_ski_tribulation_6_3', 'cat_ski_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_ski_tribulation_6_4', 'cat_ski_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_ski_tribulation_6_5', 'cat_ski_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_ski_tribulation_7_1', 'cat_ski_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_ski_tribulation_7_2', 'cat_ski_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_ski_tribulation_7_3', 'cat_ski_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_ski_tribulation_7_4', 'cat_ski_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_ski_tribulation_7_5', 'cat_ski_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_ski_general_ritual_1', 'cat_ski_general_ritual', 'General Ritual Tool 1'),
('tool_ski_general_ritual_2', 'cat_ski_general_ritual', 'General Ritual Tool 2'),
('tool_ski_general_ritual_3', 'cat_ski_general_ritual', 'General Ritual Tool 3'),
('tool_ski_general_ritual_4', 'cat_ski_general_ritual', 'General Ritual Tool 4'),
('tool_ski_general_ritual_5', 'cat_ski_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_ski_exclusive_ritual_1', 'cat_ski_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_ski_exclusive_ritual_2', 'cat_ski_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_ski_exclusive_ritual_3', 'cat_ski_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_ski_exclusive_ritual_4', 'cat_ski_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_ski_exclusive_ritual_5', 'cat_ski_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_ski_herbal_medicine_1', 'cat_ski_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_ski_herbal_medicine_2', 'cat_ski_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_ski_herbal_medicine_3', 'cat_ski_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_ski_herbal_medicine_4', 'cat_ski_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_ski_herbal_medicine_5', 'cat_ski_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 42. SPIRIT BEASTS
-- ========================================================

-- 1. Game Architecture (SPIRIT_BEASTS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_spirit_beast_2', 'Upgrade Realm Spirit Beasts', 'UPGRADE_REALM', 'SPIRIT_BEASTS', 'Spirit Beast Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_sbe_tribulation_1', 'arch_spirit_beast_2', 'Tribulation 1'),
('cat_sbe_tribulation_2', 'arch_spirit_beast_2', 'Tribulation 2'),
('cat_sbe_tribulation_3', 'arch_spirit_beast_2', 'Tribulation 3'),
('cat_sbe_tribulation_4', 'arch_spirit_beast_2', 'Tribulation 4'),
('cat_sbe_tribulation_5', 'arch_spirit_beast_2', 'Tribulation 5'),
('cat_sbe_tribulation_6', 'arch_spirit_beast_2', 'Tribulation 6'),
('cat_sbe_tribulation_7', 'arch_spirit_beast_2', 'Tribulation 7'),
('cat_sbe_general_ritual', 'arch_spirit_beast_2', 'General Ritual'),
('cat_sbe_exclusive_ritual', 'arch_spirit_beast_2', 'Exclusive Ritual'),
('cat_sbe_herbal_medicine', 'arch_spirit_beast_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_sbe_tribulation_1_1', 'cat_sbe_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_sbe_tribulation_1_2', 'cat_sbe_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_sbe_tribulation_1_3', 'cat_sbe_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_sbe_tribulation_1_4', 'cat_sbe_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_sbe_tribulation_1_5', 'cat_sbe_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_sbe_tribulation_2_1', 'cat_sbe_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_sbe_tribulation_2_2', 'cat_sbe_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_sbe_tribulation_2_3', 'cat_sbe_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_sbe_tribulation_2_4', 'cat_sbe_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_sbe_tribulation_2_5', 'cat_sbe_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_sbe_tribulation_3_1', 'cat_sbe_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_sbe_tribulation_3_2', 'cat_sbe_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_sbe_tribulation_3_3', 'cat_sbe_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_sbe_tribulation_3_4', 'cat_sbe_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_sbe_tribulation_3_5', 'cat_sbe_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_sbe_tribulation_4_1', 'cat_sbe_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_sbe_tribulation_4_2', 'cat_sbe_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_sbe_tribulation_4_3', 'cat_sbe_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_sbe_tribulation_4_4', 'cat_sbe_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_sbe_tribulation_4_5', 'cat_sbe_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_sbe_tribulation_5_1', 'cat_sbe_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_sbe_tribulation_5_2', 'cat_sbe_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_sbe_tribulation_5_3', 'cat_sbe_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_sbe_tribulation_5_4', 'cat_sbe_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_sbe_tribulation_5_5', 'cat_sbe_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_sbe_tribulation_6_1', 'cat_sbe_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_sbe_tribulation_6_2', 'cat_sbe_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_sbe_tribulation_6_3', 'cat_sbe_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_sbe_tribulation_6_4', 'cat_sbe_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_sbe_tribulation_6_5', 'cat_sbe_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_sbe_tribulation_7_1', 'cat_sbe_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_sbe_tribulation_7_2', 'cat_sbe_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_sbe_tribulation_7_3', 'cat_sbe_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_sbe_tribulation_7_4', 'cat_sbe_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_sbe_tribulation_7_5', 'cat_sbe_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_sbe_general_ritual_1', 'cat_sbe_general_ritual', 'General Ritual Tool 1'),
('tool_sbe_general_ritual_2', 'cat_sbe_general_ritual', 'General Ritual Tool 2'),
('tool_sbe_general_ritual_3', 'cat_sbe_general_ritual', 'General Ritual Tool 3'),
('tool_sbe_general_ritual_4', 'cat_sbe_general_ritual', 'General Ritual Tool 4'),
('tool_sbe_general_ritual_5', 'cat_sbe_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_sbe_exclusive_ritual_1', 'cat_sbe_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_sbe_exclusive_ritual_2', 'cat_sbe_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_sbe_exclusive_ritual_3', 'cat_sbe_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_sbe_exclusive_ritual_4', 'cat_sbe_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_sbe_exclusive_ritual_5', 'cat_sbe_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_sbe_herbal_medicine_1', 'cat_sbe_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_sbe_herbal_medicine_2', 'cat_sbe_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_sbe_herbal_medicine_3', 'cat_sbe_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_sbe_herbal_medicine_4', 'cat_sbe_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_sbe_herbal_medicine_5', 'cat_sbe_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 43. SPIRIT CARDS
-- ========================================================

-- 1. Game Architecture (SPIRIT_CARDS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_spirit_card_2', 'Upgrade Realm Spirit Card', 'UPGRADE_REALM', 'SPIRIT_CARDS', 'Spirit Card Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_sca_tribulation_1', 'arch_spirit_card_2', 'Tribulation 1'),
('cat_sca_tribulation_2', 'arch_spirit_card_2', 'Tribulation 2'),
('cat_sca_tribulation_3', 'arch_spirit_card_2', 'Tribulation 3'),
('cat_sca_tribulation_4', 'arch_spirit_card_2', 'Tribulation 4'),
('cat_sca_tribulation_5', 'arch_spirit_card_2', 'Tribulation 5'),
('cat_sca_tribulation_6', 'arch_spirit_card_2', 'Tribulation 6'),
('cat_sca_tribulation_7', 'arch_spirit_card_2', 'Tribulation 7'),
('cat_sca_general_ritual', 'arch_spirit_card_2', 'General Ritual'),
('cat_sca_exclusive_ritual', 'arch_spirit_card_2', 'Exclusive Ritual'),
('cat_sca_herbal_medicine', 'arch_spirit_card_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_sca_tribulation_1_1', 'cat_sca_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_sca_tribulation_1_2', 'cat_sca_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_sca_tribulation_1_3', 'cat_sca_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_sca_tribulation_1_4', 'cat_sca_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_sca_tribulation_1_5', 'cat_sca_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_sca_tribulation_2_1', 'cat_sca_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_sca_tribulation_2_2', 'cat_sca_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_sca_tribulation_2_3', 'cat_sca_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_sca_tribulation_2_4', 'cat_sca_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_sca_tribulation_2_5', 'cat_sca_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_sca_tribulation_3_1', 'cat_sca_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_sca_tribulation_3_2', 'cat_sca_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_sca_tribulation_3_3', 'cat_sca_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_sca_tribulation_3_4', 'cat_sca_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_sca_tribulation_3_5', 'cat_sca_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_sca_tribulation_4_1', 'cat_sca_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_sca_tribulation_4_2', 'cat_sca_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_sca_tribulation_4_3', 'cat_sca_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_sca_tribulation_4_4', 'cat_sca_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_sca_tribulation_4_5', 'cat_sca_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_sca_tribulation_5_1', 'cat_sca_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_sca_tribulation_5_2', 'cat_sca_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_sca_tribulation_5_3', 'cat_sca_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_sca_tribulation_5_4', 'cat_sca_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_sca_tribulation_5_5', 'cat_sca_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_sca_tribulation_6_1', 'cat_sca_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_sca_tribulation_6_2', 'cat_sca_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_sca_tribulation_6_3', 'cat_sca_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_sca_tribulation_6_4', 'cat_sca_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_sca_tribulation_6_5', 'cat_sca_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_sca_tribulation_7_1', 'cat_sca_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_sca_tribulation_7_2', 'cat_sca_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_sca_tribulation_7_3', 'cat_sca_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_sca_tribulation_7_4', 'cat_sca_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_sca_tribulation_7_5', 'cat_sca_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_sca_general_ritual_1', 'cat_sca_general_ritual', 'General Ritual Tool 1'),
('tool_sca_general_ritual_2', 'cat_sca_general_ritual', 'General Ritual Tool 2'),
('tool_sca_general_ritual_3', 'cat_sca_general_ritual', 'General Ritual Tool 3'),
('tool_sca_general_ritual_4', 'cat_sca_general_ritual', 'General Ritual Tool 4'),
('tool_sca_general_ritual_5', 'cat_sca_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_sca_exclusive_ritual_1', 'cat_sca_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_sca_exclusive_ritual_2', 'cat_sca_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_sca_exclusive_ritual_3', 'cat_sca_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_sca_exclusive_ritual_4', 'cat_sca_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_sca_exclusive_ritual_5', 'cat_sca_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_sca_herbal_medicine_1', 'cat_sca_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_sca_herbal_medicine_2', 'cat_sca_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_sca_herbal_medicine_3', 'cat_sca_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_sca_herbal_medicine_4', 'cat_sca_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_sca_herbal_medicine_5', 'cat_sca_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 44. SYMBOLS
-- ========================================================

-- 1. Game Architecture (SYMBOLS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_symbol_2', 'Upgrade Realm Symbols', 'UPGRADE_REALM', 'SYMBOLS', 'Symbol Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_sym_tribulation_1', 'arch_symbol_2', 'Tribulation 1'),
('cat_sym_tribulation_2', 'arch_symbol_2', 'Tribulation 2'),
('cat_sym_tribulation_3', 'arch_symbol_2', 'Tribulation 3'),
('cat_sym_tribulation_4', 'arch_symbol_2', 'Tribulation 4'),
('cat_sym_tribulation_5', 'arch_symbol_2', 'Tribulation 5'),
('cat_sym_tribulation_6', 'arch_symbol_2', 'Tribulation 6'),
('cat_sym_tribulation_7', 'arch_symbol_2', 'Tribulation 7'),
('cat_sym_general_ritual', 'arch_symbol_2', 'General Ritual'),
('cat_sym_exclusive_ritual', 'arch_symbol_2', 'Exclusive Ritual'),
('cat_sym_herbal_medicine', 'arch_symbol_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_sym_tribulation_1_1', 'cat_sym_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_sym_tribulation_1_2', 'cat_sym_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_sym_tribulation_1_3', 'cat_sym_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_sym_tribulation_1_4', 'cat_sym_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_sym_tribulation_1_5', 'cat_sym_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_sym_tribulation_2_1', 'cat_sym_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_sym_tribulation_2_2', 'cat_sym_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_sym_tribulation_2_3', 'cat_sym_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_sym_tribulation_2_4', 'cat_sym_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_sym_tribulation_2_5', 'cat_sym_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_sym_tribulation_3_1', 'cat_sym_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_sym_tribulation_3_2', 'cat_sym_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_sym_tribulation_3_3', 'cat_sym_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_sym_tribulation_3_4', 'cat_sym_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_sym_tribulation_3_5', 'cat_sym_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_sym_tribulation_4_1', 'cat_sym_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_sym_tribulation_4_2', 'cat_sym_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_sym_tribulation_4_3', 'cat_sym_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_sym_tribulation_4_4', 'cat_sym_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_sym_tribulation_4_5', 'cat_sym_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_sym_tribulation_5_1', 'cat_sym_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_sym_tribulation_5_2', 'cat_sym_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_sym_tribulation_5_3', 'cat_sym_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_sym_tribulation_5_4', 'cat_sym_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_sym_tribulation_5_5', 'cat_sym_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_sym_tribulation_6_1', 'cat_sym_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_sym_tribulation_6_2', 'cat_sym_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_sym_tribulation_6_3', 'cat_sym_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_sym_tribulation_6_4', 'cat_sym_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_sym_tribulation_6_5', 'cat_sym_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_sym_tribulation_7_1', 'cat_sym_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_sym_tribulation_7_2', 'cat_sym_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_sym_tribulation_7_3', 'cat_sym_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_sym_tribulation_7_4', 'cat_sym_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_sym_tribulation_7_5', 'cat_sym_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_sym_general_ritual_1', 'cat_sym_general_ritual', 'General Ritual Tool 1'),
('tool_sym_general_ritual_2', 'cat_sym_general_ritual', 'General Ritual Tool 2'),
('tool_sym_general_ritual_3', 'cat_sym_general_ritual', 'General Ritual Tool 3'),
('tool_sym_general_ritual_4', 'cat_sym_general_ritual', 'General Ritual Tool 4'),
('tool_sym_general_ritual_5', 'cat_sym_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_sym_exclusive_ritual_1', 'cat_sym_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_sym_exclusive_ritual_2', 'cat_sym_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_sym_exclusive_ritual_3', 'cat_sym_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_sym_exclusive_ritual_4', 'cat_sym_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_sym_exclusive_ritual_5', 'cat_sym_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_sym_herbal_medicine_1', 'cat_sym_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_sym_herbal_medicine_2', 'cat_sym_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_sym_herbal_medicine_3', 'cat_sym_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_sym_herbal_medicine_4', 'cat_sym_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_sym_herbal_medicine_5', 'cat_sym_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 45. TALISMANS
-- ========================================================

-- 1. Game Architecture (TALISMANS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_talisman_2', 'Upgrade Realm Talismans', 'UPGRADE_REALM', 'TALISMANS', 'Talisman and Rune Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (10 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_tal_tribulation_1', 'arch_talisman_2', 'Tribulation 1'),
('cat_tal_tribulation_2', 'arch_talisman_2', 'Tribulation 2'),
('cat_tal_tribulation_3', 'arch_talisman_2', 'Tribulation 3'),
('cat_tal_tribulation_4', 'arch_talisman_2', 'Tribulation 4'),
('cat_tal_tribulation_5', 'arch_talisman_2', 'Tribulation 5'),
('cat_tal_tribulation_6', 'arch_talisman_2', 'Tribulation 6'),
('cat_tal_tribulation_7', 'arch_talisman_2', 'Tribulation 7'),
('cat_tal_general_ritual', 'arch_talisman_2', 'General Ritual'),
('cat_tal_exclusive_ritual', 'arch_talisman_2', 'Exclusive Ritual'),
('cat_tal_herbal_medicine', 'arch_talisman_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_tal_tribulation_1_1', 'cat_tal_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_tal_tribulation_1_2', 'cat_tal_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_tal_tribulation_1_3', 'cat_tal_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_tal_tribulation_1_4', 'cat_tal_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_tal_tribulation_1_5', 'cat_tal_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_tal_tribulation_2_1', 'cat_tal_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_tal_tribulation_2_2', 'cat_tal_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_tal_tribulation_2_3', 'cat_tal_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_tal_tribulation_2_4', 'cat_tal_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_tal_tribulation_2_5', 'cat_tal_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_tal_tribulation_3_1', 'cat_tal_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_tal_tribulation_3_2', 'cat_tal_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_tal_tribulation_3_3', 'cat_tal_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_tal_tribulation_3_4', 'cat_tal_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_tal_tribulation_3_5', 'cat_tal_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_tal_tribulation_4_1', 'cat_tal_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_tal_tribulation_4_2', 'cat_tal_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_tal_tribulation_4_3', 'cat_tal_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_tal_tribulation_4_4', 'cat_tal_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_tal_tribulation_4_5', 'cat_tal_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_tal_tribulation_5_1', 'cat_tal_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_tal_tribulation_5_2', 'cat_tal_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_tal_tribulation_5_3', 'cat_tal_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_tal_tribulation_5_4', 'cat_tal_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_tal_tribulation_5_5', 'cat_tal_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_tal_tribulation_6_1', 'cat_tal_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_tal_tribulation_6_2', 'cat_tal_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_tal_tribulation_6_3', 'cat_tal_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_tal_tribulation_6_4', 'cat_tal_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_tal_tribulation_6_5', 'cat_tal_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_tal_tribulation_7_1', 'cat_tal_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_tal_tribulation_7_2', 'cat_tal_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_tal_tribulation_7_3', 'cat_tal_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_tal_tribulation_7_4', 'cat_tal_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_tal_tribulation_7_5', 'cat_tal_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_tal_general_ritual_1', 'cat_tal_general_ritual', 'General Ritual Tool 1'),
('tool_tal_general_ritual_2', 'cat_tal_general_ritual', 'General Ritual Tool 2'),
('tool_tal_general_ritual_3', 'cat_tal_general_ritual', 'General Ritual Tool 3'),
('tool_tal_general_ritual_4', 'cat_tal_general_ritual', 'General Ritual Tool 4'),
('tool_tal_general_ritual_5', 'cat_tal_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_tal_exclusive_ritual_1', 'cat_tal_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_tal_exclusive_ritual_2', 'cat_tal_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_tal_exclusive_ritual_3', 'cat_tal_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_tal_exclusive_ritual_4', 'cat_tal_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_tal_exclusive_ritual_5', 'cat_tal_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_tal_herbal_medicine_1', 'cat_tal_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_tal_herbal_medicine_2', 'cat_tal_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_tal_herbal_medicine_3', 'cat_tal_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_tal_herbal_medicine_4', 'cat_tal_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_tal_herbal_medicine_5', 'cat_tal_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 46. TECHNOLOGIES
-- ========================================================

-- 1. Game Architecture (TECHNOLOGIES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_technology_2', 'Upgrade Realm Technologies', 'UPGRADE_REALM', 'TECHNOLOGIES', 'Technology Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_tec_tribulation_1', 'arch_technology_2', 'Tribulation 1'),
('cat_tec_tribulation_2', 'arch_technology_2', 'Tribulation 2'),
('cat_tec_tribulation_3', 'arch_technology_2', 'Tribulation 3'),
('cat_tec_tribulation_4', 'arch_technology_2', 'Tribulation 4'),
('cat_tec_tribulation_5', 'arch_technology_2', 'Tribulation 5'),
('cat_tec_tribulation_6', 'arch_technology_2', 'Tribulation 6'),
('cat_tec_tribulation_7', 'arch_technology_2', 'Tribulation 7'),
('cat_tec_general_ritual', 'arch_technology_2', 'General Ritual'),
('cat_tec_exclusive_ritual', 'arch_technology_2', 'Exclusive Ritual'),
('cat_tec_herbal_medicine', 'arch_technology_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_tec_tribulation_1_1', 'cat_tec_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_tec_tribulation_1_2', 'cat_tec_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_tec_tribulation_1_3', 'cat_tec_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_tec_tribulation_1_4', 'cat_tec_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_tec_tribulation_1_5', 'cat_tec_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_tec_tribulation_2_1', 'cat_tec_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_tec_tribulation_2_2', 'cat_tec_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_tec_tribulation_2_3', 'cat_tec_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_tec_tribulation_2_4', 'cat_tec_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_tec_tribulation_2_5', 'cat_tec_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_tec_tribulation_3_1', 'cat_tec_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_tec_tribulation_3_2', 'cat_tec_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_tec_tribulation_3_3', 'cat_tec_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_tec_tribulation_3_4', 'cat_tec_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_tec_tribulation_3_5', 'cat_tec_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_tec_tribulation_4_1', 'cat_tec_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_tec_tribulation_4_2', 'cat_tec_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_tec_tribulation_4_3', 'cat_tec_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_tec_tribulation_4_4', 'cat_tec_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_tec_tribulation_4_5', 'cat_tec_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_tec_tribulation_5_1', 'cat_tec_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_tec_tribulation_5_2', 'cat_tec_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_tec_tribulation_5_3', 'cat_tec_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_tec_tribulation_5_4', 'cat_tec_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_tec_tribulation_5_5', 'cat_tec_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_tec_tribulation_6_1', 'cat_tec_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_tec_tribulation_6_2', 'cat_tec_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_tec_tribulation_6_3', 'cat_tec_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_tec_tribulation_6_4', 'cat_tec_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_tec_tribulation_6_5', 'cat_tec_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_tec_tribulation_7_1', 'cat_tec_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_tec_tribulation_7_2', 'cat_tec_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_tec_tribulation_7_3', 'cat_tec_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_tec_tribulation_7_4', 'cat_tec_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_tec_tribulation_7_5', 'cat_tec_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_tec_general_ritual_1', 'cat_tec_general_ritual', 'General Ritual Tool 1'),
('tool_tec_general_ritual_2', 'cat_tec_general_ritual', 'General Ritual Tool 2'),
('tool_tec_general_ritual_3', 'cat_tec_general_ritual', 'General Ritual Tool 3'),
('tool_tec_general_ritual_4', 'cat_tec_general_ritual', 'General Ritual Tool 4'),
('tool_tec_general_ritual_5', 'cat_tec_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_tec_exclusive_ritual_1', 'cat_tec_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_tec_exclusive_ritual_2', 'cat_tec_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_tec_exclusive_ritual_3', 'cat_tec_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_tec_exclusive_ritual_4', 'cat_tec_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_tec_exclusive_ritual_5', 'cat_tec_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_tec_herbal_medicine_1', 'cat_tec_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_tec_herbal_medicine_2', 'cat_tec_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_tec_herbal_medicine_3', 'cat_tec_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_tec_herbal_medicine_4', 'cat_tec_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_tec_herbal_medicine_5', 'cat_tec_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 47. TITLES
-- ========================================================

-- 1. Game Architecture (TITLES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_title_2', 'Upgrade Realm Titles', 'UPGRADE_REALM', 'TITLES', 'Title Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_tit_tribulation_1', 'arch_title_2', 'Tribulation 1'),
('cat_tit_tribulation_2', 'arch_title_2', 'Tribulation 2'),
('cat_tit_tribulation_3', 'arch_title_2', 'Tribulation 3'),
('cat_tit_tribulation_4', 'arch_title_2', 'Tribulation 4'),
('cat_tit_tribulation_5', 'arch_title_2', 'Tribulation 5'),
('cat_tit_tribulation_6', 'arch_title_2', 'Tribulation 6'),
('cat_tit_tribulation_7', 'arch_title_2', 'Tribulation 7'),
('cat_tit_general_ritual', 'arch_title_2', 'General Ritual'),
('cat_tit_exclusive_ritual', 'arch_title_2', 'Exclusive Ritual'),
('cat_tit_herbal_medicine', 'arch_title_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_tit_tribulation_1_1', 'cat_tit_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_tit_tribulation_1_2', 'cat_tit_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_tit_tribulation_1_3', 'cat_tit_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_tit_tribulation_1_4', 'cat_tit_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_tit_tribulation_1_5', 'cat_tit_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_tit_tribulation_2_1', 'cat_tit_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_tit_tribulation_2_2', 'cat_tit_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_tit_tribulation_2_3', 'cat_tit_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_tit_tribulation_2_4', 'cat_tit_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_tit_tribulation_2_5', 'cat_tit_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_tit_tribulation_3_1', 'cat_tit_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_tit_tribulation_3_2', 'cat_tit_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_tit_tribulation_3_3', 'cat_tit_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_tit_tribulation_3_4', 'cat_tit_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_tit_tribulation_3_5', 'cat_tit_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_tit_tribulation_4_1', 'cat_tit_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_tit_tribulation_4_2', 'cat_tit_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_tit_tribulation_4_3', 'cat_tit_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_tit_tribulation_4_4', 'cat_tit_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_tit_tribulation_4_5', 'cat_tit_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_tit_tribulation_5_1', 'cat_tit_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_tit_tribulation_5_2', 'cat_tit_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_tit_tribulation_5_3', 'cat_tit_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_tit_tribulation_5_4', 'cat_tit_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_tit_tribulation_5_5', 'cat_tit_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_tit_tribulation_6_1', 'cat_tit_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_tit_tribulation_6_2', 'cat_tit_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_tit_tribulation_6_3', 'cat_tit_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_tit_tribulation_6_4', 'cat_tit_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_tit_tribulation_6_5', 'cat_tit_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_tit_tribulation_7_1', 'cat_tit_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_tit_tribulation_7_2', 'cat_tit_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_tit_tribulation_7_3', 'cat_tit_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_tit_tribulation_7_4', 'cat_tit_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_tit_tribulation_7_5', 'cat_tit_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_tit_general_ritual_1', 'cat_tit_general_ritual', 'General Ritual Tool 1'),
('tool_tit_general_ritual_2', 'cat_tit_general_ritual', 'General Ritual Tool 2'),
('tool_tit_general_ritual_3', 'cat_tit_general_ritual', 'General Ritual Tool 3'),
('tool_tit_general_ritual_4', 'cat_tit_general_ritual', 'General Ritual Tool 4'),
('tool_tit_general_ritual_5', 'cat_tit_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_tit_exclusive_ritual_1', 'cat_tit_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_tit_exclusive_ritual_2', 'cat_tit_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_tit_exclusive_ritual_3', 'cat_tit_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_tit_exclusive_ritual_4', 'cat_tit_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_tit_exclusive_ritual_5', 'cat_tit_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_tit_herbal_medicine_1', 'cat_tit_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_tit_herbal_medicine_2', 'cat_tit_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_tit_herbal_medicine_3', 'cat_tit_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_tit_herbal_medicine_4', 'cat_tit_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_tit_herbal_medicine_5', 'cat_tit_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 48. VEHICLES
-- ========================================================

-- 1. Game Architecture (VEHICLES)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_vehicle_2', 'Upgrade Realm Vehicles', 'UPGRADE_REALM', 'VEHICLES', 'Vehicle Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_veh_tribulation_1', 'arch_vehicle_2', 'Tribulation 1'),
('cat_veh_tribulation_2', 'arch_vehicle_2', 'Tribulation 2'),
('cat_veh_tribulation_3', 'arch_vehicle_2', 'Tribulation 3'),
('cat_veh_tribulation_4', 'arch_vehicle_2', 'Tribulation 4'),
('cat_veh_tribulation_5', 'arch_vehicle_2', 'Tribulation 5'),
('cat_veh_tribulation_6', 'arch_vehicle_2', 'Tribulation 6'),
('cat_veh_tribulation_7', 'arch_vehicle_2', 'Tribulation 7'),
('cat_veh_general_ritual', 'arch_vehicle_2', 'General Ritual'),
('cat_veh_exclusive_ritual', 'arch_vehicle_2', 'Exclusive Ritual'),
('cat_veh_herbal_medicine', 'arch_vehicle_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_veh_tribulation_1_1', 'cat_veh_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_veh_tribulation_1_2', 'cat_veh_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_veh_tribulation_1_3', 'cat_veh_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_veh_tribulation_1_4', 'cat_veh_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_veh_tribulation_1_5', 'cat_veh_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_veh_tribulation_2_1', 'cat_veh_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_veh_tribulation_2_2', 'cat_veh_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_veh_tribulation_2_3', 'cat_veh_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_veh_tribulation_2_4', 'cat_veh_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_veh_tribulation_2_5', 'cat_veh_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_veh_tribulation_3_1', 'cat_veh_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_veh_tribulation_3_2', 'cat_veh_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_veh_tribulation_3_3', 'cat_veh_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_veh_tribulation_3_4', 'cat_veh_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_veh_tribulation_3_5', 'cat_veh_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_veh_tribulation_4_1', 'cat_veh_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_veh_tribulation_4_2', 'cat_veh_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_veh_tribulation_4_3', 'cat_veh_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_veh_tribulation_4_4', 'cat_veh_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_veh_tribulation_4_5', 'cat_veh_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_veh_tribulation_5_1', 'cat_veh_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_veh_tribulation_5_2', 'cat_veh_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_veh_tribulation_5_3', 'cat_veh_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_veh_tribulation_5_4', 'cat_veh_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_veh_tribulation_5_5', 'cat_veh_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_veh_tribulation_6_1', 'cat_veh_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_veh_tribulation_6_2', 'cat_veh_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_veh_tribulation_6_3', 'cat_veh_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_veh_tribulation_6_4', 'cat_veh_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_veh_tribulation_6_5', 'cat_veh_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_veh_tribulation_7_1', 'cat_veh_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_veh_tribulation_7_2', 'cat_veh_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_veh_tribulation_7_3', 'cat_veh_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_veh_tribulation_7_4', 'cat_veh_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_veh_tribulation_7_5', 'cat_veh_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_veh_general_ritual_1', 'cat_veh_general_ritual', 'General Ritual Tool 1'),
('tool_veh_general_ritual_2', 'cat_veh_general_ritual', 'General Ritual Tool 2'),
('tool_veh_general_ritual_3', 'cat_veh_general_ritual', 'General Ritual Tool 3'),
('tool_veh_general_ritual_4', 'cat_veh_general_ritual', 'General Ritual Tool 4'),
('tool_veh_general_ritual_5', 'cat_veh_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_veh_exclusive_ritual_1', 'cat_veh_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_veh_exclusive_ritual_2', 'cat_veh_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_veh_exclusive_ritual_3', 'cat_veh_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_veh_exclusive_ritual_4', 'cat_veh_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_veh_exclusive_ritual_5', 'cat_veh_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_veh_herbal_medicine_1', 'cat_veh_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_veh_herbal_medicine_2', 'cat_veh_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_veh_herbal_medicine_3', 'cat_veh_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_veh_herbal_medicine_4', 'cat_veh_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_veh_herbal_medicine_5', 'cat_veh_herbal_medicine', 'Herbal Medicine Tool 5');

-- ========================================================
-- 49. WEAPONS
-- ========================================================

-- 1. Game Architecture (WEAPONS)
INSERT INTO game_architectures (id, name, type, object_type, description,
    power, health, physical_attack, physical_defense, magical_attack, magical_defense,
    chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
    speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
    penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
    ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
    vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength,
    tenacity, resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate,
    combo_resistance_rate, stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate,
    reflection_damage_rate, reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
    damage_to_different_faction_rate, resistance_to_different_faction_rate,
    damage_to_same_faction_rate, resistance_to_same_faction_rate, normal_damage_rate,
    normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
    percent_all_health, percent_all_physical_attack, percent_all_physical_defense,
    percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack,
    percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense,
    percent_all_mental_attack, percent_all_mental_defense,
    is_deleted, is_active
) 
VALUES ('arch_weapon_2', 'Upgrade Realm Weapons', 'UPGRADE_REALM', 'WEAPONS', 'Weapon Crafting Systems',
-- Power
    0,
    -- Base Stats (100,000 - 1,000,000)
    550000, 250000, 200000, 250000, 200000,
    250000, 200000, 250000, 200000, 250000, 200000,
    250000, 200000, 500000,
    -- Rate / Percent Stats (0.01 - 0.10)
    5, 5, 5, 5,
    5, 5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5,
    5, 5, 5, 5, 5, 5, 5,
    5, 5,
    5, 5, 5,
    5, 5, 5,
    -- Percent All Stats (0.01 - 0.10)
    5, 5, 5,
    5, 5, 5,
    5, 5, 5,
    5, 5,
    -- Flags
    FALSE, TRUE);

-- 2. Game Architecture Categories (9 Danh mục số nhiều)
INSERT INTO game_architecture_categories (id, architecture_id, name) VALUES
('cat_wea_tribulation_1', 'arch_weapon_2', 'Tribulation 1'),
('cat_wea_tribulation_2', 'arch_weapon_2', 'Tribulation 2'),
('cat_wea_tribulation_3', 'arch_weapon_2', 'Tribulation 3'),
('cat_wea_tribulation_4', 'arch_weapon_2', 'Tribulation 4'),
('cat_wea_tribulation_5', 'arch_weapon_2', 'Tribulation 5'),
('cat_wea_tribulation_6', 'arch_weapon_2', 'Tribulation 6'),
('cat_wea_tribulation_7', 'arch_weapon_2', 'Tribulation 7'),
('cat_wea_general_ritual', 'arch_weapon_2', 'General Ritual'),
('cat_wea_exclusive_ritual', 'arch_weapon_2', 'Exclusive Ritual'),
('cat_wea_herbal_medicine', 'arch_weapon_2', 'Herbal Medicine');

-- 3. Game Architecture Tools (Type = 'UPGRADE_REALM')
INSERT INTO game_architecture_tools (id, category_id, name) VALUES
-- 1. Tribulation 1
('tool_wea_tribulation_1_1', 'cat_wea_tribulation_1', 'Tribulation Type 1 Tool 1'),
('tool_wea_tribulation_1_2', 'cat_wea_tribulation_1', 'Tribulation Type 1 Tool 2'),
('tool_wea_tribulation_1_3', 'cat_wea_tribulation_1', 'Tribulation Type 1 Tool 3'),
('tool_wea_tribulation_1_4', 'cat_wea_tribulation_1', 'Tribulation Type 1 Tool 4'),
('tool_wea_tribulation_1_5', 'cat_wea_tribulation_1', 'Tribulation Type 1 Tool 5'),

-- 2. Tribulation 2
('tool_wea_tribulation_2_1', 'cat_wea_tribulation_2', 'Tribulation Type 2 Tool 1'),
('tool_wea_tribulation_2_2', 'cat_wea_tribulation_2', 'Tribulation Type 2 Tool 2'),
('tool_wea_tribulation_2_3', 'cat_wea_tribulation_2', 'Tribulation Type 2 Tool 3'),
('tool_wea_tribulation_2_4', 'cat_wea_tribulation_2', 'Tribulation Type 2 Tool 4'),
('tool_wea_tribulation_2_5', 'cat_wea_tribulation_2', 'Tribulation Type 2 Tool 5'),

-- 3. Tribulation 3
('tool_wea_tribulation_3_1', 'cat_wea_tribulation_3', 'Tribulation Type 3 Tool 1'),
('tool_wea_tribulation_3_2', 'cat_wea_tribulation_3', 'Tribulation Type 3 Tool 2'),
('tool_wea_tribulation_3_3', 'cat_wea_tribulation_3', 'Tribulation Type 3 Tool 3'),
('tool_wea_tribulation_3_4', 'cat_wea_tribulation_3', 'Tribulation Type 3 Tool 4'),
('tool_wea_tribulation_3_5', 'cat_wea_tribulation_3', 'Tribulation Type 3 Tool 5'),

-- 4. Tribulation 4
('tool_wea_tribulation_4_1', 'cat_wea_tribulation_4', 'Tribulation Type 4 Tool 1'),
('tool_wea_tribulation_4_2', 'cat_wea_tribulation_4', 'Tribulation Type 4 Tool 2'),
('tool_wea_tribulation_4_3', 'cat_wea_tribulation_4', 'Tribulation Type 4 Tool 3'),
('tool_wea_tribulation_4_4', 'cat_wea_tribulation_4', 'Tribulation Type 4 Tool 4'),
('tool_wea_tribulation_4_5', 'cat_wea_tribulation_4', 'Tribulation Type 4 Tool 5'),

-- 5. Tribulation 5
('tool_wea_tribulation_5_1', 'cat_wea_tribulation_5', 'Tribulation Type 5 Tool 1'),
('tool_wea_tribulation_5_2', 'cat_wea_tribulation_5', 'Tribulation Type 5 Tool 2'),
('tool_wea_tribulation_5_3', 'cat_wea_tribulation_5', 'Tribulation Type 5 Tool 3'),
('tool_wea_tribulation_5_4', 'cat_wea_tribulation_5', 'Tribulation Type 5 Tool 4'),
('tool_wea_tribulation_5_5', 'cat_wea_tribulation_5', 'Tribulation Type 5 Tool 5'),

-- 6. Tribulation 6
('tool_wea_tribulation_6_1', 'cat_wea_tribulation_6', 'Tribulation Type 6 Tool 1'),
('tool_wea_tribulation_6_2', 'cat_wea_tribulation_6', 'Tribulation Type 6 Tool 2'),
('tool_wea_tribulation_6_3', 'cat_wea_tribulation_6', 'Tribulation Type 6 Tool 3'),
('tool_wea_tribulation_6_4', 'cat_wea_tribulation_6', 'Tribulation Type 6 Tool 4'),
('tool_wea_tribulation_6_5', 'cat_wea_tribulation_6', 'Tribulation Type 6 Tool 5'),

-- 7. Tribulation 7
('tool_wea_tribulation_7_1', 'cat_wea_tribulation_7', 'Tribulation Type 7 Tool 1'),
('tool_wea_tribulation_7_2', 'cat_wea_tribulation_7', 'Tribulation Type 7 Tool 2'),
('tool_wea_tribulation_7_3', 'cat_wea_tribulation_7', 'Tribulation Type 7 Tool 3'),
('tool_wea_tribulation_7_4', 'cat_wea_tribulation_7', 'Tribulation Type 7 Tool 4'),
('tool_wea_tribulation_7_5', 'cat_wea_tribulation_7', 'Tribulation Type 7 Tool 5'),

-- 8. General Ritual
('tool_wea_general_ritual_1', 'cat_wea_general_ritual', 'General Ritual Tool 1'),
('tool_wea_general_ritual_2', 'cat_wea_general_ritual', 'General Ritual Tool 2'),
('tool_wea_general_ritual_3', 'cat_wea_general_ritual', 'General Ritual Tool 3'),
('tool_wea_general_ritual_4', 'cat_wea_general_ritual', 'General Ritual Tool 4'),
('tool_wea_general_ritual_5', 'cat_wea_general_ritual', 'General Ritual Tool 5'),

-- 9. Exclusive Ritual
('tool_wea_exclusive_ritual_1', 'cat_wea_exclusive_ritual', 'Exclusive Ritual Tool 1'),
('tool_wea_exclusive_ritual_2', 'cat_wea_exclusive_ritual', 'Exclusive Ritual Tool 2'),
('tool_wea_exclusive_ritual_3', 'cat_wea_exclusive_ritual', 'Exclusive Ritual Tool 3'),
('tool_wea_exclusive_ritual_4', 'cat_wea_exclusive_ritual', 'Exclusive Ritual Tool 4'),
('tool_wea_exclusive_ritual_5', 'cat_wea_exclusive_ritual', 'Exclusive Ritual Tool 5'),

-- 10. Herbal Medicine
('tool_wea_herbal_medicine_1', 'cat_wea_herbal_medicine', 'Herbal Medicine Tool 1'),
('tool_wea_herbal_medicine_2', 'cat_wea_herbal_medicine', 'Herbal Medicine Tool 2'),
('tool_wea_herbal_medicine_3', 'cat_wea_herbal_medicine', 'Herbal Medicine Tool 3'),
('tool_wea_herbal_medicine_4', 'cat_wea_herbal_medicine', 'Herbal Medicine Tool 4'),
('tool_wea_herbal_medicine_5', 'cat_wea_herbal_medicine', 'Herbal Medicine Tool 5');