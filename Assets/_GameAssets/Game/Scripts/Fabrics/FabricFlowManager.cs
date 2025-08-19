using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FabricFlowManager : MonoBehaviour
{
    public float sizeFabric_y = 1f;
    public float moveDuration = 0.5f;
    public List<FabricFlow> flows = new();

    private void Awake()
    {
        foreach (var flow in flows)
        {
            RefreshRolls(flow.flowId);
        }
    }

    public FabricFlow GetOrCreateFlow(int flowId)
    {
        var flow = flows.Find(f => f.flowId == flowId);
        if (flow == null)
        {
            flow = new FabricFlow
            {
                flowId = flowId,
                //moveSpeed = 5f
            };
            flows.Add(flow);
        }
        return flow;
    }

    public void RefreshRolls(int flowId)
    {
        var flow = GetOrCreateFlow(flowId);
        flow.rolls.Clear();

        if (flow.lineParent == null) return;

        foreach (Transform child in flow.lineParent)
        {
            var roll = child.GetComponent<FabricRoll>();
            if (roll != null)
                flow.rolls.Add(roll);
        }
    }

    public void AddRoll(int flowId, FabricRoll roll)
    {
        var flow = GetOrCreateFlow(flowId);
        flow.rolls.Add(roll);
        if (flow.rolls.Count == 1)
        {
            flow.firstRollAppearTime = Time.time;
        }
    }

    public List<int> GetRollIDsInFlow(int flowId)
    {
        var flow = flows.Find(f => f.flowId == flowId);
        if (flow == null) return new List<int>();

        List<int> ids = new();
        foreach (var roll in flow.rolls)
        {
            if (roll != null)
                ids.Add(roll.FabricID);
        }
        return ids;
    }

    public void RemoveFirstRoll(int flowId, System.Action onRemoved = null)
    {
        var flow = flows.Find(f => f.flowId == flowId);
        if (flow == null || flow.rolls.Count == 0 || flow.isRemoving)
            return;

        flow.isRemoving = true;

        StartCoroutine(RemoveFirstRollRoutine(flow, () =>
        {
            flow.isRemoving = false;
            onRemoved?.Invoke();
        }));
    }

    private IEnumerator RemoveFirstRollRoutine(FabricFlow flow, System.Action onRemoved)
    {
        var firstRoll = flow.rolls[0];

        for (int i = 1; i < flow.rolls.Count; i++)
        {
            if (flow.rolls[i] != null)
                StartCoroutine(MoveDown(flow.rolls[i].transform));
        }

        yield return new WaitForSeconds(moveDuration);

        if (flow.rolls.Count > 0 && flow.rolls[0] == firstRoll)
        {
            if (firstRoll != null)
                Destroy(firstRoll.gameObject);

            flow.rolls.RemoveAt(0);
            if (flow.rolls.Count > 0 && flow.rolls[0] != null)
            {
                flow.firstRollAppearTime = Time.time;
            }

            onRemoved?.Invoke();
        }
    }

    private IEnumerator MoveDown(Transform target)
    {
        Vector3 start = target.position;
        Vector3 end = start + Vector3.down * sizeFabric_y;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            target.position = Vector3.Lerp(start, end, t);
            yield return null;
        }
    }
}
