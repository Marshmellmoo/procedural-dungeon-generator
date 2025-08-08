using System.Collections.Generic;
using UnityEngine;

public class DungeonRoom : MonoBehaviour
{
    public int RoomID { get; set; }
    public Vector3Int Position { get; set; }
    public List<DungeonGridCell> Cells = new();
    public Vector3Int Center { get; private set; }
    public List<DungeonRoom> ConnectedRooms = new();

    public DungeonRoom(int id, Vector3Int position)
    {
        RoomID = id;
        Position = position;
    }
        public void AddCell(DungeonGridCell cell)
        {
            Cells.Add(cell);
            cell.room = this;
        }

    public void ConnectRoom() {}

    public void SetCenter()
    {
        if (Cells.Count == 0) return;

        int sumX = 0, sumY = 0, sumZ = 0;
        foreach (var cell in Cells)
        {
            sumX += cell.position.x;
            sumY += cell.position.y;
            sumZ += cell.position.z;
        }

        Center = new Vector3Int(sumX / Cells.Count, sumY / Cells.Count, sumZ / Cells.Count);
    }
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
