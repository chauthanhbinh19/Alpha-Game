using UnityEngine;
using System.Collections;
using TMPro;
using System;
using System.Collections.Generic;

public enum Team { Alpha, Omega }

public abstract class CardBase
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Image { get; set; }
    public string Type { get; set; }
    public string Rare { get; set; }
    public double Power { get; set; } = 0;
    //Base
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
    public string TeamId { get; set; }
    public CardType CardType;
    public List<Skills> Skills { get; set; } = new List<Skills>{ };
    public List<Emblems> Emblems { get; set; } = new List<Emblems>();
    public Classes Class { get; set; } = new Classes();
    //Current
    public double CurrentHealth { get; set; } = 0;
    public double CurrentPhysicalAttack { get; set; } = 0;
    public double CurrentPhysicalDefense { get; set; } = 0;
    public double CurrentMagicalAttack { get; set; } = 0;
    public double CurrentMagicalDefense { get; set; } = 0;
    public double CurrentChemicalAttack { get; set; } = 0;
    public double CurrentChemicalDefense { get; set; } = 0;
    public double CurrentAtomicAttack { get; set; } = 0;
    public double CurrentAtomicDefense { get; set; } = 0;
    public double CurrentMentalAttack { get; set; } = 0;
    public double CurrentMentalDefense { get; set; } = 0;
    public double CurrentSpeed { get; set; } = 0;
    public double CurrentCriticalDamageRate { get; set; } = 0;
    public double CurrentCriticalRate { get; set; } = 0;
    public double CurrentCriticalResistanceRate { get; set; } = 0;
    public double CurrentIgnoreCriticalRate { get; set; } = 0;
    public double CurrentPenetrationRate { get; set; } = 0;
    public double CurrentPenetrationResistanceRate { get; set; } = 0;
    public double CurrentEvasionRate { get; set; } = 0;
    public double CurrentDamageAbsorptionRate { get; set; } = 0;
    public double CurrentIgnoreDamageAbsorptionRate { get; set; } = 0;
    public double CurrentAbsorbedDamageRate { get; set; } = 0;
    public double CurrentVitalityRegenerationRate { get; set; } = 0;
    public double CurrentVitalityRegenerationResistanceRate { get; set; } = 0;
    public double CurrentAccuracyRate { get; set; } = 0;
    public double CurrentLifestealRate { get; set; } = 0;
    public double CurrentVitalEnergy { get; set; } = 0;
    public double CurrentVitalEnergyRegenerationRate { get; set; } = 0;
    public double CurrentSpiritEnergy { get; set; } = 0;
    public double CurrentSpiritEnergyRegenerationRate { get; set; } = 0;
    public double CurrentArcaneEnergy { get; set; } = 0;
    public double CurrentArcaneEnergyRegenerationRate { get; set; } = 0;
    public double CurrentShieldStrength { get; set; } = 0;
    public double CurrentTenacity { get; set; } = 0;
    public double CurrentResistanceRate { get; set; } = 0;
    public double CurrentComboRate { get; set; } = 0;
    public double CurrentIgnoreComboRate { get; set; } = 0;
    public double CurrentComboDamageRate { get; set; } = 0;
    public double CurrentComboResistanceRate { get; set; } = 0;
    public double CurrentStunRate { get; set; } = 0;
    public double CurrentIgnoreStunRate { get; set; } = 0;
    public double CurrentReflectionRate { get; set; } = 0;
    public double CurrentIgnoreReflectionRate { get; set; } = 0;
    public double CurrentReflectionDamageRate { get; set; } = 0;
    public double CurrentReflectionResistanceRate { get; set; } = 0;
    public double CurrentDamageToDifferentFactionRate { get; set; } = 0;
    public double CurrentResistanceToDifferentFactionRate { get; set; } = 0;
    public double CurrentDamageToSameFactionRate { get; set; } = 0;
    public double CurrentResistanceToSameFactionRate { get; set; } = 0;
    public double CurrentNormalDamageRate { get; set; } = 0;
    public double CurrentNormalResistanceRate { get; set; } = 0;
    public double CurrentSkillDamageRate { get; set; } = 0;
    public double CurrentSkillResistanceRate { get; set; } = 0;
    public int CurrentMovementPoint { get; set; } = 0;
    public string Position { get; set; }
    public int MainPosition { get; set; }
    public int SubIndex { get; set; }
    public bool IsAlive { get; set; }
    public bool isSkillAttack { get; set; } = false;

    protected void ParsePosition(string position)
    {
        Position = position;
        MainPosition = 0;
        SubIndex = 0;

        if (string.IsNullOrWhiteSpace(position))
        {
            return;
        }

        string[] parts = position.Split('-');
        if (parts.Length >= 1 && int.TryParse(parts[0].Trim(), out int mainPosition))
        {
            MainPosition = mainPosition;
        }

        if (parts.Length >= 2 && int.TryParse(parts[1].Trim(), out int subIndex))
        {
            SubIndex = subIndex;
        }
    }

    public List<Effects> ActiveSkillEffects { get; set; } = new List<Effects>();
    public List<Effects> PassiveEffects { get; set; } = new List<Effects>();
    
    // Danh sách hiệu ứng do bản thân hoặc đồng minh gán lên
    public List<RuntimeEffectInstance> FriendlyEffects { get; set; } = new List<RuntimeEffectInstance>();

    // Danh sách hiệu ứng do kẻ địch gán lên
    public List<RuntimeEffectInstance> HostileEffects { get; set; } = new List<RuntimeEffectInstance>();
    public HashSet<string> LockedProperties { get; set; } = new HashSet<string>();
    public Team Team;
    public bool hasActedThisturn = false;
    public HealthBar healthBar;
    public abstract void Initialize(object data);
    public virtual void PerformAction(PlayerController opponent)
    {
        var target = ChooseTarget(opponent);
        if (target == null)
        {
            Debug.Log($"{Name} has no valid target.");
            return;
        }

        // Attack(target);
    }

    protected virtual CardBase ChooseTarget(PlayerController opponent)
    {
        if (opponent == null)
        {
            return null;
        }

        // foreach (var enemyCard in opponent.GetCards())
        // {
        //     if (enemyCard != null && enemyCard.IsAlive)
        //     {
        //         return enemyCard;
        //     }
        // }

        return null;
    }

    public virtual void TakeDamage(double amount)
    {
        TakeDamage(amount, null);
    }

    public virtual void TakeDamage(double amount, CardBase source)
    {
        if (amount <= 0 || double.IsNaN(amount) || double.IsInfinity(amount))
        {
            return;
        }

        SetCurrentHealth(CurrentHealth - amount, source);
    }

    public void SetCurrentHealth(double value, CardBase source = null)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return;
        }

        double previousHealth = CurrentHealth;
        CurrentHealth = Math.Max(0, value);
        IsAlive = CurrentHealth > 0;

        if (healthBar != null)
        {
            healthBar.SetHealth(CurrentHealth);
        }

        if (CurrentHealth == previousHealth)
        {
            return;
        }

        HealthChangeType changeType = CurrentHealth < previousHealth
            ? HealthChangeType.Damage
            : HealthChangeType.Heal;
        GameplayEventHub.HealthChanged.Publish(new HealthChangedEvent(
            this,
            source,
            changeType,
            previousHealth,
            CurrentHealth));

        if (previousHealth > 0 && !IsAlive)
        {
            GameplayEventHub.HealthChanged.Publish(new HealthChangedEvent(
                this,
                source,
                HealthChangeType.Death,
                previousHealth,
                CurrentHealth));
        }
    }

    // public void RegenerateMana()
    // {
    //     float regenAmount = (float)(CurrentMana * (CurrentManaRegenerationRate / 100.0));

    //     CurrentMana += regenAmount;

    //     // Giới hạn mana không vượt quá tối đa
    //     // Giả sử bạn có biến manaMax để lưu mana tối đa, nếu chưa có thì có thể thêm hoặc lấy từ đâu đó
    //     float manaMax = 100f; // ví dụ tạm, bạn thay bằng giá trị thực tế

    //     if (CurrentMana > manaMax)
    //     {
    //         CurrentMana = manaMax;
    //     }
    // }

    // public bool IsEffectResisted()
    // {
    //     double roll = UnityEngine.Random.Range(0f, 100f);
    //     return roll < CurrentTenacity;
    // }
    
    public void MoveTo(Vector3 targetPosition)
    {
        Debug.Log($"{Name} di chuyển đến {targetPosition}");
    }

    // Hàm abstract: Ép buộc các class con TỰ ĐỊNH NGHĨA cách tấn công riêng
    // public abstract void Attack();

    public void EndAction()
    {
        hasActedThisturn = true;
    }
}
/// <summary>
/// Lớp bọc (Wrapper) một Effect từ DB để biến nó thành một trạng thái có số lượt (Duration) chạy trên sân
/// </summary>
public class RuntimeEffectInstance
{
    public Effects SourceEffect { get; set; } // Trỏ về dữ liệu gốc (để biết trị số Value, ActionCode, PropertyCode)
    public int RemainingDuration { get; set; } // Số lượt hiệu lực còn lại trên ô cờ
    public CardBase Caster { get; set; } // Người quăng hiệu ứng này (để tính damage DoT theo chỉ số caster nếu cần)
    public bool IsActive { get; set; } // Quản lý trạng thái kích hoạt của hiệu ứng
    public bool HasPassedInitialCleanup { get; set; }

    public RuntimeEffectInstance(Effects effect, int duration, CardBase caster)
    {
        SourceEffect = effect;
        RemainingDuration = duration;
        Caster = caster;
        IsActive = true;
    }
}