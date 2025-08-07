using System;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public DungeonSize dungeonMinimumSize = new(1, 1, 1);
    public DungeonSize dungeonMaximumSize = new(2, 1, 2);
    public DungeonSize dungeonSize = new(3, 3, 3);

    public int dungeonScaling = 5;
    public int amountOfRooms = 2;


    // --- Private Variables ---
    private List<Room> generatedRooms = new();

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
        public Room room = null;
        public GameObject roomInstance;
    }

    // 3D grid to hold all cells.
     private Cell[,,] grid;

    class Room
    {
        public int RoomID { get; set; }
        public Vector3Int Position { get; set; }
        public List<Cell> Cells = new();
        public Vector3Int Center { get; private set; }
        public List<Room> ConnectedRooms = new();

        public Room(int id, Vector3Int position)
        {
            RoomID = id;
            Position = position;
        }
        public void AddCell(Cell cell)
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

                    // Draw wireframe cube (edges only) at each grid cell
                    GameObject wireCube = new GameObject($"GridWireCube_{x}_{y}_{z}");
                    wireCube.transform.position = grid[x, y, z].position;
                    wireCube.transform.localScale = Vector3.one * dungeonScaling;
                    wireCube.transform.parent = this.transform;

                    var lineRenderer = wireCube.AddComponent<LineRenderer>();
                    lineRenderer.positionCount = 16;
                    lineRenderer.loop = false;
                    lineRenderer.widthMultiplier = 0.05f;
                    lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                    lineRenderer.startColor = new Color(1, 1, 1, 0.2f);
                    lineRenderer.endColor = new Color(1, 1, 1, 0.2f);
                    lineRenderer.useWorldSpace = false;

                    // Define the 8 corners of the cube
                    Vector3[] corners = new Vector3[8];
                    float half = 0.5f;
                    corners[0] = new Vector3(-half, -half, -half);
                    corners[1] = new Vector3(half, -half, -half);
                    corners[2] = new Vector3(half, -half, half);
                    corners[3] = new Vector3(-half, -half, half);
                    corners[4] = new Vector3(-half, half, -half);
                    corners[5] = new Vector3(half, half, -half);
                    corners[6] = new Vector3(half, half, half);
                    corners[7] = new Vector3(-half, half, half);

                    // Define the 12 edges as pairs of corners
                    Vector3[] edgePoints = new Vector3[]
                    {
                        corners[0], corners[1],
                        corners[1], corners[2],
                        corners[2], corners[3],
                        corners[3], corners[0],

                        corners[4], corners[5],
                        corners[5], corners[6],
                        corners[6], corners[7],
                        corners[7], corners[4],

                        corners[0], corners[4],
                        corners[1], corners[5],
                        corners[2], corners[6],
                        corners[3], corners[7]
                    };

                    lineRenderer.positionCount = edgePoints.Length;
                    lineRenderer.SetPositions(edgePoints);
                }
            }
        }
    }

    void Start()
    {
        InitializeGrid();
        GenerateRooms();
    }

    // Randomly place rooms on the (x, y, z) axis of the initialized grid.
    void GenerateRooms()
    {
        for (int i = 0; i < amountOfRooms; i++)
        {
            int randomXPosition = UnityEngine.Random.Range(0, dungeonSize.x);
            int randomYPosition = UnityEngine.Random.Range(0, dungeonSize.y);
            int randomZPosition = UnityEngine.Random.Range(0, dungeonSize.z);

            Vector3Int cellPosition = new Vector3Int(randomXPosition, randomYPosition, randomZPosition);

            int randomXScaling = UnityEngine.Random.Range(dungeonMinimumSize.x, dungeonMaximumSize.x + 1);
            int randomYScaling = UnityEngine.Random.Range(dungeonMinimumSize.y, dungeonMaximumSize.y + 1);
            int randomZScaling = UnityEngine.Random.Range(dungeonMinimumSize.z, dungeonMaximumSize.z + 1);

            Vector3Int cellScaling = new Vector3Int(randomXScaling, randomYScaling, randomZScaling);

            PlaceRoom(cellPosition, cellScaling, i);
        }

        Debug.Log("Done placing rooms!");

    }

    // Places a room at the given coordinate and scales from base position.
    void PlaceRoom(Vector3Int position, Vector3Int scaling, int id)
    {
        Room room = new(id, position);

        // Place cubes in a block of size scaling.x * scaling.y * scaling.z
        for (int x = 0; x < scaling.x; x++)
        {
            int gridX = position.x + x;
            if (gridX >= dungeonSize.x) break;

            for (int y = 0; y < scaling.y; y++)
            {
                int gridY = position.y + y;
                if (gridY >= dungeonSize.y) break;

                for (int z = 0; z < scaling.z; z++)
                {
                    int gridZ = position.z + z;
                    if (gridZ >= dungeonSize.z) break;

                    Cell currentCell = grid[gridX, gridY, gridZ];

                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.position = currentCell.position;
                    cube.transform.localScale = Vector3.one * dungeonScaling;

                    currentCell.room = room;
                    room.AddCell(currentCell);
                }
            }
        }

        room.SetCenter();
        generatedRooms.Add(room);
    }

    void Update()
    {
        
    }
}
