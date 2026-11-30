using System.Collections.Generic;
using UnityEngine;

namespace BlueEscape
{
    /// <summary>Recalcula periodicamente A* hacia el jugador y recorre sus nodos.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class EnemyPathfinding : MonoBehaviour
    {
        [SerializeField] private PathfindingGrid grid;
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float speed = 2.5f;
        [SerializeField, Range(0.1f, 1f)] private float repathInterval = 0.25f;
        [SerializeField] private Color routeColor = new Color(1f, 0.4f, 0.35f, 0.72f);

        private readonly List<Vector2> path = new List<Vector2>();
        private readonly List<SpriteRenderer> markers = new List<SpriteRenderer>();
        private Rigidbody2D body;
        private Sprite markerSprite;
        private Material markerMaterial;
        private Transform markerRoot;
        private Vector2Int previousGoalCell;
        private float repathCountdown;
        private int waypointIndex;
        private bool routesVisible;
        private bool hasGoal;

        public void Configure(PathfindingGrid map, Transform player, float movementSpeed, Color markerColor)
        {
            grid = map;
            target = player;
            speed = movementSpeed;
            routeColor = markerColor;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            SpriteRenderer mainRenderer = GetComponent<SpriteRenderer>();
            markerSprite = mainRenderer.sprite;
            markerMaterial = mainRenderer.sharedMaterial;
        }

        private void FixedUpdate()
        {
            if (grid == null || target == null || !grid.IsReady) return;
            repathCountdown -= Time.fixedDeltaTime;
            Vector2 goal = target.position;
            Vector2Int cell = grid.WorldToCell(goal);
            if (!hasGoal || cell != previousGoalCell || repathCountdown <= 0f)
            {
                RecalculatePath(goal);
                previousGoalCell = cell;
                hasGoal = true;
                repathCountdown = repathInterval;
            }
            FollowPath();
        }

        private void RecalculatePath(Vector2 goal)
        {
            // En un camino recalculado se empieza desde la posicion actual.
            if (!AStarPathfinder.TryFindPath(grid, body.position, goal, path))
            {
                path.Clear();
                waypointIndex = 0;
                RefreshMarkers();
                return;
            }

            waypointIndex = path.Count > 1 ? 1 : 0;
            // Cuando el objetivo esta en una celda libre, ir a su posicion exacta.
            // Se evita este atajo si esta demasiado cerca de una pared inflada.
            if (path.Count > 0 && grid.IsWalkable(grid.WorldToCell(goal)))
            {
                path[path.Count - 1] = goal;
            }
            RefreshMarkers();
        }

        private void FollowPath()
        {
            if (path.Count == 0 || waypointIndex >= path.Count) return;
            const float tolerance = 0.09f;
            while (waypointIndex < path.Count &&
                   Vector2.Distance(body.position, path[waypointIndex]) < tolerance)
            {
                waypointIndex++;
            }
            if (waypointIndex >= path.Count) return;
            Vector2 destination = Vector2.MoveTowards(body.position, path[waypointIndex],
                speed * Time.fixedDeltaTime);
            body.MovePosition(grid.ClampInsideArena(destination));
        }

        public void ResetPath()
        {
            path.Clear();
            waypointIndex = 0;
            repathCountdown = 0f;
            hasGoal = false;
            RefreshMarkers();
        }

        public void SetRoutesVisible(bool visible)
        {
            routesVisible = visible;
            RefreshMarkers();
        }

        private void RefreshMarkers()
        {
            if (!routesVisible || markerSprite == null)
            {
                foreach (SpriteRenderer marker in markers)
                    if (marker != null) marker.gameObject.SetActive(false);
                return;
            }

            if (markerRoot == null)
            {
                GameObject root = new GameObject("Ruta A* - " + name);
                markerRoot = root.transform; // No hacerlo hijo del enemigo: la ruta debe quedarse fija.
            }

            for (int i = 0; i < path.Count; i++)
            {
                SpriteRenderer marker;
                if (i < markers.Count)
                {
                    marker = markers[i];
                }
                else
                {
                    GameObject dot = new GameObject("Nodo " + i);
                    dot.transform.SetParent(markerRoot, false);
                    marker = dot.AddComponent<SpriteRenderer>();
                    marker.sprite = markerSprite;
                    marker.sharedMaterial = markerMaterial;
                    marker.color = routeColor;
                    marker.sortingOrder = 1;
                    dot.transform.localScale = new Vector3(0.11f, 0.11f, 1f);
                    markers.Add(marker);
                }
                marker.transform.position = new Vector3(path[i].x, path[i].y, 0f);
                marker.gameObject.SetActive(true);
            }
            for (int i = path.Count; i < markers.Count; i++)
                markers[i].gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (markerRoot != null) Destroy(markerRoot.gameObject);
        }
    }
}
