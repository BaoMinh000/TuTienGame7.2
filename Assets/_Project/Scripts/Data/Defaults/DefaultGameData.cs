using System.Collections.Generic;
using UnityEngine;

namespace TuTien
{
    /// <summary>Toàn bộ dữ liệu mặc định (bảng số liệu trong tài liệu thiết kế). Editor có thể lưu thành asset.</summary>
    public static partial class DefaultGameData
    {
        static T Make<T>(string name) where T : ScriptableObject
        {
            var o = ScriptableObject.CreateInstance<T>();
            o.name = name;
            return o;
        }

        public static GameDatabase CreateDatabase()
        {
            var db = ScriptableObject.CreateInstance<GameDatabase>();
            db.name = "GameDatabase";
            db.canhGioi = BuildCanhGioi();
            db.linhCan = BuildLinhCan();
            db.skills = BuildSkills();
            db.items = BuildItems();
            db.linhThu = BuildLinhThu();
            db.factions = BuildFactions();
            db.regions = BuildRegions();
            db.congPhap = BuildCongPhap();
            ApplyRegionResources(db);
            return db;
        }

    }
}
