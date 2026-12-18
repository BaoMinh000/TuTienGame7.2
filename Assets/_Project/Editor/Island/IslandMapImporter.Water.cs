using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IslandMap
{
    public partial class IslandMapImporter
    {
        // ------------------------------------------------------------------ biển, sông
        void BuildSea(Transform parent, float w, float l)
        {
            var sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
            sea.name = "Sea";
            sea.transform.SetParent(parent);
            sea.transform.position = Vector3.zero;
            sea.transform.localScale = new Vector3(w * 1.8f / 10f, 1f, l * 1.8f / 10f);
            sea.GetComponent<Renderer>().sharedMaterial = Mat("Sea", new Color(0.05f, 0.35f, 0.6f), 0.85f);
        }

        void BuildRivers(MapData md, Transform parent)
        {
            var g = new GameObject("Rivers");
            g.transform.SetParent(parent);
            var m = Mat("Water", new Color(0.18f, 0.7f, 0.9f), 0.9f);
            foreach (var r in md.rivers)
            {
                var go = new GameObject(r.name);
                go.transform.SetParent(g.transform);
                go.transform.rotation = Quaternion.Euler(90, 0, 0);
                var lr = go.AddComponent<LineRenderer>();
                lr.useWorldSpace = true;
                lr.alignment = LineAlignment.TransformZ;
                lr.widthMultiplier = s.riverWidth;
                lr.numCornerVertices = 3;
                lr.sharedMaterial = m;
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                lr.positionCount = r.points.Length;
                for (int i = 0; i < r.points.Length; i++)
                {
                    var p = r.points[i];
                    lr.SetPosition(i, new Vector3(p.x * mu, p.z * vs + 0.15f, p.y * mu));
                }
            }
        }
    }
}
