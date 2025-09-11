using UnityEngine;
using System;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class GridOccupancyManager : MonoBehaviour
    {
        private bool[,] occupied;
        private GridConfig config;

        public event Action<int, int> OnCellFreed; // Sự kiện khi một ô được giải phóng

        public void Init(GridConfig config)
        {
            // Khởi tạo ma trận occupied dựa trên config
            this.config = config;
            occupied = new bool[config.rows, config.cols];
        }

        public void SetOccupied(int r, int c, bool value)
        {
            // Đặt trạng thái ô (occupied hoặc free)
            if (!InBounds(r, c)) return;

            bool wasOccupied = occupied[r, c];
            occupied[r, c] = value;

            // Nếu ô trước đây bị chiếm mà giờ được giải phóng, gọi sự kiện
            if (wasOccupied && !value)
            {
                OnCellFreed?.Invoke(r, c);
            }
        }

        public bool IsOccupied(int r, int c)
        {
            // Kiểm tra ô có bị chiếm không
            return InBounds(r, c) && occupied[r, c];
        }

        public bool[,] GetOccupiedGrid()
        {
            // Lấy toàn bộ ma trận occupied
            return occupied;
        }

        private bool InBounds(int r, int c)
        {
            // Kiểm tra chỉ số r,c có nằm trong grid không
            return r >= 0 && r < config.rows && c >= 0 && c < config.cols;
        }
    }
}
