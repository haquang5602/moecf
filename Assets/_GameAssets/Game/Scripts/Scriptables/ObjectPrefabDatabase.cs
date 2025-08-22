using UnityEngine;
using System.Collections.Generic;

namespace Com.Hapiga.CoffeeMoe.Data
{

    [System.Serializable]
    public class ObjectPrefabEntry
    {
        public int id;
        public GameObject prefab;
    }

    [CreateAssetMenu(fileName = "ObjectPrefabDatabase", menuName = "Configs/Object Prefab Database")]
    public class ObjectPrefabDatabase : ScriptableObject
    {
        public List<ObjectPrefabEntry> entries;

        private Dictionary<int, GameObject> lookup;

        public void Initialize()
        {
            lookup = new Dictionary<int, GameObject>();
            foreach (var entry in entries)
            {
                if (!lookup.ContainsKey(entry.id))
                    lookup.Add(entry.id, entry.prefab);
            }
        }

        public GameObject GetPrefab(int id)
        {
            if (lookup == null) Initialize();
            return lookup.TryGetValue(id, out var prefab) ? prefab : null;
        }
    }
}