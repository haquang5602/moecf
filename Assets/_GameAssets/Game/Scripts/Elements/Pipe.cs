using Com.Hapiga.CoffeeMoe.Renderers;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Com.Hapiga.CoffeeMoe.Element
{
    public enum PipeDirection { Up = 1, Down, Left, Right }

    public class Pipe : MonoBehaviour
    {
        private int row, col;
        private PipeDirection direction;
        private Queue<int> spawnQueue = new();
        private GridObjectRenderer gridRenderer;
        private bool isSpoolOnBase;

        private int totalQueueCount;
        private int spawnedCount;

        private Transform pipeVisual;

        [SerializeField] private TextMeshProUGUI queueText;

        public event System.Action OnPipeQueueComplete;
        public event System.Action OnLastSpoolPlaced;

        public int Row => row;
        public int Col => col;

        public void Init(GridObjectRenderer renderer)
        {
            // Khởi tạo pipe với GridObjectRenderer
            gridRenderer = renderer;
            isSpoolOnBase = false;
            if (pipeVisual == null && transform.childCount > 0)
                pipeVisual = transform.GetChild(0);

            UpdateQueueText();
        }

        public void SetGridPosition(int r, int c)
        {
            // Thiết lập vị trí hàng/cột của pipe
            row = r;
            col = c;
        }

        public void SetDirection(PipeDirection dir)
        {
            // Thiết lập hướng của pipe và xoay visual
            direction = dir;
            float angle = dir switch
            {
                PipeDirection.Up => -90,
                PipeDirection.Right => 0,
                PipeDirection.Down => 90,
                PipeDirection.Left => 180,
                _ => 0
            };

            if (pipeVisual != null)
                pipeVisual.localEulerAngles = new Vector3(0, angle, 0);
        }

        public void SetQueue(List<int> ids)
        {
            // Thiết lập danh sách spool sẽ spawn từ pipe
            spawnQueue.Clear();
            foreach (var id in ids) spawnQueue.Enqueue(id);

            var (br, bc) = GetBaseCell();
            bool occupied = gridRenderer.occupancyManager.IsOccupied(br, bc);
            int existing = occupied ? 1 : 0;

            totalQueueCount = ids.Count + existing;
            spawnedCount = 0;

            if (ids.Count > 0)
            {
                gridRenderer.MarkBaseReserved(br, bc);
                gridRenderer.occupancyManager.SetOccupied(br, bc, true);
            }

            UpdateQueueText();
        }

        public void TrySpawnNext()
        {
            // Thử spawn spool tiếp theo từ queue
            if (spawnQueue.Count == 0 || gridRenderer == null || isSpoolOnBase) return;

            var (br, bc) = GetBaseCell();
            if (gridRenderer.GetSpoolAt(br, bc) != null) return;

            int id = spawnQueue.Dequeue();
            bool wasLastQueued = spawnQueue.Count == 0;
            isSpoolOnBase = true;
            DOVirtual.DelayedCall(0.3f, () =>
            {
                gridRenderer.SpawnSpoolAt(br, bc, id, transform.localPosition);
                spawnedCount++;
                isSpoolOnBase = false;

                UpdateQueueText();

                if (wasLastQueued)
                {
                    gridRenderer.UnmarkBaseReserved(br, bc);
                    OnLastSpoolPlaced?.Invoke();
                }

                if (spawnedCount >= totalQueueCount)
                    OnPipeQueueComplete?.Invoke();
            });
        }

        public bool IsBaseCell(int r, int c)
        {
            // Kiểm tra xem ô cho trước có phải là base cell của pipe
            var (br, bc) = GetBaseCell();
            return br == r && bc == c;
        }

        public (int, int) GetBaseCell()
        {
            // Lấy vị trí base cell dựa trên hướng của pipe
            return direction switch
            {
                PipeDirection.Up => (row - 1, col),
                PipeDirection.Down => (row + 1, col),
                PipeDirection.Left => (row, col - 1),
                PipeDirection.Right => (row, col + 1),
                _ => (row, col)
            };
        }

        private void UpdateQueueText()
        {
            if (queueText != null)
            {
                int remaining = spawnQueue.Count;
                queueText.text = remaining > 0 ? remaining.ToString() : "";
            }
        }
    }
}
