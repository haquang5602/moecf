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
            // Lưu lại vị trí ban đầu của roll
            InitialPosition = transform.position;
        }

        public int Row => row;
        public void SetRow(int r)
        {
            // Thiết lập hàng và cập nhật z-position
            row = r;
            UpdateZPosition();
        }

        public int Col => col;
        public void SetCol(int c)
        {
            // Thiết lập cột
            col = c;
        }

        private void UpdateZPosition()
        {
            // Cập nhật z-position dựa trên row để xếp lớp roll
            Vector3 pos = transform.localPosition;
            pos.z = 0f + row * 0.01f;
            transform.localPosition = pos;
        }

        public void SetHiddenState(bool hidden)
        {
            // Ẩn hoặc hiện roll dựa trên trạng thái hidden
            isOnline = !hidden;
            if (hiddenObject != null)
                hiddenObject.SetActive(hidden);
            if (onlineObject != null)
                onlineObject.SetActive(!hidden);
        }

        public void ShowOnline()
        {
            // Hiển thị roll online
            isOnline = true;
            if (hiddenObject != null)
                hiddenObject.SetActive(false);
            if (onlineObject != null)
                onlineObject.SetActive(true);
        }

        public void CheckAndReveal()
        {
            // Kiểm tra và reveal roll nếu row = 0
            if (!isOnline && row == 0)
                ShowOnline();
        }

        public int RemoveUnits(int amount)
        {
            // Loại bỏ unit từ roll và trả về số lượng bị remove
            int removed = Mathf.Min(unitAmount, amount);
            unitAmount -= removed;
            return removed;
        }

        public void AddUnits(int amount)
        {
            // Thêm unit vào roll
            unitAmount += amount;
        }

        public void SetUnits(int amount)
        {
            // Thiết lập unit của roll
            unitAmount = amount;
        }

        public void ResetFabric()
        {
            // Reset roll về trạng thái ban đầu
            SetHiddenState(false);
            SetRow(-1);
            SetCol(-1);
            IsRemoving = false;
            unitAmount = 1;
        }
    }
}
