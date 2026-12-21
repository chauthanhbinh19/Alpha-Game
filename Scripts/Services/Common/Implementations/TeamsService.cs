using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySqlConnector;

public class TeamsService : ITeamsService
{
    private readonly ITeamsRepository _teamsRepository;

    public TeamsService(ITeamsRepository teamsRepository)
    {
        _teamsRepository = teamsRepository;
    }

    public static ITeamsService Create() => ServiceContainer.GetService<ITeamsService>();

    public async Task<List<Teams>> GetUserTeamsAsync(string userId)
        => await _teamsRepository.GetUserTeamsAsync(userId);

    public async Task<bool> InsertUserTeamsAsync(string userId, int team_number)
        => await _teamsRepository.InsertUserTeamsAsync(userId, team_number);

    // public int GetMaxTeamId(MySqlConnection connection)
    //     => _teamsRepository.GetMaxTeamId(connection);
    /// <summary>
    /// Chỉ gọi lúc vào game hoặc khi user thay đổi thành viên trong đội hình (Thêm/Xóa Card)
    /// </summary>
    public async Task InitializeCardAsync(string userId)
    {
        // 1. Khởi tạo song song 9 Task lấy dữ liệu từ DB
        var heroesTask = UserCardHeroesService.Create().GetUserCardHeroesInTeamAsync(userId);
        var captainsTask = UserCardCaptainsService.Create().GetUserCardCaptainsInTeamAsync(userId);
        var colonelsTask = UserCardColonelsService.Create().GetUserCardColonelsInTeamAsync(userId);
        var generalsTask = UserCardGeneralsService.Create().GetUserCardGeneralsInTeamAsync(userId);
        var admiralsTask = UserCardAdmiralsService.Create().GetUserCardAdmiralsInTeamAsync(userId);
        var monstersTask = UserCardMonstersService.Create().GetUserCardMonstersInTeamAsync(userId);
        var militariesTask = UserCardMilitariesService.Create().GetUserCardMilitariesInTeamAsync(userId);
        var soldiersTask = UserCardSoldiersService.Create().GetUserCardSoldiersInTeamAsync(userId);
        var spellsTask = UserCardSpellsService.Create().GetUserCardSpellsInTeamAsync(userId);

        await Task.WhenAll(
            heroesTask, captainsTask, colonelsTask,
            generalsTask, admiralsTask, monstersTask,
            militariesTask, soldiersTask, spellsTask
        );

        // 2. Gán dữ liệu thô vào User
        UserGameDataCache.BaseCardHeroes = heroesTask.Result;
        UserGameDataCache.BaseCardCaptains = captainsTask.Result;
        UserGameDataCache.BaseCardColonels = colonelsTask.Result;
        UserGameDataCache.BaseCardGenerals = generalsTask.Result;
        UserGameDataCache.BaseCardAdmirals = admiralsTask.Result;
        UserGameDataCache.BaseCardMonsters = monstersTask.Result;
        UserGameDataCache.BaseCardMilitaries = militariesTask.Result;
        UserGameDataCache.BaseCardSoldiers = soldiersTask.Result;
        UserGameDataCache.BaseCardSpells = spellsTask.Result;

        // 3. Chạy tính toán lực chiến thẻ bài ngay lần đầu
        RecalculateTeamStats();
    }

    /// <summary>
    /// Chạy hoàn toàn trên RAM mỗi khi UserGameDataCache.UserPower thay đổi (Không gọi DB)
    /// </summary>
    public void RecalculateTeamStats()
    {
        TotalBuffs totalBuffs = new TotalBuffs();
        totalBuffs.AddBuff(UserGameDataCache.UserPower);

        UserGameDataCache.CardHeroes = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardHeroes, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardCaptains = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardCaptains, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardColonels = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardColonels, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardGenerals = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardGenerals, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardAdmirals = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardAdmirals, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardMonsters = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardMonsters, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardMilitaries = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardMilitaries, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardSoldiers = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardSoldiers, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
        UserGameDataCache.CardSpells = EvaluateAndApplyBuffs(UserGameDataCache.BaseCardSpells, c => { c.ApplyTotalBuffs(totalBuffs); c.RecalculatePower(); });
    }

    private List<T> EvaluateAndApplyBuffs<T>(List<T> cards, Action<T> applyBuffAndRecalculate) where T : IStats
    {
        if (cards == null || cards.Count == 0) return cards;

        cards = PowerEvaluatorHelper.EvaluatePower(cards);

        foreach (var card in cards)
        {
            if (card == null) continue;
            applyBuffAndRecalculate(card);
            card.EvaluatePower();
        }

        return cards;
    }

    public async Task<double> GetTeamsPowerAsync(string userId)
    {
        double totalPower = 0;

        totalPower += UserGameDataCache.CardAdmirals?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardCaptains?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardColonels?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardGenerals?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardHeroes?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardMilitaries?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardMonsters?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardSoldiers?.Sum(c => c.Power) ?? 0;
        totalPower += UserGameDataCache.CardSpells?.Sum(c => c.Power) ?? 0;

        // Chỉ ghi DB khi tổng lực chiến thực sự thay đổi
        if (Math.Abs(UserSession.CurrentUserPower - totalPower) > 0.0001)
        {
            UserSession.CurrentUserPower = totalPower;
            await UserService.Create().UpdateUserPowerAsync(userId, totalPower);
        }

        return totalPower;
    }

    public Task<List<TeamEmblems>> GetUserTeamEmblemsAsync(string userId, string teamId, int position, string cardType)
    {
        return _teamsRepository.GetUserTeamEmblemsAsync(userId, teamId, position, cardType);
    }

    public async Task<List<Objects>> GetUserObjectsInTeamAsync(string userId, UserStatsContextDTO context = null)
    {
        var result = await _teamsRepository.GetUserObjectsInTeamAsync(userId);

        TotalBuffs totalBuffs = new TotalBuffs();
        totalBuffs.AddBuff(context.UserPowersData);
        totalBuffs.AddBuff(context.PowerManagerData);

        result = PowerEvaluatorHelper.EvaluatePower(result);

        foreach (var card in result)
        {
            if (card == null) continue; // Phòng hờ phần tử trong result bị null

            // Áp dụng tổng buff (Flat + % Base stats)
            card.ApplyTotalBuffs(totalBuffs);
            card.EvaluatePower();
            // Gán Skills an toàn, tránh tạo List thừa
            // card.Skills = skillsLookup.Contains(card.Id)
            //     ? skillsLookup[card.Id].ToList()
            //     : new List<Skills>();

            // Tính toán lại tổng lực chiến (Sau khi đã có đầy đủ chỉ số và Skills)
            card.RecalculatePower();
        }

        return result;
    }

    public Task<bool> InsertUserTeamEmblemsAsync(string userId, string teamId, int position, EmblemDTO emblemDTO)
    {
        return _teamsRepository.InsertUserTeamEmblemsAsync(userId, teamId, position, emblemDTO);
    }

    public Task<bool> DeleteUserTeamEmblemsAsync(string userId, string teamId, int position, string cardType)
    {
        return _teamsRepository.DeleteUserTeamEmblemsAsync(userId, teamId, position, cardType);
    }

    public Task<bool> UpdateUserCardHeroesTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardHeroesTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardCaptainsTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardCaptainsTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardColonelsTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardColonelsTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardGeneralsTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardGeneralsTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardAdmiralsTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardAdmiralsTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardMonstersTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardMonstersTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardMilitariesTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardMilitariesTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardSoldiersTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardSoldiersTeamPositionsAsync(userId);
    }

    public Task<bool> UpdateUserCardSpellsTeamPositionsAsync(string userId)
    {
        return _teamsRepository.UpdateUserCardSpellsTeamPositionsAsync(userId);
    }
}
