
public static class ScienceFictionMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static ScienceFictions ToEntity(ScienceFictionCreateDTO dto)
    {
        if (dto == null) return null;

        ScienceFictions entity = new ScienceFictions
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static ScienceFictions UpdateEntity(ScienceFictions entity, ScienceFictionUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static ScienceFictions ApplyToEntity(ScienceFictions entity, ScienceFictionCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static ScienceFictions ApplyToEntity(ScienceFictions entity, ScienceFictionUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
