using Com.Hapiga.CoffeeMoe.Renderers;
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

            GridObjectRenderer.OnPipeBaseCleared += OnPipeBaseCleared;
        }

        private void OnDisable()
        {
            if (isActive)
                SpoolMoveToSlot.OnSpoolMoved -= OnSpoolMoved;

            parentSpool.OnCanMoveChanged -= OnCanMoveChanged;

            GridObjectRenderer.OnPipeBaseCleared -= OnPipeBaseCleared;
        }

        private void OnPipeBaseCleared(int row, int col)
        {
            if (IsNeighbor(row, col))
            {
                remainingTurns--;
                if (remainingTurns <= 0)
                {
                    Destroy(gameObject);
                }
            }
        }

        private bool IsNeighbor(int r, int c)
        {
            int dr = Mathf.Abs(parentSpool.Row - r);
            int dc = Mathf.Abs(parentSpool.Col - c);
            return (dr + dc == 1);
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
