using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Fabric
{
    [System.Serializable]
    public class FabricStorage
    {
        [SerializeField] private int maxFabric = 3;
        private int currentFabric = 0;

        public int Current => currentFabric;
        public int Max => maxFabric;
        public bool IsFull => currentFabric >= maxFabric;

        public void Add(int amount)
        {
            currentFabric = Mathf.Min(currentFabric + amount, maxFabric);
        }

        public void Reset()
        {
            currentFabric = 0;
        }

        public void SetMax(int value)
        {
            maxFabric = value;
            currentFabric = Mathf.Min(currentFabric, maxFabric);
        }
    }
}
