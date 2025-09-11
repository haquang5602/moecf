using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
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
        public float ArrivalTime { get; set; }

        public event System.Action<int, int> OnFabricChanged;
        public int CurrentFabric => fabricStorage.Current;
        public int MaxFabric => fabricStorage.Max;
        public int RemainingFabric => MaxFabric - CurrentFabric;

        public System.Action OnBaseEmpty;
        public bool CanMove { get; private set; }

        private void Awake()
        {
            // Khởi tạo trạng thái các object khi spawn
            SetStateObjects(false, false, false);
        }

        private void OnDestroy()
        {
            // Đánh dấu spool đang bị hủy
            isBeingDestroyed = true;
        }

        public void InitAsHidden()
        {
            // Khởi tạo spool ở trạng thái hidden
            SetStateObjects(false, false, true);
            CanMove = false;
        }

        public void InitAsNormal(bool startUpState)
        {
            // Khởi tạo spool ở trạng thái bình thường (up hoặc down)
            if (startUpState) SetUpState();
            else SetDownState();
        }

        private void SetStateObjects(bool up, bool down, bool hidden)
        {
            // Cập nhật trạng thái các object và canMove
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
            // Xử lý click vào spool khi ở trên slot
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
            // Gán vị trí lưới
            Row = row;
            Col = col;
        }

        public void SetIceState(bool active) => isIce = active;

        public void SetOnSlot(Transform slot)
        {
            // Gán spool vào slot
            slotHandler.AttachToSlot(slot);
            ArrivalTime = Time.time;
        }

        public void ClearSlot()
        {
            // Xóa spool khỏi slot và reset fabric
            slotHandler.ClearSlot();
            fabricStorage.Reset();
            OnFabricChanged?.Invoke(CurrentFabric, MaxFabric);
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
            // Reset trạng thái spool về mặc định
            if (upObject != null) upObject.SetActive(false);
            if (downObject != null) downObject.SetActive(false);
            if (hiddenObject != null) hiddenObject.SetActive(false);
            if (tickObject != null) tickObject.SetActive(false);
            if (cutObject != null) cutObject.SetActive(false);
            CanMove = false;
            isIce = false;
            slotHandler.ClearSlot();
            fabricStorage.Reset();
        }

        public void ResetToPrefabState()
        {
            // Reset spool về trạng thái prefab
            ResetState();
            Row = -1;
            Col = -1;
            transform.localPosition = Vector3.zero;
            gameObject.SetActive(true);
        }

        public void AddFabricUnits(int units)
        {
            // Thêm fabric vào spool
            fabricStorage.Add(units);
            OnFabricChanged?.Invoke(CurrentFabric, MaxFabric);
        }

        public void PlayBounceAnimation(System.Action onComplete = null)
        {
            // Chơi animation bounce cho spool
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
