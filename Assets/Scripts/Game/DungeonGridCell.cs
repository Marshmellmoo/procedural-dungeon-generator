using UnityEngine;

public class DungeonGridCell
{

    public Vector3 Position;
    public DungeonRoom Room = null;
    public GameObject RoomInstance;
    public bool IsOccupied => Room != null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
