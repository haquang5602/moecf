using Com.Hapiga.CoffeeMoe.Fabric;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class Cup : MonoBehaviour
    {
        [SerializeField] private int cupID;
        [SerializeField] private int maxFabric = 1;

        private int currentFabric;
        public int CupID => cupID;
        public int CurrentFabric => currentFabric;
        public int MaxFabric => maxFabric;
        public int RemainingFabric => MaxFabric - CurrentFabric;

        public bool IsProcessing { get; set; }
        public Transform CurrentSlot { get; private set; }

        public void Init(int id, int maxUnits, Transform slot)
        {
            cupID = id;
            maxFabric = maxUnits;
            currentFabric = 0;
            CurrentSlot = slot;
        }

        public void AddFabricUnits(int amount)
        {
            currentFabric = Mathf.Min(MaxFabric, currentFabric + amount);
        }

        public void RemoveUnits(int amount)
        {
            currentFabric = Mathf.Max(0, currentFabric - amount);
        }

        public bool IsEmpty => currentFabric <= 0;

        public void ResetFabric()
        {
            currentFabric = 0;
        }

        public void ClearSlot()
        {
            CurrentSlot = null;
            ResetFabric();
        }
    }
}
