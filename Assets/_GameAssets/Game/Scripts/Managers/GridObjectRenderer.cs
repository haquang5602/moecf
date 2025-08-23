using System.Collections.Generic;
using UnityEngine;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using Com.Hapiga.CoffeeMoe.Element;
using Com.Hapiga.CoffeeMoe.Data;
using DG.Tweening;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public enum SpoolState
    {
        Hidden = 1,
        Ice = 2,
        Pair = 3,
        Pipe = 9
    }

    public class GridObjectRenderer : MonoBehaviour
    {
        public ObjectPrefabDatabase prefabDatabase;

        private Dictionary<(int, int), Spool> spools = new();
        private Dictionary<(int, int), Pipe> pipes = new();
        private GridConfig currentConfig;
        private bool isRendering;
        private HashSet<(int, int)> blockedCells = new();
        public static event System.Action<int, int> OnPipeBaseCleared;

        public void RenderObjects(GridConfig config)
        {
            currentConfig = config;
            spools.Clear();
            pipes.Clear();
            isRendering = true;
            ClearChildren();

            Vector3 centerOffset = new Vector3(
                (config.cols - 1) * config.cellSpacing / 2f,
                -(config.rows - 1) * config.cellSpacing / 2f,
                0
            );

            for (int r = 0; r < config.rows; r++)
            {
                for (int c = 0; c < config.cols; c++)
                {
                    int index = r * config.cols + c;
                    if (index >= config.layout.Length) continue;
                    int objId = config.layout[index];
                    if (objId > 0) SpawnObject(config, r, c, objId, centerOffset);
                }
            }

            isRendering = false;

            foreach (var pipe in pipes.Values) pipe.TrySpawnNext();

            HandlePairs();
        }

        private void ClearChildren()
        {
            foreach (Transform child in transform) Destroy(child.gameObject);
        }

        private void SpawnObject(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
        {
            if (IsPipe(objId))
            {
                SpawnPipe(config, r, c, objId, centerOffset);
                return;
            }

            var (prefabId, states) = ParseObjectId(objId);
            if (prefabId == 0) return;

            GameObject prefab = prefabDatabase.GetPrefab(prefabId);
            if (prefab == null) return;

            Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f) - centerOffset;
            GameObject obj = Instantiate(prefab, transform);
            obj.transform.localPosition = pos;
            obj.name = $"Obj_{objId}_{r}_{c}";

            if (!obj.TryGetComponent<Spool>(out var spool)) return;

            spool.SetGridPosition(r, c);
            spool.SetScale(r == 0 ? 0.3f : 0.1f);
            spools[(r, c)] = spool;

            ApplyStates(spool, obj, prefabId, states);
        }

        private bool IsPipe(int objId) => objId.ToString()[0] == '9';

        private void SpawnPipe(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
        {
            string idStr = objId.ToString();
            int dirDigit = int.Parse(idStr[1].ToString());
            List<int> queueIds = new();
            for (int i = 2; i < idStr.Length; i++) queueIds.Add(int.Parse(idStr[i].ToString()));

            GameObject pipePrefab = prefabDatabase.GetPrefab(101);
            if (pipePrefab == null) return;

            Vector3 pos = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f) - centerOffset;
            GameObject obj = Instantiate(pipePrefab, transform);
            obj.transform.localPosition = pos;
            obj.name = $"Pipe_{objId}_{r}_{c}";

            if (obj.TryGetComponent<Pipe>(out var pipe))
            {
                pipe.Init(this);
                pipe.SetGridPosition(r, c);
                pipe.SetDirection((PipeDirection)dirDigit);
                pipe.SetQueue(queueIds);
                pipes[(r, c)] = pipe;

                var (baseRow, baseCol) = pipe.GetBaseCell();
                blockedCells.Add((baseRow, baseCol));

                pipe.OnLastSpoolPlaced += () =>
                {
                    blockedCells.Remove((baseRow, baseCol));
                    ScaleNeighbors(baseRow, baseCol, ignoreBlocked: true);
                    RevealNeighbors(baseRow, baseCol, ignoreBlocked: true);
                    OnPipeBaseCleared?.Invoke(baseRow, baseCol);
                };
            }
        }

        private (int, List<int>) ParseObjectId(int objId)
        {
            List<int> digits = new();
            int temp = objId;
            while (temp > 0)
            {
                digits.Insert(0, temp % 10);
                temp /= 10;
            }
            if (digits.Count == 0) return (0, new List<int>());
            int prefabId = digits[^1];
            digits.RemoveAt(digits.Count - 1);
            return (prefabId, digits);
        }

        private void ApplyStates(Spool spool, GameObject obj, int prefabId, List<int> states)
        {
            foreach (int s in states)
            {
                switch ((SpoolState)s)
                {
                    case SpoolState.Hidden:
                        spool.InitAsHidden(prefabId);
                        break;
                    case SpoolState.Ice:
                        GameObject icePrefab = prefabDatabase.GetPrefab(100);
                        if (icePrefab != null)
                        {
                            GameObject ice = Instantiate(icePrefab, obj.transform);
                            ice.transform.localPosition = Vector3.zero;
                        }
                        break;
                    case SpoolState.Pair:
                        spool.gameObject.AddComponent<PairMarker>();
                        break;
                }
            }
            if (!states.Contains((int)SpoolState.Hidden)) spool.InitAsNormal(prefabId);
        }

        private void HandlePairs()
        {
            HashSet<(int, int)> paired = new();

            foreach (var kv in spools)
            {
                var (r, c) = kv.Key;
                var spool = kv.Value;

                if (!spool.TryGetComponent<PairMarker>(out _)) continue;
                if (paired.Contains((r, c))) continue;

                var directions = new (int dr, int dc)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
                foreach (var (dr, dc) in directions)
                {
                    var nr = r + dr;
                    var nc = c + dc;

                    if (!spools.TryGetValue((nr, nc), out var neighbor)) continue;
                    if (!neighbor.TryGetComponent<PairMarker>(out _)) continue;
                    if (paired.Contains((nr, nc))) continue;

                    GameObject pairPrefab = prefabDatabase.GetPrefab(102);
                    if (pairPrefab != null)
                    {
                        Vector3 posA = spool.transform.localPosition;
                        Vector3 posB = neighbor.transform.localPosition;
                        Vector3 mid = (posA + posB) / 2f;
                        mid.z = 0f; 

                        GameObject pairObj = Instantiate(pairPrefab, transform);
                        pairObj.transform.localPosition = mid;
                        pairObj.name = $"Pair_{r}_{c}_{nr}_{nc}";

                        var linker = pairObj.AddComponent<PairMarker>();
                        linker.Init(spool, neighbor, pairObj);

                    }

                    paired.Add((r, c));
                    paired.Add((nr, nc));
                    break;
                }
            }

            foreach (var kv in spools)
            {
                var (r, c) = kv.Key;
                if (kv.Value.TryGetComponent<PairMarker>(out _) && !paired.Contains((r, c)))
                {
                    Debug.LogError($"[GridObjectRenderer] Spool Pair tại ({r},{c}) bị lẻ, không có cặp hợp lệ!");
                }
            }
        }

        public void NotifyCellEmpty(int r, int c)
        {
            spools.Remove((r, c));

            var neighbors = new (int, int)[] { (r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1) };
            foreach (var n in neighbors)
            {
                if (pipes.TryGetValue(n, out var pipe) && pipe.IsBaseCell(r, c))
                    pipe.TrySpawnNext();
            }
        }

        public void ScaleNeighbors(int row, int col, bool ignoreBlocked = false)
        {
            if (!ignoreBlocked && blockedCells.Contains((row, col))) return;

            foreach (var neighbor in GetNeighbors(row, col))
                if (!neighbor.CanMove) neighbor.SetScale(0.3f);
        }

        public void RevealNeighbors(int row, int col, bool ignoreBlocked = false)
        {
            if (!ignoreBlocked && blockedCells.Contains((row, col))) return;

            foreach (var neighbor in GetNeighbors(row, col))
                neighbor.Reveal();
        }

        public void MarkCellBlocked(int r, int c) => blockedCells.Add((r, c));
        public bool IsCellBlocked(int r, int c) => blockedCells.Contains((r, c));

        public Spool GetSpoolAt(int row, int col)
        {
            spools.TryGetValue((row, col), out var spool);
            return spool;
        }

        private List<Spool> GetNeighbors(int row, int col)
        {
            List<Spool> neighbors = new();
            TryAddNeighbor(row - 1, col, neighbors);
            TryAddNeighbor(row + 1, col, neighbors);
            TryAddNeighbor(row, col - 1, neighbors);
            TryAddNeighbor(row, col + 1, neighbors);
            return neighbors;
        }

        private void TryAddNeighbor(int r, int c, List<Spool> list)
        {
            if (spools.TryGetValue((r, c), out var spool)) list.Add(spool);
        }

        public void SpawnSpoolAt(int r, int c, int prefabId, Vector3? startPos = null, System.Action onBaseEmpty = null)
        {
            if (currentConfig == null) return;

            GameObject prefab = prefabDatabase.GetPrefab(prefabId);
            if (prefab == null) return;

            Vector3 centerOffset = new Vector3(
                (currentConfig.cols - 1) * currentConfig.cellSpacing / 2f,
                -(currentConfig.rows - 1) * currentConfig.cellSpacing / 2f,
                0
            );

            Vector3 targetPos = new Vector3(c * currentConfig.cellSpacing, -r * currentConfig.cellSpacing, -0.5f) - centerOffset;
            GameObject obj = Instantiate(prefab, transform);

            obj.transform.localPosition = startPos ?? targetPos;
            obj.name = $"SpawnedSpool_{prefabId}_{r}_{c}";

            if (!obj.TryGetComponent<Spool>(out var spool)) return;

            spool.SetGridPosition(r, c);
            spool.SetScale(0.3f);
            spools[(r, c)] = spool;

            var tracker = obj.AddComponent<GridSpoolTracker>();
            tracker.Init(this, r, c);

            if (startPos != null)
            {
                obj.transform.DOLocalMove(targetPos, 0.5f).SetEase(Ease.OutBack);
            }

            SpoolMoveToSlot.OnSpoolMoved += s =>
            {
                if (s == spool)
                {
                    spools.Remove((r, c));
                    onBaseEmpty?.Invoke();
                }
            };
        }
    }
}
