using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CollaborationsService : ICollaborationsService
{
    private readonly ICollaborationsRepository _collaborationsRepository;

    public CollaborationsService(ICollaborationsRepository collaborationsRepository)
    {
        _collaborationsRepository = collaborationsRepository;
    }

    public static ICollaborationsService Create() => ServiceContainer.GetService<ICollaborationsService>();

    public async Task<List<Collaborations>> GetCollaborationsAsync(string search, string rare, int pageSize, int offset)
    {
        List<Collaborations> list = await _collaborationsRepository.GetCollaborationsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Collaborations>> GetCollaborationsSimpleAsync()
    {
        return await _collaborationsRepository.GetCollaborationsSimpleAsync();
    }

    public async Task<int> GetCollaborationsCountAsync(string search, string rare)
    {
        return await _collaborationsRepository.GetCollaborationsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCollaborationAsync(CollaborationCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Collaborations entity = CollaborationMapperHelper.ToEntity(dto);

        var result = await _collaborationsRepository.InsertCollaborationAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationAsync(CollaborationUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Collaborations collaboration = await _collaborationsRepository.GetCollaborationByIdAsync(dto.Id);
        Collaborations entity = CollaborationMapperHelper.UpdateEntity(collaboration, dto);

        var result = await _collaborationsRepository.UpdateCollaborationAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCollaborationDeletedOrInactiveAsync(string id)
    {
        return _collaborationsRepository.IsCollaborationDeletedOrInactiveAsync(id);
    }

    public async Task<List<Collaborations>> GetCollaborationsWithPriceAsync(int pageSize, int offset)
    {
        List<Collaborations> list = await _collaborationsRepository.GetCollaborationsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCollaborationsWithPriceCountAsync()
    {
        return await _collaborationsRepository.GetCollaborationsWithPriceCountAsync();
    }

    public async Task<Collaborations> GetCollaborationByIdAsync(string Id)
    {
        return await _collaborationsRepository.GetCollaborationByIdAsync(Id);
    }

    public async Task<Collaborations> SumPowerCollaborationsPercentAsync(string userId)
    {
        return await _collaborationsRepository.SumPowerCollaborationsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueCollaborationsIdAsync()
    {
        return await _collaborationsRepository.GetUniqueCollaborationsIdAsync();
    }

    public async Task<List<Collaborations>> GetCollaborationsWithoutLimitAsync()
    {
        return await _collaborationsRepository.GetCollaborationsWithoutLimitAsync();
    }
}
