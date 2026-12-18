using UnityEditor;
using UnityEngine;

namespace TuTien.EditorTools
{
    /// <summary>
    /// Menu "Tu Tien/6": gán lại model trang bị cho ItemData (hữu ích sau khi chạy mục 2 làm mất cấu hình).
    /// Áo/Quần/Giày/Mũ lấy từ bộ SM_Ranger (đúng mảnh), kiếm dùng Sword_01.
    /// </summary>
    public static class TuTienEquipmentSetup
    {
        const string RangerM = "Assets/JC_StylizedModularCharacters/Prefabs/SM_Ranger_Male.prefab";
        const string RangerF = "Assets/JC_StylizedModularCharacters/Prefabs/SM_Ranger_Female.prefab";
        const string Sword = "Assets/_Project/Prefabs/Trang Bi/Sword_01.prefab";

        [MenuItem("Tu Tien/6. Gán model trang bị (Ranger + kiếm)")]
        public static void AssignModels()
        {
            var m = AssetDatabase.LoadAssetAtPath<GameObject>(RangerM);
            var f = AssetDatabase.LoadAssetAtPath<GameObject>(RangerF);
            var sw = AssetDatabase.LoadAssetAtPath<GameObject>(Sword);
            if (m == null) { Debug.LogError("[TuTien] Không thấy " + RangerM); return; }

            int n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:ItemData"))
            {
                var it = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
                if (it == null) continue;
                switch (it.id)
                {
                    case "ao_vai":   Wear(it, m, f, "SM_Ranger_Male_Shirt_01"); break;
                    case "quan_vai": Wear(it, m, f, "SM_Ranger_Male_Pants_01"); break;
                    case "giay_co":  Wear(it, m, f, "SM_Ranger_Male_Shoes_01"); break;
                    case "mu_vai":   Wear(it, m, f, "SM_Ranger_Male_Accessories_02"); break;
                    case "ao_choang": Wear(it, m, f, "SM_Ranger_Male_Accessories_01"); break;
                    case "ba_lo":    Wear(it, m, f, "SM_Ranger_Male_Accessories_04"); break;
                    case "doan_kiem": { var dg = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Trang Bi/Dagger_01.prefab"); if (dg != null) it.model = dg; } break;
                    case "bua_sat": { var hm = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Trang Bi/Hammer_01.prefab"); if (hm != null) it.model = hm; } break;
                    case "kiem_sat": if (sw != null) { it.model = sw; it.tintStrength = 0f; } break;
                    case "kiem_linh": if (sw != null) { it.model = sw; it.tintStrength = 0.6f; } break;
                    default: continue;
                }
                EditorUtility.SetDirty(it);
                n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[TuTien] Đã gán model cho " + n + " trang bị.");
        }

        static void Wear(ItemData it, GameObject male, GameObject female, string part)
        {
            it.model = male;
            it.modelNu = female;
            it.modelParts = new[] { part };
        }
    }
}
