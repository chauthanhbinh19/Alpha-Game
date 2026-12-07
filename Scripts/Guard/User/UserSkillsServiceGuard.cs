using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserSkillsServiceGuard : IUserSkillsService
{
    private readonly UserSkillsService _inner;
    private readonly ServiceGuard _guard;

    public UserSkillsServiceGuard(UserSkillsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Skills>> GetUserSkillsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserSkillsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserSkillsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserSkillsCountAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserSkillsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSkillAsync(string userId, Skills skill)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertOrUpdateUserSkillAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSkillAsync(userId, skill),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSkillsBatchAsync(string userId, List<Skills> skills)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertOrUpdateUserSkillsBatchAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSkillsBatchAsync(userId, skills),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSkillLevelAsync(string userId, Skills skill, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.updateUserSkillLevelAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.UpdateUserSkillLevelAsync(userId, skill, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSkillStarAsync(string userId, Skills skill)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.updateUserSkillStarAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.UpdateUserSkillStarAsync(userId, skill),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSkillQuantityAsync(string userId, Skills skill, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.updateUserSkillQuantityAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.UpdateUserSkillQuantityAsync(userId, skill, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSkillAffinityAsync(string userId, Skills skill, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.updateUserSkillAffinityAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.UpdateUserSkillAffinityAsync(userId, skill, totalDeductions),
            null);
    }

    public Task<Skills> GetUserSkillsByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserSkillsByIdAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserSkillsByIdAsync(userId, Id),
            null);
    }

    public Task<Skills> SumPowerUserSkillsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.sumPowerUserSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.SumPowerUserSkillsAsync(userId),
            null);
    }

    public Task<List<Skills>> GetUserCardHeroesSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardHeroesSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardHeroesSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardCaptainsSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardCaptainsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardCaptainsSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardColonelsSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardColonelsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardColonelsSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardGeneralsSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardGeneralsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardGeneralsSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardAdmiralsSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardAdmiralsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardMilitariesSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardMilitariesSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardMilitariesSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardMonstersSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardMonstersSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardMonstersSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardSpellsSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardSpellsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardSpellsSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardSoldiersSkillsAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardSoldiersSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardSoldiersSkillsAsync(userId, cardId),
            null);
    }

    public Task<List<Skills>> GetUserCardHeroesSkillsAsync(string userId, List<string> cardHeroIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardHeroesSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardHeroesSkillsAsync(userId, cardHeroIds),
            null);
    }

    public Task<List<Skills>> GetUserCardCaptainsSkillsAsync(string userId, List<string> cardCaptainIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardCaptainsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardCaptainsSkillsAsync(userId, cardCaptainIds),
            null);
    }

    public Task<List<Skills>> GetUserCardColonelsSkillsAsync(string userId, List<string> cardColonelIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardColonelsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardColonelsSkillsAsync(userId, cardColonelIds),
            null);
    }

    public Task<List<Skills>> GetUserCardGeneralsSkillsAsync(string userId, List<string> cardGeneralIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardGeneralsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardGeneralsSkillsAsync(userId, cardGeneralIds),
            null);
    }

    public Task<List<Skills>> GetUserCardAdmiralsSkillsAsync(string userId, List<string> cardAdmiralIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardAdmiralsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsSkillsAsync(userId, cardAdmiralIds),
            null);
    }

    public Task<List<Skills>> GetUserCardMilitariesSkillsAsync(string userId, List<string> cardMilitaryIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardMilitariesSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardMilitariesSkillsAsync(userId, cardMilitaryIds),
            null);
    }

    public Task<List<Skills>> GetUserCardMonstersSkillsAsync(string userId, List<string> cardMonsterIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardMonstersSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardMonstersSkillsAsync(userId, cardMonsterIds),
            null);
    }

    public Task<List<Skills>> GetUserCardSpellsSkillsAsync(string userId, List<string> cardSpellIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardSpellsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardSpellsSkillsAsync(userId, cardSpellIds),
            null);
    }

    public Task<List<Skills>> GetUserCardSoldiersSkillsAsync(string userId, List<string> cardSoldierIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardSoldiersSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardSoldiersSkillsAsync(userId, cardSoldierIds),
            null);
    }

    public Task<List<Skills>> GetUserSkillsWithCardsAsync(string userId,
        List<string> heroIds,
        List<string> captainIds,
        List<string> colonelIds,
        List<string> generalIds,
        List<string> admiralIds,
        List<string> monsterIds,
        List<string> militaryIds,
        List<string> spellIds,
        List<string> soldierIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserSkillsWithCardsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserSkillsWithCardsAsync(userId, heroIds, captainIds, colonelIds, generalIds, admiralIds, monsterIds, militaryIds, spellIds, soldierIds),
            null);
    }

    public Task<List<Skills>> GetUserCardsSkillsAsync(string userId, List<string> allCardIds)
    {
        return _guard.RunForUserAsync(
            "user_skills.view.getUserCardsSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.VIEW),
            () => _inner.GetUserCardsSkillsAsync(userId, allCardIds),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardHeroSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardHeroSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardHeroSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardCaptainSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardCaptainSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardCaptainSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardColonelSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardColonelSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardColonelSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardGeneralSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardGeneralSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardGeneralSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardAdmiralSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardAdmiralSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardAdmiralSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardMilitarySkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardMilitarySkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardMilitarySkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardMonsterSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardMonsterSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardMonsterSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardSpellSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardSpellSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardSpellSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserCardSoldierSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.create.insertUserCardSoldierSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.CREATE),
            () => _inner.InsertUserCardSoldierSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardHeroSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardHeroSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardHeroSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardCaptainSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardCaptainSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardCaptainSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardColonelSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardColonelSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardColonelSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardGeneralSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardGeneralSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardGeneralSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardAdmiralSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardAdmiralSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardAdmiralSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardMonsterSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardMonsterSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardMonsterSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardMilitarySkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardMilitarySkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardMilitarySkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardSpellSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardSpellSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardSpellSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteUserCardSoldierSkillsAsync(string userId, string cardId, string skillId, int position)
    {
        return _guard.RunForUserAsync(
            "user_skills.delete.deleteUserCardSoldierSkillsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.DELETE),
            () => _inner.DeleteUserCardSoldierSkillsAsync(userId, cardId, skillId, position),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardHeroesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardHeroesAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardHeroesAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardCaptainsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardCaptainsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardCaptainsAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardColonelsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardColonelsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardColonelsAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardGeneralsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardGeneralsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardGeneralsAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardAdmiralsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardAdmiralsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardAdmiralsAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardMonstersAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardMonstersAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardMonstersAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardMilitariesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardMilitariesAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardMilitariesAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardSoldiersAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardSoldiersAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardSoldiersAsync(userId),
            null);
    }

    public Task<int> AssignRandomSkillsToUserCardSpellsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_skills.update.assignRandomSkillsToUserCardSpellsAsync",
            userId,
            Perm.Of(Module.USER_SKILLS, Action.UPDATE),
            () => _inner.AssignRandomSkillsToUserCardSpellsAsync(userId),
            null);
    }

}
