using UnityEngine;

namespace BlueEscape
{
    /// <summary>Muestra toda la arena aunque cambie la relacion de aspecto de Game.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class ArenaCamera : MonoBehaviour
    {
        [SerializeField] private Vector2 arenaSize = new Vector2(16f, 9.6f);
        [SerializeField, Min(0f)] private float padding = 0.5f;
        private Camera viewCamera;

        public void Configure(Vector2 size, float extraSpace)
        {
            arenaSize = size;
            padding = extraSpace;
        }

        private void Awake() { viewCamera = GetComponent<Camera>(); }
        private void LateUpdate()
        {
            if (viewCamera == null) return;
            float aspect = Mathf.Max(0.1f, viewCamera.aspect);
            viewCamera.orthographicSize = Mathf.Max(
                arenaSize.y * 0.5f + padding,
                (arenaSize.x * 0.5f + padding) / aspect);
        }
    }
}
