using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// A small pooled particle system for sprite shards. Each shard is a SpriteRenderer moved by
    /// code with gravity, spin and fade, so bursts cost no allocations once the pool is warm.
    /// </summary>
    public class EffectsPlayer : MonoBehaviour
    {
        private const int SortingOrder = 6000;
        private const float Gravity = 14f;

        private class Shard
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Velocity;
            public float Spin;
            public float Age;
            public float Lifetime;
            public float StartScale;
            public bool UseGravity;
        }

        private readonly List<Shard> active = new List<Shard>();
        private readonly Stack<Shard> pool = new Stack<Shard>();

        public void Burst(Sprite sprite, Vector3 position, int count, float speed = 4f, float scale = 0.45f)
        {
            if (sprite == null) return;
            for (int i = 0; i < count; i++) Emit(sprite, position, RandomVelocity(speed), scale, 0.55f, true);
        }

        public void Burst(Sprite[] sprites, Vector3 position, int count, float speed = 4f, float scale = 0.6f)
        {
            if (sprites == null || sprites.Length == 0) return;
            for (int i = 0; i < count; i++)
            {
                Emit(sprites[i % sprites.Length], position, RandomVelocity(speed), scale, 0.6f, true);
            }
        }

        /// <summary>Emits one shard that drifts instead of falling, used for rocket trails and flashes.</summary>
        public void Puff(Sprite sprite, Vector3 position, Vector2 velocity, float scale, float lifetime)
        {
            if (sprite == null) return;
            Emit(sprite, position, velocity, scale, lifetime, false);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Shard shard = active[i];
                shard.Age += deltaTime;
                if (shard.Age >= shard.Lifetime)
                {
                    shard.Renderer.enabled = false;
                    active.RemoveAt(i);
                    pool.Push(shard);
                    continue;
                }

                if (shard.UseGravity) shard.Velocity.y -= Gravity * deltaTime;
                shard.Transform.position += (Vector3)(shard.Velocity * deltaTime);
                shard.Transform.Rotate(0f, 0f, shard.Spin * deltaTime);

                // Shards stay solid for the first half of their life, then shrink and fade out.
                float life = shard.Age / shard.Lifetime;
                float fade = 1f - Mathf.Clamp01((life - 0.5f) * 2f);
                shard.Renderer.color = new Color(1f, 1f, 1f, fade);
                shard.Transform.localScale = Vector3.one * (shard.StartScale * (0.6f + 0.4f * fade));
            }
        }

        private void Emit(Sprite sprite, Vector3 position, Vector2 velocity, float scale, float lifetime, bool useGravity)
        {
            Shard shard = pool.Count > 0 ? pool.Pop() : CreateShard();
            shard.Renderer.sprite = sprite;
            shard.Renderer.enabled = true;
            shard.Renderer.color = Color.white;
            shard.Transform.position = position + (Vector3)(Random.insideUnitCircle * 0.2f);
            shard.Transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            shard.Velocity = velocity;
            shard.Spin = useGravity ? Random.Range(-360f, 360f) : Random.Range(-60f, 60f);
            shard.Age = 0f;
            shard.Lifetime = lifetime * Random.Range(0.8f, 1.2f);
            shard.StartScale = scale * Random.Range(0.7f, 1.1f);
            shard.UseGravity = useGravity;
            shard.Transform.localScale = Vector3.one * shard.StartScale;
            active.Add(shard);
        }

        private Shard CreateShard()
        {
            var shardObject = new GameObject("Shard");
            shardObject.transform.SetParent(transform, false);
            var spriteRenderer = shardObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = SortingOrder;
            return new Shard { Transform = shardObject.transform, Renderer = spriteRenderer };
        }

        private static Vector2 RandomVelocity(float speed)
        {
            // Biased upwards so shards arc before gravity pulls them down.
            Vector2 direction = Random.insideUnitCircle.normalized;
            return new Vector2(direction.x, direction.y * 0.8f + 0.6f) * (speed * Random.Range(0.5f, 1f));
        }
    }
}
