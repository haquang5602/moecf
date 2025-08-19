using UnityEngine;

public class GridObjectRenderer : MonoBehaviour
{
    public GridBaseRenderer baseRenderer;
    public GameObject[] objectPrefabs;
    public GridOccupancyManager occupancyManager;

    void Start()
    {
        if (baseRenderer == null || baseRenderer.config == null)
        {
            Debug.LogError("Chưa có config từ BaseRenderer!");
            return;
        }

        if (occupancyManager == null)
        {
            Debug.LogError("Chưa gán occupancyManager!");
            return;
        }

        occupancyManager.Init(baseRenderer.config); 
        RenderObjects();
    }

    public void RenderObjects()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // reset occupancy
        occupancyManager.Init(baseRenderer.config);

        var config = baseRenderer.config;

        float totalWidth = (config.cols - 1) * config.cellSpacing;
        float totalHeight = (config.rows - 1) * config.cellSpacing;
        Vector3 centerOffset = new Vector3(totalWidth / 2f, -totalHeight / 2f, 0);

        for (int r = 0; r < config.rows; r++)
        {
            for (int c = 0; c < config.cols; c++)
            {
                int index = r * config.cols + c;
                if (index >= config.layout.Length) continue;

                int objId = config.layout[index];
                if (objId > 0)
                {
                    int prefabIndex = objId - 1;
                    if (prefabIndex < objectPrefabs.Length)
                    {
                        Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f);
                        pos -= centerOffset;

                        GameObject obj = Instantiate(objectPrefabs[prefabIndex], transform);
                        obj.transform.localPosition = pos;
                        obj.name = $"Obj_{objId}_{r}_{c}";

                        // update occupancy qua manager
                        occupancyManager.SetOccupied(r, c, true);

                        Spool spool = obj.GetComponent<Spool>();
                        if (spool != null)
                        {
                            spool.SetGridPosition(r, c);
                        }
                    }
                }
            }
        }
    }

}
