using System;
using System.Collections.Generic;
using System.Linq;

namespace DOTA_CHESS__release_v1._0_
{
    public class TurnManager
    {
        public event Action<Unit> OnTurnStarted;
        public event Action OnRoundReset;
        public event Action<float> OnRoundTick;  

        private List<Unit> turnOrder = new List<Unit>();
        private int currentIndex = -1;

        public Unit CurrentUnit => (currentIndex >= 0 && currentIndex < turnOrder.Count) ? turnOrder[currentIndex] : null;

        public void InitializeOrder(IEnumerable<Unit> units)
        {
            turnOrder = units.Where(u => u != null).ToList();
            foreach (var u in turnOrder) if (u.actionPoints <= 0) u.actionPoints = 1;
            currentIndex = -1;
        }

        public Unit NextUnit()
        {
            if (turnOrder == null || turnOrder.Count == 0) return null;

            for (int tries = 0; tries < turnOrder.Count; tries++)
            {
                currentIndex = (currentIndex + 1) % turnOrder.Count;
                var unit = turnOrder[currentIndex];
                if (unit == null || !unit.alive) continue;
                if (unit.actionPoints > 0)
                {
                    OnTurnStarted?.Invoke(unit);
                    TickAbilityCooldowns(); 
                    return unit;
                }
            }

            StartNewRound();
            return NextUnit();
        }

        public void StartNewRound()
        {
            foreach (var u in turnOrder)
                if (u != null && u.alive)
                    u.actionPoints = Math.Max(u.actionPoints, 1);
            OnRoundReset?.Invoke();
        }

        public void ConsumeAction(Unit unit)
        {
            if (unit == null) return;
            unit.actionPoints = Math.Max(0, unit.actionPoints - 1);
        }

        public bool GiveTurn(Unit donor, Unit receiver)
        {
            if (donor == null || receiver == null) return false;
            if (!donor.alive || !receiver.alive) return false;
            if (donor.actionPoints <= 0) return false;
            donor.actionPoints = 0;
            receiver.actionPoints += 1;
            return true;
        }

        public void RebuildOrder(IEnumerable<Unit> units)
        {
            var prev = CurrentUnit;
            turnOrder = units.Where(u => u != null).ToList();
            if (prev != null) { int idx = turnOrder.IndexOf(prev); currentIndex = idx >= 0 ? idx : -1; } else currentIndex = -1;
        }

        //ТИКАЕМ КУЛДАУНЫ
        private void TickAbilityCooldowns(float deltaTime = 1f)
        {
            foreach (var unit in turnOrder)
            {
                if (unit == null || !unit.alive) continue;
                foreach (var ability in unit.Abilities)
                {
                    if (ability.CooldownRemaining > 0)
                        ability.TickCooldown(deltaTime);
                }
            }
        }
    }
}
