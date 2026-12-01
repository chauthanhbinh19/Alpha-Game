
public static class AnimeMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Animes ToEntity(AnimeCreateDTO dto)
    {
        if (dto == null) return null;

        Animes entity = new Animes
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Animes UpdateEntity(Animes entity, AnimeUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Animes ApplyToEntity(Animes entity, AnimeCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }

    private static Animes ApplyToEntity(Animes entity, AnimeUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.BaseMultiplier = dto.BaseMultiplier;
        entity.MaxLevel = dto.MaxLevel;

        return entity;
    }
}
