using System;
using System.Drawing;

namespace DOTA_CHESS__release_v1._0_
{
    public static class HeroFactory
    {
        public static Unit CreateHero(string key, Player owner, Func<string, Ability> abilityResolver = null)
        {
            var u = new Unit();
            u.owner = owner;
            u.actionPoints = 2;

            Ability GetResolved(string k) => abilityResolver != null ? abilityResolver(k) : null;

            switch (key.ToLower())
            {
                case "axe":
                    u.name = "Axe";
                    u.hp = u.hpMax = 140;
                    u.minDamage = 14;
                    u.maxDamage = 24;
                    u.moveSpeed = 1.0f;
                    u.Abilities.Add(GetResolved("culling") ?? MakeDefaultCulling());
                    break;

                case "sniper":
                    u.name = "Sniper";
                    u.hp = u.hpMax = 90;
                    u.minDamage = 8;
                    u.maxDamage = 14;
                    u.moveSpeed = 1.0f;
                    u.Abilities.Add(GetResolved("snipe") ?? MakeDefaultSnipe());
                    break;

                case "viper":
                    u.name = "Viper";
                    u.hp = u.hpMax = 110;
                    u.minDamage = 10;
                    u.maxDamage = 16;
                    u.moveSpeed = 1.0f;
                    u.Abilities.Add(GetResolved("viper_poison") ?? MakeDefaultViperPoison());
                    break;

                case "sven":
                    u.name = "Sven";
                    u.hp = u.hpMax = 130;
                    u.minDamage = 16;
                    u.maxDamage = 26;
                    u.moveSpeed = 1.0f;
                    u.Abilities.Add(GetResolved("sven_stun") ?? MakeDefaultSvenStun());
                    break;

                case "crystal":
                    u.name = "Crystal";
                    u.hp = u.hpMax = 80;
                    u.minDamage = 4;
                    u.maxDamage = 8;
                    u.moveSpeed = 1.0f;
                    u.Abilities.Add(GetResolved("crystal_heal") ?? MakeDefaultCrystalHeal());
                    break;

                case "lion":
                    u.name = "Lion";
                    u.hp = u.hpMax = 85;
                    u.minDamage = 6;
                    u.maxDamage = 12;
                    u.moveSpeed = 1.0f;
                    u.Abilities.Add(GetResolved("lion_nuke") ?? MakeDefaultLionNuke());
                    break;

                case "tide":
                    u.name = "Tide";
                    u.hp = u.hpMax = 150;
                    u.minDamage = 12;
                    u.maxDamage = 20;
                    u.moveSpeed = 0.9f;
                    u.Abilities.Add(GetResolved("tide_ravage") ?? MakeDefaultTideRavage());
                    break;

                case "drow":
                    u.name = "Drow";
                    u.hp = u.hpMax = 95;
                    u.minDamage = 9;
                    u.maxDamage = 15;
                    u.moveSpeed = 1.1f;
                    u.Abilities.Add(GetResolved("drow_shot") ?? MakeDefaultDrowShot());
                    break;

                default:
                    u.name = "Unit";
                    u.hp = u.hpMax = 100;
                    u.minDamage = 10;
                    u.maxDamage = 18;
                    break;
            }

            foreach (var a in u.Abilities)
                if (a.MaxLevel >= 1)
                    a.Level = 1;

            return u;
        }

        private static Ability MakeDefaultCulling() => new Ability("culling", "Culling Blade", 3,
            new int[] { 75, 100, 125 }, new float[] { 75f, 50f, 40f }, new int[] { 50, 100, 140 }, new float[] { 120f, 160f, 240f });

        private static Ability MakeDefaultSnipe() => new Ability("snipe", "Snipe", 4,
            new int[] { 60, 70, 80, 90 }, new float[] { 18f, 16f, 14f, 12f }, null, new float[] { 80f, 140f, 200f, 260f });

        private static Ability MakeDefaultViperPoison() => new Ability("viper_poison", "Viper Poison", 4,
            new int[] { 25, 35, 45, 55 }, new float[] { 12f, 11f, 10f, 9f }, new int[] { 6, 9, 12, 16 }, new float[] { 6f, 7f, 8f, 9f });

        private static Ability MakeDefaultSvenStun() => new Ability("sven_stun", "Storm Hammer", 4,
            new int[] { 30, 40, 50, 60 }, new float[] { 10f, 9f, 8f, 7f }, new int[] { 30, 50, 70, 100 }, new float[] { 1f, 1.25f, 1.5f, 1.75f });

        private static Ability MakeDefaultCrystalHeal() => new Ability("crystal_heal", "Crystal Heal", 4,
            new int[] { 30, 40, 50, 60 }, new float[] { 12f, 11f, 10f, 9f }, new int[] { 30, 50, 70, 100 }, null);

        private static Ability MakeDefaultLionNuke() => new Ability("lion_nuke", "Lion Nuke", 4,
            new int[] { 60, 80, 100, 120 }, new float[] { 20f, 18f, 16f, 14f }, new int[] { 80, 120, 180, 250 }, new float[] { 1f, 1.2f, 1.4f, 1.6f });

        private static Ability MakeDefaultTideRavage() => new Ability("tide_ravage", "Ravage", 3,
            new int[] { 80, 100, 120 }, new float[] { 90f, 60f, 45f }, new int[] { 60, 120, 200 }, new float[] { 2f, 3f, 4f });

        private static Ability MakeDefaultDrowShot() => new Ability("drow_shot", "Frost Arrow", 4,
            new int[] { 25, 35, 45, 55 }, new float[] { 14f, 13f, 12f, 11f }, new int[] { 10, 18, 26, 36 }, new float[] { 0.2f, 0.25f, 0.3f, 0.35f });
    }
}
