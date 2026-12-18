#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class SnapLineToTerrain
{
    [MenuItem("Tools/Island Map/Ép LineRenderer bám sát Terrain")]
    private static void SnapSelected()
    {
        var go = Selection.activeGameObject;
        if (go == null) return;

        var lr = go.GetComponent<LineRenderer>();
        var terrain = Terrain.activeTerrain;
        if (lr == null || terrain == null) return;

        Undo.RecordObject(lr, "Snap LineRenderer To Terrain");

        int count = lr.positionCount;
        float offsetY = 0.2f; // Nhô nhẹ trên mặt đất để không bị địa hình đè

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = lr.useWorldSpace
                ? lr.GetPosition(i)
                : go.transform.TransformPoint(lr.GetPosition(i));

            float terrainY = terrain.SampleHeight(pos) + terrain.transform.position.y + offsetY;
            pos.y = terrainY;

            lr.SetPosition(i, lr.useWorldSpace ? pos : go.transform.InverseTransformPoint(pos));
        }

        EditorUtility.SetDirty(lr);
    }
}
#endif