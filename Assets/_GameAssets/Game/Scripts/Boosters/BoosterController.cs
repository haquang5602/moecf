using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.Renderers;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class BoosterController : MonoBehaviour
    {
        private bool booster1Active = false;
        private bool booster3Active = false;

        private bool AnyAnimationPlaying()
        {
            var fabricFlow = GameManager.Instance?.gridFabricRenderer?.flowManager;
            if (fabricFlow != null && fabricFlow.IsAnimating)
                return true;

            var spools = GridObjectRenderer.Instance?.GetAllSpools();
            if (spools != null && spools.Any(s =>
            {
                var moveComp = s.GetComponent<SpoolMoveToSlot>();
                return moveComp != null && moveComp.IsAnimating;
            }))
                return true;

            return false;
        }

        private void Update()
        {
            if (AnyAnimationPlaying()) return;
            if (Input.GetKeyDown(KeyCode.Alpha1))
                ToggleBooster1();

            if (Input.GetKeyDown(KeyCode.Alpha2))
                ActivateBooster2();

            if (Input.GetKeyDown(KeyCode.Alpha3))
                ToggleBooster3();

        }

        public void Deactivate()
        {
            booster1Active = false;
            UpdateSpoolTicks();
        }

        public bool Booster1Active => booster1Active;
        public bool Booster3Active => booster3Active;

        #region Booster1
        private void ToggleBooster1()
        {
            booster1Active = !booster1Active;
            UpdateSpoolTicks();
        }

        private void UpdateSpoolTicks()
        {
            var renderer = GridObjectRenderer.Instance;
            if (renderer == null) return;

            foreach (var spool in renderer.GetAllSpools())
                spool.SetTick(booster1Active && !spool.IsIce && (spool.IsDown || spool.IsHidden));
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

        #region Booster3
        private void ToggleBooster3()
        {
            if (!AnySpoolOnSlot()) return;
            booster3Active = !booster3Active;
            UpdateSpoolCutObjects();
        }

        private bool AnySpoolOnSlot()
        {
            var renderer = GridObjectRenderer.Instance;
            if (renderer == null) return false;

            return renderer.GetAllSpools().Any(s => s.IsOnSlot);
        }

        private void UpdateSpoolCutObjects()
        {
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

                roll.RemoveUnits(transferAmount);
                spool.AddFabricUnits(transferAmount);

                if (roll.IsEmpty)
                    flowManager.RemoveRollAndShift(roll);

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



        #endregion
    }
}
