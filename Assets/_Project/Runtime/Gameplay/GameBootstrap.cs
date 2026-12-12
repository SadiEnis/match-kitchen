using MatchKitchen.Core.Board;
using MatchKitchen.Runtime.Data;
using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardLayoutAsset layout;
        [SerializeField] private BoardView boardView;

        public BoardState Board { get; private set; }

        private void Start()
        {
            Board = layout.ToDefinition().CreateState();
            boardView.Build(Board);
        }
    }
}
