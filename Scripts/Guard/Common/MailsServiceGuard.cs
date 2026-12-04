using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MailsServiceGuard : IMailsService
{
    private readonly MailsService _inner;
    private readonly ServiceGuard _guard;

    public MailsServiceGuard(MailsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<bool> CreateMailAsync(Mails mail)
    {
        return _guard.RunAsync(
            "mails.create.createMailAsync",
            Perm.Of(Module.MAILS, Action.CREATE),
            () => _inner.CreateMailAsync(mail),
            null);
    }

    public Task<bool> UpdateMailAsync(Mails mail)
    {
        return _guard.RunAsync(
            "mails.update.updateMailAsync",
            Perm.Of(Module.MAILS, Action.UPDATE),
            () => _inner.UpdateMailAsync(mail),
            null);
    }

    public Task<bool> DeleteMailAsync(string mailId)
    {
        return _guard.RunAsync(
            "mails.delete.deleteMailAsync",
            Perm.Of(Module.MAILS, Action.DELETE),
            () => _inner.DeleteMailAsync(mailId),
            null);
    }

    public Task<bool> SendMailToUsersAsync(string mailId, List<string> userIds)
    {
        return _guard.RunAsync(
            "mails.update.sendMailToUsersAsync",
            Perm.Of(Module.MAILS, Action.UPDATE),
            () => _inner.SendMailToUsersAsync(mailId, userIds),
            null);
    }

    public Task<List<Mails>> GetMailTemplatesAsync(int page = 1, int pageSize = 20)
    {
        return _guard.RunAsync(
            "mails.view.getMailTemplatesAsync",
            Perm.Of(Module.MAILS, Action.VIEW),
            () => _inner.GetMailTemplatesAsync(page, pageSize),
            null);
    }

}
