using Com.Hapiga.CoffeeMoe.SpoolSlot;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Element
{
    public class IceTimer : MonoBehaviour
    {
        [SerializeField] private int maxTurns = 4;
        private int remainingTurns;
        private Spool parentSpool;
        private bool isActive = false;

        private void Awake()
        {
            parentSpool = GetComponentInParent<Spool>();
            if (parentSpool == null)
            {
                Debug.LogError("IceTimer must be child of a Spool!");
                Destroy(this);
                return;
            }

            remainingTurns = maxTurns;
        }

        private void OnEnable()
        {
            if (parentSpool.CanMove)
            {
                isActive = true;
                SpoolMoveToSlot.OnSpoolMoved += OnSpoolMoved;
            }
            else
            {
                parentSpool.OnCanMoveChanged += OnCanMoveChanged;
            }
        }

        private void OnDisable()
        {
            if (isActive)
                SpoolMoveToSlot.OnSpoolMoved -= OnSpoolMoved;

            parentSpool.OnCanMoveChanged -= OnCanMoveChanged;
        }

        private void OnCanMoveChanged(bool canMove)
        {
            if (canMove && !isActive)
            {
                isActive = true;
                SpoolMoveToSlot.OnSpoolMoved += OnSpoolMoved;
            }
        }

        private void OnSpoolMoved(Spool movedSpool)
        {
            if (movedSpool == parentSpool) return;

            remainingTurns--;

            if (remainingTurns <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
