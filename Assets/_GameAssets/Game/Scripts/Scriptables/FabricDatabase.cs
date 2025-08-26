using UnityEngine;

[CreateAssetMenu(fileName = "FabricDatabase", menuName = "CoffeeMoe/FabricDatabase")]
public class FabricDatabase : ScriptableObject
{
    [System.Serializable]
    public class FabricEntry
    {
        public int id;
        public GameObject prefab;
    }

    public FabricEntry[] fabrics;

    public GameObject GetPrefab(int id)
    {
        foreach (var f in fabrics)
            if (f.id == id) return f.prefab;
        return null;
    }
}
