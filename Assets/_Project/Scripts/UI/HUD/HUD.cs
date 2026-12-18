using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TuTien
{
    /// <summary>
    /// HUD + Hành trang + Môn phái + Xếp hạng + Đối thoại, vẽ bằng IMGUI để không cần dựng prefab.
    /// Có joystick ảo và nút hành động đa điểm chạm cho mobile. (Giai đoạn 6 sẽ thay bằng uGUI/UI Toolkit cổ phong.)
    /// </summary>
    public partial class HUD : MonoBehaviour
    {
        enum Panel { None, Inventory, Sect, Ranking, Talk, Debug, CongPhap, Quest, Territory, Shop, Creator, Stats, Map }

        class ActionButton { public Rect rect; public string label; public Action action; public Func<string> dynamicLabel; }

        float s = 1f, vw = 1280f; const float vh = 720f;
        Panel panel = Panel.None;
        GUIStyle label, small, btn, title, box, center;
        bool stylesReady;
        readonly List<ActionButton> actions = new List<ActionButton>();
        readonly List<Vector2> held = new List<Vector2>();
        readonly List<Vector2> began = new List<Vector2>();
        Vector2 stickCenter = new Vector2(130, vh - 130); float stickRadius = 80f; Vector2 stickKnob;
        Rect attackRect;
        int selectedSlot = -1; int tab;
        string sectInput = "Thanh Vân Môn";
        NPCController nearNpc, talkNpc, shopNpc; string talkMsg = "", shopMsg = "";
        float helpTimer = 20f;
        bool typing;
        Vector2 scroll;

        void Start()
        {
            // Chạy sau khi đã tải save: save cũ chưa chọn nhân vật cũng được hỏi một lần
            if (!GameManager.Instance.state.characterCreated) OpenCreator();
        }

        /// <summary>Bảng che màn hình thì không cho bấm xuyên xuống nút đánh/kỹ năng.</summary>
        bool Modal { get { return panel != Panel.None && panel != Panel.Talk; } }

        // ---------- Chặn bấm xuyên qua bảng ----------
        static HUD current;
        void Awake() { current = this; }

        /// <summary>Vùng màn hình (toạ độ GUI) của bảng đang mở. Rỗng = không có bảng.</summary>
        Rect PanelRect
        {
            get
            {
                switch (panel)
                {
                    case Panel.Inventory: return new Rect(vw / 2 - 400, 50, 800, 620);
                    case Panel.Sect:
                    case Panel.Ranking: return new Rect(vw / 2 - 330, 60, 660, 560);
                    case Panel.Talk: return new Rect(vw / 2 - 260, 90, 520, 480);
                    case Panel.Stats: return new Rect(vw / 2 - 360, 40, 720, 640);
                    case Panel.Debug:
                    case Panel.CongPhap:
                    case Panel.Quest:
                    case Panel.Territory:
                    case Panel.Map:
                    case Panel.Shop: return new Rect(vw / 2 - 330, 60, 660, 580);
                    default: return new Rect();
                }
            }
        }

        /// <summary>Con trỏ / ngón tay (toạ độ màn hình) có đang nằm trên bảng không. Camera dùng để không xoay / zoom.</summary>
        public static bool BlocksPointer(Vector2 screenPos)
        {
            return current != null && current.PanelRect.Contains(current.ToV(screenPos));
        }

        /// <summary>Nút nền: nếu bị bảng che thì không tạo nút, để cú bấm không lọt vào nó.</summary>
        bool HudButton(Rect r, string text)
        {
            return !PanelRect.Overlaps(r) && GUI.Button(r, text, btn);
        }

        // ---------- Update: input đa điểm chạm ----------
        void Update()
        {
            s = Screen.height / vh; vw = Screen.width / s;
            held.Clear(); began.Clear();
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i); var v = ToV(t.position);
                    if (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) held.Add(v);
                    if (t.phase == TouchPhase.Began) began.Add(v);
                }
            }
            else
            {
                if (Input.GetMouseButton(0)) held.Add(ToV(Input.mousePosition));
                if (Input.GetMouseButtonDown(0)) began.Add(ToV(Input.mousePosition));
            }
            if (creating) { actions.Clear(); return; }
            Rect cover = PanelRect;
            held.RemoveAll(p => cover.Contains(p));
            began.RemoveAll(p => cover.Contains(p));
            PlayerController.InputLocked = typing;
            BuildActions();

            // joystick
            PlayerController.StickInput = Vector2.zero; stickKnob = Vector2.zero;
            if (panel == Panel.None || panel == Panel.Talk)
            {
                foreach (var h in held)
                {
                    if ((h - stickCenter).magnitude < stickRadius * 1.8f && h.x < vw * 0.4f)
                    {
                        Vector2 d = h - stickCenter;
                        Vector2 n = Vector2.ClampMagnitude(d, stickRadius);
                        stickKnob = n;
                        if (n.magnitude > 12f) PlayerController.StickInput = new Vector2(n.x, -n.y) / stickRadius;
                        break;
                    }
                }
            }
            // nút
            PlayerController.AttackHeld = false;
            foreach (var h in held) if (attackRect.Contains(h)) PlayerController.AttackHeld = true;
            foreach (var b in began) foreach (var a in actions) if (a.rect.Contains(b)) a.action();

            // phím tắt (bỏ qua khi đang gõ chữ)
            if (Input.GetKeyDown(KeyCode.Escape)) { panel = Panel.None; typing = false; }
            if (typing) return;
            if (Input.GetKeyDown(KeyCode.I)) Toggle(Panel.Inventory);
            if (Input.GetKeyDown(KeyCode.P)) Toggle(Panel.Sect);
            if (Input.GetKeyDown(KeyCode.F)) Toggle(Panel.Ranking);
            if (Input.GetKeyDown(KeyCode.F1)) Toggle(Panel.Debug);
            if (Input.GetKeyDown(KeyCode.K)) Toggle(Panel.CongPhap);
            if (Input.GetKeyDown(KeyCode.J)) Toggle(Panel.Quest);
            if (Input.GetKeyDown(KeyCode.L)) Toggle(Panel.Territory);
            if (Input.GetKeyDown(KeyCode.N)) Toggle(Panel.Map);
            if (Input.GetKeyDown(KeyCode.G)) OpenTalk();
            helpTimer -= Time.deltaTime;

            // NPC ở gần
            var pl = PlayerController.Instance; nearNpc = null;
            if (pl != null)
            {
                float bd = 16f;
                foreach (var n in NPCController.All)
                {
                    if (n == null || !n.Combat.IsAlive || n.isHunter) continue;
                    float d = (n.transform.position - pl.transform.position).sqrMagnitude;
                    if (d < bd) { bd = d; nearNpc = n; }
                }
            }
        }

        Vector2 ToV(Vector2 p) { return new Vector2(p.x / s, (Screen.height - p.y) / s); }
        void Toggle(Panel p) { panel = panel == p ? Panel.None : p; }

        void OpenTalk()
        {
            if (nearNpc == null) return;
            talkNpc = nearNpc; panel = Panel.Talk;
            talkMsg = talkNpc.AffinityToPlayer > 30f ? "Đạo hữu, lại gặp nhau rồi!" : talkNpc.AffinityToPlayer < -30f ? "Ngươi còn dám đến gặp ta?" : "Đạo hữu có việc gì?";
            talkNpc.memory.Remember(NPCController.PlayerId, MemoryType.Talked, 1f);
        }

        void BuildActions()
        {
            actions.Clear();
            attackRect = new Rect(0, 0, 0, 0);
            var pl = PlayerController.Instance; if (pl == null || Modal) return;
            attackRect = new Rect(vw - 190, vh - 190, 120, 120);
            Add(new Rect(vw - 200, vh - 290, 80, 80), () => "Nhảy", pl.Jump);
            Add(new Rect(vw - 330, vh - 130, 90, 90), () => SkillLabel(pl, 1), () => pl.UseSkill(1));
            Add(new Rect(vw - 300, vh - 235, 90, 90), () => SkillLabel(pl, 2), () => pl.UseSkill(2));
            float x = vw - 105; float y = 70;
            Add(new Rect(x, y, 95, 40), () => pl.Progression.isCultivating ? "Dừng tu" : "Tu luyện", pl.ToggleCultivate); y += 45;
            Add(new Rect(x, y, 95, 40), () => "Đột phá", pl.Breakthrough); y += 45;
            Add(new Rect(x, y, 95, 40), () => "Cưỡi (M)", pl.ToggleMount); y += 45;
            Add(new Rect(x, y, 95, 40), () => "Khế ước", pl.TryTameNearest); y += 45;
            Add(new Rect(x, y, 95, 40), () => "Đan (H)", () => pl.Inventory.UseById("hoi_huyet_dan")); y += 45;
            if (nearNpc != null) { Add(new Rect(x, y, 95, 40), () => "Nói chuyện", OpenTalk); y += 45; }
            if (pl.Progression.IsAtPeak) { Add(new Rect(x, y, 95, 40), () => "PHI THĂNG", pl.Ascend); y += 45; }
            if (pl.Pet != null)
            {
                var pet = pl.Pet;
                Add(new Rect(8, 252, 90, 32), () => "Cho ăn", () => pet.Feed(pl.Inventory));
                Add(new Rect(102, 252, 90, 32), () => pet.CanEvolve ? "Tiến hóa!" : "Tiến hóa", () => pet.Evolve(pl.Inventory));
            }
            var bc = BiCanhSystem.Instance;
            if (bc.Active) Add(new Rect(x, y, 95, 40), () => "Rời Bí Cảnh", () => bc.Leave(false));
            else if (bc.NearPortal(pl.transform.position)) Add(new Rect(x, y, 95, 40), () => "Vào Bí Cảnh", () => bc.Enter());
        }

        void Add(Rect r, Func<string> lbl, Action a) { actions.Add(new ActionButton { rect = r, dynamicLabel = lbl, action = a }); }

        string SkillLabel(PlayerController pl, int i)
        {
            if (pl.Loadout == null || i >= pl.Loadout.Length) return "-";
            var sk = pl.Loadout[i]; float cd = pl.Combat.SkillCooldownRemaining(sk);
            return sk.tenSkill + (cd > 0 ? "\n" + cd.ToString("0.0") + "s" : "\n(" + sk.linhLucTieuHao + ")");
        }

        // ---------- Style ----------
        void InitStyles()
        {
            if (stylesReady) return;
            stylesReady = true;
            var f = Fx.DefaultFont;
            GUI.skin.font = f;
            label = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true, wordWrap = true, normal = { textColor = Color.white } };
            small = new GUIStyle(label) { fontSize = 13 };
            center = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
            title = new GUIStyle(label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.85f, 0.4f) } };
            btn = new GUIStyle(GUI.skin.button) { fontSize = 14, richText = true, wordWrap = true };
            box = new GUIStyle(GUI.skin.box);
            var tex = new Texture2D(1, 1); tex.SetPixel(0, 0, new Color(0.08f, 0.07f, 0.06f, 0.92f)); tex.Apply();
            box.normal.background = tex;
        }

        // ---------- OnGUI ----------
        void OnGUI()
        {
            var pl = PlayerController.Instance; if (pl == null) return;
            InitStyles();
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            if (creating) { DrawCreator(pl); return; }

            // màn hình chết / phi thăng phủ toàn bộ: đóng bảng để không bấm trúng nút bên dưới
            bool overlay = GameManager.Instance.playerDead || GameManager.Instance.showEnding;
            if (overlay) panel = Panel.None;

            DrawStatus(pl);
            if (!overlay) DrawTopBar();
            DrawLog();
            DrawControls(pl);
            if (!overlay) DrawMinimap(pl);
            DrawTribulation();
            if (helpTimer > 0) GUI.Label(new Rect(vw / 2 - 360, vh - 60, 720, 50), "WASD di chuyển · Space đánh · V nhảy · 1/2 kỹ năng · C tu luyện · B đột phá · T khế ước · M cưỡi · H đan · G nói chuyện · I túi đồ · P môn phái · F xếp hạng · N bản đồ · Tab camera · Q/E xoay · F1 debug", small);

            switch (panel)
            {
                case Panel.Inventory: DrawInventory(pl); break;
                case Panel.Sect: DrawSect(pl); break;
                case Panel.Ranking: DrawRanking(); break;
                case Panel.Talk: DrawTalk(pl); break;
                case Panel.Debug: DrawDebug(pl); break;
                case Panel.CongPhap: DrawCongPhap(pl); break;
                case Panel.Quest: DrawQuest(pl); break;
                case Panel.Territory: DrawTerritory(pl); break;
                case Panel.Shop: DrawShop(pl); break;
                case Panel.Stats: DrawStats(pl); break;
                case Panel.Map: DrawMap(pl); break;
            }
            if (Event.current.type == EventType.Repaint) typing = GUIUtility.keyboardControl != 0 && panel != Panel.None;
            if (panel == Panel.None) GUIUtility.keyboardControl = 0;
            if (GameManager.Instance.playerDead) DrawDeath();
            if (GameManager.Instance.showEnding) DrawEnding();
        }

    }
}
