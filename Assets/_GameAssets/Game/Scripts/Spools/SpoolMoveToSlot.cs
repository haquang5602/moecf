using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.Renderers;
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    [RequireComponent(typeof(Spool))]
    public class SpoolMoveToSlot : MonoBehaviour
    {
        [SerializeField] private float flyHeight = 2f;
        [SerializeField] private float moveDuration = 0.6f;
        [SerializeField] private float landDuration = 0.2f;

        private Spool spool;
        private GridObjectRenderer grid;
        private bool isMoving = false;
        private Transform targetSlot;
        private Quaternion initialRotation;

        public bool IsAnimating => isMoving;

        public static event System.Action<Spool> OnSpoolMoved;
        public static event System.Action<Spool, Spool> OnSpoolPairMoved;

        private static HashSet<Spool> suppressed = new HashSet<Spool>();
        public static bool ForceBoosterMove = false;

        private void Awake()
        {
            // Lấy reference spool và grid
            spool = GetComponent<Spool>();
            grid = GridObjectRenderer.Instance;
        }

        private void Update()
        {
            // Kiểm tra click chuột để thử di chuyển spool vào slot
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
                        if (booster != null && booster.Booster3Active) return;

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
            // Thử tìm slot trống và di chuyển spool vào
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

                    RaiseIndividualMoved(spool);

                    spool.PlayBounceAnimation(AnimateToSlot);
                }
            }
        }

        private void AnimateToSlot()
        {
            // Thực hiện animation di chuyển spool lên cao, bay, và hạ xuống slot
            if (targetSlot == null) return;
            initialRotation = transform.rotation;

            Vector3 startPos = transform.position;
            Vector3 endPos = new Vector3(targetSlot.position.x, targetSlot.position.y, transform.position.z);
            Vector3 controlPos = (startPos + endPos) * 0.5f + Vector3.up * flyHeight;
            Vector3[] path = new Vector3[] { startPos, controlPos, endPos };

            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOPath(path, moveDuration, PathType.CatmullRom).SetEase(Ease.InOutSine));
            seq.Append(transform.DORotateQuaternion(initialRotation, landDuration).SetEase(Ease.OutQuad));
            seq.Join(transform.DOMove(endPos, landDuration).SetEase(Ease.OutQuad));

            seq.OnComplete(() =>
            {
                transform.position = endPos;
                transform.rotation = initialRotation;
                isMoving = false;

                spool.SetOnSlot(targetSlot);
                GameManager.Instance?.spoolSlots.AssignSlot(targetSlot, this);
            });
        }

        public void MoveToSlot(Transform slot)
        {
            // Di chuyển spool đến slot chỉ định, kèm animation
            var slotManager = GameManager.Instance?.spoolSlots;
            if (slot == null || slotManager == null) return;

            if (slotManager.ReserveSlot(slot, this))
            {
                grid?.NotifyCellEmpty(spool.Row, spool.Col);
                targetSlot = slot;
                isMoving = true;

                RaiseIndividualMoved(spool);

                AnimateToSlot();
            }
        }

        public void ForceMoveToSlot(Transform slot)
        {
            // Ép spool di chuyển đến slot mà không cần kiểm tra canMove
            var slotManager = GameManager.Instance?.spoolSlots;
            if (slot == null || slotManager == null) return;

            if (slotManager.ReserveSlot(slot, this))
            {
                targetSlot = slot;
                isMoving = true;
                AnimateToSlot();
            }
        }

        public static void SuppressNextIndividualEvents(params Spool[] spools)
        {
            // Ngăn sự kiện di chuyển spool được gọi cho lần di chuyển tiếp theo
            foreach (var s in spools)
            {
                if (s != null) suppressed.Add(s);
            }
        }

        public static void RaiseIndividualMoved(Spool spool)
        {
            // Gọi sự kiện spool cá nhân di chuyển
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
            // Gọi sự kiện di chuyển spool theo cặp
            OnSpoolPairMoved?.Invoke(a, b);
        }
    }
}
