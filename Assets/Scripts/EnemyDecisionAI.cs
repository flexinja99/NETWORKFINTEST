using System.Collections.Generic;
using UnityEngine;

public class EnemyDecisionAI
{
    public int SelectTarget(
        IReadOnlyList<BattleSnapshot> units,
        BattleElement attackelement)
    {
        int best = -1;
        float bestScore = float.MinValue;

        for (int i = 0; i < units.Count; i++)
        {
            BattleSnapshot target = units[i];

            if (!target.IsAlive ||
                target.Team != BattleTeam.Heroes)
                continue;

            float hpRatio =
                target.HP /
                (float)Mathf.Max(1, target.MaxHP);

            float score = (1f - hpRatio) * 40f;

            if (target.HP <= 25)
            {
                score += 100f;
            }

            if (attackelement != BattleElement.None
                && target.Weakness == attackelement)
            {
                score += 30f;
            }

            if (target.Guarding)
            {
                score -= 15f;
            }

            if (score > bestScore)
            {
                bestScore = score;
                best = i;
            }
        }

        return best;
    }
}