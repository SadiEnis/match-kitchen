using MatchKitchen.Core.Board;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MatchKitchen.Runtime.Gameplay
{
    public sealed class InputController : MonoBehaviour
    {
        [SerializeField] private BoardFitter fitter;

        private static readonly Color Selected = new Color32(255, 196, 44, 255);

        private SwapAnimator swaps;
        private BoardView view;
        private BoardGesture gesture;
        private Pointer pointer;
        private int pressLayout;

        public void Initialize(BoardState state, BoardView boardView, SwapAnimator swapAnimator)
        {
            swaps = swapAnimator;
            view = boardView;
            gesture = new BoardGesture(state);
            CancelInput();
        }

        // BoardFitter updates first, so picking uses the current screen layout.
        private void LateUpdate()
        {
            if (gesture == null || swaps.InputLocked) return;

            if (pointer == null)
            {
                var current = Pointer.current;
                if (current == null || !current.press.wasPressedThisFrame) return;
                pointer = current;
                pressLayout = fitter.LayoutVersion;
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
            if (move.HasValue) swaps.TrySwap(move.Value.From, move.Value.To);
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
            if (view != null && swaps != null && !swaps.InputLocked) view.ClearHighlights();
        }

        private void OnDisable() => CancelInput();

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) CancelInput();
        }
    }
}
