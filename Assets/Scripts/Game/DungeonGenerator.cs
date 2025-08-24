using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.Rendering;

public class DungeonGenerator : MonoBehaviour
{
    public DungeonSize dungeonMinimumSize = new(1, 1, 1);
    public DungeonSize dungeonMaximumSize = new(2, 1, 2);
    public DungeonSize roomMargins = new(1, 1, 1);
    public int roomRecursion = 15;
    public DungeonSize dungeonSize = new(3, 3, 3);

    public int dungeonScaling = 5;
    public int amountOfRooms = 2;


    // --- Private Variables ---
    private List<DungeonRoom> _generatedRooms = new();
    private List<Vector3> _roomCenters = new();
    private Tetrahedralization dulaney_tetrahedralization;
    private List<DulaneyGraph.Edge> pathfinding;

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

    // 3D grid to hold all cells.
     private DungeonGridCell[,,] grid;

    // Initializes the grid based on dungeonSize.
    void InitializeGrid()
    {
        grid = new DungeonGridCell[dungeonSize.x, dungeonSize.y, dungeonSize.z];
        for (int x = 0; x < dungeonSize.x; x++)
        {
            for (int y = 0; y < dungeonSize.y; y++)
            {
                for (int z = 0; z < dungeonSize.z; z++)
                {
                    grid[x, y, z] = new DungeonGridCell
                    {
                        position = new Vector3Int(x, y, z) * dungeonScaling
                    };

                    // // Draw wireframe cube (edges only) at each grid cell
                    // GameObject wireCube = new GameObject($"GridWireCube_{x}_{y}_{z}");
                    // wireCube.transform.position = grid[x, y, z].position;
                    // wireCube.transform.localScale = Vector3.one * dungeonScaling;
                    // wireCube.transform.parent = this.transform;

                    // var lineRenderer = wireCube.AddComponent<LineRenderer>();
                    // lineRenderer.positionCount = 16;
                    // lineRenderer.loop = false;
                    // lineRenderer.widthMultiplier = 0.05f;
                    // lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
                    // lineRenderer.startColor = new Color(1, 1, 1, 0.2f);
                    // lineRenderer.endColor = new Color(1, 1, 1, 0.2f);
                    // lineRenderer.useWorldSpace = false;

                    // // Define the 8 corners of the cube
                    // Vector3[] corners = new Vector3[8];
                    // float half = 0.5f;
                    // corners[0] = new Vector3(-half, -half, -half);
                    // corners[1] = new Vector3(half, -half, -half);
                    // corners[2] = new Vector3(half, -half, half);
                    // corners[3] = new Vector3(-half, -half, half);
                    // corners[4] = new Vector3(-half, half, -half);
                    // corners[5] = new Vector3(half, half, -half);
                    // corners[6] = new Vector3(half, half, half);
                    // corners[7] = new Vector3(-half, half, half);

                    // // Define the 12 edges as pairs of corners
                    // Vector3[] edgePoints = new Vector3[]
                    // {
                    //     corners[0], corners[1],
                    //     corners[1], corners[2],
                    //     corners[2], corners[3],
                    //     corners[3], corners[0],

                    //     corners[4], corners[5],
                    //     corners[5], corners[6],
                    //     corners[6], corners[7],
                    //     corners[7], corners[4],

                    //     corners[0], corners[4],
                    //     corners[1], corners[5],
                    //     corners[2], corners[6],
                    //     corners[3], corners[7]
                    // };

                    // lineRenderer.positionCount = edgePoints.Length;
                    // lineRenderer.SetPositions(edgePoints);
                }
            }
        }
    }

    void Start()
    {
        InitializeGrid();
        GenerateRooms();
        ConnectRooms();
        
        foreach (var edge in pathfinding)
        {
            Debug.DrawLine(edge.PointA, edge.PointB, Color.red); // Draws for 10 seconds
        }

        Debug.Log("Dungeon has finished generating.");
    }

    // Randomly place rooms on the (x, y, z) axis of the initialized grid.
    void GenerateRooms()
    {
        for (int i = 0; i < amountOfRooms; i++) { PlaceRoom(i, roomRecursion); }
        Debug.Log("Done placing rooms!");

    }

    // Places a room at the given coordinate and scales from base position.
    void PlaceRoom(int id, int recursion)
    {

        if (recursion == 0) { return; }

        int randomXPosition = UnityEngine.Random.Range(0, dungeonSize.x);
        int randomYPosition = UnityEngine.Random.Range(0, dungeonSize.y);
        int randomZPosition = UnityEngine.Random.Range(0, dungeonSize.z);

        Vector3Int position = new(randomXPosition, randomYPosition, randomZPosition);

        int randomXScaling = UnityEngine.Random.Range(dungeonMinimumSize.x, dungeonMaximumSize.x + 1);
        int randomYScaling = UnityEngine.Random.Range(dungeonMinimumSize.y, dungeonMaximumSize.y + 1);
        int randomZScaling = UnityEngine.Random.Range(dungeonMinimumSize.z, dungeonMaximumSize.z + 1);

        Vector3Int scaling = new(randomXScaling, randomYScaling, randomZScaling);

        for (int x = -roomMargins.x; x < scaling.x + roomMargins.x; x++)
        {
            int gridX = position.x + x;
            if (gridX < 0 || gridX >= dungeonSize.x) continue;
            for (int y = -roomMargins.y; y < scaling.y + roomMargins.y; y++)
            {
                int gridY = position.y + y;
                if (gridY < 0 || gridY >= dungeonSize.y) continue;
                for (int z = -roomMargins.z; z < scaling.z + roomMargins.z; z++)
                {
                    int gridZ = position.z + z;
                    if (gridZ < 0 || gridZ >= dungeonSize.z) continue;
                    DungeonGridCell currentCell = grid[gridX, gridY, gridZ];
                    if (currentCell.IsOccupied)
                    {
                        PlaceRoom(id, recursion - 1);
                        return;
                    }
                }
            }
        }

        DungeonRoom room = new(id, position);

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

                    DungeonGridCell currentCell = grid[gridX, gridY, gridZ];
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.position = currentCell.position;
                    cube.transform.localScale = Vector3.one * dungeonScaling;

                    currentCell.room = room;
                    room.AddCell(currentCell);
                }
            }
        }

        room.SetCenter();
        _generatedRooms.Add(room);
        _roomCenters.Add(room.Center);
    }

    void ConnectRooms()
    {
        // Delaunay triangulation algorithm to connect rooms.
        dulaney_tetrahedralization = new Tetrahedralization();
        dulaney_tetrahedralization.Triangulate(_roomCenters);

        // To connect rooms, using the DulaneyGraph object use chosen
        // edges vriable, and match the points of each edge to a room.
        // For example: one edge will have a point A and point B corresponding
        // to a point A and pointB in _roomCenters list. Use that to connect rooms.
        DulaneyGraph graph = new();
        List<DulaneyGraph.Edge> edges = new();

        foreach (var edge in dulaney_tetrahedralization.Edges) { edges.Add(new DulaneyGraph.Edge(edge)); }

        graph.MinimumSpanningTree(edges[0].PointA);
        graph.IncludeRandomEdges();
        pathfinding = new List<DulaneyGraph.Edge>(graph.ChosenEdges);
    
    }

    void CreateDoors()
    {

    }

    void Update()
    {
        
    }
}
