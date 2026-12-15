using MatchKitchen.Core.Board;
using MatchKitchen.Runtime.Data;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardLayoutAsset layout;
        [SerializeField] private BoardView boardView;
        [SerializeField] private InputController boardInput;
        [SerializeField] private SwapAnimator swapAnimator;
        [SerializeField, Tooltip("Enable to replay the same sequence on every preview restart.")]
        private bool useFixedSeed;
        [SerializeField, Tooltip("Used only when Use Fixed Seed is enabled.")]
        private int previewSeed = 42;
        private int activeSeed;

        public BoardState Board { get; private set; }

        private void Start()
        {
            Board = layout.ToDefinition().CreateState();
            boardView.Build(Board);
            InitializeInteraction();
        }

        [ContextMenu("Restart Swap Preview")]
        private void RestartSwapPreview()
        {
            if (!Application.isPlaying || Board == null) return;
            Board = Board.Definition.CreateState();
            boardView.Refresh(Board);
            InitializeInteraction();
        }

        private void InitializeInteraction()
        {
            // An already open scene can predate the animator and its serialized link.
            if (swapAnimator == null && !TryGetComponent(out swapAnimator))
                swapAnimator = gameObject.AddComponent<SwapAnimator>();

            activeSeed = useFixedSeed ? previewSeed : System.Guid.NewGuid().GetHashCode();
            swapAnimator.Initialize(Board, boardView, layout.ToIngredientPool(), new SeededRandomSource(activeSeed));
            boardInput.Initialize(Board, boardView, swapAnimator);
        }

#if UNITY_EDITOR
        [ContextMenu("Log Last Refill")]
        private void LogLastRefill()
        {
            if (!Application.isPlaying || swapAnimator == null) return;
            var refill = swapAnimator.LastRefill;
            var log = new System.Text.StringBuilder($"Seed {activeSeed}");
            if (refill == null) log.Append(" — Henüz dolum yapılmadı.");
            else
            {
                foreach (var spawn in refill.Spawns)
                    log.AppendLine().Append($"{spawn.To}  Üretilen {spawn.IngredientId}  Görsel {boardView.SpriteNameAt(spawn.To)}");
            }
            Debug.Log(log.ToString(), this);
        }
#endif
    }
}
