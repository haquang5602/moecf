using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class ColorCheckManager : MonoBehaviour
    {
        [SerializeField] private FabricFlowManager fabricFlowManager;
        [SerializeField] private SpoolSlots spoolSlots;
        [SerializeField] private float loseDelay = 0.5f;

        private float loseCheckTimer = -1f;

        private void Update()
        {
            ProcessSpools();
            HandleLoseCheck();
        }

        private void ProcessSpools()
        {
            if (fabricFlowManager == null || spoolSlots == null) return;

            foreach (var spool in spoolSlots.GetSpoolsOnSlots())
            {
                if (spool.IsProcessing) continue;

                var chosenFlow = FindMatchingFlow(spool);
                if (chosenFlow == null) continue;

                ProcessSpoolWithFlow(spool, chosenFlow);
            }
        }

        private FabricFlowManager.FabricFlow FindMatchingFlow(Spool spool)
        {
            FabricFlowManager.FabricFlow chosenFlow = null;

            foreach (var flow in fabricFlowManager.flows)
            {
                if (flow.rolls.Count == 0 || flow.rolls[0] == null) continue;

                var firstRoll = flow.rolls[0];
                if (firstRoll.IsRemoving) continue;
                if (firstRoll.FabricID != spool.SpoolID) continue;

                if (chosenFlow == null || flow.firstRollAppearTime < chosenFlow.firstRollAppearTime)
                    chosenFlow = flow;
            }

            return chosenFlow;
        }

        private void ProcessSpoolWithFlow(Spool spool, FabricFlowManager.FabricFlow flow)
        {
            if (flow.rolls.Count == 0) return;

            spool.IsProcessing = true;

            FabricRoll firstRoll = flow.rolls[0];
            int transferAmount = Mathf.Min(spool.RemainingFabric, firstRoll.UnitAmount);

            spool.AddFabricUnits(transferAmount);
            firstRoll.RemoveUnits(transferAmount);

            if (firstRoll.IsEmpty)
            {
                fabricFlowManager.RemoveFirstRoll(flow.flowId, () =>
                {
                    if (spool.RemainingFabric == 0)
                    {
                        spoolSlots.RemoveSpoolFromSlot(spool.CurrentSlot);
                        spool.ResetFabric();
                    }

                    spool.IsProcessing = false;
                });
            }
            else
            {
                if (spool.RemainingFabric == 0)
                {
                    spoolSlots.RemoveSpoolFromSlot(spool.CurrentSlot);
                    spool.ResetFabric();
                }

                spool.IsProcessing = false;
            }
        }

        private void HandleLoseCheck()
        {
            if (spoolSlots == null || fabricFlowManager == null) return;

            bool danger = !spoolSlots.HasFreeSlot() &&
                          !fabricFlowManager.IsAnimating &&
                          !HasAnyMatchingSpool();

            if (danger)
            {
                if (loseCheckTimer < 0f)
                {
                    loseCheckTimer = Time.time;
                }
                else if (Time.time - loseCheckTimer >= loseDelay)
                {
                    LevelStateManager.Instance?.LoseLevel();
                    loseCheckTimer = -1f;
                }
            }
            else
            {
                loseCheckTimer = -1f;
            }
        }

        private bool HasAnyMatchingSpool()
        {
            foreach (var spool in spoolSlots.GetSpoolsOnSlots())
            {
                foreach (var flow in fabricFlowManager.flows)
                {
                    if (flow.rolls.Count == 0 || flow.rolls[0] == null) continue;
                    var firstRoll = flow.rolls[0];
                    if (firstRoll.IsRemoving) continue;
                    if (firstRoll.FabricID == spool.SpoolID) return true;
                }
            }
            return false;
        }
    }
}
