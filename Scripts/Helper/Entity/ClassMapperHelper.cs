public static class ClassMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Classes ToEntity(ClassCreateDTO dto)
    {
        if (dto == null) return null;

        Classes entity = new Classes
        {
            Id = dto.Id
        };

        return ApplyToEntity(entity, dto);
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Classes UpdateEntity(Classes entity, ClassUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        // Không gán Id: giữ nguyên Id của entity đang sửa
        return ApplyToEntity(entity, dto);
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Classes ApplyToEntity(Classes entity, ClassCreateDTO dto)
    {
        entity.SubType = dto.SubType;
        entity.SubImage = dto.SubImage;
        entity.MainType = dto.MainType;
        entity.MainImage = dto.MainImage;
        entity.MovementRange = dto.MovementRange;
        entity.MovementPoint = dto.MovementPoint;
        entity.AttackRange = dto.AttackRange;
        entity.AttackShape = dto.AttackShape;
        entity.Description = dto.Description;

        return entity;
    }
}