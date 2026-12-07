using System.Collections.Generic;
using UnityEngine;

public class TurnScheduler
{
    public int SelectNext(
        IReadOnlyList<BattleSnapshot> units)
    {
        int best = -1;

        for (int i = 0; i < units.Count; i++)
        {
            if (!units[i].IsAlive) continue;

            if (best < 0 ||
                units[i].NextActionTime <
                units[best].NextActionTime)
            {
                best = i;
            }
            else if (
                Mathf.Approximately(
                    units[i].NextActionTime,
                    units[best].NextActionTime)
                && units[i].Speed > units[best].Speed)
            {
                best = i;
            }
        }

        return best;
    }

    public float CalculateDelay(int speed, int speedBonus)
    {
        int effectiveSpeed =
            Mathf.Max(1, speed + speedBonus);

        return 100f / effectiveSpeed;
    }
}