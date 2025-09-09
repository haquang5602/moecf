using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.Manager;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class Spool : MonoBehaviour, ISpool
    {
        [SerializeField] private int spoolID;
        public int SpoolID => spoolID;

        [Header("States")]
        [SerializeField] private GameObject upObject;
        [SerializeField] private GameObject downObject;
        [SerializeField] private GameObject hiddenObject;

        [Header("IconBooster")]
        [SerializeField] private GameObject tickObject;
        [SerializeField] private GameObject cutObject;

        //[Header("Cup System")]
        //[SerializeField] private CupDatabase cupDatabase;
        private readonly List<GameObject> spawnedCups = new List<GameObject>();

        public event System.Action<bool> OnCanMoveChanged;

        [SerializeField] private FabricStorage fabricStorage = new FabricStorage();
        [SerializeField] private SlotHandler slotHandler = new SlotHandler();

        private bool isIce = false;
        private bool isBeingDestroyed = false;

        public bool IsIce => isIce;
        public int Row { get; private set; }
        public int Col { get; private set; }
        public bool IsProcessing { get; set; }
        public bool IsOnSlot => slotHandler.IsOnSlot;
        public Transform CurrentSlot => slotHandler.CurrentSlot;
        public bool IsFull => fabricStorage.IsFull;
        public bool IsHidden => hiddenObject != null && hiddenObject.activeSelf;
        public bool IsDown => downObject != null && downObject.activeSelf;

        public int CurrentFabric => fabricStorage.Current;
        public int MaxFabric => fabricStorage.Max;
        public int RemainingFabric => MaxFabric - CurrentFabric;

        public System.Action OnBaseEmpty;
        public bool CanMove { get; private set; }

        private void Awake()
        {
            SetStateObjects(false, false, false);
        }

        private void OnDestroy()
        {
            isBeingDestroyed = true;
        }

        public void InitAsHidden()
        {
            SetStateObjects(false, false, true);
            CanMove = false;
        }

        public void InitAsNormal(bool startUpState)
        {
            if (startUpState) SetUpState();
            else SetDownState();
        }

        private void SetStateObjects(bool up, bool down, bool hidden)
        {
            if (this == null || gameObject == null) return;
            if (isBeingDestroyed) return;
            if (upObject != null) upObject.SetActive(up);
            if (downObject != null) downObject.SetActive(down);
            if (hiddenObject != null) hiddenObject.SetActive(hidden);
            CanMove = up;
            OnCanMoveChanged?.Invoke(CanMove);
        }

        public void SetUpState() => SetStateObjects(true, false, false);
        public void SetDownState() => SetStateObjects(false, true, false);

        private void Update()
        {
            if (!IsOnSlot) return;
            if (!Input.GetMouseButtonDown(0)) return;

            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            Collider2D slotCollider = CurrentSlot?.GetComponent<Collider2D>();
            if (slotCollider != null && slotCollider.OverlapPoint(worldPoint))
            {
                var boosterCtrl = FindObjectOfType<BoosterController>();
                boosterCtrl?.HandleBooster3Click(this);
            }
        }


        public void SetGridPosition(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public void SetIceState(bool active) => isIce = active;
        public void SetOnSlot(Transform slot) => slotHandler.AttachToSlot(slot);

        public void ClearSlot()
        {
            slotHandler.ClearSlot();
            fabricStorage.Reset();
        }

        public void SetTick(bool active)
        {
            if (tickObject != null)
                tickObject.SetActive(active);
        }

        public void SetCutObjectActive(bool active)
        {
            if (cutObject != null)
                cutObject.SetActive(active);
        }

        public void ResetState()
        {
            if (upObject != null) upObject.SetActive(false);
            if (downObject != null) downObject.SetActive(false);
            if (hiddenObject != null) hiddenObject.SetActive(false);
            if(tickObject != null) tickObject.SetActive(false);
            if(cutObject != null) cutObject.SetActive(false);
            CanMove = false;
            isIce = false;
            slotHandler.ClearSlot();
            fabricStorage.Reset();
        }

        public void AddFabric(int amount) => fabricStorage.Add(amount);
        public void ResetFabric() => fabricStorage.Reset();
        public void AddFabricUnits(int units) => fabricStorage.Add(units);

        public bool TryMoveToFreeSlot(SpoolSlots slots)
        {
            if (IsOnSlot) return false;
            if (slots.TryGetFreeSlot(out Transform freeSlot))
            {
                SetOnSlot(freeSlot);
                return true;
            }
            return false;
        }

        //public void SpawnCups(Transform slot, float offset = 0.7f)
        //{
        //    ClearCups();

        //    if (cupDatabase == null)
        //    {
        //        Debug.LogWarning("CupDatabase chưa gán cho Spool!");
        //        return;
        //    }

        //    GameObject cupPrefab = cupDatabase.GetCupPrefab(spoolID);
        //    if (cupPrefab == null)
        //    {
        //        Debug.LogWarning($"Không tìm thấy Cup prefab cho SpoolID {spoolID}");
        //        return;
        //    }

        //    float[] offsets = { offset, 0f, -offset };

        //    for (int i = 0; i < offsets.Length; i++)
        //    {
        //        Vector3 pos = slot.position + Vector3.up * offsets[i];

        //        GameObject cup = PoolManager.Instance.Get(cupPrefab);
        //        cup.transform.SetPositionAndRotation(pos, cupPrefab.transform.rotation);

        //        spawnedCups.Add(cup);
        //    }

        //    if (upObject != null) upObject.SetActive(false);
        //    if (downObject != null) downObject.SetActive(false);
        //    if (hiddenObject != null) hiddenObject.SetActive(false);
        //}

        public void ClearCups()
        {
            foreach (var cup in spawnedCups)
            {
                if (cup != null)
                    PoolManager.Instance.Return(cup);
            }
            spawnedCups.Clear();
        }

        public void ConsumeOneCup(Vector3 targetPos, float duration = 0.5f)
        {
            if (spawnedCups.Count == 0) return;

            GameObject cup = spawnedCups[0];
            spawnedCups.RemoveAt(0);

            if (cup == null) return;

            cup.transform.DOMove(targetPos, duration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    PoolManager.Instance.Return(cup);

                    if (spawnedCups.Count == 0)
                    {
                        var currentSlot = CurrentSlot;
                        ClearCups();
                        ClearSlot();
                        PoolManager.Instance.Return(gameObject);
                        if (currentSlot != null)
                        {
                            var slots = FindObjectOfType<SpoolSlots>();
                            slots?.RemoveSpoolFromSlot(currentSlot);
                        }
                    }
                });
        }
        public void PlayBounceAnimation(System.Action onComplete = null)
        {
            Vector3 original = transform.localScale;
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOScale(original * 0.7f, 0.05f).SetEase(Ease.OutQuad));
            seq.Append(transform.DOScale(original * 1.2f, 0.05f).SetEase(Ease.InOutQuad));
            seq.Append(transform.DOScale(original, 0.05f).SetEase(Ease.OutQuad));
            seq.OnComplete(() => onComplete?.Invoke());
        }

    }

    public interface ISpool
    {
        int SpoolID { get; }
        int Row { get; }
        int Col { get; }
        bool IsOnSlot { get; }
        Transform CurrentSlot { get; }

        void SetGridPosition(int row, int col);
        void SetOnSlot(Transform slot);
        void ClearSlot();
    }
}
