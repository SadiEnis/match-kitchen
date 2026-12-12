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

        public int LayoutVersion { get; private set; }

        public Vector2 ScreenToBoard(Vector2 screenPoint) =>
            transform.InverseTransformPoint(ScreenToWorld(screenPoint));

        private Vector3 ScreenToWorld(Vector2 screenPoint)
        {
            float depth = transform.position.z - boardCamera.transform.position.z;
            return boardCamera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, depth));
        }

        private void Update()
        {
            Rect safeArea = Screen.safeArea;
            Rect viewport = boardCamera.pixelRect;
            Vector2 size = frame.size;
            if (safeArea == lastSafeArea && viewport == lastViewport && size == lastSize) return;
            if (safeArea.width <= 0 || safeArea.height <= 0 || viewport.height <= 0) return;

            Rect fit = BoardFit.Inside(safeArea, size.x, size.y);
            transform.position = ScreenToWorld(fit.center);
            float worldPerPixel = 2f * boardCamera.orthographicSize / viewport.height;
            transform.localScale = Vector3.one * (fit.height * worldPerPixel / size.y);

            lastSafeArea = safeArea;
            lastViewport = viewport;
            lastSize = size;
            LayoutVersion++;
        }
    }
}
