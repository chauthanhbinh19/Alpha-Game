
public static class UniverseMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Universes ToEntity(UniverseCreateDTO dto)
    {
        if (dto == null) return null;

        Universes entity = new Universes
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Universes UpdateEntity(Universes entity, UniverseUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Universes ApplyToEntity(Universes entity, UniverseCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Universes ApplyToEntity(Universes entity, UniverseUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
