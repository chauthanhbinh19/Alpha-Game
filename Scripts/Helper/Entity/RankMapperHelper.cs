
public static class RankMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Ranks ToEntity(RankCreateDTO dto)
    {
        if (dto == null) return null;

        Ranks entity = new Ranks
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Ranks UpdateEntity(Ranks entity, RankUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Ranks ApplyToEntity(Ranks entity, RankCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Ranks ApplyToEntity(Ranks entity, RankUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
