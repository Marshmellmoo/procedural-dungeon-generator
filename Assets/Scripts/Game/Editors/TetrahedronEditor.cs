using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TetrahedronMesh))]
public class TetrahedronMeshEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector UI
        DrawDefaultInspector();

        // Add a space and a button
        TetrahedronMesh meshScript = (TetrahedronMesh)target;

        if (GUILayout.Button("Generate Tetrahedron Mesh"))
        {
            meshScript.GenerateTetrahedron();
            Debug.Log("Tetrahedron generated.");
        }
    }
}
