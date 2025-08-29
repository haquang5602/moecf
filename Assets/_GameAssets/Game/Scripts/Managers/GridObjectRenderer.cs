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
        LockKey = 4,
        Pipe = 9
    }

    public class GridObjectRenderer : MonoBehaviour
    {
        public ObjectPrefabDatabase prefabDatabase;
        public LockKeyDatabase lockKeyDB;
        public GridOccupancyManager occupancyManager;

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

            if (occupancyManager == null)
            {
                occupancyManager = FindObjectOfType<GridOccupancyManager>();
                if (occupancyManager == null)
                {
                    occupancyManager = gameObject.AddComponent<GridOccupancyManager>();
                }
            }
            occupancyManager.Init(config);

            Vector3 centerOffset = GetCenterOffset(config);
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

            // cập nhật trạng thái spool theo BFS sau khi render xong
            foreach (var spool in spools.Values)
            {
                UpdateSpoolState(spool);
            }
        }

        private Vector3 GetCenterOffset(GridConfig config) =>
            new Vector3((config.cols - 1) * config.cellSpacing / 2f, -(config.rows - 1) * config.cellSpacing / 2f, 0);

        private void ClearChildren()
        {
            foreach (Transform child in transform) Destroy(child.gameObject);
        }

        private void SpawnObject(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
        {
            if (IsPipe(objId)) { SpawnPipe(config, r, c, objId, centerOffset); return; }

            var (prefabId, states) = ParseObjectId(objId);
            if (prefabId == 0) return;

            GameObject prefab = prefabDatabase.GetPrefab(prefabId);
            if (prefab == null) return;

            GameObject obj = Instantiate(prefab, transform);
            obj.transform.localPosition = GetObjectPosition(r, c, config, centerOffset);
            obj.name = $"Obj_{objId}_{r}_{c}";

            if (!obj.TryGetComponent<Spool>(out var spool)) return;

            spool.SetGridPosition(r, c);
            spools[(r, c)] = spool;
            ApplyStates(spool, obj, prefabId, states);

            occupancyManager.SetOccupied(r, c, true);
        }

        private Vector3 GetObjectPosition(int r, int c, GridConfig config, Vector3 centerOffset) =>
            new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f) - centerOffset;

        private bool IsPipe(int objId) => objId.ToString()[0] == '9';

        private void SpawnPipe(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
        {
            string idStr = objId.ToString();
            int dirDigit = int.Parse(idStr[1].ToString());
            List<int> queueIds = new();
            for (int i = 2; i < idStr.Length; i++) queueIds.Add(int.Parse(idStr[i].ToString()));

            GameObject pipePrefab = prefabDatabase.GetPrefab(101);
            if (pipePrefab == null) return;

            GameObject obj = Instantiate(pipePrefab, transform);
            obj.transform.localPosition = new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f) - centerOffset;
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
                pipe.OnLastSpoolPlaced += () => OnPipeEnd(baseRow, baseCol);
            }
        }

        private void OnPipeEnd(int baseRow, int baseCol)
        {
            blockedCells.Remove((baseRow, baseCol));
            RevealNeighbors(baseRow, baseCol, true);
            OnPipeBaseCleared?.Invoke(baseRow, baseCol);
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
            bool hasHidden = false;
            for (int i = 0; i < states.Count; i++)
            {
                int s = states[i];
                if (s == (int)SpoolState.LockKey)
                {
                    i += ApplyLockKeyState(spool, obj, states, i);
                    continue;
                }

                switch ((SpoolState)s)
                {
                    case SpoolState.Hidden:
                        spool.InitAsHidden();
                        hasHidden = true;
                        break;

                    case SpoolState.Ice:
                        ApplyIceState(obj);
                        break;

                    case SpoolState.Pair:
                        if (i + 1 >= states.Count)
                        {
                            Debug.LogError($"Pair code tại ({spool.Row},{spool.Col}) thiếu hướng!");
                            break;
                        }
                        int dir = states[i + 1];
                        var pm = spool.gameObject.AddComponent<PairMarker>();
                        pm.InitDirection(dir);
                        i++;
                        break;
                }
            }
            if (!hasHidden) spool.InitAsNormal(startUpState: false); // trạng thái sẽ được BFS set lại
        }

        private int ApplyLockKeyState(Spool spool, GameObject obj, List<int> states, int index)
        {
            if (index + 2 >= states.Count) { Debug.LogError("LockKey code không đủ 3 số"); return 2; }
            int pairId = states[index + 1];
            int type = states[index + 2];

            GameObject lkPrefab = lockKeyDB.GetPrefab(pairId, type);
            if (lkPrefab != null)
            {
                if (type == 1)
                {
                    var lkObj = Instantiate(lkPrefab, transform);
                    lkObj.transform.localPosition = obj.transform.localPosition;
                    lkObj.name = $"Lock_{pairId}_{spool.Row}_{spool.Col}";
                    spool.gameObject.SetActive(false);
                }
                else
                {
                    var lkObj = Instantiate(lkPrefab, spool.transform);
                    lkObj.transform.localPosition = new Vector3(0, 0, -0.3f);
                    lkObj.name = $"Key_{pairId}_{spool.Row}_{spool.Col}";
                    lkObj.tag = "Key";
                    var km = lkObj.AddComponent<KeyMover>();
                    km.PairId = pairId;
                }
            }
            return 2;
        }

        private void ApplyIceState(GameObject obj)
        {
            GameObject icePrefab = prefabDatabase.GetPrefab(100);
            if (icePrefab != null)
            {
                var ice = Instantiate(icePrefab, obj.transform);
                ice.transform.localPosition = Vector3.zero;
            }
        }

        private void HandlePairs()
        {
            HashSet<(int, int)> paired = new();
            foreach (var kv in spools)
            {
                var (r, c) = kv.Key;
                var spool = kv.Value;
                if (!spool.TryGetComponent<PairMarker>(out var pm)) continue;
                if (paired.Contains((r, c))) continue;

                foreach (var (dr, dc) in new (int dr, int dc)[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
                {
                    if (!spools.TryGetValue((r + dr, c + dc), out var neighbor)) continue;
                    if (!neighbor.TryGetComponent<PairMarker>(out var pm2)) continue;
                    if (paired.Contains((r + dr, c + dc))) continue;

                    if (IsOpposite(pm.Direction, pm2.Direction))
                    {
                        SpawnPairObject(spool, neighbor, r, c, r + dr, c + dc, pm.Direction);
                        paired.Add((r, c));
                        paired.Add((r + dr, c + dc));
                        break;
                    }
                }
            }

            foreach (var kv in spools)
            {
                var (r, c) = kv.Key;
                if (kv.Value.TryGetComponent<PairMarker>(out _) && !paired.Contains((r, c)))
                    Debug.LogError($"[GridObjectRenderer] Pair spool tại ({r},{c}) không tìm được cặp hợp lệ!");
            }
        }

        private bool IsOpposite(int d1, int d2)
        {
            return (d1 == 1 && d2 == 2) || (d1 == 2 && d2 == 1) ||
                   (d1 == 3 && d2 == 4) || (d1 == 4 && d2 == 3);
        }

        private void SpawnPairObject(Spool a, Spool b, int r1, int c1, int r2, int c2, int dir)
        {
            GameObject pairPrefab = prefabDatabase.GetPrefab(102);
            if (pairPrefab == null) return;

            Vector3 mid = (a.transform.localPosition + b.transform.localPosition) / 2f;
            mid.z = 0f;
            var pairObj = Instantiate(pairPrefab, transform);
            pairObj.transform.localPosition = mid;
            pairObj.name = $"Pair_{r1}_{c1}_{r2}_{c2}";
            if (dir == 1 || dir == 2)
                pairObj.transform.localRotation = Quaternion.Euler(0, 0, 90);

            var linker = pairObj.AddComponent<PairMarker>();
            linker.Init(a, b, pairObj);
        }

        public void NotifyCellEmpty(int r, int c)
        {
            spools.Remove((r, c));
            occupancyManager.SetOccupied(r, c, false);
            foreach (var n in new (int, int)[] { (r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1) })
            {
                if (pipes.TryGetValue(n, out var pipe) && pipe.IsBaseCell(r, c))
                    pipe.TrySpawnNext();
            }
            foreach (var neighbor in GetNeighbors(r, c))
            {
                UpdateSpoolState(neighbor);
            }
        }


        public void RevealNeighbors(int row, int col, bool ignoreBlocked = false)
        {
            if (!ignoreBlocked && blockedCells.Contains((row, col))) return;
            foreach (var n in GetNeighbors(row, col)) n.Reveal();
        }

        public void MarkCellBlocked(int r, int c) => blockedCells.Add((r, c));
        public bool IsCellBlocked(int r, int c) => blockedCells.Contains((r, c));

        public Spool GetSpoolAt(int row, int col) => spools.TryGetValue((row, col), out var s) ? s : null;

        private List<Spool> GetNeighbors(int r, int c)
        {
            List<Spool> neighbors = new();
            TryAddNeighbor(r - 1, c, neighbors);
            TryAddNeighbor(r + 1, c, neighbors);
            TryAddNeighbor(r, c - 1, neighbors);
            TryAddNeighbor(r, c + 1, neighbors);
            return neighbors;
        }

        private void TryAddNeighbor(int r, int c, List<Spool> list)
        {
            if (spools.TryGetValue((r, c), out var s)) list.Add(s);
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
            spools[(r, c)] = spool;
            occupancyManager.SetOccupied(r, c, true);

            var tracker = obj.AddComponent<GridSpoolTracker>();
            tracker.Init(this, r, c);

            if (startPos != null)
                obj.transform.DOLocalMove(targetPos, 0.5f).SetEase(DG.Tweening.Ease.OutBack);

            // cập nhật trạng thái dựa vào BFS
            UpdateSpoolState(spool);

            SpoolMoveToSlot.OnSpoolMoved += s =>
            {
                if (s == spool)
                {
                    spools.Remove((r, c));
                    occupancyManager.SetOccupied(r, c, false);
                    onBaseEmpty?.Invoke();
                }
            };
        }

        private void UpdateSpoolState(Spool spool)
        {
            if (spool.Row == 0)
            {
                spool.SetUpState();
                return;
            }

            var pathFinder = new GridPathFinder(
                currentConfig.rows,
                currentConfig.cols,
                currentConfig.layout,
                occupancyManager.GetOccupiedGrid()
            );

            bool canReachTop = pathFinder.HasPathToTop(spool.Row, spool.Col);
            if (canReachTop) spool.SetUpState();
            else spool.SetDownState();
        }
    }
}
