using System.Collections.Generic;
using UnityEngine;

public class DungeonRoom
{
    public int RoomID { get; set; }
    public Vector3 Position { get; set; }
    public Vector3 Center { get; private set; }
    public DungeonGridCell Door;
    public List<DungeonGridCell> Cells = new();
    public List<DungeonGridCell> BoundaryCells = new();
    public List<DungeonRoom> ConnectedRooms = new();

    public DungeonRoom(int id, Vector3Int position)
    {
        RoomID = id;
        Position = position;
    }

    public void AddCell(DungeonGridCell cell)
    {
        Cells.Add(cell);
        cell.Room = this;
    }

    public void SetCenter()
    {
        if (Cells.Count == 0) return;

        float sumX = 0, sumY = 0, sumZ = 0;
        foreach (var cell in Cells)
        {
            sumX += cell.Position.x;
            sumY += cell.Position.y;
            sumZ += cell.Position.z;
        }

        Center = new Vector3(sumX / Cells.Count, sumY / Cells.Count, sumZ / Cells.Count);
    }

    public void FindBoundaryCells()
        {
            BoundaryCells.Clear();
            if (Cells.Count == 0) return;

            float minY = float.MaxValue;
            foreach (var cell in Cells)
            {
                if (cell.Position.y < minY)
                    minY = cell.Position.y;
            }

            List<DungeonGridCell> bottomCells = new();
            foreach (var cell in Cells)
            {
                if (Mathf.Approximately(cell.Position.y, minY))
                    bottomCells.Add(cell);
            }

            float sumX = 0, sumZ = 0;
            foreach (var cell in bottomCells)
            {
                sumX += cell.Position.x;
                sumZ += cell.Position.z;
            }
            float centerX = sumX / bottomCells.Count;
            float centerZ = sumZ / bottomCells.Count;
            Vector3 bottomCenter = new Vector3(centerX, minY, centerZ);

            // For each bottom cell, check if it is a boundary (has a missing neighbor in any cardinal direction)
            foreach (var cell in bottomCells)
            {
                Vector3Int pos = Vector3Int.RoundToInt(cell.Position);
                bool isBoundary = false;
                Vector3Int[] directions = {
                    new Vector3Int(1, 0, 0),
                    new Vector3Int(-1, 0, 0),
                    new Vector3Int(0, 0, 1),
                    new Vector3Int(0, 0, -1)
                };
                foreach (var dir in directions)
                {
                    Vector3Int neighborPos = pos + dir;
                    bool hasNeighbor = bottomCells.Exists(c => Vector3Int.RoundToInt(c.Position) == neighborPos);
                    if (!hasNeighbor)
                    {
                        isBoundary = true;
                        break;
                    }
                }
                // Exclude bottom center cell(s)
                if (isBoundary && !IsBottomCenter(cell.Position, bottomCenter))
                    BoundaryCells.Add(cell);
            }
        }

        // Helper to check if a cell is at the bottom center
        bool IsBottomCenter(Vector3 cellPos, Vector3 bottomCenter)
        {
            // Use a small threshold for floating point comparison
            float threshold = 0.01f;
            return Mathf.Abs(cellPos.x - bottomCenter.x) < threshold && Mathf.Abs(cellPos.z - bottomCenter.z) < threshold;
        }
    
}
