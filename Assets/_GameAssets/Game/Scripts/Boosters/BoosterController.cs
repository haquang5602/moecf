using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class BoosterController : MonoBehaviour
    {
        private bool boosterActive = false;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                ToggleBooster1();

            if (Input.GetKeyDown(KeyCode.Alpha2))
                ActivateBooster2();
        }

        public void Deactivate()
        {
            boosterActive = false;
            UpdateSpoolTicks();
        }

        public bool IsActive => boosterActive;

        #region Booster1
        private void ToggleBooster1()
        {
            boosterActive = !boosterActive;
            UpdateSpoolTicks();
        }

        private void UpdateSpoolTicks()
        {
            var renderer = GridObjectRenderer.Instance;
            if (renderer == null) return;

            foreach (var spool in renderer.GetAllSpools())
                spool.SetTick(boosterActive && !spool.IsIce && (spool.IsDown || spool.IsHidden));
        }
        #endregion

        #region Booster2
        private void ActivateBooster2()
        {
            var flowManager = GameManager.Instance?.gridFabricRenderer?.flowManager;
            if (flowManager == null) return;

            if (!CanActivateBooster2(flowManager)) return;

            var (rollA, rollB) = PickTwoRandomTopRolls(flowManager);
            if (rollA.roll == null || rollB.roll == null) return;

            MoveRollsOutward(flowManager, rollA, rollB);
        }

        private bool CanActivateBooster2(FabricFlowManager flowManager)
        {
            var leftFlow = flowManager.flows.Find(f => f.flowId == -2);
            var rightFlow = flowManager.flows.Find(f => f.flowId == -1);

            return !((leftFlow != null && leftFlow.rolls.Count > 0) ||
                     (rightFlow != null && rightFlow.rolls.Count > 0));
        }

        private ((FabricFlowManager.FabricFlow flow, FabricRoll roll) rollA,
                  (FabricFlowManager.FabricFlow flow, FabricRoll roll) rollB)
            PickTwoRandomTopRolls(FabricFlowManager flowManager)
        {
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
            flowManager.ExtractFirstRollToNewFlowAnimated(
                target.flow.flowId, -2,
                new Vector3(targetX, target.roll.InitialPosition.y, target.roll.InitialPosition.z)
            );
        }

        private void ExtractRight(FabricFlowManager flowManager, (FabricFlowManager.FabricFlow flow, FabricRoll roll) target, float targetX)
        {
            flowManager.ExtractFirstRollToNewFlowAnimated(
                target.flow.flowId, -1,
                new Vector3(targetX, target.roll.InitialPosition.y, target.roll.InitialPosition.z)
            );
        }
        #endregion
    }
}
