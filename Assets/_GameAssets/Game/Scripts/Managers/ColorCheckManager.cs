using Com.Hapiga.CoffeeMoe.Fabric;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class ColorCheckManager : MonoBehaviour
    {
        [SerializeField] private FabricFlowManager fabricFlowManager;
        [SerializeField] private SpoolSlots spoolSlots;
        [SerializeField] private float loseDelay = 0.5f;
        [SerializeField] private float spoolBlockTime = 0.5f;

        private float loseCheckTimer = -1f;
        private Dictionary<int, float> spoolCooldowns = new Dictionary<int, float>();

        private void Update()
        {
            ProcessSpools();
            HandleLoseCheck();
        }

        private void ProcessSpools()
        {
            if (fabricFlowManager == null || spoolSlots == null) return;

            var grouped = spoolSlots.GetSpoolsOnSlots()
                .GroupBy(s => s.SpoolID)
                .ToDictionary(g => g.Key, g => g.OrderBy(s => s.ArrivalTime).ToList());

            foreach (var kv in grouped)
            {
                int spoolID = kv.Key;
                var firstSpool = kv.Value.FirstOrDefault();
                if (firstSpool == null) continue;

                if (spoolCooldowns.TryGetValue(spoolID, out float blockTime) && Time.time < blockTime)
                    continue;

                if (firstSpool.RemainingFabric <= 0) continue;

                var matchingFlows = FindAllMatchingFlows(firstSpool);
                if (matchingFlows.Count == 0) continue;

                if (matchingFlows.Count > firstSpool.RemainingFabric)
                    spoolCooldowns[spoolID] = Time.time + spoolBlockTime;

                ProcessSpoolWithFlows(firstSpool, matchingFlows);
            }
        }

        private List<FabricFlowManager.FabricFlow> FindAllMatchingFlows(Spool spool)
        {
            var result = new List<FabricFlowManager.FabricFlow>();
            foreach (var flow in fabricFlowManager.flows)
            {
                if (flow.rolls.Count == 0 || flow.rolls[0] == null) continue;
                var firstRoll = flow.rolls[0];
                if (firstRoll.IsRemoving) continue;
                if (firstRoll.FabricID == spool.SpoolID)
                    result.Add(flow);
            }
            return result.OrderBy(f => f.firstRollAppearTime).ToList();
        }

        private void ProcessSpoolWithFlows(Spool spool, List<FabricFlowManager.FabricFlow> flows)
        {
            if (flows.Count == 0 || spool.RemainingFabric <= 0) return;

            int excess = flows.Count - spool.RemainingFabric;
            if (excess > 0)
            {
                for (int i = flows.Count - 1; i >= 0 && excess > 0; i--)
                {
                    flows.RemoveAt(i);
                    excess--;
                }
            }

            foreach (var flow in flows)
            {
                var firstRoll = flow.rolls[0];
                if (firstRoll == null || firstRoll.IsRemoving) continue;

                if (spool.RemainingFabric > 0)
                {
                    spool.AddFabricUnits(1);
                    firstRoll.RemoveUnits(1);

                    // Nếu spool đã hết vải thì chỉ remove spool, không update UI ở đây nữa
                    if (spool.RemainingFabric <= 0 && spool.CurrentSlot != null)
                    {
                        //spoolSlots.RemoveSpoolFromSlot(spool.CurrentSlot);
                    }
                }

                // Gọi RemoveFirstRollAnimatedToSlot với callback onArriveSlot để update UI
                fabricFlowManager.RemoveFirstRollAnimatedToSlot(
                    flow.flowId,
                    spool.CurrentSlot,
                    null,
                    null,
                    () =>
                    {
                        var slotComponent = spool.CurrentSlot?.GetComponent<Slot>();
                        if (slotComponent != null)
                        {
                            slotComponent.UpdateUI(spool.CurrentFabric, spool.MaxFabric, () =>
                            {
                                if (spool.CurrentFabric == spool.MaxFabric)
                                {
                                    spoolSlots.RemoveSpoolFromSlot(spool.CurrentSlot);
                                } 
                            });
                        }
                    });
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
                    loseCheckTimer = Time.time;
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
