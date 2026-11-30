using UnityEngine;

namespace BlueEscape
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 4.2f;
        [SerializeField] private PathfindingGrid grid;
        private Rigidbody2D body;
        private Vector2 movement;

        public void Configure(PathfindingGrid map, float movementSpeed)
        {
            grid = map;
            speed = movementSpeed;
        }

        private void Awake() { body = GetComponent<Rigidbody2D>(); }

        private void Update() { movement = KeyboardControls.ReadMovement(); }

        private void FixedUpdate()
        {
            if (grid == null) return;
            Vector2 destination = body.position + movement * speed * Time.fixedDeltaTime;
            body.MovePosition(grid.ClampInsideArena(destination));
        }

        public void Teleport(Vector2 destination)
        {
            if (body == null) body = GetComponent<Rigidbody2D>();
            body.position = destination;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            movement = Vector2.zero;
        }
    }
}
