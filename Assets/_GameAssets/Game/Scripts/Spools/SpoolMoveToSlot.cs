using UnityEngine;

[RequireComponent(typeof(Spool))]
public class SpoolMoveToSlot : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private MonoBehaviour slotManagerSource;

    [SerializeField] private GridBaseRenderer baseRenderer;
    [SerializeField] private GridOccupancyManager occupancy;

    private ISlotManager slotManager;
    private Spool spool;
    private bool isMoving = false;
    private Transform targetSlot;

    private void Awake()
    {
        spool = GetComponent<Spool>();
        slotManager = slotManagerSource as ISlotManager;

        if (slotManager == null)
        {
            Debug.LogError("slotManagerSource must implement ISlotManager");
        }
    }

    private void Update()
    {
        if (isMoving && targetSlot != null)
        {
            MoveToTarget();
        }
    }

    private void MoveToTarget()
    {
        Vector3 targetPos = new Vector3(targetSlot.position.x, targetSlot.position.y, transform.position.z);

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            transform.position = targetPos;
            isMoving = false;

            occupancy.SetOccupied(spool.Row, spool.Col, false);

            spool.SetOnSlot(targetSlot);
            slotManager.AssignSlot(targetSlot, this);
        }
    }



    private void OnMouseDown()
    {
        if (spool.IsOnSlot || slotManager == null)
            return;

        int sr = spool.Row;
        int sc = spool.Col;

        if (sr != 0)
        {
            var finder = new GridPathFinder(
                baseRenderer.config.rows,
                baseRenderer.config.cols,
                baseRenderer.config.layout,
                occupancy.GetOccupiedGrid()
            );

            if (!finder.HasPathToTop(sr, sc))
            {
                //Debug.Log("Không có đường lên trên cùng → chặn move");
                return;
            }
        }

        if (slotManager.TryGetFreeSlot(out Transform freeSlot))
        {
            if (slotManager.ReserveSlot(freeSlot, this))
            {
                targetSlot = freeSlot;
                isMoving = true;
            }
        }
    }


}
