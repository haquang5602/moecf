using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Manager;
using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class SpoolSlots : MonoBehaviour, ISlotManager
    {
        [SerializeField] private List<Slot> slots = new List<Slot>();

        public bool TryGetFreeSlot(out Transform slotTransform)
        {
            foreach (var slot in slots)
            {
                if (!slot.IsOccupied)
                {
                    slotTransform = slot.transform;
                    return true;
                }
            }

            slotTransform = null;
            return false;
        }

        public bool ReserveSlot(Transform transform, SpoolMoveToSlot spool)
        {
            Slot slot = FindSlot(transform);
            return slot != null && slot.TryAssign(spool);
        }

        public void AssignSlot(Transform transform, SpoolMoveToSlot spool)
        {
            Slot slot = FindSlot(transform);
            slot?.ForceAssign(spool);
            var s = spool.GetComponent<Spool>();
            if (s != null) s.ArrivalTime = Time.time;
        }

        public bool IsSlotOccupied(Transform transform)
        {
            Slot slot = FindSlot(transform);
            return slot?.IsOccupied ?? false;
        }

        public List<Spool> GetSpoolsOnSlots()
        {
            List<Spool> result = new List<Spool>();
            HashSet<Spool> seen = new HashSet<Spool>();

            foreach (var slot in slots)
            {
                if (slot.IsOccupied)
                {
                    var spool = slot.OccupiedBy.GetComponent<Spool>();
                    if (spool != null && spool.IsOnSlot && !seen.Contains(spool))
                    {
                        result.Add(spool);
                        seen.Add(spool);
                    }
                }
            }

            return result;
        }

        public void RemoveSpoolFromSlot(Transform transform)
        {
            Slot slot = FindSlot(transform);

            if (slot == null || !slot.IsOccupied) return;

            SpoolMoveToSlot spoolMover = slot.OccupiedBy;
            Spool spool = spoolMover.GetComponent<Spool>();

            slot.Clear();

            if (spool != null)
            {
                spool.ClearSlot();
                PoolManager.Instance.Return(spool.gameObject);
            }
        }

        public bool HasFreeSlot()
        {
            return slots.Exists(s => !s.IsOccupied);
        }

        private Slot FindSlot(Transform transform)
        {
            return slots.Find(s => s.transform == transform);
        }

        public void ClearAllSlots()
        {
            var copy = slots.ToArray();
            foreach (var slot in copy)
            {
                if (slot.IsOccupied)
                {
                    RemoveSpoolFromSlot(slot.transform);
                }
            }
        }
    }
}
