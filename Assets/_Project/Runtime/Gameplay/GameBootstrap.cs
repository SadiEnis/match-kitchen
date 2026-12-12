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

            swapAnimator.Initialize(Board, boardView);
            boardInput.Initialize(Board, boardView, swapAnimator);
        }
    }
}
