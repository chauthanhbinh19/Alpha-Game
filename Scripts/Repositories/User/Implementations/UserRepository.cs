using System.Collections.Generic;
using UnityEngine;
using System;
using System.Globalization;
using System.Threading.Tasks;
using MySqlConnector;

public class UserRepository : IUserRepository
{
    public async Task<User> GetUserByUsernameAsync(string username)
    {
        return await GetUserByQueryAsync(
            "SELECT * FROM users WHERE username = @value LIMIT 1",
            username,
            "GetUserByUsername");
    }

    public async Task<AuthResult> RegisterUserAsync(string username, string email, string password)
    {
        try
        {
            using (var connection = new MySqlConnection(DatabaseConfig.ConnectionString))
            {
                await connection.OpenAsync();

                const string checkSql = "SELECT username, email FROM users WHERE username = @username OR email = @email LIMIT 1";
                using (var checkCommand = new MySqlCommand(checkSql, connection))
                {
                    checkCommand.Parameters.AddWithValue("@username", username);
                    checkCommand.Parameters.AddWithValue("@email", email);

                    using (var reader = await checkCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            string existingUsername = reader.GetStringSafe("username");
                            string existingEmail = reader.GetStringSafe("email");

                            if (existingUsername.Equals(username, StringComparison.OrdinalIgnoreCase))
                            {
                                return new AuthResult
                                {
                                    Success = false,
                                    ErrorField = AppConstants.MainType.USERNAME,
                                    ErrorMessage = MessageConstants.USERNAME_ALREADY_EXIST,
                                    User = null
                                };
                            }

                            if (existingEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
                            {
                                return new AuthResult
                                {
                                    Success = false,
                                    ErrorField = AppConstants.MainType.EMAIL,
                                    ErrorMessage = MessageConstants.EMAIL_ALREADY_EXIST,
                                    User = null
                                };
                            }
                        }
                    }
                }

                string userId = Guid.NewGuid().ToString("N");
                const string insertSql = @"
                    INSERT INTO users (id, username, email, password, name, role_id)
                    SELECT @id, @username, @email, @password, @name, r.id
                    FROM roles r
                    WHERE r.name = @roleName AND r.scope = 'player'
                    LIMIT 1";

                using (var insertCommand = new MySqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.AddWithValue("@id", userId);
                    insertCommand.Parameters.AddWithValue("@username", username);
                    insertCommand.Parameters.AddWithValue("@email", email);
                    insertCommand.Parameters.AddWithValue("@password", password);
                    insertCommand.Parameters.AddWithValue("@name", "");
                    insertCommand.Parameters.AddWithValue("@roleName", Game.Core.Permissions.Roles.PLAYER);

                    int insertedRows = await insertCommand.ExecuteNonQueryAsync();
                    if (insertedRows != 1)
                    {
                        return new AuthResult
                        {
                            Success = false,
                            ErrorField = "",
                            ErrorMessage = "Không tìm thấy role người chơi mặc định trong cơ sở dữ liệu.",
                            User = null
                        };
                    }
                }

                User newUser = await GetUserByQueryAsync(
                    "SELECT * FROM users WHERE id = @value LIMIT 1",
                    userId,
                    "RegisterUser");

                if (newUser == null)
                {
                    return new AuthResult
                    {
                        Success = false,
                        ErrorField = "",
                        ErrorMessage = "Tạo tài khoản thành công nhưng không thể tải hồ sơ người dùng.",
                        User = null
                    };
                }

                Debug.Log($"User [{username}] registered successfully with ID: {userId}");
                return new AuthResult
                {
                    Success = true,
                    ErrorField = "",
                    ErrorMessage = "",
                    User = newUser
                };
            }
        }
        catch (MySqlException ex)
        {
            if (ex.Number == 1062)
            {
                if (ex.Message.IndexOf("username", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return new AuthResult
                    {
                        Success = false,
                        ErrorField = AppConstants.MainType.USERNAME,
                        ErrorMessage = MessageConstants.USERNAME_ALREADY_EXIST,
                        User = null
                    };
                }

                if (ex.Message.IndexOf("email", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return new AuthResult
                    {
                        Success = false,
                        ErrorField = AppConstants.MainType.EMAIL,
                        ErrorMessage = MessageConstants.EMAIL_ALREADY_EXIST,
                        User = null
                    };
                }
            }

            Debug.LogError($"[Register MySqlException]: {ex.Message}");
            return new AuthResult
            {
                Success = false,
                ErrorField = "",
                ErrorMessage = "Lỗi kết nối cơ sở dữ liệu!",
                User = null
            };
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Register Exception]: {ex.Message}");
            return new AuthResult
            {
                Success = false,
                ErrorField = "",
                ErrorMessage = "Lỗi hệ thống không xác định!",
                User = null
            };
        }
    }

    public async Task<User> SignInWithUsernameAndPasswordAsync(string username, string password)
    {
        return await GetUserByQueryAsync(
            "SELECT * FROM users WHERE username = @value LIMIT 1",
            username,
            "SignInWithUsernameAndPassword");
    }

    public async Task<User> SignInWithoutUsernameAndPasswordAsync(string userId)
    {
        if (string.IsNullOrEmpty(userId)) return null;
        return await GetUserByQueryAsync(
            "SELECT * FROM users WHERE id = @value LIMIT 1",
            userId,
            "SignInWithoutUsernameAndPassword");
    }

    public async Task<User> GetUserByIdAsync(string Id)
    {
        using (var connection = new MySqlConnection(DatabaseConfig.ConnectionString))
        {
            await connection.OpenAsync();
            User user;
            using (var command = new MySqlCommand("SELECT * FROM users WHERE id = @id LIMIT 1", connection))
            {
                command.Parameters.AddWithValue("@id", Id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (!await reader.ReadAsync())
                        return null;
                    user = MapUser(reader);
                }
            }

            await LoadRoleAndPermissionsAsync(connection, user);
            user.Power = await TeamsService.Create().GetTeamsPowerAsync(Id);

            const string currencySql = @"
                SELECT c.image, c.name, uc.currency_id, uc.quantity
                FROM user_currencies uc
                JOIN currencies c ON uc.currency_id = c.id
                WHERE uc.user_id = @userId";
            using (var currencyCommand = new MySqlCommand(currencySql, connection))
            {
                currencyCommand.Parameters.AddWithValue("@userId", user.Id);
                using (var reader = await currencyCommand.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        user.Currencies.Add(new Currencies
                        {
                            Id = reader.GetStringSafe("currency_id"),
                            Name = reader.GetStringSafe("name"),
                            Image = reader.GetStringSafe("image"),
                            Quantity = reader.GetIntSafe("quantity")
                        });
                    }
                }
            }

            return user;
        }
    }

    private async Task<User> GetUserByQueryAsync(string sql, string value, string operation)
    {
        try
        {
            using (var connection = new MySqlConnection(DatabaseConfig.ConnectionString))
            {
                await connection.OpenAsync();
                User user;
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@value", value);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (!await reader.ReadAsync())
                            return null;
                        user = MapUser(reader);
                    }
                }

                await LoadRoleAndPermissionsAsync(connection, user);
                return user;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[{operation} Exception]: {ex.Message}");
            return null;
        }
    }

    private static User MapUser(MySqlDataReader reader)
    {
        string status = reader.GetStringSafe("status");
        UserStatus parsedStatus;
        if (!Enum.TryParse(status, true, out parsedStatus))
            parsedStatus = UserStatus.Pending;

        return new User
        {
            Id = reader.GetStringSafe("id"),
            Email = reader.GetStringSafe("email"),
            Username = reader.GetStringSafe("username"),
            Password = reader.GetStringSafe("password"),
            Name = reader.GetStringSafe("name"),
            Level = reader.GetIntSafe("level"),
            Experience = reader.GetDoubleSafe("experience"),
            Vip = reader.GetIntSafe("vip"),
            Power = reader.GetDoubleSafe("power"),
            Birthdate = GetNullableDateTime(reader, "birthdate"),
            RoleId = reader.GetIntSafe("role_id"),
            Status = parsedStatus,
            LockedReason = GetNullableString(reader, "locked_reason"),
            LockedUntil = GetNullableDateTime(reader, "locked_until"),
            EmailVerifiedAt = GetNullableDateTime(reader, "email_verified_at"),
            PhoneVerifiedAt = GetNullableDateTime(reader, "phone_verified_at"),
            GoogleId = GetNullableString(reader, "google_id"),
            LastLoginAt = GetNullableDateTime(reader, "last_login_at"),
            LastLoginIp = GetNullableString(reader, "last_login_ip"),
            LikeCount = Convert.ToUInt64(reader["like_count"], CultureInfo.InvariantCulture),
            CreatedAt = GetDateTime(reader, "created_at"),
            UpdatedAt = GetDateTime(reader, "updated_at"),
            IsDeleted = reader.GetBoolSafe("is_deleted"),
            IsActive = reader.GetBoolSafe("is_active"),
            Image = "",
            Border = ""
        };
    }

    private static async Task LoadRoleAndPermissionsAsync(MySqlConnection connection, User user)
    {
        const string roleSql = @"
            SELECT id, name, display_name, description, scope, level, is_system, created_at, updated_at
            FROM roles
            WHERE id = @roleId
            LIMIT 1";
        using (var command = new MySqlCommand(roleSql, connection))
        {
            command.Parameters.AddWithValue("@roleId", user.RoleId);
            using (var reader = await command.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    return;

                string scope = reader.GetStringSafe("scope");
                user.Role = new Roles
                {
                    Id = reader.GetIntSafe("id"),
                    Name = reader.GetStringSafe("name"),
                    DisplayName = GetNullableString(reader, "display_name"),
                    Description = GetNullableString(reader, "description"),
                    Scope = string.Equals(scope, "admin", StringComparison.OrdinalIgnoreCase)
                        ? RoleScope.Admin
                        : RoleScope.Player,
                    Level = reader.GetIntSafe("level"),
                    IsSystem = reader.GetBoolSafe("is_system"),
                    CreatedAt = GetDateTime(reader, "created_at"),
                    UpdatedAt = GetDateTime(reader, "updated_at")
                };
            }
        }

        const string permissionsSql = @"
            SELECT
                rp.id AS role_permission_id,
                rp.role_id,
                rp.permission_id,
                rp.created_at AS role_permission_created_at,
                p.id AS permission_id_value,
                p.code,
                p.module,
                p.description AS permission_description,
                p.created_at AS permission_created_at,
                p.updated_at AS permission_updated_at
            FROM role_permissions rp
            INNER JOIN permissions p ON p.id = rp.permission_id
            WHERE rp.role_id = @roleId";
        using (var command = new MySqlCommand(permissionsSql, connection))
        {
            command.Parameters.AddWithValue("@roleId", user.RoleId);
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var permission = new Permission
                    {
                        Id = reader.GetIntSafe("permission_id_value"),
                        Code = reader.GetStringSafe("code"),
                        Module = reader.GetStringSafe("module"),
                        Description = GetNullableString(reader, "permission_description"),
                        CreatedAt = GetDateTime(reader, "permission_created_at"),
                        UpdatedAt = GetDateTime(reader, "permission_updated_at")
                    };
                    var rolePermission = new RolePermissions
                    {
                        Id = reader.GetIntSafe("role_permission_id"),
                        RoleId = reader.GetIntSafe("role_id"),
                        PermissionId = reader.GetIntSafe("permission_id"),
                        CreatedAt = GetDateTime(reader, "role_permission_created_at")
                    };

                    permission.RolePermissions.Add(rolePermission);
                    user.Role.Permissions.Add(permission);
                    user.Role.RolePermissions.Add(rolePermission);
                    user.EffectivePermissions.Add(permission.QualifiedCode);
                }
            }
        }

        user.PermissionsLoaded = true;
    }

    public async Task RecordSuccessfulLoginAsync(string userId)
    {
        using (var connection = new MySqlConnection(DatabaseConfig.ConnectionString))
        {
            await connection.OpenAsync();
            const string sql = "UPDATE users SET last_login_at = UTC_TIMESTAMP() WHERE id = @userId";
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    private static string GetNullableString(MySqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture);
    }

    private static DateTime? GetNullableDateTime(MySqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal)
            ? (DateTime?)null
            : Convert.ToDateTime(reader.GetValue(ordinal), CultureInfo.InvariantCulture);
    }

    private static DateTime GetDateTime(MySqlDataReader reader, string column)
    {
        DateTime? value = GetNullableDateTime(reader, column);
        return value ?? DateTime.MinValue;
    }

    public async Task UpdateUserNameAsync(string userId, string new_name)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync(); // mở kết nối async

                string updateSQL = "UPDATE Users SET name = @name WHERE id = @id";
                await using (var updateCommand = new MySqlCommand(updateSQL, connection))
                {
                    updateCommand.Parameters.AddWithValue("@name", new_name);
                    updateCommand.Parameters.AddWithValue("@id", userId);

                    await updateCommand.ExecuteNonQueryAsync(); // chạy selectSQL async
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
    public async Task UpdateUserPowerAsync(string userId, double power)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync(); // mở kết nối async

                string updateSQL = "UPDATE Users SET power = @power WHERE id = @id";
                await using (var updateCommand = new MySqlCommand(updateSQL, connection))
                {
                    updateCommand.Parameters.AddWithValue("@power", power);
                    updateCommand.Parameters.AddWithValue("@id", userId);

                    await updateCommand.ExecuteNonQueryAsync(); // chạy selectSQL async
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
    public async Task CreateUserCurrencyAsync(string userId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync(); // mở connection async

                string insertSQL = @"
                INSERT INTO user_currencies (
                    user_id,
                    currency_id,
                    quantity
                )
                SELECT
                    @userId,
                    c.id,
                    0
                FROM currencies c;";
                await using (var insertCommand = new MySqlCommand(insertSQL, connection))
                {
                    insertCommand.Parameters.AddWithValue("@userId", userId);

                    await insertCommand.ExecuteNonQueryAsync(); // insert async
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
    public async Task<bool> CheckNameExistsAsync(string name)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync(); // mở connection async

                string selectSQL = "SELECT COUNT(*) FROM users WHERE name = @name";
                await using (var selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@name", name);

                    object result = await selectCommand.ExecuteScalarAsync(); // chạy selectSQL async
                    int count = Convert.ToInt32(result);

                    return count > 0; // Nếu > 0 nghĩa là tồn tại Name
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error: " + ex.Message);
                return false;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
    public async Task<List<UserRankDTO>> GetTop100LeaderboardAsync()
    {
        var leaderboard = new List<UserRankDTO>();
        string connectionString = DatabaseConfig.ConnectionString;

        string sql = @"
        -- BƯỚC 1: Lấy Top 100 users có power cao nhất (Subquery nhẹ)
        WITH Top100Users AS (
            SELECT 
                DENSE_RANK() OVER (ORDER BY u.power DESC) AS `Rank`,
                u.id AS UserId, 
                u.name AS UserName,
                u.power AS Power
            FROM users u
            ORDER BY u.power DESC
            LIMIT 100
        )
        -- BƯỚC 2: Chỉ JOIN Avatar/Border cho đúng 100 người này
        SELECT 
            t.`Rank`,
            t.UserId,
            t.UserName,
            t.Power,
            a.image AS UserAvatar,
            b.image AS UserBorder
        FROM Top100Users t
        LEFT JOIN user_avatars ua ON t.UserId = ua.user_id AND ua.is_used = 1
        LEFT JOIN avatars a ON ua.avatar_id = a.id
        LEFT JOIN user_borders ub ON t.UserId = ub.user_id AND ub.is_used = 1
        LEFT JOIN borders b ON ub.border_id = b.id
        ORDER BY t.`Rank` ASC;";

        using (var connection = new MySqlConnection(connectionString))
        {
            await connection.OpenAsync();

            using (var command = new MySqlCommand(sql, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    leaderboard.Add(new UserRankDTO
                    {
                        Rank = reader.GetIntSafe("Rank"),
                        UserId = reader.GetStringSafe("UserId"),
                        UserName = reader.GetStringSafe("UserName"),
                        UserAvatar = reader.GetStringSafe("UserAvatar"),
                        UserBorder = reader.GetStringSafe("UserBorder"),
                        Power = reader.GetDoubleSafe("Power")
                    });
                }
            }
        }

        return leaderboard;
    }
    public async Task<UserRankDTO> GetUserRankAsync(string userId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        string sql = @"
        SELECT 
            (SELECT COUNT(DISTINCT power) + 1 FROM users WHERE power > u.power) AS `Rank`,
            u.id AS UserId,
            u.name AS UserName,
            u.power AS Power,
            a.image AS UserAvatar,
            b.image AS UserBorder
        FROM users u
        LEFT JOIN user_avatars ua ON u.id = ua.user_id AND ua.is_used = 1
        LEFT JOIN avatars a ON ua.avatar_id = a.id
        LEFT JOIN user_borders ub ON u.id = ub.user_id AND ub.is_used = 1
        LEFT JOIN borders b ON ub.border_id = b.id
        WHERE u.id = @UserId;";

        using (var connection = new MySqlConnection(connectionString))
        {
            await connection.OpenAsync();

            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new UserRankDTO
                        {
                            Rank = reader.GetIntSafe("Rank"),
                            UserId = reader.GetStringSafe("UserId"),
                            UserName = reader.GetStringSafe("UserName"),
                            UserAvatar = reader.GetStringSafe("UserAvatar"),
                            UserBorder = reader.GetStringSafe("UserBorder"),
                            Power = reader.GetDoubleSafe("Power")
                        };
                    }
                }
            }
        }

        return null; // Không tìm thấy user
    }
}
