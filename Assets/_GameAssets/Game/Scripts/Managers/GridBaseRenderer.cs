using UnityEngine;

public class GridBaseRenderer : MonoBehaviour
{
    public string configFile = "Configs/map01";
    public GameObject basePrefab;

    [HideInInspector] public GridConfig config;



    public void LoadConfig()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(configFile);
        if (jsonFile == null)
        {
            Debug.LogError($"Không tìm thấy file config ở Resources/{configFile}.json");
            return;
        }
        config = JsonUtility.FromJson<GridConfig>(jsonFile.text);
    }

    public void RenderBase()
    {
        if (config == null || config.layout == null)
        {
            Debug.LogError("Layout không có dữ liệu!");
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
                    cell.transform.localPosition = pos;
                    cell.name = $"Base_{r}_{c}";
                }
            }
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
