using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;

public interface IUserAchievementsService
{
    Task<List<Achievements>> GetUserAchievementsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserAchievementsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAchievementAsync(string userId, Achievements achievement);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAchievementsBatchAsync(string userId, List<Achievements> achievements);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementLevelAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementStarAsync(string userId, Achievements achievement);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementQuantityAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementAffinityAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions);
    Task<Achievements> GetUserAchievementByIdAsync(string userId, string id);
    Task<Achievements> SumPowerUserAchievementsAsync(string userId);
}
