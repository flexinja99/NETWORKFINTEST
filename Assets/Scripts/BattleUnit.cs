using UnityEngine;

public enum BattleTeam
{
    Heroes,
    Enemies
}

public enum BattleElement
{
    None,
    Fire,
    Ice,
    Lightning
}

public struct BattleSnapshot
{
    public BattleTeam Team;
    public int HP;
    public int MaxHP;
    public int Speed;
    public float NextActionTime;
    public bool IsAlive;
    public bool Guarding;
    public BattleElement Weakness;
    public BattleElement Resistance;
}

public class BattleUnit : MonoBehaviour
{
    [Header("기본 정보")]
    public string unitName;
    public BattleTeam Team;

    [Header("캐릭터 능력치")]
    public int MaxHP = 100;
    public int HP = 100;
    public int Attack = 20;
    public int Defense = 10;
    public int Speed = 100;
    public int SpeedBonus = 0;

    [Header("속성")]
    public BattleElement Element;
    public BattleElement Weakness;
    public BattleElement Resistance;

    [Header("전투 상태")]
    public float NextActionTime;
    public bool Guarding;

    public bool IsAlive
    {
        get { return HP > 0; }
    }

    public void Initialize()
    {
        HP = MaxHP;
        Guarding = false;
        NextActionTime = 0f;
    }

    public BattleSnapshot GetSnapshot()
    {
        return new BattleSnapshot
        {
            Team = Team,
            HP = HP,
            MaxHP = MaxHP,
            Speed = Speed,
            NextActionTime = NextActionTime,
            IsAlive = IsAlive,
            Guarding = Guarding,
            Weakness = Weakness,
            Resistance = Resistance
        };
    }
}