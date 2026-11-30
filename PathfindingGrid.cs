using UnityEngine;

namespace BlueEscape
{
    /// <summary>
    /// Cuadricula invisible del escenario. Cada celda conoce si es transitable.
    /// Las paredes se expanden ligeramente para que los cuadrados no las rocen.
    /// </summary>
    public sealed class PathfindingGrid : MonoBehaviour
    {
        [Header("Dimensiones del escenario (unidades de Unity)")]
        [SerializeField] private Vector2 arenaSize = new Vector2(16f, 9.6f);
        [SerializeField, Min(0.1f)] private float cellSize = 0.4f;
        [SerializeField, Min(0f)] private float agentHalfSize = 0.29f;
        [SerializeField, Min(0f)] private float safetyMargin = 0.06f;
        [Header("Paredes: rectangulos en coordenadas del mundo")]
        [SerializeField] private Rect[] obstacleRects = new Rect[0];

        private bool[,] blocked;
        public int Columns { get; private set; }
        public int Rows { get; private set; }
        public Vector2 ArenaSize { get { return arenaSize; } }
        public float AgentHalfSize { get { return agentHalfSize; } }
        public bool IsReady { get { return blocked != null; } }

        public void Configure(Vector2 size, float cell, float halfAgent, Rect[] obstacles)
        {
            arenaSize = size;
            cellSize = cell;
            agentHalfSize = halfAgent;
            obstacleRects = obstacles ?? new Rect[0];
        }

        private void Awake()
        {
            BuildGrid();
        }

        public void BuildGrid()
        {
            Columns = Mathf.Max(1, Mathf.RoundToInt(arenaSize.x / cellSize));
            Rows = Mathf.Max(1, Mathf.RoundToInt(arenaSize.y / cellSize));
            blocked = new bool[Columns, Rows];
            float clearance = agentHalfSize + safetyMargin;

            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    Vector2 world = CellToWorld(new Vector2Int(x, y));
                    bool outside = Mathf.Abs(world.x) > arenaSize.x * 0.5f - clearance ||
                                   Mathf.Abs(world.y) > arenaSize.y * 0.5f - clearance;
                    bool insideWall = false;

                    foreach (Rect wall in obstacleRects)
                    {
                        if (world.x >= wall.xMin - clearance && world.x <= wall.xMax + clearance &&
                            world.y >= wall.yMin - clearance && world.y <= wall.yMax + clearance)
                        {
                            insideWall = true;
                            break;
                        }
                    }
                    blocked[x, y] = outside || insideWall;
                }
            }
        }

        public Vector2Int WorldToCell(Vector2 world)
        {
            int x = Mathf.FloorToInt((world.x + arenaSize.x * 0.5f) / cellSize);
            int y = Mathf.FloorToInt((world.y + arenaSize.y * 0.5f) / cellSize);
            return new Vector2Int(Mathf.Clamp(x, 0, Columns - 1), Mathf.Clamp(y, 0, Rows - 1));
        }

        public Vector2 CellToWorld(Vector2Int cell)
        {
            return new Vector2(
                -arenaSize.x * 0.5f + (cell.x + 0.5f) * cellSize,
                -arenaSize.y * 0.5f + (cell.y + 0.5f) * cellSize);
        }

        public bool IsWalkable(int x, int y)
        {
            return blocked != null && x >= 0 && x < Columns && y >= 0 && y < Rows && !blocked[x, y];
        }

        public bool IsWalkable(Vector2Int cell)
        {
            return IsWalkable(cell.x, cell.y);
        }

        // Si el objetivo esta muy cerca de una pared, se usa la celda libre mas proxima.
        public bool FindNearestWalkable(Vector2 world, out Vector2Int result)
        {
            Vector2Int candidate = WorldToCell(world);
            if (IsWalkable(candidate))
            {
                result = candidate;
                return true;
            }

            result = candidate;
            float bestDistance = float.PositiveInfinity;
            bool found = false;
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    if (!IsWalkable(x, y)) continue;
                    float distance = ((Vector2)CellToWorld(new Vector2Int(x, y)) - world).sqrMagnitude;
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        result = new Vector2Int(x, y);
                        found = true;
                    }
                }
            }
            return found;
        }

        public Vector2 ClampInsideArena(Vector2 target)
        {
            float margin = agentHalfSize + 0.025f;
            return new Vector2(
                Mathf.Clamp(target.x, -arenaSize.x * 0.5f + margin, arenaSize.x * 0.5f - margin),
                Mathf.Clamp(target.y, -arenaSize.y * 0.5f + margin, arenaSize.y * 0.5f - margin));
        }
    }
}
