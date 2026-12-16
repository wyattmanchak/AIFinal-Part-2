using System.Collections.Generic;
using UnityEngine;
 
public class WorldTile
{
    public int _gridX, _gridY, _cellX, _cellY;
    public bool _walkable;
    public Vector3 _worldPos;
    public List<WorldTile> _neighbours;
    
    public int _gCost;
    public int _hCost;
    public WorldTile _parent;
 
    public int fCost
    {
        get
        {
            return _gCost + _hCost;
        }
    }

    public WorldTile(int gx, int gy, int cx, int cy, bool walkable, Vector3 worldPos)
    {
        _gridX = gx; _gridY = gy; _cellX = cx; _cellY = cy;
        _walkable = walkable;
        _worldPos = worldPos;
    }
}