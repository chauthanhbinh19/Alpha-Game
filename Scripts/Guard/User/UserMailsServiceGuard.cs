using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserMailsServiceGuard : IUserMailsService
{
    private readonly UserMailsService _inner;
    private readonly ServiceGuard _guard;

    public UserMailsServiceGuard(UserMailsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Mails>> GetUserInboxAsync(string userId, string type = null, int page = 1, int pageSize = 20)
    {
        return _guard.RunForUserAsync(
            "user_mails.view.getUserInboxAsync",
            userId,
            Perm.Of(Module.USER_MAILS, Action.VIEW),
            () => _inner.GetUserInboxAsync(userId, type, page, pageSize),
            null);
    }

    public Task<int> GetUnreadMailCountAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_mails.view.getUnreadMailCountAsync",
            userId,
            Perm.Of(Module.USER_MAILS, Action.VIEW),
            () => _inner.GetUnreadMailCountAsync(userId),
            null);
    }

    public Task<bool> MarkAsReadAsync(string userId, string mailId)
    {
        return _guard.RunForUserAsync(
            "user_mails.update.markAsReadAsync",
            userId,
            Perm.Of(Module.USER_MAILS, Action.UPDATE),
            () => _inner.MarkAsReadAsync(userId, mailId),
            null);
    }

    public Task<int> MarkAllAsReadAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_mails.update.markAllAsReadAsync",
            userId,
            Perm.Of(Module.USER_MAILS, Action.UPDATE),
            () => _inner.MarkAllAsReadAsync(userId),
            null);
    }

    public Task<bool> MarkAsClaimedAsync(string userId, string mailId)
    {
        return _guard.RunForUserAsync(
            "user_mails.update.markAsClaimedAsync",
            userId,
            Perm.Of(Module.USER_MAILS, Action.UPDATE),
            () => _inner.MarkAsClaimedAsync(userId, mailId),
            null);
    }

    public Task<bool> SoftDeleteAsync(string userId, string mailId)
    {
        return _guard.RunForUserAsync(
            "user_mails.update.softDeleteAsync",
            userId,
            Perm.Of(Module.USER_MAILS, Action.UPDATE),
            () => _inner.SoftDeleteAsync(userId, mailId),
            null);
    }

}
