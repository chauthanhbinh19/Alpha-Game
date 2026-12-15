-- -- -------------------------------------------------------
-- -- User Anime
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_animes_after_insert
-- AFTER INSERT ON user_animes
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_anime_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_animes_after_update
-- AFTER UPDATE ON user_animes
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_anime_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_anime_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Science Fiction
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_science_fictions_after_insert
-- AFTER INSERT ON user_science_fictions
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_science_fiction_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_science_fictions_after_update
-- AFTER UPDATE ON user_science_fictions
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_science_fiction_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_science_fiction_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Research
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_researchs_after_insert
-- AFTER INSERT ON user_researchs
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_research_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_researchs_after_update
-- AFTER UPDATE ON user_researchs
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_research_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_research_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Archive
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_archives_after_insert
-- AFTER INSERT ON user_archives
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_archive_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_archives_after_update
-- AFTER UPDATE ON user_archives
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_archive_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_archive_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Universe
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_universes_after_insert
-- AFTER INSERT ON user_universes
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_universe_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_universes_after_update
-- AFTER UPDATE ON user_universes
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_universe_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_universe_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HIIN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hiins_after_insert
-- AFTER INSERT ON user_hiins
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hiin_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hiins_after_update
-- AFTER UPDATE ON user_hiins
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hiin_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hiin_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User SSWN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_sswns_after_insert
-- AFTER INSERT ON user_sswns
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_sswn_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_sswns_after_update
-- AFTER UPDATE ON user_sswns
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_sswn_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_sswn_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HITN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hitns_after_insert
-- AFTER INSERT ON user_hitns
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hitn_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hitns_after_update
-- AFTER UPDATE ON user_hitns
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hitn_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hitn_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HIHN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hihns_after_insert
-- AFTER INSERT ON user_hihns
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hihn_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hihns_after_update
-- AFTER UPDATE ON user_hihns
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hihn_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hihn_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HIEN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hiens_after_insert
-- AFTER INSERT ON user_hiens
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hien_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hiens_after_update
-- AFTER UPDATE ON user_hiens
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hien_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hien_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HICA
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hicas_after_insert
-- AFTER INSERT ON user_hicas
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hica_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hicas_after_update
-- AFTER UPDATE ON user_hicas
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hica_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hica_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HIRN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hirns_after_insert
-- AFTER INSERT ON user_hirns
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hirn_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hirns_after_update
-- AFTER UPDATE ON user_hirns
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hirn_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hirn_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HIDC
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hidcs_after_insert
-- AFTER INSERT ON user_hidcs
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hidc_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hidcs_after_update
-- AFTER UPDATE ON user_hidcs
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hidc_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hidc_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HICB
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hicbs_after_insert
-- AFTER INSERT ON user_hicbs
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hicb_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hicbs_after_update
-- AFTER UPDATE ON user_hicbs
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hicb_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hicb_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User HISN
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_hisns_after_insert
-- AFTER INSERT ON user_hisns
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_hisn_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_hisns_after_update
-- AFTER UPDATE ON user_hisns
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_hisn_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_hisn_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Cosmic Imprint
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_cosmic_imprints_after_insert
-- AFTER INSERT ON user_cosmic_imprints
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_cosmic_imprint_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_cosmic_imprints_after_update
-- AFTER UPDATE ON user_cosmic_imprints
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_cosmic_imprint_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_cosmic_imprint_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Primordial Imprint
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_primordial_imprints_after_insert
-- AFTER INSERT ON user_primordial_imprints
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_primordial_imprint_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_primordial_imprints_after_update
-- AFTER UPDATE ON user_primordial_imprints
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_primordial_imprint_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_primordial_imprint_powers(OLD.user_id);
--     END IF;
-- END;


-- -- -------------------------------------------------------
-- -- User Path Of Lord Imprint
-- -- -------------------------------------------------------

-- CREATE TRIGGER trg_user_path_of_lord_imprints_after_insert
-- AFTER INSERT ON user_path_of_lord_imprints
-- FOR EACH ROW
-- BEGIN
--     CALL recalculate_user_path_of_lord_imprint_powers(NEW.user_id);
-- END;



-- CREATE TRIGGER trg_user_path_of_lord_imprints_after_update
-- AFTER UPDATE ON user_path_of_lord_imprints
-- FOR EACH ROW
-- BEGIN
--     -- Cập nhật cho user mới
--     CALL recalculate_user_path_of_lord_imprint_powers(NEW.user_id);
    
--     -- Nếu user_id bị thay đổi, tính toán lại cho user cũ
--     IF OLD.user_id <> NEW.user_id THEN
--         CALL recalculate_user_path_of_lord_imprint_powers(OLD.user_id);
--     END IF;
-- END;
