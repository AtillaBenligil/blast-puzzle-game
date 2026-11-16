using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamCase
{
    /// <summary>
    /// Runs one level from start to finish: builds the board from the level file, turns taps
    /// into moves, and decides when the level is won or lost.
    /// </summary>
    public class LevelController : MonoBehaviour
    {
        [SerializeField] private Board board;
        [SerializeField] private BoardLayout layout;
        [SerializeField] private BoardInput input;
        [SerializeField] private ExplosionSystem explosions;
        [SerializeField] private FallSystem fallSystem;
        [SerializeField] private EffectsPlayer effects;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private LevelHud hud;
        [SerializeField] private FailPopup failPopup;
        [SerializeField] private WinCelebration winCelebration;

        private LevelContext context;
        private BoardShuffler shuffler;
        private LevelData level;
        private int movesLeft;
        private bool acceptingInput;

        private void Start()
        {
            // Opening the scene directly after finishing everything replays the last level.
            int levelNumber = Mathf.Min(PlayerProgress.CurrentLevel, LevelRepository.LevelCount);
            level = LevelRepository.Load(levelNumber);
            if (level == null)
            {
                SceneManager.LoadScene(SceneNames.Main);
                return;
            }

            BuildLevel();

            input.CellTapped += OnCellTapped;
            failPopup.TryAgainRequested += () => SceneManager.LoadScene(SceneNames.Level);
            failPopup.CloseRequested += () => SceneManager.LoadScene(SceneNames.Main);
            StartCoroutine(PlayIntro());
        }

        /// <summary>Items pop in along a diagonal sweep; taps are accepted once the sweep has finished.</summary>
        private IEnumerator PlayIntro()
        {
            const float delayPerStep = 0.014f;
            float longestDelay = 0f;

            foreach (BoardItem item in board.AllItems())
            {
                float delay = (item.Cell.x + item.Cell.y) * delayPerStep;
                longestDelay = Mathf.Max(longestDelay, delay);
                item.PlayAppear(delay);
            }

            yield return new WaitForSeconds(longestDelay + 0.3f);
            yield return ContinueOrFail();
        }

        /// <summary>
        /// Hands control back to the player, shuffling first if the board has no valid move.
        /// If even a shuffle cannot produce one, the level cannot be finished and is failed.
        /// </summary>
        private IEnumerator ContinueOrFail()
        {
            bool playable = false;
            yield return shuffler.EnsurePlayable(result => playable = result);

            if (playable)
            {
                acceptingInput = true;
            }
            else
            {
                failPopup.Show();
            }
        }

        private void OnDestroy()
        {
            if (input != null) input.CellTapped -= OnCellTapped;
        }

        private void BuildLevel()
        {
            context = new LevelContext
            {
                Board = board,
                Assets = GameAssets.Instance,
                Explosions = explosions,
                Effects = effects,
                Goals = new GoalTracker(),
                CameraShake = cameraShake,
                Runner = this
            };
            context.Factory = new ItemFactory(context);
            explosions.Initialize(context);
            fallSystem.Initialize(context);
            shuffler = new BoardShuffler(context);

            board.Initialize(level.grid_width, level.grid_height);
            layout.Apply(board);

            // The grid list starts at the bottom-left cell and runs row by row to the top-right.
            for (int i = 0; i < level.grid.Length; i++)
            {
                var cell = new Vector2Int(i % level.grid_width, i / level.grid_width);
                BoardItem item = context.Factory.CreateFromCode(level.grid[i]);
                if (item == null) continue;

                board.Place(item, cell);
                if (item is ObstacleItem obstacle)
                {
                    context.Goals.Register(obstacle.GoalType, obstacle.GoalAmount);
                }
            }

            MatchFinder.RefreshHints(board);

            movesLeft = level.move_count;
            hud.Initialize(context.Goals, context.Assets, movesLeft);
        }

        private void OnCellTapped(Vector2Int cell)
        {
            if (!acceptingInput) return;

            BoardItem item = board.GetItem(cell);
            if (item == null) return;

            if (!item.CanBeTapped())
            {
                item.PlayRejected();
                return;
            }

            StartCoroutine(PlayMove(item));
        }

        /// <summary>One full move: the tap's effect, every explosion it causes, then gravity, then the result.</summary>
        private IEnumerator PlayMove(BoardItem item)
        {
            acceptingInput = false;
            movesLeft--;
            hud.SetMoves(movesLeft);

            yield return item.OnTapped();
            yield return new WaitWhile(() => explosions.IsBusy);
            yield return fallSystem.CollapseAndFill();

            MatchFinder.RefreshHints(board);

            if (context.Goals.AllCleared)
            {
                yield return Win();
            }
            else if (movesLeft <= 0)
            {
                failPopup.Show();
            }
            else
            {
                yield return ContinueOrFail();
            }
        }

        private IEnumerator Win()
        {
            PlayerProgress.CompleteLevel(level.level_number);
            yield return winCelebration.Play();
            SceneManager.LoadScene(SceneNames.Main);
        }
    }
}
