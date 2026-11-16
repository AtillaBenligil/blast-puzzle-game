using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Base class for level goals. Every obstacle registers how much it contributes to its
    /// goal and reports progress to the GoalTracker as it is damaged.
    /// </summary>
    public abstract class ObstacleItem : BoardItem
    {
        public abstract GoalType GoalType { get; }

        /// <summary>How many goal points this obstacle is worth (a chalice box holds 10 chalices).</summary>
        public virtual int GoalAmount => 1;

        /// <summary>Reports collected goal points and where on the board they came from, for the HUD fly animation.</summary>
        protected void ReportProgress(int amount, Vector3 worldPosition)
        {
            Context.Goals.Collect(GoalType, amount, worldPosition);
        }
    }
}
