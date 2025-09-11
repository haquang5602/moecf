using Com.Hapiga.CoffeeMoe.Common;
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

        private float loseCheckTimer = -1f;

        private void Update()
        {
            // Xử lý các spool trên slot và kiểm tra điều kiện thua
            ProcessSpools();
            HandleLoseCheck();
        }

        private void ProcessSpools()
        {
            // Xử lý từng spool trên slot, ghép với roll tương ứng và tiến hành chuyển unit
            if (fabricFlowManager == null || spoolSlots == null) return;

            var grouped = spoolSlots.GetSpoolsOnSlots()
                .GroupBy(s => s.SpoolID)
                .ToDictionary(g => g.Key, g => g.OrderBy(s => s.ArrivalTime).ToList());

            foreach (var kv in grouped)
            {
                var firstSpool = kv.Value.FirstOrDefault();
                if (firstSpool == null) continue;

                if (firstSpool.IsProcessing) continue;

                var chosenFlow = FindMatchingFlow(firstSpool);
                if (chosenFlow == null) continue;

                ProcessSpoolWithFlow(firstSpool, chosenFlow);
            }
        }

        private FabricFlowManager.FabricFlow FindMatchingFlow(Spool spool)
        {
            // Tìm flow đầu tiên có roll khớp với spool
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
            // Thực hiện chuyển unit giữa spool và roll, xử lý slot khi spool đầy
            if (flow.rolls.Count == 0) return;

            spool.IsProcessing = true;
            FabricRoll firstRoll = flow.rolls[0];
            if (firstRoll == null || firstRoll.IsRemoving)
            {
                spool.IsProcessing = false;
                return;
            }

            var currentSlot = spool.CurrentSlot;
            fabricFlowManager.RemoveFirstRollAnimatedToSlot(flow.flowId, currentSlot,
                onRemoved: () =>
                {
                    spool.IsProcessing = false;
                },
                onArriveSlot: () =>
                {
                    spool.AddFabricUnits(1);
                    firstRoll.RemoveUnits(1);

                    if (spool.RemainingFabric <= 0 && currentSlot != null)
                    {
                        var slotComponent = currentSlot.GetComponent<Slot>();
                        if (slotComponent != null)
                        {
                            slotComponent.UpdateUI(spool.CurrentFabric, spool.MaxFabric, () =>
                            {
                                spoolSlots.RemoveSpoolFromSlot(currentSlot);
                            });
                        }
                        else
                        {
                            spoolSlots.RemoveSpoolFromSlot(currentSlot);
                        }
                    }
                });
        }

        private void HandleLoseCheck()
        {
            // Kiểm tra điều kiện thua level và gọi LevelStateManager.LoseLevel nếu cần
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
            // Kiểm tra có spool nào trên slot khớp với roll còn lại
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
