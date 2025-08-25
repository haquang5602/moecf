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
        grid = FindObjectOfType<GridObjectRenderer>();
    }

    public void MoveToLock()
    {
        if (grid == null) return;
        Transform lockTransform = null;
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
            transform.DOMove(lockTransform.position, moveDuration).SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                Destroy(lockTransform.gameObject);
                Destroy(gameObject); 

                string[] parts = lockTransform.name.Split('_'); 
                int row = int.Parse(parts[2]);
                int col = int.Parse(parts[3]);
                var spool = grid.GetSpoolAt(row, col);
                if (spool != null) spool.gameObject.SetActive(true);
            });
        }
    }
}
