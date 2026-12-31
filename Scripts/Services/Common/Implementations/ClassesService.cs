using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ClassesService : IClassesService
{
    private readonly IClassesRepository _classesRepository;

    public ClassesService(IClassesRepository classesRepository)
    {
        _classesRepository = classesRepository ?? throw new ArgumentNullException(nameof(classesRepository));
    }

    public static IClassesService Create() => ServiceContainer.GetService<IClassesService>();

    public Task<List<Classes>> GetClassesAsync()
    {
        return _classesRepository.GetClassesAsync();
    }

    public Task<Classes> GetClassesByIdAsync(string id)
    {
        return _classesRepository.GetClassesByIdAsync(id);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertClassesAsync(ClassCreateDTO dto)
    {
        if (dto == null) return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu trống");

        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Classes entity = ClassMapperHelper.ToEntity(dto);

        var result = await _classesRepository.InsertClassesAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateClassesAsync(ClassUpdateDTO dto)
    {
        if (dto == null) return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu trống");

        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Classes existing = await _classesRepository.GetClassesByIdAsync(dto.Id);
        if (existing == null) return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy class");

        Classes entity = ClassMapperHelper.UpdateEntity(existing, dto);

        var result = await _classesRepository.UpdateClassesAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Updated)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> DeleteClassesAsync(string id)
    {
        return _classesRepository.DeleteClassesAsync(id);
    }
}