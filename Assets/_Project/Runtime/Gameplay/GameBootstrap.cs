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

        public BoardState Board { get; private set; }

        private void Start()
        {
            Board = layout.ToDefinition().CreateState();
            boardView.Build(Board);
            boardInput.Initialize(Board, boardView);
        }

        [ContextMenu("Restart Swap Preview")]
        private void RestartSwapPreview()
        {
            if (!Application.isPlaying || Board == null) return;
            Board = Board.Definition.CreateState();
            boardView.Refresh(Board);
            boardInput.Initialize(Board, boardView);
        }
    }
}
