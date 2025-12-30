using System.Linq;

namespace DOTA_CHESS__release_v1._0_
{
    public class AIController
    {
        private readonly Map map;
        private readonly AbilityService abilityService;
        private readonly Logging logging;

        public AIController(Map map, AbilityService abilityService, Logging logging)
        {
            this.map = map; this.abilityService = abilityService; this.logging = logging;
        }

        public void ExecuteUnit(Unit ai)
        {
            if (ai == null || !ai.alive) return;
            var enemies = map.allUnits.Where(u => u.owner != null && !u.owner.isAI && u.alive).ToList();
            if (enemies.Count == 0) return;
            var nearest = enemies.OrderBy(u => Distance(ai.position, u.position)).FirstOrDefault();
            if (nearest == null) return;

            var culling = ai.GetAbility("culling");
            if (culling != null && culling.Level > 0 && culling.IsReady() && ai.mana >= culling.CurrentManaCost && nearest.hp <= culling.CurrentInt())
            {
                abilityService.UseAbility(ai, culling, nearest);
                return;
            }

            var berserk = ai.GetAbility("berserk");
            var nb = enemies.Where(u => Distance(ai.position, u.position) <= 2).ToList();
            if (berserk != null && berserk.Level > 0 && berserk.IsReady() && ai.mana >= berserk.CurrentManaCost && nb.Count >= 2)
            {
                abilityService.UseAbility(ai, berserk, null);
                return;
            }

            float dist = Distance(ai.position, nearest.position);
            if (dist > 1.5f)
            {
                var next = FindNextStep(ai.position, nearest.position);
                if (map.MoveUnit(ai, next)) logging.AddEvents(TypeEvent.UnitMove, $"→ {ai.name} переместился ({next.X},{next.Y})");
            }
            else
            {
                var atk = new Game().AttackUnit(ai, nearest);
                if (atk.damageDealt > 0) logging.AddEvents(TypeEvent.UnitDamage, $"⚔️ {ai.name} → {nearest.name} ({atk.damageDealt})");
                if (atk.defenderDead) { map.RemoveUnit(nearest); logging.AddEvents(TypeEvent.UnitDeath, $"💀 {nearest.name} повержен"); }
            }
        }

        private float Distance(System.Drawing.Point a, System.Drawing.Point b)
        {
            double dx = a.X - b.X; double dy = a.Y - b.Y; return (float)System.Math.Sqrt(dx * dx + dy * dy);
        }

        private System.Drawing.Point FindNextStep(System.Drawing.Point from, System.Drawing.Point to)
        {
            int dx = System.Math.Sign(to.X - from.X); int dy = System.Math.Sign(to.Y - from.Y);
            var tryX = new System.Drawing.Point(from.X + dx, from.Y); if (map.InMap(tryX) && map.CellFree(tryX)) return tryX;
            var tryY = new System.Drawing.Point(from.X, from.Y + dy); if (map.InMap(tryY) && map.CellFree(tryY)) return tryY;
            var diag = new System.Drawing.Point(from.X + dx, from.Y + dy); if (map.InMap(diag) && map.CellFree(diag)) return diag;
            return from;
        }
    }
}