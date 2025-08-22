using Com.Hapiga.CoffeeMoe.Fabric;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class GridFabricRenderer : MonoBehaviour
    {
        public GameObject[] fabricPrefabs;
        public FabricFlowManager flowManager;

        public void RenderFabric(GridConfig config)
        {
            ClearFabric();

            if (config == null || config.layout == null)
            {
                Debug.LogError("Fabric config null!");
                return;
            }

            SetupFlowManager(config);

            Vector3 bottomCenterOffset = new Vector3((config.cols - 1) * config.cellSpacing / 2f, 0, 0);

            for (int r = 0; r < config.rows; r++)
            {
                for (int c = 0; c < config.cols; c++)
                {
                    int index = r * config.cols + c;
                    if (index >= config.layout.Length) continue;

                    int fabricId = config.layout[index];
                    if (IsValidFabricId(fabricId))
                        SpawnFabric(fabricId, r, c, config.cellSpacing, bottomCenterOffset);
                }
            }
        }

        private void SetupFlowManager(GridConfig config)
        {
            if (flowManager == null) return;
            flowManager.flows.Clear();
            flowManager.cellSpacing = config.cellSpacing;
        }

        private bool IsValidFabricId(int id)
        {
            return id > 0 && id - 1 < fabricPrefabs.Length;
        }

        private void SpawnFabric(int fabricId, int row, int col, float cellSpacing, Vector3 offset)
        {
            Vector3 pos = new Vector3(col * cellSpacing, row * cellSpacing, -1f) - offset;

            GameObject fabric = Instantiate(fabricPrefabs[fabricId - 1], transform);
            //TODO: pool
            fabric.transform.localPosition = pos;
            fabric.name = $"Fabric_{fabricId}_{row}_{col}";

            AddRollToFlowManager(col, fabric.GetComponent<FabricRoll>());
        }

        private void AddRollToFlowManager(int flowId, FabricRoll roll)
        {
            if (roll == null || flowManager == null) return;

            if (!flowManager.flows.Exists(f => f.flowId == flowId))
                flowManager.flows.Add(new FabricFlowManager.FabricFlow { flowId = flowId });

            flowManager.AddRoll(flowId, roll);
        }

        private void ClearFabric()
        {
            foreach (Transform child in transform)
                Destroy(child.gameObject);
        }
    }
}