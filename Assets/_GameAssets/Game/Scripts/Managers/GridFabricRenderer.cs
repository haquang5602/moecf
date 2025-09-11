using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Fabric;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class GridFabricRenderer : MonoBehaviour
    {
        public FabricDatabase fabricDB;
        public FabricFlowManager flowManager;

        public void RenderFabric(GridConfig config)
        {
            ClearFabric();
            if (config == null || config.layout == null) return;
            SetupFlowManager(config);
            Vector3 bottomCenterOffset = new Vector3((config.cols - 1) * config.cellSpacing / 2f, 0, 0);

            for (int r = 0; r < config.rows; r++)
            {
                for (int c = 0; c < config.cols; c++)
                {
                    int index = r * config.cols + c;
                    if (index >= config.layout.Length) continue;
                    int fabricId = config.layout[index];
                    if (fabricId <= 0) continue;

                    if (IsDelayedFabric(fabricId))
                        SpawnFabric(fabricDB.GetPrefab(fabricId % 10), fabricId % 10, r, c, config.cellSpacing, bottomCenterOffset, true);
                    else
                        SpawnFabric(fabricDB.GetPrefab(fabricId), fabricId, r, c, config.cellSpacing, bottomCenterOffset, false);
                }
            }
        }

        private void SpawnFabric(GameObject prefab, int fabricId, int row, int col, float cellSpacing, Vector3 offset, bool hidden)
        {
            if (prefab == null) return;
            Vector3 pos = new Vector3(col * cellSpacing, row * cellSpacing, 0f) - offset;
            GameObject fabric = PoolManager.Instance.Get(prefab, transform);
            fabric.transform.localPosition = pos;

            fabric.name = $"Fabric_{fabricId}_{row}_{col}";
            var roll = fabric.GetComponent<FabricRoll>();
            roll.SetRow(row);
            roll.SetCol(col);
            roll.SetHiddenState(hidden);
            AddRollToFlowManager(col, roll);
        }

        private bool IsDelayedFabric(int id) => id >= 10 && id <= 19;

        private void AddRollToFlowManager(int flowId, FabricRoll roll)
        {
            if (roll == null || flowManager == null) return;
            if (!flowManager.flows.Exists(f => f.flowId == flowId))
                flowManager.flows.Add(new FabricFlowManager.FabricFlow { flowId = flowId });
            flowManager.AddRoll(flowId, roll);
        }

        private void SetupFlowManager(GridConfig config)
        {
            if (flowManager == null) return;
            flowManager.flows.Clear();
            flowManager.cellSpacing = config.cellSpacing;
        }

        private void ClearFabric()
        {
            var children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++)
                children[i] = transform.GetChild(i);

            foreach (var child in children)
                PoolManager.Instance.Return(child.gameObject);
        }


    }
}
