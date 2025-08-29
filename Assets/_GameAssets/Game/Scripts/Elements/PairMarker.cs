using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Element
{
    public class PairMarker : MonoBehaviour
    {
        private Spool spoolA;
        private Spool spoolB;
        private GameObject pairObj;
        public int Direction { get; private set; }
        private bool moveHandled = false;

        public void InitDirection(int dir)
        {
            Direction = dir;
        }

        public void Init(Spool a, Spool b, GameObject obj)
        {
            spoolA = a;
            spoolB = b;
            pairObj = obj;
            SpoolMoveToSlot.OnSpoolMoved += OnSpoolMoved;
        }

        private void OnDestroy()
        {
            SpoolMoveToSlot.OnSpoolMoved -= OnSpoolMoved;
        }

        private void OnSpoolMoved(Spool moved)
        {
            if (moveHandled) return;
            if (moved != spoolA && moved != spoolB) return;

            var booster = FindObjectOfType<BoosterController>();
            if (booster != null && booster.IsActive)
            {
                if (pairObj != null) Destroy(pairObj);
                moveHandled = true;
                Destroy(this);
                return;
            }

            if (pairObj != null) Destroy(pairObj);

            Spool other = moved == spoolA ? spoolB : spoolA;
            if (other != null && !other.IsOnSlot)
            {
                var slots = FindObjectOfType<SpoolSlots>();
                if (slots != null && slots.TryGetFreeSlot(out Transform freeSlot))
                {
                    var mover = other.GetComponent<SpoolMoveToSlot>();
                    if (mover != null) mover.MoveToSlot(freeSlot);
                    else other.SetOnSlot(freeSlot);
                }
            }

            moveHandled = true;
            SpoolMoveToSlot.SuppressNextIndividualEvents(spoolA, spoolB);
            SpoolMoveToSlot.RaiseGroupMoved(spoolA, spoolB);

            Destroy(this);
        }

    }
}