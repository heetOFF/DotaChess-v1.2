using System.Collections.Generic;

namespace DOTA_CHESS__release_v1._0_
{
    public class Player
    {
        public string name { get; set; }
        public bool isAI { get; set; }
        public List<Unit> heroes { get; set; }
        public ComplexAI complexity { get; set; }

        public Player()
        {
            heroes = new List<Unit>();
            complexity = ComplexAI.Medium;
        }
    }

    public enum ComplexAI { Easy = 0, Medium = 1, Hard = 2 }

    public class ForestCreep : Unit
    {
        public ForestCreep()
        {
            name = "Forest Creep";
            hp = 50; hpMax = 50; minDamage = 5; maxDamage = 10;
        }
    }
}