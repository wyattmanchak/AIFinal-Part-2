using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CreateGrid : MonoBehaviour
{
    [SerializeField] Tilemap _referenceMap;
    [SerializeField] int _margin = 5;

    WorldTile[,] tiles;
    int originX, originY, w, h;

    void Awake()
    {
        BuildGrid();
    }

    void BuildGrid()
    {
        _referenceMap.CompressBounds();
        BoundsInt b = _referenceMap.cellBounds;
        originX = b.xMin - _margin;
        originY = b.yMin - _margin;
        w = b.size.x + _margin * 2;
        h = b.size.y + _margin * 2;

        tiles = new WorldTile[w, h];

        for (int gx = 0; gx < w; gx++)
        {
            for (int gy = 0; gy < h; gy++)
            {
                var cell = new Vector3Int(originX + gx, originY + gy, 0);
                tiles[gx, gy] = new WorldTile(
                    gx, gy, cell.x, cell.y,
                    !_referenceMap.HasTile(cell),
                    _referenceMap.GetCellCenterWorld(cell));
            }
        }

        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                tiles[x, y]._neighbours = GetNeighbours(x, y);
    }

    bool IsWalkable(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && tiles[x, y]._walkable;

    static readonly Vector2Int[] dirs = {
        new Vector2Int(1,0), new Vector2Int(-1,0), new Vector2Int(0,1), new Vector2Int(0,-1),
        new Vector2Int(1,1), new Vector2Int(1,-1), new Vector2Int(-1,1), new Vector2Int(-1,-1)
    };

    List<WorldTile> GetNeighbours(int x, int y)
    {
        var result = new List<WorldTile>(8);
        foreach (var d in dirs)
        {
            int nx = x + d.x, ny = y + d.y;
            if (!IsWalkable(nx, ny)) 
                continue;
            if (d.x != 0 && d.y != 0 && (!IsWalkable(x + d.x, y) || !IsWalkable(x, y + d.y))) 
                continue;
            result.Add(tiles[nx, ny]);
        }
        return result;
    }

    public WorldTile NodeFromWorldPoint(Vector3 worldPos) 
    {
        Vector3Int cell = _referenceMap.WorldToCell(worldPos);
        int gx = cell.x - originX, gy = cell.y - originY;
        if (gx < 0 || gy < 0 || gx >= w || gy >= h) return null;
            return tiles[gx, gy];
    }
}