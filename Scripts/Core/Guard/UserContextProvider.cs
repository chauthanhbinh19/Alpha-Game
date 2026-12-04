using Game.Core.Service;

namespace Game.Core.Permissions
{
    public static class UserContextProvider
    {
        public static UserContext Current()
        {
            string userId = AuthService.GetUserId();
            User authenticatedUser = UserSession.AuthenticatedUser;
            bool hasCurrentUser = authenticatedUser != null
                && string.Equals(authenticatedUser.Id, userId, System.StringComparison.Ordinal);

            var context = new UserContext
            {
                UserId = userId,
                IsAuthenticated = AuthService.IsLoggedIn(),
                Role = hasCurrentUser && authenticatedUser.Role != null
                    ? authenticatedUser.Role.Name
                    : string.Empty,
                RoleLevel = hasCurrentUser && authenticatedUser.Role != null
                    ? authenticatedUser.Role.Level
                    : 0,
                HasResolvedRolePermissions = hasCurrentUser && authenticatedUser.PermissionsLoaded
            };

            if (hasCurrentUser)
                context.Permissions.UnionWith(authenticatedUser.EffectivePermissions);

            return context;
        }
    }
}