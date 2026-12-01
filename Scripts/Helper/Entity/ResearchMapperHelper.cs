
public static class ResearchMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Researchs ToEntity(ResearchCreateDTO dto)
    {
        if (dto == null) return null;

        Researchs entity = new Researchs
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Researchs UpdateEntity(Researchs entity, ResearchUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Researchs ApplyToEntity(Researchs entity, ResearchCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Researchs ApplyToEntity(Researchs entity, ResearchUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
