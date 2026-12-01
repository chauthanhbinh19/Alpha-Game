
public static class MasterMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Masters ToEntity(MasterCreateDTO dto)
    {
        if (dto == null) return null;

        Masters entity = new Masters
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Masters UpdateEntity(Masters entity, MasterUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Masters ApplyToEntity(Masters entity, MasterCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Masters ApplyToEntity(Masters entity, MasterUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
