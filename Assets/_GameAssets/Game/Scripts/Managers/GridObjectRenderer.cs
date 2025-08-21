using UnityEngine;
using System.Collections.Generic;

public enum SpoolState
{
    Hidden = 1,
    Ice = 2,

}

public class GridObjectRenderer : MonoBehaviour
{
    public ObjectPrefabDatabase prefabDatabase;
    private Dictionary<(int, int), Spool> spools = new Dictionary<(int, int), Spool>();

    public void RenderObjects(GridConfig config)
    {
        spools.Clear();
        ClearChildren();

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
                if (objId > 0) SpawnObject(config, r, c, objId, centerOffset);
            }
        }
    }

    private void ClearChildren()
    {
        foreach (Transform child in transform) Destroy(child.gameObject);
    }

    private void SpawnObject(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
    {
        var (prefabId, states) = ParseObjectId(objId);
        if (prefabId == 0) return;

        GameObject prefab = prefabDatabase.GetPrefab(prefabId);
        if (prefab == null) return;

        Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f) -
                      new Vector3((config.cols - 1) * config.cellSpacing / 2f, -(config.rows - 1) * config.cellSpacing / 2f, 0);

        GameObject obj = Instantiate(prefab, transform);
        obj.transform.localPosition = pos;
        obj.name = $"Obj_{objId}_{r}_{c}";

        if (!obj.TryGetComponent<Spool>(out var spool)) return;

        spool.SetGridPosition(r, c);
        spool.SetScale(r == 0 ? 0.3f : 0.1f);
        spools[(r, c)] = spool;

        ApplyStates(spool, obj, prefabId, states);
    }

    private (int prefabId, List<int> states) ParseObjectId(int objId)
    {
        List<int> digits = new List<int>();
        int temp = objId;
        while (temp > 0)
        {
            digits.Insert(0, temp % 10);
            temp /= 10;
        }

        if (digits.Count == 0) return (0, new List<int>());

        int prefabId = digits[digits.Count - 1];
        digits.RemoveAt(digits.Count - 1);
        return (prefabId, digits);
    }

    private void ApplyStates(Spool spool, GameObject obj, int prefabId, List<int> states)
    {
        foreach (int stateDigit in states)
        {
            switch ((SpoolState)stateDigit)
            {
                case SpoolState.Hidden:
                    spool.InitAsHidden(prefabId);
                    break;
                case SpoolState.Ice:
                    GameObject icePrefab = prefabDatabase.GetPrefab(99);
                    if (icePrefab != null)
                    {
                        GameObject ice = Instantiate(icePrefab, obj.transform);
                        ice.transform.localPosition = Vector3.zero;
                        ice.transform.localRotation = Quaternion.identity;
                    }
                    break;
            }
        }

        if (!states.Contains((int)SpoolState.Hidden))
            spool.InitAsNormal(prefabId);
    }


    public List<Spool> GetNeighbors(int row, int col)
    {
        List<Spool> neighbors = new List<Spool>();
        TryAddNeighbor(row - 1, col, neighbors);
        TryAddNeighbor(row + 1, col, neighbors);
        TryAddNeighbor(row, col - 1, neighbors);
        TryAddNeighbor(row, col + 1, neighbors);
        return neighbors;
    }

    private void TryAddNeighbor(int r, int c, List<Spool> list)
    {
        if (spools.TryGetValue((r, c), out var spool)) list.Add(spool);
    }

    public void ScaleNeighbors(int row, int col)
    {
        foreach (var neighbor in GetNeighbors(row, col))
        {
            if (!neighbor.CanMove)
                neighbor.SetScale(0.3f);
        }
    }

    public void RevealNeighbors(int row, int col)
    {
        foreach (var neighbor in GetNeighbors(row, col))
        {
            neighbor.Reveal();
        }
    }
}
