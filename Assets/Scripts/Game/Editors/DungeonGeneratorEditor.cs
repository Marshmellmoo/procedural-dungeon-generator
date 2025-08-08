using UnityEngine;
using UnityEditor;

public class DungeonGeneratorEditor : Editor
{
        public override void OnInspectorGUI()
    {
        // Draw the default inspector UI
        DrawDefaultInspector();

        // Add a space and a button
        DungeonGenerator generationScript = (DungeonGenerator)target;

        if (GUILayout.Button("Generate Dungeon"))
        {
            // generationScript
            Debug.Log("Dungeon generated.");
        }
    }
    
}
