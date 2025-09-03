using Com.Hapiga.CoffeeMoe.Manager;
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
                TurnManager.OnTurnTaken += OnTurnTaken;
            }
            else
            {
                parentSpool.OnCanMoveChanged += OnCanMoveChanged;
            }

            GridObjectRenderer.Instance.OnPipeBaseCleared += OnPipeBaseCleared;
        }

        private void OnDisable()
        {
            if (isActive)
                TurnManager.OnTurnTaken -= OnTurnTaken;

            parentSpool.OnCanMoveChanged -= OnCanMoveChanged;
            GridObjectRenderer.Instance.OnPipeBaseCleared -= OnPipeBaseCleared;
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
                TurnManager.OnTurnTaken += OnTurnTaken;
            }
        }

        private void OnTurnTaken()
        {
            remainingTurns--;
            if (remainingTurns <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
