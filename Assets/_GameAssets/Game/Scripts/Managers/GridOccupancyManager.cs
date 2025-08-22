using UnityEngine;
using System;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class GridOccupancyManager : MonoBehaviour
    {
        private bool[,] occupied;
        private GridConfig config;

        public event Action<int, int> OnCellFreed;

        public void Init(GridConfig config)
        {
            this.config = config;
            occupied = new bool[config.rows, config.cols];
        }

        public void SetOccupied(int r, int c, bool value)
        {
            if (!InBounds(r, c)) return;

            bool wasOccupied = occupied[r, c];
            occupied[r, c] = value;

            if (wasOccupied && !value)
            {
                OnCellFreed?.Invoke(r, c);
            }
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
}
