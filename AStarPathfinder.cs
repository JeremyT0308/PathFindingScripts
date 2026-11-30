using System.Collections.Generic;
using UnityEngine;

namespace BlueEscape
{
    /// <summary>
    /// A* sobre una cuadricula de ocho direcciones.
    /// g: costo recorrido; h: estimacion hasta el objetivo (distancia octil);
    /// f = g + h. Impide cortar esquinas de las paredes.
    /// </summary>
    public static class AStarPathfinder
    {
        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0),
            new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1),
            new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        public static bool TryFindPath(PathfindingGrid grid, Vector2 start, Vector2 destination,
            List<Vector2> output)
        {
            output.Clear();
            if (grid == null || !grid.IsReady) return false;
            Vector2Int from, to;
            if (!grid.FindNearestWalkable(start, out from) ||
                !grid.FindNearestWalkable(destination, out to)) return false;

            int width = grid.Columns;
            int total = width * grid.Rows;
            int startIndex = Index(from, width);
            int goalIndex = Index(to, width);
            float[] g = new float[total];
            int[] parent = new int[total];
            bool[] closed = new bool[total];
            for (int i = 0; i < total; i++)
            {
                g[i] = float.PositiveInfinity;
                parent[i] = -1;
            }

            MinHeap open = new MinHeap();
            g[startIndex] = 0f;
            open.Push(startIndex, Heuristic(from, to));

            while (open.Count > 0)
            {
                int current = open.Pop();
                if (closed[current]) continue;
                if (current == goalIndex)
                {
                    Reconstruct(parent, current, width, grid, output);
                    return true;
                }
                closed[current] = true;
                int cx = current % width;
                int cy = current / width;

                for (int i = 0; i < Directions.Length; i++)
                {
                    int dx = Directions[i].x;
                    int dy = Directions[i].y;
                    int nx = cx + dx;
                    int ny = cy + dy;
                    if (!grid.IsWalkable(nx, ny)) continue;

                    bool diagonal = dx != 0 && dy != 0;
                    if (diagonal && (!grid.IsWalkable(cx + dx, cy) ||
                                     !grid.IsWalkable(cx, cy + dy))) continue;

                    int next = nx + ny * width;
                    if (closed[next]) continue;
                    float tentative = g[current] + (diagonal ? 1.41421356f : 1f);
                    if (tentative >= g[next]) continue;

                    g[next] = tentative;
                    parent[next] = current;
                    open.Push(next, tentative + Heuristic(new Vector2Int(nx, ny), to));
                }
            }
            return false;
        }

        private static int Index(Vector2Int cell, int width)
        {
            return cell.x + cell.y * width;
        }

        private static float Heuristic(Vector2Int a, Vector2Int b)
        {
            int dx = Mathf.Abs(a.x - b.x);
            int dy = Mathf.Abs(a.y - b.y);
            return Mathf.Max(dx, dy) + 0.41421356f * Mathf.Min(dx, dy);
        }

        private static void Reconstruct(int[] parent, int current, int width,
            PathfindingGrid grid, List<Vector2> output)
        {
            while (current != -1)
            {
                output.Add(grid.CellToWorld(new Vector2Int(current % width, current / width)));
                current = parent[current];
            }
            output.Reverse();
        }

        // Cola de prioridad (monticulo binario). Evita ordenar toda la lista abierta.
        private sealed class MinHeap
        {
            private struct Entry
            {
                public int Node;
                public float Priority;
                public Entry(int node, float priority) { Node = node; Priority = priority; }
            }

            private readonly List<Entry> elements = new List<Entry>();
            public int Count { get { return elements.Count; } }

            public void Push(int node, float priority)
            {
                elements.Add(new Entry(node, priority));
                int i = elements.Count - 1;
                while (i > 0)
                {
                    int p = (i - 1) / 2;
                    if (elements[p].Priority <= elements[i].Priority) break;
                    Entry temp = elements[p]; elements[p] = elements[i]; elements[i] = temp;
                    i = p;
                }
            }

            public int Pop()
            {
                int result = elements[0].Node;
                int last = elements.Count - 1;
                elements[0] = elements[last];
                elements.RemoveAt(last);
                int i = 0;
                while (true)
                {
                    int l = i * 2 + 1;
                    int r = l + 1;
                    if (l >= elements.Count) break;
                    int small = r < elements.Count && elements[r].Priority < elements[l].Priority ? r : l;
                    if (elements[i].Priority <= elements[small].Priority) break;
                    Entry temp = elements[i]; elements[i] = elements[small]; elements[small] = temp;
                    i = small;
                }
                return result;
            }
        }
    }
}
