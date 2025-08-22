using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class Slot
    {
        public Transform Transform { get; }
        public SpoolMoveToSlot OccupiedBy { get; private set; }

        public bool IsOccupied => OccupiedBy != null;

        public Slot(Transform transform)
        {
            Transform = transform;
        }

        public bool TryAssign(SpoolMoveToSlot spool)
        {
            if (IsOccupied) return false;
            OccupiedBy = spool;
            return true;
        }

        public void ForceAssign(SpoolMoveToSlot spool)
        {
            OccupiedBy = spool;
        }

        public void Clear()
        {
            OccupiedBy = null;
        }
    }
}