using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SplinedText))]
public class SplineTextEditor : Editor
{
    public override void OnInspectorGUI() {

        SplinedText splinedText = (SplinedText)target;

        base.OnInspectorGUI();

        EditorGUILayout.Space(15);

        if(GUILayout.Button("Bake Spline Text")) {
            splinedText.Bake();
        }
    }
}
