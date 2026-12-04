using System;
using System.Globalization;
using MySqlConnector;

public static class DatabaseConfig
{
    private const string HostVariable = "DB_HOST";
    private const string PortVariable = "DB_PORT";
    private const string DatabaseVariable = "DB_NAME";
    private const string UserVariable = "DB_USER";
    private const string PasswordVariable = "DB_PASSWORD";

    private static string Host
    {
        get { return GetRequiredVariable(HostVariable); }
    }

    private static uint Port
    {
        get
        {
            string value = GetRequiredVariable(PortVariable);
            uint port;
            if (!uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out port)
                || port == 0
                || port > 65535)
            {
                throw new InvalidOperationException(
                    PortVariable + " must be a valid TCP port between 1 and 65535.");
            }

            return port;
        }
    }

    private static string DatabaseName
    {
        get { return GetRequiredVariable(DatabaseVariable); }
    }

    private static string UserName
    {
        get { return GetRequiredVariable(UserVariable); }
    }

    private static string Password
    {
        get
        {
            string value = Environment.GetEnvironmentVariable(PasswordVariable);
            if (value == null)
                throw new InvalidOperationException(
                    "Required environment variable " + PasswordVariable + " is not set.");

            return value;
        }
    }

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
                Password = Password,
                Pooling = true,
                MinimumPoolSize = 10,
                MaximumPoolSize = 150
            };

            return builder.ConnectionString;
        }
    }

    private static string GetRequiredVariable(string name)
    {
        string value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(
                "Required environment variable " + name + " is not set.");

        return value;
    }
}
