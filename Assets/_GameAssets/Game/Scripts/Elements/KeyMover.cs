using UnityEngine;
using DG.Tweening;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;

public class KeyMover : MonoBehaviour
{
    public int PairId;
    public float moveDuration = 0.5f;

    private GridObjectRenderer grid;
    private Spool attachedSpool;

    private void Awake()
    {
        // Lấy instance của GridObjectRenderer
        grid = GridObjectRenderer.Instance;
    }

    public void Init(Spool spool)
    {
        // Gắn spool cho key và đăng ký lắng nghe khi spool đổi trạng thái
        attachedSpool = spool;
        attachedSpool.OnCanMoveChanged += OnSpoolStateChanged;

        UpdateLocalPosition();
    }

    private void OnDestroy()
    {
        // Hủy đăng ký event khi key bị destroy
        if (attachedSpool != null)
            attachedSpool.OnCanMoveChanged -= OnSpoolStateChanged;
    }

    private void OnSpoolStateChanged(bool canMove)
    {
        // Khi spool đổi trạng thái thì update lại vị trí local của key
        UpdateLocalPosition();
    }

    private void UpdateLocalPosition()
    {
        if (attachedSpool == null) return;

        // Khi spool Up thì Pz = -0.03, khi Down/Hidden thì Pz = -0.01
        float pz = attachedSpool.CanMove ? -0.03f : -0.01f;
        transform.localPosition = new Vector3(0f, 0.05f, pz);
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
