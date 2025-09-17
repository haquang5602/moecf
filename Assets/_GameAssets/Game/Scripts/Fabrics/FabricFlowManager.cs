using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Manager;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Fabric
{
    public class FabricFlowManager : MonoBehaviour
    {
        [Serializable]
        public class FabricFlow
        {
            public int flowId;
            public List<FabricRoll> rolls = new List<FabricRoll>();
            [HideInInspector] public float firstRollAppearTime;
            [HideInInspector] public bool isRemovingFirstRoll;
        }

        public List<FabricFlow> flows = new List<FabricFlow>();
        public float firstRollMoveSpeed = 8f;
        public float shiftMoveSpeed = 6f;
        public float cellSpacing = 1f;
        public Transform leftExitPoint;
        public Transform rightExitPoint;

        public bool IsAnimating => flows.Any(f => f.rolls.Any(r => r != null && (r.IsMoving || r.IsRemoving)));

        public void RemoveFirstRollAnimatedToSlot(
            int flowId,
            Transform targetSlot,
            float? delaySeconds = null,
            Action onRemoved = null,
            Action onArriveSlot = null)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0 || flow.isRemovingFirstRoll) return;

            flow.isRemovingFirstRoll = true;
            float delay = delaySeconds ?? (1f / shiftMoveSpeed + 0.1f);

            StartCoroutine(RemoveFirstRollRoutine(flow, targetSlot, onArriveSlot));
            StartCoroutine(DelayedFinalizeFlow(flow, delay, onRemoved));
        }

        private IEnumerator RemoveFirstRollRoutine(
            FabricFlow flow,
            Transform targetSlot,
            Action onArriveSlot)
        {
            if (flow.rolls.Count == 0) yield break;

            var firstRoll = flow.rolls[0];
            if (firstRoll == null) yield break;

            firstRoll.IsRemoving = true;
            ShiftRemainingRolls(flow);

            if (targetSlot != null)
            {
                yield return MoveTo(firstRoll.transform, targetSlot.position + Vector3.up * (cellSpacing * 2f), firstRollMoveSpeed);
                onArriveSlot?.Invoke();
                yield return new WaitForSeconds(0.5f);

                var exitPoint = GetExitPoint(targetSlot);
                if (exitPoint != null)
                    yield return MoveTo(firstRoll.transform, exitPoint.position, firstRollMoveSpeed);
            }

            if (firstRoll != null)
                PoolManager.Instance.Return(firstRoll.gameObject);
        }

        private IEnumerator DelayedFinalizeFlow(FabricFlow flow, float delay, Action onRemoved)
        {
            yield return new WaitForSeconds(delay);

            if (!flows.Contains(flow)) yield break;

            if (flow.rolls.Count > 0)
            {
                flow.rolls.RemoveAt(0);
                FinalizeFlowState(flow);
            }

            flow.isRemovingFirstRoll = false;
            onRemoved?.Invoke();

            if (flows.Count == 0)
            {
                LevelStateManager.Instance?.WinLevel();
            }
        }

        private void ShiftRemainingRolls(FabricFlow flow)
        {
            for (int i = 1; i < flow.rolls.Count; i++)
            {
                if (flow.rolls[i] != null)
                    StartCoroutine(MoveDown(flow.rolls[i].transform));
            }
        }

        private IEnumerator MoveTo(Transform obj, Vector3 target, float speed)
        {
            if (obj == null) yield break;

            float distance = Vector3.Distance(obj.position, target);
            float duration = distance / speed;

            yield return obj.DOMove(target, duration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();
        }

        private Transform GetExitPoint(Transform slot)
        {
            if (slot == null) return null;
            return slot.GetSiblingIndex() <= 2 ? leftExitPoint : rightExitPoint;
        }

        private void FinalizeFlowState(FabricFlow flow)
        {
            if (flow.rolls.Count > 0 && flow.rolls[0] != null)
            {
                flow.firstRollAppearTime = Time.time;
                flow.rolls[0].CheckAndReveal();
            }
            else
            {
                flow.firstRollAppearTime = float.MaxValue;
                flows.Remove(flow);
            }
        }

        public void AddRoll(int flowId, FabricRoll roll)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null)
            {
                flow = new FabricFlow { flowId = flowId };
                flows.Add(flow);
            }

            flow.rolls.Add(roll);
            if (flow.rolls.Count == 1)
                flow.firstRollAppearTime = Time.time;
        }

        public void RemoveRollAndShift(FabricRoll roll)
        {
            foreach (var flow in flows)
            {
                int index = flow.rolls.IndexOf(roll);
                if (index < 0) continue;

                flow.rolls.RemoveAt(index);

                int totalFlows = flows.Count;
                int mid = totalFlows / 2;
                int direction = flow.flowId < mid ? -1 : 1;
                float offset = cellSpacing * 6f;
                Vector3 targetPos = roll.transform.position + Vector3.right * direction * offset;
                //GameManager.Instance.gridFabricRenderer.SetSidePrefabsActive(false);

                StartCoroutine(RemoveWithSideMove(roll, targetPos));

                for (int i = index; i < flow.rolls.Count; i++)
                {
                    if (flow.rolls[i] != null)
                        StartCoroutine(MoveDown(flow.rolls[i].transform));
                }
                
                if (flow.rolls.Count == 0)
                    flows.Remove(flow);

                break;
            }
        }

        private IEnumerator RemoveWithSideMove(FabricRoll roll, Vector3 targetPos)
        {
            if (roll == null) yield break;

            roll.IsRemoving = true;

            float distance = Vector3.Distance(roll.transform.position, targetPos);
            float duration = distance / firstRollMoveSpeed;

            yield return roll.transform.DOMove(targetPos, duration)
                .SetEase(Ease.OutQuad)
                .WaitForCompletion();

            if (roll != null)
                PoolManager.Instance.Return(roll.gameObject);

            GameManager.Instance.gridFabricRenderer.SetSidePrefabsActive(true);
        }

        public FabricRoll GetFirstRoll(int flowId)
        {
            return flows.Find(f => f.flowId == flowId)?.rolls.FirstOrDefault();
        }

        public float GetFlowXPosition(int flowId, int totalCols)
        {
            float half = (totalCols - 1) * cellSpacing / 2f;
            return flowId * cellSpacing - half;
        }

        private IEnumerator MoveDown(Transform rollTransform)
        {
            if (rollTransform == null) yield break;

            var roll = rollTransform.GetComponent<FabricRoll>();
            if (roll != null)
                while (roll.IsMoving) yield return null;

            if (roll != null) roll.IsMoving = true;

            Vector3 end = rollTransform.position + Vector3.down * cellSpacing;
            float distance = Vector3.Distance(rollTransform.position, end);
            float duration = distance / shiftMoveSpeed;

            yield return rollTransform.DOMove(end, duration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();

            if (roll != null)
            {
                roll.IsMoving = false;
                roll.SetRow(roll.Row - 1);
                if (roll.Row == 0) roll.CheckAndReveal();
            }
        }

        public void ExtractFirstRollToNewFlowAnimated(int flowId, int newFlowId, Vector3 targetPos)
        {
            StartCoroutine(ExtractFirstRollRoutine(flowId, newFlowId, targetPos));
        }

        private IEnumerator ExtractFirstRollRoutine(int flowId, int newFlowId, Vector3 targetLocalPos)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0) yield break;

            var firstRoll = flow.rolls[0];
            if (firstRoll == null) yield break;

            ShiftRemainingRolls(flow);
            flow.rolls.RemoveAt(0);

            var newFlow = flows.Find(f => f.flowId == newFlowId);
            if (newFlow == null)
            {
                newFlow = new FabricFlow { flowId = newFlowId };
                flows.Add(newFlow);
            }

            targetLocalPos.y = 0f;

            float distance = Vector3.Distance(firstRoll.transform.localPosition, targetLocalPos);
            float duration = distance / firstRollMoveSpeed;

            yield return firstRoll.transform.DOLocalMove(targetLocalPos, duration)
                .SetEase(Ease.OutQuad)
                .WaitForCompletion();

            newFlow.rolls.Add(firstRoll);
            firstRoll.SetRow(0);

            if (flow.rolls.Count == 0)
                flows.Remove(flow);
        }

        public void ResetFlows()
        {
            StopAllCoroutines();
            foreach (var flow in flows)
            {
                foreach (var roll in flow.rolls)
                {
                    if (roll != null)
                    {
                        roll.IsRemoving = false;
                        roll.IsMoving = false;
                        roll.transform.DOKill();
                        PoolManager.Instance.Return(roll.gameObject);
                    }
                }
            }
            flows.Clear();
        }
    }
}
