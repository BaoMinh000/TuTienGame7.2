using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RubysGameStudio.KawaiiMonsters.Editor
{
    public static class KawaiiPrefabExport
    {
        public static string AssetPath(GameObject source)
        {
            if (EditorUtility.IsPersistent(source)) return AssetDatabase.GetAssetPath(source);
            var stage = PrefabStageUtility.GetPrefabStage(source);
            return stage != null && stage.prefabContentsRoot == source
                ? stage.assetPath
                : PrefabUtility.IsAnyPrefabInstanceRoot(source)
                    ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(source) : null;
        }

        public static void Apply(string path, KawaiiPalette palette)
        {
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null && stage.assetPath == path)
            {
                SetColors(stage.prefabContentsRoot, palette, recordUndo: true);
                EditorSceneManager.MarkSceneDirty(stage.scene);
                return;
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                SetColors(root, palette, recordUndo: false);
                PrefabUtility.SaveAsPrefabAsset(root, path, out var saved);
                if (!saved) throw new InvalidOperationException("Unity could not save the prefab palette.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        public static GameObject SaveNew(GameObject source, string destination, KawaiiPalette palette)
        {
            if (AssetDatabase.LoadMainAssetAtPath(destination) || System.IO.File.Exists(destination))
                throw new InvalidOperationException("Choose an unused prefab name.");
            var path = AssetPath(source);
            var asset = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var copy = asset ? (GameObject)PrefabUtility.InstantiatePrefab(asset) : Object.Instantiate(source);
            try
            {
                SetColors(copy, palette, recordUndo: false);
                var newPrefab = PrefabUtility.SaveAsPrefabAsset(copy, destination, out var saved);
                if (!saved) throw new InvalidOperationException("Unity could not create the prefab.");
                return newPrefab;
            }
            finally
            {
                Object.DestroyImmediate(copy);
            }
        }

        static void SetColors(GameObject root, KawaiiPalette palette, bool recordUndo)
        {
            var colors = root.GetComponent<KawaiiCharacterColors>();
            if (!colors) throw new InvalidOperationException("The target prefab needs Kawaii Character Colors on its root.");
            if (recordUndo) Undo.RecordObject(colors, "Apply Kawaii Palette");
            colors.SetPalette(palette);
            if (PrefabUtility.IsPartOfPrefabInstance(colors))
                PrefabUtility.RecordPrefabInstancePropertyModifications(colors);
            EditorUtility.SetDirty(colors);
        }
    }
}
