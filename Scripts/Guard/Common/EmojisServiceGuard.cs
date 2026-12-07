using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class EmojisServiceGuard : IEmojisService
{
    private readonly EmojisService _inner;
    private readonly ServiceGuard _guard;

    public EmojisServiceGuard(EmojisService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueEmojisIdAsync()
    {
        return _guard.RunAsync(
            "emojis.view.getUniqueEmojisIdAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetUniqueEmojisIdAsync(),
            null);
    }

    public Task<List<Emojis>> GetEmojisAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "emojis.view.getEmojisAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojisAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Emojis>> GetEmojisSimpleAsync()
    {
        return _guard.RunAsync(
            "emojis.view.getEmojisSimpleAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojisSimpleAsync(),
            null);
    }

    public Task<List<Emojis>> GetEmojisWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "emojis.view.getEmojisWithoutLimitAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojisWithoutLimitAsync(),
            null);
    }

    public Task<int> GetEmojisCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "emojis.view.getEmojisCountAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojisCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertEmojiAsync(EmojiCreateDTO dto)
    {
        return _guard.RunAsync(
            "emojis.create.insertEmojiAsync",
            Perm.Of(Module.EMOJIS, Action.CREATE),
            () => _inner.InsertEmojiAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateEmojiAsync(EmojiUpdateDTO dto)
    {
        return _guard.RunAsync(
            "emojis.update.updateEmojiAsync",
            Perm.Of(Module.EMOJIS, Action.UPDATE),
            () => _inner.UpdateEmojiAsync(dto),
            dto);
    }

    public Task<bool> IsEmojiDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "emojis.view.isEmojiDeletedOrInactiveAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.IsEmojiDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Emojis>> GetEmojisWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "emojis.view.getEmojisWithPriceAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojisWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetEmojisWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "emojis.view.getEmojisWithPriceCountAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojisWithPriceCountAsync(),
            null);
    }

    public Task<Emojis> GetEmojiByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "emojis.view.getEmojiByIdAsync",
            Perm.Of(Module.EMOJIS, Action.VIEW),
            () => _inner.GetEmojiByIdAsync(Id),
            null);
    }

    public Task<Emojis> SumPowerEmojisPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "emojis.view.sumPowerEmojisPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerEmojisPercentAsync(userId),
            null);
    }

}
