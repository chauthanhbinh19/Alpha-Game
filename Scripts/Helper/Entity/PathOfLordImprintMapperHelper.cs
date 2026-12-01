
public static class PathOfLordImprintMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static PathOfLordImprints ToEntity(PathOfLordImprintCreateDTO dto)
    {
        if (dto == null) return null;

        PathOfLordImprints entity = new PathOfLordImprints
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static PathOfLordImprints UpdateEntity(PathOfLordImprints entity, PathOfLordImprintUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static PathOfLordImprints ApplyToEntity(PathOfLordImprints entity, PathOfLordImprintCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static PathOfLordImprints ApplyToEntity(PathOfLordImprints entity, PathOfLordImprintUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
