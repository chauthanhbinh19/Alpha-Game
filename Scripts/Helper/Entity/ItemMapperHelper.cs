
public static class ItemMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Items ToEntity(ItemCreateDTO dto)
    {
        if (dto == null) return null;

        Items entity = new Items
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Items UpdateEntity(Items entity, ItemUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Items ApplyToEntity(Items entity, ItemCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.CodeName = dto.CodeName;
        entity.Image = dto.Image;
        entity.Type = dto.Type;
        entity.Price = dto.Price;
        entity.Quantity = dto.Quantity;
        entity.Description = dto.Description;

        return entity;
    }

    private static Items ApplyToEntity(Items entity, ItemUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.CodeName = dto.CodeName;
        entity.Image = dto.Image;
        entity.Type = dto.Type;
        entity.Price = dto.Price;
        entity.Quantity = dto.Quantity;
        entity.Description = dto.Description;

        return entity;
    }
}
