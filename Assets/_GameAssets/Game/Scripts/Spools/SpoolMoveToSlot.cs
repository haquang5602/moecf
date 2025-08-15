using UnityEngine;

[RequireComponent(typeof(Spool))]
public class SpoolMoveToSlot : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private MonoBehaviour slotManagerSource;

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

            spool.SetOnSlot(targetSlot);
            slotManager.AssignSlot(targetSlot, this);
        }
    }


    private void OnMouseDown()
    {
        if (spool.IsOnSlot || slotManager == null)
            return;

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
