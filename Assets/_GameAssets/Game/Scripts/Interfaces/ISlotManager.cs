using UnityEngine;

public interface ISlotManager
{
    bool TryGetFreeSlot(out Transform slot);
    bool ReserveSlot(Transform slot, SpoolMoveToSlot spool);
    void AssignSlot(Transform slot, SpoolMoveToSlot spool);
}
