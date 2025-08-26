using System;
using System.Collections;
using System.Collections.Generic;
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

        public void RemoveFirstRoll(int flowId, Action onRemoved = null)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0) return;
            if (flow.isRemovingFirstRoll) return;
            StartCoroutine(RemoveFirstRollRoutine(flow, onRemoved));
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

        public FabricRoll GetFirstRoll(int flowId)
        {
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0) return null;
            return flow.rolls[0];
        }

        private IEnumerator RemoveFirstRollRoutine(FabricFlow flow, Action onRemoved)
        {
            if (flow.rolls.Count == 0) yield break;

            var firstRoll = flow.rolls[0];
            if (firstRoll != null)
                firstRoll.IsRemoving = true;

            flow.isRemovingFirstRoll = true;

            for (int i = 1; i < flow.rolls.Count; i++)
            {
                var roll = flow.rolls[i];
                if (roll != null && !roll.IsRemoving)
                    StartCoroutine(MoveDown(roll.transform));
            }

            yield return null;
            yield return new WaitForSeconds(moveDuration);

            if (flow.rolls.Count > 0 && flow.rolls[0] == firstRoll)
            {
                if (firstRoll != null)
                    Destroy(firstRoll.gameObject);
                flow.rolls.RemoveAt(0);
            }
            else
            {
                flow.rolls.Remove(firstRoll);
                if (firstRoll != null)
                    Destroy(firstRoll.gameObject);
            }

            if (flow.rolls.Count > 0 && flow.rolls[0] != null)
            {
                flow.firstRollAppearTime = Time.time;
                flow.rolls[0].CheckAndReveal();
            }
            else
                flow.firstRollAppearTime = float.MaxValue;

            if (firstRoll != null)
                firstRoll.IsRemoving = false;

            flow.isRemovingFirstRoll = false;
            onRemoved?.Invoke();
        }

        private IEnumerator MoveDown(Transform rollTransform)
        {
            FabricRoll roll = rollTransform.GetComponent<FabricRoll>();
            if (roll != null && roll.IsMoving)
                yield break;

            if (roll != null)
                roll.IsMoving = true;

            Vector3 start = rollTransform.position;
            Vector3 end = start + Vector3.down * cellSpacing;

            float t = 0f;
            while (t < moveDuration)
            {
                t += Time.deltaTime;
                rollTransform.position = Vector3.Lerp(start, end, t / moveDuration);
                yield return null;
            }
            rollTransform.position = end;

            if (roll != null)
            {
                roll.IsMoving = false;
                roll.SetRow(roll.GetRow() - 1);
            }
        }
    }
}
