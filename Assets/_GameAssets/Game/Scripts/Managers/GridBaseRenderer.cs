using Com.Hapiga.CoffeeMoe.Common;
using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class GridBaseRenderer : MonoBehaviour
    {
        public GameObject basePrefab;
        public GameObject[] wallPrefabs = new GameObject[16];
        [HideInInspector] public GridConfig config;

        public void RenderBase(GridConfig gridConfig)
        {
            // Render toàn bộ base và wall dựa trên cấu hình grid
            ClearBase();
            config = gridConfig;
            if (!IsConfigValid()) return;

            float totalWidth = (config.cols - 1) * config.cellSpacing;
            Vector3 centerOffset = new Vector3(totalWidth / 2f, 0, 0);

            for (int r = 0; r < config.rows; r++)
            {
                for (int c = 0; c < config.cols; c++)
                {
                    int index = r * config.cols + c;
                    if (index >= config.layout.Length) continue;
                    Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, 0) - centerOffset;
                    if (config.layout[index] != 0) RenderCell(r, c, pos);
                    else RenderWall(r, c, pos);
                }
            }
        }

        private bool IsConfigValid()
        {
            // Kiểm tra cấu hình grid có hợp lệ hay không
            if (config == null || config.layout == null) return false;
            if (config.layout.Length != config.rows * config.cols) return false;
            return true;
        }

        private void RenderCell(int r, int c, Vector3 pos)
        {
            // Tạo cell tại vị trí r,c
            GameObject cell = PoolManager.Instance.Get(basePrefab, transform);
            cell.transform.localPosition = pos;
            cell.name = $"Base_{r}_{c}";
        }

        private void RenderWall(int r, int c, Vector3 pos)
        {
            // Tạo wall tại vị trí r,c dựa trên code wall
            int code = CalculateWallCode(r, c);
            if (wallPrefabs != null && code >= 0 && code < wallPrefabs.Length && wallPrefabs[code] != null)
            {
                GameObject wall = PoolManager.Instance.Get(wallPrefabs[code], transform);
                pos.z = -0.01f;
                wall.transform.localPosition = pos;
                wall.name = $"Wall_{r}_{c}";
            }
        }

        private int CalculateWallCode(int r, int c)
        {
            // Tính mã wall dựa trên các ô lân cận
            int code = 0;
            if (r == 0) code |= 1 << 3;
            else if (config.layout[(r - 1) * config.cols + c] != 0) code |= 1 << 3;
            if (r < config.rows - 1 && config.layout[(r + 1) * config.cols + c] != 0) code |= 1 << 2;
            if (c > 0 && config.layout[r * config.cols + (c - 1)] != 0) code |= 1 << 1;
            if (c < config.cols - 1 && config.layout[r * config.cols + (c + 1)] != 0) code |= 1 << 0;
            return code;
        }

        private void ClearBase()
        {
            // Xóa tất cả child hiện tại của grid và trả về pool
            List<GameObject> children = new List<GameObject>();
            foreach (Transform child in transform) children.Add(child.gameObject);
            foreach (var obj in children) PoolManager.Instance.Return(obj);
        }
    }

    [System.Serializable]
    public class GridConfig
    {
        public int rows;
        public int cols;
        public float cellSpacing;
        public int[] layout;
    }

    [System.Serializable]
    public class LevelConfig
    {
        public GridConfig sharedGrid;
        public GridConfig fabricGrid;
    }
}
