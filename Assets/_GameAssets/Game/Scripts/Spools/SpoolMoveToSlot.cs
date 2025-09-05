using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.Renderers;
using UnityEngine;
using System.Collections.Generic;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    [RequireComponent(typeof(Spool))]
    public class SpoolMoveToSlot : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 20f;

        private Spool spool;
        private GridObjectRenderer grid;
        private bool isMoving = false;
        private Transform targetSlot;
        public bool IsAnimating => isMoving;

        public static event System.Action<Spool> OnSpoolMoved;
        public static event System.Action<Spool, Spool> OnSpoolPairMoved;

        private static HashSet<Spool> suppressed = new HashSet<Spool>();
        public static bool ForceBoosterMove = false;

        private void Awake()
        {
            spool = GetComponent<Spool>();
            grid = GridObjectRenderer.Instance;
        }

        private void Update()
        {
            if (isMoving && targetSlot != null)
            {
                MoveToTarget();
            }

            if (Input.GetMouseButtonDown(0) && !isMoving && !spool.IsOnSlot)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.collider != null && hit.collider.transform.IsChildOf(transform))
                    {
                        if (hit.collider.CompareTag("Ice")) return;

                        var booster = GameManager.Instance?.boosterController;
                        var slotManager = GameManager.Instance?.spoolSlots;
                        if (booster != null && booster.Booster3Active)
                        {
                            return;
                        }
                        if (booster != null && booster.Booster1Active)
                        {
                            if (spool.IsDown || spool.IsHidden)
                            {
                                if (slotManager != null && slotManager.HasFreeSlot())
                                {
                                    spool.SetUpState();
                                    spool.SetTick(false);

                                    if (spool.CanMove)
                                    {
                                        ForceBoosterMove = true;
                                        TryMoveToSlot();
                                        booster.Deactivate();
                                    }
                                }
                            }
                            return;
                        }

                        if (spool.CanMove)
                        {
                            TryMoveToSlot();
                        }
                    }
                }
            }
        }

        private void TryMoveToSlot()
        {
            var slotManager = GameManager.Instance?.spoolSlots;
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
                GameManager.Instance?.spoolSlots.AssignSlot(targetSlot, this);

                RaiseIndividualMoved(spool);
            }
        }

        public void MoveToSlot(Transform slot)
        {
            var slotManager = GameManager.Instance?.spoolSlots;
            if (slot == null || slotManager == null) return;

            if (slotManager.ReserveSlot(slot, this))
            {
                grid?.NotifyCellEmpty(spool.Row, spool.Col);
                targetSlot = slot;
                isMoving = true;
            }
        }

        public static void SuppressNextIndividualEvents(params Spool[] spools)
        {
            foreach (var s in spools)
            {
                if (s != null) suppressed.Add(s);
            }
        }

        public static void RaiseIndividualMoved(Spool spool)
        {
            if (suppressed.Contains(spool))
            {
                suppressed.Remove(spool);
                return;
            }
            OnSpoolMoved?.Invoke(spool);
            ForceBoosterMove = false;
        }

        public static void RaiseGroupMoved(Spool a, Spool b)
        {
            OnSpoolPairMoved?.Invoke(a, b);
        }
    }
}
