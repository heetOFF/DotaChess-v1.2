using System;
using System.Collections.Generic;
using System.Drawing;
using DOTA_CHESS__release_v1._0_;

namespace DOTA_CHESS__release_v1._0_
{
    public class Unit
    {
        public string name { get; set; }
        public Point position { get; set; }
        public int hp { get; set; }
        public int hpMax { get; set; }
        public int minDamage { get; set; }
        public int maxDamage { get; set; }
        public bool alive { get; set; }
        public int level { get; set; }
        public Player owner { get; set; }
        public int mana { get; set; }
        public int manaMax { get; set; }
        public float manaRegenPerSec { get; set; }
        public int permanentArmor { get; set; }
        public int tempArmor { get; set; }
        public float tempArmorTimer { get; set; }
        public int helixCounter { get; set; }
        public int helixThreshold { get; set; } = 3;
        public float battleHungerTimer { get; set; }
        public int battleHungerDOT { get; set; }
        public Unit battleHungerSource { get; set; }
        public Unit tauntedBy { get; set; }
        public float tauntRemaining { get; set; }
        public float stunnedRemaining { get; set; }
        public int xp { get; set; }
        public int xpToNext { get; set; }
        public int abilityPoints { get; set; }
        public List<Ability> Abilities { get; private set; }
        public float moveSpeed { get; set; } = 1.0f;
        public int actionPoints { get; set; }

        public Unit()
        {
            name = "Unit";
            position = new Point(0, 0);
            hp = 100; hpMax = 100; minDamage = 10; maxDamage = 20;
            alive = true;
            level = 1;
            owner = null;
            mana = 100; manaMax = 100; manaRegenPerSec = 2f;
            permanentArmor = 0; tempArmor = 0; tempArmorTimer = 0f;
            helixCounter = 0;
            battleHungerTimer = 0f; battleHungerDOT = 0; battleHungerSource = null;
            tauntedBy = null; tauntRemaining = 0f; stunnedRemaining = 0f;
            xp = 0; xpToNext = 100; abilityPoints = 0;
            Abilities = new List<Ability>();
            actionPoints = 1;
        }

        public virtual void TakeDamage(int damage)
        {
            hp -= damage;
            if (hp <= 0) { hp = 0; alive = false; }
        }

        public virtual void Heal(int amount) => hp = Math.Min(hp + amount, hpMax);
        public int GetTotalArmor() => permanentArmor + tempArmor;

        public Ability GetAbility(string key)
        {
            if (Abilities == null) return null;
            foreach (var a in Abilities) if (a.Key == key) return a;
            return null;
        }

        public void AddXP(int amount)
        {
            xp += amount;
            while (xp >= xpToNext)
            {
                xp -= xpToNext;
                level++;
                abilityPoints += 1;
                xpToNext = (int)(xpToNext * 1.35f);
            }
        }

        public void AddEffect(Effect eff) { if (eff == null) return; eff.OnApply?.Invoke(this); }

        public void UpdateTimers(float tickSeconds)
        {
            if (mana < manaMax) mana = Math.Min(manaMax, (int)(mana + manaRegenPerSec * tickSeconds));
            if (tempArmorTimer > 0f) { tempArmorTimer -= tickSeconds; if (tempArmorTimer <= 0f) { tempArmorTimer = 0f; tempArmor = 0; } }
            if (tauntRemaining > 0f) { tauntRemaining -= tickSeconds; if (tauntRemaining <= 0f) { tauntRemaining = 0f; tauntedBy = null; } }
            if (stunnedRemaining > 0f) { stunnedRemaining -= tickSeconds; if (stunnedRemaining <= 0f) stunnedRemaining = 0f; }
            if (battleHungerTimer > 0f) { float damageFloat = battleHungerDOT * tickSeconds; int damageToApply = Math.Max(1, (int)Math.Round(damageFloat)); TakeDamage(damageToApply); battleHungerTimer -= tickSeconds; if (battleHungerTimer <= 0f) { battleHungerTimer = 0f; battleHungerDOT = 0; battleHungerSource = null; } }
            foreach (var ability in Abilities) ability.TickCooldown(tickSeconds);
        }
    }
}
