using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IslandMap
{
    [System.Serializable] public class V3 { public float x, y, z; }
    [System.Serializable] public class MapObj { public string type, name; public float x, y, z, sx, sy; }
    [System.Serializable] public class MapRiver { public string name; public V3[] points; }
    [System.Serializable]
    public class MapData
    {
        public float hmin, hmax, world_w, world_l;
        public int res;
        public string[] layers;
        public MapObj[] objects;
        public MapRiver[] rivers;
    }
}
