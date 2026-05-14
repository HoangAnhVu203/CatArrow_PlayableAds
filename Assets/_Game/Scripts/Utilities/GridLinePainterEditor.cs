using UnityEditor;
using UnityEngine;


#if UNITY_EDITOR
[CustomEditor(typeof(GridLinePainter))]
public class GridLinePainterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var p = (GridLinePainter)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Start New Line"))
            p.StartNewLine();

        if (GUILayout.Button("Stop Paint"))
            p.StopPaint();

        GUILayout.Label("Shift + Left Click: Add point");

        SceneView.duringSceneGui += (sv) =>
        {
            if (!p.painting) return;

            Event e = Event.current;
            if (e.type == EventType.MouseDown && e.button == 0 && e.shift)
            {
                p.AddPointAtMouse(e.mousePosition);
                e.Use();
            }
        };
    }
}
#endif
