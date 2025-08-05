using System;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public DungeonSize dungeonMinimumSize = new(1, 1, 1);
    public DungeonSize dungeonMaximumSize = new(2, 2, 2);
    public DungeonSize dungeonSize = new(3, 3, 3);

    public int dungeonScaling = 5;

    [Serializable]
    public struct DungeonSize
    {
        public int x, y, z;
        public DungeonSize(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    [Serializable]
    class Cell
    {
        // Represents a single cell in the dungeon grid.
        public Vector3Int position;
        public bool occupied = false;
        public GameObject roomInstance;
    }

    // 3D grid to hold all cells.
    private Cell[,,] grid;

    class Room
    {
        public int roomID { get; set; }
        public List<Cell> cells = new();
        public Vector3Int center { get; private set; }

        void AddCell(Cell cell)
        {
            cells.Add(cell);
        }

        void SetCenter()
        { 
            
        }

    }

    // Initializes the grid based on dungeonSize.
    void InitializeGrid()
    {
        grid = new Cell[dungeonSize.x, dungeonSize.y, dungeonSize.z];
        for (int x = 0; x < dungeonSize.x; x++)
        {
            for (int y = 0; y < dungeonSize.y; y++)
            {
                for (int z = 0; z < dungeonSize.z; z++)
                {
                    grid[x, y, z] = new Cell
                    {
                        position = new Vector3Int(x, y, z) * dungeonScaling
                    };
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.position = grid[x, y, z].position;
                    cube.transform.localScale = Vector3.one * dungeonScaling;
                }
            }
        }
    }

    void Start()
    {
        InitializeGrid();
    }

    // Randomly place rooms on the (x, y, z) axis of the initialized grid.
    void GenerateRooms()
    {
        Vector3 pos = new Vector3(0, 0, 0);
        // while (Area is not empty) { }
        // return new DungeonInfo();

        // GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        // cube.transform.position = pos;
        // cube.transform.localScale = Vector3.right * size;
        // cube.transform.localScale = Vector3.forward * size;
    }

    // Given an area of a 3D shape, split it either horizontally or vertically.
    void Split()
    { 
        
    }

    void Update()
    {
        
    }
}
