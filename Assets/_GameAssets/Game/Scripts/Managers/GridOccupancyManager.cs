using UnityEngine;

public class GridOccupancyManager : MonoBehaviour
{
    private bool[,] occupied;
    private GridConfig config;

    public void Init(GridConfig config)
    {
        this.config = config;
        occupied = new bool[config.rows, config.cols];
    }

    public void SetOccupied(int r, int c, bool value)
    {
        if (InBounds(r, c))
            occupied[r, c] = value;
    }

    public bool IsOccupied(int r, int c)
    {
        return InBounds(r, c) && occupied[r, c];
    }

    public bool[,] GetOccupiedGrid()
    {
        return occupied;
    }

    private bool InBounds(int r, int c)
    {
        return r >= 0 && r < config.rows && c >= 0 && c < config.cols;
    }
}
