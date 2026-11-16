using UnityEngine;

namespace DreamCase
{
    public enum DamageType
    {
        /// <summary>A cube group was blasted next to the item.</summary>
        Blast,

        /// <summary>A special item explosion reached the item.</summary>
        Explosion
    }

    /// <summary>
    /// Identifies one blast or one explosion. Items compare the reference to tell
    /// "the same blast hit me again" apart from "a new blast hit me".
    /// </summary>
    public class DamageSource
    {
        public DamageType Type { get; }

        public DamageSource(DamageType type)
        {
            Type = type;
        }
    }

    /// <summary>
    /// The services an item needs while a level is running. It is passed to every item
    /// by the factory, which keeps items free of singletons and scene lookups.
    /// </summary>
    public class LevelContext
    {
        public Board Board;
        public GameAssets Assets;
        public ItemFactory Factory;
        public ExplosionSystem Explosions;
        public EffectsPlayer Effects;
        public GoalTracker Goals;
        public CameraShake CameraShake;

        /// <summary>A MonoBehaviour that outlives individual items, used to run their coroutines.</summary>
        public MonoBehaviour Runner;
    }
}
