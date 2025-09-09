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
            [HideInInspector] public bool isRemovingFirstRoll = false;
        }

        public List<FabricFlow> flows = new List<FabricFlow>();
        public float moveDuration = 0.3f;
        public float cellSpacing = 1f;

        public bool IsAnimating
        {
            get
            {
                foreach (var flow in flows)
                {
                    if (flow.rolls.Any(r => r != null && r.IsMoving))
                        return true;
                }
                return false;
            }
        }

        public void RemoveFirstRoll(int flowId, Action onRemoved = null)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0 || flow.isRemovingFirstRoll) return;

            StartCoroutine(RemoveFirstRollRoutine(flow, onRemoved));
        }

        private IEnumerator RemoveFirstRollRoutine(FabricFlow flow, Action onRemoved)
        {
            if (flow.rolls.Count == 0) yield break;

            var firstRoll = flow.rolls[0];
            if (firstRoll != null) firstRoll.IsRemoving = true;
            flow.isRemovingFirstRoll = true;

            for (int i = 1; i < flow.rolls.Count; i++)
                if (flow.rolls[i] != null)
                    StartCoroutine(MoveDown(flow.rolls[i].transform));

            if (firstRoll != null)
            {
                yield return firstRoll.transform
                    .DOScale(Vector3.zero, moveDuration)
                    .SetEase(Ease.InBack)
                    .WaitForCompletion();
            }

            if (flow.rolls.Count > 0 && flow.rolls[0] == firstRoll)
                flow.rolls.RemoveAt(0);
            else
                flow.rolls.Remove(firstRoll);

            if (firstRoll != null)
            {
                //firstRoll.IsRemoving = false; 
                PoolManager.Instance.Return(firstRoll.gameObject);
            }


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

            if (firstRoll != null) firstRoll.IsRemoving = false;
            flow.isRemovingFirstRoll = false;

            onRemoved?.Invoke();

            if (flows.Count == 0)
                LevelStateManager.Instance?.WinLevel();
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
                if (index >= 0)
                {
                    flow.rolls.RemoveAt(index);
                    //roll.IsRemoving = false; 
                    PoolManager.Instance.Return(roll.gameObject);


                    for (int i = index; i < flow.rolls.Count; i++)
                    {
                        var r = flow.rolls[i];
                        if (r != null)
                            StartCoroutine(MoveDown(r.transform));
                    }

                    if (flow.rolls.Count == 0)
                        flows.Remove(flow);

                    break;
                }
            }
        }

        public FabricRoll GetFirstRoll(int flowId)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0) return null;
            return flow.rolls[0];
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

            Vector3 start = rollTransform.position;
            Vector3 end = start + Vector3.down * cellSpacing;
            float t = 0f;

            while (t < moveDuration)
            {
                t += Time.deltaTime;
                if (rollTransform == null) yield break;
                rollTransform.position = Vector3.Lerp(start, end, t / moveDuration);
                yield return null;
            }

            if (rollTransform == null) yield break;
            rollTransform.position = end;

            if (roll != null)
            {
                roll.IsMoving = false;
                roll.SetRow(roll.Row - 1);
                if (roll.Row == 0)
                    roll.CheckAndReveal();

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

            flow.rolls.RemoveAt(0);

            for (int i = 0; i < flow.rolls.Count; i++)
                if (flow.rolls[i] != null)
                    StartCoroutine(MoveDown(flow.rolls[i].transform));

            var newFlow = flows.Find(f => f.flowId == newFlowId);
            if (newFlow == null)
            {
                newFlow = new FabricFlow { flowId = newFlowId };
                flows.Add(newFlow);
            }

            targetLocalPos.y = 0f;
            yield return firstRoll.transform.DOLocalMove(targetLocalPos, moveDuration)
                .SetEase(Ease.OutQuad)
                .WaitForCompletion();

            newFlow.rolls.Add(firstRoll);
            firstRoll.SetRow(0);

            if (flow.rolls.Count == 0)
                flows.Remove(flow);
        }



    }
}
