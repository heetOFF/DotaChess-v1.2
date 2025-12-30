using System.Linq;

namespace DOTA_CHESS__release_v1._0_
{
    public class AbilityService
    {
        private readonly Map map;
        private readonly Logging logging;

        public AbilityService(Map map, Logging logging)
        {
            this.map = map; this.logging = logging;
        }

        public bool UseAbility(Unit caster, Ability ability, Unit target = null)
        {
            if (caster == null || ability == null) return false;
            if (ability.Level <= 0) return false;
            if (!ability.IsReady()) return false;
            if (caster.mana < ability.CurrentManaCost) return false;
            caster.mana -= ability.CurrentManaCost;
            ability.PutOnCooldown();

            switch (ability.Key)
            {
                case "berserk": return UseBerserk(caster, ability);
                case "hunger": return UseBattleHunger(caster, ability, target);
                case "culling": return UseCulling(caster, ability, target);
                case "snipe": return UseSnipe(caster, ability, target);
                case "viper_poison": return UseViperPoison(caster, ability, target);
                case "sven_stun": return UseSvenStun(caster, ability, target);
                case "crystal_heal": return UseCrystalHeal(caster, ability, target);
                case "lion_nuke": return UseLionNuke(caster, ability, target);
                case "tide_ravage": return UseTideRavage(caster, ability, target);
                case "drow_shot": return UseDrowShot(caster, ability, target);
                default: logging.AddEvents(TypeEvent.Error, $"Unknown ability key: {ability.Key}"); return false;
            }
        }

        private bool UseBerserk(Unit caster, Ability ability)
        {
            int armor = ability.CurrentInt();
            float dur = ability.CurrentFloat();
            int radius = (int)ability.CurrentFloat(2f);
            caster.tempArmor += armor; caster.tempArmorTimer = dur;
            var enemies = map.TakeUnitInRadius(caster.position, radius).Where(u => u.owner != null && u.owner.isAI != caster.owner.isAI).ToList();
            foreach (var e in enemies) { e.tauntedBy = caster; e.tauntRemaining = dur; }
            logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} использовал {ability.Name}");
            return true;
        }

        private bool UseBattleHunger(Unit caster, Ability ability, Unit target)
        {
            if (target == null) return false;
            int dps = ability.CurrentInt(); float dur = ability.CurrentFloat();
            target.battleHungerDOT = dps; target.battleHungerTimer = (int)dur; target.battleHungerSource = caster;
            logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} применил {ability.Name} на {target.name}");
            return true;
        }

        private bool UseCulling(Unit caster, Ability ability, Unit target)
        {
            if (target == null) return false;
            int threshold = ability.CurrentInt();
            if (target.hp <= threshold)
            {
                target.TakeDamage(target.hp);
                logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} применил {ability.Name} и убил {target.name}");
                ability.CooldownRemaining = 0f;
                caster.permanentArmor += 3;
                return true;
            }
            else { target.TakeDamage(ability.CurrentInt()); logging.AddEvents(TypeEvent.UnitDamage, $"{caster.name} использовал {ability.Name} на {target.name}"); return true; }
        }

        private bool UseSnipe(Unit caster, Ability ability, Unit target) { if (target == null) return false; int dmg = (int)ability.CurrentFloat(); target.TakeDamage(dmg); logging.AddEvents(TypeEvent.UnitDamage, $"{caster.name} использовал {ability.Name}"); return true; }
        private bool UseViperPoison(Unit caster, Ability ability, Unit target) { if (target == null) return false; target.battleHungerDOT = ability.CurrentInt(); target.battleHungerTimer = (int)ability.CurrentFloat(); logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} применил {ability.Name}"); return true; }
        private bool UseSvenStun(Unit caster, Ability ability, Unit target) { if (target == null) return false; target.TakeDamage(ability.CurrentInt()); target.stunnedRemaining = ability.CurrentFloat(); logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} использовал {ability.Name}"); return true; }
        private bool UseCrystalHeal(Unit caster, Ability ability, Unit ally) { if (ally == null) return false; ally.Heal(ability.CurrentInt()); logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} исцелил {ally.name}"); return true; }
        private bool UseLionNuke(Unit caster, Ability ability, Unit target) { if (target == null) return false; target.TakeDamage(ability.CurrentInt()); target.stunnedRemaining = ability.CurrentFloat(); logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} применил {ability.Name}"); return true; }
        private bool UseTideRavage(Unit caster, Ability ability, Unit center) { if (center == null) return false; int dmg = ability.CurrentInt(); int radius = (int)ability.CurrentFloat(); var units = map.TakeUnitInRadius(center.position, radius); foreach (var u in units) { if (u.owner != null && u.owner.isAI == caster.owner.isAI) continue; u.TakeDamage(dmg); if (!u.alive) logging.AddEvents(TypeEvent.UnitDeath, $"💀 {u.name} повержен"); } logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} использовал {ability.Name}"); return true; }
        private bool UseDrowShot(Unit caster, Ability ability, Unit target) { if (target == null) return false; target.TakeDamage(ability.CurrentInt()); float slow = ability.CurrentFloat(); target.moveSpeed = Math.Max(0.1f, target.moveSpeed * (1 - slow)); logging.AddEvents(TypeEvent.PlayerAction, $"{caster.name} стреляет {ability.Name}"); return true; }
    }
}