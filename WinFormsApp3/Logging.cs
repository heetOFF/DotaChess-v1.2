using System;
using System.Collections.Generic;

namespace DOTA_CHESS__release_v1._0_
{
    public class Logging
    {
        private List<string> historyEvents { get; set; }
        private const int MAX_LOG = 500;

        public Logging() { historyEvents = new List<string>(); }

        public void AddEvents(TypeEvent type, string description)
        {
            string timeLabel = DateTime.Now.ToString("HH:mm:ss");
            string message = $"[{timeLabel}] {type}: {description}";
            historyEvents.Add(message);
            if (historyEvents.Count > MAX_LOG) historyEvents.RemoveAt(0);
        }

        public List<string> TakeAllEvents() => new List<string>(historyEvents);
        public List<string> TakeLastEvents(int count) { int start = Math.Max(0, historyEvents.Count - count); return historyEvents.GetRange(start, historyEvents.Count - start); }
        public void ClearLog() => historyEvents.Clear();
    }

    public enum TypeEvent { GameStart, GameEnd, PlayerAction, UnitDamage, UnitDeath, UnitMove, Warning, Error }
}