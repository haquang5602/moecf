using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.Renderers;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    [RequireComponent(typeof(Spool))]
    public class SpoolMoveToSlot : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 20f;

        private ISlotManager slotManager;
        private Spool spool;
        private GridObjectRenderer grid;
        private bool isMoving = false;
        private Transform targetSlot;

        public static event System.Action<Spool> OnSpoolMoved;

        private void Awake()
        {
            spool = GetComponent<Spool>();
            slotManager = FindObjectOfType<SpoolSlots>();
            if (slotManager == null)
                Debug.LogError("Không tìm thấy ISlotManager trong scene");

            grid = FindObjectOfType<GridObjectRenderer>();
            if (grid == null)
                Debug.LogError("Không tìm thấy GridObjectRenderer trong scene");
        }

        private void Update()
        {
            if (isMoving && targetSlot != null)
            {
                MoveToTarget();
            }
        }

        private void MoveToTarget()
        {
            Vector3 targetPos = new Vector3(targetSlot.position.x, targetSlot.position.y, transform.position.z);

            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                transform.position = targetPos;
                isMoving = false;

                spool.SetOnSlot(targetSlot);
                slotManager.AssignSlot(targetSlot, this);

                if (grid != null)
                {
                    grid.ScaleNeighbors(spool.Row, spool.Col);
                    grid.RevealNeighbors(spool.Row, spool.Col);
                }

                OnSpoolMoved?.Invoke(spool);
            }
        }

        private void OnMouseDown()
        {
            if (!spool.CanMove || spool.IsOnSlot || slotManager == null)
                return;

            if (slotManager.TryGetFreeSlot(out Transform freeSlot))
            {
                if (slotManager.ReserveSlot(freeSlot, this))
                {
                    grid?.NotifyCellEmpty(spool.Row, spool.Col);

                    targetSlot = freeSlot;
                    isMoving = true;
                }
            }
        }
        public void MoveToSlot(Transform slot)
        {
            if (slot == null || slotManager == null) return;

            if (slotManager.ReserveSlot(slot, this))
            {
                grid?.NotifyCellEmpty(spool.Row, spool.Col);

                targetSlot = slot;
                isMoving = true;
            }
        }

    }
}
