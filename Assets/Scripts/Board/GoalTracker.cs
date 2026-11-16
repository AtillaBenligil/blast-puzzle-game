using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>Counts how much of each goal is left and announces changes to the HUD.</summary>
    public class GoalTracker
    {
        private readonly Dictionary<GoalType, int> remaining = new Dictionary<GoalType, int>();

        /// <summary>Raised with the goal type, its new remaining amount, and the board position it was collected at.</summary>
        public event Action<GoalType, int, Vector3> Collected;

        public IReadOnlyDictionary<GoalType, int> Remaining => remaining;

        public bool AllCleared
        {
            get
            {
                foreach (var amount in remaining.Values)
                {
                    if (amount > 0) return false;
                }

                return true;
            }
        }

        public void Register(GoalType type, int amount)
        {
            remaining.TryGetValue(type, out int current);
            remaining[type] = current + amount;
        }

        public void Collect(GoalType type, int amount, Vector3 worldPosition = default)
        {
            if (!remaining.TryGetValue(type, out int current)) return;

            remaining[type] = Mathf.Max(0, current - amount);
            Collected?.Invoke(type, remaining[type], worldPosition);
        }
    }
}
