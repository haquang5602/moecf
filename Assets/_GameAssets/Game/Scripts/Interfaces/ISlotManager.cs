using Com.Hapiga.CoffeeMoe.SpoolSlot;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public interface ISlotManager
    {
        bool TryGetFreeSlot(out Transform slot);
        bool ReserveSlot(Transform slot, SpoolMoveToSlot spool);
        void AssignSlot(Transform slot, SpoolMoveToSlot spool);
        bool HasFreeSlot();
    }
}