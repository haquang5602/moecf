using Com.Hapiga.CoffeeMoe.Data;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using Com.Hapiga.Scheherazade.Common.Singleton;
using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Common
{
    [Singleton(DontDestroyOnLoad = true)]
    public class PoolManager : SingletonBehavior<PoolManager>
    {
        [Header("Database References")]
        public ObjectPrefabDatabase objectPrefabDB;
        public FabricDatabase fabricDB;
        public GameObject basePrefab;

        [Header("Preload Settings")]
        public int preloadObject = 0;
        public int preloadFabric = 0;
        public int preloadBase = 10;

        private Dictionary<GameObject, Queue<GameObject>> pools = new();
        private Dictionary<GameObject, GameObject> instanceToPrefab = new();

        protected override void Awake()
        {
            base.Awake();
            if (Instance == this)
            {
                PreloadAll();
            }
        }

        private void PreloadAll()
        {
            if (objectPrefabDB != null)
            {
                foreach (var entry in objectPrefabDB.entries)
                {
                    if (entry.id >= 1 && entry.id <= 9)
                        PreloadPrefab(entry.prefab, preloadObject);
                }
            }

            if (fabricDB != null)
            {
                foreach (var entry in fabricDB.fabrics)
                    PreloadPrefab(entry.prefab, preloadFabric);
            }

            if (basePrefab != null)
                PreloadPrefab(basePrefab, preloadBase);
        }



        private void PreloadPrefab(GameObject prefab, int count)
        {
            if (prefab == null) return;
            if (!pools.ContainsKey(prefab))
                pools[prefab] = new Queue<GameObject>();

            for (int i = 0; i < count; i++)
            {
                var obj = Instantiate(prefab, transform);
                obj.SetActive(false);
                pools[prefab].Enqueue(obj);
                instanceToPrefab[obj] = prefab;
            }
        }

        public GameObject Get(GameObject prefab, Transform parent = null)
        {
            if (!pools.ContainsKey(prefab))
                pools[prefab] = new Queue<GameObject>();

            GameObject obj;
            if (pools[prefab].Count > 0)
                obj = pools[prefab].Dequeue();
            else
            {
                obj = Instantiate(prefab);
                instanceToPrefab[obj] = prefab;
            }

            if (obj.TryGetComponent<Spool>(out var spool))
                spool.ResetState();

            if (parent != null)
                obj.transform.SetParent(parent, false);

            obj.SetActive(true);
            return obj;
        }


        public void Return(GameObject obj)
        {
            if (obj == null) return;

            if (!instanceToPrefab.TryGetValue(obj, out var prefab))
            {
                Debug.LogWarning($"[PoolManager] Không tìm thấy prefab gốc cho {obj.name}, destroy luôn!");
                Destroy(obj);
                return;
            }

            obj.SetActive(false);
            obj.transform.SetParent(transform, false);
            pools[prefab].Enqueue(obj);
        }
    }
}
