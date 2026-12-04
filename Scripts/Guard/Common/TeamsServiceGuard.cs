using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using Game.Core;
using Game.Core.Permissions;

public sealed class TeamsServiceGuard : ITeamsService
{
    private readonly TeamsService _inner;
    private readonly ServiceGuard _guard;

    public TeamsServiceGuard(TeamsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Teams>> GetUserTeamsAsync(string user_id)
    {
        return _guard.RunForUserAsync(
            "teams.view.getUserTeamsAsync",
            user_id,
            Perm.Of(Module.TEAMS, Action.VIEW),
            () => _inner.GetUserTeamsAsync(user_id),
            null);
    }

    public Task<bool> InsertUserTeamsAsync(string user_id, int team_number)
    {
        return _guard.RunForUserAsync(
            "teams.create.insertUserTeamsAsync",
            user_id,
            Perm.Of(Module.TEAMS, Action.CREATE),
            () => _inner.InsertUserTeamsAsync(user_id, team_number),
            null);
    }

    public async Task InitializeCardAsync(string userId)
    {
        await _guard.RunForUserAsync<bool>(
            "teams.update.initializeCardAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            async () => { await _inner.InitializeCardAsync(userId); return true; },
            null);
    }

    public void RecalculateTeamStats()
    {
        _guard.RunSync(
            "teams.update.recalculateTeamStats",
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.RecalculateTeamStats(),
            null);
    }

    public Task<double> GetTeamsPowerAsync(string user_id)
    {
        return _guard.RunForUserAsync(
            "teams.view.getTeamsPowerAsync",
            user_id,
            Perm.Of(Module.TEAMS, Action.VIEW),
            () => _inner.GetTeamsPowerAsync(user_id),
            null);
    }

    public Task<List<TeamEmblems>> GetUserTeamEmblemsAsync(string user_id, string team_id, int position, string cardType)
    {
        return _guard.RunForUserAsync(
            "teams.view.getUserTeamEmblemsAsync",
            user_id,
            Perm.Of(Module.TEAMS, Action.VIEW),
            () => _inner.GetUserTeamEmblemsAsync(user_id, team_id, position, cardType),
            null);
    }

    public Task<List<Objects>> GetUserObjectsInTeamAsync(string userId, UserStatsContextDTO context = null)
    {
        return _guard.RunForUserAsync(
            "teams.view.getUserObjectsInTeamAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.VIEW),
            () => _inner.GetUserObjectsInTeamAsync(userId, context),
            context);
    }

    public Task<bool> InsertUserTeamEmblemsAsync(string user_id, string teamId, int position, EmblemDTO emblemDTO)
    {
        return _guard.RunForUserAsync(
            "teams.create.insertUserTeamEmblemsAsync",
            user_id,
            Perm.Of(Module.TEAMS, Action.CREATE),
            () => _inner.InsertUserTeamEmblemsAsync(user_id, teamId, position, emblemDTO),
            emblemDTO);
    }

    public Task<bool> DeleteUserTeamEmblemsAsync(string user_id, string teamId, int position, string cardType)
    {
        return _guard.RunForUserAsync(
            "teams.delete.deleteUserTeamEmblemsAsync",
            user_id,
            Perm.Of(Module.TEAMS, Action.DELETE),
            () => _inner.DeleteUserTeamEmblemsAsync(user_id, teamId, position, cardType),
            null);
    }

    public Task<bool> UpdateUserCardHeroesTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardHeroesTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardHeroesTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardCaptainsTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardCaptainsTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardCaptainsTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardColonelsTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardColonelsTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardColonelsTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardGeneralsTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardGeneralsTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardGeneralsTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardAdmiralsTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardAdmiralsTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardAdmiralsTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardMonstersTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardMonstersTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardMonstersTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardMilitariesTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardMilitariesTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardMilitariesTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardSoldiersTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardSoldiersTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardSoldiersTeamPositionsAsync(userId),
            null);
    }

    public Task<bool> UpdateUserCardSpellsTeamPositionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "teams.update.updateUserCardSpellsTeamPositionsAsync",
            userId,
            Perm.Of(Module.TEAMS, Action.UPDATE),
            () => _inner.UpdateUserCardSpellsTeamPositionsAsync(userId),
            null);
    }

}
