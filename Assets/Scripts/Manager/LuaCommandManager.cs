using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LuaCommandManager
{
    private GameObject bot;
    private Tilemap tilemap;
    private HashSet<Vector3Int> blockedCells;

    public LuaCommandManager(GameObject botObject, Tilemap tilemap, HashSet<Vector3Int> blocked)
    {
        this.bot = botObject;
        this.tilemap = tilemap;
        this.blockedCells = blocked;
    }

    public void Up() => Move(new Vector3Int(0, 1, 0));
    public void Down() => Move(new Vector3Int(0, -1, 0));
    public void Left() => Move(new Vector3Int(-1, 0, 0));
    public void Right() => Move(new Vector3Int(1, 0, 0));

    private void Move(Vector3Int direction)
    {
        Vector3Int currentCell = tilemap.WorldToCell(bot.transform.position);
        Vector3Int targetCell = currentCell + direction;

        if (blockedCells.Contains(targetCell))
        {
            Debug.Log($"Blockiert: {targetCell}");
            return;
        }

        bot.transform.position = tilemap.GetCellCenterWorld(targetCell);
    }

    public string Scan()
    {
        Vector3Int currentCell = tilemap.WorldToCell(bot.transform.position);
        List<string> results = new();

        Vector3Int[] directions = {
            new Vector3Int(0, 1, 0),   // Up
            new Vector3Int(0, -1, 0),  // Down
            new Vector3Int(-1, 0, 0),  // Left
            new Vector3Int(1, 0, 0)    // Right
        };

        foreach (var dir in directions)
        {
            Vector3Int cell = currentCell + dir;

            if (blockedCells.Contains(cell))
            {
                results.Add($"Blocked at {cell}");
            }
            else if (tilemap.HasTile(cell))
            {
                var tile = tilemap.GetTile(cell);
                results.Add($"Tile '{tile.name}' at {cell}");
            }
            else
            {
                results.Add($"Empty at {cell}");
            }
        }

        return string.Join("\n", results);
    }
}
