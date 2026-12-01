
public static class CosmicImprintMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static CosmicImprints ToEntity(CosmicImprintCreateDTO dto)
    {
        if (dto == null) return null;

        CosmicImprints entity = new CosmicImprints
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static CosmicImprints UpdateEntity(CosmicImprints entity, CosmicImprintUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static CosmicImprints ApplyToEntity(CosmicImprints entity, CosmicImprintCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static CosmicImprints ApplyToEntity(CosmicImprints entity, CosmicImprintUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
