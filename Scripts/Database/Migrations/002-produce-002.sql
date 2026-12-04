-- Procedure: sp_process_topup_multi_currency

DROP PROCEDURE IF EXISTS `sp_process_topup_multi_currency`;

CREATE PROCEDURE `sp_process_topup_multi_currency`(
    IN p_action_type VARCHAR(20),       -- 'DIRECT_BUY', 'CREATE_PENDING', 'FULFILL'
    IN p_transaction_id VARCHAR(128),  -- Mã đơn hàng nội bộ
    IN p_provider_tx_id VARCHAR(128),   -- Mã giao dịch từ VNPAY/MoMo/Google (Truyền NULL nếu không có)
    IN p_player_id VARCHAR(32),
    IN p_package_id VARCHAR(64),
    IN p_provider VARCHAR(32),          -- 'GOOGLE_PLAY', 'APP_STORE', 'VNPAY', 'MOMO'
    IN p_charged_amount DECIMAL(18,2),
    IN p_charged_currency VARCHAR(10),
    OUT p_result_code INT
)
sp_main: BEGIN
    DECLARE v_reward_currency VARCHAR(32);
    DECLARE v_reward_amount BIGINT;
    DECLARE v_usd_price DECIMAL(10,2);
    DECLARE v_exchange_rate DECIMAL(12,6) DEFAULT 1.000000;
    DECLARE v_current_status VARCHAR(16);
    DECLARE v_expected_amount DECIMAL(18,2);

    DECLARE EXIT HANDLER FOR SQLEXCEPTION 
    BEGIN
        ROLLBACK;
        SET p_result_code = 99;
    END;

    -- Lấy thông tin gói nạp (Dành cho DIRECT_BUY và CREATE_PENDING)
    IF p_action_type IN ('DIRECT_BUY', 'CREATE_PENDING') THEN
        SELECT `reward_currency_id`, `reward_amount`, `price_usd` 
        INTO v_reward_currency, v_reward_amount, v_usd_price
        FROM `shop_packages` 
        WHERE `package_id` = p_package_id AND `is_active` = 1;

        IF v_reward_currency IS NULL THEN
            SET p_result_code = 1; -- Package không tồn tại hoặc inactive
            LEAVE sp_main;
        END IF;

        IF v_usd_price > 0 AND p_charged_amount > 0 THEN
            SET v_exchange_rate = p_charged_amount / v_usd_price;
        END IF;
    END IF;

    START TRANSACTION;

    -- =========================================================================
    -- TRƯỜNG HỢP 1: DIRECT_BUY (Nạp trực tiếp nhận ngay - IAP / Admin Test)
    -- =========================================================================
    IF p_action_type = 'DIRECT_BUY' THEN
        -- Check Idempotency
        SELECT `status` INTO v_current_status 
        FROM `payment_transactions` 
        WHERE `transaction_id` = p_transaction_id FOR UPDATE;

        IF v_current_status = 'SUCCESS' THEN
            ROLLBACK;
            SET p_result_code = 2; -- Đã xử lý trước đó
            LEAVE sp_main;
        END IF;

        -- Ghi vết giao dịch SUCCESS
        INSERT INTO `payment_transactions` (
            `transaction_id`, `provider_tx_id`, `player_id`, `package_id`, 
            `package_price_usd`, `charged_amount`, `charged_currency`, `exchange_rate`,
            `currency_type`, `currency_amount_granted`, `status`, `provider`, `completed_at`
        ) VALUES (
            p_transaction_id, p_provider_tx_id, p_player_id, p_package_id, 
            v_usd_price, p_charged_amount, p_charged_currency, v_exchange_rate,
            v_reward_currency, v_reward_amount, 'SUCCESS', p_provider, NOW()
        ) ON DUPLICATE KEY UPDATE 
            `status` = 'SUCCESS', 
            `provider_tx_id` = IFNULL(p_provider_tx_id, `provider_tx_id`),
            `completed_at` = NOW();

        -- Cộng tiền cho User
        INSERT INTO `user_currencies` (
            `user_id`, `currency_id`, `quantity`, `is_deleted`, `is_active`
        ) VALUES (
            p_player_id, v_reward_currency, v_reward_amount, FALSE, TRUE
        ) ON DUPLICATE KEY UPDATE 
            `quantity` = `user_currencies`.`quantity` + v_reward_amount,
            `is_active` = TRUE,
            `updated_at` = CURRENT_TIMESTAMP;

        COMMIT;
        SET p_result_code = 0;
        LEAVE sp_main;
    END IF;

    -- =========================================================================
    -- TRƯỜNG HỢP 2: CREATE_PENDING (Khởi tạo hóa đơn chờ chuyển khoản/quét QR)
    -- =========================================================================
    IF p_action_type = 'CREATE_PENDING' THEN
        INSERT INTO `payment_transactions` (
            `transaction_id`, `provider_tx_id`, `player_id`, `package_id`, 
            `package_price_usd`, `charged_amount`, `charged_currency`, `exchange_rate`,
            `currency_type`, `currency_amount_granted`, `status`, `provider`, `created_at`
        ) VALUES (
            p_transaction_id, p_provider_tx_id, p_player_id, p_package_id, 
            v_usd_price, p_charged_amount, p_charged_currency, v_exchange_rate,
            v_reward_currency, v_reward_amount, 'PENDING', p_provider, NOW()
        );

        COMMIT;
        SET p_result_code = 0;
        LEAVE sp_main;
    END IF;

    -- =========================================================================
    -- TRƯỜNG HỢP 3: FULFILL (Webhook gọi khi nhận tiền từ VNPAY/MoMo)
    -- =========================================================================
    IF p_action_type = 'FULFILL' THEN
        SELECT `player_id`, `currency_type`, `currency_amount_granted`, `charged_amount`, `status`
        INTO p_player_id, v_reward_currency, v_reward_amount, v_expected_amount, v_current_status
        FROM `payment_transactions`
        WHERE `transaction_id` = p_transaction_id FOR UPDATE;

        IF p_player_id IS NULL THEN
            ROLLBACK;
            SET p_result_code = 3; -- Không tìm thấy giao dịch PENDING
            LEAVE sp_main;
        END IF;

        IF v_current_status = 'SUCCESS' THEN
            ROLLBACK;
            SET p_result_code = 2; -- Đã duyệt trước đó rồi
            LEAVE sp_main;
        END IF;

        -- Kiểm tra số tiền nhận về có khớp đơn không
        IF p_charged_amount < v_expected_amount THEN
            UPDATE `payment_transactions` 
            SET `status` = 'FAILED', `provider_tx_id` = p_provider_tx_id 
            WHERE `transaction_id` = p_transaction_id;
            
            COMMIT;
            SET p_result_code = 4; -- Số tiền thanh toán không đủ
            LEAVE sp_main;
        END IF;

        -- Cập nhật đơn SUCCESS
        UPDATE `payment_transactions` 
        SET `status` = 'SUCCESS', 
            `provider_tx_id` = IFNULL(p_provider_tx_id, `provider_tx_id`),
            `completed_at` = NOW()
        WHERE `transaction_id` = p_transaction_id;

        -- Cộng tiền cho User
        INSERT INTO `user_currencies` (
            `user_id`, `currency_id`, `quantity`, `is_deleted`, `is_active`
        ) VALUES (
            p_player_id, v_reward_currency, v_reward_amount, FALSE, TRUE
        ) ON DUPLICATE KEY UPDATE 
            `quantity` = `user_currencies`.`quantity` + v_reward_amount,
            `is_active` = TRUE,
            `updated_at` = CURRENT_TIMESTAMP;

        COMMIT;
        SET p_result_code = 0;
        LEAVE sp_main;
    END IF;

    -- Trường hợp p_action_type truyền vào không hợp lệ
    ROLLBACK;
    SET p_result_code = 98;
END;
