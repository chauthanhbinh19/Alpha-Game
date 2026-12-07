using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AvatarsService : IAvatarsService
{
    private readonly IAvatarsRepository _avatarsRepository;

    public AvatarsService(IAvatarsRepository avatarsRepository)
    {
        _avatarsRepository = avatarsRepository;
    }

    public static IAvatarsService Create() => ServiceContainer.GetService<IAvatarsService>();

    public async Task<List<Avatars>> GetAvatarsAsync(string search, string rare, int pageSize, int offset)
    {
        List<Avatars> list = await _avatarsRepository.GetAvatarsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Avatars>> GetAvatarsSimpleAsync()
    {
        return await _avatarsRepository.GetAvatarsSimpleAsync();
    }

    public async Task<int> GetAvatarsCountAsync(string search, string rare)
    {
        return await _avatarsRepository.GetAvatarsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertAvatarAsync(AvatarCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Avatars entity = AvatarMapperHelper.ToEntity(dto);

        var result = await _avatarsRepository.InsertAvatarAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateAvatarAsync(AvatarUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Avatars avatar = await _avatarsRepository.GetAvatarByIdAsync(dto.Id);
        Avatars entity = AvatarMapperHelper.UpdateEntity(avatar, dto);

        var result = await _avatarsRepository.UpdateAvatarAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsAvatarDeletedOrInactiveAsync(string id)
    {
        return _avatarsRepository.IsAvatarDeletedOrInactiveAsync(id);
    }

    public async Task<List<Avatars>> GetAvatarsWithPriceAsync(int pageSize, int offset)
    {
        List<Avatars> list = await _avatarsRepository.GetAvatarsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetAvatarsWithPriceCountAsync()
    {
        return await _avatarsRepository.GetAvatarsWithPriceCountAsync();
    }

    public async Task<Avatars> GetAvatarByIdAsync(string Id)
    {
        return await _avatarsRepository.GetAvatarByIdAsync(Id);
    }

    public async Task<Avatars> SumPowerAvatarsPercentAsync(string userId)
    {
        return await _avatarsRepository.SumPowerAvatarsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueAvatarsIdAsync()
    {
        return await _avatarsRepository.GetUniqueAvatarsIdAsync();
    }

    public async Task<List<Avatars>> GetAvatarsWithoutLimitAsync()
    {
        return await _avatarsRepository.GetAvatarsWithoutLimitAsync();
    }
}