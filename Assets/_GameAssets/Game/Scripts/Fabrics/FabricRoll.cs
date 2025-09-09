using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Fabric
{
    public class FabricRoll : MonoBehaviour
    {
        [SerializeField] private int fabricID;
        public int FabricID => fabricID;

        [SerializeField] private int unitAmount = 1;
        public int UnitAmount => unitAmount;
        public bool IsEmpty => unitAmount <= 0;

        [Header("Child Objects")]
        [SerializeField] private GameObject hiddenObject;
        [SerializeField] private GameObject onlineObject;

        private bool isOnline = true;
        private int row;
        private int col;

        [HideInInspector] public bool IsMoving = false;
        [HideInInspector] public bool IsRemoving = false;
        [HideInInspector] public Vector3 InitialPosition;


        private void Awake()
        {
            InitialPosition = transform.position;
        }

        public int Row => row;
        public void SetRow(int r)
        {
            row = r;
            UpdateZPosition();
        }

        public int Col => col;
        public void SetCol(int c)
        {
            col = c;
        }

        private void UpdateZPosition()
        {
            Vector3 pos = transform.localPosition;
            pos.z = -1f + row * 0.01f;
            transform.localPosition = pos;
        }

        public void SetHiddenState(bool hidden)
        {
            isOnline = !hidden;
            if (hiddenObject != null)
                hiddenObject.SetActive(hidden);
            if (onlineObject != null)
                onlineObject.SetActive(!hidden);
        }

        public void ShowOnline()
        {
            isOnline = true;
            if (hiddenObject != null)
                hiddenObject.SetActive(false);
            if (onlineObject != null)
                onlineObject.SetActive(true);
        }

        public void CheckAndReveal()
        {
            if (!isOnline && row == 0)
                ShowOnline();
        }
        public int RemoveUnits(int amount)
        {
            int removed = Mathf.Min(unitAmount, amount);
            unitAmount -= removed;
            return removed;
        }

        public void AddUnits(int amount)
        {
            unitAmount += amount;
        }

        public void SetUnits(int amount)
        {
            unitAmount = amount;
        }
        public void ResetFabric()
        {
            SetHiddenState(false);
            SetRow(-1);
            SetCol(-1);
        }

    }
}
