-- Trigger: after_user_insert_create_teams

DROP TRIGGER IF EXISTS `after_user_insert_create_teams`;

CREATE TRIGGER after_user_insert_create_teams
AFTER INSERT ON users
FOR EACH ROW
BEGIN
    DECLARE i INT DEFAULT 1;

    WHILE i <= 50 DO
        INSERT INTO teams (
            user_id,
            team_id,
            team_number,
            team_avatar,
            team_border,
            is_main
        )
        VALUES (
            NEW.id,
            i,
            i,
            'Team/Avatar/Team_Avatar_1',
            'Team/Border/Team_Border_1',
            IF(i = 1, TRUE, FALSE)
        );

        SET i = i + 1;
    END WHILE;
END;
