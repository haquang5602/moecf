using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Manager;
using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class SpoolSlots : MonoBehaviour, ISlotManager
    {
        [SerializeField] private List<Transform> spoolPositions;

        private List<Slot> slots = new List<Slot>();

        private void Awake()
        {
            foreach (var transform in spoolPositions)
            {
                if (transform != null)
                {
                    slots.Add(new Slot(transform));
                }
            }
        }

        public bool TryGetFreeSlot(out Transform slotTransform)
        {
            foreach (var slot in slots)
            {
                if (!slot.IsOccupied)
                {
                    slotTransform = slot.Transform;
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
        }

        public bool IsSlotOccupied(Transform transform)
        {
            Slot slot = FindSlot(transform);
            return slot?.IsOccupied ?? false;
        }

        public List<Spool> GetSpoolsOnSlots()
        {
            List<Spool> result = new List<Spool>();

            foreach (var slot in slots)
            {
                if (slot.IsOccupied)
                {
                    var spool = slot.OccupiedBy.GetComponent<Spool>();
                    if (spool != null && spool.IsOnSlot)
                    {
                        result.Add(spool);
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

            if (spool != null)
            {
                spool.ClearCups();  
                spool.ClearSlot();
                PoolManager.Instance.Return(spool.gameObject);
            }

            slot.Clear();
        }

        public bool HasFreeSlot()
        {
            return slots.Exists(s => !s.IsOccupied);
        }

        private Slot FindSlot(Transform transform)
        {
            return slots.Find(s => s.Transform == transform);
        }
    }
}
