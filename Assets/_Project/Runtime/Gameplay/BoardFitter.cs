using UnityEngine;

namespace MatchKitchen.Runtime.Gameplay
{
    // The camera covers the full screen. This root has no scaled parent.
    public sealed class BoardFitter : MonoBehaviour
    {
        [SerializeField] private Camera boardCamera;
        [SerializeField] private SpriteRenderer frame;

        private Rect lastSafeArea;
        private Rect lastViewport;
        private Vector2 lastSize;

        private void LateUpdate()
        {
            Rect safeArea = Screen.safeArea;
            Rect viewport = boardCamera.pixelRect;
            Vector2 size = frame.size;
            if (safeArea == lastSafeArea && viewport == lastViewport && size == lastSize) return;
            if (safeArea.width <= 0 || safeArea.height <= 0 || viewport.height <= 0) return;

            Rect fit = BoardFit.Inside(safeArea, size.x, size.y);
            float depth = transform.position.z - boardCamera.transform.position.z;
            transform.position = boardCamera.ScreenToWorldPoint(new Vector3(fit.center.x, fit.center.y, depth));
            float worldPerPixel = 2f * boardCamera.orthographicSize / viewport.height;
            transform.localScale = Vector3.one * (fit.height * worldPerPixel / size.y);

            lastSafeArea = safeArea;
            lastViewport = viewport;
            lastSize = size;
        }
    }
}
