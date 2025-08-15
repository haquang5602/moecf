using System.Collections.Generic;
using UnityEngine;

public class ColorCheckManager : MonoBehaviour
{
    public FabricFlowManager FabricFlowManager;
    public SpoolSlots SpoolSlots;

    void Update()
    {
        CheckMatchingIDs();
    }

    private void CheckMatchingIDs()
    {
        if (FabricFlowManager == null || SpoolSlots == null)
            return;

        List<Spool> spoolsOnSlots = SpoolSlots.GetSpoolsOnSlots();

        foreach (var spool in spoolsOnSlots)
        {
            FabricFlow chosenFlow = null;

            foreach (var flow in FabricFlowManager.flows)
            {
                if (flow.rolls.Count == 0 || flow.rolls[0] == null)
                    continue;

                if (flow.rolls[0].FabricID == spool.SpoolID)
                {
                    if (chosenFlow == null ||
                        flow.firstRollAppearTime < chosenFlow.firstRollAppearTime)
                    {
                        chosenFlow = flow;
                    }
                }
            }
            if (chosenFlow != null && !spool.IsProcessing)
            {
                spool.IsProcessing = true;

                FabricRoll firstRoll = chosenFlow.rolls[0];
                int needed = spool.MaxFabric - spool.CurrentFabric;
                int available = firstRoll.UnitAmount;

                int transfer = Mathf.Min(needed, available);
                spool.AddFabricUnits(transfer);
                firstRoll.RemoveUnits(transfer);

                if (spool.IsFull)
                {
                    SpoolSlots.RemoveSpoolFromSlot(spool.CurrentSlot);
                    spool.ResetFabric();
                }

                if (firstRoll.IsEmpty)
                {
                    FabricFlowManager.RemoveFirstRoll(chosenFlow.flowId);
                }

                spool.IsProcessing = false;
            }
        }
    }
}
