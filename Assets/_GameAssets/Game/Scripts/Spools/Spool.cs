using Com.Hapiga.CoffeeMoe.Data;
using Com.Hapiga.CoffeeMoe.Fabric;
using UnityEngine;
using Com.Hapiga.CoffeeMoe.Renderers;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot

{
    public class Spool : MonoBehaviour, ISpool
    {
        [SerializeField] private int spoolID;
        public int SpoolID => spoolID;

        [SerializeField] private SpoolMaterialDatabase materialDB;

        private Renderer rend;
        private bool isHidden;

        public event System.Action<bool> OnCanMoveChanged;

        private void Awake()
        {
            if (rend == null)
                rend = GetComponentInChildren<Renderer>();
        }

        public void InitAsNormal(int id)
        {
            spoolID = id;
            isHidden = false;
            ApplyNormalMaterial();
        }

        public void InitAsHidden(int id)
        {
            spoolID = id;
            isHidden = true;
            ApplyHiddenMaterial();
        }

        private void ApplyNormalMaterial()
        {
            var mat = materialDB.GetNormal(spoolID);
            if (rend != null) rend.sharedMaterial = mat;

        }
        private void ApplyHiddenMaterial()
        {
            if (rend != null) rend.material = materialDB.GetHidden();
        }

        public void Reveal()
        {
            if (isHidden)
            {
                isHidden = false;
                ApplyNormalMaterial();
            }
        }

        [SerializeField] private FabricStorage fabricStorage = new FabricStorage();
        [SerializeField] private SlotHandler slotHandler = new SlotHandler();

        public int Row { get; private set; }
        public int Col { get; private set; }

        public bool IsProcessing { get; set; }
        public bool IsOnSlot => slotHandler.IsOnSlot;
        public Transform CurrentSlot => slotHandler.CurrentSlot;
        public bool IsFull => fabricStorage.IsFull;

        public int CurrentFabric => fabricStorage.Current;
        public int MaxFabric => fabricStorage.Max;

        public bool CanMove { get; private set; }

        public void SetGridPosition(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public void SetOnSlot(Transform slot)
        {
            slotHandler.AttachToSlot(slot);
        }

        public void ClearSlot()
        {
            slotHandler.ClearSlot();
            fabricStorage.Reset();
        }

        public void AddFabric(int amount) => fabricStorage.Add(amount);
        public void ResetFabric() => fabricStorage.Reset();
        public void AddFabricUnits(int units) => fabricStorage.Add(units);

        public void SetScale(float scaleY)
        {
            Vector3 scale = transform.localScale;
            scale.y = scaleY;
            transform.localScale = scale;

            bool canMoveNew = (scaleY >= 0.3f);
            if (CanMove != canMoveNew)
            {
                CanMove = canMoveNew;
                OnCanMoveChanged?.Invoke(CanMove);
            }
        }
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