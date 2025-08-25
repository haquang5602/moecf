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

            if (Input.GetMouseButtonDown(0) && !isMoving && spool.CanMove && !spool.IsOnSlot)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider != null && hit.collider.transform.IsChildOf(transform))
                    {
                        TryMoveToSlot();
                    }
                }
            }
        }

        private void TryMoveToSlot()
        {
            if (slotManager == null) return;

            if (slotManager.TryGetFreeSlot(out Transform freeSlot))
            {
                if (slotManager.ReserveSlot(freeSlot, this))
                {
                    grid?.NotifyCellEmpty(spool.Row, spool.Col);

                    foreach (Transform child in spool.transform)
                    {
                        if (child.CompareTag("Key"))
                        {
                            child.SetParent(null);
                            var km = child.GetComponent<KeyMover>();
                            km?.MoveToLock(); 
                        }
                    }

                    targetSlot = freeSlot;
                    isMoving = true;
                }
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
                    grid.SetNeighborsUp(spool.Row, spool.Col);
                    grid.RevealNeighbors(spool.Row, spool.Col);
                }

                OnSpoolMoved?.Invoke(spool);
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
