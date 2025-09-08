using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using UnityEngine;
using DG.Tweening;

namespace Com.Hapiga.CoffeeMoe.Element
{
    public class IceTimer : MonoBehaviour
    {
        [Header("Turns")]
        [SerializeField] private int maxTurns = 4;
        private int remainingTurns;

        [Header("Visuals")]
        [SerializeField] private GameObject iceUp1Object;
        [SerializeField] private GameObject iceUp2Object;
        [SerializeField] private GameObject iceUp3Object;
        [SerializeField] private GameObject iceUp4Object;
        [SerializeField] private GameObject iceDownObject;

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
            UpdateVisual();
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

            parentSpool.OnCanMoveChanged += OnSpoolCanMoveChanged;
            OnSpoolCanMoveChanged(parentSpool.CanMove);

            GridObjectRenderer.Instance.OnPipeBaseCleared += OnPipeBaseCleared;
        }

        private void OnDisable()
        {
            if (isActive)
                TurnManager.OnTurnTaken -= OnTurnTaken;

            parentSpool.OnCanMoveChanged -= OnCanMoveChanged;
            parentSpool.OnCanMoveChanged -= OnSpoolCanMoveChanged;
            GridObjectRenderer.Instance.OnPipeBaseCleared -= OnPipeBaseCleared;
        }

        private void OnPipeBaseCleared(int row, int col)
        {
            if (IsNeighbor(row, col))
            {
                StepTurn();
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
            StepTurn();
        }

        private void StepTurn()
        {
            remainingTurns--;
            if (remainingTurns <= 0)
            {
                Destroy(gameObject);
            }
            else
            {
                UpdateVisual();
            }
        }

        private void OnSpoolCanMoveChanged(bool canMove)
        {
            if (iceDownObject != null) iceDownObject.SetActive(!canMove);
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (!parentSpool.CanMove)
            {
                if (iceUp1Object != null) iceUp1Object.SetActive(false);
                if (iceUp2Object != null) iceUp2Object.SetActive(false);
                if (iceUp3Object != null) iceUp3Object.SetActive(false);
                if (iceUp4Object != null) iceUp4Object.SetActive(false);
                return;
            }

            if (iceUp1Object != null) iceUp1Object.SetActive(false);
            if (iceUp2Object != null) iceUp2Object.SetActive(false);
            if (iceUp3Object != null) iceUp3Object.SetActive(false);
            if (iceUp4Object != null) iceUp4Object.SetActive(false);

            switch (remainingTurns)
            {
                case 4:
                    if (iceUp1Object != null) { iceUp1Object.SetActive(true); Bounce(iceUp1Object); }
                    break;
                case 3:
                    if (iceUp2Object != null) { iceUp2Object.SetActive(true); Bounce(iceUp2Object); }
                    break;
                case 2:
                    if (iceUp3Object != null) { iceUp3Object.SetActive(true); Bounce(iceUp3Object); }
                    break;
                case 1:
                    if (iceUp4Object != null) { iceUp4Object.SetActive(true); Bounce(iceUp4Object); }
                    break;
            }

            parentSpool.PlayBounceAnimation();
        }

        private void Bounce(GameObject obj)
        {
            if (obj == null) return;
            Transform t = obj.transform;
            Vector3 original = t.localScale;
            Sequence seq = DOTween.Sequence();
            seq.Append(t.DOScale(original * 0.7f, 0.05f).SetEase(Ease.OutQuad));
            seq.Append(t.DOScale(original * 1.2f, 0.05f).SetEase(Ease.InOutQuad));
            seq.Append(t.DOScale(original, 0.05f).SetEase(Ease.OutQuad));
        }
    }
}
