using UnityEngine;
using System.Collections.Generic;
namespace Com.Hapiga.CoffeeMoe.Data
{

    [CreateAssetMenu(fileName = "SpoolMaterialDatabase", menuName = "Game/Spool Material Database")]
    public class SpoolMaterialDatabase : ScriptableObject
    {
        [System.Serializable]
        public class Entry
        {
            public int id;
            public Material material;
        }

        public Entry[] normalEntries;
        public Material hiddenMaterial;

        private Dictionary<int, Material> normalLookup;

        public void Init()
        {
            if (normalLookup == null)
            {
                normalLookup = new Dictionary<int, Material>();
                foreach (var e in normalEntries)
                    if (!normalLookup.ContainsKey(e.id))
                        normalLookup.Add(e.id, e.material);
            }
        }

        public Material GetNormal(int id)
        {
            Init();
            return normalLookup.TryGetValue(id, out var mat) ? mat : null;
        }

        public Material GetHidden() => hiddenMaterial;
    }
}