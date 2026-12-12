using MatchKitchen.Core.Board;
using MatchKitchen.Core.Matching;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class InputController : MonoBehaviour
    {
        [SerializeField] private BoardFitter fitter;

        private static readonly Color Selected = new Color32(255, 196, 44, 255);
        private static readonly Color Rejected = new Color32(255, 112, 111, 255);
        private static readonly Color Matched = new Color32(92, 232, 185, 255);

        private BoardState board;
        private BoardView view;
        private BoardGesture gesture;
        private Pointer pointer;
        private int pressLayout;
        private float rejectionEnds;
        private bool showingMatch;

        public void Initialize(BoardState state, BoardView boardView)
        {
            board = state;
            view = boardView;
            gesture = new BoardGesture(state);
            showingMatch = false;
            CancelInput();
        }

        // BoardFitter updates first, so picking uses the current screen layout.
        private void LateUpdate()
        {
            if (gesture == null || showingMatch) return;
            if (rejectionEnds > 0 && Time.unscaledTime >= rejectionEnds)
            {
                view.ClearHighlights();
                rejectionEnds = 0;
            }

            if (pointer == null)
            {
                var current = Pointer.current;
                if (current == null || !current.press.wasPressedThisFrame) return;
                pointer = current;
                pressLayout = fitter.LayoutVersion;
                rejectionEnds = 0;
                gesture.Press(fitter.ScreenToBoard(pointer.position.ReadValue()));
                ShowSelection();
            }

            // A fold or rotation must never turn a stationary finger into a swipe.
            if (!pointer.added || pressLayout != fitter.LayoutVersion ||
                (pointer is Touchscreen touch &&
                 touch.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled))
            {
                CancelInput();
                return;
            }

            if (!pointer.press.wasReleasedThisFrame) return;
            var move = gesture.Release(fitter.ScreenToBoard(pointer.position.ReadValue()));
            pointer = null;
            ShowSelection();
            if (move.HasValue) TrySwap(move.Value.From, move.Value.To);
        }

        private void TrySwap(CellPosition from, CellPosition to)
        {
            var result = SwapResolver.TrySwap(board, from, to);
            if (!result.Accepted)
            {
                view.Highlight(from, Rejected);
                view.Highlight(to, Rejected);
                rejectionEnds = Time.unscaledTime + 0.25f;
                return;
            }

            // Keep this step visible until the clear/fall presentation is connected.
            showingMatch = true;
            view.RefreshTile(board, from);
            view.RefreshTile(board, to);
            foreach (var cell in result.Matches)
                view.Highlight(cell, Matched);
        }

        private void ShowSelection()
        {
            view.ClearHighlights();
            if (gesture.Highlighted.HasValue) view.Highlight(gesture.Highlighted.Value, Selected);
        }

        private void CancelInput()
        {
            pointer = null;
            gesture?.Cancel();
            rejectionEnds = 0;
            if (view != null && !showingMatch) view.ClearHighlights();
        }

        private void OnDisable() => CancelInput();

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) CancelInput();
        }
    }
}
