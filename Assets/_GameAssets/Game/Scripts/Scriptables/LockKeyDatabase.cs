
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LockKeyDatabase", menuName = "CoffeeMoe/LockKeyDatabase")]
public class LockKeyDatabase : ScriptableObject
{
    [System.Serializable]
    public struct LockKeyEntry
    {
        public int pairId;
        public int type;
        public GameObject prefab;
    }

    public List<LockKeyEntry> entries = new();

    public GameObject GetPrefab(int pairId, int type)
    {
        foreach (var e in entries)
        {
            if (e.pairId == pairId && e.type == type) return e.prefab;
        }
        return null;
    }
}