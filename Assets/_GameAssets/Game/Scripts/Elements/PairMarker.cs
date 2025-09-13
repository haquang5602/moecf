using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.Renderers;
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
            // Khởi tạo hướng của cặp spool
            Direction = dir;
        }

        public void Init(Spool a, Spool b, GameObject obj)
        {
            // Khởi tạo cặp spool và đăng ký sự kiện di chuyển
            spoolA = a;
            spoolB = b;
            pairObj = obj;
            SpoolMoveToSlot.OnSpoolMoved += OnSpoolMoved;
        }

        private void OnDestroy()
        {
            // Hủy đăng ký sự kiện khi PairMarker bị phá hủy
            SpoolMoveToSlot.OnSpoolMoved -= OnSpoolMoved;
        }

        private void OnSpoolMoved(Spool moved)
        {
            if (moveHandled) return;
            if (moved != spoolA && moved != spoolB) return;

            if (SpoolMoveToSlot.ForceBoosterMove)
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
                var slots = GameManager.Instance.spoolSlots;
                if (slots != null && slots.TryGetFreeSlot(out Transform freeSlot))
                {
                    var mover = other.GetComponent<SpoolMoveToSlot>();
                    if (mover != null)
                    {
                        GridObjectRenderer.Instance.NotifyCellEmpty(other.Row, other.Col); 
                        mover.ForceMoveToSlot(freeSlot);
                    }
                    else
                    {
                        GridObjectRenderer.Instance.NotifyCellEmpty(other.Row, other.Col);
                        other.SetOnSlot(freeSlot);
                    }
                }
            }

            moveHandled = true;
            SpoolMoveToSlot.SuppressNextIndividualEvents(spoolA, spoolB);
            SpoolMoveToSlot.RaiseGroupMoved(spoolA, spoolB);
            Destroy(this);
        }

    }
}
