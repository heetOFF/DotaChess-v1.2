using System;
using System.Collections.Generic;

namespace DOTA_CHESS__release_v1._0_
{
    public class Game
    {
        public List<Player> players { get; set; }
        public Player currentPlayer { get; set; }
        public int turn { get; set; }

        private static readonly Random rng = new Random();

        public Game()
        {
            players = new List<Player>();
            currentPlayer = null;
            turn = 1;
        }

        public void NextTurn()
        {
            if (players == null || players.Count == 0) return;
            if (currentPlayer == null) { currentPlayer = players[0]; return; }
            int currentIndex = players.IndexOf(currentPlayer);
            if (currentIndex < 0) currentPlayer = players[0];
            else { currentPlayer = players[(currentIndex + 1) % players.Count]; turn++; }
        }

        public struct AttackResult { public int damageDealt; public bool helixTriggered; public bool defenderDead; }

        public AttackResult AttackUnit(Unit attacker, Unit defender)
        {
            var result = new AttackResult { damageDealt = 0, helixTriggered = false, defenderDead = false };
            if (attacker == null || defender == null) return result;
            if (!attacker.alive || !defender.alive) return result;
            if (attacker.minDamage > attacker.maxDamage) return result;

            int raw = rng.Next(attacker.minDamage, attacker.maxDamage + 1);
            int armor = defender.GetTotalArmor();
            int effective = Math.Max(0, raw - armor);
            defender.TakeDamage(effective);
            result.damageDealt = effective;
            defender.helixCounter++;
            if (defender.helixCounter >= defender.helixThreshold) { result.helixTriggered = true; defender.helixCounter = 0; }
            if (!defender.alive) result.defenderDead = true;
            return result;
        }
    }
}