using UnityEngine;
using System.Collections.Generic;

public class GridPathFinder
{
    private int rows, cols;
    private int[] layout;
    private bool[,] occupied;

    public GridPathFinder(int rows, int cols, int[] layout, bool[,] occupied)
    {
        this.rows = rows;
        this.cols = cols;
        this.layout = layout;
        this.occupied = occupied;
    }

    public bool HasPathToTop(int sr, int sc)
    {
        bool[,] visited = new bool[rows, cols];
        Queue<(int r, int c)> q = new Queue<(int r, int c)>();
        q.Enqueue((sr, sc));
        visited[sr, sc] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (q.Count > 0)
        {
            var (r, c) = q.Dequeue();

            if (r == 0) return true;

            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i];
                int nc = c + dc[i];
                if (InBounds(nr, nc) && !visited[nr, nc] && IsWalkable(nr, nc))
                {
                    visited[nr, nc] = true;
                    q.Enqueue((nr, nc));
                }
            }
        }
        return false;
    }


    private bool InBounds(int r, int c)
    {
        return r >= 0 && r < rows && c >= 0 && c < cols;
    }

    private bool IsWalkable(int r, int c)
    {
        int index = r * cols + c;
        bool hasBase = layout[index] != 0;
        bool hasObj = occupied != null && occupied[r, c];
        return hasBase && !hasObj;
    }
}
