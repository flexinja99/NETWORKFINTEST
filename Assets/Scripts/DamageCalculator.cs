using UnityEngine;

public struct DamageRequest
{
    public int Attack;
    public int Defense;
    public int SkillPower;

    public BattleElement SkillElement;
    public BattleElement Weakness;
    public BattleElement Resistance;

    public float RandomValue;
    public bool Guarding;
}

public struct DamageResult
{
    public int Damage;
    public bool IsCritical;
    public float ElementMultiplier;
}

public class DamageCalculator
{
    public DamageResult Calculate(DamageRequest request)
    {
        float baseDamage =
            request.Attack * request.SkillPower / 100f;

        baseDamage -= request.Defense * 0.5f;
        baseDamage = Mathf.Max(1f, baseDamage);

        float elementMultiplier = 1f;

        if (request.SkillElement != BattleElement.None
            && request.SkillElement == request.Weakness)
        {
            elementMultiplier = 1.5f;
        }
        else if (
            request.SkillElement != BattleElement.None
            && request.SkillElement == request.Resistance)
        {
            elementMultiplier = 0.5f;
        }

        bool isCritical = request.RandomValue < 0.1f;

        float criticalMultiplier =
            isCritical ? 1.5f : 1f;

        float guardMultiplier =
            request.Guarding ? 0.5f : 1f;

        float finalDamage =
            baseDamage * elementMultiplier;

        finalDamage *= criticalMultiplier;
        finalDamage *= guardMultiplier;

        int damage = Mathf.Max(
            1, Mathf.RoundToInt(finalDamage));

        return new DamageResult
        {
            Damage = damage,
            IsCritical = isCritical,
            ElementMultiplier = elementMultiplier
        };
    }
}