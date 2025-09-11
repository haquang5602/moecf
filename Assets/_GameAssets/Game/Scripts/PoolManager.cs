using Com.Hapiga.CoffeeMoe.Data;
using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using Com.Hapiga.Scheherazade.Common.Singleton;
using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Common
{
    [Singleton(DontDestroyOnLoad = true)]
    public class PoolManager : SingletonBehavior<PoolManager>
    {
        private Dictionary<GameObject, Queue<GameObject>> pools = new();
        private Dictionary<GameObject, GameObject> instanceToPrefab = new();

        protected override void Awake()
        {
            base.Awake();
            //SaveManager.ResetData();
        }

        public GameObject Get(GameObject prefab, Transform parent = null)
        {
            if (!pools.ContainsKey(prefab))
                pools[prefab] = new Queue<GameObject>();

            GameObject obj;
            if (pools[prefab].Count > 0)
            {
                obj = pools[prefab].Dequeue();
            }
            else
            {
                obj = Instantiate(prefab);
            }

            if (!instanceToPrefab.ContainsKey(obj))
                instanceToPrefab[obj] = prefab;

            if (obj.TryGetComponent<Spool>(out var spool))
                spool.ResetState();
            if (obj.TryGetComponent<FabricRoll>(out var roll))
                roll.ResetFabric();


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
                obj.SetActive(false);
                obj.transform.SetParent(transform, false);
                obj.transform.localPosition = Vector3.zero;
                if (obj.TryGetComponent<FabricRoll>(out var roll))
                    obj.transform.localScale = Vector3.one;

                return;
            }

            obj.SetActive(false);
            obj.transform.SetParent(transform, false);
            obj.transform.localPosition = Vector3.zero;

            if (obj.TryGetComponent<FabricRoll>(out var roll2))
                obj.transform.localScale = Vector3.one;

            pools[prefab].Enqueue(obj);
        }

    }
}
