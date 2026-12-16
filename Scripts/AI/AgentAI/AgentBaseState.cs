using UnityEngine;
using System.Collections.Generic;

public abstract class AgentBaseState : MonoBehaviour
{
    internal float _movementSpeed;
    internal Vector2 _origin;

    [Header("A* Stats")]
    List<Vector3> path = new List<Vector3>();
    int pathIndex;

    [Header("Refrences")]
    internal Animator _animator;
    internal Transform _player;
    internal Rigidbody2D _rb;
    internal CreateGrid _aStarGrid;

    internal virtual void Initilize(Transform player, float movementSpeed, Animator animator, Rigidbody2D rb, CreateGrid grid)
    {
        _animator = animator;
        _player = player;
        _movementSpeed = movementSpeed;
        _rb = rb;
        _aStarGrid = grid;
        _origin = transform.position;
    }

    internal abstract void EnterState();

    internal abstract void SpecificUpdate(); // State specific update

    internal virtual void AgentFixedUpdate() // When called, moves agent along currently requested A* path
    {
        if (path == null || path.Count == 0 || pathIndex >= path.Count)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 currentPosition = _rb.position;
        Vector2 nextNode = path[pathIndex];

        if (Vector2.Distance(currentPosition, nextNode) < 0.1f)
        {
            pathIndex++;
            if (pathIndex >= path.Count)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            nextNode = path[pathIndex];
        }

        _rb.linearVelocity = (nextNode - currentPosition).normalized * _movementSpeed;
    }

    internal abstract void ExitState();

    internal void FacePlayer() // Forces localscale to face player
    {
        if (_player.position.x < transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else 
            transform.localScale = new Vector3(-1, 1, 1);
    }

    internal void RequestPath(Vector2 target) // Overrides old path with new path towards target if valid
    {
        WorldTile start = _aStarGrid.NodeFromWorldPoint(transform.position);
        WorldTile goal = _aStarGrid.NodeFromWorldPoint(target);

        if (start == null || goal == null || !goal._walkable) 
            return;

        var newPath = FindPath(start, goal);
        if (newPath == null) 
            return;

        path = newPath;
        pathIndex = path.Count > 1 ? 1 : 0;
    }

    internal List<Vector3> FindPath(WorldTile start, WorldTile goal) // Generates actual A* path from current node to goal node
    {
        var open = new List<WorldTile>();
        var closed = new HashSet<WorldTile>();

        start._gCost = 0;
        start._hCost = Heuristic(start, goal);
        start._parent = null;
        open.Add(start);

        while (open.Count > 0)
        {
            WorldTile current = open[0];
            for (int i = 1; i < open.Count; i++)
                if (open[i].fCost < current.fCost ||
                   (open[i].fCost == current.fCost && open[i]._hCost < current._hCost))
                    current = open[i];

            open.Remove(current);
            closed.Add(current);

            if (current == goal) 
                return Retrace(goal);

            foreach (var n in current._neighbours)
            {
                if (closed.Contains(n)) 
                    continue;

                int newG = current._gCost + Heuristic(current, n);
                bool inOpen = open.Contains(n);
                if (!inOpen || newG < n._gCost)
                {
                    n._gCost = newG;
                    n._hCost = Heuristic(n, goal);
                    n._parent = current;
                    if (!inOpen) open.Add(n);
                }
            }
        }
        return null;
    }

    internal int Heuristic(WorldTile a, WorldTile b) // Calculates H cost from one tile to another
    {
        int dx = Mathf.Abs(a._gridX - b._gridX);
        int dy = Mathf.Abs(a._gridY - b._gridY);
        return 10 * (dx + dy);
    }

    internal List<Vector3> Retrace(WorldTile goal) // Restructures the actual path order that the Agent needs to follow
    {
        var result = new List<Vector3>();
        for (var chainParent = goal; chainParent != null; chainParent = chainParent._parent) 
            result.Add(chainParent._worldPos);
        result.Reverse();
        return result;
    }
}
