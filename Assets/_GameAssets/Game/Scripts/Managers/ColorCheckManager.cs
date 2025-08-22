using System.Collections.Generic;
using UnityEngine;
using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.SpoolSlot;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class ColorCheckManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FabricFlowManager fabricFlowManager;
        [SerializeField] private SpoolSlots spoolSlots;

        private void Update()
        {
            ProcessSpools();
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
            spool.IsProcessing = true;

            FabricRoll firstRoll = flow.rolls[0];
            int transferAmount = Mathf.Min(spool.MaxFabric - spool.CurrentFabric, firstRoll.UnitAmount);

            spool.AddFabricUnits(transferAmount);
            firstRoll.RemoveUnits(transferAmount);

            if (spool.IsFull)
            {
                spoolSlots.RemoveSpoolFromSlot(spool.CurrentSlot);
                spool.ResetFabric();
            }

            if (firstRoll.IsEmpty)
            {
                fabricFlowManager.RemoveFirstRoll(flow.flowId);
            }

            spool.IsProcessing = false;
        }


    }
}
