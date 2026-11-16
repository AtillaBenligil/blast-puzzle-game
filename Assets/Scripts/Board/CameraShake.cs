using System.Collections;
using UnityEngine;

namespace DreamCase
{
    /// <summary>Shakes the camera for explosions with a random offset that decays to zero.</summary>
    public class CameraShake : MonoBehaviour
    {
        private Vector3 restPosition;
        private Coroutine running;

        private void Awake()
        {
            restPosition = transform.localPosition;
        }

        public void Shake(float amplitude, float duration)
        {
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(ShakeRoutine(amplitude, duration));
        }

        private IEnumerator ShakeRoutine(float amplitude, float duration)
        {
            yield return Tween.Run(duration, t =>
            {
                Vector2 offset = Random.insideUnitCircle * (amplitude * (1f - t));
                transform.localPosition = restPosition + new Vector3(offset.x, offset.y, 0f);
            });

            transform.localPosition = restPosition;
            running = null;
        }
    }
}
