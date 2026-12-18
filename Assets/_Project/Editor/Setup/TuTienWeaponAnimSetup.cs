using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TuTien.EditorTools
{
    /// <summary>Tạo Resources/WeaponAnims.asset từ pack Kevin Iglesias.</summary>
    [InitializeOnLoad]
    public static class TuTienWeaponAnimSetup
    {
        const string AssetPath = "Assets/_Project/Resources/WeaponAnims.asset";
        const string ClipRoot = "Assets/Kevin Iglesias/Human Animations/Animations";

        static TuTienWeaponAnimSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode && !File.Exists(AssetPath)) Build();
            };
        }

        [MenuItem("Tu Tien/7. Dựng lại animation vũ khí (GHI ĐÈ)")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(ClipRoot)) { Debug.LogWarning("[TuTien] Không thấy " + ClipRoot); return; }
            var list = new List<WeaponAnimSet.Entry>();
            foreach (var g in new[] { Gender.Nam, Gender.Nu })
            {
                string s = g == Gender.Nu ? "F" : "M";
                list.Add(E(KieuVuKhi.MotTay, g, s, "Attack1H01_R", "Attack1H01_L", "CombatIdle1H01"));
                list.Add(E(KieuVuKhi.HaiTay, g, s, "Attack2H01", null, "CombatIdle2H01"));
                list.Add(E(KieuVuKhi.TruongThuong, g, s, "AttackPolearm01", null, "CombatIdlePolearm01"));
                list.Add(E(KieuVuKhi.Khien, g, s, "AttackShield01", null, "CombatIdle01"));
                list.Add(E(KieuVuKhi.Nem, g, s, "ThrowWeapon01_R", null, "CombatIdle01"));
            }
            var set = AssetDatabase.LoadAssetAtPath<WeaponAnimSet>(AssetPath);
            if (set == null) { set = ScriptableObject.CreateInstance<WeaponAnimSet>(); AssetDatabase.CreateAsset(set, AssetPath); }
            set.entries = list.ToArray();
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            Debug.Log("[TuTien] Đã dựng " + AssetPath);
        }

        static WeaponAnimSet.Entry E(KieuVuKhi k, Gender g, string sex, string hit, string left, string idle)
        {
            return new WeaponAnimSet.Entry { kieu = k, gioiTinh = g, danh = Clip(sex, hit), danhTrai = left == null ? null : Clip(sex, left), thuThe = Clip(sex, idle) };
        }

        static AnimationClip Clip(string sex, string action)
        {
            var c = Load("Human" + sex + "@" + action) ?? Load("HumanM@" + action);
            if (c == null) Debug.LogWarning("[TuTien] Không tìm thấy clip " + action);
            return c;
        }

        static AnimationClip Load(string file)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { ClipRoot }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) != file) continue;
                return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
            }
            return null;
        }
    }
}
