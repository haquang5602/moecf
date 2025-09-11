using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class Slot : MonoBehaviour
    {
        [SerializeField] private Image bgrImage;
        [SerializeField] private Image fillImage;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private float uiShowDelay = 0.2f;
        [SerializeField] private float tweenDuration = 0.3f;

        public SpoolMoveToSlot OccupiedBy { get; private set; }
        public bool IsOccupied => OccupiedBy != null;

        private Spool currentSpool;
        private Tween fillTween;
        private Tween textTween;
        private Coroutine showUICoroutine;

        private void Awake()
        {
            SetUIActive(false);
        }

        public bool TryAssign(SpoolMoveToSlot spool)
        {
            if (IsOccupied) return false;
            ForceAssign(spool);
            return true;
        }

        public void ForceAssign(SpoolMoveToSlot spool)
        {
            OccupiedBy = spool;
            currentSpool = spool.GetComponent<Spool>();

            if (currentSpool != null)
            {
                currentSpool.OnFabricChanged += HandleFabricChanged;

                if (showUICoroutine != null) StopCoroutine(showUICoroutine);
                showUICoroutine = StartCoroutine(ShowUIDelayed());
            }
        }

        public void Clear()
        {
            if (currentSpool != null)
                currentSpool.OnFabricChanged -= HandleFabricChanged;

            OccupiedBy = null;
            currentSpool = null;

            if (showUICoroutine != null)
            {
                StopCoroutine(showUICoroutine);
                showUICoroutine = null;
            }

            fillTween?.Kill();
            textTween?.Kill();

            SetUIActive(false);
        }

        private void HandleFabricChanged(int current, int max)
        {
            UpdateUI(current, max);
        }

        public void UpdateUI(int current, int max, System.Action onComplete = null)
        {
            if (max <= 0) return;

            float targetFill = (float)(max - current) / max;
            int targetPercent = Mathf.RoundToInt(targetFill * 100f);

            if (fillImage != null)
            {
                fillTween?.Kill();
                fillTween = fillImage.DOFillAmount(targetFill, tweenDuration).SetEase(Ease.OutQuad)
                    .OnComplete(() => onComplete?.Invoke());
            }

            if (progressText != null)
            {
                int currentValue = fillImage != null ? Mathf.RoundToInt(fillImage.fillAmount * 100f) : 0;

                textTween?.Kill();
                textTween = DOTween.To(
                    () => currentValue,
                    v => { progressText.text = $"{v}%"; },
                    targetPercent,
                    tweenDuration
                ).SetEase(Ease.OutQuad);
            }
        }

        private IEnumerator ShowUIDelayed()
        {
            yield return new WaitForSeconds(uiShowDelay);
            SetUIActive(true);

            if (currentSpool != null)
            {
                float startFill = (float)(currentSpool.MaxFabric - currentSpool.CurrentFabric) / currentSpool.MaxFabric;
                int startPercent = Mathf.RoundToInt(startFill * 100f);

                if (fillImage != null) fillImage.fillAmount = startFill;
                if (progressText != null) progressText.text = $"{startPercent}%";
            }
        }

        private void SetUIActive(bool active)
        {
            if (bgrImage != null) bgrImage.gameObject.SetActive(active);
            if (fillImage != null) fillImage.gameObject.SetActive(active);
            if (progressText != null) progressText.gameObject.SetActive(active);
        }
    }
}
