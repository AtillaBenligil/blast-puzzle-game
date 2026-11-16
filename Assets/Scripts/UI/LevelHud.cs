using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DreamCase
{
    /// <summary>The bar at the top of a level: remaining goals on the left, remaining moves on the right.</summary>
    public class LevelHud : MonoBehaviour
    {
        private const int LowMovesThreshold = 5;
        private const float FlyDuration = 0.55f;

        [SerializeField] private GoalView[] goalViews;
        [SerializeField] private TMP_Text movesLabel;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private RectTransform flyLayer;

        private readonly Dictionary<GoalType, GoalView> viewsByGoal = new Dictionary<GoalType, GoalView>();
        private GameAssets assets;
        private Color normalMovesColor;

        // Where the goal icons sit inside the goal box, depending on how many goals the level has.
        private static readonly Vector2[][] Layouts =
        {
            new[] { Vector2.zero },
            new[] { new Vector2(-62f, 0f), new Vector2(62f, 0f) },
            new[] { new Vector2(-62f, 58f), new Vector2(62f, 58f), new Vector2(0f, -62f) }
        };

        private static readonly float[] Scales = { 1.25f, 0.9f, 0.82f };
        private static readonly Color LowMovesColor = new Color(0.82f, 0.13f, 0.1f);

        public void Initialize(GoalTracker goals, GameAssets gameAssets, int moves)
        {
            assets = gameAssets;
            normalMovesColor = movesLabel.color;

            int goalCount = Mathf.Min(goals.Remaining.Count, goalViews.Length);
            int index = 0;

            foreach (var goal in goals.Remaining)
            {
                if (index >= goalCount) break;

                GoalView view = goalViews[index];
                view.gameObject.SetActive(true);
                view.Bind(assets.GetGoalIcon(goal.Key), goal.Value);

                var rect = (RectTransform)view.transform;
                rect.anchoredPosition = Layouts[goalCount - 1][index];
                rect.localScale = Vector3.one * Scales[goalCount - 1];

                viewsByGoal[goal.Key] = view;
                index++;
            }

            for (int i = index; i < goalViews.Length; i++) goalViews[i].gameObject.SetActive(false);

            goals.Collected += OnGoalCollected;
            movesLabel.text = moves.ToString();
        }

        public void SetMoves(int moves)
        {
            movesLabel.text = Mathf.Max(0, moves).ToString();
            movesLabel.color = moves <= LowMovesThreshold ? LowMovesColor : normalMovesColor;

            // A small punch each time a move is spent draws the eye to the counter.
            StopCoroutine(nameof(PunchMoves));
            StartCoroutine(nameof(PunchMoves));
        }

        private IEnumerator PunchMoves()
        {
            Transform label = movesLabel.transform;
            label.localScale = Vector3.one * 1.25f;
            yield return Tween.Scale(label, Vector3.one, 0.2f, Ease.OutQuad);
        }

        private void OnGoalCollected(GoalType type, int remaining, Vector3 worldPosition)
        {
            if (!viewsByGoal.TryGetValue(type, out GoalView view)) return;
            StartCoroutine(FlyToGoal(type, view, remaining, worldPosition));
        }

        /// <summary>
        /// Flies the goal's icon from where it was collected on the board up to its HUD slot.
        /// The counter only changes when the icon arrives, so the number and the motion agree.
        /// </summary>
        private IEnumerator FlyToGoal(GoalType type, GoalView view, int remaining, Vector3 worldPosition)
        {
            var flyerObject = new GameObject("GoalFlyer", typeof(RectTransform));
            var rect = (RectTransform)flyerObject.transform;
            rect.SetParent(flyLayer, false);
            rect.sizeDelta = new Vector2(96f, 96f);

            var image = flyerObject.AddComponent<Image>();
            image.sprite = assets.GetGoalIcon(type);
            image.preserveAspect = true;
            image.raycastTarget = false;

            // The canvas is a screen-space overlay, so world positions map to it through screen points.
            Vector3 start = worldCamera.WorldToScreenPoint(worldPosition);
            Vector3 end = view.transform.position;
            start.z = end.z;

            // A sideways bulge turns the straight line into an arc.
            Vector3 bulge = Vector3.Cross(end - start, Vector3.forward).normalized
                            * (Screen.height * 0.08f * (Random.value < 0.5f ? -1f : 1f));

            yield return Tween.Run(FlyDuration, t =>
            {
                Vector3 position = Vector3.Lerp(start, end, t) + bulge * Mathf.Sin(t * Mathf.PI);
                rect.position = position;
                rect.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.6f, t);
            }, Ease.InOutQuad);

            Destroy(flyerObject);
            view.SetRemaining(remaining);
        }
    }
}
