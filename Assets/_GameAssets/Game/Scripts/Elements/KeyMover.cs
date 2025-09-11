using UnityEngine;
using DG.Tweening;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;

public class KeyMover : MonoBehaviour
{
    public int PairId;
    public float moveDuration = 0.5f;

    private GridObjectRenderer grid;

    private void Awake()
    {
        // Lấy instance của GridObjectRenderer
        grid = GridObjectRenderer.Instance;
    }

    public void MoveToLock()
    {
        // Di chuyển key đến lock tương ứng và kích hoạt spool
        if (grid == null) return;
        Transform lockTransform = null;

        // Tìm transform lock phù hợp với PairId
        foreach (Transform t in grid.transform)
        {
            if (t.name.StartsWith($"Lock_{PairId}_"))
            {
                lockTransform = t;
                break;
            }
        }

        if (lockTransform != null)
        {
            // Di chuyển key đến lock với animation, xóa lock và key sau khi hoàn thành
            transform.DOMove(lockTransform.position, moveDuration).SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                Destroy(lockTransform.gameObject);
                Destroy(gameObject);

                // Kích hoạt spool tại vị trí của lock vừa xóa
                string[] parts = lockTransform.name.Split('_');
                int row = int.Parse(parts[2]);
                int col = int.Parse(parts[3]);
                var spool = grid.GetSpoolAt(row, col);
                if (spool != null) spool.gameObject.SetActive(true);
            });
        }
    }
}
