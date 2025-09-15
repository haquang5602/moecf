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
        [SerializeField] private SpoolFillSpriteDatabase spoolFillDatabase;

        public SpoolMoveToSlot OccupiedBy { get; private set; }
        public bool IsOccupied => OccupiedBy != null;

        private Spool currentSpool;
        private Tween fillTween;
        private Coroutine showUICoroutine;
        private System.Action<int, int> fabricHandler;

        private void Awake()
        {
            SetUIActive(false);
            if (fillImage != null) fillImage.fillAmount = 0f;
            if (progressText != null) progressText.text = "0%";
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
                if (spoolFillDatabase != null && fillImage != null)
                {
                    Sprite fillSprite = spoolFillDatabase.GetSpriteForId(currentSpool.SpoolID);
                    if (fillSprite != null)
                        fillImage.sprite = fillSprite;
                }

                var captured = currentSpool;
                //fabricHandler = (c, m) =>
                //{
                //    if (currentSpool == captured) 
                //        UpdateUI(c, m);
                //};

                currentSpool.OnFabricChanged += fabricHandler;

                if (showUICoroutine != null) StopCoroutine(showUICoroutine);
                showUICoroutine = StartCoroutine(ShowUIDelayed());
            }
        }

        public void Clear()
        {
            if (currentSpool != null && fabricHandler != null)
            {
                currentSpool.OnFabricChanged -= fabricHandler;
                fabricHandler = null;
            }

            OccupiedBy = null;
            currentSpool = null;

            if (showUICoroutine != null)
            {
                StopCoroutine(showUICoroutine);
                showUICoroutine = null;
            }

            fillTween?.Kill();

            if (fillImage != null) fillImage.fillAmount = 0f;
            if (progressText != null) progressText.text = "0%";

            SetUIActive(false);
        }

        private void OnDisable()
        {
            if (currentSpool != null && fabricHandler != null)
            {
                currentSpool.OnFabricChanged -= fabricHandler;
                fabricHandler = null;
            }
        }

        private void OnDestroy()
        {
            if (currentSpool != null && fabricHandler != null)
            {
                currentSpool.OnFabricChanged -= fabricHandler;
                fabricHandler = null;
            }
        }

        public void UpdateUI(int current, int max, System.Action onComplete = null)
        {
            //Debug.Log(current);
            if (max <= 0 || fillImage == null) return;

            float targetFill = (float)(max - current) / max;

            fillTween?.Kill();
            fillTween = fillImage.DOFillAmount(targetFill, tweenDuration).SetEase(Ease.OutQuad)
                .OnUpdate(() =>
                {
                    if (progressText != null)
                        progressText.text = $"{Mathf.RoundToInt(fillImage.fillAmount * 100f)}%";
                })
                .OnComplete(() => onComplete?.Invoke());
        }

        private IEnumerator ShowUIDelayed()
        {
            yield return new WaitForSeconds(uiShowDelay);
            SetUIActive(true);

            if (currentSpool != null && currentSpool.MaxFabric > 0 && fillImage != null)
            {
                float startFill = (float)(currentSpool.MaxFabric - currentSpool.CurrentFabric) / currentSpool.MaxFabric;
                if (float.IsNaN(startFill) || float.IsInfinity(startFill)) startFill = 0f;
                int startPercent = Mathf.RoundToInt(startFill * 100f);

                fillImage.fillAmount = Mathf.Clamp01(startFill);
                if (progressText != null) progressText.text = $"{startPercent}%";
            }

            showUICoroutine = null;
        }

        private void SetUIActive(bool active)
        {
            if (bgrImage != null) bgrImage.gameObject.SetActive(active);
            if (fillImage != null) fillImage.gameObject.SetActive(active);
            if (progressText != null) progressText.gameObject.SetActive(active);
        }
    }
}
