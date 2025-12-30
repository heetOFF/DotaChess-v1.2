using System;
using System.Collections.Generic;
using System.Linq;

namespace DOTA_CHESS__release_v1._0_
{
    public class DraftManager
    {
        public List<string> Pool { get; private set; }
        public List<string> PlayerPicks { get; private set; }
        public List<string> EnemyPicks { get; private set; }
        public int TeamSize { get; private set; }

        private Random rng = new Random();

        public DraftManager(IEnumerable<string> initialPool, int teamSize)
        {
            Pool = initialPool.ToList();
            PlayerPicks = new List<string>();
            EnemyPicks = new List<string>();
            TeamSize = teamSize;
        }

        public bool PlayerPick(string key)
        {
            if (!Pool.Contains(key)) return false;
            PlayerPicks.Add(key);
            Pool.Remove(key);
            return true;
        }

        public bool EnemyPickRandom()
        {
            if (Pool.Count == 0) return false;
            int idx = rng.Next(0, Pool.Count);
            var key = Pool[idx];
            EnemyPicks.Add(key);
            Pool.RemoveAt(idx);
            return true;
        }

        public bool IsDraftComplete => PlayerPicks.Count >= TeamSize && EnemyPicks.Count >= TeamSize;
    }
}