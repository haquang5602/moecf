using Com.Hapiga.CoffeeMoe.Common;
using System;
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
            ClearBase();

            config = gridConfig;
            if (config == null || config.layout == null)
            {
                Debug.LogError("Shared Grid không có dữ liệu!");
                return;
            }

            float totalWidth = (config.cols - 1) * config.cellSpacing;
            Vector3 centerOffset = new Vector3(totalWidth / 2f, 0, 0);

            for (int r = 0; r < config.rows; r++)
            {
                for (int c = 0; c < config.cols; c++)
                {
                    int index = r * config.cols + c;
                    if (index >= config.layout.Length) continue;

                    Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, 0);
                    pos -= centerOffset;

                    if (config.layout[index] != 0)
                    {
                        GameObject cell = PoolManager.Instance.Get(basePrefab, transform);
                        cell.transform.localPosition = pos;
                        cell.name = $"Base_{r}_{c}";
                    }
                    else
                    {
                        int code = 0;
                        // --- TOP ---
                        if (r == 0)
                        {
                            // Hàng trên cùng: luôn coi như có base ở top
                            code |= 1 << 3;
                        }
                        else
                        {
                            int topIndex = (r - 1) * config.cols + c;
                            if (topIndex >= 0 && topIndex < config.layout.Length && config.layout[topIndex] != 0)
                            {
                                code |= 1 << 3;
                            }
                        }


                        // --- BOTTOM ---
                        if (r < config.rows - 1)
                        {
                            int bottomIndex = (r + 1) * config.cols + c;
                            if (bottomIndex >= 0 && bottomIndex < config.layout.Length && config.layout[bottomIndex] != 0)
                                code |= 1 << 2;
                        }

                        // --- LEFT ---
                        if (c > 0)
                        {
                            int leftIndex = r * config.cols + (c - 1);
                            if (leftIndex >= 0 && leftIndex < config.layout.Length && config.layout[leftIndex] != 0)
                                code |= 1 << 1;
                        }

                        // --- RIGHT ---
                        if (c < config.cols - 1)
                        {
                            int rightIndex = r * config.cols + (c + 1);
                            if (rightIndex >= 0 && rightIndex < config.layout.Length && config.layout[rightIndex] != 0)
                                code |= 1 << 0;
                        }



                        if (wallPrefabs != null && code >= 0 && code < wallPrefabs.Length && wallPrefabs[code] != null)
                        {
                            GameObject wall = PoolManager.Instance.Get(wallPrefabs[code], transform);
                            pos.z = -0.01f;
                            wall.transform.localPosition = pos;
                            wall.name = $"Wall_{r}_{c}";
                        }
                    }
                }
            }
        }

        private void ClearBase()
        {
            foreach (Transform child in transform)
            {
                PoolManager.Instance.Return(child.gameObject);
            }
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
