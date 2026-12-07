using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [Header("아군 캐릭터")]
    public BattleUnit[] heroes;

    [Header("적군 캐릭터")]
    public BattleUnit[] enemies;

    [Header("현재 전투 정보")]
    public int turnCount = 0;
    public float battleTime = 0f;
    public BattleUnit currentUnit;

    [Header("전투 설정")]
    public float enemyActionDelay = 1f;
    public bool battleEnded = false;

    private List<BattleUnit> units =
        new List<BattleUnit>();

    private List<BattleSnapshot> snapshots =
        new List<BattleSnapshot>();

    private TurnScheduler turnScheduler =
        new TurnScheduler();

    private DamageCalculator damageCalculator =
        new DamageCalculator();

    private TargetSelector targetSelector =
        new TargetSelector();

    private EnemyDecisionAI enemyDecisionAI =
        new EnemyDecisionAI();

    private void Start()
    {
        StartBattle();
    }

    // 전투 시작
    public void StartBattle()
    {
        StopAllCoroutines();

        units.Clear();

        turnCount = 0;
        battleTime = 0f;
        currentUnit = null;
        battleEnded = false;

        foreach (BattleUnit hero in heroes)
        {
            if (hero == null) continue;

            hero.Team = BattleTeam.Heroes;
            units.Add(hero);
        }

        foreach (BattleUnit enemy in enemies)
        {
            if (enemy == null) continue;

            enemy.Team = BattleTeam.Enemies;
            units.Add(enemy);
        }

        foreach (BattleUnit unit in units)
        {
            unit.gameObject.SetActive(true);
            unit.Initialize();

            if (string.IsNullOrEmpty(unit.unitName))
            {
                unit.unitName = unit.gameObject.name;
            }

            unit.NextActionTime =
                turnScheduler.CalculateDelay(
                    unit.Speed,
                    unit.SpeedBonus);
        }

        SelectNextTurn();
    }

    // 캐릭터 데이터 갱신
    private void UpdateSnapshots()
    {
        snapshots.Clear();

        foreach (BattleUnit unit in units)
        {
            snapshots.Add(unit.GetSnapshot());
        }
    }

    // 다음 행동 캐릭터 선택
    private void SelectNextTurn()
    {
        if (CheckBattleEnd()) return;

        UpdateSnapshots();

        int nextIndex =
            turnScheduler.SelectNext(snapshots);

        if (nextIndex < 0) return;

        currentUnit = units[nextIndex];

        battleTime = Mathf.Max(
            battleTime,
            currentUnit.NextActionTime);

        turnCount++;

        Debug.Log(
            "TURN " + turnCount +
            " : " + currentUnit.unitName +
            " 행동 시작");

        // 적군이면 자동 공격
        if (currentUnit.Team == BattleTeam.Enemies)
        {
            StartCoroutine(EnemyTurn());
        }
    }

    // 플레이어 일반 공격 버튼
    public void OnClickAttack()
    {
        if (battleEnded) return;
        if (currentUnit == null) return;

        if (currentUnit.Team != BattleTeam.Heroes)
            return;

        UpdateSnapshots();

        int targetIndex =
            targetSelector.SelectTarget(
                snapshots,
                BattleTeam.Enemies);

        if (targetIndex < 0) return;

        BattleUnit target = units[targetIndex];

        AttackTarget(currentUnit, target, 100);

        EndTurn();
    }

    // 적군 자동 행동
    private IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(
            enemyActionDelay);

        if (battleEnded || currentUnit == null)
            yield break;

        if (currentUnit.Team != BattleTeam.Enemies)
            yield break;

        UpdateSnapshots();

        int targetIndex =
            enemyDecisionAI.SelectTarget(
                snapshots,
                currentUnit.Element);

        if (targetIndex < 0)
        {
            CheckBattleEnd();
            yield break;
        }

        BattleUnit target = units[targetIndex];

        AttackTarget(currentUnit, target, 100);

        EndTurn();
    }

    // 실제 데미지 계산 및 공격
    private void AttackTarget(
        BattleUnit attacker,
        BattleUnit target,
        int skillPower)
    {
        if (!attacker.IsAlive ||
            !target.IsAlive)
            return;

        DamageRequest request = new DamageRequest
        {
            Attack = attacker.Attack,
            Defense = target.Defense,
            SkillPower = skillPower,

            SkillElement = attacker.Element,
            Weakness = target.Weakness,
            Resistance = target.Resistance,

            RandomValue = Random.value,
            Guarding = target.Guarding
        };

        DamageResult result =
            damageCalculator.Calculate(request);

        target.HP = Mathf.Max(
            0, target.HP - result.Damage);

        Debug.Log(
            attacker.unitName + " → " +
            target.unitName +
            " / 피해량 : " + result.Damage +
            " / 남은 HP : " + target.HP);

        if (result.IsCritical)
        {
            Debug.Log("치명타 발생!");
        }

        if (result.ElementMultiplier > 1f)
        {
            Debug.Log("속성 약점 공격!");
        }

        if (!target.IsAlive)
        {
            Debug.Log(
                target.unitName + " 처치!");

            target.gameObject.SetActive(false);
        }
    }

    // 현재 캐릭터 행동 종료
    private void EndTurn()
    {
        if (currentUnit == null ||
            battleEnded)
            return;

        currentUnit.NextActionTime =
            battleTime +
            turnScheduler.CalculateDelay(
                currentUnit.Speed,
                currentUnit.SpeedBonus);

        SelectNextTurn();
    }

    // 승리 및 패배 확인
    private bool CheckBattleEnd()
    {
        if (battleEnded) return true;

        bool heroAlive = false;
        bool enemyAlive = false;

        foreach (BattleUnit unit in units)
        {
            if (!unit.IsAlive) continue;

            if (unit.Team == BattleTeam.Heroes)
            {
                heroAlive = true;
            }
            else
            {
                enemyAlive = true;
            }
        }

        if (!heroAlive || !enemyAlive)
        {
            battleEnded = true;
            currentUnit = null;

            if (!heroAlive)
            {
                Debug.Log("DEFEAT - 패배");
            }
            else
            {
                Debug.Log("VICTORY - 승리");
            }

            return true;
        }

        return false;
    }
}