using System;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class GridBaseRenderer : MonoBehaviour
    {
        public GameObject basePrefab;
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
            float totalHeight = (config.rows - 1) * config.cellSpacing;
            Vector3 centerOffset = new Vector3(totalWidth / 2f, -totalHeight / 2f, 0);

            for (int r = 0; r < config.rows; r++)
            {
                for (int c = 0; c < config.cols; c++)
                {
                    int index = r * config.cols + c;
                    if (index >= config.layout.Length) continue;

                    if (config.layout[index] != 0)
                    {
                        Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, 0);
                        pos -= centerOffset;

                        GameObject cell = Instantiate(basePrefab, transform);
                        // TODO: pool
                        cell.transform.localPosition = pos;
                        cell.name = $"Base_{r}_{c}";
                    }
                }
            }
        }

        private void ClearBase()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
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