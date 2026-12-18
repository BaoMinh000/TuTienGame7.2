using System;
using UnityEngine;

namespace TuTien
{
    public static partial class CharacterFactory
    {
        public static CharacterEntry ResolvePlayerLook(string characterId, Gender gender)
        {
            string genderStr = gender.ToString();

            // 1. Khớp theo playerRules nếu có characterId + gender khớp
            if (s_playerRules != null && s_playerRules.Length > 0 && !string.IsNullOrEmpty(characterId))
            {
                foreach (var rule in s_playerRules)
                {
                    if (rule.prefab == null) continue;
                    bool idMatch = string.Equals(rule.characterId, characterId, StringComparison.OrdinalIgnoreCase);
                    bool genderMatch = string.IsNullOrEmpty(rule.gender) ||
                                       string.Equals(rule.gender, genderStr, StringComparison.OrdinalIgnoreCase);
                    if (idMatch && genderMatch)
                    {
                        var entry = CharacterCatalog.EntryFor(rule.prefab, true, false);
                        entry.id = rule.characterId;
                        entry.gender = gender;
                        return entry;
                    }
                }
            }

            // 2. Nếu characterId khớp tên hoặc id tự sinh của một prefab trong s_playerPrefabs
            if (s_playerPrefabs != null && !string.IsNullOrEmpty(characterId))
            {
                foreach (var p in s_playerPrefabs)
                {
                    if (p == null) continue;
                    bool nameMatch = string.Equals(p.name, characterId, StringComparison.OrdinalIgnoreCase);
                    bool autoIdMatch = string.Equals(p.name + "_player", characterId, StringComparison.OrdinalIgnoreCase) ||
                                       string.Equals(p.name + "_npc", characterId, StringComparison.OrdinalIgnoreCase);
                    if (nameMatch || autoIdMatch)
                    {
                        var entry = CharacterCatalog.EntryFor(p, true, false);
                        entry.id = characterId;
                        return entry;
                    }
                }
            }

            // 3. Tìm trong CharacterCatalog nhưng ưu tiên entry không phải NPC (!e.npc)
            if (CharacterCatalog.Active != null)
            {
                var nonNpc = CharacterCatalog.Active.entries.Find(e =>
                    e != null && e.prefab != null && e.playable && !e.npc && e.id == characterId);
                if (nonNpc != null) return nonNpc;

                var resolved = CharacterCatalog.Active.Resolve(characterId, gender);
                if (resolved != null && !resolved.npc) return resolved;
            }

            // 4. Khớp theo gender trong s_playerRules nếu chưa có characterId cụ thể
            if (s_playerRules != null && s_playerRules.Length > 0)
            {
                foreach (var rule in s_playerRules)
                {
                    if (rule.prefab == null) continue;
                    bool genderMatch = string.IsNullOrEmpty(rule.gender) ||
                                       string.Equals(rule.gender, genderStr, StringComparison.OrdinalIgnoreCase);
                    if (genderMatch)
                    {
                        var entry = CharacterCatalog.EntryFor(rule.prefab, true, false);
                        if (!string.IsNullOrEmpty(rule.characterId)) entry.id = rule.characterId;
                        entry.gender = gender;
                        return entry;
                    }
                }
            }

            // 5. Dự phòng lấy prefab đầu tiên khớp giới tính trong s_playerPrefabs, rồi mới tới prefab đầu tiên
            if (s_playerPrefabs != null)
            {
                foreach (var p in s_playerPrefabs)
                {
                    if (p == null) continue;
                    if (CharacterCatalog.GuessGender(p.name) == gender)
                        return CharacterCatalog.EntryFor(p, true, false);
                }
            }

            var fallback = PickRandom(s_playerPrefabs);
            return fallback != null ? CharacterCatalog.EntryFor(fallback, true, false) : null;
        }

        public static GameObject CreatePlayer(Vector3 position, string playerName, LinhCanData linhCan, CharacterEntry look)
        {
            // Object logic pivot ở chân; model là object con nên đổi nhân vật không mất dữ liệu
            var go = new GameObject(string.IsNullOrEmpty(playerName) ? "Player" : playerName);
            go.transform.position = Ground.Snap(position);
            position = go.transform.position;

            if (!go.TryGetComponent<CharacterStats>(out _)) go.AddComponent<CharacterStats>();
            if (!go.TryGetComponent<HealthSystem>(out var hp)) hp = go.AddComponent<HealthSystem>();

            var lc = go.TryGetComponent<CharacterLinhCan>(out var existingLc)
                ? existingLc
                : go.AddComponent<CharacterLinhCan>();

            var prog = go.TryGetComponent<CharacterProgression>(out var existingProg)
                ? existingProg
                : go.AddComponent<CharacterProgression>();

            var congPhap = go.TryGetComponent<CongPhapSystem>(out var existingCp)
                ? existingCp
                : go.AddComponent<CongPhapSystem>();

            var combat = go.TryGetComponent<CharacterCombat>(out var existingCombat)
                ? existingCombat
                : go.AddComponent<CharacterCombat>();
            combat.team = Team.Player;
            combat.displayName = playerName;

            if (!go.TryGetComponent<Inventory>(out _)) go.AddComponent<Inventory>();
            go.AddComponent<EquipmentVisual>();
            go.AddComponent<CharacterAnimationController>();
            var controller = go.AddComponent<PlayerController>();

            lc.Assign(linhCan);
            prog.Init(GameDatabase.Instance.canhGioi, 0);
            congPhap.ResetLearned();
            hp.FillAll();

            // Vòng hào quang theo linh căn (đặt sát chân, không va chạm vật lý)
            var aura = Fx.Prim(
                PrimitiveType.Cylinder,
                linhCan != null ? linhCan.mau : Color.white,
                position,
                new Vector3(1.8f, 0.02f, 1.8f),
                go.transform
            );
            if (aura != null)
            {
                aura.name = "AuraRing";
                foreach (var col in aura.GetComponentsInChildren<Collider>())
                {
                    UnityEngine.Object.Destroy(col);
                }
                aura.transform.localPosition = new Vector3(0f, 0.03f, 0f);
                aura.transform.localRotation = Quaternion.identity;
            }

            Fx.MakeLabel(playerName, go.transform, new Vector3(0, 2.15f, 0), Color.white);
            controller.SetAppearance(look);

            return go;
        }
    }
}
