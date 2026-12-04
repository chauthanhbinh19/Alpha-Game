using System;

public static class UserSession
{
    private static string currentUserId = string.Empty;
    private static string currentUserName = string.Empty;
    private static int currentUserLevel;
    private static string currentUserAvatar = string.Empty;
    private static string currentUserBorder = string.Empty;
    private static double currentUserPower;

    public static User AuthenticatedUser { get; private set; }

    public static string CurrentUserId
    {
        get { return currentUserId; }
        set { SetUserId(value); }
    }

    public static string CurrentUserName
    {
        get { return AuthenticatedUser != null ? AuthenticatedUser.Name : currentUserName; }
        set
        {
            currentUserName = value ?? string.Empty;
            if (AuthenticatedUser != null)
                AuthenticatedUser.Name = currentUserName;
        }
    }

    public static int CurrentUserLevel
    {
        get { return AuthenticatedUser != null ? AuthenticatedUser.Level : currentUserLevel; }
        set
        {
            currentUserLevel = value;
            if (AuthenticatedUser != null)
                AuthenticatedUser.Level = value;
        }
    }

    public static string CurrentUserAvatar
    {
        get { return AuthenticatedUser != null ? AuthenticatedUser.Image : currentUserAvatar; }
        set
        {
            currentUserAvatar = value ?? string.Empty;
            if (AuthenticatedUser != null)
                AuthenticatedUser.Image = currentUserAvatar;
        }
    }

    public static string CurrentUserBorder
    {
        get { return AuthenticatedUser != null ? AuthenticatedUser.Border : currentUserBorder; }
        set
        {
            currentUserBorder = value ?? string.Empty;
            if (AuthenticatedUser != null)
                AuthenticatedUser.Border = currentUserBorder;
        }
    }

    public static double CurrentUserPower
    {
        get { return AuthenticatedUser != null ? AuthenticatedUser.Power : currentUserPower; }
        set
        {
            currentUserPower = value;
            if (AuthenticatedUser != null)
                AuthenticatedUser.Power = value;
        }
    }

    public static void SetAuthenticatedUser(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        if (string.IsNullOrWhiteSpace(user.Id))
            throw new ArgumentException("The authenticated user must have an ID.", nameof(user));

        AuthenticatedUser = user;
        currentUserId = user.Id;
        currentUserName = user.Name ?? string.Empty;
        currentUserLevel = user.Level;
        currentUserAvatar = user.Image ?? string.Empty;
        currentUserBorder = user.Border ?? string.Empty;
        currentUserPower = user.Power;
    }

    public static void SetUserId(string userId)
    {
        string normalizedUserId = userId ?? string.Empty;
        if (string.Equals(currentUserId, normalizedUserId, StringComparison.Ordinal))
            return;

        AuthenticatedUser = null;
        ClearProfile();
        currentUserId = normalizedUserId;
    }

    public static void UpdateCurrentUserName(string userId, string name)
    {
        if (IsCurrentUser(userId))
            CurrentUserName = name;
    }

    public static void UpdateCurrentUserPower(string userId, double power)
    {
        if (IsCurrentUser(userId))
            CurrentUserPower = power;
    }

    public static void Clear()
    {
        AuthenticatedUser = null;
        currentUserId = string.Empty;
        ClearProfile();
    }

    private static bool IsCurrentUser(string userId)
    {
        return !string.IsNullOrWhiteSpace(userId)
            && string.Equals(currentUserId, userId, StringComparison.Ordinal);
    }

    private static void ClearProfile()
    {
        currentUserName = string.Empty;
        currentUserLevel = 0;
        currentUserAvatar = string.Empty;
        currentUserBorder = string.Empty;
        currentUserPower = 0;
    }
}
