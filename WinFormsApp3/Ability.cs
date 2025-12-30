using System;

namespace DOTA_CHESS__release_v1._0_
{
    // Универсальный класс умения 
    public class Ability
    {
        public string Key { get; private set; }
        public string Name { get; private set; }
        public int Level { get; set; }
        public int MaxLevel { get; private set; }

        public int[] ManaCost { get; private set; }
        public float[] Cooldown { get; private set; }
        public int[] IntValues { get; private set; }
        public float[] FloatValues { get; private set; }

        public float CooldownRemaining { get; set; }

        public Ability(string key, string name, int maxLevel, int[] manaCost, float[] cooldown, int[] intValues = null, float[] floatValues = null)
        {
            Key = key;
            Name = name;
            MaxLevel = maxLevel;
            ManaCost = NormalizeIntArray(manaCost, maxLevel);
            Cooldown = NormalizeFloatArray(cooldown, maxLevel);
            IntValues = NormalizeIntArray(intValues, maxLevel);
            FloatValues = NormalizeFloatArray(floatValues, maxLevel);
            Level = 0;
            CooldownRemaining = 0f;
        }

        private int[] NormalizeIntArray(int[] arr, int size)
        {
            var res = new int[size];
            if (arr != null) for (int i = 0; i < Math.Min(arr.Length, size); i++) res[i] = arr[i];
            return res;
        }

        private float[] NormalizeFloatArray(float[] arr, int size)
        {
            var res = new float[size];
            if (arr != null) for (int i = 0; i < Math.Min(arr.Length, size); i++) res[i] = arr[i];
            return res;
        }

        public bool IsReady() => Level > 0 && CooldownRemaining <= 0f;
        public int CurrentManaCost => (Level > 0) ? ManaCost[Math.Max(0, Level - 1)] : 0;
        public float CurrentCooldown => (Level > 0) ? Cooldown[Math.Max(0, Level - 1)] : 0f;
        public int CurrentInt(int fallback = 0) => (Level > 0 && IntValues != null) ? IntValues[Math.Max(0, Level - 1)] : fallback;
        public float CurrentFloat(float fallback = 0f) => (Level > 0 && FloatValues != null) ? FloatValues[Math.Max(0, Level - 1)] : fallback;

        public void TickCooldown(float seconds)
        {
            if (CooldownRemaining > 0f) CooldownRemaining = Math.Max(0f, CooldownRemaining - seconds);
        }

        public bool LevelUp()
        {
            if (Level < MaxLevel) { Level++; return true; }
            return false;
        }

        public void PutOnCooldown()
        {
            CooldownRemaining = CurrentCooldown;
        }
    }
}