using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using CD.Core;

public static class Pathfinder
{
    private class Node
    {
        public Vector2Int Pos;
        public int G, H;
        public int F => G + H;
        public Node Parent;
        public Node(Vector2Int _pos, int _g, int _h, Node _parent = null) { Pos = _pos; G = _g; H = _h; Parent = _parent; }
    }

    public static List<Vector3> FindPath(Vector3 _start, Vector3 _target)
    {
        Vector2Int start = GridManager.Instance.WorldToCell(_start);
        Vector2Int target = GridManager.Instance.WorldToCell(_target);

        CDLogger.Log($"[Pathfinder] 검색 시작: {start} -> {target}", CDLogType.System);

        if (start == target) return null;
        if (!GridManager.Instance.IsWalkable(target))
        {
            CDLogger.LogWarning($"[Pathfinder] 목적지({target})가 이동 불가능한 구역입니다.");
            return null;
        }

        var openList = new List<Node>();
        var closedList = new HashSet<Vector2Int>();
        openList.Add(new Node(start, 0, GetH(start, target)));

        int safety = 0;
        while (openList.Count > 0 && safety++ < 1000)
        {
            var current = openList.OrderBy(n => n.F).ThenBy(n => n.H).First();
            if (current.Pos == target)
            {
                var path = ReconstructPath(current);
                CDLogger.Log($"[Pathfinder] 경로 발견! (방 개수: {path.Count})", CDLogType.System);
                return path;
            }

            openList.Remove(current);
            closedList.Add(current.Pos);

            foreach (var dir in GetNeighbors())
            {
                Vector2Int nextPos = current.Pos + dir;
                if (closedList.Contains(nextPos) || !GridManager.Instance.IsWalkable(nextPos)) continue;

                if (dir.x != 0 && dir.y != 0)
                {
                    if (!GridManager.Instance.IsWalkable(new Vector2Int(current.Pos.x + dir.x, current.Pos.y)) ||
                        !GridManager.Instance.IsWalkable(new Vector2Int(current.Pos.x, current.Pos.y + dir.y)))
                        continue;
                }

                int newG = current.G + ((dir.x == 0 || dir.y == 0) ? 10 : 14);
                var neighbor = openList.Find(n => n.Pos == nextPos);

                if (neighbor == null) openList.Add(new Node(nextPos, newG, GetH(nextPos, target), current));
                else if (newG < neighbor.G) { neighbor.G = newG; neighbor.Parent = current; }
            }
        }

        CDLogger.LogWarning("[Pathfinder] 경로를 찾는 데 실패했습니다. (장애물에 고립됨)");
        return null;
    }

    private static int GetH(Vector2Int _a, Vector2Int _b) => (Mathf.Abs(_a.x - _b.x) + Mathf.Abs(_a.y - _b.y)) * 10;
    private static IEnumerable<Vector2Int> GetNeighbors() => new[] { 
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
        new Vector2Int(1,1), new Vector2Int(1,-1), new Vector2Int(-1,1), new Vector2Int(-1,-1)
    };

    private static List<Vector3> ReconstructPath(Node _node)
    {
        var path = new List<Vector3>();
        while (_node != null) { path.Add(GridManager.Instance.CellToWorld(_node.Pos)); _node = _node.Parent; }
        path.Reverse();
        return path;
    }
}
