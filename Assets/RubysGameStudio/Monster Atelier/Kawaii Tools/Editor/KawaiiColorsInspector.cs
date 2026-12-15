using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace RubysGameStudio.KawaiiMonsters.Editor
{
    [CustomEditor(typeof(KawaiiCharacterColors))]
    sealed class KawaiiColorsInspector : UnityEditor.Editor
    {
        KawaiiCharacterColors Colors => (KawaiiCharacterColors)target;
        KawaiiPalette draft;
        GameObject destination;
        string message;
        bool failed;
        PreviewRenderUtility preview;
        SpriteRenderer previewSprite;
        MaterialPropertyBlock properties;
        AnimationClip[] clips;
        GUIContent[] clipLabels;
        int clipIndex;
        double playbackStart;
        double nextRepaint;
        bool previewOpen;
        ObjectReferenceKeyframe[] previewKeys;

        void OnEnable()
        {
            draft = Colors.Palette;
            var animator = Colors.GetComponent<Animator>();
            clips = animator && animator.runtimeAnimatorController
                ? animator.runtimeAnimatorController.animationClips : Array.Empty<AnimationClip>();
            clipLabels = new[] { new GUIContent("Current pose") }
                .Concat(clips.Select(clip => new GUIContent(clip.name == "death" ? "Death / Sleep" : clip.name))).ToArray();
            Undo.undoRedoPerformed += RefreshFromTarget;
            EditorApplication.update += AnimatePreview;
        }

        void OnDisable()
        {
            Undo.undoRedoPerformed -= RefreshFromTarget;
            EditorApplication.update -= AnimatePreview;
            preview?.Cleanup();
        }

        void RefreshFromTarget()
        {
            if (!Colors) return;
            draft = Colors.Palette;
            if (!EditorUtility.IsPersistent(Colors)) Colors.Refresh();
            Repaint();
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("Character palette", EditorStyles.boldLabel);
            var material = Colors.GetComponent<SpriteRenderer>().sharedMaterial;
            if (!material || !material.HasProperty("_PaletteLevels"))
                EditorGUILayout.HelpBox("Assign the supplied Kawaii Sprite material to the SpriteRenderer.", MessageType.Warning);
            EditorGUI.BeginChangeCheck();
            var value = draft;
            value.hue = EditorGUILayout.Slider("Hue (°)", value.hue, 0, 359);
            value.intensity = EditorGUILayout.Slider("Color intensity (%)", value.intensity, 25, 300);
            value.grayscale = EditorGUILayout.Slider("Grayscale (%)", value.grayscale, 0, 100);
            value.black = EditorGUILayout.Slider("Black point (%)", value.black, 0, 100);
            value.gray = EditorGUILayout.Slider("Gray point (%)", value.gray, 0, 100);
            value.white = EditorGUILayout.Slider("White point (%)", value.white, 0, 100);
            if (EditorGUI.EndChangeCheck()) SetDraft(value);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Randomize Colors")) SetDraft(draft.WithRandomColors());
                if (GUILayout.Button("Reset Colors")) SetDraft(KawaiiPalette.Original);
            }

            previewOpen = EditorGUILayout.Foldout(previewOpen, "Animation Preview", true);
            if (previewOpen) DrawPreviewSection();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Save and reuse", EditorStyles.boldLabel);
            destination = (GameObject)EditorGUILayout.ObjectField("Target prefab (optional)", destination, typeof(GameObject), false);
            string path = KawaiiPrefabExport.AssetPath(destination ? destination : Colors.gameObject);
            using (new EditorGUI.DisabledScope(Application.isPlaying || string.IsNullOrEmpty(path)))
            {
                if (GUILayout.Button("Apply Palette to Prefab"))
                    Run(() => KawaiiPrefabExport.Apply(path, draft), "Palette applied. Save any open Prefab Stage to keep its changes.");
            }
            using (new EditorGUI.DisabledScope(Application.isPlaying))
            {
                if (GUILayout.Button("Save as New Prefab"))
                {
                    string file = EditorUtility.SaveFilePanelInProject("Save Kawaii Prefab", Colors.name + " Palette", "prefab", "Choose where to save the prefab.");
                    if (!string.IsNullOrEmpty(file))
                        Run(() => EditorGUIUtility.PingObject(KawaiiPrefabExport.SaveNew(Colors.gameObject, file, draft)), "Prefab saved.");
                }
                if (GUILayout.Button("Save Palette Preset"))
                {
                    string file = EditorUtility.SaveFilePanelInProject("Save Kawaii Palette", Colors.name + " Palette", "asset", "Choose where to save the preset.");
                    if (!string.IsNullOrEmpty(file)) Run(() =>
                    {
                        if (AssetDatabase.LoadMainAssetAtPath(file) || File.Exists(file)) throw new InvalidOperationException("Choose an unused asset name.");
                        var preset = CreateInstance<KawaiiPalettePreset>();
                        preset.palette = draft;
                        AssetDatabase.CreateAsset(preset, file);
                        AssetDatabase.SaveAssets();
                        EditorGUIUtility.PingObject(preset);
                    }, "Palette preset saved.");
                }
            }
            var imported = (KawaiiPalettePreset)EditorGUILayout.ObjectField("Load palette preset", null, typeof(KawaiiPalettePreset), false);
            if (imported) SetDraft(imported.palette);
            if (!string.IsNullOrEmpty(message))
                EditorGUILayout.HelpBox(message, failed ? MessageType.Error : MessageType.Info);
        }

        void Run(Action action, string success)
        {
            try { action(); failed = false; message = success; }
            catch (Exception error) { failed = true; message = error.Message; }
        }

        void SetDraft(KawaiiPalette value)
        {
            draft = value;
            message = null;
            if (!EditorUtility.IsPersistent(Colors))
            {
                Undo.RecordObject(Colors, "Change Kawaii Palette");
                Colors.SetPalette(value);
                if (PrefabUtility.IsPartOfPrefabInstance(Colors))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(Colors);
            }
            SceneView.RepaintAll();
            Repaint();
        }

        void DrawPreviewSection()
        {
            EditorGUI.BeginChangeCheck();
            clipIndex = EditorGUILayout.Popup(new GUIContent("Animation"), clipIndex, clipLabels);
            if (EditorGUI.EndChangeCheck())
            {
                playbackStart = EditorApplication.timeSinceStartup;
                previewKeys = clipIndex == 0 ? null
                    : AnimationUtility.GetObjectReferenceCurve(clips[clipIndex - 1], EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"));
            }
            if (clipIndex > 0 && !clips[clipIndex - 1].isLooping && GUILayout.Button("Replay"))
                playbackStart = EditorApplication.timeSinceStartup;
            DrawPalettePreview(GUILayoutUtility.GetRect(1, 220, GUILayout.ExpandWidth(true)));
        }

        void AnimatePreview()
        {
            double now = EditorApplication.timeSinceStartup;
            if (!previewOpen || clipIndex == 0 || now < nextRepaint) return;
            var clip = clips[clipIndex - 1];
            if (!clip.isLooping && now - playbackStart > clip.length + .1) return;
            nextRepaint = now + 1.0 / 30;
            Repaint();
        }

        void DrawPalettePreview(Rect rect)
        {
            if (Event.current.type != EventType.Repaint || rect.width < 2) return;
            var source = Colors.GetComponent<SpriteRenderer>();
            if (!source || !source.sharedMaterial || !source.sprite) return;
            if (preview == null)
            {
                preview = new PreviewRenderUtility();
                var go = new GameObject("Kawaii Palette Preview") { hideFlags = HideFlags.HideAndDontSave };
                preview.AddSingleGO(go);
                previewSprite = go.AddComponent<SpriteRenderer>();
                properties = new MaterialPropertyBlock();
                preview.camera.orthographic = true;
                preview.camera.clearFlags = CameraClearFlags.Color;
                preview.camera.backgroundColor = new Color(.14f, .16f, .17f);
            }
            var sprite = PreviewFrame(source.sprite);
            previewSprite.sprite = sprite;
            previewSprite.sharedMaterial = source.sharedMaterial;
            previewSprite.flipX = source.flipX;
            previewSprite.color = source.color;
            draft.Write(properties);
            previewSprite.SetPropertyBlock(properties);
            var center = (sprite.rect.size * .5f - sprite.pivot) / sprite.pixelsPerUnit;
            preview.camera.transform.position = new Vector3(center.x * (source.flipX ? -1 : 1), center.y, -10);
            preview.camera.orthographicSize = Mathf.Max(sprite.rect.height, sprite.rect.width * rect.height / Mathf.Max(1, rect.width)) / (2 * sprite.pixelsPerUnit);
            preview.BeginPreview(rect, GUIStyle.none);
            preview.Render(true);
            preview.EndAndDrawPreview(rect);
        }

        Sprite PreviewFrame(Sprite fallback)
        {
            if (clipIndex == 0) return fallback;
            var clip = clips[clipIndex - 1];
            if (previewKeys == null || previewKeys.Length == 0 || clip.length <= 0) return fallback;
            float elapsed = (float)(EditorApplication.timeSinceStartup - playbackStart);
            float time = clip.isLooping ? elapsed % clip.length : Mathf.Min(elapsed, clip.length);
            for (int i = previewKeys.Length - 1; i >= 0; i--)
                if (previewKeys[i].time <= time && previewKeys[i].value is Sprite sprite) return sprite;
            return fallback;
        }
    }
}
