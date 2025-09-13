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
            Action onRemoved = null,
            Action onArriveSlot = null)
        {
            // Xóa roll đầu và di chuyển animation tới slot
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0 || flow.isRemovingFirstRoll) return;

            StartCoroutine(RemoveFirstRollRoutine(flow, targetSlot, onRemoved, onArriveSlot));
        }

        private IEnumerator RemoveFirstRollRoutine(
            FabricFlow flow,
            Transform targetSlot,
            Action onRemoved,
            Action onArriveSlot)
        {
            // Coroutine xử lý xóa roll đầu, animation và trả về pool
            if (flow.rolls.Count == 0) yield break;

            var firstRoll = flow.rolls[0];
            if (firstRoll == null) yield break;

            firstRoll.IsRemoving = true;
            flow.isRemovingFirstRoll = true;

            flow.rolls.RemoveAt(0);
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

            FinalizeFlowState(flow);

            firstRoll.IsRemoving = false;
            flow.isRemovingFirstRoll = false;

            onRemoved?.Invoke();
            if (flows.Count == 0) LevelStateManager.Instance?.WinLevel();
        }

        private void ShiftRemainingRolls(FabricFlow flow)
        {
            // Di chuyển các roll còn lại xuống vị trí mới
            for (int i = 0; i < flow.rolls.Count; i++)
            {
                if (flow.rolls[i] != null)
                    StartCoroutine(MoveDown(flow.rolls[i].transform));
            }
        }

        private IEnumerator MoveTo(Transform obj, Vector3 target, float speed)
        {
            // Coroutine di chuyển object tới target với tốc độ speed
            if (obj == null) yield break;

            float distance = Vector3.Distance(obj.position, target);
            float duration = distance / speed;

            yield return obj.DOMove(target, duration)
                .SetEase(Ease.Linear)
                .WaitForCompletion();
        }

        private Transform GetExitPoint(Transform slot)
        {
            // Xác định điểm exit (trái hoặc phải) dựa trên index slot
            if (slot == null) return null;
            return slot.GetSiblingIndex() <= 2 ? leftExitPoint : rightExitPoint;
        }

        private void FinalizeFlowState(FabricFlow flow)
        {
            // Cập nhật trạng thái flow sau khi xóa roll đầu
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
            // Thêm roll vào flow, tạo flow mới nếu chưa tồn tại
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
            // Xóa roll cụ thể và shift các roll còn lại
            foreach (var flow in flows)
            {
                int index = flow.rolls.IndexOf(roll);
                if (index < 0) continue;

                flow.rolls.RemoveAt(index);
                PoolManager.Instance.Return(roll.gameObject);

                for (int i = index; i < flow.rolls.Count; i++)
                {
                    if (flow.rolls[i] != null)
                        StartCoroutine(MoveDown(flow.rolls[i].transform));
                }

                if (flow.rolls.Count == 0) flows.Remove(flow);
                break;
            }
        }

        public FabricRoll GetFirstRoll(int flowId)
        {
            // Lấy roll đầu của flow
            return flows.Find(f => f.flowId == flowId)?.rolls.FirstOrDefault();
        }

        public float GetFlowXPosition(int flowId, int totalCols)
        {
            // Tính vị trí X của flow dựa trên totalCols
            float half = (totalCols - 1) * cellSpacing / 2f;
            return flowId * cellSpacing - half;
        }

        private IEnumerator MoveDown(Transform rollTransform)
        {
            // Coroutine di chuyển roll xuống 1 row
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
            // Di chuyển roll đầu sang flow khác với animation
            StartCoroutine(ExtractFirstRollRoutine(flowId, newFlowId, targetPos));
        }

        private IEnumerator ExtractFirstRollRoutine(int flowId, int newFlowId, Vector3 targetLocalPos)
        {
            // Coroutine xử lý di chuyển roll đầu sang flow mới
            var flow = flows.Find(f => f.flowId == flowId);
            if (flow == null || flow.rolls.Count == 0) yield break;

            var firstRoll = flow.rolls[0];
            if (firstRoll == null) yield break;

            flow.rolls.RemoveAt(0);
            ShiftRemainingRolls(flow);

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
    }
}
