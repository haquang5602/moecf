using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    [System.Serializable]
    public class SlotHandler
    {
        public Transform CurrentSlot { get; private set; }
        public bool IsOnSlot => CurrentSlot != null;

        public void AttachToSlot(Transform slot)
        {
            CurrentSlot = slot;
        }

        public void ClearSlot()
        {
            CurrentSlot = null;
        }
    }
}