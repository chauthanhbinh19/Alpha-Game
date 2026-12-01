
public static class ArchiveMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Archives ToEntity(ArchiveCreateDTO dto)
    {
        if (dto == null) return null;

        Archives entity = new Archives
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Archives UpdateEntity(Archives entity, ArchiveUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Archives ApplyToEntity(Archives entity, ArchiveCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Archives ApplyToEntity(Archives entity, ArchiveUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
