using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEntity: FullAuditedEntity
{
    public string CodeName { get; set; } = "";
    public string AvailabilityType { get; set; } = "";
    public string Rarity { get; set; }
    public int Star { get; set; } = 0;
    public int Level { get; set; } = 0;
    public double Experience { get; set; } = 0;
    public int AffinityLevel { get; set; } = 0;
    public double AffinityExperience { get; set; } = 0;
    public double Power { get; set; } = 0;
    public double Health { get; set; } = 0;
    public double PhysicalAttack { get; set; } = 0;
    public double PhysicalDefense { get; set; } = 0;
    public double MagicalAttack { get; set; } = 0;
    public double MagicalDefense { get; set; } = 0;
    public double ChemicalAttack { get; set; } = 0;
    public double ChemicalDefense { get; set; } = 0;
    public double AtomicAttack { get; set; } = 0;
    public double AtomicDefense { get; set; } = 0;
    public double MentalAttack { get; set; } = 0;
    public double MentalDefense { get; set; } = 0;
    public double Speed { get; set; } = 0;
    public double CriticalDamageRate { get; set; } = 0;
    public double CriticalRate { get; set; } = 0;
    public double CriticalResistanceRate { get; set; } = 0;
    public double IgnoreCriticalRate { get; set; } = 0;
    public double PenetrationRate { get; set; } = 0;
    public double PenetrationResistanceRate { get; set; } = 0;
    public double EvasionRate { get; set; } = 0;
    public double DamageAbsorptionRate { get; set; } = 0;
    public double IgnoreDamageAbsorptionRate { get; set; } = 0;
    public double AbsorbedDamageRate { get; set; } = 0;
    public double VitalityRegenerationRate { get; set; } = 0;
    public double VitalityRegenerationResistanceRate { get; set; } = 0;
    public double AccuracyRate { get; set; } = 0;
    public double LifestealRate { get; set; } = 0;
    public double VitalEnergy { get; set; } = 0;
    public double VitalEnergyRegenerationRate { get; set; } = 0;
    public double SpiritEnergy { get; set; } = 0;
    public double SpiritEnergyRegenerationRate { get; set; } = 0;
    public double ArcaneEnergy { get; set; } = 0;
    public double ArcaneEnergyRegenerationRate { get; set; } = 0;
    public double ShieldStrength { get; set; } = 0;
    public double Tenacity { get; set; } = 0;
    public double ResistanceRate { get; set; } = 0;
    public double ComboRate { get; set; } = 0;
    public double IgnoreComboRate { get; set; } = 0;
    public double ComboDamageRate { get; set; } = 0;
    public double ComboResistanceRate { get; set; } = 0;
    public double StunRate { get; set; } = 0;
    public double IgnoreStunRate { get; set; } = 0;
    public double ReflectionRate { get; set; } = 0;
    public double IgnoreReflectionRate { get; set; } = 0;
    public double ReflectionDamageRate { get; set; } = 0;
    public double ReflectionResistanceRate { get; set; } = 0;
    public double DamageToDifferentFactionRate { get; set; } = 0;
    public double ResistanceToDifferentFactionRate { get; set; } = 0;
    public double DamageToSameFactionRate { get; set; } = 0;
    public double ResistanceToSameFactionRate { get; set; } = 0;
    public double NormalDamageRate { get; set; } = 0;
    public double NormalResistanceRate { get; set; } = 0;
    public double SkillDamageRate { get; set; } = 0;
    public double SkillResistanceRate { get; set; } = 0;
}

// 1. Dành cho các bảng chỉ cần lưu vết thời gian tạo/cập nhật (Ví dụ: Nhật ký, Lịch sử giao dịch)
public abstract class TimeStampedEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now; // Nên gán mặc định để tránh lỗi DateTime tối thiểu của SQL
}

// 2. Dành cho các bảng cần quản lý Trạng thái và Xóa mềm (Soft Delete)
public abstract class StatusControlledEntity
{
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
}

// 3. Nếu muốn một cấu trúc đầy đủ cả 4 thuộc tính (Kế thừa từ nhóm thời gian và thêm trạng thái)
public abstract class FullAuditedEntity : TimeStampedEntity
{
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
}
