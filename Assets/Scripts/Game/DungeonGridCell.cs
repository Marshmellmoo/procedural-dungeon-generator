using UnityEngine;

public class DungeonGridCell : MonoBehaviour
{

    public Vector3 position;
    public DungeonRoom room = null;
    public GameObject roomInstance;
    public bool IsOccupied => room != null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
