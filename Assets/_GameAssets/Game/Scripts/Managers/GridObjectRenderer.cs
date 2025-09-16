using Com.Hapiga.CoffeeMoe.Common;
using Com.Hapiga.CoffeeMoe.Data;
using Com.Hapiga.CoffeeMoe.Element;
using Com.Hapiga.CoffeeMoe.Manager;
using Com.Hapiga.CoffeeMoe.SpoolSlot;
using Com.Hapiga.Scheherazade.Common.Singleton;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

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

    public class GridObjectRenderer : SingletonBehavior<GridObjectRenderer>
    {
        public ObjectPrefabDatabase prefabDatabase;
        public LockKeyDatabase lockKeyDB;
        public GridOccupancyManager occupancyManager;

        private Dictionary<(int, int), Spool> spools = new();
        private Dictionary<(int, int), Pipe> pipes = new();
        public GridConfig currentConfig;
        private bool isRendering;
        private HashSet<(int, int)> blockedCells = new();
        private HashSet<(int, int)> reservedBaseCells = new();
        public event System.Action<int, int> OnPipeBaseCleared;

        #region Public Accessors
        // Lấy tất cả các Spool đang tồn tại trong grid
        public IEnumerable<Spool> GetAllSpools()
        {
            foreach (Transform child in transform)
            {
                var spool = child.GetComponent<Spool>();
                if (spool != null)
                    yield return spool;
            }
        }

        // Lấy Spool tại vị trí (row, col)
        public Spool GetSpoolAt(int row, int col) => spools.TryGetValue((row, col), out var s) ? s : null;

        // Đánh dấu một ô bị block (không spawn được)
        public void MarkCellBlocked(int r, int c) => blockedCells.Add((r, c));

        // Kiểm tra một ô có đang bị block không
        public bool IsCellBlocked(int r, int c) => blockedCells.Contains((r, c));

        // Đánh dấu ô base bị reserve (không giải phóng occupancy)
        public void MarkBaseReserved(int r, int c) => reservedBaseCells.Add((r, c));

        // Bỏ đánh dấu reserve ở ô base
        public void UnmarkBaseReserved(int r, int c) => reservedBaseCells.Remove((r, c));

        // Kiểm tra ô base có đang bị reserve không
        public bool IsBaseReserved(int r, int c) => reservedBaseCells.Contains((r, c));
        #endregion

        #region Rendering
        // Render lại toàn bộ grid theo GridConfig
        public void RenderObjects(GridConfig config)
        {
            ClearChildren();
            spools.Clear();
            pipes.Clear();
            blockedCells.Clear();
            reservedBaseCells.Clear();
            isRendering = true;

            if (config == null || config.layout == null)
            {
                isRendering = false;
                return;
            }
            if (config.layout.Length != config.rows * config.cols)
            {
                isRendering = false;
                return;
            }

            currentConfig = config;
            if (occupancyManager == null)
            {
                occupancyManager = GameManager.Instance.gridOccupancyManager;
                if (occupancyManager == null)
                    occupancyManager = gameObject.AddComponent<GridOccupancyManager>();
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
                    if (objId > 0)
                        SpawnObject(config, r, c, objId, centerOffset);
                }
            }

            isRendering = false;
            HandlePairs();
            UpdateAllSpoolsState();
        }

        // Xóa toàn bộ object con đang tồn tại trong grid
        private void ClearChildren()
        {
            List<GameObject> children = new List<GameObject>();
            foreach (Transform child in transform)
                children.Add(child.gameObject);

            foreach (var obj in children)
            {
                if (obj.TryGetComponent<Spool>(out var spool))
                {
                    spool.ResetToPrefabState();
                    foreach (var pm in obj.GetComponents<PairMarker>()) Destroy(pm);
                    foreach (var km in obj.GetComponents<KeyMover>()) Destroy(km);

                    List<GameObject> removeChildren = new List<GameObject>();
                    foreach (Transform ch in obj.transform)
                    {
                        if (ch.gameObject.name.StartsWith("Lock_") ||
                            ch.gameObject.name.StartsWith("Key_") ||
                            ch.gameObject.name.StartsWith("Ice") ||
                            ch.CompareTag("Key"))
                        {
                            removeChildren.Add(ch.gameObject);
                        }
                    }
                    foreach (var rc in removeChildren) Destroy(rc);

                    PoolManager.Instance.Return(obj);
                }
                else if (obj.TryGetComponent<Pipe>(out var pipe))
                {
                    Destroy(obj);
                }
                else if (obj.name.StartsWith("Pair_"))
                {
                    Destroy(obj);
                }
                else
                {
                    Destroy(obj);
                }
            }

            spools.Clear();
            pipes.Clear();
            blockedCells.Clear();
            reservedBaseCells.Clear();
        }
        #endregion

        #region Spawning
        // Spawn object trong grid tại (r, c) theo objId
        private void SpawnObject(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
        {
            if (IsPipe(objId)) { SpawnPipe(config, r, c, objId, centerOffset); return; }

            var (prefabId, states) = ParseObjectId(objId);
            if (prefabId == 0) return;

            GameObject prefab = prefabDatabase.GetPrefab(prefabId);
            if (prefab == null) return;

            GameObject obj = PoolManager.Instance.Get(prefab, transform);
            if (obj.TryGetComponent<Spool>(out var spool))
            {
                spool.ResetState();
                obj.transform.localPosition = GetObjectPosition(r, c, config, centerOffset);
                obj.name = $"Obj_{objId}_{r}_{c}";
                spool.SetGridPosition(r, c);
                spools[(r, c)] = spool;
                ApplyStates(spool, obj, prefabId, states);
                occupancyManager.SetOccupied(r, c, true);
            }
        }

        // Spawn Spool tại (r, c) với prefabId chỉ định, có thể từ startPos
        public void SpawnSpoolAt(int r, int c, int prefabId, Vector3? startPos = null)
        {
            if (currentConfig == null) return;

            GameObject prefab = prefabDatabase.GetPrefab(prefabId);
            if (prefab == null) return;

            Vector3 centerOffset = GetCenterOffset(currentConfig);
            Vector3 targetPos = GetObjectPosition(r, c, currentConfig, centerOffset);
            GameObject obj = PoolManager.Instance.Get(prefab, transform);

            if (obj.TryGetComponent<Spool>(out var spool))
            {
                spool.ResetState();
                obj.transform.localPosition = startPos ?? targetPos;
                obj.name = $"SpawnedSpool_{prefabId}_{r}_{c}";
                spool.SetGridPosition(r, c);
                spools[(r, c)] = spool;
                occupancyManager.SetOccupied(r, c, true);

                if (startPos != null)
                    obj.transform.DOLocalMove(targetPos, 0.5f).SetEase(Ease.OutBack);

                UpdateAllSpoolsState();
            }
        }

        // Spawn Pipe tại (r, c) theo objId và thiết lập queue
        private void SpawnPipe(GridConfig config, int r, int c, int objId, Vector3 centerOffset)
        {
            string idStr = objId.ToString();
            int dirDigit = int.Parse(idStr[1].ToString());
            List<int> queueIds = new();
            for (int i = 2; i < idStr.Length; i++) queueIds.Add(int.Parse(idStr[i].ToString()));

            GameObject pipePrefab = prefabDatabase.GetPrefab(101);
            if (pipePrefab == null) return;

            GameObject obj = Instantiate(pipePrefab, transform);
            obj.transform.localPosition = GetObjectPosition(r, c, config, centerOffset);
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
                occupancyManager.SetOccupied(r, c, true);
            }
        }
        #endregion

        #region States
        // Tách objId thành prefabId và danh sách state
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

        // Áp dụng danh sách state cho spool (Hidden, Ice, Pair, LockKey...)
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
                        if (i + 1 >= states.Count) break;
                        int dir = states[i + 1];
                        var pm = spool.gameObject.AddComponent<PairMarker>();
                        pm.InitDirection(dir);
                        i++;
                        break;
                }
            }
            if (!hasHidden) spool.InitAsNormal(startUpState: false);
        }

        // Áp dụng trạng thái Lock/Key cho spool
        private int ApplyLockKeyState(Spool spool, GameObject obj, List<int> states, int index)
        {
            if (index + 2 >= states.Count) return 2;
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
                    occupancyManager.SetOccupied(spool.Row, spool.Col, true);
                }
                else
                {
                    var lkObj = Instantiate(lkPrefab, spool.transform);

                    float pz = -0.01f;
                    if (spool.CanMove) 
                        pz = -0.03f;
                    else if (spool.IsDown || spool.IsHidden)
                        pz = -0.01f;

                    lkObj.transform.localPosition = new Vector3(0f, 0.05f, pz);

                    lkObj.name = $"Key_{pairId}_{spool.Row}_{spool.Col}";
                    lkObj.tag = "Key";

                    var km = lkObj.AddComponent<KeyMover>();
                    km.PairId = pairId;
                    km.Init(spool);
                }

            }
            return 2;
        }

        // Áp dụng trạng thái Ice cho spool
        private void ApplyIceState(GameObject obj)
        {
            GameObject icePrefab = prefabDatabase.GetPrefab(100);
            if (icePrefab != null)
            {
                var ice = Instantiate(icePrefab, obj.transform);
                ice.transform.localPosition = new Vector3(0f, 0.1f, 0f);

                if (obj.TryGetComponent<Spool>(out var spool))
                    spool.SetIceState(true);
            }
        }
        #endregion

        #region Pairs
        // Xử lý các PairMarker và spawn đối tượng Pair giữa 2 spool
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
        }

        // Kiểm tra 2 hướng có đối nghịch nhau không
        private bool IsOpposite(int d1, int d2) =>
            (d1 == 1 && d2 == 2) || (d1 == 2 && d2 == 1) || (d1 == 3 && d2 == 4) || (d1 == 4 && d2 == 3);

        // Spawn đối tượng Pair kết nối 2 spool
        private void SpawnPairObject(Spool a, Spool b, int r1, int c1, int r2, int c2, int dir)
        {
            GameObject pairPrefab = prefabDatabase.GetPrefab(102);
            if (pairPrefab == null) return;

            Vector3 mid = (a.transform.localPosition + b.transform.localPosition) / 2f;
            mid.z = -0.01f;
            var pairObj = Instantiate(pairPrefab, transform);
            pairObj.transform.localPosition = mid;
            pairObj.name = $"Pair_{r1}_{c1}_{r2}_{c2}";
            if (dir == 1 || dir == 2)
                pairObj.transform.localRotation = Quaternion.Euler(0, 0, 90);

            var linker = pairObj.AddComponent<PairMarker>();
            linker.Init(a, b, pairObj);
        }
        #endregion

        #region Update State
        // Cập nhật trạng thái tất cả spool trong grid
        private void UpdateAllSpoolsState()
        {
            foreach (var spool in spools.Values)
                UpdateSpoolState(spool);
        }

        // Cập nhật trạng thái 1 spool dựa trên pathfinder
        private void UpdateSpoolState(Spool spool)
        {
            var pathFinder = new GridPathFinder(
                currentConfig.rows,
                currentConfig.cols,
                currentConfig.layout,
                occupancyManager.GetOccupiedGrid()
            );

            bool canReachTop = pathFinder.HasPathToTop(spool.Row, spool.Col);

            if (spool.IsHidden)
            {
                if (canReachTop)
                    spool.SetUpState();
                return;
            }

            if (canReachTop)
                spool.SetUpState();
            else
                spool.SetDownState();
        }
        #endregion

        #region Helpers
        // Lấy offset để căn giữa grid
        public Vector3 GetCenterOffset(GridConfig config) =>
            new Vector3((config.cols - 1) * config.cellSpacing / 2f, 0, 0);

        // Lấy vị trí object trong grid
        public Vector3 GetObjectPosition(int r, int c, GridConfig config, Vector3 centerOffset) =>
            new Vector3(c * config.cellSpacing, -r * config.cellSpacing, -0.5f) - centerOffset;

        // Kiểm tra objId có phải Pipe không
        private bool IsPipe(int objId) => objId.ToString().Length > 1 && objId.ToString()[0] == '9';

        // Xử lý khi Pipe hoàn thành -> giải phóng base cell
        private void OnPipeEnd(int baseRow, int baseCol)
        {
            blockedCells.Remove((baseRow, baseCol));
            OnPipeBaseCleared?.Invoke(baseRow, baseCol);
        }

        // Thông báo một cell rỗng (Spool bị xóa), cập nhật lại occupancy và state
        public void NotifyCellEmpty(int r, int c)
        {
            spools.Remove((r, c));
            foreach (var n in new (int, int)[] { (r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1) })
            {
                if (pipes.TryGetValue(n, out var pipe) && pipe.IsBaseCell(r, c))
                {
                    pipe.TrySpawnNext();
                }
            }

            if (!IsBaseReserved(r, c))
                occupancyManager.SetOccupied(r, c, false);
            else
                occupancyManager.SetOccupied(r, c, true);

            UpdateAllSpoolsState();
        }
        #endregion
    }
}
