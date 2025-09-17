using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class BoosterController : MonoBehaviour
    {

        [SerializeField] private GameObject flyEffectPrefab;
        [SerializeField] private float flyDuration = 0.5f;

        private bool booster1Active = false;
        private bool booster3Active = false;

        public void Deactivate()
        {
            // Tắt booster1 và cập nhật tick cho spools
            booster1Active = false;
            UpdateSpoolTicks();
        }

        public bool Booster1Active => booster1Active;
        public bool Booster3Active => booster3Active;

        #region Booster1
        public void ToggleBooster1()
        {
            // Bật/tắt booster1 và cập nhật tick cho spools
            booster1Active = !booster1Active;
            UpdateSpoolTicks();
        }

        private void UpdateSpoolTicks()
        {
            // Cập nhật trạng thái tick của tất cả spools dựa trên booster1
            var renderer = GridObjectRenderer.Instance;
            if (renderer == null) return;

            foreach (var spool in renderer.GetAllSpools())
                spool.SetTick(booster1Active && !spool.IsIce && (spool.IsDown || spool.IsHidden));
        }
        #endregion

        #region Booster2
        public void ActivateBooster2()
        {
            // Kích hoạt booster2 nếu điều kiện hợp lệ, di chuyển 2 roll ngẫu nhiên ra ngoài
            var flowManager = GameManager.Instance?.gridFabricRenderer?.flowManager;
            if (flowManager == null) return;

            if (!CanActivateBooster2(flowManager)) return;

            var (rollA, rollB) = PickTwoRandomTopRolls(flowManager);
            if (rollA.roll == null || rollB.roll == null) return;

            MoveRollsOutward(flowManager, rollA, rollB);
        }

        private bool CanActivateBooster2(FabricFlowManager flowManager)
        {
            // Kiểm tra xem booster2 có thể được kích hoạt (các flow đặc biệt rỗng)
            var leftFlow = flowManager.flows.Find(f => f.flowId == -2);
            var rightFlow = flowManager.flows.Find(f => f.flowId == -1);

            return !((leftFlow != null && leftFlow.rolls.Count > 0) ||
                     (rightFlow != null && rightFlow.rolls.Count > 0));
        }

        private ((FabricFlowManager.FabricFlow flow, FabricRoll roll) rollA,
                  (FabricFlowManager.FabricFlow flow, FabricRoll roll) rollB)
            PickTwoRandomTopRolls(FabricFlowManager flowManager)
        {
            // Chọn 2 roll trên cùng ngẫu nhiên từ tất cả các flow
            var topRolls = new List<(FabricFlowManager.FabricFlow flow, FabricRoll roll)>();
            foreach (var flow in flowManager.flows)
                if (flow.rolls.Count > 0 && flow.rolls[0] != null)
                    topRolls.Add((flow, flow.rolls[0]));

            if (topRolls.Count < 2) return (default, default);

            var firstIdx = Random.Range(0, topRolls.Count);
            var first = topRolls[firstIdx];
            topRolls.RemoveAt(firstIdx);

            var secondIdx = Random.Range(0, topRolls.Count);
            var second = topRolls[secondIdx];

            return (first, second);
        }

        private void MoveRollsOutward(
            FabricFlowManager flowManager,
            (FabricFlowManager.FabricFlow flow, FabricRoll roll) rollA,
            (FabricFlowManager.FabricFlow flow, FabricRoll roll) rollB)
        {
            // Di chuyển hai roll ra ngoài hai bên trái và phải
            int totalCols = flowManager.flows.Count;
            float leftTargetX = flowManager.GetFlowXPosition(0, totalCols) - flowManager.cellSpacing;
            float rightTargetX = flowManager.GetFlowXPosition(totalCols - 1, totalCols) + flowManager.cellSpacing;

            if (rollA.roll.transform.position.x <= rollB.roll.transform.position.x)
            {
                ExtractLeft(flowManager, rollA, leftTargetX);
                ExtractRight(flowManager, rollB, rightTargetX);
            }
            else
            {
                ExtractLeft(flowManager, rollB, leftTargetX);
                ExtractRight(flowManager, rollA, rightTargetX);
            }
        }

        private void ExtractLeft(FabricFlowManager flowManager, (FabricFlowManager.FabricFlow flow, FabricRoll roll) target, float targetX)
        {
            // Di chuyển roll sang flow bên trái với animation
            flowManager.ExtractFirstRollToNewFlowAnimated(
                target.flow.flowId, -2,
                new Vector3(targetX, 0, target.roll.InitialPosition.z)
            );
        }

        private void ExtractRight(FabricFlowManager flowManager, (FabricFlowManager.FabricFlow flow, FabricRoll roll) target, float targetX)
        {
            // Di chuyển roll sang flow bên phải với animation
            flowManager.ExtractFirstRollToNewFlowAnimated(
                target.flow.flowId, -1,
                new Vector3(targetX, 0, target.roll.InitialPosition.z)
            );
        }
        #endregion

        #region Booster3
        public void ToggleBooster3()
        {
            // Bật/tắt booster3 nếu có spool trên slot, cập nhật cut objects
            if (!AnySpoolOnSlot()) return;
            booster3Active = !booster3Active;
            UpdateSpoolCutObjects();
        }

        private bool AnySpoolOnSlot()
        {
            // Kiểm tra xem có spool nào đang ở slot không
            var renderer = GridObjectRenderer.Instance;
            if (renderer == null) return false;

            return renderer.GetAllSpools().Any(s => s.IsOnSlot);
        }

        private void UpdateSpoolCutObjects()
        {
            // Cập nhật trạng thái cut object của các spool dựa trên booster3
            var renderer = GridObjectRenderer.Instance;
            if (renderer == null) return;

            var spools = renderer.GetAllSpools();
            foreach (var spool in spools)
            {
                spool.SetCutObjectActive(booster3Active && spool.IsOnSlot);
            }
        }

        public void HandleBooster3Click(Spool spool)
        {
            // Xử lý click booster3 trên spool: chuyển fabric từ rolls sang spool
            if (!booster3Active) return;
            if (!spool.IsOnSlot) return;

            var renderer = GameManager.Instance.gridFabricRenderer;
            var flowManager = renderer?.flowManager;
            if (flowManager == null) return;

            var allRolls = flowManager.flows
                .SelectMany(f => f.rolls)
                .Where(r => r != null && r.FabricID == spool.SpoolID)
                .OrderBy(r => r.Row)
                .ThenBy(r => r.Col)
                .ToList();

            foreach (var roll in allRolls)
            {
                if (spool.RemainingFabric <= 0) break;

                int transferAmount = Mathf.Min(roll.UnitAmount, spool.RemainingFabric);
                Debug.LogWarning(transferAmount);

                roll.RemoveUnits(transferAmount);
                spool.AddFabricUnits(transferAmount);

                if (roll.IsEmpty)
                {
                    StartCoroutine(PlayFlyEffectAndRemoveRoll(spool.transform.position, roll, flowManager));
                }


            }

            if (spool.RemainingFabric == 0)
            {
                var spoolSlotsManager = FindObjectOfType<SpoolSlots>();
                if (spoolSlotsManager != null && spool.CurrentSlot != null)
                {
                    spoolSlotsManager.RemoveSpoolFromSlot(spool.CurrentSlot);
                }

                booster3Active = false;
                UpdateSpoolCutObjects();
            }

        }
        private IEnumerator PlayFlyEffectAndRemoveRoll(Vector3 startPos, FabricRoll roll, FabricFlowManager flowManager)
        {
            if (flyEffectPrefab == null || roll == null) yield break;

            // Spawn prefab
            GameObject effect = Instantiate(flyEffectPrefab, startPos, Quaternion.identity);

            Vector3 targetPos = roll.transform.position;

            GameManager.Instance.gridFabricRenderer.SetSidePrefabsActive(false);
            float elapsed = 0f;
            while (elapsed < flyDuration && effect != null && roll != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / flyDuration);
                effect.transform.position = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }

            if (effect != null) Destroy(effect);

            if (roll != null)
                flowManager.RemoveRollAndShift(roll);
        }

        #endregion
    }
}
