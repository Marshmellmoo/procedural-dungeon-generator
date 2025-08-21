using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(LineRenderer))]
public class TetrahedronMesh : MonoBehaviour
{
    public Vector3Int vertexA;
    public Vector3Int vertexB;
    public Vector3Int vertexC;
    public Vector3Int vertexD;


    public TetrahedronMesh(Vector3Int vertexA, Vector3Int vertexB, Vector3Int vertexC, Vector3Int vertexD)
    {
        this.vertexA = vertexA;
        this.vertexB = vertexB;
        this.vertexC = vertexC;
        this.vertexD = vertexD;
    }
 
    private void OnEnable()
    {
        GenerateTetrahedron();
    }

    public void GenerateTetrahedron()
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null) return;

        Vector3[] edgePoints = new Vector3[]
        {
            vertexA, vertexB,
            vertexA, vertexC,
            vertexA, vertexD,
            vertexB, vertexC,
            vertexB, vertexD,
            vertexC, vertexD
        };

        lineRenderer.positionCount = edgePoints.Length;
        lineRenderer.loop = false;
        lineRenderer.useWorldSpace = false;
        lineRenderer.SetPositions(edgePoints);
    }

    void Start() { }
    void Update() { }
}
