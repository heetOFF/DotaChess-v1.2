using System;

namespace DOTA_CHESS__release_v1._0_
{
    public class Effect
    {
        public string Name { get; set; }
        public float Duration { get; set; }
        public float Remaining { get; set; }

        public Action<Unit> OnApply { get; set; }
        public Action<Unit> OnExpire { get; set; }

        public Effect(string name, float duration, Action<Unit> onApply = null, Action<Unit> onExpire = null)
        {
            Name = name; Duration = duration; Remaining = duration; OnApply = onApply; OnExpire = onExpire;
        }
    }
}