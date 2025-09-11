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
        private Coroutine showUICoroutine;
        private System.Action<int, int> fabricHandler;

        private void Awake()
        {
            // Khởi tạo UI slot
            SetUIActive(false);
            if (fillImage != null) fillImage.fillAmount = 0f;
            if (progressText != null) progressText.text = "0%";
        }

        public bool TryAssign(SpoolMoveToSlot spool)
        {
            // Thử gán spool nếu slot trống
            if (IsOccupied) return false;
            ForceAssign(spool);
            return true;
        }

        public void ForceAssign(SpoolMoveToSlot spool)
        {
            // Gán spool vào slot, đăng ký sự kiện thay đổi fabric
            OccupiedBy = spool;
            currentSpool = spool.GetComponent<Spool>();

            if (currentSpool != null)
            {
                var captured = currentSpool;
                fabricHandler = (c, m) =>
                {
                    if (currentSpool == captured)
                        UpdateUI(c, m);
                };

                currentSpool.OnFabricChanged += fabricHandler;

                if (showUICoroutine != null) StopCoroutine(showUICoroutine);
                showUICoroutine = StartCoroutine(ShowUIDelayed());
            }
        }

        public void Clear()
        {
            // Xóa spool khỏi slot và reset UI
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
            // Hủy đăng ký sự kiện khi disable
            if (currentSpool != null && fabricHandler != null)
            {
                currentSpool.OnFabricChanged -= fabricHandler;
                fabricHandler = null;
            }
        }

        private void OnDestroy()
        {
            // Hủy đăng ký sự kiện khi destroy
            if (currentSpool != null && fabricHandler != null)
            {
                currentSpool.OnFabricChanged -= fabricHandler;
                fabricHandler = null;
            }
        }

        private void HandleFabricChanged(int current, int max)
        {
            // Cập nhật UI khi fabric thay đổi
            UpdateUI(current, max);
        }

        public void UpdateUI(int current, int max, System.Action onComplete = null)
        {
            // Cập nhật fill image và text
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
            // Hiển thị UI với delay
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
            // Bật/tắt UI slot
            if (bgrImage != null) bgrImage.gameObject.SetActive(active);
            if (fillImage != null) fillImage.gameObject.SetActive(active);
            if (progressText != null) progressText.gameObject.SetActive(active);
        }
    }
}
