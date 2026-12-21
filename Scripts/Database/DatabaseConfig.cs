using System;
using MySqlConnector;

public static class DatabaseConfig
{
    private const string Host = "127.0.0.1";
    private const uint Port = 3306;
    private const string DatabaseName = "alpha";
    private const string UserName = "root";
    private const string PasswordVariable = "binh123456";

    public static string ConnectionString
    {
        get
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = Host,
                Port = Port,
                Database = DatabaseName,
                UserID = UserName,
                Password = PasswordVariable,
                AllowUserVariables = true,
                Pooling = true,
                MinimumPoolSize = 10,
                MaximumPoolSize = 150,
                ConnectionTimeout = 30,
                DefaultCommandTimeout = 300 // 5 phút cho file DDL lớn
            };

            return builder.ConnectionString;
        }
    }

}
