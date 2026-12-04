using System;
using System.Collections.Generic;
using iiMenu.CanvasMenuUI.Classes;
using iiMenu.CanvasMenuUI.Settings;
using UnityEngine;
using UnityEngine.XR;
using iiMenu.CanvasMenuUI.Input;

namespace Onyx.CanvasMenuUI.Main
{
    public sealed class Menu : MonoBehaviour
    {
        public static Menu Instance { get; private set; }

        public static int _currentCategory;
        public static int currentCategory
        {
            get => _currentCategory;
            set
            {
                _currentCategory = value;
                Instance?.RebuildModsCategory();
                Instance?.RebuildSidebar();
            }
        }

        public static bool rightHanded = true;
        public static bool disableNotifications;
        public static bool fpsCounter;
        public static bool disconnectButton;

        public Plugin plugin;
        public bool IsOpen { get; private set; }
        public Font _font;
        Font _sidebarIconFont;

        float _btnCd = 0f;
        bool _spawned = false;
        Vector3 _spawnPos;

        const float W = 0.93f;
        const float H = 0.54f;
        const float D = 0.010f;
        const float DIST = 0.55f;
        const float VOFF = 0.00f;
        const float TBH = 0.054f;
        const float RH = 0.062f;
        const float RG = 0.005f;

        const float TS_TITLE = 0.0018f; const float TS_SUB = 0.0010f;
        const float TS_ROW = 0.0015f; const float TS_DESC = 0.0009f;
        const float TS_BTN = 0.0011f;

        struct ThemePreset
        {
            public string name;
            public Color bg, sb, bar, row, acc, txt, sub, on_c, off_c, red, grn, dark;
            public ThemePreset(string n,
                Color bg, Color sb, Color bar, Color row, Color acc, Color txt,
                Color sub, Color on_c, Color off_c, Color red, Color grn, Color dark)
            {
                this.name = n; this.bg = bg; this.sb = sb; this.bar = bar; this.row = row;
                this.acc = acc; this.txt = txt; this.sub = sub; this.on_c = on_c;
                this.off_c = off_c; this.red = red; this.grn = grn; this.dark = dark;
            }
        }

        static readonly ThemePreset[] THEMES = new ThemePreset[]
        {
            new ThemePreset("iiMenu.CanvasMenuUI",
                new Color(0.03f,0.04f,0.09f,1), new Color(0.02f,0.03f,0.07f,1),
                new Color(0.05f,0.06f,0.12f,1), new Color(0.10f,0.11f,0.18f,1),
                new Color(0.62f,0.72f,0.96f,1), new Color(0.93f,0.94f,0.98f,1),
                new Color(0.45f,0.48f,0.60f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.12f,0.14f,0.22f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.20f,0.85f,0.55f,1), new Color(0.01f,0.02f,0.05f,1)),
            new ThemePreset("Dark",
                new Color(0.08f,0.08f,0.09f,1), new Color(0.05f,0.05f,0.06f,1),
                new Color(0.09f,0.09f,0.11f,1), new Color(0.12f,0.12f,0.14f,1),
                new Color(0.26f,0.52f,0.98f,1), new Color(0.95f,0.95f,0.97f,1),
                new Color(0.42f,0.44f,0.52f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.13f,0.15f,0.19f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.14f,0.68f,0.38f,1), new Color(0.02f,0.02f,0.02f,1)),
            new ThemePreset("Purple",
                new Color(0.08f,0.05f,0.12f,1), new Color(0.06f,0.03f,0.10f,1),
                new Color(0.12f,0.07f,0.18f,1), new Color(0.16f,0.10f,0.22f,1),
                new Color(0.72f,0.40f,1.00f,1), new Color(0.96f,0.94f,0.99f,1),
                new Color(0.52f,0.42f,0.62f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.18f,0.12f,0.26f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.14f,0.68f,0.38f,1), new Color(0.02f,0.01f,0.03f,1)),
            new ThemePreset("Blue",
                new Color(0.04f,0.07f,0.14f,1), new Color(0.03f,0.05f,0.11f,1),
                new Color(0.06f,0.10f,0.18f,1), new Color(0.09f,0.13f,0.22f,1),
                new Color(0.20f,0.60f,1.00f,1), new Color(0.92f,0.96f,1.00f,1),
                new Color(0.38f,0.48f,0.62f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.08f,0.12f,0.22f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.14f,0.68f,0.38f,1), new Color(0.01f,0.02f,0.04f,1)),
            new ThemePreset("Green",
                new Color(0.04f,0.10f,0.06f,1), new Color(0.03f,0.07f,0.04f,1),
                new Color(0.06f,0.14f,0.08f,1), new Color(0.09f,0.18f,0.11f,1),
                new Color(0.20f,0.90f,0.40f,1), new Color(0.90f,0.98f,0.92f,1),
                new Color(0.38f,0.56f,0.42f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.06f,0.16f,0.08f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.20f,0.90f,0.40f,1), new Color(0.01f,0.03f,0.01f,1)),
            new ThemePreset("Red",
                new Color(0.12f,0.04f,0.04f,1), new Color(0.09f,0.03f,0.03f,1),
                new Color(0.16f,0.06f,0.06f,1), new Color(0.20f,0.08f,0.08f,1),
                new Color(1.00f,0.28f,0.28f,1), new Color(1.00f,0.94f,0.94f,1),
                new Color(0.60f,0.40f,0.40f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.22f,0.08f,0.08f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.14f,0.68f,0.38f,1), new Color(0.03f,0.01f,0.01f,1)),
            new ThemePreset("Teal",
                new Color(0.04f,0.10f,0.10f,1), new Color(0.03f,0.07f,0.07f,1),
                new Color(0.06f,0.14f,0.14f,1), new Color(0.09f,0.18f,0.18f,1),
                new Color(0.10f,0.88f,0.82f,1), new Color(0.90f,0.98f,0.98f,1),
                new Color(0.36f,0.54f,0.54f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.06f,0.16f,0.16f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.10f,0.88f,0.82f,1), new Color(0.01f,0.03f,0.03f,1)),
            new ThemePreset("Orange",
                new Color(0.12f,0.07f,0.02f,1), new Color(0.09f,0.05f,0.01f,1),
                new Color(0.16f,0.10f,0.03f,1), new Color(0.20f,0.13f,0.04f,1),
                new Color(1.00f,0.55f,0.10f,1), new Color(1.00f,0.96f,0.88f,1),
                new Color(0.60f,0.48f,0.32f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.22f,0.14f,0.04f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(1.00f,0.55f,0.10f,1), new Color(0.03f,0.02f,0.01f,1)),
            new ThemePreset("Pink",
                new Color(0.12f,0.05f,0.10f,1), new Color(0.09f,0.04f,0.08f,1),
                new Color(0.16f,0.07f,0.14f,1), new Color(0.20f,0.09f,0.18f,1),
                new Color(1.00f,0.42f,0.72f,1), new Color(1.00f,0.92f,0.96f,1),
                new Color(0.62f,0.40f,0.54f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.22f,0.08f,0.18f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(1.00f,0.42f,0.72f,1), new Color(0.03f,0.01f,0.02f,1)),
            new ThemePreset("Void",
                new Color(0.04f,0.04f,0.06f,1), new Color(0.02f,0.02f,0.04f,1),
                new Color(0.06f,0.06f,0.09f,1), new Color(0.08f,0.08f,0.12f,1),
                new Color(0.55f,0.55f,0.70f,1), new Color(0.88f,0.88f,0.94f,1),
                new Color(0.34f,0.34f,0.44f,1), new Color(0.14f,0.68f,0.38f,1),
                new Color(0.10f,0.10f,0.16f,1), new Color(0.82f,0.22f,0.26f,1),
                new Color(0.14f,0.68f,0.38f,1), new Color(0.01f,0.01f,0.02f,1)),
        };

        int _themeIdx = 0;

        Material _mBG, _mSB, _mBAR, _mROW, _mACC, _mOn, _mOff, _mRed, _mGrn, _mDark, _mPAGER;

        readonly Dictionary<MenuButton, float> _rowSlideT = new Dictionary<MenuButton, float>();
        readonly Dictionary<MenuButton, Vector3> _rowBasePos = new Dictionary<MenuButton, Vector3>();
        const float RowSlideOffset = 0.10f;
        const float RowSlideSpeed = 10f;
        const float RowSlideCascade = 0.06f;
        const float MenuLaserOpenThreshold = 0.02f;
        const float XrPressThreshold = 0.75f;
        const float SidebarWidth = 0.152f;
        const float SidebarRowH = 0.054f;
        const float SidebarRowGap = 0.0035f;
        const int SidebarPageSize = 6;
        const int ModsPageSize = 6;
        const float ModsPagerHeight = 0.040f;

        float _springVel = 0f;
        float _springPos = 0f;
        const float SpringStiffness = 280f;
        const float SpringDamping = 22f;

        readonly Dictionary<MenuButton, float> _pressFlashT = new Dictionary<MenuButton, float>();
        readonly List<MenuButton> _keyScratch = new List<MenuButton>();

        AudioSource _audio;

        readonly List<MenuButton> _btns = new List<MenuButton>();
        readonly List<MenuButton> _modDynamicBtns = new List<MenuButton>();
        readonly Dictionary<int, bool> _modToggleState = new Dictionary<int, bool>();

        Transform _modsContentRoot;
        Transform _sidebarListRoot;
        Transform _sidebarPagerRoot;
        readonly List<MenuButton> _sidebarNavBtns = new List<MenuButton>();
        MenuButton _sidebarPrev;
        MenuButton _sidebarNext;
        int _sidebarPage;
        int _sidebarPageCount = 1;
        int _modsPage;
        static bool pagerLogged;
        readonly List<MenuButton> _modsPagerBtns = new List<MenuButton>();
        Transform _modsPagerRoot;
        int _modsPageCount = 1;
        TextMesh _modsPageLabel;
        float _sidebarNavInnerW;
        Renderer _logoRend;

        GameObject _root;
        Collider _lH, _rH;

        LineRenderer _laserL;
        LineRenderer _laserR;
        Transform _lHandTx;
        Transform _rHandTx;
        GameObject _dotL;
        GameObject _dotR;
        Material _laserMat;
        Material _dotMat;

        Quaternion _targetRot;

        float _menuDisplayScale;

        MenuButton _laserHoveredL;
        MenuButton _laserHoveredR;
        bool _laserResolveDebugOnce;
        bool _prevTrigL;
        bool _prevTrigR;
        float _prevGorillaL;
        float _prevGorillaR;

        GameObject _homePanelRoot;

        GameObject _disconnectTopRootMenu;

        void Awake()
        {
            Instance = this;
            BuildMats();
            BuildMenu();
            if (_root) _root.SetActive(false);
            _targetRot = Quaternion.identity;
            _springPos = 0f;
            _springVel = 0f;

            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;
            _audio.volume = 0.5f;
        }
        void Start()
        {
            TryHands();
            BuildLasers();
            EnsureSidebarIconFont();
            if (LogoCache.TryGetCached(out Texture2D warmLogo))
                ApplyLogoTexture(warmLogo);
            StartCoroutine(LogoCache.EnsureTexture(t => ApplyLogoTexture(t)));
            if (plugin != null)
                StartCoroutine(DiscordAvatarCache.FetchToCache(plugin));
        }
        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (_root) Destroy(_root);
            if (_laserL) Destroy(_laserL.gameObject);
            if (_laserR) Destroy(_laserR.gameObject);
            if (_dotL) Destroy(_dotL);
            if (_dotR) Destroy(_dotR);
        }

        void Update()
        {

            float dt = Time.deltaTime;

            float springTarget = IsOpen ? 1f : 0f;
            float springForce = (springTarget - _springPos) * SpringStiffness
                                - _springVel * SpringDamping;
            _springVel += springForce * dt;
            _springPos = Mathf.Clamp01(_springPos + _springVel * dt);

            float displayScale = _springPos < 0.001f ? 0f : _springPos;
            _menuDisplayScale = displayScale;

            if (_root != null)
            {
                bool vis = displayScale > 0.005f;
                if (_root.activeSelf != vis) _root.SetActive(vis);
                if (vis)
                {
                    float sx = Mathf.Clamp01(displayScale * 1.05f);
                    float sy = Mathf.Clamp01(displayScale * 0.95f);
                    _root.transform.localScale = new Vector3(sx, sy, displayScale);
                }
            }

            if (displayScale < 0.005f)
            {
                HideLasers();
                if (_disconnectTopRootMenu != null) _disconnectTopRootMenu.SetActive(false);
                return;
            }

            if (_disconnectTopRootMenu != null)
                _disconnectTopRootMenu.SetActive(disconnectButton);

            var cam = Onyx.Menu.Main.TPC != null ? iiMenu.Menu.Main.TPC : Camera.main;
            if (cam != null && _root != null && !_spawned)
            {
                Vector3 flatFwd = new Vector3(
                    cam.transform.forward.x, 0f, cam.transform.forward.z).normalized;
                if (flatFwd.sqrMagnitude < 0.001f) flatFwd = Vector3.forward;

                _spawnPos = cam.transform.position + flatFwd * DIST + Vector3.up * VOFF;
                Vector3 toPlayer = cam.transform.position - _spawnPos;
                toPlayer.y = 0f;

                _root.transform.position = _spawnPos;
                if (toPlayer.sqrMagnitude > 0.001f)
                    _root.transform.rotation = Quaternion.LookRotation(
                        -toPlayer.normalized, Vector3.up);

                if (!UnityEngine.XR.XRSettings.isDeviceActive)
                    _root.transform.SetParent(cam.transform, true);
                else
                    _root.transform.SetParent(null, true);

                Physics.SyncTransforms();
                _spawned = true;
            }

            try { UpdateRowSlides(dt); }
            catch (Exception e) { Debug.LogError("[ii Reborn] UpdateRowSlides: " + e); }

            try { UpdatePressFlash(dt); }
            catch (Exception e) { Debug.LogError("[ii Reborn] UpdatePressFlash: " + e); }

            try { TryHands(); }
            catch (Exception e) { Debug.LogError("[ii Reborn] TryHands: " + e); }

            var ms = UnityEngine.InputSystem.Mouse.current;
            if (ms != null && ms.leftButton.wasPressedThisFrame) Click();

            try { UpdateLaser(_lHandTx, _laserL, _dotL, true); }
            catch (Exception e) { Debug.LogError("[ii Reborn] UpdateLaserL: " + e); }

            try { UpdateLaser(_rHandTx, _laserR, _dotR, false); }
            catch (Exception e) { Debug.LogError("[ii Reborn] UpdateLaserR: " + e); }

            try { CheckControllerTrigger(); }
            catch (Exception e) { Debug.LogError("[ii Reborn] CheckControllerTrigger: " + e); }

            try { RefreshToggles(); }
            catch (Exception e) { Debug.LogError("[ii Reborn] RefreshToggles: " + e); }
        }

        void LateUpdate()
        {
            Buttons.ExecuteEnabledMethods();
        }

        public void SetOpen(bool open)
        {

            bool wasOpen = IsOpen;
            IsOpen = open;

            if (open)
            {
                _spawned = false;
                _modsPage = 0;
                RebuildModsCategory();
                RebuildSidebar();
                PlaySound(SoundId.MenuOpen);
                KickRowSlide();
            }
            else if (wasOpen)
            {
                PlaySound(SoundId.MenuClose);
            }
        }
        public bool IsHandCollider(Collider c) => c != null && (c == _lH || c == _rH);

        public int ActiveTab => 0;

        public void Press(MenuButton btn)
        {
            if (Time.time < _btnCd) return;
            _btnCd = Time.time + 0.18f;

            _pressFlashT[btn] = 1f;

            PlaySound(btn.isOn != null ? SoundId.ToggleClick : SoundId.ButtonClick);
            btn.onPress?.Invoke();

            if (iiMenu.Menu.Main.isSearching && !btn.isSearchUi)
                iiMenu.Menu.Main.Toggle("Search", true);
        }

        public void SelectThemeByIndex(int idx)
        {
            if (idx < 0 || idx >= THEMES.Length) return;
            SelectTheme(idx);
        }

        void ApplyLogoTexture(Texture2D tex)
        {
            if (tex == null || _logoRend == null) return;
            Shader sh = Shader.Find("Sprites/Default")
                ?? Shader.Find("Unlit/Transparent")
                ?? Shader.Find("Unlit/Texture")
                ?? _logoRend.material.shader;
            Material m = new Material(sh);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
            else m.mainTexture = tex;
            if (m.HasProperty("_Color")) m.color = Color.white;
            _logoRend.material = m;
        }

        void ApplySidebarLogoTexture(Renderer iconR, Texture2D tex)
        {
            if (iconR == null || tex == null) return;
            Shader sh = Shader.Find("Sprites/Default")
                ?? Shader.Find("Unlit/Transparent")
                ?? Shader.Find("Unlit/Texture")
                ?? iconR.material.shader;
            var m = new Material(sh);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
            else m.mainTexture = tex;
            if (m.HasProperty("_Color")) m.color = Color.white;
            iconR.material = m;
        }

        /// <summary>Font Awesome 6 Free Solid (OS install) or Resources/iiMenu.CanvasMenuUIIconFont.ttf (user-supplied, OFL).</summary>
        Font EnsureSidebarIconFont()
        {
            if (_sidebarIconFont != null) return _sidebarIconFont;
            string[] tryNames =
            {
                "Font Awesome 6 Free Solid",
                "Font Awesome 6 Free",
                "Font Awesome 5 Free Solid",
                "Font Awesome 5 Free",
            };
            foreach (var n in tryNames)
            {
                _sidebarIconFont = Font.CreateDynamicFontFromOSFont(n, 32);
                if (_sidebarIconFont != null) return _sidebarIconFont;
            }
            _sidebarIconFont = Resources.Load<Font>("iiMenu.CanvasMenuUIIconFont");
            return _sidebarIconFont;
        }

        void ApplyModRowThemeColors(Transform anc, ThemePreset t)
        {
            if (anc == null) return;
            var bg = anc.Find("Bg")?.GetComponent<Renderer>();
            if (bg != null) bg.material.color = t.row;
            var bar = anc.Find("Bar")?.GetComponent<Renderer>();
            if (bar != null)
                bar.material.color = new Color(t.acc.r, t.acc.g, t.acc.b, 1f);
            var tTm = anc.Find("T")?.GetComponent<TextMesh>();
            if (tTm != null) tTm.color = t.txt;
            var dTm = anc.Find("D")?.GetComponent<TextMesh>();
            if (dTm != null) dTm.color = t.sub;
            var hi = anc.Find("EdgeHi")?.GetComponent<Renderer>();
            if (hi != null) hi.material.color = Color.Lerp(t.row, t.bar, 0.55f);
            var lo = anc.Find("EdgeLo")?.GetComponent<Renderer>();
            if (lo != null) lo.material.color = t.dark;
        }

        void RefreshModsContentThemeColors(int themeIndex)
        {
            if (_modsContentRoot == null || _currentCategory == 0) return;
            var t = THEMES[themeIndex];
            foreach (var b in _modDynamicBtns)
            {
                if (b.go != null) ApplyModRowThemeColors(b.go.transform, t);
            }
            var mThemeTr = _modsContentRoot.Find("mTheme");
            if (mThemeTr != null) ApplyModRowThemeColors(mThemeTr, t);
        }

        Color SidebarCategoryIconColor(SidebarCategoryIcon k)
        {
            var acc = THEMES[_themeIdx].acc;
            switch (k)
            {
                case SidebarCategoryIcon.Settings:
                    return new Color(
                        Mathf.Clamp01(acc.r * 1.05f),
                        Mathf.Clamp01(acc.g * 1.0f),
                        Mathf.Clamp01(acc.b * 1.12f), 0.9f);
                case SidebarCategoryIcon.Room:
                    return new Color(0.48f, 0.74f, 1f, 0.9f);
                case SidebarCategoryIcon.Movement:
                    return new Color(0.52f, 0.95f, 0.62f, 0.9f);
                case SidebarCategoryIcon.Safety:
                    return new Color(1f, 0.68f, 0.42f, 0.9f);
                default:
                    return new Color(acc.r, acc.g, acc.b, 0.9f);
            }
        }

        static int ModToggleKey(int cat, int i) => cat * 1000 + i;

        void BuildMats()
        {
            Shader sh = Shader.Find("Unlit/Color") ?? Shader.Find("GUI/Text Shader");
            _mPAGER = new Material(sh) { color = Color.Lerp(THEMES[0].row, THEMES[0].acc, 0.26f) };
            _mBG = new Material(sh); _mSB = new Material(sh);
            _mBAR = new Material(sh); _mROW = new Material(sh);
            _mACC = new Material(sh); _mOn = new Material(sh);
            _mOff = new Material(sh); _mRed = new Material(sh);
            _mGrn = new Material(sh); _mDark = new Material(sh);
            ApplyTheme(THEMES[_themeIdx]);

            _font = Font.CreateDynamicFontFromOSFont("Segoe UI", 28)
               ?? Font.CreateDynamicFontFromOSFont("Arial", 28)
               ?? Font.CreateDynamicFontFromOSFont("Helvetica", 28);
            if (_font?.material?.mainTexture != null)
                _font.material.mainTexture.filterMode = FilterMode.Trilinear;
        }

        void ApplyTheme(ThemePreset p)
        {
            Shader sh = Shader.Find("Unlit/Color") ?? Shader.Find("GUI/Text Shader");
            void S(Material m, Color col) { if (m != null) m.color = col; }
            S(_mBG, p.bg); S(_mSB, p.sb); S(_mBAR, p.bar); S(_mROW, p.row);
            S(_mACC, p.acc); S(_mOn, p.on_c); S(_mOff, p.off_c);
            S(_mRed, p.red); S(_mGrn, p.grn); S(_mDark, p.dark);
            S(_mPAGER, Color.Lerp(p.row, p.acc, 0.26f));
        }

        void BuildMenu()
        {
            _root = new GameObject("iiRebornMenu");
            _root.transform.SetParent(null, false);
            DontDestroyOnLoad(_root);
            float bgF = -D * 0.5f;

            float cr = 0.024f;
            Cube(_root.transform, "BG", Vector3.zero, new Vector3(W, H, D), _mBG);
            float cx = W * 0.5f - cr;
            float cy = H * 0.5f - cr;
            foreach (var cp in new[] {
                new Vector3(-cx, -cy, -0.001f), new Vector3(cx, -cy, -0.001f),
                new Vector3(-cx,  cy, -0.001f), new Vector3(cx,  cy, -0.001f) })
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(g.GetComponent<Collider>());
                g.name = "CC";
                g.transform.SetParent(_root.transform, false);
                g.transform.localPosition = cp;
                g.transform.localScale = new Vector3(cr * 2f, cr * 2f, D);
                g.GetComponent<Renderer>().material = _mBG;
            }

            float tbW = W - 0.008f;
            float tbY = H * 0.5f - TBH * 0.5f - 0.002f;
            float tbZ = bgF - 0.002f;

            _disconnectTopRootMenu = Anchor(_root.transform, "DisconnectTop",
                new Vector3(0f, H * 0.5f + 0.038f, bgF - 0.003f));
            float discW = 0.24f, discH = 0.034f;
            var disBtnGo = HBtn(_disconnectTopRootMenu.transform, "DisTop", 0f, 0f, discW, discH,
                "Disconnect", _mRed, TS_BTN * 1.08f);
            disBtnGo.onPress = () =>
            {
                try { NetworkSystem.Instance.ReturnToSinglePlayer(); }
                catch { }
            };
            _btns.Add(disBtnGo);
            _disconnectTopRootMenu.SetActive(disconnectButton);

            var tbAnc = Anchor(_root.transform, "TBanc", new Vector3(0f, tbY, tbZ));
            Cube(tbAnc.transform, "Bg", Vector3.zero, new Vector3(tbW, TBH, 0.003f), _mBAR);
            Cube(tbAnc.transform, "Sep", new Vector3(0f, -TBH * 0.5f, -0.001f),
                 new Vector3(tbW, 0.001f, 0.001f), _mDark);

            float tbHalf = TBH * 0.5f;
            float logoS = TBH * 0.72f;
            var logoGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(logoGo.GetComponent<Collider>());
            logoGo.name = "Logo";
            logoGo.transform.SetParent(tbAnc.transform, false);
            logoGo.transform.localPosition = new Vector3(-tbW * 0.46f, 0f, -0.005f);
            logoGo.transform.localRotation = Quaternion.identity;
            logoGo.transform.localScale = new Vector3(logoS, logoS, 1f);
            var logoSh = Shader.Find("Sprites/Default")
                ?? Shader.Find("Unlit/Transparent")
                ?? Shader.Find("Unlit/Texture")
                ?? Shader.Find("Unlit/Color");
            var logoMat = new Material(logoSh);
            if (logoMat.HasProperty("_Color")) logoMat.color = Color.white;
            logoGo.GetComponent<Renderer>().material = logoMat;
            _logoRend = logoGo.GetComponent<Renderer>();

            RoundDot(tbAnc.transform, "Dot", new Vector3(-tbW * 0.38f, 0f, -0.003f), 0.010f, _mACC);

            TM(tbAnc.transform, "Title", PluginInfo.Name + "   v" + PluginInfo.Version,
               new Vector3(-tbW * 0.34f, tbHalf * 0.30f, -0.004f), TS_TITLE, THEMES[_themeIdx].txt, TextAnchor.MiddleLeft);
            TM(tbAnc.transform, "Sub", "ii reborn",
               new Vector3(-tbW * 0.34f, -tbHalf * 0.36f, -0.004f), TS_SUB, THEMES[_themeIdx].sub, TextAnchor.MiddleLeft);

            float bH = TBH * 0.45f, bPad = 0.004f, bRX = tbW * 0.5f - bPad;
            float bWX = bH * 1.1f;
            var bX = HBtn(tbAnc.transform, "X", bRX - bWX * 0.5f, 0f, bWX, bH, "✕", _mPAGER, TS_BTN * 1.2f);
            bX.tab = -1; bX.onPress = () => SetOpen(false); _btns.Add(bX);

            float cpTop = tbY - TBH * 0.5f - 0.003f, cpBot = -H * 0.5f + 0.005f;
            float cpH = cpTop - cpBot, cpCY = (cpTop + cpBot) * 0.5f;
            float cpZ = bgF - 0.004f;
            var cpAnc = Anchor(_root.transform, "CP", new Vector3(0f, cpCY, cpZ));

            float colGap = 0.007f;
            float mainW = tbW - SidebarWidth - colGap;
            _sidebarNavInnerW = SidebarWidth - 0.014f;
            float sbX = -tbW * 0.5f + SidebarWidth * 0.5f + 0.004f;
            float mainX = tbW * 0.5f - mainW * 0.5f - 0.004f;

            var sbAnc = Anchor(cpAnc.transform, "Sidebar", new Vector3(sbX, 0f, 0f));
            Cube(sbAnc.transform, "SFrame", Vector3.zero, new Vector3(SidebarWidth, cpH, 0.003f), _mSB);
            TM(sbAnc.transform, "STitle", "CATEGORIES",
               new Vector3(0f, cpH * 0.5f - 0.016f, -0.002f),
               TS_ROW * 0.92f, THEMES[_themeIdx].acc, TextAnchor.MiddleCenter);

            _sidebarListRoot = Anchor(sbAnc.transform, "SBList",
                new Vector3(0f, cpH * 0.5f - 0.058f, 0f)).transform;
            _sidebarPagerRoot = Anchor(sbAnc.transform, "SBPager",
                new Vector3(0f, -cpH * 0.5f + 0.03f, 0f)).transform;

            var mainAnc = Anchor(cpAnc.transform, "MainCol", new Vector3(mainX, 0f, 0f));
            BuildModsContent(mainAnc.transform, mainW, cpH);

            RebuildSidebar();

            if (plugin != null) plugin.selectedThemeIndex = _themeIdx;
        }

        void ClearSidebarNav()
        {
            foreach (var b in _sidebarNavBtns)
            {
                _btns.Remove(b);
                _rowSlideT.Remove(b);
                _rowBasePos.Remove(b);
                _pressFlashT.Remove(b);
                Kill(b.go);
            }
            _sidebarNavBtns.Clear();
        }

        public void RebuildSidebar()
        {
            if (_sidebarListRoot == null || _sidebarPagerRoot == null) return;
            ClearSidebarNav();

            var entries = new List<CategoryHubEntry>(Category.Hub.Length + 1) { Category.Home };
            entries.AddRange(Category.Hub);

            int total = entries.Count;
            int pageCount = Mathf.Max(1, Mathf.CeilToInt(total / (float)SidebarPageSize));
            _sidebarPage = Mathf.Clamp(_sidebarPage, 0, pageCount - 1);
            int start = _sidebarPage * SidebarPageSize;
            int count = Mathf.Min(SidebarPageSize, total - start);

            float y = 0f;
            for (int i = 0; i < count; i++)
            {
                var e = entries[start + i];
                var btn = SidebarNavRow(_sidebarListRoot, "sn" + i, y, _sidebarNavInnerW,
                    e.title, e.buttonsCategoryIndex, e.Icon);
                _sidebarNavBtns.Add(btn);
                y -= SidebarRowH + SidebarRowGap;
            }

            EnsureSidebarPager(pageCount);

            RefreshSidebarHighlights();
        }

        Dictionary<SidebarCategoryIcon, Texture2D> _sidebarIconTextures;

        Texture2D LoadSidebarIcon(SidebarCategoryIcon kind)
        {
            if (_sidebarIconTextures == null)
                _sidebarIconTextures = new Dictionary<SidebarCategoryIcon, Texture2D>();

            if (_sidebarIconTextures.TryGetValue(kind, out Texture2D cached))
                return cached;

            string file;

            switch (kind)
            {
                case SidebarCategoryIcon.Settings: file = "settings2.png"; break;
                case SidebarCategoryIcon.Room: file = "room2.png"; break;
                case SidebarCategoryIcon.Movement: file = "movement2.png"; break;
                case SidebarCategoryIcon.Safety: file = "safety2.png"; break;
                case SidebarCategoryIcon.Detected: file = "detected2.png"; break;
                case SidebarCategoryIcon.Visuals: file = "visuals2.png"; break;
                default: file = "home2.png"; break;
            }

            Texture2D texture = null;

            try
            {
                texture = iiMenu.Utilities.AssetUtilities.LoadTextureFromResource(
                    $"{iiMenu.PluginInfo.ClientResourcePath}.{file}");
            }
            catch { }

            if (texture != null && texture.width <= 2)
                texture = null;

            _sidebarIconTextures[kind] = texture;
            return texture;
        }

        void GoToSidebarPage(int target)
        {
            int clamped = Mathf.Clamp(target, 0, Mathf.Max(0, _sidebarPageCount - 1));

            if (clamped == _sidebarPage)
                return;

            _sidebarPage = clamped;
            RebuildSidebar();
            PlaySound(SoundId.TabSwitch);
        }

        void EnsureSidebarPager(int pageCount)
        {
            _sidebarPageCount = pageCount;
            bool show = pageCount > 1;

            if (_sidebarPagerRoot == null)
                return;

            if (_sidebarPrev == null)
            {
                float bw = SidebarWidth * 0.37f;
                float bh = 0.032f;
                float pg = 0.005f;

                _sidebarPrev = HBtn(_sidebarPagerRoot, "SBPrev",
                    -bw * 0.5f - pg * 0.5f, 0f, bw, bh, "◀", _mPAGER, TS_BTN * 1.15f);
                _sidebarPrev.onPress = () => GoToSidebarPage(_sidebarPage - 1);
                _btns.Add(_sidebarPrev);

                _sidebarNext = HBtn(_sidebarPagerRoot, "SBNext",
                    bw * 0.5f + pg * 0.5f, 0f, bw, bh, "▶", _mPAGER, TS_BTN * 1.15f);
                _sidebarNext.onPress = () => GoToSidebarPage(_sidebarPage + 1);
                _btns.Add(_sidebarNext);
            }

            _sidebarPagerRoot.gameObject.SetActive(show);
        }

        void RefreshSidebarHighlights()
        {
            foreach (var b in _sidebarNavBtns)
            {
                if (b == null || b.go == null || b.navTargetCategory == int.MinValue) continue;
                bool sel = _currentCategory == b.navTargetCategory;
                if (b.rowBgRend != null)
                {
                    Color baseC = THEMES[_themeIdx].sb;
                    b.rowBgRend.material.color = sel
                        ? Color.Lerp(baseC, THEMES[_themeIdx].acc, 0.38f)
                        : baseC;
                }
                var bar = b.go.transform.Find("Bar")?.GetComponent<Renderer>();
                if (bar != null)
                {
                    bar.material.color = sel
                        ? THEMES[_themeIdx].acc
                        : new Color(THEMES[_themeIdx].acc.r, THEMES[_themeIdx].acc.g,
                            THEMES[_themeIdx].acc.b, 0.48f);
                }
            }
        }

        MenuButton SidebarNavRow(Transform p, string n, float y, float w, string title, int targetCat,
            SidebarCategoryIcon iconKind)
        {
            float sh = SidebarRowH;
            float rW = w;
            var anc = Anchor(p, n, new Vector3(0f, y, 0f));
            var bgGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(bgGo.GetComponent<Collider>());
            bgGo.name = "Bg";
            bgGo.transform.SetParent(anc.transform, false);
            bgGo.transform.localPosition = Vector3.zero;
            bgGo.transform.localScale = new Vector3(rW, sh, 0.006f);
            var bgR = bgGo.GetComponent<Renderer>();
            bgR.material = new Material(_mROW.shader) { color = THEMES[_themeIdx].sb };

            var barGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(barGo.GetComponent<Collider>());
            barGo.name = "Bar";
            barGo.transform.SetParent(anc.transform, false);
            barGo.transform.localPosition = new Vector3(-rW * 0.5f + 0.0026f, 0f, -0.003f);
            barGo.transform.localScale = new Vector3(0.003f, sh * 0.55f, 0.002f);
            barGo.GetComponent<Renderer>().material = new Material(_mACC.shader)
            {
                color = new Color(THEMES[_themeIdx].acc.r, THEMES[_themeIdx].acc.g,
                    THEMES[_themeIdx].acc.b, 0.52f)
            };

            float shH = sh * 0.5f;
            float iconS = 0.028f;

            if (iconKind == SidebarCategoryIcon.Home)
            {
                var iconGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(iconGo.GetComponent<Collider>());
                iconGo.name = "SBIcon";
                iconGo.transform.SetParent(anc.transform, false);
                iconGo.transform.localPosition = new Vector3(0f, shH * 0.26f, -0.0048f);
                iconGo.transform.localScale = new Vector3(iconS, iconS, 1f);
                var iconR = iconGo.GetComponent<Renderer>();
                Shader ish = Shader.Find("Sprites/Default")
                    ?? Shader.Find("Unlit/Transparent")
                    ?? Shader.Find("Unlit/Texture")
                    ?? Shader.Find("Unlit/Color");
                iconR.material = new Material(ish) { color = Color.white };
                if (LogoCache.TryGetCached(out Texture2D logoTex))
                    ApplySidebarLogoTexture(iconR, logoTex);
                else
                    StartCoroutine(LogoCache.EnsureTexture(tex => ApplySidebarLogoTexture(iconR, tex)));
            }
            else
            {
                Texture2D icon = LoadSidebarIcon(iconKind);

                if (icon != null)
                {
                    var iconGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    Destroy(iconGo.GetComponent<Collider>());
                    iconGo.name = "SBIcon";
                    iconGo.transform.SetParent(anc.transform, false);
                    iconGo.transform.localPosition = new Vector3(0f, shH * 0.24f, -0.0052f);
                    iconGo.transform.localScale = new Vector3(iconS * 1.12f, iconS * 1.12f, 1f);

                    Shader ish = Shader.Find("Sprites/Default")
                        ?? Shader.Find("Unlit/Transparent")
                        ?? Shader.Find("Universal Render Pipeline/Unlit");

                    var iconR = iconGo.GetComponent<Renderer>();
                    iconR.material = new Material(ish) { color = Color.black };
                    iconR.material.mainTexture = icon;
                }
                else
                {
                    SidebarIcons.Build(anc.transform, iconKind, iconS * 1.35f, -0.0052f,
                        SidebarCategoryIconColor(iconKind), Cube, PillCap);
                }
            }

            TM(anc.transform, "T", title,
               new Vector3(0f, -shH * 0.32f, -0.004f),
               TS_ROW * 0.72f, THEMES[_themeIdx].txt, TextAnchor.MiddleCenter);

            var col = anc.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(rW, sh, 0.060f);
            var rb = anc.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var btn = new MenuButton
            {
                go = anc,
                tab = -1,
                navTargetCategory = targetCat,
                rowBgRend = bgR,
                onPress = () =>
                {
                    currentCategory = targetCat;
                    PlaySound(SoundId.TabSwitch);
                }
            };
            anc.AddComponent<MenuButtonCollider>().Set(btn, this);
            _btns.Add(btn);
            return btn;
        }

        void SelectTheme(int idx)
        {
            int prevIdx = _themeIdx;
            _themeIdx = idx;
            ApplyTheme(THEMES[idx]);

            if (_root == null) return;

            foreach (var tm in _root.GetComponentsInChildren<TextMesh>())
            {
                if (tm.gameObject.name == "St") continue;
                if (tm.gameObject.name == "SBIconTxt")
                {
                    tm.color = THEMES[idx].acc;
                    continue;
                }
                Color c = tm.color;
                if (c.r > 0.88f && c.g > 0.88f) tm.color = THEMES[idx].txt;
                else if (IsSubColor(c)) tm.color = THEMES[idx].sub;
                else if (IsAccentColor(c, prevIdx)) tm.color = THEMES[idx].acc;
            }

            RefreshModsContentThemeColors(idx);

            if (_laserMat != null)
            {
                Color la = THEMES[idx].acc;
                _laserMat.color = new Color(la.r, la.g, la.b, 0.85f);
            }

            if (plugin != null) plugin.selectedThemeIndex = idx;

            RebuildSidebar();

            plugin?.SendNotification_WM("Theme", THEMES[idx].name + " applied");
        }

        bool IsSubColor(Color c)
        {
            return c.r < 0.65f && c.g < 0.65f && c.b < 0.75f && c.a > 0.9f;
        }

        bool IsAccentColor(Color c, int prevIdx)
        {
            Color prev = THEMES[prevIdx].acc;
            return Mathf.Abs(c.r - prev.r) < 0.12f
                && Mathf.Abs(c.g - prev.g) < 0.12f
                && Mathf.Abs(c.b - prev.b) < 0.12f;
        }

        enum SoundId { MenuOpen, MenuClose, ButtonClick, ToggleClick, TabSwitch }

        static readonly Dictionary<SoundId, AudioClip> _clipCache = new Dictionary<SoundId, AudioClip>();

        void PlaySound(SoundId id)
        {
            if (_audio == null) return;
            if (!_clipCache.TryGetValue(id, out AudioClip clip))
            {
                clip = GenerateClip(id);
                _clipCache[id] = clip;
            }
            if (clip != null) _audio.PlayOneShot(clip, id == SoundId.MenuOpen ? 0.5f : 0.35f);
        }

        AudioClip GenerateClip(SoundId id)
        {
            const int rate = 44100;

            float dur = 0.06f;
            float freq1 = 540f;
            float freq2 = 640f;
            float decay = 10f;

            switch (id)
            {
                case SoundId.MenuOpen:
                    dur = 0.18f; freq1 = 420f; freq2 = 680f; decay = 4f; break;
                case SoundId.MenuClose:
                    dur = 0.14f; freq1 = 620f; freq2 = 320f; decay = 5f; break;
                case SoundId.TabSwitch:
                    dur = 0.08f; freq1 = 520f; freq2 = 620f; decay = 8f; break;
                case SoundId.ToggleClick:
                    dur = 0.07f; freq1 = 780f; freq2 = 780f; decay = 10f; break;
                case SoundId.ButtonClick:
                default:
                    dur = 0.06f; freq1 = 540f; freq2 = 640f; decay = 10f; break;
            }

            int samples = Mathf.Max(1, (int)(rate * dur));
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float progress = (float)i / samples;
                float time = (float)i / rate;
                float env = Mathf.Exp(-decay * progress);
                float freq = Mathf.Lerp(freq1, freq2, progress);
                data[i] = env * Mathf.Sin(2f * Mathf.PI * freq * time) * 0.5f;
            }

            float[] dataCopy = new float[data.Length];
            System.Array.Copy(data, dataCopy, data.Length);

            AudioClip clip = AudioClip.Create("UISound_" + id.ToString(), samples, 1, rate, false,
                (float[] outData) =>
                {
                    int copyLen = Mathf.Min(outData.Length, dataCopy.Length);
                    System.Array.Copy(dataCopy, 0, outData, 0, copyLen);
                    if (copyLen < outData.Length)
                    {
                        for (int i = copyLen; i < outData.Length; i++) outData[i] = 0f;
                    }
                }
            );

            return clip;
        }

        void RefreshToggles()
        {
            float bodyW = 0.050f - 0.023f;
            foreach (var b in _btns)
            {
                if (b == null || b.go == null) continue;
                if (b.isOn == null) continue;
                bool on = b.isOn();
                Color grn = THEMES[_themeIdx].grn;
                Color offC = THEMES[_themeIdx].off_c;
                Color trackOff = new Color(offC.r * 0.92f, offC.g * 0.92f, offC.b * 0.92f, 1f);
                Color trackOn = new Color(grn.r * 0.36f, grn.g * 0.36f, grn.b * 0.36f, 1f);
                Color trackCurrent = on ? trackOn : trackOff;
                if (b.pillRend != null)
                {
                    var pm = b.pillRend.material;
                    pm.color = trackCurrent;
                }
                var pAnc = b.go.transform.Find("PillAnc"); if (pAnc == null) continue;
                foreach (Transform ch in pAnc)
                {
                    if ((ch.name == "CapL" || ch.name == "CapR") && ch.GetComponent<Renderer>() != null)
                    {
                        var cm = ch.GetComponent<Renderer>().material;
                        cm.color = trackCurrent;
                    }
                }
                var dot = pAnc.Find("Dot"); if (dot == null) continue;
                float tx = on ? bodyW * 0.5f : -bodyW * 0.5f;
                var lp = dot.localPosition; lp.x = Mathf.Lerp(lp.x, tx, Time.deltaTime * 16f); dot.localPosition = lp;
                var dr = dot.GetComponent<Renderer>();
                if (dr != null)
                {
                    var dm = dr.material;
                    dm.color = on
                        ? new Color(Mathf.Min(1f, grn.r * 1.05f), Mathf.Min(1f, grn.g * 1.05f),
                            Mathf.Min(1f, grn.b * 1.03f), 1f)
                        : new Color(Mathf.Min(1f, offC.r * 1.30f), Mathf.Min(1f, offC.g * 1.30f), Mathf.Min(1f, offC.b * 1.30f), 1f);
                }

                if (b.statusTM != null && !b.suppressToggleStatus)
                {
                    string statusText = on ? "ON" : "OFF";
                    if (b.statusTM.text != statusText)
                        b.statusTM.text = statusText;
                    if (b.neutralToggleRow)
                    {
                        b.statusTM.color = new Color(THEMES[_themeIdx].txt.r * 0.92f, THEMES[_themeIdx].txt.g * 0.92f,
                            THEMES[_themeIdx].txt.b * 0.95f, 1f);
                    }
                    else
                    {
                        b.statusTM.color = on
                            ? new Color(THEMES[_themeIdx].grn.r, THEMES[_themeIdx].grn.g, THEMES[_themeIdx].grn.b, 1f)
                            : new Color(THEMES[_themeIdx].sub.r * 0.88f, THEMES[_themeIdx].sub.g * 0.88f,
                                THEMES[_themeIdx].sub.b * 0.88f, 1f);
                    }
                }
                if (b.rowBgRend != null)
                    b.rowBgRend.material.color = THEMES[_themeIdx].row;
            }

            RefreshSidebarHighlights();
        }

        const float HomeTitleScale = 1.42f;
        const float HomeLineScale = 1.22f;
        const float HomeSmallScale = 1.18f;

        void CollectEnabledFeatureLabels(List<string> dest)
        {
            dest.Clear();
            if (!disableNotifications) dest.Add("Notifications");
            if (fpsCounter) dest.Add("FPS overlay");
            if (disconnectButton) dest.Add("Disconnect strip");
            if (plugin == null) return;
            if (plugin.autoReauth) dest.Add("Auto reauth");
            if (plugin.disableNetworkTriggers) dest.Add("Net triggers off");
            if (plugin.playerTracers) dest.Add("Player tracers");
            if (plugin.lavaTrails) dest.Add("Lava trails");
            if (plugin.speedDetection) dest.Add("Speed detection");
            if (plugin.showThreatScores) dest.Add("Threat scores");
            if (plugin.badgeTracers) dest.Add("Badge tracers");
            if (plugin.roomAnalyticsEnabled) dest.Add("Room analytics");
            if (plugin.testBadgeMode) dest.Add("Test badge");
            if (plugin.showOverlay) dest.Add("Overlay");
            if (plugin.uiVisible) dest.Add("Extra UI");
        }

        void BuildSearchBar(float y0)
        {
            float rW = _modsCW - 0.008f;
            float height = RH * 0.92f;
            float x = 0f;
            float y = y0 - RH * 0.62f;

            MenuButton field = HBtn(_modsContentRoot, "SearchBar", x, y, rW, height,
                string.Empty, _mPAGER, TS_ROW);

            field.isSearchUi = true;
            field.onPress = () => iiMenu.Menu.Main.Toggle("Search", true);
            _btns.Add(field);

            TM(_modsContentRoot, "SearchHint", "Search mods",
                new Vector3(x - rW * 0.5f + 0.014f, y, -0.006f), TS_ROW,
                THEMES[_themeIdx].sub, TextAnchor.MiddleLeft);

            TM(_modsContentRoot, "SearchGlyph", "⌕",
                new Vector3(x + rW * 0.5f - 0.020f, y, -0.006f), TS_ROW * 1.3f,
                THEMES[_themeIdx].acc, TextAnchor.MiddleCenter);
        }

        void BuildSearchFieldOverlay(float y0)
        {
            float rW = _modsCW - 0.008f;
            float height = RH * 0.92f;
            float y = y0 - RH * 0.62f;

            Cube(_modsContentRoot, "SearchBarActive", new Vector3(0f, y, 0f),
                new Vector3(rW, height, 0.006f), _mPAGER);

            string query = iiMenu.Menu.Main.keyboardInput ?? string.Empty;
            string shown = string.IsNullOrEmpty(query) ? "Type to search..." : query + ((Time.time % 1f) > 0.5f ? "|" : "");

            TM(_modsContentRoot, "SearchQuery", shown,
                new Vector3(-rW * 0.5f + 0.014f, y, -0.006f), TS_ROW,
                string.IsNullOrEmpty(query) ? THEMES[_themeIdx].sub : THEMES[_themeIdx].txt,
                TextAnchor.MiddleLeft);

            MenuButton close = HBtn(_modsContentRoot, "SearchClose",
                rW * 0.5f - 0.020f, y, 0.024f, height * 0.7f, "✕", _mDark, TS_BTN);

            close.isSearchUi = true;
            close.onPress = () => iiMenu.Menu.Main.Toggle("Search", true);
            _btns.Add(close);

            TM(_modsContentRoot, "SearchGlyph", "⌕",
                new Vector3(-rW * 0.5f + 0.020f, y, -0.006f), TS_ROW * 1.3f,
                THEMES[_themeIdx].acc, TextAnchor.MiddleCenter);
        }

        void BuildSearchResults(float y0)
        {
            var found = iiMenu.Menu.Main.SearchedRowSource();

            if (found == null || found.Length == 0)
            {
                TM(_modsContentRoot, "NoResults", "No mods match that.",
                    new Vector3(0f, y0 - (RH + RG) * 1.4f, -0.006f), TS_ROW,
                    THEMES[_themeIdx].sub, TextAnchor.MiddleCenter);
                RefreshModsPager(1);
                return;
            }

            int total = found.Length;
            int pageCount = Mathf.Max(1, Mathf.CeilToInt(total / (float)ModsPageSize));
            _modsPage = Mathf.Clamp(_modsPage, 0, pageCount - 1);
            int pageStart = _modsPage * ModsPageSize;
            int rows = Mathf.Min(ModsPageSize, total - pageStart);

            float y = y0 - (RH + RG) * 0.62f;

            for (int r = 0; r < rows; r++)
            {
                var origin = iiMenu.Menu.Buttons.GetIndex(found[pageStart + r].buttonText);
                if (origin == null)
                    continue;

                iiMenu.CanvasMenuUI.Classes.ButtonInfo info = null;

                for (int c = 0; c < iiMenu.CanvasMenuUI.Classes.Buttons.buttons.Length && info == null; c++)
                {
                    foreach (var view in iiMenu.CanvasMenuUI.Classes.Buttons.buttons[c])
                    {
                        if (view != null && view.buttonText == (origin.overlapText ?? origin.buttonText))
                        {
                            info = view;
                            break;
                        }
                    }
                }

                if (info == null)
                    info = new iiMenu.CanvasMenuUI.Classes.ButtonInfo
                    {
                        buttonText = origin.overlapText ?? origin.buttonText,
                        isTogglable = origin.isTogglable,
                        method = () => iiMenu.Menu.Main.Toggle(origin.buttonText, false),
                        toolTip = origin.toolTip,
                        enabled = origin.enabled
                    };

                BuildSearchRow(y - r * (RH + RG), origin.overlapText ?? origin.buttonText,
                    origin.toolTip, info);
            }

            RefreshModsPager(pageCount);
        }

        void BuildSearchRow(float y, string title, string description,
            iiMenu.CanvasMenuUI.Classes.ButtonInfo info)
        {
            float rW = _modsCW - 0.008f;

            Transform anc = Anchor(_modsContentRoot, "sr", new Vector3(0f, y, 0f)).transform;
            MenuButton btn = Row(anc, "srx", 0f, rW, -1, title, description, null, null,
                () => info.method?.Invoke());
            btn.isOn = info.isTogglable && (info.enableMethod != null || info.disableMethod != null)
                ? (Func<bool>)(() => info.enabled)
                : null;

            _modDynamicBtns.Add(btn);
        }

        void BuildHomePanel(float y0, float cW)
        {
            if (_modsContentRoot == null) return;
            float rW = cW - 0.008f;
            _homePanelRoot = Anchor(_modsContentRoot, "HomePanel", new Vector3(0f, y0, 0f));
            Transform anc = _homePanelRoot.transform;
            string dName = plugin != null ? plugin.DisplayDiscordName : "Customer";
            string dId = plugin != null ? plugin.DisplayDiscordId : "—";
            string licKey = plugin != null ? plugin.DisplayLicenseKey : "—";
            string hwid = plugin != null ? plugin.DisplayHwid : "—";

            float lineStep = 0.048f;
            float top = RH * 0.42f;

            TM(anc, "HL0", "Thanks for buying Nocternal " + dName,
               new Vector3(-rW * 0.45f, top, -0.004f), TS_ROW * HomeTitleScale, THEMES[_themeIdx].txt, TextAnchor.UpperLeft);

            float iconS = 0.058f;
            float iconX = -rW * 0.45f;
            float iconY = top - lineStep * 1.38f;
            var discGo = new GameObject("DiscIcon");
            discGo.transform.SetParent(anc, false);
            discGo.transform.localPosition = new Vector3(iconX, iconY, -0.005f);
            discGo.transform.localRotation = Quaternion.identity;
            discGo.transform.localScale = new Vector3(iconS, iconS, 1f);
            var mf = discGo.AddComponent<MeshFilter>();
            mf.sharedMesh = SharedDiskMesh();
            Renderer avR = discGo.AddComponent<MeshRenderer>();
            Shader ph = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Transparent");
            if (plugin != null && DiscordAvatarCache.TryApplyCached(plugin, avR)) { }
            else
            {
                avR.material = new Material(ph)
                {
                    color = new Color(0.11f, 0.13f, 0.2f, 1f)
                };
                if (plugin != null)
                    StartCoroutine(DiscordAvatarCache.EnsureAvatar(plugin, avR, null));
            }

            float tx = iconX + iconS * 0.62f;
            float ty = iconY + iconS * 0.16f;
            TM(anc, "HL1", "Discord Name : " + dName,
               new Vector3(tx, ty, -0.004f), TS_ROW * HomeLineScale, THEMES[_themeIdx].sub, TextAnchor.UpperLeft);
            TM(anc, "HL2", "Discord Id : " + dId,
               new Vector3(tx, ty - lineStep, -0.004f), TS_DESC * HomeSmallScale * 1.05f, THEMES[_themeIdx].sub,
               TextAnchor.UpperLeft);
            TM(anc, "HL3", "Key : " + licKey,
               new Vector3(tx, ty - lineStep * 2f, -0.004f), TS_DESC * HomeSmallScale * 1.05f, THEMES[_themeIdx].sub,
               TextAnchor.UpperLeft);
            TM(anc, "HL4", "HWID : " + hwid,
               new Vector3(tx, ty - lineStep * 3f, -0.004f), TS_DESC * HomeSmallScale * 1.05f, THEMES[_themeIdx].sub,
               TextAnchor.UpperLeft);
        }

        void TryHands()
        {
            try
            {
                if (GorillaTagger.Instance == null) return;
                var rig = GorillaTagger.Instance.offlineVRRig;
                if (rig == null) return;

                if (rig.leftHandTransform != null)
                {
                    _lHandTx = rig.leftHandTransform;
                    if (_lH == null)
                        _lH = rig.leftHandTransform.GetComponentInChildren<Collider>();
                }
                if (rig.rightHandTransform != null)
                {
                    _rHandTx = rig.rightHandTransform;
                    if (_rH == null)
                        _rH = rig.rightHandTransform.GetComponentInChildren<Collider>();
                }
            }
            catch { }
        }

        void BuildLasers()
        {
            Shader sh = Shader.Find("GUI/Text Shader") ?? Shader.Find("Unlit/Color");
            Color a = THEMES[_themeIdx].acc;
            _laserMat = new Material(sh) { color = new Color(a.r, a.g, a.b, 0.85f) };
            _laserMat.renderQueue = 3100;
            _dotMat = new Material(sh) { color = new Color(1f, 1f, 1f, 1f) };

            _laserL = MakeLaser("LaserL");
            _laserR = MakeLaser("LaserR");
            _dotL = MakeDot("DotL");
            _dotR = MakeDot("DotR");
        }

        LineRenderer MakeLaser(string n)
        {
            var go = new GameObject(n);
            DontDestroyOnLoad(go);
            var lr = go.AddComponent<LineRenderer>();
            lr.material = _laserMat;
            lr.startWidth = 0.0045f;
            lr.endWidth = 0.0022f;
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            lr.enabled = false;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            return lr;
        }

        GameObject MakeDot(string n)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = n;
            Destroy(go.GetComponent<Collider>());
            go.transform.localScale = Vector3.one * 0.016f;
            go.GetComponent<Renderer>().material = _dotMat;
            go.SetActive(false);
            DontDestroyOnLoad(go);
            return go;
        }

        bool IsUnderMenuRoot(Transform t)
        {
            if (t == null || _root == null) return false;
            return t == _root.transform || t.IsChildOf(_root.transform);
        }

        static bool TryResolveMenuButtonHit(RaycastHit hit, List<MenuButton> buttons, out MenuButton btn)
        {
            btn = null;
            Transform tr = hit.collider?.transform;
            while (tr != null)
            {
                GameObject go = tr.gameObject;/*
 * ii Reborn
 * Portions Copyright (C) 2025–2026 Goldentrophy Software
 * Licensed under GNU GPL v3.0-or-later — see LICENSE and NOTICE.
 * This file is part of a derivative work; see NOTICE for attribution
 * and modification history. Do not remove this notice.
 */

                using BepInEx;
                using ExitGames.Client.Photon;
                using GorillaExtensions;
                using GorillaLocomotion;
                using GorillaLocomotion.Climbing;
                using GorillaLocomotion.Swimming;
                using iiMenu.Classes.Menu;
                using iiMenu.Classes.Mods;
                using iiMenu.Extensions;
                using iiMenu.Managers;
                using iiMenu.Menu;
                using iiMenu.Patches.Menu;
                using iiMenu.Utilities;
                using Photon.Pun;
                using Photon.Realtime;
                using System;
                using System.Collections;
                using System.Collections.Generic;
                using System.Diagnostics;
                using System.IO;
                using System.Linq;
                using System.Text;
                using TMPro;
                using UnityEngine;
                using UnityEngine.InputSystem;
                using UnityEngine.Rendering;
                using UnityEngine.XR;
                using Valve.Newtonsoft.Json.Linq;
                using static iiMenu.Menu.Main;
                using static iiMenu.Utilities.AssetUtilities;
                using static iiMenu.Utilities.RandomUtilities;
                using static iiMenu.Utilities.RigUtilities;
                using Object = UnityEngine.Object;
                using Random = UnityEngine.Random;
                using Input = iiMenu.Input;

namespace iiMenu.Mods
    {
        public static class Movement
        {
            public static int platformMode;
            public static void ChangePlatformType(bool positive = true)
            {
                string[] platformNames = {
                "Normal",
                "Invisible",
                "Rainbow",
                "Random Color",
                "Noclip",
                "Glass",
                "Projectile"
            };

                if (positive)
                    platformMode++;
                else
                    platformMode--;

                platformMode %= platformNames.Length;
                if (platformMode < 0)
                    platformMode = platformNames.Length - 1;

                Buttons.GetIndex("Change Platform Type").overlapText = "Change Platform Type <color=grey>[</color><color=green>" + platformNames[platformMode] + "</color><color=grey>]</color>";
            }

            public static int platformShape;
            public static void ChangePlatformShape(bool positive = true)
            {
                string[] platformShapes = {
                "Sphere",
                "Cube",
                "Cylinder",
                "Legacy",
                "Small",
                "Long",
                "1x1",
                "Massive"
            };

                if (positive)
                    platformShape++;
                else
                    platformShape--;

                platformShape %= platformShapes.Length;
                if (platformShape < 0)
                    platformShape = platformShapes.Length - 1;

                Buttons.GetIndex("Change Platform Shape").overlapText = "Change Platform Shape <color=grey>[</color><color=green>" + platformShapes[platformShape] + "</color><color=grey>]</color>";
            }

            public static PrimitiveType GetPlatformPrimitiveType()
            {
                return platformShape switch
                {
                    0 => PrimitiveType.Sphere,
                    1 => PrimitiveType.Cube,
                    2 => PrimitiveType.Cylinder,
                    _ => PrimitiveType.Cube,
                };
            }

            public static Vector3 GetPlatformScale()
            {
                return new[]
                {
                new Vector3(0.333f, 0.333f, 0.333f),
                new Vector3(0.333f, 0.333f, 0.333f),
                new Vector3(0.333f, 0.333f, 0.333f),
                new Vector3(0.025f, 0.3f, 0.4f),
                new Vector3(0.025f, 0.15f, 0.2f),
                new Vector3(0.025f, 0.3f, 0.8f),
                new Vector3(0.1f, 0.1f, 0.1f),
                new Vector3(0.025f, 1f, 1f)
            }[platformShape] * (scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
            }

            public static GameObject CreatePlatform()
            {
                GameObject platform = GameObject.CreatePrimitive(GetPlatformPrimitiveType());
                platform.transform.localScale = GetPlatformScale();

                Renderer platformRenderer = platform.GetComponent<Renderer>();

                switch (platformMode)
                {
                    case 1:
                    case 6:
                        platformRenderer.enabled = false;
                        break;
                    case 4:
                        UpdateClipColliders(false);
                        break;
                    case 5:
                        platform.AddComponent<GorillaSurfaceOverride>().overrideIndex = 29;
                        if (glass == null)
                            glass = new Material(Shader.Find("GUI/Text Shader"));

                        platformRenderer.material = glass;
                        break;
                }

                if (!Buttons.GetIndex("Non-Sticky Platforms").enabled)
                    FixStickyColliders(platform);

                if (platformRenderer.enabled && platform)
                {
                    ColorChanger colorChanger = platform.AddComponent<ColorChanger>();
                    colorChanger.colors = backgroundColor;

                    if (platformMode == 2 || platformMode == 3)
                    {
                        colorChanger.colors = colorChanger.colors.Clone();
                        colorChanger.colors.rainbow |= platformMode == 2;
                        colorChanger.colors.epileptic |= platformMode == 3;
                    }
                }

                if (Buttons.GetIndex("Platform Outlines").enabled)
                {
                    GameObject gameObject = GameObject.CreatePrimitive(GetPlatformPrimitiveType());
                    Object.Destroy(gameObject.GetComponent<Collider>());
                    gameObject.transform.parent = platform.transform;
                    gameObject.transform.localPosition = Vector3.zero;
                    gameObject.transform.localRotation = Quaternion.identity;
                    gameObject.transform.localScale = new Vector3(0.95f, 1.05f, 1.05f);

                    ColorChanger outlineColorChanger = gameObject.AddComponent<ColorChanger>();
                    outlineColorChanger.colors = buttonColors[0];
                }
                return platform;
            }

            public static void SetPlatformPosition(GameObject platform, bool left)
            {
                var (position, rotation, _, _, right) = left ? ControllerUtilities.GetTrueLeftHand() : ControllerUtilities.GetTrueRightHand();

                platform.transform.position = position;
                platform.transform.rotation = rotation;

                if (Buttons.GetIndex("Non-Sticky Platforms").enabled)
                    platform.transform.position += right * ((left ? 1f : -1f) * ((0.025f + platform.transform.localScale.x / 2f) * (scaleWithPlayer ? GTPlayer.Instance.scale : 1f)));
            }

            public static int flySpeedCycle = 1;
            public static float _flySpeed = 10f;

            public static float FlySpeed
            {
                get => _flySpeed * (scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
                set => _flySpeed = value;
            }

            public static int speedboostCycle = 1;
            public static float jspeed = 7.5f;
            public static float jmulti = 1.1f;

            public static int longarmCycle = 2;
            public static float armlength = 1.25f;

            public static GameObject leftplat;
            public static GameObject rightplat;
            public static void ProcessPlatform(bool left, bool value)
            {
                GameObject platform = left ? leftplat : rightplat;
                switch (value)
                {
                    case true when platform == null:
                        {
                            GameObject newPlatform = CreatePlatform();
                            SetPlatformPosition(newPlatform, left);
                            if (left)
                                leftplat = newPlatform;
                            else
                                rightplat = newPlatform;

                            break;
                        }
                    case false when platform != null:
                        {
                            if (Buttons.GetIndex("Platform Gravity").enabled)
                            {
                                platform.AddComponent(typeof(Rigidbody));
                                Object.Destroy(platform.GetComponent<Collider>());
                                Object.Destroy(platform, 2f);
                            }
                            else
                                Object.Destroy(platform);

                            if (left)
                                leftplat = null;
                            else
                                rightplat = null;
                            if (platformMode == 4 && leftplat == null && rightplat == null)
                                UpdateClipColliders(true);

                            break;
                        }
                }
            }

            public static void Platforms(bool? left = null, bool? right = null)
            {
                if (platformMode == 6)
                    Projectiles.GrabProjectile();

                ProcessPlatform(true, left ?? leftGrab);
                ProcessPlatform(false, right ?? rightGrab);
            }

            private static readonly Dictionary<bool, List<GameObject>> frozonicPlatforms = new Dictionary<bool, List<GameObject>>();
            private static readonly Dictionary<bool, int> platformIndex = new Dictionary<bool, int>();
            public static void HandleFrozone(bool left)
            {
                bool grip = left ? leftGrab : rightGrab;

                frozonicPlatforms.TryGetValue(left, out List<GameObject> frozonicPlatformList);
                if (frozonicPlatformList == null)
                {
                    frozonicPlatformList = new List<GameObject>();
                    frozonicPlatforms.Add(left, frozonicPlatformList);
                }

                platformIndex.TryGetValue(left, out int index);

                if (grip)
                {
                    GameObject platform;
                    if (frozonicPlatformList.Count >= 72)
                        platform = frozonicPlatformList[index];
                    else
                    {
                        platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        platform.GetComponent<Renderer>().material.color = backgroundColor.GetCurrentColor();
                        platform.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f) * (scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
                        platform.AddComponent<GorillaSurfaceOverride>().overrideIndex = 61;
                        frozonicPlatformList.Add(platform);
                    }

                    var (position, rotation, _, _, right) = left ? ControllerUtilities.GetTrueLeftHand() : ControllerUtilities.GetTrueRightHand();

                    platform.transform.position = position + (right * ((left ? 1f : -1f) * ((0.025f + platform.transform.localScale.x / 2f) * (scaleWithPlayer ? GTPlayer.Instance.scale : 1f))));
                    platform.transform.rotation = rotation;

                    index = (index + 1) % 72;
                }

                platformIndex[left] = index;

                if (!grip && frozonicPlatformList.Count > 0)
                {
                    int platformIndex = frozonicPlatformList.Count - 1;

                    Object.Destroy(frozonicPlatformList[platformIndex]);
                    frozonicPlatformList.RemoveAt(platformIndex);
                }
            }

            public static void Frozone()
            {
                HandleFrozone(true);
                HandleFrozone(false);

                GorillaTagger.Instance.bodyCollider.enabled = !(leftGrab || rightGrab);
            }

            public static void ChangeSpeedBoostAmount(bool positive = true)
            {
                float[] jspeedamounts = { 2f, 7.5f, 8f, 9f, 200f };
                float[] jmultiamounts = { 0.5f, 1.1f, 1.5f, 2f, 10f };
                string[] speedNames = { "Slow", "Normal", "Middle", "Fast", "Ultra Fast" };

                if (positive)
                    speedboostCycle++;
                else
                    speedboostCycle--;

                speedboostCycle %= jspeedamounts.Length;
                if (speedboostCycle < 0)
                    speedboostCycle = jspeedamounts.Length - 1;

                jspeed = jspeedamounts[speedboostCycle];
                jmulti = jmultiamounts[speedboostCycle];

                Buttons.GetIndex("Change Speed Boost Amount").overlapText = "Change Speed Boost Amount <color=grey>[</color><color=green>" + speedNames[speedboostCycle] + "</color><color=grey>]</color>";
            }

            public static void PlatformSpam()
            {
                if (rightGrab)
                {
                    GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Object.Destroy(platform.GetComponent<BoxCollider>());
                    platform.GetComponent<Renderer>().material.color = backgroundColor.GetCurrentColor();
                    platform.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
                    platform.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
                    platform.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                    platform.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
                    Object.Destroy(platform, 1f);
                }
            }

            public static void PlatformGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        Object.Destroy(platform.GetComponent<BoxCollider>());
                        platform.GetComponent<Renderer>().material.color = backgroundColor.GetCurrentColor();
                        platform.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
                        platform.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
                        platform.transform.position = NewPointer.transform.position;
                        platform.transform.rotation = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
                        Object.Destroy(platform, 1f);
                    }
                }
            }

            public static void ChangeFlySpeed(bool positive = true)
            {
                float[] speedamounts = { 5f, 10f, 30f, 60f, 0.5f };
                string[] speedNames = { "Slow", "Normal", "Fast", "Extra Fast", "Extra Slow" };

                if (positive)
                    flySpeedCycle++;
                else
                    flySpeedCycle--;

                flySpeedCycle %= speedamounts.Length;
                if (flySpeedCycle < 0)
                    flySpeedCycle = speedamounts.Length - 1;

                FlySpeed = speedamounts[flySpeedCycle];

                Buttons.GetIndex("Change Fly Speed").overlapText = "Change Fly Speed <color=grey>[</color><color=green>" + speedNames[flySpeedCycle] + "</color><color=grey>]</color>";
            }

            public static int autoBranchSpeedCycle = 1;
            public static float autoBranchSpeed = 10f;
            public static void ChangeAutoBranchSpeed(bool positive = true)
            {
                float[] speedamounts = { 5f, 10f, 15f, 20f, 30f };
                string[] speedNames = { "Slow", "Normal", "Fast", "Faster", "Extreme" };

                if (positive)
                    autoBranchSpeedCycle++;
                else
                    autoBranchSpeedCycle--;

                autoBranchSpeedCycle %= speedamounts.Length;
                if (autoBranchSpeedCycle < 0)
                    autoBranchSpeedCycle = speedamounts.Length - 1;

                autoBranchSpeed = speedamounts[autoBranchSpeedCycle];
                Buttons.GetIndex("Change Auto Branch Speed").overlapText = "Change Auto Branch Speed <color=grey>[</color><color=green>" + speedNames[autoBranchSpeedCycle] + "</color><color=grey>]</color>";
            }

            public static int playspaceAbuseIndex;
            public static void ChangePlayspaceAbuseSpeed(bool positive = true)
            {
                float[] speedamounts = { 0.004f, 0.01f, 0.1f, 0.001f, 0.002f };
                string[] speedNames = { "Normal", "Fast", "Extra Fast", "Extra Slow", "Slow" };

                if (positive)
                    playspaceAbuseIndex++;
                else
                    playspaceAbuseIndex--;

                playspaceAbuseIndex %= speedamounts.Length;
                if (playspaceAbuseIndex < 0)
                    playspaceAbuseIndex = speedamounts.Length - 1;

                playspaceAbusePower = speedamounts[playspaceAbuseIndex];

                Buttons.GetIndex("Change Playspace Abuse Speed").overlapText = "Change Playspace Abuse Speed <color=grey>[</color><color=green>" + speedNames[playspaceAbuseIndex] + "</color><color=grey>]</color>";
            }

            public static void ChangeArmLength(bool positive = true)
            {
                float[] lengthAmounts = { 0.75f, 1.1f, 1.25f, 1.5f, 2f };
                string[] lengthNames = { "Shorter", "Unnoticable", "Normal", "Long", "Extreme" };

                if (positive)
                    longarmCycle++;
                else
                    longarmCycle--;

                longarmCycle %= lengthAmounts.Length;
                if (longarmCycle < 0)
                    longarmCycle = lengthAmounts.Length - 1;

                armlength = lengthAmounts[longarmCycle];
                Buttons.GetIndex("Change Arm Length").overlapText = "Change Arm Length <color=grey>[</color><color=green>" + lengthNames[longarmCycle] + "</color><color=grey>]</color>";
            }

            public static void Fly()
            {
                if (rightPrimary)
                {
                    GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * FlySpeed);
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
            }

            public static void TriggerFly()
            {
                if (rightTrigger > 0.5f)
                {
                    GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * FlySpeed);
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
            }

            private static bool alwaysZiplineActive;

            public static void Enable_AlwaysZipline() =>
                alwaysZiplineActive = true;

            public static void Disable_AlwaysZipline() =>
                alwaysZiplineActive = false;

            private static void AlwaysZiplineUpdate()
            {
                if (!leftGrab)
                    return;

                Vector3 direction = GorillaTagger.Instance.headCollider.transform.forward;
                direction.y = 0f;
                direction.Normalize();

                GorillaTagger.Instance.rigidbody.linearVelocity = direction * 15f + Vector3.down * 1f;
            }

            public static void AlwaysZiplineToggle()
            {
                if (!alwaysZiplineActive || GTPlayer.Instance == null)
                    return;

                AlwaysZiplineUpdate();
            }

            public static bool noclip;
            private static bool noclipHeld;
            private static bool noclipFlyHeld;
            private static LayerMask noclipLocomotionLayers;
            private static bool noclipLocomotionLayersSaved;

            private static void SetNoclip(bool noclipHeldNow, bool noclipFlyHeldNow)
            {
                noclipHeld = noclipHeldNow;
                noclipFlyHeld = noclipFlyHeldNow;

                bool shouldNoclip = noclipHeld || noclipFlyHeld;
                if (shouldNoclip == noclip || GTPlayer.Instance == null)
                    return;

                noclip = shouldNoclip;

                if (shouldNoclip)
                {
                    if (!noclipLocomotionLayersSaved || noclipLocomotionLayers == 0)
                    {
                        noclipLocomotionLayers = GTPlayer.Instance.locomotionEnabledLayers != 0 ? GTPlayer.Instance.locomotionEnabledLayers : (LayerMask)NoInvisLayerMask();
                        noclipLocomotionLayersSaved = true;
                    }
                    GTPlayer.Instance.locomotionEnabledLayers = 0;
                    if (GorillaTagger.Instance?.rigidbody != null)
                    {
                        GorillaTagger.Instance.rigidbody.useGravity = false;
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }
                }
                else
                {
                    LayerMask restoreMask = noclipLocomotionLayersSaved && noclipLocomotionLayers != 0 ? noclipLocomotionLayers : (LayerMask)NoInvisLayerMask();
                    noclipLocomotionLayersSaved = false;
                    GTPlayer.Instance.locomotionEnabledLayers = restoreMask;
                    if (GorillaTagger.Instance?.rigidbody != null)
                        GorillaTagger.Instance.rigidbody.useGravity = true;
                    GTPlayer.Instance.ForceRigidBodySync();
                }
            }

            public static void DisableNoclip()
            {
                SetNoclip(false, noclipFlyHeld);
                if (!noclip && GorillaTagger.Instance?.rigidbody != null)
                    GorillaTagger.Instance.rigidbody.useGravity = true;
            }

            public static void DisableConstantNoclip()
            {
                SetNoclip(false, noclipFlyHeld);
                if (!noclip && GorillaTagger.Instance?.rigidbody != null)
                    GorillaTagger.Instance.rigidbody.useGravity = true;
            }

            public static void ConstantNoclip()
            {
                SetNoclip(true, noclipFlyHeld);
                if (GorillaTagger.Instance?.rigidbody != null && GorillaTagger.Instance.rigidbody.linearVelocity.y < 0f)
                    GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, 0f, GorillaTagger.Instance.rigidbody.linearVelocity.z);
                if (GTPlayer.Instance == null)
                    return;
                Vector3 moveDir = Vector3.zero;
                Transform head = GorillaTagger.Instance?.headCollider != null ? GorillaTagger.Instance.headCollider.transform : GTPlayer.Instance.transform;
                if (Mathf.Abs(leftJoystick.x) > 0.2f || Mathf.Abs(leftJoystick.y) > 0.2f || Mathf.Abs(rightJoystick.y) > 0.2f)
                    moveDir += head.forward * leftJoystick.y + head.right * leftJoystick.x + Vector3.up * rightJoystick.y;
                if (Keyboard.current != null)
                {
                    if (Keyboard.current.wKey.isPressed)
                        moveDir += head.forward;
                    if (Keyboard.current.sKey.isPressed)
                        moveDir -= head.forward;
                    if (Keyboard.current.dKey.isPressed)
                        moveDir += head.right;
                    if (Keyboard.current.aKey.isPressed)
                        moveDir -= head.right;
                    if (Keyboard.current.spaceKey.isPressed)
                        moveDir += Vector3.up;
                    if (Keyboard.current.leftCtrlKey.isPressed)
                        moveDir -= Vector3.up;
                }
                if (moveDir != Vector3.zero)
                {
                    GTPlayer.Instance.transform.position += moveDir.normalized * (Time.deltaTime * FlySpeed);
                    if (GorillaTagger.Instance?.rigidbody != null)
                    {
                        GorillaTagger.Instance.rigidbody.transform.position = GTPlayer.Instance.transform.position;
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }
                    GTPlayer.Instance.lastPosition = GTPlayer.Instance.transform.position;
                    if (GorillaTagger.Instance?.headCollider != null)
                        GTPlayer.Instance.lastHeadPosition = GorillaTagger.Instance.headCollider.transform.position;
                    GTPlayer.Instance.ForceRigidBodySync();
                }
            }

            public static void DisableNoclipFly()
            {
                SetNoclip(noclipHeld, false);
                if (!noclip && GorillaTagger.Instance?.rigidbody != null)
                    GorillaTagger.Instance.rigidbody.useGravity = true;
            }

            public static void NoclipFly()
            {
                if (rightPrimary)
                {
                    GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * FlySpeed);
                    if (GorillaTagger.Instance?.rigidbody != null)
                    {
                        GorillaTagger.Instance.rigidbody.transform.position = GTPlayer.Instance.transform.position;
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }
                    GTPlayer.Instance.lastPosition = GTPlayer.Instance.transform.position;
                    if (GorillaTagger.Instance?.headCollider != null)
                        GTPlayer.Instance.lastHeadPosition = GorillaTagger.Instance.headCollider.transform.position;
                    GTPlayer.Instance.ForceRigidBodySync();
                }

                SetNoclip(noclipHeld, rightPrimary);
            }

            public static void JoystickFly()
            {
                Vector2 joy = leftJoystick;

                if (Mathf.Abs(joy.x) > 0.3 || Mathf.Abs(joy.y) > 0.3)
                {
                    GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * (joy.y * FlySpeed)) + GorillaTagger.Instance.headCollider.transform.right * (Time.deltaTime * (joy.x * FlySpeed));
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
            }

            public static void BarkFly()
            {
                Vector3 inputDirection = new Vector3(leftJoystick.x, rightJoystick.y, leftJoystick.y);

                Vector3 playerForward = GTPlayer.Instance.bodyCollider.transform.forward.X_Z();
                Vector3 playerRight = GTPlayer.Instance.bodyCollider.transform.right.X_Z();

                Vector3 velocity = inputDirection.x * playerRight + inputDirection.y * Vector3.up + inputDirection.z * playerForward;
                velocity *= FlySpeed;
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.Lerp(GorillaTagger.Instance.rigidbody.linearVelocity, velocity, 0.12875f);

                // Our brains are thinking
                ZeroGravity();
            }

            public static void VelocityBarkFly()
            {
                if (Mathf.Abs(leftJoystick.x) > 0.3 || Mathf.Abs(leftJoystick.y) > 0.3 || Mathf.Abs(rightJoystick.x) > 0.3 || Mathf.Abs(rightJoystick.y) > 0.3)
                    BarkFly();
            }

            public static void HandFly()
            {
                if (rightPrimary)
                {
                    GTPlayer.Instance.transform.position += ControllerUtilities.GetTrueRightHand().forward * (Time.deltaTime * FlySpeed);
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
            }

            public static void FlyTowardsGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        GTPlayer.Instance.transform.position += (lockTarget.transform.position - GorillaTagger.Instance.bodyCollider.transform.position) * (Time.deltaTime * FlySpeed);
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SlingshotFly()
            {
                if (rightPrimary)
                    GorillaTagger.Instance.rigidbody.linearVelocity += GTPlayer.Instance.headCollider.transform.forward * (Time.deltaTime * (FlySpeed * 2));
            }

            public static void ZeroGravitySlingshotFly()
            {
                if (rightPrimary)
                {
                    ZeroGravity();
                    GorillaTagger.Instance.rigidbody.linearVelocity += GTPlayer.Instance.headCollider.transform.forward * (Time.deltaTime * FlySpeed);
                }
            }

            public static float startX = -1f;
            public static float startY = -1f;

            public static float subThingy;
            public static float subThingyZ;

            public static Vector3 lastPosition = Vector3.zero;
            public static void WASDFly()
            {
                bool stationary = !Buttons.GetIndex("Disable Stationary WASD Fly").enabled;

                bool W = Input.GetKey(KeyCode.W);
                bool A = Input.GetKey(KeyCode.A);
                bool S = Input.GetKey(KeyCode.S);
                bool D = Input.GetKey(KeyCode.D);
                bool Space = Input.GetKey(KeyCode.Space);
                bool Ctrl = Input.GetKey(KeyCode.LeftControl);
                bool Shift = Input.GetKey(KeyCode.LeftShift);
                bool Alt = Input.GetKey(KeyCode.LeftAlt);

                bool LeftArrow = Input.GetKey(KeyCode.LeftArrow);
                bool RightArrow = Input.GetKey(KeyCode.RightArrow);
                bool UpArrow = Input.GetKey(KeyCode.UpArrow);
                bool DownArrow = Input.GetKey(KeyCode.DownArrow);

                if (stationary || W || A || S || D || Space || Ctrl)
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;

                if (!menu && GTPlayer.Instance != null)
                {
                    Transform parentTransform = GTPlayer.Instance.GetControllerTransform(false).parent;

                    float turnSpeed = 250f;

                    if (LeftArrow)
                        parentTransform.eulerAngles += new Vector3(0, -turnSpeed, 0) * Time.deltaTime;
                    if (RightArrow)
                        parentTransform.eulerAngles += new Vector3(0, turnSpeed, 0) * Time.deltaTime;
                    if (UpArrow)
                        parentTransform.eulerAngles += new Vector3(-turnSpeed, 0, 0) * Time.deltaTime;
                    if (DownArrow)
                        parentTransform.eulerAngles += new Vector3(turnSpeed, 0, 0) * Time.deltaTime;

                    Mouse mouse = Mouse.current;
                    if (mouse?.rightButton.isPressed ?? false)
                    {
                        const float mouseLookSensitivity = 0.2f;
                        Vector2 delta = mouse.delta.ReadValue();
                        Vector3 euler = parentTransform.eulerAngles;
                        float pitch = euler.x > 180f ? euler.x - 360f : euler.x;
                        float yaw = euler.y + delta.x * mouseLookSensitivity;

                        pitch = Mathf.Clamp(pitch - delta.y * mouseLookSensitivity, -90f, 90f);
                        parentTransform.rotation = Quaternion.Euler(pitch, yaw, euler.z);
                    }
                    else
                    {
                        startX = -1f;
                        startY = -1f;
                    }

                    float speed = FlySpeed;
                    if (Shift)
                        speed *= 2f;
                    else if (Alt)
                        speed /= 2;

                    if (W)
                        GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.forward * (Time.deltaTime * speed);

                    if (S)
                        GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.forward * (Time.deltaTime * -speed);

                    if (A)
                        GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.right * (Time.deltaTime * -speed);

                    if (D)
                        GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.right * (Time.deltaTime * speed);

                    if (Space)
                        GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * speed, 0f);

                    if (Ctrl)
                        GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * -speed, 0f);

                    VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
                }

                if (!W && !A && !S && !D && !Space && !Ctrl && lastPosition != Vector3.zero && stationary)
                    GorillaTagger.Instance.rigidbody.transform.position = lastPosition;
                else
                    lastPosition = GorillaTagger.Instance.rigidbody.transform.position;
            }


            private static float driveSpeed;
            public static int driveInt;
            public static void ChangeDriveSpeed(bool positive = true)
            {
                float[] speedamounts = { 10f, 30f, 50f, 100f, 3f };
                string[] speedNames = { "Normal", "Fast", "Ultra Fast", "The Flash", "Slow", };

                if (positive)
                    driveInt++;
                else
                    driveInt--;

                driveInt %= speedamounts.Length;
                if (driveInt < 0)
                    driveInt = speedamounts.Length - 1;

                driveSpeed = speedamounts[driveInt];
                Buttons.GetIndex("cdSpeed").overlapText = "Change Drive Speed <color=grey>[</color><color=green>" + speedNames[driveInt] + "</color><color=grey>]</color>";
            }

            public static int fastRopesInt;
            public static void ChangeFastRopesSpeed(bool positive = true)
            {
                float[] speedamounts = { 5f, 10f, 30f };
                string[] speedNames = { "Normal", "Fast", "Ultra Fast", };

                if (positive)
                    fastRopesInt++;
                else
                    fastRopesInt--;

                fastRopesInt %= speedamounts.Length;
                if (fastRopesInt < 0)
                    fastRopesInt = speedamounts.Length - 1;

                RopePatch.amplifier = speedamounts[fastRopesInt];
                Buttons.GetIndex("Change Fast Ropes Speed").overlapText = "Change Fast Ropes Speed <color=grey>[</color><color=green>" + speedNames[fastRopesInt] + "</color><color=grey>]</color>";
            }



            public static Vector2 driveLerpDirection = Vector2.zero;
            public static void Drive()
            {
                Vector2 joy = leftJoystick;
                driveLerpDirection = Vector2.Lerp(driveLerpDirection, joy, 0.05f);

                Vector3 addition = GorillaTagger.Instance.bodyCollider.transform.forward * driveLerpDirection.y + GorillaTagger.Instance.bodyCollider.transform.right * driveLerpDirection.x;
                Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out var Ray, 512f, GTPlayer.Instance.locomotionEnabledLayers);
                Vector3 targetVelocity = addition * driveSpeed;

                if (Ray.distance < 0.2f && (Mathf.Abs(driveLerpDirection.x) > 0.05f || Mathf.Abs(driveLerpDirection.y) > 0.05f))
                    GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(targetVelocity.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, targetVelocity.z);
            }

            public static void HardDrive()
            {
                bool elevatedStickyDrive = Buttons.GetIndex("Elevated Sticky Drive").enabled;
                if ((Mathf.Abs(leftJoystick.x) > 0.05f || Mathf.Abs(leftJoystick.y) > 0.05f) && closePosition == Vector3.zero)
                {
                    Vector3 direction = GorillaTagger.Instance.bodyCollider.transform.forward * leftJoystick.y
                                      + GorillaTagger.Instance.bodyCollider.transform.right * leftJoystick.x;

                    Vector3 raycastPosition = GorillaTagger.Instance.bodyCollider.transform.position
                        + Vector3.up * 5f
                        + direction * (Time.deltaTime * driveSpeed);
                    Physics.Raycast(raycastPosition, Vector3.down, out var Ray, 50f, GTPlayer.Instance.locomotionEnabledLayers);

                    Vector3 targetPosition = Ray.point == Vector3.zero ? raycastPosition : Ray.point;

                    TeleportPlayer(targetPosition + Vector3.up * (elevatedStickyDrive ? 0.7f : 0.2f));
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
            }

            private static bool previousDash;
            public static void Dash()
            {
                if (rightPrimary && !previousDash)
                    GorillaTagger.Instance.rigidbody.linearVelocity += GTPlayer.Instance.headCollider.transform.forward * FlySpeed;

                previousDash = rightPrimary;
            }

            private static readonly float revCooldown = 0.5f;
            private static float nextrevTime = 0f;
            public static void ReverseVelocity()
            {
                if (Time.time < nextrevTime)
                    return;

                if (rightPrimary)
                {
                    GorillaTagger.Instance.rigidbody.linearVelocity = -GorillaTagger.Instance.rigidbody.linearVelocity;

                    nextrevTime = Time.time + revCooldown;
                }
            }

            private static float flapTime;
            public static void BirdFly()
            {
                if (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 0.63f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 0.63f)
                    return;

                if (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.rightHandTransform.position) < 1f)
                    return;
                if (Physics.Raycast(GorillaTagger.Instance.bodyCollider.attachedRigidbody.position, Vector3.down, hitInfo: out _, Physics.AllLayers))
                    return;

                UnityEngine.XR.InputDevice LeftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
                UnityEngine.XR.InputDevice RightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

                if (LeftHand.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceVelocity, out Vector3 leftVel) && RightHand.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceVelocity, out Vector3 rightVel))
                {
                    if (Time.time - flapTime < 0.4f) return;

                    if (leftVel.y < -1.2f && rightVel.y < -1.2f)
                    {
                        float force = Mathf.Min(6f * ((Mathf.Abs(leftVel.y) + Mathf.Abs(rightVel.y)) / 2f) / 1.2f, 9f);
                        GorillaTagger.Instance.bodyCollider.attachedRigidbody.AddForce(Vector3.up * force, ForceMode.VelocityChange);

                        flapTime = Time.time;
                    }
                }
            }

            public static void IronMan()
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;

                if (leftPrimary)
                {
                    Vector3 leftForce = FlySpeed * -GorillaTagger.Instance.leftHandTransform.right;
                    rb.AddForce(leftForce * Time.deltaTime, ForceMode.VelocityChange);

                    float hapticStrength = GorillaTagger.Instance.tapHapticStrength / 50f * rb.linearVelocity.magnitude;
                    GorillaTagger.Instance.StartVibration(true, hapticStrength, GorillaTagger.Instance.tapHapticDuration);
                }

                if (rightPrimary)
                {
                    Vector3 rightForce = FlySpeed * GorillaTagger.Instance.rightHandTransform.right;
                    rb.AddForce(rightForce * Time.deltaTime, ForceMode.VelocityChange);

                    float hapticStrength = GorillaTagger.Instance.tapHapticStrength / 50f * rb.linearVelocity.magnitude;
                    GorillaTagger.Instance.StartVibration(false, hapticStrength, GorillaTagger.Instance.tapHapticDuration);
                }
            }


            private static float loaoalsode;
            private static BalloonHoldable GetTargetBalloon()
            {
                foreach (BalloonHoldable balloo in GetAllType<BalloonHoldable>())
                {
                    if (balloo.IsMyItem())
                        return balloo;
                }
                if (Time.time > loaoalsode)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must equip a balloon.");
                    loaoalsode = Time.time + 1f;
                }
                return null;
            }

            public static Vector3 rightgrapplePoint;
            public static Vector3 leftgrapplePoint;
            public static SpringJoint rightjoint;
            public static SpringJoint leftjoint;
            public static bool isLeftGrappling;
            public static bool isRightGrappling;

            public static void SpiderMan()
            {
                if (leftGrab)
                {
                    if (!isLeftGrappling)
                    {
                        isLeftGrappling = true;
                        GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.leftHandTransform.forward * 5f;
                        if (PhotonNetwork.InRoom)
                        {
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 89, true, 999999f);
                        }
                        else
                            VRRig.LocalRig.PlayHandTapLocal(89, true, 999999f);

                        RPCProtection();

                        leftgrapplePoint = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;

                        leftjoint = GorillaTagger.Instance.gameObject.AddComponent<SpringJoint>();
                        leftjoint.autoConfigureConnectedAnchor = false;
                        leftjoint.connectedAnchor = leftgrapplePoint;

                        float leftdistanceFromPoint = Vector3.Distance(GorillaTagger.Instance.rigidbody.position, leftgrapplePoint);

                        leftjoint.maxDistance = leftdistanceFromPoint * 0.8f;
                        leftjoint.minDistance = leftdistanceFromPoint * 0.25f;

                        leftjoint.spring = 10f;
                        leftjoint.damper = 50f;
                        leftjoint.massScale = 12f;
                    }

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    Color thecolor = Color.red;
                    liner.startColor = thecolor; liner.endColor = thecolor; liner.startWidth = 0.025f; liner.endWidth = 0.025f; liner.positionCount = 2; liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
                    liner.SetPosition(1, leftgrapplePoint);
                    liner.material.shader = Shader.Find("GorillaTag/UberShader");
                    Object.Destroy(line, Time.deltaTime);
                }
                else
                {
                    Vector3 EndPosition = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    liner.material.shader = Shader.Find("Sprites/Default");
                    liner.startColor = backgroundColor.GetCurrentColor() - new Color32(0, 0, 0, 128);
                    liner.endColor = backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
                    liner.startWidth = 0.025f;
                    liner.endWidth = 0.025f;
                    liner.positionCount = 2;
                    liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
                    liner.SetPosition(1, EndPosition);
                    Object.Destroy(line, Time.deltaTime);

                    isLeftGrappling = false;
                    Object.Destroy(leftjoint);
                }

                if (rightGrab)
                {
                    if (!isRightGrappling)
                    {
                        isRightGrappling = true;
                        GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.rightHandTransform.forward * 5f;
                        if (PhotonNetwork.InRoom)
                        {
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 89, false, 999999f);
                            RPCProtection();
                        }
                        else
                            VRRig.LocalRig.PlayHandTapLocal(89, false, 999999f);

                        rightgrapplePoint = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;

                        if (rightgrapplePoint == Vector3.zero)
                            rightgrapplePoint = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 512f;

                        rightjoint = GorillaTagger.Instance.gameObject.AddComponent<SpringJoint>();
                        rightjoint.autoConfigureConnectedAnchor = false;
                        rightjoint.connectedAnchor = rightgrapplePoint;

                        float rightdistanceFromPoint = Vector3.Distance(GorillaTagger.Instance.rigidbody.position, rightgrapplePoint);

                        rightjoint.maxDistance = rightdistanceFromPoint * 0.8f;
                        rightjoint.minDistance = rightdistanceFromPoint * 0.25f;

                        rightjoint.spring = 10f;
                        rightjoint.damper = 50f;
                        rightjoint.massScale = 12f;
                    }

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    Color thecolor = Color.red;
                    liner.startColor = thecolor; liner.endColor = thecolor; liner.startWidth = 0.025f; liner.endWidth = 0.025f; liner.positionCount = 2; liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
                    liner.SetPosition(1, rightgrapplePoint);
                    liner.material.shader = Shader.Find("GorillaTag/UberShader");
                    Object.Destroy(line, Time.deltaTime);
                }
                else
                {
                    Vector3 EndPosition = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    liner.material.shader = Shader.Find("Sprites/Default");
                    liner.startColor = backgroundColor.GetCurrentColor() - new Color32(0, 0, 0, 128);
                    liner.endColor = backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
                    liner.startWidth = 0.025f;
                    liner.endWidth = 0.025f;
                    liner.positionCount = 2;
                    liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
                    liner.SetPosition(1, EndPosition);
                    Object.Destroy(line, Time.deltaTime);

                    isRightGrappling = false;
                    Object.Destroy(rightjoint);
                }
            }

            public static void GrapplingHooks()
            {
                if (leftGrab)
                {
                    if (!isLeftGrappling)
                    {
                        isLeftGrappling = true;
                        GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.leftHandTransform.forward * 5f;
                        if (PhotonNetwork.InRoom)
                        {
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 89, true, 999999f);
                        }
                        else
                            VRRig.LocalRig.PlayHandTapLocal(89, true, 999999f);

                        RPCProtection();
                        leftgrapplePoint = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;
                    }
                    else
                        GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(leftgrapplePoint - GorillaTagger.Instance.leftHandTransform.position) * 0.5f;

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    Color thecolor = Color.red;
                    liner.startColor = thecolor; liner.endColor = thecolor; liner.startWidth = 0.025f; liner.endWidth = 0.025f; liner.positionCount = 2; liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
                    liner.SetPosition(1, leftgrapplePoint);
                    liner.material.shader = Shader.Find("GorillaTag/UberShader");
                    Object.Destroy(line, Time.deltaTime);
                }
                else
                {
                    Vector3 EndPosition = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    liner.material.shader = Shader.Find("Sprites/Default");
                    liner.startColor = backgroundColor.GetCurrentColor() - new Color32(0, 0, 0, 128);
                    liner.endColor = backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
                    liner.startWidth = 0.025f;
                    liner.endWidth = 0.025f;
                    liner.positionCount = 2;
                    liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
                    liner.SetPosition(1, EndPosition);
                    Object.Destroy(line, Time.deltaTime);

                    isLeftGrappling = false;
                    Object.Destroy(leftjoint);
                }

                if (rightGrab)
                {
                    if (!isRightGrappling)
                    {
                        isRightGrappling = true;
                        GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.rightHandTransform.forward * 5f;
                        if (PhotonNetwork.InRoom)
                        {
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 89, false, 999999f);
                            RPCProtection();
                        }
                        else
                            VRRig.LocalRig.PlayHandTapLocal(89, false, 999999f);

                        rightgrapplePoint = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;
                    }
                    else
                        GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(rightgrapplePoint - GorillaTagger.Instance.rightHandTransform.position) * 0.5f;

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    Color thecolor = Color.red;
                    liner.startColor = thecolor; liner.endColor = thecolor; liner.startWidth = 0.025f; liner.endWidth = 0.025f; liner.positionCount = 2; liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
                    liner.SetPosition(1, rightgrapplePoint);
                    liner.material.shader = Shader.Find("GorillaTag/UberShader");
                    Object.Destroy(line, Time.deltaTime);
                }
                else
                {
                    Vector3 EndPosition = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;

                    GameObject line = new GameObject("Line");
                    LineRenderer liner = line.AddComponent<LineRenderer>();
                    if (smoothLines)
                    {
                        liner.numCapVertices = 10;
                        liner.numCornerVertices = 5;
                    }
                    liner.material.shader = Shader.Find("Sprites/Default");
                    liner.startColor = backgroundColor.GetCurrentColor() - new Color32(0, 0, 0, 128);
                    liner.endColor = backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
                    liner.startWidth = 0.025f;
                    liner.endWidth = 0.025f;
                    liner.positionCount = 2;
                    liner.useWorldSpace = true;
                    liner.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
                    liner.SetPosition(1, EndPosition);
                    Object.Destroy(line, Time.deltaTime);

                    isRightGrappling = false;
                }
            }

            public static void DisableSpiderMan()
            {
                isLeftGrappling = false;
                Object.Destroy(leftjoint);
                isRightGrappling = false;
                Object.Destroy(rightjoint);
            }

            public static void NetworkedGrappleMods()
            {
                if (Buttons.GetIndex("Spider Man").enabled || Buttons.GetIndex("Grappling Hooks").enabled)
                {
                    if (isLeftGrappling || isRightGrappling)
                    {
                        BalloonHoldable tb = GetTargetBalloon();

                        tb.balloonState = BalloonHoldable.BalloonStates.Normal;
                        tb.maxDistanceFromOwner = float.MaxValue;

                        tb.rigidbodyInstance.isKinematic = true;
                        tb.gameObject.GetComponent<BalloonDynamics>().stringLength = 512f;
                        tb.gameObject.GetComponent<BalloonDynamics>().stringStrength = 512f;
                        tb.gameObject.GetComponent<BalloonDynamics>().enableDynamics = false;

                        if (tb != null)
                        {
                            if (isLeftGrappling || isRightGrappling)
                            {
                                if (!tb.lineRenderer.enabled)
                                    tb.currentState = TransferrableObject.PositionState.InLeftHand;
                            }

                            if (isLeftGrappling)
                            {
                                tb.transform.position = leftgrapplePoint;
                                tb.transform.LookAt(GorillaTagger.Instance.leftHandTransform.position);
                            }
                            else
                            {
                                tb.transform.position = rightgrapplePoint;
                                tb.transform.LookAt(GorillaTagger.Instance.rightHandTransform.position);
                                tb.transform.Rotate(Vector3.left, 90f, Space.Self);
                            }
                        }
                    }
                    else
                    {
                        BalloonHoldable tb = GetTargetBalloon();
                        BalloonHoldable.BalloonStates balloonState = tb.balloonState;

                        if (balloonState != BalloonHoldable.BalloonStates.Pop && balloonState != BalloonHoldable.BalloonStates.Waiting && balloonState != BalloonHoldable.BalloonStates.Refilling && balloonState != BalloonHoldable.BalloonStates.Returning)
                            tb.balloonState = BalloonHoldable.BalloonStates.Normal;

                        tb.rigidbodyInstance.isKinematic = false;
                        tb.gameObject.GetComponent<BalloonDynamics>().stringLength = 0.5f;
                        tb.gameObject.GetComponent<BalloonDynamics>().stringStrength = 0.9f;
                        tb.gameObject.GetComponent<BalloonDynamics>().enableDynamics = true;

                        if (tb != null)
                            tb.currentState = TransferrableObject.PositionState.Dropped;
                    }
                }
            }

            // We present to you: *misery*
            // -- ii & kingofnetflix

            // TODO: Add parallax to cameras to simulate 3D views
            // TODO: Calculate proper velocity, rotation, and position when going through portals instead of cheating and just giving some basic stuff

            public static GameObject portalGun;
            public static GameObject bluePortal;
            public static GameObject orangePortal;
            public static GameObject crosshair;

            public static bool playedOpen;
            public static bool flipped;
            public static bool inPortal;

            public static float portalDelay;
            public static float flipDelay;

            public static bool IsOverlapping(Collider collider, Vector3 center, float radius)
            {
                Vector3 closest = collider.ClosestPoint(center);
                bool centerInside = closest == center;

                float distSqr = (closest - center).sqrMagnitude;
                bool overlaps = distSqr <= radius * radius;

                return centerInside || overlaps;
            }

            public static bool IsOverlapping(Collider colliderA, Collider colliderB, float radius)
            {
                Vector3 center = colliderB.ClosestPoint(colliderA.transform.position);

                Vector3 closest = colliderA.ClosestPoint(colliderB.transform.position);
                bool centerInside = closest == center;

                float distSqr = (closest - center).sqrMagnitude;
                bool overlaps = distSqr <= radius * radius;

                return centerInside || overlaps;
            }

            public static void PortalGun()
            {
                if (portalGun == null)
                {
                    portalGun = LoadObject<GameObject>("PortalGun");
                    portalGun.transform.SetParent(VRRig.LocalRig.rightHandTransform.parent, false);
                    Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portalgun_powerup.ogg", "Audio/Mods/Movement/PortalGun/portalgun_powerup.ogg"), buttonClickVolume / 10f);
                }

                if (portalGun)
                {
                    Transform RayPoint = portalGun.transform.Find("PortalGun/Ray");
                    Physics.Raycast(RayPoint.position, RayPoint.forward, out var ray, 512f, GTPlayer.Instance.locomotionEnabledLayers);

                    if (crosshair == null)
                    {
                        crosshair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        crosshair.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
                        crosshair.GetComponent<Renderer>().material.color = Color.white;
                        Object.Destroy(crosshair.GetComponent<Collider>());
                    }

                    if (crosshair)
                        crosshair.transform.position = ray.point == Vector3.zero ? (RayPoint.transform.position + (RayPoint.transform.forward * 20f)) : ray.point;

                    if (rightTrigger > 0.5f && Time.time > portalDelay)
                    {
                        var portalNotToUse = flipped ? bluePortal : orangePortal;
                        if (portalNotToUse && (Vector3.Distance(ray.point, portalNotToUse.transform.position) < 1f || ray.point == Vector3.zero))
                        {
                            Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portal_invalid.ogg", "Audio/Mods/Movement/PortalGun/portal_invalid.ogg"), buttonClickVolume / 10f);
                            portalDelay = Time.time + 0.5f;
                            return;
                        }
                        Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portalgun_blue.ogg", "Audio/Mods/Movement/PortalGun/portalgun_blue.ogg"), buttonClickVolume / 10f);
                        GameObject portalToUse;
                        if (flipped)
                        {
                            if (orangePortal == null)
                                orangePortal = GetPortal(true);
                            portalToUse = orangePortal;
                        }
                        else
                        {
                            if (bluePortal == null)
                                bluePortal = GetPortal(false);
                            portalToUse = bluePortal;
                        }
                        portalToUse.transform.position = ray.point + ray.normal * 0.075f;
                        portalToUse.transform.rotation = Quaternion.LookRotation(ray.normal, Vector3.up) * Quaternion.Euler(90, 0, 0);
                        CoroutineManager.instance.StartCoroutine(AnimatePortalScale(portalToUse, 0.3f));
                        portalDelay = Time.time + 0.5f;
                    }
                    if (rightGrab && Time.time > flipDelay)
                    {
                        flipped = !flipped;
                        Color32 color = flipped ? new Color32(255, 150, 0, 1) : new Color32(0, 183, 255, 1);
                        portalGun.transform.Find("PortalGun/Light").GetComponent<Renderer>().material.color = color;
                        portalGun.transform.Find("PortalGun/Light/Tube").GetComponent<Renderer>().material.color = color;

                        Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portalgun_fizzle.ogg", "Audio/Mods/Movement/PortalGun/portalgun_fizzle.ogg"), buttonClickVolume / 10f);
                        flipDelay = Time.time + 0.5f;
                    }
                    if (bluePortal && orangePortal)
                    {
                        GameObject blueView = bluePortal.transform.Find("Rim/View").gameObject;
                        GameObject orangeView = orangePortal.transform.Find("Rim/View").gameObject;

                        if (!blueView.activeSelf)
                        {
                            blueView.SetActive(true);
                            bluePortal.transform.Find("Rim/Static").gameObject.SetActive(false);
                            if (Buttons.GetIndex("High Quality Portals").enabled)
                                UpdateCameraRes(bluePortal.transform.Find("Rim/Camera/Eye").GetComponent<Camera>());
                        }

                        if (!orangeView.activeSelf)
                        {
                            orangeView.SetActive(true);
                            orangePortal.transform.Find("Rim/Static").gameObject.SetActive(false);
                            if (Buttons.GetIndex("High Quality Portals").enabled)
                                UpdateCameraRes(orangePortal.transform.Find("Rim/Camera/Eye").GetComponent<Camera>());
                        }

                        if (blueView.activeSelf && orangeView.activeSelf && !playedOpen)
                        {
                            string sound = flipped ? "portal_open1.ogg" : "portal_open2.ogg";
                            Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/{sound}", $"Audio/Mods/Movement/PortalGun/{sound}"), buttonClickVolume / 10f);

                            PortalTrigger blueTrigger = blueView.GetOrAddComponent<PortalTrigger>();
                            PortalTrigger orangeTrigger = orangeView.GetOrAddComponent<PortalTrigger>();

                            blueTrigger.destination = orangePortal;
                            orangeTrigger.destination = bluePortal;

                            playedOpen = true;
                        }
                    }
                    if (rightPrimary && (bluePortal || orangePortal))
                    {
                        Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portal_close.ogg", "Audio/Mods/Movement/PortalGun/portal_close.ogg"), buttonClickVolume / 10f);
                        Object.Destroy(bluePortal);
                        Object.Destroy(orangePortal);
                        playedOpen = false;
                    }
                }

                if (bluePortal && orangePortal)
                {
                    bool goingThrough = false;
                    foreach (GameObject portal in new[] { bluePortal, orangePortal })
                    {
                        if (Vector3.Distance(portal.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 0.6f)
                        {
                            goingThrough = true;
                            break;
                        }
                    }

                    switch (goingThrough)
                    {
                        case true when !inPortal:
                            Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portal_enter1.ogg", "Audio/Mods/Movement/PortalGun/portal_enter1.ogg"), buttonClickVolume / 10f);
                            break;
                        case false when inPortal:
                            Play2DAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portal_exit1.ogg", "Audio/Mods/Movement/PortalGun/portal_exit1.ogg"), buttonClickVolume / 10f);
                            break;
                    }

                    inPortal = goingThrough;

                    GTPlayer.Instance.leftHand.isHolding = false;
                    foreach (GameObject _ in new[] { bluePortal, orangePortal })
                    {
                        if (IsOverlapping(_.transform.Find("Rim/View").GetComponent<Collider>(), ControllerUtilities.GetTrueLeftHand().position, 0.1f))
                        {
                            GTPlayer.Instance.leftHand.isHolding = true;
                            break;
                        }
                    }

                    GTPlayer.Instance.rightHand.isHolding = false;
                    foreach (GameObject _ in new[] { bluePortal, orangePortal })
                    {
                        if (IsOverlapping(_.transform.Find("Rim/View").GetComponent<Collider>(), ControllerUtilities.GetTrueRightHand().position, 0.1f))
                        {
                            GTPlayer.Instance.rightHand.isHolding = true;
                            break;
                        }
                    }

                    GorillaTagger.Instance.bodyCollider.enabled = true;
                    foreach (GameObject _ in new[] { bluePortal, orangePortal })
                    {
                        if (IsOverlapping(_.transform.Find("Rim/View").GetComponent<Collider>(), GTPlayer.Instance.bodyCollider.transform.position, 0.05f))
                        {
                            GTPlayer.Instance.bodyCollider.enabled = false;
                            break;
                        }
                    }
                }
            }

            public static GameObject GetPortal(bool orange)
            {
                GameObject mainObject = LoadObject<GameObject>(orange ? "OrangePortal" : "BluePortal").transform.Find("Portal").gameObject;
                return mainObject;
            }

            public static IEnumerator TeleportPortal(GameObject portal)
            {
                Vector3 velocity = portal.transform.up * GorillaTagger.Instance.rigidbody.linearVelocity.magnitude * 1.2f;
                TeleportPlayer(portal.transform.position + portal.transform.up);
                SetRotation(portal.transform.rotation.eulerAngles.y);
                GorillaTagger.Instance.rigidbody.linearVelocity = velocity;

                float timer = 0f;
                while (timer < 0.1f)
                {
                    GorillaTagger.Instance.bodyCollider.enabled = false;
                    GorillaTagger.Instance.headCollider.enabled = false;

                    GTPlayer.Instance.leftHand.isHolding = true;
                    GTPlayer.Instance.rightHand.isHolding = true;

                    timer += Time.deltaTime;
                    yield return null;
                }

                GorillaTagger.Instance.bodyCollider.enabled = true;
                GorillaTagger.Instance.headCollider.enabled = true;

                GTPlayer.Instance.leftHand.isHolding = false;
                GTPlayer.Instance.rightHand.isHolding = false;

                yield break;
            }

            public static IEnumerator TeleportObject(GameObject obj, GameObject portal)
            {
                LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Movement/PortalGun/portal_exit1.ogg", "Audio/Mods/Movement/PortalGun/portal_exit1.ogg").PlayAt(obj.transform.position, buttonClickSound / 20f);

                if (obj.TryGetComponent(out Rigidbody rigidbody) || obj.TryGetComponentInParent(out rigidbody))
                    rigidbody.linearVelocity = portal.transform.up * rigidbody.linearVelocity.magnitude * 1.2f;
                obj.transform.position = portal.transform.position;
                obj.transform.rotation = Quaternion.LookRotation(portal.transform.up);

                if (!obj.TryGetComponent<Collider>(out var collider))
                    yield break;

                float timer = 0f;
                while (timer < 0.1f)
                {
                    collider.enabled = false;

                    timer += Time.deltaTime;
                    yield return null;
                }

                collider.enabled = true;

                yield break;
            }

            public static IEnumerator AnimatePortalScale(GameObject portal, float duration)
            {
                Vector3 originalScale = portal.transform.localScale;
                portal.transform.localScale = Vector3.zero;

                float timer = 0f;

                while (timer < duration)
                {
                    float t = timer / duration;
                    float sinT = Mathf.Sin(t * Mathf.PI * 0.5f);

                    portal.transform.localScale = Vector3.LerpUnclamped(Vector3.zero, originalScale, sinT);

                    timer += Time.deltaTime;
                    yield return null;
                }

                portal.transform.localScale = originalScale;
            }

            public static void UpdateCameraRes(Camera cam)
            {
                cam.targetTexture.width = cam.targetTexture.width * 5;
                cam.targetTexture.height = cam.targetTexture.height * 5;
            }

            public static void DisablePortalGun()
            {
                Object.Destroy(portalGun);
                Object.Destroy(bluePortal);
                Object.Destroy(orangePortal);
                Object.Destroy(crosshair);
                playedOpen = false;
            }
            public static void UpAndDown()
            {
                if (rightTrigger > 0.5f || rightGrab)
                    ZeroGravity();

                if (rightTrigger > 0.5f)
                    GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.up * (Time.deltaTime * FlySpeed * 3f);

                if (rightGrab)
                    GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.up * (Time.deltaTime * FlySpeed * -3f);
            }

            public static void LeftAndRight()
            {
                if (rightTrigger > 0.5f || rightGrab)
                    ZeroGravity();

                if (rightTrigger > 0.5f)
                    GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.right * (Time.deltaTime * FlySpeed * -3f);

                if (rightGrab)
                    GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.right * (Time.deltaTime * FlySpeed * 3f);
            }

            public static void ForwardsAndBackwards()
            {
                if (rightTrigger > 0.5f || rightGrab)
                    ZeroGravity();

                if (rightTrigger > 0.5f)
                    GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.forward * (Time.deltaTime * FlySpeed * 3f);

                if (rightGrab)
                    GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.forward * (Time.deltaTime * FlySpeed * -3f);
            }

            public static void AutoWalk()
            {
                Vector2 joy = leftJoystick;

                float armLength = 0.45f;
                float animSpeed = 9f;

                if (leftJoystickClick)
                    animSpeed *= 1.5f;

                if (Mathf.Abs(joy.y) > 0.05f || Mathf.Abs(joy.x) > 0.05f)
                {
                    GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.forward * (Mathf.Sin(Time.time * animSpeed) * (joy.y * armLength)) + GorillaTagger.Instance.bodyCollider.transform.right * (Mathf.Sin(Time.time * animSpeed) * (joy.x * armLength) - 0.2f) + new Vector3(0f, -0.3f + Mathf.Cos(Time.time * animSpeed) * 0.2f, 0f);
                    GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.forward * (-Mathf.Sin(Time.time * animSpeed) * (joy.y * armLength)) + GorillaTagger.Instance.bodyCollider.transform.right * (-Mathf.Sin(Time.time * animSpeed) * (joy.x * armLength) + 0.2f) + new Vector3(0f, -0.3f + Mathf.Cos(Time.time * animSpeed) * -0.2f, 0f);
                }
            }

            public static void AutoFunnyRun()
            {
                if (rightGrab)
                {
                    if (bothHands)
                    {
                        float time = Time.frameCount;
                        GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * MathF.Cos(time) / 10 + new Vector3(0, -0.5f - MathF.Sin(time) / 7, 0) + GorillaTagger.Instance.headCollider.transform.right * -0.05f;
                        GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * MathF.Cos(time + 180) / 10 + new Vector3(0, -0.5f - MathF.Sin(time + 180) / 7, 0) + GorillaTagger.Instance.headCollider.transform.right * 0.05f;
                    }
                    else
                    {
                        float time = Time.frameCount;
                        GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * MathF.Cos(time) / 10 + new Vector3(0, -0.5f - MathF.Sin(time) / 7, 0);
                    }
                }
            }

            public static void AutoPinchClimb()
            {
                if (rightGrab)
                {
                    float time = Time.frameCount / 3f;
                    GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.right * (0.4f + MathF.Cos(time) * 0.4f) + GorillaTagger.Instance.headCollider.transform.up * (MathF.Sin(time) * 0.6f) + GorillaTagger.Instance.headCollider.transform.forward * 0.75f;
                    GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.right * -(0.4f + MathF.Cos(time) * 0.4f) + GorillaTagger.Instance.headCollider.transform.up * (MathF.Sin(time) * 0.6f) + GorillaTagger.Instance.headCollider.transform.forward * 0.75f;
                }
            }

            public static void AutoElevatorClimb()
            {
                if (rightGrab)
                {
                    float time = Time.frameCount / 3f;
                    GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.right * (0.4f + MathF.Cos(time) * 0.4f) + GorillaTagger.Instance.headCollider.transform.up * (MathF.Sin(time) * 0.6f) + GorillaTagger.Instance.headCollider.transform.forward * 0.75f;
                }
            }

            private static List<Vector3> posArchive;
            public static Vector3[] GetAllTreeBranchPositions()
            {
                if (posArchive != null)
                    return posArchive.ToArray();

                posArchive = new List<Vector3>();

                Vector3[] TreeBranchOffsets = {
                new Vector3(-2.383f, 3.784f, 0.738f),
                new Vector3(1.55f, 5.559f, -1.56f),
                new Vector3(-2.225f, 7.214f, 0.063f),
                new Vector3(1.365f, 6.62f, 0.82f),
                new Vector3(0.405f, 8.865f, -2.759f),
                new Vector3(-2.227f, 9.763f, 2.071f),
                new Vector3(2.421f, 10.91f, 1.313f),
                new Vector3(1.618f, 13.169f, -1.216f),
                new Vector3(2.175f, 12.959f, -0.229f),
                new Vector3(1.855f, 13.837f, 1.215f),
                new Vector3(-0.265f, 14.953f, 2.935f),
                new Vector3(-2.049f, 14.962f, -1.708f),
                new Vector3(-1.249f, 18.93f, -1.62f),
            };

                string[] SmallTreeTargets = {
                "Environment Objects/LocalObjects_Prefab/Forest/Terrain/SmallTrees/Group1",
                "Environment Objects/LocalObjects_Prefab/Forest/Terrain/SmallTrees/Group2"
            };

                foreach (string SmallTreeTarget in SmallTreeTargets)
                {
                    GameObject TreeGroupGO = GetObject(SmallTreeTarget);

                    for (int i = 0; i < TreeGroupGO.transform.childCount; i++)
                    {
                        GameObject v = TreeGroupGO.transform.GetChild(i).gameObject;

                        Vector3 oldlocalscale = v.transform.localScale;
                        v.transform.localScale *= 5;

                        foreach (Vector3 TreeBranchOffset in TreeBranchOffsets)
                            posArchive.Add(v.transform.TransformPoint(TreeBranchOffset));

                        v.transform.localScale = oldlocalscale;
                    }
                }

                return posArchive.ToArray();
            }

            public static Vector3 leftPos = Vector3.zero;
            public static Vector3 rightPos = Vector3.zero;
            public static bool lastOnBranch;
            public static void AutoBranch()
            {
                bool isOnBranch = false;
                float branchDist = 5f;
                float lerpTime = 0.3f;

                if (rightGrab)
                {
                    float dist = float.MaxValue;
                    Vector3 closeDist = Vector3.zero;
                    Vector3 compareDist = GorillaTagger.Instance.bodyCollider.transform.position;

                    foreach (Vector3 treeBranchPos in GetAllTreeBranchPositions())
                    {
                        float foundDist = Vector3.Distance(compareDist, treeBranchPos);
                        float dot = Vector3.Dot(treeBranchPos - compareDist, GorillaTagger.Instance.bodyCollider.transform.right);

                        if (foundDist < dist && dot > 0)
                        {
                            dist = foundDist;
                            closeDist = treeBranchPos;
                        }
                    }

                    if (dist < branchDist)
                    {
                        isOnBranch = true;
                        rightPos = Vector3.Lerp(rightPos, closeDist, lerpTime);
                    }
                    else
                        rightPos = Vector3.Lerp(rightPos, GorillaTagger.Instance.rightHandTransform.position, lerpTime);

                    GorillaTagger.Instance.rightHandTransform.position = rightPos;

                    Vector3 lastFoundDist = closeDist;
                    dist = float.MaxValue;
                    closeDist = Vector3.zero;
                    compareDist = GorillaTagger.Instance.bodyCollider.transform.position;

                    foreach (Vector3 treeBranchPos in GetAllTreeBranchPositions())
                    {
                        float foundDist = Vector3.Distance(compareDist, treeBranchPos);
                        float dot = Vector3.Dot(treeBranchPos - compareDist, GorillaTagger.Instance.bodyCollider.transform.right);

                        if (foundDist < dist && treeBranchPos != lastFoundDist && dot < 0)
                        {
                            dist = foundDist;
                            closeDist = treeBranchPos;
                        }
                    }

                    if (dist < branchDist)
                    {
                        isOnBranch = true;
                        leftPos = Vector3.Lerp(leftPos, closeDist, lerpTime);
                    }
                    else
                        leftPos = Vector3.Lerp(leftPos, GorillaTagger.Instance.leftHandTransform.position, lerpTime);

                    GorillaTagger.Instance.leftHandTransform.position = leftPos;
                }
                else
                {
                    leftPos = GorillaTagger.Instance.leftHandTransform.position;
                    rightPos = GorillaTagger.Instance.rightHandTransform.position;
                }

                if (isOnBranch)
                    GorillaTagger.Instance.rigidbody.linearVelocity = GTPlayer.Instance.headCollider.transform.forward * autoBranchSpeed;

                switch (isOnBranch)
                {
                    case true when !lastOnBranch:
                        UpdateClipColliders(false);
                        break;
                    case false when lastOnBranch:
                        UpdateClipColliders(true);
                        break;
                }

                lastOnBranch = isOnBranch;
            }

            public static void ForceTagFreeze() =>
                GTPlayer.Instance.disableMovement = true;

            public static void NoTagFreeze() =>
                GTPlayer.Instance.disableMovement = false;
            public static void FeatherFalling()
            {
                Rigidbody rb = GorillaTagger.Instance.rigidbody;

                if (rb.linearVelocity.magnitude > 0.1f || !GorillaTagger.Instance.IsGrounded(0.2f))
                {
                    Vector3 velocityAdjustment = rb.linearVelocity * 4;
                    rb.linearVelocity -= velocityAdjustment * Time.fixedDeltaTime;

                    if (GorillaTagger.Instance.IsGrounded() && rb.linearVelocity.y < 0)
                    {
                        rb.linearVelocity = new Vector3(rb.linearVelocity.x,
                                                    Mathf.Max(rb.linearVelocity.y, -2f),
                                                    rb.linearVelocity.z);
                    }
                }
            }
            public static void LowGravity() =>
                GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 6.66f, ForceMode.Acceleration);

            public static void ZeroGravity() =>
                GorillaTagger.Instance.rigidbody.AddForce(-Physics.gravity, ForceMode.Acceleration);

            public static void HighGravity() =>
                GorillaTagger.Instance.rigidbody.AddForce(Vector3.down * 7.77f, ForceMode.Acceleration);

            public static void ReverseGravity()
            {
                GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 19.62f, ForceMode.Acceleration);
                if (GTPlayer.Instance != null)
                    GTPlayer.Instance.GetControllerTransform(false).parent.rotation = Quaternion.Euler(180f, 0f, 0f);
            }

            public static void UnflipCharacter()
            {
                if (GTPlayer.Instance != null)
                    GTPlayer.Instance.GetControllerTransform(false).parent.rotation = Quaternion.identity;
            }

            private static readonly List<object[]> playerPositions = new List<object[]>();
            public static void Rewind()
            {
                if (rightTrigger > 0.5f)
                {
                    if (playerPositions.Count > 0)
                    {
                        object[] targetPos = playerPositions[^1];

                        TeleportPlayer((Vector3)targetPos[0]);

                        GorillaTagger.Instance.leftHandTransform.position = (Vector3)targetPos[1];
                        GorillaTagger.Instance.leftHandTransform.rotation = (Quaternion)targetPos[2];

                        GorillaTagger.Instance.rightHandTransform.position = (Vector3)targetPos[3];
                        GorillaTagger.Instance.rightHandTransform.rotation = (Quaternion)targetPos[4];

                        GorillaTagger.Instance.rigidbody.linearVelocity = (Vector3)targetPos[5] * -1f;

                        playerPositions.RemoveAt(playerPositions.Count - 1);
                    }
                }
                else
                {
                    playerPositions.Add(new object[] {
                    GorillaTagger.Instance.bodyCollider.transform.position,

                    GorillaTagger.Instance.leftHandTransform.position,
                    GorillaTagger.Instance.leftHandTransform.rotation,

                    GorillaTagger.Instance.rightHandTransform.position,
                    GorillaTagger.Instance.rightHandTransform.rotation,

                    GorillaTagger.Instance.rigidbody.linearVelocity
                });

                    if (playerPositions.Count > 8640)
                        playerPositions.RemoveAt(0);
                }
            }

            public static void ClearRewind() => playerPositions.Clear();

            public static float macroPlaybackRange = 1f;
            public static int macroPlaybackRangeIndex = 1;
            public static void ChangeMacroPlaybackRange(bool positive = true)
            {
                float[] rangeAmounts = { 0.5f, 1f, 2f, 3f, 0.25f };
                string[] rangeNames = { "Small", "Normal", "Large", "Extra Large", "Extra Small", };

                if (positive)
                    macroPlaybackRangeIndex++;
                else
                    macroPlaybackRangeIndex--;

                macroPlaybackRangeIndex %= rangeNames.Length;
                if (macroPlaybackRangeIndex < 0)
                    macroPlaybackRangeIndex = rangeNames.Length - 1;

                macroPlaybackRange = rangeAmounts[macroPlaybackRangeIndex];

                ButtonInfo rangeButton = Buttons.GetIndex("Change Macro Playback Range");
                if (rangeButton != null)
                    rangeButton.overlapText = "Change Macro Playback Range <color=grey>[</color><color=green>" + rangeNames[macroPlaybackRangeIndex] + "</color><color=grey>]</color>";
            }

            public struct PlayerPosition
            {
                public Vector3 position;
                public Vector3 velocity;

                public (Vector3 position, Quaternion rotation) leftHand;
                public (Vector3 position, Quaternion rotation) rightHand;

                public bool leftGrip;
                public bool rightGrip;

                public bool leftTrigger;
                public bool rightTrigger;

                public readonly void MoveTo()
                {
                    TeleportPlayer(position);
                    GorillaTagger.Instance.rigidbody.linearVelocity = velocity;

                    GorillaTagger.Instance.leftHandTransform.position = leftHand.position;
                    GorillaTagger.Instance.leftHandTransform.rotation = leftHand.rotation;

                    GorillaTagger.Instance.rightHandTransform.position = rightHand.position;
                    GorillaTagger.Instance.rightHandTransform.rotation = rightHand.rotation;

                    ControllerInputPoller.instance.leftControllerGripFloat = leftGrip ? 1f : 0f;
                    ControllerInputPoller.instance.rightControllerGripFloat = rightGrip ? 1f : 0f;

                    ControllerInputPoller.instance.leftControllerIndexFloat = leftTrigger ? 1f : 0f;
                    ControllerInputPoller.instance.rightControllerIndexFloat = rightTrigger ? 1f : 0f;
                }

                public static PlayerPosition CurrentPosition() =>
                    new PlayerPosition
                    {
                        position = GorillaTagger.Instance.bodyCollider.transform.position,
                        velocity = GorillaTagger.Instance.rigidbody.linearVelocity,

                        leftHand = (GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.leftHandTransform.rotation),
                        rightHand = (GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation),

                        leftGrip = leftGrab,
                        rightGrip = rightGrab,

                        leftTrigger = false, // Main.leftTrigger > 0.5f, Disable due to being macro button
                        rightTrigger = Main.rightTrigger > 0.5f
                    };

                public readonly JObject ToJObject() => new JObject
                {
                    ["position"] = Vec3ToJObject(position),
                    ["velocity"] = Vec3ToJObject(velocity),

                    ["leftHand"] = new JObject
                    {
                        ["position"] = Vec3ToJObject(leftHand.position),
                        ["rotation"] = QuatToJObject(leftHand.rotation)
                    },
                    ["rightHand"] = new JObject
                    {
                        ["position"] = Vec3ToJObject(rightHand.position),
                        ["rotation"] = QuatToJObject(rightHand.rotation)
                    },
                    ["leftGrip"] = leftGrip,
                    ["rightGrip"] = rightGrip,
                    ["leftTrigger"] = leftTrigger,
                    ["rightTrigger"] = rightTrigger
                };

                public static PlayerPosition FromJObject(JObject obj)
                {
                    var position = new PlayerPosition
                    {
                        position = JObjectToVec3((JObject)obj["position"]),
                        velocity = JObjectToVec3((JObject)obj["velocity"]),

                        leftHand = (
                            JObjectToVec3((JObject)obj["leftHand"]["position"]),
                            JObjectToQuat((JObject)obj["leftHand"]["rotation"])
                        ),
                        rightHand = (
                            JObjectToVec3((JObject)obj["rightHand"]["position"]),
                            JObjectToQuat((JObject)obj["rightHand"]["rotation"])
                        )
                    };

                    if (obj["leftGrip"] != null)
                        position.leftGrip = (bool)obj["leftGrip"];

                    if (obj["rightGrip"] != null)
                        position.rightGrip = (bool)obj["rightGrip"];

                    if (obj["leftTrigger"] != null)
                        position.leftTrigger = (bool)obj["leftTrigger"];

                    if (obj["rightTrigger"] != null)
                        position.rightTrigger = (bool)obj["rightTrigger"];

                    return position;
                }

                private static JObject Vec3ToJObject(Vector3 v) =>
                    new JObject { ["x"] = v.x, ["y"] = v.y, ["z"] = v.z };

                private static Vector3 JObjectToVec3(JObject obj) =>
                    new Vector3((float)obj["x"], (float)obj["y"], (float)obj["z"]);

                private static JObject QuatToJObject(Quaternion q) =>
                    new JObject { ["x"] = q.x, ["y"] = q.y, ["z"] = q.z, ["w"] = q.w };

                private static Quaternion JObjectToQuat(JObject obj) =>
                    new Quaternion((float)obj["x"], (float)obj["y"], (float)obj["z"], (float)obj["w"]);
            }

            public struct Macro
            {
                public List<PlayerPosition> positions;
                public float macroStepDuration;
                public string name;
                public bool enabled;

                public readonly string DumpJSON()
                {
                    var obj = new JObject
                    {
                        ["name"] = name,
                        ["enabled"] = enabled,
                        ["positions"] = new JArray(positions.ConvertAll(p => p.ToJObject())),
                        ["step-time"] = macroStepDuration
                    };

                    return obj.ToString();
                }

                public static Macro LoadJSON(string json)
                {
                    JObject obj = JObject.Parse(json);

                    var macro = new Macro
                    {
                        name = obj.TryGetValue("name", out JToken nameToken) ? (string)nameToken : null,
                        enabled = obj.TryGetValue("enabled", out JToken enabledToken) && (bool?)enabledToken == true,
                        positions = new List<PlayerPosition>()
                    };

                    JArray positionArray = obj["positions"] as JArray;
                    if (positionArray != null)
                    {
                        foreach (JToken token in positionArray)
                        {
                            if (token is JObject positionObject)
                                macro.positions.Add(PlayerPosition.FromJObject(positionObject));
                        }
                    }

                    float stepDuration = obj.TryGetValue("step-time", out JToken stepTimeToken) ? ((float?)stepTimeToken ?? defaultMacroStep) : defaultMacroStep;
                    macro.macroStepDuration = stepDuration > 0f ? stepDuration : defaultMacroStep;

                    return macro;
                }
            }

            public static string FormatMacroName(string input)
            {
                if (string.IsNullOrEmpty(input))
                    return input;

                StringBuilder result = new StringBuilder();
                foreach (char c in input)
                    result.Append(char.IsLetterOrDigit(c) ? c : '-');

                return result.ToString();
            }

            public static Dictionary<string, Macro> macros = new Dictionary<string, Macro>();

            public static string MacrosDirectory =>
                Path.GetFullPath($"{PluginInfo.BaseDirectory}/Macros");

            private static int failedMacroLoads;

            public static void LoadMacros()
            {
                macros.Clear();
                failedMacroLoads = 0;

                string directory = MacrosDirectory;
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                string[] files = Directory.GetFiles(directory);
                for (int i = 0; i < files.Length; i++)
                {
                    string file = files[i];
                    if (!file.EndsWith(".json")) continue;

                    string fileName = Path.GetFileNameWithoutExtension(file);
                    try
                    {
                        Macro loadedMacro = Macro.LoadJSON(File.ReadAllText(file));
                        if (string.IsNullOrEmpty(loadedMacro.name))
                            loadedMacro.name = fileName;

                        macros[fileName] = loadedMacro;
                    }
                    catch (Exception exception)
                    {
                        failedMacroLoads++;
                        LogManager.LogError($"Failed to load macro {fileName}: {exception.Message}");
                    }
                }

                List<ButtonInfo> buttons = new List<ButtonInfo>
            {
                new ButtonInfo { buttonText = "Exit Macros", method =() => Buttons.CurrentCategoryName = "Movement Mods", isTogglable = false, toolTip = "Returns you back to the movement mods."},
            };

                if (macros.Count == 0)
                    buttons.Add(new ButtonInfo { buttonText = "No Macros Found", overlapText = failedMacroLoads > 0 ? $"{failedMacroLoads} macro file(s) failed to load" : "Record one with the Record button", label = true });

                foreach (KeyValuePair<string, Macro> macroData in macros)
                {
                    Macro macro = macroData.Value;
                    string macroName = macroData.Key;

                    buttons.Add(new ButtonInfo { buttonText = $"Macro{macroName}", overlapText = macro.name, enabled = macro.enabled, enableMethod = () => ToggleMacro(macroName, true), method = () => ExecuteMacroButton(macro), disableMethod = () => ToggleMacro(macroName, false), toolTip = $"Toggles on and off the {macro.name} macro. Hold <color=green>right trigger</color> near where the recording started to play it." });
                }

                buttons.AddRange(new[]
                {
                new ButtonInfo { buttonText = "Record <color=grey>[</color><color=green>T</color><color=grey>]</color>", method = RecordMacro, toolTip = "Record your macros with your <color=green>left trigger</color>." },
                new ButtonInfo { buttonText = "Open Macros Folder", method = OpenMacrosFolder, isTogglable = false, toolTip = "Opens the folder your macros are saved in." },
                new ButtonInfo { buttonText = "Reload Macros", method = LoadMacros, isTogglable = false, toolTip = "Reloads your macros." },
                new ButtonInfo { buttonText = "Disable Macros", enableMethod =() => disableMacros = true, disableMethod =() => disableMacros = false, toolTip = "Disables all macros." }
            });
                Buttons.buttons[Buttons.GetCategory("Macros")] = buttons.ToArray();

                if (failedMacroLoads > 0)
                    NotificationManager.SendNotification($"<color=grey>[</color><color=red>MACROS</color><color=grey>]</color> {failedMacroLoads} macro file(s) could not be loaded. Check the console for details.", 5000);
            }

            public static void OpenMacrosFolder()
            {
                string filePath = MacrosDirectory;
                if (!Directory.Exists(filePath))
                    Directory.CreateDirectory(filePath);

                Process.Start(filePath);
            }

            public static void ToggleMacro(string macroName, bool enabled)
            {
                if (!macros.TryGetValue(macroName, out Macro macro))
                    return;

                macro.enabled = enabled;
                macros[macroName] = macro;

                string filePath = Path.Combine(MacrosDirectory, macroName + ".json");
                try
                {
                    File.WriteAllText(filePath, macro.DumpJSON());
                }
                catch (Exception exception)
                {
                    LogManager.LogError($"Failed to save macro {macroName}: {exception.Message}");
                }
            }

            public static bool recordingMacro;
            public static float positionDelay;
            public const float defaultMacroStep = 0.05f;
            public static List<PlayerPosition> recordingData = new List<PlayerPosition>();

            public static void RecordMacro()
            {
                if (leftTrigger > 0.5f)
                {
                    if (!recordingMacro)
                    {
                        recordingData.Clear();
                        recordingMacro = true;

                        NotificationManager.SendNotification("<color=grey>[</color><color=green>RECORDING</color><color=grey>]</color> Started recording...");
                    }

                    ControllerInputPoller.instance.leftControllerIndexFloat = 0f;

                    if (recordingMacro && Time.time > positionDelay)
                    {
                        positionDelay = Time.time + defaultMacroStep;
                        recordingData.Add(PlayerPosition.CurrentPosition());
                    }

                    if (recordingMacro && recordingData.Count > 0)
                        VisualizePlayerPosition(recordingData[0], Color.green);
                }
                else
                {
                    if (recordingMacro)
                    {
                        recordingMacro = false;

                        NotificationManager.SendNotification("<color=grey>[</color><color=green>RECORDING</color><color=grey>]</color> Stopped recording.");
                        FinalizeRecording();
                    }
                }
            }

            public static void FinalizeRecording()
            {
                List<PlayerPosition> savedRecordingData = recordingData;
                recordingData = new List<PlayerPosition>();

                if (savedRecordingData.Count == 0)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>RECORDING</color><color=grey>]</color> That recording was too short to save.", 5000);
                    return;
                }

                Prompt("Would you like to save your macro?", () =>
                {
                    PromptText("Please name your macro:", () =>
                    {
                        string name = keyboardInput;
                        if (name.IsNullOrEmpty())
                            name = $"Macro #{macros.Count + 1}";

                        Macro macro = new Macro
                        {
                            name = name,
                            positions = savedRecordingData,
                            enabled = true,
                            macroStepDuration = defaultMacroStep
                        };

                        string filePath = Path.Combine(MacrosDirectory, FormatMacroName(name) + ".json");

                        try
                        {
                            File.WriteAllText(filePath, macro.DumpJSON());
                            LoadMacros();

                            NotificationManager.SendNotification($"<color=grey>[</color><color=green>RECORDING</color><color=grey>]</color> Saved {name} to your macros folder.", 5000);
                        }
                        catch (Exception exception)
                        {
                            LogManager.LogError($"Failed to save macro {name}: {exception.Message}");
                            NotificationManager.SendNotification("<color=grey>[</color><color=red>RECORDING</color><color=grey>]</color> Could not save your macro. Check the console for details.", 5000);
                        }
                    }, null, "Done", "Cancel");
                });
            }

            public static Coroutine activeMacro;
            public static IEnumerator PlayMacro(Macro macro, int startFromPosition = 0)
            {
                if (macro.positions == null || macro.positions.Count == 0 || macro.macroStepDuration <= 0f)
                    yield break;

                List<PlayerPosition> positions = macro.positions;
                PlayerPosition startPosition = PlayerPosition.CurrentPosition();

                if (startFromPosition > 0 && startFromPosition < positions.Count)
                    positions = positions.GetRange(startFromPosition, positions.Count - startFromPosition);

                if (positions.Count == 0)
                    yield break;

                float macroStartTime = Time.time;
                float macroEndTime = positions.Count * macro.macroStepDuration;

                while (Time.time < macroStartTime + macroEndTime)
                {
                    if (rightTrigger < 0.5f)
                    {
                        StopMacro();
                        yield break;
                    }

                    float elapsed = Time.time - macroStartTime;
                    float stepElapsed = elapsed % macro.macroStepDuration;

                    int currentMacroPosition = Mathf.FloorToInt(elapsed / macro.macroStepDuration);

                    currentMacroPosition = Mathf.Clamp(currentMacroPosition, 0, positions.Count - 1);

                    PlayerPosition lastPosition = currentMacroPosition - 1 < 0 ? startPosition : positions[currentMacroPosition - 1];
                    PlayerPosition currentPosition = positions[currentMacroPosition];

                    float t = stepElapsed / macro.macroStepDuration;
                    Vector3 position = lastPosition.position.Lerp(currentPosition.position, t);
                    TeleportPlayer(position);
                    VRRig.LocalRig.transform.position = position;

                    GorillaTagger.Instance.rigidbody.linearVelocity = lastPosition.velocity.Lerp(currentPosition.velocity, t);

                    GorillaTagger.Instance.leftHandTransform.position = lastPosition.leftHand.position.Lerp(currentPosition.leftHand.position, t);
                    GorillaTagger.Instance.leftHandTransform.rotation = lastPosition.leftHand.rotation.Lerp(currentPosition.leftHand.rotation, t);

                    GorillaTagger.Instance.rightHandTransform.position = lastPosition.rightHand.position.Lerp(currentPosition.rightHand.position, t);
                    GorillaTagger.Instance.rightHandTransform.rotation = lastPosition.rightHand.rotation.Lerp(currentPosition.rightHand.rotation, t);

                    ControllerInputPoller.instance.leftControllerGripFloat = Mathf.Lerp(lastPosition.leftGrip ? 1f : 0f, currentPosition.leftGrip ? 1f : 0f, t);
                    ControllerInputPoller.instance.rightControllerGripFloat = Mathf.Lerp(lastPosition.rightGrip ? 1f : 0f, currentPosition.rightGrip ? 1f : 0f, t);
                    ControllerInputPoller.instance.leftControllerIndexFloat = Mathf.Lerp(lastPosition.leftTrigger ? 1f : 0f, currentPosition.leftTrigger ? 1f : 0f, t);
                    // Unity race condition bug. Fuck you. ControllerInputPoller.instance.rightControllerIndexFloat = Mathf.Lerp(lastPosition.rightTrigger ? 1f : 0f, currentPosition.rightTrigger ? 1f : 0f, t);

                    NotificationManager.information["Macro Time"] = $"{macroEndTime - elapsed:F1}s";
                    NotificationManager.information["Macro Name"] = macro.name;

                    yield return null;

                    if (currentMacroPosition + (int)(1 / macro.macroStepDuration) < positions.Count)
                    {
                        PlayerPosition futurePosition = positions[currentMacroPosition + (int)(1 / macro.macroStepDuration)];
                        VisualizePositionCoroutine(futurePosition, Color.cyan);
                    }
                    else
                        RemovePosition(Color.cyan);

                    VisualizePositionCoroutine(positions[^1], Color.red);
                }

                StopMacro();
                yield break;
            }

            public static void StopMacro()
            {
                if (activeMacro != null)
                {
                    CoroutineManager.instance.StopCoroutine(activeMacro);
                    activeMacro = null;
                }

                NotificationManager.information.Remove("Macro Time");
                NotificationManager.information.Remove("Macro Name");

                RemovePosition(Color.cyan);
                RemovePosition(Color.red);
            }

            public static void VisualizePlayerPosition(PlayerPosition position, Color color, float alpha = 0.15f)
            {
                Visuals.VisualizeCube(position.position, Quaternion.LookRotation(position.velocity), new Vector3(0.1f, 0.1f, 0.25f), color, alpha);
                Visuals.VisualizeCube(position.position + position.velocity.normalized * 0.125f, Quaternion.LookRotation(position.velocity), new Vector3(0.15f, 0.15f, 0.05f), color, alpha);
                Visuals.VisualizeAura(position.leftHand.position, 0.15f, color, null, alpha);
                Visuals.VisualizeAura(position.rightHand.position, 0.15f, color, null, alpha);
            }

            // Unity decided to vomit on my day and not let me run my VisualizeCube or VisualizeAura methods properly, so here's my bad workaround.
            public static Dictionary<Color, (GameObject head, GameObject leftHand, GameObject rightHand)> positions = new Dictionary<Color, (GameObject head, GameObject leftHand, GameObject rightHand)>();
            public static void VisualizePositionCoroutine(PlayerPosition position, Color color)
            {
                if (!positions.TryGetValue(color, out var data))
                {
                    data = (Visuals.VisualizeCubeObject(position.position, Quaternion.LookRotation(position.velocity), new Vector3(0.1f, 0.1f, 0.25f), color), Visuals.VisualizeAuraObject(position.leftHand.position, 0.15f, color), Visuals.VisualizeAuraObject(position.rightHand.position, 0.15f, color));
                    positions[color] = data;
                }

                data.head.transform.position = position.position;
                data.head.transform.rotation = Quaternion.LookRotation(position.velocity);
                data.leftHand.transform.position = position.leftHand.position;
                data.rightHand.transform.position = position.rightHand.position;
            }

            public static void RemovePosition(Color color)
            {
                if (positions.TryGetValue(color, out var data))
                {
                    Object.Destroy(data.head);
                    Object.Destroy(data.leftHand);
                    Object.Destroy(data.rightHand);

                    positions.Remove(color);
                }
            }

            public static bool midpointMacros;
            public static bool didMacro;
            public static bool directionBased;
            public static bool disableMacros;
            public static void ExecuteMacroButton(Macro macro)
            {
                if (disableMacros)
                    return;

                if (macro.positions == null || macro.positions.Count == 0)
                {
                    activeMacro = null;
                    didMacro = false;
                    return;
                }

                Vector3 currentPosition = GorillaTagger.Instance.bodyCollider.transform.position;

                didMacro = midpointMacros && (didMacro
                    ? rightTrigger >= 0.5f
                    : activeMacro != null);

                if (rightTrigger < 0.5f || activeMacro != null || didMacro)
                    return;

                int position = 0;
                if (midpointMacros)
                {
                    position = macro.positions
                        .Select((position, index) => new { position, index, distance = Vector3.Distance(currentPosition, position.position) })
                        .OrderBy(x => x.distance)
                        .FirstOrDefault()
                        .index;
                }

                PlayerPosition startPosition = macro.positions[position];
                bool doMacro = !directionBased || (GorillaTagger.Instance.rigidbody.linearVelocity.magnitude > 2f && Vector3.Angle(startPosition.velocity.normalized, GorillaTagger.Instance.rigidbody.linearVelocity.normalized) < 70f);

                VisualizePlayerPosition(startPosition, doMacro ? buttonColors[1].GetCurrentColor() : Color.white, doMacro ? 0.15f : 0.05f);
                switch (doMacro)
                {
                    case true:
                        Visuals.VisualizeAura(startPosition.position, 1f, buttonColors[1].GetCurrentColor(), null, 0.05f);
                        break;
                    case false:
                        return;
                }

                if (Vector3.Distance(currentPosition, startPosition.position) < macroPlaybackRange)
                    activeMacro = CoroutineManager.instance.StartCoroutine(PlayMacro(macro, position));
            }

            private static Vector3 walkPos;
            private static Vector3 walkNormal;

            public static int wallWalkStrengthIndex = 2;
            private static float wallWalkStrength = 9.81f;

            public static bool leftWallWalk;
            public static bool bothWallWalk;

            public static void ChangeWallWalkStrength(bool positive = true)
            {
                float[] strengthAmounts = { 2f, 5f, 9.81f, 15f, 50f };
                string[] strengthNames = { "Very Weak", "Weak", "Normal", "Strong", "Very Strong" };

                if (positive)
                    wallWalkStrengthIndex++;
                else
                    wallWalkStrengthIndex--;

                wallWalkStrengthIndex %= strengthAmounts.Length;
                if (wallWalkStrengthIndex < 0)
                    wallWalkStrengthIndex = strengthAmounts.Length - 1;

                wallWalkStrength = strengthAmounts[wallWalkStrengthIndex];

                Buttons.GetIndex("Change Wall Walk Strength").overlapText = "Change Wall Walk Strength <color=grey>[</color><color=green>" + strengthNames[wallWalkStrengthIndex] + "</color><color=grey>]</color>";
            }

            public static void WallWalk()
            {
                if (GTPlayer.Instance.IsHandTouching(true) || GTPlayer.Instance.IsHandTouching(false))
                {
                    RaycastHit ray = GTPlayer.Instance.lastHitInfoHand;
                    walkPos = ray.point;
                    walkNormal = ray.normal;
                }

                bool wallWalkKey =
                    bothWallWalk ? leftGrab || rightGrab :
                    leftWallWalk ? leftGrab : rightGrab;

                if (walkPos != Vector3.zero && wallWalkKey)
                {
                    GorillaTagger.Instance.rigidbody.AddForce(walkNormal * -wallWalkStrength, ForceMode.Acceleration);
                    ZeroGravity();
                }
            }

            // Credits to Intelligence for the idea (You can't code a mod menu, but you are insanely good at making competitive cheats)
            public static void LegitimateWallWalk()
            {
                float range = 0.2f;
                float power = -2f;

                if (leftGrab && (leftWallWalk || bothHands))
                {
                    RaycastHit ray = GTPlayer.Instance.lastHitInfoHand;

                    if (Physics.Raycast(ControllerUtilities.GetTrueLeftHand().position, -ray.normal, out var Ray, range, GTPlayer.Instance.locomotionEnabledLayers))
                        GorillaTagger.Instance.rigidbody.AddForce(Ray.normal * power, ForceMode.Acceleration);
                }

                if (rightGrab && (!leftWallWalk || bothHands))
                {
                    RaycastHit ray = GTPlayer.Instance.lastHitInfoHand;

                    if (Physics.Raycast(ControllerUtilities.GetTrueRightHand().position, -ray.normal, out var Ray, range, GTPlayer.Instance.locomotionEnabledLayers))
                        GorillaTagger.Instance.rigidbody.AddForce(Ray.normal * power, ForceMode.Acceleration);
                }
            }

            public static void SpiderWalk()
            {
                if (GTPlayer.Instance.IsHandTouching(true) || GTPlayer.Instance.IsHandTouching(false))
                {
                    RaycastHit ray = GTPlayer.Instance.lastHitInfoHand;
                    walkPos = ray.point;
                    walkNormal = ray.normal;
                }

                if (walkPos != Vector3.zero)
                {
                    GorillaTagger.Instance.rigidbody.AddForce(walkNormal * -9.81f, ForceMode.Acceleration);
                    GTPlayer.Instance.GetControllerTransform(false).parent.rotation = Quaternion.Lerp(GTPlayer.Instance.GetControllerTransform(false).parent.rotation, Quaternion.LookRotation(walkNormal) * Quaternion.Euler(90f, 0f, 0f), Time.deltaTime);
                    ZeroGravity();
                }
            }

            public static void TeleportToRandom()
            {
                closePosition = Vector3.zero;
                TeleportPlayer(GetRandomVRRig(false).transform.position);
                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
            }

            public static void TeleportToPlayer(NetPlayer plr) => TeleportPlayer(GetVRRigFromPlayer(plr).headMesh.transform.position);

            public static void ExitTeleportToMap()
            {
                Buttons.CurrentCategoryName = "Movement Mods";
                pageNumber = rememberPageNumber;
            }

            private static int rememberPageNumber;
            public static readonly string[][] mapData = {
            new[] // Forest
            {
                "Forest",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/TreeRoomSpawnForestZone",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Forest, Tree Exit"
            },
            new[] // City
            {
                "City",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/ForestToCity",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - City Front"
            },
            new[] // Canyons
            {
                "Canyons",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/ForestCanyonTransition",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Canyon"
            },
            new[] // Clouds
            {
                "Clouds",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/CityToSkyJungle",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Clouds From Computer"
            },
            new[] // Caves
            {
                "Caves",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/ForestToCave",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Cave"
            },
            new[] // Beach
            {
                "Beach",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/BeachToForest",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Beach for Computer"
            },
            new[] // Mountains
            {
                "Mountains",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/CityToMountain",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Mountain"
            },
            new[] // Basement
            {
                "Basement",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/CityToBasement",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Basement For Computer"
            },
            new[] // Metropolis
            {
                "Metropolis",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/MetropolisOnly",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Metropolis from Computer"
            },
            new[] // Arcade
            {
                "Arcade",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/CityToArcade",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - City frm Arcade"
            },
            new []
            {
                "Critters",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/CityCrittersTransition",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - City from Critters"
            },
            new[] // Rotating
            {
                "Rotating",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/CityToRotating",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Rotating Map"
            },
            new[] // Bayou
            {
                "Bayou",
                "Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/BayouOnly",
                "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - BayouComputer2"
            },
            new[] // Virtual Stump
            {
                "Virtual Stump",
                "VSTUMP",
                "VSTUMP"
            },
        };

            public static void EnterTeleportToMap() // Credits to Malachi for the positions
            {
                rememberPageNumber = pageNumber;

                List<ButtonInfo> tpbuttons = new List<ButtonInfo> { new ButtonInfo { buttonText = "Exit Teleport to Map", method = ExitTeleportToMap, isTogglable = false, toolTip = "Returns you back to the movement mods." } };

                foreach (string[] Data in mapData)
                    tpbuttons.Add(new ButtonInfo { buttonText = "TeleportMap" + tpbuttons.Count, overlapText = Data[0], method = () => TeleportToMap(Data[1], Data[2]), isTogglable = false, toolTip = "Teleports you to the " + Data[0] + " map." });

                Buttons.buttons[Buttons.GetCategory("Temporary Category")] = tpbuttons.ToArray();

                Buttons.CurrentCategoryName = "Temporary Category";
            }

            public static void TeleportToMap(string zone, string pos)
            {
                if (zone == "VSTUMP")
                {
                    VirtualStumpTeleporter tele = GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/VirtualStump_HeadsetTeleporter/TeleporterTrigger").GetComponent<VirtualStumpTeleporter>();

                    tele.gameObject.transform.parent.parent.parent.parent.parent.parent.gameObject.SetActive(true); // wtf
                    tele.gameObject.transform.parent.parent.parent.parent.gameObject.SetActive(true);

                    tele.TeleportPlayer();
                }
                else
                {
                    GetObject(zone).GetComponent<GorillaSetZoneTrigger>().OnBoxTriggered();
                    TeleportPlayer(GetObject(pos).transform.position);
                }
            }

            public static bool previousTeleportTrigger;
            public static void TeleportGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && !previousTeleportTrigger)
                    {
                        closePosition = Vector3.zero;
                        TeleportPlayer(NewPointer.transform.position + Vector3.up);
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }

                    previousTeleportTrigger = GetGunInput(true);
                }
            }

            public static void Airstrike()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && !previousTeleportTrigger)
                    {
                        GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(0f, -20f, 0f);
                        TeleportPlayer(NewPointer.transform.position + new Vector3(0f, 30f, 0f));
                        GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(0f, -20f, 0f);
                    }

                    previousTeleportTrigger = GetGunInput(true);
                }
            }

            public static GameObject CheckPoint;
            public static void Checkpoint()
            {
                if (rightGrab)
                {
                    if (CheckPoint == null)
                    {
                        CheckPoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Object.Destroy(CheckPoint.GetComponent<SphereCollider>());
                        CheckPoint.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    CheckPoint.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                }
                if (CheckPoint != null)
                {
                    if (rightPrimary)
                    {
                        CheckPoint.GetComponent<Renderer>().material.color = backgroundColor.GetColor(0);
                        TeleportPlayer(CheckPoint.transform.position);
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }
                    else
                        CheckPoint.GetComponent<Renderer>().material.color = buttonColors[0].GetColor(0);
                }
            }

            public static void DisableCheckpoint()
            {
                if (CheckPoint != null)
                {
                    Object.Destroy(CheckPoint);
                    CheckPoint = null;
                }
            }

            public static int selectedCheckpoint = -1;
            public static float selectedCheckpointDelay;
            public static readonly List<GameObject> checkpoints = new List<GameObject>();
            public static void AdvancedCheckpoints()
            {
                if (rightGrab)
                {
                    bool isNearCheckpoint = false;
                    foreach (var checkpoint in checkpoints.Where(checkpoint => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.2f))
                    {
                        isNearCheckpoint = true;
                        checkpoint.transform.position = GorillaTagger.Instance.rightHandTransform.transform.position;
                        break;
                    }

                    if (!isNearCheckpoint)
                    {
                        GameObject newCheckpoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Object.Destroy(newCheckpoint.GetComponent<SphereCollider>());
                        newCheckpoint.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                        newCheckpoint.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        newCheckpoint.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
                        newCheckpoint.GetComponent<Renderer>().material.color = backgroundColor.GetCurrentColor();

                        GameObject MeshHolder = new GameObject("Label");
                        MeshHolder.transform.parent = newCheckpoint.transform;
                        MeshHolder.transform.localPosition = Vector3.zero;
                        TextMeshPro newMesh = MeshHolder.AddComponent<TextMeshPro>();

                        Renderer MeshRender = newMesh.GetComponent<Renderer>();
                        MeshRender.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
                        newMesh.fontSize = 1.2f;
                        newMesh.SafeSetFont(activeFont);
                        newMesh.SafeSetFontStyle(activeFontStyle);
                        newMesh.alignment = TextAlignmentOptions.Center;
                        newMesh.Chams();
                        newMesh.color = Color.white;
                        newMesh.text = (checkpoints.Count + 1).ToString();

                        MeshRender.material.renderQueue = newCheckpoint.GetComponent<Renderer>().material.renderQueue + 2;
                        checkpoints.Add(newCheckpoint);
                    }
                }

                if (rightTrigger > 0.5f)
                {
                    foreach (var checkpoint in checkpoints.ToList().Where(checkpoint => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.2f))
                    {
                        checkpoints.Remove(checkpoint);
                        Object.Destroy(checkpoint);
                    }
                }

                if (rightPrimary)
                    TeleportPlayer(checkpoints[selectedCheckpoint].transform.position);

                foreach (GameObject checkpoint in checkpoints)
                {
                    checkpoint.GetComponent<Renderer>().material.color = backgroundColor.GetCurrentColor();

                    GameObject textObject = checkpoint.transform.Find("Label").gameObject;
                    textObject.transform.LookAt(iiMenu.Menu.Main.MainCam.transform.position);
                    textObject.transform.Rotate(0f, 180f, 0f);
                }

                if (Mathf.Abs(rightJoystick.y) > 0.5f && Time.time > selectedCheckpointDelay)
                {
                    selectedCheckpointDelay = Time.time + 0.2f;
                    selectedCheckpoint += rightJoystick.y > 0 ? 1 : -1;

                    if (selectedCheckpoint < 0)
                        selectedCheckpoint = checkpoints.Count - 1;
                }

                if (selectedCheckpoint < 0 && checkpoints.Count > 0)
                    selectedCheckpoint = 0;

                if (selectedCheckpoint > checkpoints.Count - 1)
                    selectedCheckpoint = 0;

                Visuals.GetLabel("CheckpointLabel", false, (selectedCheckpoint + 1).ToString(), Color.white);
            }

            public static void DisableAdvancedCheckpoints()
            {
                selectedCheckpoint = 0;

                foreach (GameObject checkpoint in checkpoints)
                    Object.Destroy(checkpoint);

                checkpoints.Clear();
            }

            public static GameObject BombObject;
            public static void Bomb()
            {
                if (rightGrab)
                {
                    if (BombObject == null)
                    {
                        BombObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Object.Destroy(BombObject.GetComponent<SphereCollider>());
                        BombObject.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    BombObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                }
                if (BombObject != null)
                {
                    if (rightPrimary)
                    {
                        Vector3 dir = GorillaTagger.Instance.bodyCollider.transform.position - BombObject.transform.position;
                        dir.Normalize();
                        GorillaTagger.Instance.rigidbody.linearVelocity += 25f * dir;
                        Object.Destroy(BombObject);
                        BombObject = null;
                    }
                    else
                        BombObject.GetComponent<Renderer>().material.color = buttonColors[0].GetColor(0);
                }
            }

            public static void DisableBomb()
            {
                if (BombObject != null)
                {
                    Object.Destroy(BombObject);
                    BombObject = null;
                }
            }

            private static GameObject pearl;
            private static Texture2D pearltxt;
            private static Material pearlmat;
            private static bool isrighthandedpearl;
            public static void EnderPearl()
            {
                if (rightGrab || leftGrab)
                {
                    if (pearl == null)
                    {
                        pearl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        Object.Destroy(pearl.GetComponent<Collider>());

                        pearl.transform.localScale = new Vector3(0.1f, 0.1f, 0.01f);
                        if (pearlmat == null)
                        {
                            pearlmat = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
                            {
                                color = Color.white
                            };
                            if (pearltxt == null)
                            {
                                pearltxt = LoadTextureFromURL($"{PluginInfo.ServerResourcePath}/Images/Mods/Movement/pearl.png", "Images/Mods/Movement/pearl.png");
                                pearltxt.filterMode = FilterMode.Point;
                                pearltxt.wrapMode = TextureWrapMode.Clamp;
                            }
                            pearlmat.mainTexture = pearltxt;

                            pearlmat.SetFloat("_Surface", 1);
                            pearlmat.SetFloat("_Blend", 0);
                            pearlmat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                            pearlmat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                            pearlmat.SetFloat("_ZWrite", 0);
                            pearlmat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                            pearlmat.renderQueue = (int)RenderQueue.Transparent;
                        }
                        pearl.GetComponent<Renderer>().material = pearlmat;
                    }

                    if (pearl.GetComponent<Rigidbody>() != null)
                        Object.Destroy(pearl.GetComponent<Rigidbody>());

                    isrighthandedpearl = rightGrab;
                    pearl.transform.position = rightGrab ? GorillaTagger.Instance.rightHandTransform.position : GorillaTagger.Instance.leftHandTransform.position;
                }
                else
                {
                    if (pearl != null)
                    {
                        if (pearl.GetComponent<Rigidbody>() == null)
                        {
                            Rigidbody comp = pearl.AddComponent(typeof(Rigidbody)) as Rigidbody;
                            comp.linearVelocity = isrighthandedpearl ? GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0) : GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0);
                        }
                        Physics.Raycast(pearl.transform.position, pearl.GetComponent<Rigidbody>().linearVelocity, out var Ray, 0.25f, GTPlayer.Instance.locomotionEnabledLayers);
                        if (Ray.collider != null)
                        {
                            TeleportPlayer(pearl.transform.position);
                            if (PhotonNetwork.InRoom)
                                GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 84, true, 999999f);
                            else
                                VRRig.LocalRig.PlayHandTapLocal(84, true, 999999f);

                            RPCProtection();
                            Object.Destroy(pearl);
                        }
                    }
                }
                if (pearl != null)
                {
                    pearl.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
                    pearl.GetComponent<Rigidbody>()?.AddForce(Vector3.up * (Time.deltaTime * (6.66f / Time.deltaTime)), ForceMode.Acceleration);
                }
            }

            public static void DestroyEnderPearl()
            {
                if (pearl != null)
                    Object.Destroy(pearl);
            }

            public static void SpeedBoost()
            {
                float jspt = jspeed;
                float jmpt = jmulti;

                if (Buttons.GetIndex("Factored Speed Boost").enabled)
                {
                    jspt = jspt / 6.5f * GTPlayer.Instance.maxJumpSpeed;
                    jmpt = jmpt / 1.1f * GTPlayer.Instance.jumpMultiplier;
                }

                if (!Buttons.GetIndex("Disable Max Speed Modification").enabled)
                    GTPlayer.Instance.maxJumpSpeed = jspt;

                GTPlayer.Instance.jumpMultiplier = jmpt;
            }

            public static void FunMove() =>
                GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.rigidbody.linearVelocity * Time.deltaTime;

            public static void DynamicSpeedBoost()
            {
                bool isTagged = VRRig.LocalRig.IsTagged();

                VRRig closestRig = VRRigCache.ActiveRigs
                    .Where(rig => rig != null && !rig.isLocal &&
                                      (isTagged ? !rig.IsTagged() : rig.IsTagged()))
                    .OrderBy(rig => Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position))
                    .FirstOrDefault();

                float rigDistance = closestRig == null ? float.MaxValue :
                              Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, closestRig.transform.position);

                if (rigDistance < 15f)
                {
                    float jspt = jspeed;
                    float jmpt = jmulti;

                    if (Buttons.GetIndex("Factored Speed Boost").enabled)
                    {
                        jspt = jspt / 6.5f * GTPlayer.Instance.maxJumpSpeed;
                        jmpt = jmpt / 1.1f * GTPlayer.Instance.jumpMultiplier;
                    }

                    jspt = Mathf.Lerp(GTPlayer.Instance.maxJumpSpeed, jspt, Mathf.Clamp(rigDistance, 1f, 15f) / 15f);
                    jmpt = Mathf.Lerp(GTPlayer.Instance.jumpMultiplier, jmpt, Mathf.Clamp(rigDistance, 1f, 15f) / 15f);

                    if (!Buttons.GetIndex("Disable Max Speed Modification").enabled)
                        GTPlayer.Instance.maxJumpSpeed = jspt;

                    GTPlayer.Instance.jumpMultiplier = jmpt;
                }
            }

            public static void AlwaysMaxVelocity()
            {
                if (Buttons.GetIndex("Uncap Max Velocity").enabled)
                    Toggle("Uncap Max Velocity");
                else
                    GTPlayer.Instance.jumpMultiplier = 99999f;
            }

            public static Playspace playspace;
            public static void DisableVelocityCap()
            {
                playspace = GetAllType<Playspace>().FirstOrDefault();
                playspace.enabled = false;
            }

            public static void UpdateClipColliders(bool enabled)
            {
            }

            public static void Noclip()
            {
                bool gripNoclip = Buttons.GetIndex("Grip Noclip").enabled;
                bool constantNoclip = Buttons.GetIndex("Constant Noclip").enabled;
                if (constantNoclip)
                {
                    ConstantNoclip();
                    return;
                }
                bool held = gripNoclip ? rightGrab : rightTrigger > 0.5f;
                SetNoclip(held, noclipFlyHeld);
                if (held && GorillaTagger.Instance?.rigidbody != null && GorillaTagger.Instance.rigidbody.linearVelocity.y < 0f)
                    GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, 0f, GorillaTagger.Instance.rigidbody.linearVelocity.z);
            }

            public static readonly List<GameObject> forestColliders = new List<GameObject>();
            public static void RemoveForestColliders()
            {
                Transform ForestCollisions = GetObject("Environment Objects/LocalObjects_Prefab/ForestToHoverboard/TurnOnInForestAndHoverboard/ForestDome_CollisionOnly").transform;

                if (ForestCollisions == null)
                    return;

                for (int i = 2; i < 4; i++)
                {
                    GameObject c = ForestCollisions.transform.GetChild(i).gameObject;
                    c.SetActive(false);
                    forestColliders.Add(c);
                }
            }

            public static void RestoreForestColliders()
            {
                foreach (GameObject c in forestColliders)
                    c.SetActive(true);

                forestColliders.Clear();
            }

            public static bool wasDisabledAlready;
            public static bool invisMonke;

            public static bool wasInvis;
            public static bool lastHit;
            public static bool lastHit2;
            public static bool lastRG;

            public static void Invisible()
            {
                VRRig rig = VRRig.LocalRig ?? GorillaTagger.Instance?.offlineVRRig;
                if (rig == null) return;
                bool hit = rightSecondary;
                bool nonTogglable = Buttons.GetIndex("Non-Togglable Invisible").enabled;
                if (nonTogglable)
                    invisMonke = hit;
                else if (hit && !lastHit2)
                    invisMonke = !invisMonke;
                lastHit2 = hit;

                if (invisMonke)
                {
                    rig.enabled = false;
                    rig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
                    wasInvis = true;
                }
                else
                {
                    if (wasInvis)
                    {
                        rig.transform.position = GTPlayer.Instance != null ? GTPlayer.Instance.transform.position : GorillaTagger.Instance.transform.position;
                        wasInvis = false;
                    }
                    if (!ghostMonke)
                        rig.enabled = true;
                }
            }

            private static bool ghostMonke;
            public static void Ghost()
            {
                VRRig rig = VRRig.LocalRig ?? GorillaTagger.Instance?.offlineVRRig;
                if (rig == null) return;
                bool hit = rightPrimary;
                bool nonTogglable = Buttons.GetIndex("Non-Togglable Ghost").enabled;
                if (nonTogglable)
                    ghostMonke = hit;
                else if (hit && !lastHit)
                    ghostMonke = !ghostMonke;
                lastHit = hit;

                if (ghostMonke)
                    rig.enabled = false;
                else if (!invisMonke)
                    rig.enabled = true;
            }

            public static void EnableRig()
            {
                invisMonke = false;
                ghostMonke = false;
                ghostException = false;
                wasInvis = false;
                VRRig rig = VRRig.LocalRig ?? GorillaTagger.Instance?.offlineVRRig;
                if (rig != null)
                {
                    rig.enabled = true;
                    if (rig.transform.position.y < -1000f)
                        rig.transform.position = GTPlayer.Instance != null ? GTPlayer.Instance.transform.position : GorillaTagger.Instance.transform.position;
                }
            }

            public static void RigGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        VRRig.LocalRig.enabled = false;
                        VRRig.LocalRig.transform.position = NewPointer.transform.position + new Vector3(0, 1, 0);
                    }
                    else
                        VRRig.LocalRig.enabled = true;
                }
            }

            private static Quaternion grabHeadRot;

            private static Vector3 grabLeftHandPos;
            private static Quaternion grabLeftHandRot;

            private static Vector3 grabRightHandPos;
            private static Quaternion grabRightHandRot;

            public static void GrabRig()
            {
                if (rightGrab)
                {
                    if (grabHeadRot == Quaternion.identity)
                        grabHeadRot = VRRig.LocalRig.transform.InverseTransformRotation(VRRig.LocalRig.head.rigTarget.transform.rotation);

                    if (grabLeftHandPos == Vector3.zero)
                        grabLeftHandPos = VRRig.LocalRig.transform.InverseTransformPoint(VRRig.LocalRig.leftHand.rigTarget.transform.position);

                    if (grabLeftHandRot == Quaternion.identity)
                        grabLeftHandRot = VRRig.LocalRig.transform.InverseTransformRotation(VRRig.LocalRig.leftHand.rigTarget.transform.rotation);

                    if (grabRightHandPos == Vector3.zero)
                        grabRightHandPos = VRRig.LocalRig.transform.InverseTransformPoint(VRRig.LocalRig.rightHand.rigTarget.transform.position);

                    if (grabRightHandRot == Quaternion.identity)
                        grabRightHandRot = VRRig.LocalRig.transform.InverseTransformRotation(VRRig.LocalRig.rightHand.rigTarget.transform.rotation);

                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                    VRRig.LocalRig.transform.rotation = Quaternion.Euler(new Vector3(0f, GorillaTagger.Instance.rightHandTransform.rotation.eulerAngles.y, 0f));

                    VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.rightHandTransform.TransformRotation(grabHeadRot);

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.rightHandTransform.TransformPoint(grabLeftHandPos);
                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.rightHandTransform.TransformRotation(grabLeftHandRot);

                    VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.rightHandTransform.TransformPoint(grabRightHandPos);
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.rightHandTransform.TransformRotation(grabRightHandRot);
                }
                else
                {
                    VRRig.LocalRig.enabled = true;

                    grabHeadRot = Quaternion.identity;

                    grabLeftHandPos = Vector3.zero;
                    grabRightHandPos = Vector3.zero;

                    grabLeftHandRot = Quaternion.identity;
                    grabRightHandRot = Quaternion.identity;
                }
            }

            public static Vector3 offsetLH = Vector3.zero;
            public static Vector3 offsetRH = Vector3.zero;
            public static Vector3 offsetH = Vector3.zero;
            public static void EnableSpazRig()
            {
                ghostException = true;
                offsetLH = VRRig.LocalRig.leftHand.trackingPositionOffset;
                offsetRH = VRRig.LocalRig.rightHand.trackingPositionOffset;
                offsetH = VRRig.LocalRig.head.trackingPositionOffset;
            }

            public static void SpazRig()
            {
                if (rightPrimary)
                {
                    float spazAmount = 0.1f;
                    ghostException = true;
                    VRRig.LocalRig.leftHand.trackingPositionOffset = offsetLH + RandomVector3(spazAmount);
                    VRRig.LocalRig.rightHand.trackingPositionOffset = offsetRH + RandomVector3(spazAmount);
                    VRRig.LocalRig.head.trackingPositionOffset = offsetH + RandomVector3(spazAmount);
                }
                else
                {
                    ghostException = false;
                    VRRig.LocalRig.leftHand.trackingPositionOffset = offsetLH;
                    VRRig.LocalRig.rightHand.trackingPositionOffset = offsetRH;
                    VRRig.LocalRig.head.trackingPositionOffset = offsetH;
                }
            }

            public static void DisableSpazRig()
            {
                ghostException = false;
                VRRig.LocalRig.leftHand.trackingPositionOffset = offsetLH;
                VRRig.LocalRig.rightHand.trackingPositionOffset = offsetRH;
                VRRig.LocalRig.head.trackingPositionOffset = offsetH;
            }

            public static void SpazHands()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                    VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomQuaternion();
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomQuaternion();

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.leftHandTransform.position + VRRig.LocalRig.leftHand.rigTarget.transform.forward * 3f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.rightHandTransform.position + VRRig.LocalRig.rightHand.rigTarget.transform.forward * 3f;
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static void SpazRealHands()
            {
                if (rightPrimary)
                {
                    GTPlayer.Instance.GetControllerTransform(true).rotation = RandomQuaternion();
                    GTPlayer.Instance.GetControllerTransform(true).position = GorillaTagger.Instance.leftHandTransform.position + GTPlayer.Instance.GetControllerTransform(true).forward * 3f;

                    GTPlayer.Instance.GetControllerTransform(false).rotation = RandomQuaternion();
                    GTPlayer.Instance.GetControllerTransform(false).position = GorillaTagger.Instance.rightHandTransform.position + GTPlayer.Instance.GetControllerTransform(false).forward * 3f;
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static void FreezeRigLimbs()
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            }

            public static void FixRigHandRotation()
            {
                VRRig.LocalRig.leftHand.rigTarget.transform.rotation *= Quaternion.Euler(VRRig.LocalRig.leftHand.trackingRotationOffset);
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation *= Quaternion.Euler(VRRig.LocalRig.rightHand.trackingRotationOffset);
            }

            public static void FreezeRigBody()
            {
                VRRig.LocalRig.enabled = false;

                var (leftPosition, leftRotation, _, _, _) = ControllerUtilities.GetTrueLeftHand();
                var (rightPosition, rightRotation, _, _, _) = ControllerUtilities.GetTrueRightHand();

                VRRig.LocalRig.leftHand.rigTarget.transform.position = leftPosition;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = rightPosition;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = leftRotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = rightRotation;

                FixRigHandRotation();

                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
            }

            public static Vector3? startPosition;
            public static void FreezeRig()
            {
                if (startPosition == null)
                    startPosition = VRRig.LocalRig.transform.position;

                VRRig.LocalRig.enabled = true;
                VRRig.LocalRig.PostTick();
                VRRig.LocalRig.transform.position = startPosition.Value;
                VRRig.LocalRig.enabled = false;
            }

            public static void ParalyzeRig()
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
            }

            public static void ChickenRig()
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.2f + GorillaTagger.Instance.bodyCollider.transform.up * -0.2f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.2f + GorillaTagger.Instance.bodyCollider.transform.up * -0.2f;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
            }

            public static void AmputateRig()
            {
                VRRig.LocalRig.enabled = false;
                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(160f, 90f, 0f);

                VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
            }

            public static void DecapitateRigUpdate() =>
                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(160f, 90f, 0f);

            public static void SetBodyPatch(bool enabled, int mode = 0)
            {
                TorsoPatch.enabled = enabled;
                TorsoPatch.mode = mode;

                if (!enabled && recBodyRotary != null)
                    Object.Destroy(recBodyRotary);
            }

            public static GameObject recBodyRotary;
            public static void RecRoomBody()
            {
                SetBodyPatch(true, 3);

                if (recBodyRotary == null)
                    recBodyRotary = new GameObject("ii_recBodyRotary");

                recBodyRotary.transform.rotation = Quaternion.Lerp(recBodyRotary.transform.rotation, Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, 0f), Time.deltaTime * 6.5f);
            }

            public static void FreezeBodyRotation()
            {
                SetBodyPatch(true, 3);

                if (recBodyRotary == null)
                    recBodyRotary = new GameObject("ii_recBodyRotary");

                recBodyRotary.transform.rotation = rightGrab ? recBodyRotary.transform.rotation : Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, 0f);
            }

            public static void AutoDance()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    Vector3 bodyOffset = GorillaTagger.Instance.bodyCollider.transform.right * (Mathf.Cos(Time.frameCount / 20f) * 0.3f) + new Vector3(0f, Mathf.Abs(Mathf.Sin(Time.frameCount / 20f) * 0.2f), 0f);
                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f) + bodyOffset;
                    VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 0.2f + VRRig.LocalRig.transform.right * -0.4f + VRRig.LocalRig.transform.up * (0.3f + Mathf.Sin(Time.frameCount / 20f) * 0.2f);
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 0.2f + VRRig.LocalRig.transform.right * 0.4f + VRRig.LocalRig.transform.up * (0.3f + Mathf.Sin(Time.frameCount / 20f) * -0.2f);

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static void AutoGriddy()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    Vector3 bodyOffset = VRRig.LocalRig.transform.forward * (5f * Time.deltaTime);
                    VRRig.LocalRig.transform.position = VRRig.LocalRig.transform.position + bodyOffset;
                    VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -0.33f + VRRig.LocalRig.transform.forward * (0.5f * Mathf.Cos(Time.frameCount / 10f)) + VRRig.LocalRig.transform.up * (-0.5f * Mathf.Abs(Mathf.Sin(Time.frameCount / 10f)));
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 0.33f + VRRig.LocalRig.transform.forward * (0.5f * Mathf.Cos(Time.frameCount / 10f)) + VRRig.LocalRig.transform.up * (-0.5f * Mathf.Abs(Mathf.Sin(Time.frameCount / 10f)));

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static void AutoTPose()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                    VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static void Helicopter()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position += new Vector3(0f, 0.05f, 0f);
                    VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));

                    VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static void Beyblade()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                    VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));

                    VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            public static Vector3 stillBeybladeStartPos = Vector3.zero;
            public static void StillBeyblade()
            {
                if (rightPrimary)
                {
                    if (stillBeybladeStartPos == Vector3.zero)
                        stillBeybladeStartPos = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);

                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position = stillBeybladeStartPos;
                    VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));

                    VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                {
                    stillBeybladeStartPos = Vector3.zero;
                    VRRig.LocalRig.enabled = true;
                }
            }

            private static float spinBotAngle;
            public static void TorsoPatch_VRRigLateUpdate()
            {
                spinBotAngle += 2800f * Time.deltaTime;
                if (spinBotAngle >= 360f)
                    spinBotAngle -= 360f;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = Quaternion.Euler(0f, spinBotAngle, 0f);

                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                bool W = Input.GetKey(KeyCode.W);
                bool A = Input.GetKey(KeyCode.A);
                bool S = Input.GetKey(KeyCode.S);
                bool D = Input.GetKey(KeyCode.D);

                float speed = FlySpeed;
                Transform head = GorillaTagger.Instance.headCollider.transform;

                if (W) GorillaTagger.Instance.rigidbody.transform.position += head.forward * (Time.deltaTime * speed);
                if (S) GorillaTagger.Instance.rigidbody.transform.position -= head.forward * (Time.deltaTime * speed);
                if (A) GorillaTagger.Instance.rigidbody.transform.position -= head.right * (Time.deltaTime * speed);
                if (D) GorillaTagger.Instance.rigidbody.transform.position += head.right * (Time.deltaTime * speed);

                Vector2 joy = leftJoystick;
                if (Mathf.Abs(joy.x) > 0.1f || Mathf.Abs(joy.y) > 0.1f)
                {
                    GorillaTagger.Instance.rigidbody.transform.position +=
                        (head.forward * joy.y + head.right * joy.x) * (Time.deltaTime * speed);
                }
            }

            public static void Fan()
            {
                if (rightPrimary)
                {
                    VRRig.LocalRig.enabled = false;

                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                    VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + (VRRig.LocalRig.transform.up * (Mathf.Cos(Time.time * 15f) * 2f) + VRRig.LocalRig.transform.right * (Mathf.Sin(Time.time * 15f) * 2f));
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position - (VRRig.LocalRig.transform.up * (Mathf.Cos(Time.time * 15f) * 2f) + VRRig.LocalRig.transform.right * (Mathf.Sin(Time.time * 15f) * 2f));

                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                    FixRigHandRotation();
                }
                else
                    VRRig.LocalRig.enabled = true;
            }

            private static Vector3 headPos = Vector3.zero;
            private static Vector3 headRot = Vector3.zero;

            private static Vector3 handPos_L = Vector3.zero;
            private static Vector3 handRot_L = Vector3.zero;

            private static Vector3 handPos_R = Vector3.zero;
            private static Vector3 handRot_R = Vector3.zero;

            public static void GhostAnimations()
            {
                VRRig.LocalRig.enabled = false;

                if (headPos == Vector3.zero)
                    headPos = GorillaTagger.Instance.headCollider.transform.position;
                if (headRot == Vector3.zero)
                    headRot = GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles;

                if (handPos_L == Vector3.zero)
                    handPos_L = GorillaTagger.Instance.leftHandTransform.transform.position;
                if (handRot_L == Vector3.zero)
                    handRot_L = GorillaTagger.Instance.leftHandTransform.transform.rotation.eulerAngles;

                if (handPos_R == Vector3.zero)
                    handPos_R = GorillaTagger.Instance.rightHandTransform.transform.position;
                if (handRot_R == Vector3.zero)
                    handRot_R = GorillaTagger.Instance.rightHandTransform.transform.rotation.eulerAngles;

                float positionSpeed = 0.01f;
                float rotationSpeed = 2.0f;
                float positionThreshold = 0.05f;
                float rotationThreshold = 11.5f;
                if (Vector3.Distance(headPos, GorillaTagger.Instance.headCollider.transform.position) > positionThreshold)
                    headPos += Vector3.Normalize(GorillaTagger.Instance.headCollider.transform.position - headPos) * positionSpeed;

                if (Quaternion.Angle(Quaternion.Euler(headRot), GorillaTagger.Instance.headCollider.transform.rotation) > rotationThreshold)
                    headRot = Quaternion.RotateTowards(Quaternion.Euler(headRot), GorillaTagger.Instance.headCollider.transform.rotation, rotationSpeed).eulerAngles;

                if (Vector3.Distance(handPos_L, GorillaTagger.Instance.leftHandTransform.transform.position) > positionThreshold)
                    handPos_L += Vector3.Normalize(GorillaTagger.Instance.leftHandTransform.transform.position - handPos_L) * positionSpeed;

                if (Quaternion.Angle(Quaternion.Euler(handRot_L), GorillaTagger.Instance.leftHandTransform.transform.rotation) > rotationThreshold)
                    handRot_L = Quaternion.RotateTowards(Quaternion.Euler(handRot_L), GorillaTagger.Instance.leftHandTransform.transform.rotation, rotationSpeed).eulerAngles;

                if (Vector3.Distance(handPos_R, GorillaTagger.Instance.rightHandTransform.transform.position) > positionThreshold)
                    handPos_R += Vector3.Normalize(GorillaTagger.Instance.rightHandTransform.transform.position - handPos_R) * positionSpeed;

                if (Quaternion.Angle(Quaternion.Euler(handRot_R), GorillaTagger.Instance.rightHandTransform.transform.rotation) > rotationThreshold)
                    handRot_R = Quaternion.RotateTowards(Quaternion.Euler(handRot_R), GorillaTagger.Instance.rightHandTransform.transform.rotation, rotationSpeed).eulerAngles;

                VRRig.LocalRig.transform.position = headPos - new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = Quaternion.Euler(new Vector3(0f, headRot.y, 0f));

                VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(headRot);

                VRRig.LocalRig.leftHand.rigTarget.transform.position = handPos_L;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = handPos_R;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(handRot_L);
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(handRot_R);

                VRRig.LocalRig.leftIndex.calcT = leftTrigger;
                VRRig.LocalRig.leftMiddle.calcT = leftGrab ? 1 : 0;
                VRRig.LocalRig.leftThumb.calcT = leftPrimary || leftSecondary ? 1 : 0;

                VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                VRRig.LocalRig.rightIndex.calcT = rightTrigger;
                VRRig.LocalRig.rightMiddle.calcT = rightGrab ? 1 : 0;
                VRRig.LocalRig.rightThumb.calcT = rightPrimary || rightSecondary ? 1 : 0;

                VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                VRRig.LocalRig.rightThumb.LerpFinger(1f, false);

                FixRigHandRotation();
            }

            public static void DisableGhostAnimations()
            {
                headPos = Vector3.zero;
                headRot = Vector3.zero;

                handPos_L = Vector3.zero;
                handRot_L = Vector3.zero;

                handPos_R = Vector3.zero;
                handRot_R = Vector3.zero;

                VRRig.LocalRig.enabled = true;
            }

            public static void MinecraftAnimations()
            {
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
                VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;

                if (rightPrimary)
                {
                    VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f + GorillaTagger.Instance.bodyCollider.transform.forward * Mathf.Sin(Time.frameCount / 10f);
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f + -(GorillaTagger.Instance.bodyCollider.transform.forward * Mathf.Sin(Time.frameCount / 10f));
                }
                else
                {
                    VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f;
                }

                if (rightSecondary)
                {
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + Vector3.Lerp(GorillaTagger.Instance.rightHandTransform.forward, -GorillaTagger.Instance.rightHandTransform.up, 0.5f) * 2f;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
                }

                FixRigHandRotation();
            }

            public static void StareAtNearby() =>
                VRRig.LocalRig.head.rigTarget.LookAt(GetClosestVRRig().headMesh.transform.position);

            public static void StareAtTarget() =>
                VRRig.LocalRig.head.rigTarget.LookAt(lockTarget.headMesh.transform.position);

            private static bool hasAdded;
            public static void StareAtGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            if (!hasAdded)
                            {
                                hasAdded = true;
                                TorsoPatch.VRRigLateUpdate += StareAtTarget;
                            }

                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        if (hasAdded)
                        {
                            hasAdded = false;
                            TorsoPatch.VRRigLateUpdate -= StareAtTarget;
                        }
                    }
                }
            }

            public static void StareAtAll()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Quaternion headRotArchive = VRRig.LocalRig.head.rigTarget.transform.rotation;
                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.LookRotation(Vector3.Normalize(GetVRRigFromPlayer(Player).headMesh.transform.position));
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();
                    VRRig.LocalRig.head.rigTarget.transform.rotation = headRotArchive;

                    return false;
                };
            }

            public static void EyeContact()
            {
                foreach (VRRig rig in VRRigCache.ActiveRigs.Where(rig => !rig.IsLocal()))
                {
                    if (Physics.SphereCast(rig.headMesh.transform.position + (rig.headMesh.transform.forward * 0.25f), 0.25f, rig.headMesh.transform.forward, out _, 512f, NoInvisLayerMask()))
                    {
                        VRRig.LocalRig.head.rigTarget.LookAt(rig.headMesh.transform.position);
                        break;
                    }
                }
            }

            public static void EnableFloatingRig() =>
                offsetH = VRRig.LocalRig.head.trackingPositionOffset;

            public static void FloatingRig() =>
                VRRig.LocalRig.head.trackingPositionOffset = offsetH + new Vector3(0f, 0.65f + Mathf.Sin(Time.frameCount / 40f) * 0.2f, 0f);

            public static void DisableFloatingRig() =>
                VRRig.LocalRig.head.trackingPositionOffset = offsetH;

            public static bool weepingRigActive;
            public static int weepingRigTimeIndex = 2;
            public static readonly float[] weepingRigTimes = new[] { 0f, 1f, 3f, 5f };
            public static readonly string[] weepingRigTimeNames = new[] { "Instant", "1s", "3s", "5s" };
            private static float weepingObservedTime;
            private static float weepingUnobservedTime;
            private static Vector3 weepingFrozenRigPos;
            private static Quaternion weepingFrozenRigRot;
            private static Vector3 weepingFrozenHeadPos;
            private static Quaternion weepingFrozenHeadRot;
            private static Vector3 weepingFrozenLeftHandPos;
            private static Quaternion weepingFrozenLeftHandRot;
            private static Vector3 weepingFrozenRightHandPos;
            private static Quaternion weepingFrozenRightHandRot;

            public static void ChangeWeepingRigTime(bool positive = true)
            {
                if (positive)
                    weepingRigTimeIndex++;
                else
                    weepingRigTimeIndex--;

                weepingRigTimeIndex %= weepingRigTimes.Length;
                if (weepingRigTimeIndex < 0)
                    weepingRigTimeIndex = weepingRigTimes.Length - 1;

                Buttons.GetIndex("Change Weeping Rig Time").overlapText = "Change Weeping Rig Time <color=grey>[</color><color=green>" + weepingRigTimeNames[weepingRigTimeIndex] + "</color><color=grey>]</color>";
            }

            public static void WeepingRig()
            {
                if (VRRig.LocalRig == null)
                    return;

                Vector3 checkTargetPos = weepingRigActive ? weepingFrozenHeadPos : (VRRig.LocalRig.headMesh != null ? VRRig.LocalRig.headMesh.transform.position : (VRRig.LocalRig.head != null && VRRig.LocalRig.head.rigTarget != null ? VRRig.LocalRig.head.rigTarget.transform.position : VRRig.LocalRig.transform.position));

                bool someoneLooking = false;
                if (VRRigCache.ActiveRigs != null)
                {
                    foreach (VRRig rig in VRRigCache.ActiveRigs)
                    {
                        if (rig == null || rig.isLocal || rig.isOfflineVRRig || !rig.enabled)
                            continue;

                        Vector3 observerHead = rig.headMesh != null ? rig.headMesh.transform.position : rig.transform.position;
                        Vector3 toTarget = checkTargetPos - observerHead;
                        float distance = toTarget.magnitude;
                        if (distance > 45f || distance < 0.1f)
                            continue;

                        Vector3 observerForward = rig.headMesh != null ? rig.headMesh.transform.forward : rig.transform.forward;
                        if (Vector3.Angle(observerForward, toTarget) < 55f)
                        {
                            Vector3 dir = toTarget.normalized;
                            float startOffset = 0.35f;
                            float stopOffset = 0.35f;
                            if (distance <= startOffset + stopOffset)
                            {
                                someoneLooking = true;
                                break;
                            }

                            int layerMask = GTPlayer.Instance != null ? (int)GTPlayer.Instance.locomotionEnabledLayers : NoInvisLayerMask();
                            if (!Physics.Raycast(observerHead + dir * startOffset, dir, distance - (startOffset + stopOffset), layerMask))
                            {
                                someoneLooking = true;
                                break;
                            }
                        }
                    }
                }

                float requiredTime = weepingRigTimes[weepingRigTimeIndex];

                if (!weepingRigActive)
                {
                    if (someoneLooking)
                    {
                        weepingObservedTime += Time.deltaTime;
                        if (weepingObservedTime >= requiredTime)
                        {
                            weepingRigActive = true;
                            weepingUnobservedTime = 0f;
                            weepingFrozenRigPos = VRRig.LocalRig.transform.position;
                            weepingFrozenRigRot = VRRig.LocalRig.transform.rotation;

                            Vector3 fwd = weepingFrozenRigRot * Vector3.forward;
                            Vector3 up = weepingFrozenRigRot * Vector3.up;
                            Vector3 right = weepingFrozenRigRot * Vector3.right;

                            weepingFrozenHeadPos = VRRig.LocalRig.headMesh != null ? VRRig.LocalRig.headMesh.transform.position : (weepingFrozenRigPos + up * 0.38f + fwd * 0.12f);
                            weepingFrozenHeadRot = weepingFrozenRigRot * Quaternion.Euler(20f, 0f, 0f);

                            Vector3 faceCenter = weepingFrozenHeadPos + fwd * 0.15f - up * 0.02f;
                            weepingFrozenLeftHandPos = faceCenter - right * 0.07f + fwd * 0.02f;
                            weepingFrozenRightHandPos = faceCenter + right * 0.07f + fwd * 0.02f;

                            weepingFrozenLeftHandRot = weepingFrozenRigRot * Quaternion.Euler(-75f, 160f, 180f);
                            weepingFrozenRightHandRot = weepingFrozenRigRot * Quaternion.Euler(-75f, 200f, 180f);

                            VRRig.LocalRig.enabled = false;
                        }
                    }
                    else
                        weepingObservedTime = 0f;
                }
                else
                {
                    if (someoneLooking)
                    {
                        weepingUnobservedTime = 0f;
                        ApplyWeepingRigPose();
                    }
                    else
                    {
                        weepingUnobservedTime += Time.deltaTime;
                        if (weepingUnobservedTime >= 0.35f)
                        {
                            TeleportPlayer(weepingFrozenRigPos);
                            if (GorillaTagger.Instance != null && GorillaTagger.Instance.rigidbody != null)
                                GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;

                            VRRig.LocalRig.enabled = true;
                            weepingRigActive = false;
                            weepingObservedTime = 0f;
                            weepingUnobservedTime = 0f;
                        }
                        else
                            ApplyWeepingRigPose();
                    }
                }
            }

            private static void ApplyWeepingRigPose()
            {
                VRRig.LocalRig.transform.position = weepingFrozenRigPos;
                VRRig.LocalRig.transform.rotation = weepingFrozenRigRot;

                if (VRRig.LocalRig.head != null && VRRig.LocalRig.head.rigTarget != null)
                {
                    VRRig.LocalRig.head.rigTarget.transform.position = weepingFrozenHeadPos;
                    VRRig.LocalRig.head.rigTarget.transform.rotation = weepingFrozenHeadRot;
                }
                if (VRRig.LocalRig.leftHand != null && VRRig.LocalRig.leftHand.rigTarget != null)
                {
                    VRRig.LocalRig.leftHand.rigTarget.transform.position = weepingFrozenLeftHandPos;
                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation = weepingFrozenLeftHandRot;
                }
                if (VRRig.LocalRig.rightHand != null && VRRig.LocalRig.rightHand.rigTarget != null)
                {
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = weepingFrozenRightHandPos;
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation = weepingFrozenRightHandRot;
                }

                if (VRRig.LocalRig.leftHandTransform != null)
                {
                    VRRig.LocalRig.leftHandTransform.position = weepingFrozenLeftHandPos;
                    VRRig.LocalRig.leftHandTransform.rotation = weepingFrozenLeftHandRot;
                }
                if (VRRig.LocalRig.rightHandTransform != null)
                {
                    VRRig.LocalRig.rightHandTransform.position = weepingFrozenRightHandPos;
                    VRRig.LocalRig.rightHandTransform.rotation = weepingFrozenRightHandRot;
                }

                if (VRRig.LocalRig.leftIndex != null) { VRRig.LocalRig.leftIndex.calcT = 0.85f; VRRig.LocalRig.leftIndex.LerpFinger(1f, false); }
                if (VRRig.LocalRig.rightIndex != null) { VRRig.LocalRig.rightIndex.calcT = 0.85f; VRRig.LocalRig.rightIndex.LerpFinger(1f, false); }
                if (VRRig.LocalRig.leftMiddle != null) { VRRig.LocalRig.leftMiddle.calcT = 0.85f; VRRig.LocalRig.leftMiddle.LerpFinger(1f, false); }
                if (VRRig.LocalRig.rightMiddle != null) { VRRig.LocalRig.rightMiddle.calcT = 0.85f; VRRig.LocalRig.rightMiddle.LerpFinger(1f, false); }
                if (VRRig.LocalRig.leftThumb != null) { VRRig.LocalRig.leftThumb.calcT = 0.85f; VRRig.LocalRig.leftThumb.LerpFinger(1f, false); }
                if (VRRig.LocalRig.rightThumb != null) { VRRig.LocalRig.rightThumb.calcT = 0.85f; VRRig.LocalRig.rightThumb.LerpFinger(1f, false); }
            }

            public static void DisableWeepingRig()
            {
                if (weepingRigActive)
                {
                    TeleportPlayer(weepingFrozenRigPos);
                    if (GorillaTagger.Instance != null && GorillaTagger.Instance.rigidbody != null)
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }
                if (VRRig.LocalRig != null)
                    VRRig.LocalRig.enabled = true;

                weepingRigActive = false;
                weepingObservedTime = 0f;
                weepingUnobservedTime = 0f;
            }

            public static float beesDelay;
            public static void Bees()
            {
                VRRig.LocalRig.enabled = false;
                if (Time.time > beesDelay)
                {
                    VRRig target = GetRandomVRRig(false);

                    VRRig.LocalRig.transform.position = target.transform.position + Vector3.up;

                    VRRig.LocalRig.leftHand.rigTarget.transform.position = target.transform.position;
                    VRRig.LocalRig.rightHand.rigTarget.transform.position = target.transform.position;

                    beesDelay = Time.time + 0.777f;
                }
            }

            public static float sizeScale = 1f;
            public static void SizeChanger()
            {
                float increment = 0.05f;
                if (!Buttons.GetIndex("Disable Size Changer Buttons").enabled)
                {
                    if (leftTrigger > 0.5f)
                        increment = 0.2f;

                    if (leftGrab)
                        increment = 0.01f;

                    if (rightTrigger > 0.5f)
                        sizeScale += increment;

                    if (rightGrab)
                        sizeScale -= increment;

                    if (rightPrimary)
                        sizeScale = 1f;
                }

                if (sizeScale < 0.05f)
                    sizeScale = 0.05f;

                VRRig.LocalRig.transform.localScale = Vector3.one * sizeScale;
                VRRig.LocalRig.NativeScale = sizeScale;
                GTPlayer.Instance.nativeScale = sizeScale;
            }

            public static void DisableSizeChanger()
            {
                sizeScale = 1f;

                VRRig.LocalRig.transform.localScale = Vector3.one * sizeScale;
                VRRig.LocalRig.NativeScale = sizeScale;
                GTPlayer.Instance.nativeScale = sizeScale;
            }

            private static readonly Dictionary<GorillaSurfaceOverride, float> velocityArchive = new Dictionary<GorillaSurfaceOverride, float>();
            public static void SlipSlap()
            {
                foreach (var surface in GetAllType<GorillaSurfaceOverride>())
                {
                    float slidePercent = surface.slidePercentageOverride > 0f ? surface.slidePercentageOverride : GTPlayer.Instance.materialData[surface.overrideIndex].slidePercent;
                    if (slidePercent > 0f)
                    {
                        velocityArchive[surface] = surface.extraVelMultiplier;
                        surface.extraVelMultiplier += slidePercent;
                    }
                }
            }

            public static void DisableSlipSlap()
            {
                foreach (var vel in velocityArchive)
                    vel.Key.extraVelMultiplier = vel.Value;

                velocityArchive.Clear();
            }

            public static GameObject stickpart;
            public static void StickyHands()
            {
                if (stickpart == null)
                {
                    stickpart = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    FixStickyColliders(stickpart);
                    stickpart.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
                    stickpart.GetComponent<Renderer>().enabled = false;
                }
                if (GTPlayer.Instance.IsHandTouching(true))
                    stickpart.transform.position = ControllerUtilities.GetTrueLeftHand().position;

                if (GTPlayer.Instance.IsHandTouching(false))
                    stickpart.transform.position = ControllerUtilities.GetTrueRightHand().position;

                if (GTPlayer.Instance.IsHandTouching(true) && GTPlayer.Instance.IsHandTouching(false))
                    stickpart.transform.position = Vector3.zero;
            }

            public static void DisableStickyHands()
            {
                if (stickpart != null)
                {
                    Object.Destroy(stickpart);
                    stickpart = null;
                }
            }

            private static bool leftisclimbing;
            private static bool rightisclimbing;
            private static GameObject climb;
            public static void ClimbyHands()
            {
                if (climb == null)
                {
                    climb = new GameObject("GR");
                    climb.AddComponent<GorillaClimbable>();
                }
                if (leftGrab)
                {
                    if (GTPlayer.Instance.IsHandTouching(true) && !leftisclimbing)
                    {
                        climb.transform.position = GorillaTagger.Instance.leftHandTransform.position;
                        leftisclimbing = true;
                        GTPlayer.Instance.BeginClimbing(climb.AddComponent<GorillaClimbable>(), GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller/GorillaHandClimber").GetComponent<GorillaHandClimber>());
                    }
                }
                else
                    leftisclimbing = false;

                if (rightGrab)
                {
                    if (GTPlayer.Instance.IsHandTouching(false) && !rightisclimbing)
                    {
                        climb.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        rightisclimbing = true;
                        GTPlayer.Instance.BeginClimbing(climb.AddComponent<GorillaClimbable>(), GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller/GorillaHandClimber").GetComponent<GorillaHandClimber>());
                    }
                }
                else
                    rightisclimbing = false;
            }

            public static void DisableClimbyHands()
            {
                if (climb != null)
                {
                    Object.Destroy(climb);
                    climb = null;
                }
            }

            public static void SetHandEnabled(bool value)
            {
                GTPlayer.Instance.leftHand.isHolding = !value;
                GTPlayer.Instance.rightHand.isHolding = !value;
            }

            public static float oldSlide;
            public static void EnableSlideControl()
            {
                oldSlide = GTPlayer.Instance.slideControl;
                GTPlayer.Instance.slideControl = 1f;
            }

            public static void EnableWeakSlideControl()
            {
                oldSlide = GTPlayer.Instance.slideControl;
                GTPlayer.Instance.slideControl = oldSlide * 2f;
            }

            public static void DisableSlideControl() =>
                GTPlayer.Instance.slideControl = oldSlide;

            public static readonly Vector3[] lastLeft = { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero };
            public static readonly Vector3[] lastRight = { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero };

            public static void PunchMod()
            {
                int index = -1;
                foreach (var vrrig in VRRigCache.ActiveRigs.Where(vrrig => !vrrig.isLocal))
                {
                    index++;

                    Vector3 they = vrrig.rightHandTransform.position;
                    Vector3 notthem = VRRig.LocalRig.head.rigTarget.position;
                    float distance = Vector3.Distance(they, notthem);

                    if (distance < 0.25f)
                        GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(vrrig.rightHandTransform.position - lastRight[index]) * 10f;

                    lastRight[index] = vrrig.rightHandTransform.position;

                    they = vrrig.leftHandTransform.position;
                    distance = Vector3.Distance(they, notthem);

                    if (distance < 0.25f)
                        GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(vrrig.leftHandTransform.position - lastLeft[index]) * 10f;

                    lastLeft[index] = vrrig.leftHandTransform.position;
                }
            }

            private static VRRig sithlord;
            private static bool sithright;
            private static float sithdist = 1f;
            public static void Telekinesis()
            {
                if (sithlord == null)
                {
                    foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                    {
                        try
                        {
                            if (!vrrig.isLocal)
                            {
                                if (vrrig.rightIndex.calcT < 0.5f && vrrig.rightMiddle.calcT > 0.5f)
                                {
                                    Vector3 dir = vrrig.transform.Find("rig/hand.R").up;
                                    Physics.SphereCast(vrrig.rightHandTransform.position + dir * 0.1f, 0.3f, dir, out var Ray, 512f, NoInvisLayerMask());
                                    {
                                        VRRig gunTarget = GetRigFromHit(Ray);
                                        if (gunTarget && gunTarget.isLocal)
                                        {
                                            sithlord = vrrig;
                                            sithright = true;
                                            sithdist = Ray.distance;
                                        }
                                    }
                                }
                                if (vrrig.leftIndex.calcT < 0.5f && vrrig.leftMiddle.calcT > 0.5f)
                                {
                                    Vector3 dir = vrrig.transform.Find("rig/hand.L").up;
                                    Physics.SphereCast(vrrig.leftHandTransform.position + dir * 0.1f, 0.3f, dir, out var Ray, 512f, NoInvisLayerMask());
                                    {
                                        VRRig gunTarget = GetRigFromHit(Ray);
                                        if (gunTarget && gunTarget.isLocal)
                                        {
                                            sithlord = vrrig;
                                            sithright = false;
                                            sithdist = Ray.distance;
                                        }
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }
                else
                {
                    if (sithright ? sithlord.rightIndex.calcT < 0.5f && sithlord.rightMiddle.calcT > 0.5f : sithlord.leftMiddle.calcT < 0.5f && sithlord.leftMiddle.calcT > 0.5f)
                    {
                        Transform hand = sithright ? sithlord.rightHandTransform : sithlord.leftHandTransform;
                        Vector3 dir = sithright ? sithlord.transform.Find("rig/hand.R").up : sithlord.transform.Find("rig/hand.L").up;
                        TeleportPlayer(Vector3.Lerp(GorillaTagger.Instance.bodyCollider.transform.position, hand.position + dir * sithdist, 0.1f));
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                        ZeroGravity();
                    }
                    else
                        sithlord = null;
                }
            }

            public static void SafetyBubble()
            {
                foreach (VRRig rig in
                    VRRigCache.ActiveRigs
                        .Where(rig => rig != null && !rig.isLocal)
                        .OrderBy(rig => Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)))
                {
                    if (Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 2f)
                    {
                        Vector3 direction = GorillaTagger.Instance.bodyCollider.transform.position - rig.transform.position;
                        direction = new Vector3(direction.x, 0f, direction.z).normalized;

                        TeleportPlayer(GorillaTagger.Instance.bodyCollider.transform.position + direction * 2f);
                    }
                }
            }

            public static readonly Dictionary<VRRig, List<GameObject>> RigColliders = new Dictionary<VRRig, List<GameObject>>();
            public static void SolidPlayers()
            {
                List<VRRig> toRemove = new List<VRRig>();
                foreach (VRRig rig in RigColliders.Keys)
                {
                    if (!VRRigCache.ActiveRigs.Contains(rig))
                        toRemove.Add(rig);
                }

                foreach (GameObject gameObject in toRemove.SelectMany(removeRig => RigColliders[removeRig]))
                    Object.Destroy(gameObject);

                foreach (VRRig rig in toRemove)
                    RigColliders.Remove(rig);

                toRemove.Clear();

                foreach (var vrrig in VRRigCache.ActiveRigs.Where(vrrig => !vrrig.isLocal))
                {
                    if (!RigColliders.TryGetValue(vrrig, out List<GameObject> colliders))
                    {
                        colliders = new List<GameObject>();

                        GameObject bodyCollider = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        bodyCollider.GetComponent<Renderer>().enabled = false;
                        bodyCollider.transform.localScale = new Vector3(0.3f, 0.55f, 0.3f);
                        colliders.Add(bodyCollider);

                        for (int i = 0; i < 19; i++)
                        {
                            GameObject boneCollider = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            boneCollider.GetComponent<Renderer>().enabled = false;
                            boneCollider.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                            colliders.Add(boneCollider);
                        }

                        RigColliders[vrrig] = colliders;
                    }

                    colliders[0].transform.position = vrrig.head.rigTarget.transform.position + new Vector3(0f, -0.12f, 0f);
                    colliders[0].transform.rotation = vrrig.transform.rotation;

                    for (int i = 0; i < 19; i++)
                    {
                        GameObject boneCollider = colliders[i + 1];

                        Vector3 pointA = vrrig.mainSkin.bones[Visuals.bones[i * 2]].position;
                        Vector3 pointB = vrrig.mainSkin.bones[Visuals.bones[i * 2 + 1]].position;

                        boneCollider.transform.position = Vector3.Lerp(pointA, pointB, 0.5f);
                        boneCollider.transform.LookAt(pointB);
                        boneCollider.transform.localScale = new Vector3(0.2f, 0.2f, Vector3.Distance(pointA, pointB));
                    }
                }
            }

            public static void DisableSolidPlayers()
            {
                foreach (var gameObject in RigColliders.Values.SelectMany(gameObjects => gameObjects))
                    Object.Destroy(gameObject);

                RigColliders.Clear();
            }

            public static int pullPowerInt;
            public static void ChangePullModPower(bool positive = true)
            {
                float[] powers = {
                0.05f,
                0.1f,
                0.2f,
                0.4f
            };
                string[] powerNames = {
                "Normal",
                "Medium",
                "Strong",
                "Powerful"
            };

                if (positive)
                    pullPowerInt++;
                else
                    pullPowerInt--;

                pullPowerInt %= powerNames.Length;
                if (pullPowerInt < 0)
                    pullPowerInt = powerNames.Length - 1;

                pullPower = powers[pullPowerInt];
                Buttons.GetIndex("Change Pull Mod Power").overlapText = "Change Pull Mod Power <color=grey>[</color><color=green>" + powerNames[pullPowerInt] + "</color><color=grey>]</color>";
            }

            private static float pullPower = 0.05f;
            private static readonly Dictionary<bool, bool> previousTouchingGround = new Dictionary<bool, bool>();
            public static void ProcessPullHand(bool left)
            {
                if ((left ? !leftGrab : !rightGrab))
                    return;

                bool touchingGround = GTPlayer.Instance.IsHandTouching(left);
                previousTouchingGround.TryGetValue(left, out bool wasTouchingGround);

                if (!touchingGround && wasTouchingGround)
                {
                    Vector3 normal = GTPlayer.Instance.lastHitInfoHand.normal;
                    Vector3 direction = GorillaTagger.Instance.rigidbody.linearVelocity.X_Z();
                    GTPlayer.Instance.transform.position += (direction - normal * Vector3.Dot(direction, normal)).normalized * (direction.magnitude / GTPlayer.Instance.maxJumpSpeed * (pullPower * 5f)) * (scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
                }

                previousTouchingGround[left] = touchingGround;
            }

            public static void PullMod()
            {
                ProcessPullHand(false);
                ProcessPullHand(true);
            }

            public static GameObject leftThrow;
            public static GameObject rightThrow;
            public static void ThrowControllers()
            {
                if (leftPrimary)
                {
                    if (leftThrow != null)
                    {
                        GTPlayer.Instance.GetControllerTransform(true).position = leftThrow.transform.position;
                        GTPlayer.Instance.GetControllerTransform(true).rotation = leftThrow.transform.rotation;
                    }
                    else
                    {
                        leftThrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        leftThrow.GetComponent<Renderer>().enabled = false;
                        Object.Destroy(leftThrow.GetComponent<BoxCollider>());

                        leftThrow.transform.position = GTPlayer.Instance.GetControllerTransform(true).position;
                        leftThrow.transform.rotation = GTPlayer.Instance.GetControllerTransform(true).rotation;
                        Rigidbody comp = leftThrow.AddComponent(typeof(Rigidbody)) as Rigidbody;
                        comp.linearVelocity = GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0);
                        try
                        {
                            if (GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").GetComponent<GorillaVelocityEstimator>() == null)
                                GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").AddComponent<GorillaVelocityEstimator>();

                            comp.angularVelocity = GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").GetComponent<GorillaVelocityEstimator>().angularVelocity;
                        }
                        catch { }
                    }
                }
                else
                {
                    if (leftThrow != null)
                    {
                        Object.Destroy(leftThrow);
                        leftThrow = null;
                    }
                }

                if (rightPrimary)
                {
                    if (rightThrow != null)
                    {
                        GTPlayer.Instance.GetControllerTransform(false).position = rightThrow.transform.position;
                        GTPlayer.Instance.GetControllerTransform(false).rotation = rightThrow.transform.rotation;
                    }
                    else
                    {
                        rightThrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        rightThrow.GetComponent<Renderer>().enabled = false;
                        Object.Destroy(rightThrow.GetComponent<BoxCollider>());

                        rightThrow.transform.position = GTPlayer.Instance.GetControllerTransform(false).position;
                        rightThrow.transform.rotation = GTPlayer.Instance.GetControllerTransform(false).rotation;
                        Rigidbody comp = rightThrow.AddComponent(typeof(Rigidbody)) as Rigidbody;
                        comp.linearVelocity = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0);
                        try
                        {
                            if (GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").GetComponent<GorillaVelocityEstimator>() == null)
                                GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").AddComponent<GorillaVelocityEstimator>();

                            comp.angularVelocity = GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").GetComponent<GorillaVelocityEstimator>().angularVelocity;
                        }
                        catch { }
                    }
                }
                else
                {
                    if (rightThrow != null)
                    {
                        Object.Destroy(rightThrow);
                        rightThrow = null;
                    }
                }
            }

            public static GameObject flickLeft;
            public static GameObject flickRight;
            public static void EnableControllerFlick()
            {
                flickLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(flickLeft.GetComponent<BoxCollider>());
                flickLeft.GetComponent<Renderer>().enabled = false;
                flickLeft.AddComponent<GorillaVelocityTracker>();
                Rigidbody leftRigid = flickLeft.AddComponent<Rigidbody>();
                leftRigid.isKinematic = true;
                leftRigid.useGravity = false;

                flickRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(flickRight.GetComponent<BoxCollider>());
                flickRight.GetComponent<Renderer>().enabled = false;
                flickRight.AddComponent<GorillaVelocityTracker>();
                Rigidbody rightRigid = flickRight.AddComponent<Rigidbody>();
                rightRigid.isKinematic = true;
                rightRigid.useGravity = false;
            }

            public static void DisableControllerFlick()
            {
                Object.Destroy(flickLeft);
                Object.Destroy(flickRight);
            }

            private static Quaternion initialRotationLeft = Quaternion.identity;
            private static Quaternion initialRotationRight = Quaternion.identity;
            public static void ControllerFlick()
            {
                if (leftPrimary)
                {
                    if (initialRotationLeft == Quaternion.identity)
                        initialRotationLeft = GorillaTagger.Instance.leftHandTransform.rotation;

                    Rigidbody rigidbody = flickLeft.GetComponent<Rigidbody>();
                    if (rigidbody.isKinematic)
                    {
                        rigidbody.isKinematic = false;
                        rigidbody.linearVelocity = rigidbody.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0);
                    }

                    GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.headCollider.transform.position - flickLeft.transform.position;
                    GorillaTagger.Instance.leftHandTransform.rotation = initialRotationLeft;
                }
                else
                {
                    Rigidbody rigidbody = flickLeft.GetComponent<Rigidbody>();
                    rigidbody.isKinematic = true;
                    flickLeft.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
                    initialRotationLeft = Quaternion.identity;
                }

                if (rightPrimary)
                {
                    if (initialRotationRight == Quaternion.identity)
                        initialRotationRight = GorillaTagger.Instance.rightHandTransform.rotation;

                    Rigidbody rigidbody = flickRight.GetComponent<Rigidbody>();
                    if (rigidbody.isKinematic)
                    {
                        rigidbody.isKinematic = false;
                        rigidbody.linearVelocity = rigidbody.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0);
                    }

                    GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position - flickRight.transform.position;
                    GorillaTagger.Instance.rightHandTransform.rotation = initialRotationRight;
                }
                else
                {
                    Rigidbody rigidbody = flickRight.GetComponent<Rigidbody>();
                    rigidbody.isKinematic = true;
                    flickRight.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
                    initialRotationRight = Quaternion.identity;
                }
            }

            public static void StickLongArms()
            {
                if (GTPlayer.Instance == null)
                    return;

                GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * ((armlength - 0.917f) * GTPlayer.Instance.scale);
                GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * ((armlength - 0.917f) * GTPlayer.Instance.scale);
            }

            public static bool passWorldScaleCheck;
            public static Vector3? lastFramePosition;

            public static float worldScale = 1f;

            private static int worldScaleCycle;
            private static readonly float[] worldScaleAmounts = { 0.1f, 0.25f, 0.5f, 0.75f, 1f, 1.25f, 1.5f, 2f, 2.5f, 3f };
            private static readonly string[] worldScaleNames = { "0.1x", "0.25x", "0.5x", "0.75x", "1.0x", "1.25x", "1.5x", "2.0x", "2.5x", "3.0x" };

            public static void WorldScale()
            {
                if (GTPlayer.Instance == null || VRRig.LocalRig == null)
                    return;

                GTPlayer.Instance.transform.localScale = Vector3.one * (VRRig.LocalRig.NativeScale * worldScale);
            }

            public static void DisableWorldScale()
            {
                if (GTPlayer.Instance != null && VRRig.LocalRig != null)
                    GTPlayer.Instance.transform.localScale = Vector3.one * VRRig.LocalRig.NativeScale;
            }

            public static void ChangeWorldScale(bool positive = true)
            {
                if (positive)
                    worldScaleCycle++;
                else
                    worldScaleCycle--;

                worldScaleCycle %= worldScaleAmounts.Length;
                if (worldScaleCycle < 0)
                    worldScaleCycle += worldScaleAmounts.Length;

                worldScale = worldScaleAmounts[worldScaleCycle];

                ButtonInfo amountButton = Buttons.GetIndex("Change World Scale");
                if (amountButton != null)
                    amountButton.overlapText = $"Change World Scale <color=grey>[</color><color=green>{worldScaleNames[worldScaleCycle]}</color><color=grey>]</color>";
            }

            private const float FlipDuration = 0.85f;
            private const float FlipCooldown = 0.2f;

            private sealed class FlipState
            {
                public bool active;
                public float start;
                public Quaternion baseRot;
                public Vector3 axis;
                public float dir;
            }

            private static readonly FlipState backflipState = new FlipState();
            private static readonly FlipState frontflipState = new FlipState();
            private static bool backflipWasPressed;
            private static bool frontflipWasPressed;
            private static float lastFlipTime = -1f;

            public static void Backflip()
            {
                TryFlip(ref backflipWasPressed, leftTrigger > 0.5f, -1f, backflipState, frontflipState);
                UpdateFlip(backflipState);
            }

            public static void Frontflip()
            {
                TryFlip(ref frontflipWasPressed, rightTrigger > 0.5f, 1f, frontflipState, backflipState);
                UpdateFlip(frontflipState);
            }

            public static void DisableBackflip()
            {
                CancelFlip(backflipState);
                backflipWasPressed = false;
            }

            public static void DisableFrontflip()
            {
                CancelFlip(frontflipState);
                frontflipWasPressed = false;
            }

            private static void TryFlip(ref bool wasPressed, bool pressed, float dir, FlipState state, FlipState other)
            {
                GTPlayer gtPlayer = GTPlayer.Instance;
                if (gtPlayer == null || gtPlayer.playerRigidBody == null)
                {
                    wasPressed = pressed;
                    return;
                }

                if (Time.time - lastFlipTime < FlipCooldown)
                {
                    wasPressed = pressed;
                    return;
                }

                if (pressed && !wasPressed && !state.active)
                {
                    CancelFlip(other);
                    StartFlip(state, dir, gtPlayer);
                }

                wasPressed = pressed;
            }

            private static void StartFlip(FlipState state, float dir, GTPlayer gtPlayer)
            {
                lastFlipTime = Time.time;

                Vector3 forward = gtPlayer.headCollider.transform.forward;
                forward.y = 0f;
                if (forward.sqrMagnitude < 0.01f)
                {
                    forward = gtPlayer.playerRigidBody.rotation * Vector3.forward;
                    forward.y = 0f;
                }
                forward.Normalize();

                state.active = true;
                state.start = Time.time;
                state.baseRot = gtPlayer.playerRigidBody.rotation;
                state.axis = Vector3.Cross(forward, Vector3.up).normalized;
                state.dir = dir;
            }

            private static void UpdateFlip(FlipState state)
            {
                if (!state.active)
                    return;

                GTPlayer gtPlayer = GTPlayer.Instance;
                if (gtPlayer == null || gtPlayer.playerRigidBody == null)
                {
                    state.active = false;
                    return;
                }

                float t = (Time.time - state.start) / FlipDuration;
                if (t >= 1f)
                {
                    state.active = false;
                    Quaternion finalRotation = state.baseRot;
                    GTPlayerTransform.ApplyRotationOverride(in finalRotation, Time.frameCount);
                    return;
                }

                float smooth = t * t * (3f - 2f * t);
                float eased = Mathf.Lerp(t, smooth, 0.5f);
                Quaternion rotation = Quaternion.AngleAxis(state.dir * 360f * eased, state.axis) * state.baseRot;
                GTPlayerTransform.ApplyRotationOverride(in rotation, Time.frameCount);
            }

            private static void CancelFlip(FlipState state)
            {
                if (!state.active)
                    return;

                state.active = false;
                Quaternion rotation = state.baseRot;
                GTPlayerTransform.ApplyRotationOverride(in rotation, Time.frameCount);
            }

            public static void EnableSteamLongArms()
            {
                if (GTPlayer.Instance == null || VRRig.LocalRig == null)
                    return;

                if (passWorldScaleCheck)
                {
                    Vector3 headPosition = ControllerInputPoller.DevicePosition(XRNode.Head);
                    Vector3 leftHandPosition = ControllerInputPoller.DevicePosition(XRNode.LeftHand);
                    Vector3 rightHandPosition = ControllerInputPoller.DevicePosition(XRNode.RightHand);

                    bool bothHandsNotMoving = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0).magnitude < 2f && GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0).magnitude < 2f;

                    if (headPosition.Distance(leftHandPosition) < 0.2f && headPosition.Distance(rightHandPosition) < 0.2f && bothHandsNotMoving)
                    {
                        Vector3 position = GorillaTagger.Instance.bodyCollider.transform.position;
                        DisableSteamLongArms();

                        if (lastFramePosition == null)
                            TeleportPlayer(position);

                        lastFramePosition = position;

                        return;
                    }

                    if (lastFramePosition != null)
                    {
                        TeleportPlayer(lastFramePosition.Value);
                        lastFramePosition = null;
                    }
                }

                GTPlayer.Instance.transform.localScale = Vector3.one * (VRRig.LocalRig.NativeScale * armlength);
            }

            public static void DisableSteamLongArms()
            {
                if (GTPlayer.Instance != null && VRRig.LocalRig != null)
                    GTPlayer.Instance.transform.localScale = Vector3.one * VRRig.LocalRig.NativeScale;
            }

            public static float extendingTime;
            public static void Extenders()
            {
                extendingTime += rightJoystickClick ? 0 - Time.unscaledDeltaTime : Time.unscaledDeltaTime;
                if (extendingTime > 1) extendingTime = 1;
                if (extendingTime < 0) extendingTime = 0;

                float delayedLength = (armlength - 1f) * extendingTime + 1f;
                GTPlayer.Instance.transform.localScale = new Vector3(delayedLength, delayedLength, delayedLength);
            }

            public static void MultipliedLongArms()
            {
                GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.headCollider.transform.position - (GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position) * armlength;
                GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.headCollider.transform.position - (GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position) * armlength;
            }

            public static void VerticalLongArms()
            {
                Vector3 lefty = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
                lefty.y *= armlength;
                Vector3 righty = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
                righty.y *= armlength;
                GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.headCollider.transform.position - lefty;
                GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.headCollider.transform.position - righty;
            }

            public static void HorizontalLongArms()
            {
                Vector3 lefty = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
                lefty.x *= armlength;
                lefty.z *= armlength;
                Vector3 righty = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
                righty.x *= armlength;
                righty.z *= armlength;
                GTPlayer.Instance.GetControllerTransform(true).position = GorillaTagger.Instance.headCollider.transform.position - lefty;
                GTPlayer.Instance.GetControllerTransform(false).position = GorillaTagger.Instance.headCollider.transform.position - righty;
            }

            public static GameObject lvT;
            public static GameObject rvT;
            public static void CreateVelocityTrackers()
            {
                lvT = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(lvT.GetComponent<BoxCollider>());
                lvT.GetComponent<Renderer>().enabled = false;
                lvT.AddComponent<GorillaVelocityTracker>();

                rvT = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(rvT.GetComponent<BoxCollider>());
                rvT.GetComponent<Renderer>().enabled = false;
                rvT.AddComponent<GorillaVelocityTracker>();
            }

            public static void DestroyVelocityTrackers()
            {
                Object.Destroy(lvT);
                Object.Destroy(rvT);
            }

            public static float predCount = 0.0125f;
            public static int predInt = 1;
            public static void ChangePredictionAmount(bool positive = true)
            {
                float[] predAmnts = {
                0.00625f,
                0.0125f,
                0.025f,
                0.05f
            };
                string[] predAmntNames = {
                "Low",
                "Normal",
                "High",
                "Extreme"
            };

                if (positive)
                    predInt++;
                else
                    predInt--;

                predInt %= predAmnts.Length;
                if (predInt < 0)
                    predInt = predAmnts.Length - 1;

                predCount = predAmnts[predInt];
                Buttons.GetIndex("Change Prediction Amount").overlapText = "Change Prediction Amount <color=grey>[</color><color=green>" + predAmntNames[predInt] + "</color><color=grey>]</color>";
            }

            public static void VelocityLongArms()
            {
                lvT.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
                rvT.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
                GTPlayer.Instance.GetControllerTransform(true).transform.position -= lvT.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0) * predCount;
                GTPlayer.Instance.GetControllerTransform(false).transform.position -= rvT.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0) * predCount;
            }

            public static int fakeLagDelayIndex = 10;
            private static float fakeLagDelay = 1f;

            public static void ChangeFakeLagStrength(bool positive = true)
            {
                if (positive)
                    fakeLagDelayIndex++;
                else
                    fakeLagDelayIndex--;

                fakeLagDelayIndex %= 21;
                if (fakeLagDelayIndex < 0)
                    fakeLagDelayIndex = 20;

                fakeLagDelay = fakeLagDelayIndex / 10f;
                Buttons.GetIndex("Change Fake Lag Strength").overlapText = "Change Fake Lag Strength <color=grey>[</color><color=green>" + fakeLagDelayIndex + "</color><color=grey>]</color>";
            }

            public static void FakeLag()
            {
                PlayerSerializePatch.delay = Buttons.GetIndex("Fake Lag Others").enabled ? fakeLagDelay : (float?)null;

                SerializePatch.OverrideSerialization = !Buttons.GetIndex("Disable Fake Lag Self").enabled
                    ? (() =>
                    {
                        MassSerialize(true, delay: fakeLagDelay);
                        return false;
                    })
                    : (Func<bool>)null;
            }

            public static void LagRange()
            {
                bool isTagged = VRRig.LocalRig.IsTagged();

                VRRig closestRig = VRRigCache.ActiveRigs
                    .Where(rig => rig != null && !rig.isLocal &&
                                      (isTagged ? !rig.IsTagged() : rig.IsTagged()))
                    .OrderBy(rig => Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position))
                    .FirstOrDefault();

                float rigDistance = closestRig == null ? float.MaxValue :
                              Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, closestRig.transform.position);

                if (rigDistance < 15f)
                {
                    float lagPower = Mathf.Clamp(rigDistance, 1f, 15f) / 15f;
                    PhotonNetwork.SerializationRate = 4 + (int)Math.Ceiling(lagPower * 6f);
                }
            }

            public static bool isBlinking;
            public static void Blink()
            {
                SerializePatch.OverrideSerialization = () => false;
                PlayerSerializePatch.stopSerialization = true;
                isBlinking = true;
            }

            public static void DisableBlink()
            {
                SerializePatch.OverrideSerialization = null;
                PlayerSerializePatch.stopSerialization = false;
                isBlinking = false;
            }

            public static int timerPowerIndex = 15;
            public static void ChangeTimerSpeed(bool positive = true)
            {
                if (positive)
                    timerPowerIndex++;
                else
                    timerPowerIndex--;

                timerPowerIndex %= 51;
                if (timerPowerIndex < 1)
                    timerPowerIndex = 50;

                timerPower = timerPowerIndex / 10f;
                Buttons.GetIndex("Change Timer Speed").overlapText = "Change Timer Speed <color=grey>[</color><color=green>" + (timerPowerIndex / 10f) + "</color><color=grey>]</color>";
            }

            private static float timerPower = 1.5f;
            public static void Timer()
            {
                GTPlayer.Instance.debugMovement = true;
                Time.timeScale = timerPower;
            }

            public static void FlickJump()
            {
                if (rightPrimary)
                    GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.rightHandTransform.position + new Vector3(0f, -1.5f, 0f);
            }

            public static Vector3? longJumpPower;
            public static float? keepVelocityUntil;
            public static Vector3? velocity;

            public static float playspaceAbusePower = 0.004f;
            public static void PlayspaceAbuse()
            {
                if (rightPrimary)
                {
                    keepVelocityUntil ??= Time.time + 0.5f;
                    velocity ??= GorillaTagger.Instance.rigidbody.linearVelocity;

                    if (Time.time < keepVelocityUntil)
                        GorillaTagger.Instance.rigidbody.linearVelocity = velocity.Value;

                    longJumpPower ??= (GorillaTagger.Instance.rigidbody.linearVelocity * playspaceAbusePower).X_Z();
                    GTPlayer.Instance.transform.position += longJumpPower.Value;
                }
                else
                {
                    longJumpPower = null;
                    velocity = null;
                }
            }

            public static void BunnyHop()
            {
                Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out var Ray, 512f, GTPlayer.Instance.locomotionEnabledLayers);

                if (Ray.distance < 0.15f)
                    GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, GTPlayer.Instance.jumpMultiplier * 2.727272727f, GorillaTagger.Instance.rigidbody.linearVelocity.z);
            }

            public static void Strafe()
            {
                Vector3 direction = Buttons.GetIndex("Hand Oriented Strafe").enabled
                    ? new Vector3(-GorillaTagger.Instance.rightHandTransform.up.x, 0f, -GorillaTagger.Instance.rightHandTransform.up.z).normalized
                    : GorillaTagger.Instance.bodyCollider.transform.forward;

                float power = GTPlayer.Instance.maxJumpSpeed;
                Vector3 velocity = direction * power;

                GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(velocity.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, velocity.z);
            }

            public static void DynamicStrafe()
            {
                Vector3 direction = Buttons.GetIndex("Hand Oriented Strafe").enabled
                    ? new Vector3(-GorillaTagger.Instance.rightHandTransform.up.x, 0f, -GorillaTagger.Instance.rightHandTransform.up.z).normalized
                    : GorillaTagger.Instance.bodyCollider.transform.forward;

                float power = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, 0, GorillaTagger.Instance.rigidbody.linearVelocity.z).magnitude;
                Vector3 velocity = direction * power;

                GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(velocity.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, velocity.z);
            }

            public static void GroundHelper()
            {
                if (rightGrab)
                {
                    Vector3 x3 = GorillaTagger.Instance.rigidbody.linearVelocity;
                    if (x3.y > 0f)
                        GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(x3.x, 0f, x3.z);
                }
            }

            private static float preBounciness;
            private static PhysicsMaterialCombine whateverthisis = PhysicsMaterialCombine.Maximum;
            private static float preFrictiness;

            public static void PreBouncy()
            {
                preBounciness = GorillaTagger.Instance.bodyCollider.material.bounciness;
                whateverthisis = GorillaTagger.Instance.bodyCollider.material.bounceCombine;
                preFrictiness = GorillaTagger.Instance.bodyCollider.material.dynamicFriction;
            }

            public static void Bouncy()
            {
                GorillaTagger.Instance.bodyCollider.material.bounciness = 1f;
                GorillaTagger.Instance.bodyCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
                GorillaTagger.Instance.bodyCollider.material.dynamicFriction = 0f;
            }

            public static void PostBouncy()
            {
                GorillaTagger.Instance.bodyCollider.material.bounciness = preBounciness;
                GorillaTagger.Instance.bodyCollider.material.bounceCombine = whateverthisis;
                GorillaTagger.Instance.bodyCollider.material.dynamicFriction = preFrictiness;
            }

            public static void DisableWater()
            {
                foreach (WaterVolume waterVolume in GetAllType<WaterVolume>())
                {
                    GameObject v = waterVolume.gameObject;
                    v.layer = LayerMask.NameToLayer("TransparentFX");
                }
            }

            public static void SolidWater()
            {
                foreach (WaterVolume waterVolume in GetAllType<WaterVolume>())
                {
                    GameObject v = waterVolume.gameObject;
                    v.layer = LayerMask.NameToLayer("Default");
                }
            }

            public static void FixWater()
            {
                foreach (WaterVolume waterVolume in GetAllType<WaterVolume>())
                {
                    GameObject v = waterVolume.gameObject;
                    v.layer = LayerMask.NameToLayer("Water");
                }
            }

            public static GameObject airSwimPart;
            private static GameObject airSwimTemplate;
            private static float nextAirSwimLookup;
            private static bool airSwimLookupFailed;
            private static bool airSwimMoved;
            private static Vector3 airSwimOriginalPosition;
            private static Vector3 airSwimOriginalScale;
            private static readonly List<Renderer> airSwimRenderers = new List<Renderer>();

            public static void AirSwim()
            {
                if (GorillaTagger.Instance == null || GorillaTagger.Instance.headCollider == null || GTPlayer.Instance == null)
                    return;

                if (airSwimTemplate == null && Time.time >= nextAirSwimLookup)
                {
                    nextAirSwimLookup = Time.time + 2f;
                    airSwimTemplate = GetObject("Environment Objects/LocalObjects_Prefab/ForestToBeach/ForestToBeach_Prefab_V4/CaveWaterVolume");

                    if (airSwimTemplate == null)
                    {
                        WaterVolume waterVolume = GetAllType<WaterVolume>().FirstOrDefault();
                        airSwimTemplate = waterVolume != null ? waterVolume.gameObject : null;
                    }

                    if (airSwimTemplate == null && !airSwimLookupFailed)
                    {
                        airSwimLookupFailed = true;
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Air Swim could not find a water volume in this game scene.", 5000);
                    }
                }

                if (airSwimTemplate == null)
                    return;

                if (!airSwimMoved)
                {
                    airSwimMoved = true;
                    airSwimOriginalPosition = airSwimTemplate.transform.position;
                    airSwimOriginalScale = airSwimTemplate.transform.localScale;
                    airSwimTemplate.SetActive(true);

                    airSwimRenderers.Clear();
                    foreach (Renderer renderer in airSwimTemplate.GetComponentsInChildren<Renderer>(true))
                    {
                        if (renderer == null) continue;
                        renderer.enabled = false;
                        airSwimRenderers.Add(renderer);
                    }

                    airSwimTemplate.transform.localScale = new Vector3(5f, 5f, 5f);
                }

                if (GTPlayer.Instance.audioManager != null)
                    GTPlayer.Instance.audioManager.UnsetMixerSnapshot();

                airSwimTemplate.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 2.5f, 0f);
            }

            public static void DisableAirSwim()
            {
                if (airSwimTemplate != null && airSwimMoved)
                {
                    airSwimTemplate.transform.position = airSwimOriginalPosition;
                    airSwimTemplate.transform.localScale = airSwimOriginalScale;

                    foreach (Renderer renderer in airSwimRenderers)
                    {
                        if (renderer != null)
                            renderer.enabled = true;
                    }
                    airSwimRenderers.Clear();
                }

                airSwimMoved = false;
                airSwimTemplate = null;
                airSwimLookupFailed = false;
                nextAirSwimLookup = 0f;
            }

            private static List<float> swimBaseDampingHalfLife;
            private static List<float> swimUnderWaterDampingHalfLife;
            private static List<float> swimDrainRates;
            private static float nextSwimSpeedUpdate;

            public static void SetSwimSpeed(float speed = 3f)
            {
                if (speed <= 3f)
                {
                    if (swimBaseDampingHalfLife == null)
                        return;

                    for (int i = 0; i < GTPlayer.Instance.swimmingParamsList.Count && i < swimBaseDampingHalfLife.Count; i++)
                    {
                        GTPlayer.Instance.swimmingParamsList[i].baseUnderWaterDampingHalfLife = swimBaseDampingHalfLife[i];
                        GTPlayer.Instance.swimmingParamsList[i].swimUnderWaterDampingHalfLife = swimUnderWaterDampingHalfLife[i];
                        GTPlayer.Instance.swimmingParamsList[i].swimmingVelocityOutOfWaterDrainRate = swimDrainRates[i];
                    }

                    swimBaseDampingHalfLife = null;
                    swimUnderWaterDampingHalfLife = null;
                    swimDrainRates = null;
                    nextSwimSpeedUpdate = 0f;
                    return;
                }

                if (Time.time < nextSwimSpeedUpdate)
                    return;

                nextSwimSpeedUpdate = Time.time + 1f;

                if (swimBaseDampingHalfLife == null)
                {
                    swimBaseDampingHalfLife = GTPlayer.Instance.swimmingParamsList.Select(s => s.baseUnderWaterDampingHalfLife).ToList();
                    swimUnderWaterDampingHalfLife = GTPlayer.Instance.swimmingParamsList.Select(s => s.swimUnderWaterDampingHalfLife).ToList();
                    swimDrainRates = GTPlayer.Instance.swimmingParamsList.Select(s => s.swimmingVelocityOutOfWaterDrainRate).ToList();
                }

                for (int i = 0; i < GTPlayer.Instance.swimmingParamsList.Count && i < swimBaseDampingHalfLife.Count; i++)
                {
                    GTPlayer.Instance.swimmingParamsList[i].baseUnderWaterDampingHalfLife = swimBaseDampingHalfLife[i] * 0.05f;
                    GTPlayer.Instance.swimmingParamsList[i].swimUnderWaterDampingHalfLife = swimUnderWaterDampingHalfLife[i] * 0.05f;
                    GTPlayer.Instance.swimmingParamsList[i].swimmingVelocityOutOfWaterDrainRate = swimDrainRates[i] * 0.1f;
                }
            }

            private static List<float> waterSurfaceJumpAmount;
            private static List<float> waterSurfaceJumpMaxSpeed;
            public static void WaterRunHelper(bool enable)
            {
                if (enable)
                {
                    waterSurfaceJumpAmount = GTPlayer.Instance.swimmingParamsList.Select(s => s.waterSurfaceJumpAmount).ToList();
                    waterSurfaceJumpMaxSpeed = GTPlayer.Instance.swimmingParamsList.Select(s => s.waterSurfaceJumpMaxSpeed).ToList();

                    GTPlayer.Instance.swimmingParamsList.ForEach(s =>
                    {
                        s.waterSurfaceJumpAmount = 1.25f;
                        s.waterSurfaceJumpMaxSpeed = 4.333f;
                    });
                }
                else
                {
                    for (int i = 0; i < GTPlayer.Instance.swimmingParamsList.Count; i++)
                    {
                        GTPlayer.Instance.swimmingParamsList[i].waterSurfaceJumpAmount = waterSurfaceJumpAmount[i];
                        GTPlayer.Instance.swimmingParamsList[i].waterSurfaceJumpMaxSpeed = waterSurfaceJumpMaxSpeed[i];
                    }
                }
            }

            private static float nextUnderwaterVisionCheck;
            private static readonly List<UnderwaterCameraEffect> disabledUnderwaterEffects = new List<UnderwaterCameraEffect>();

            public static void Enable_UnderwaterVision()
            {
                if (Time.time < nextUnderwaterVisionCheck)
                    return;

                nextUnderwaterVisionCheck = Time.time + 1f;

                foreach (UnderwaterCameraEffect underwaterEffect in Object.FindObjectsByType<UnderwaterCameraEffect>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (underwaterEffect.enabled)
                    {
                        underwaterEffect.enabled = false;
                        disabledUnderwaterEffects.Add(underwaterEffect);
                    }
                }
            }

            public static void Disable_UnderwaterVision()
            {
                foreach (UnderwaterCameraEffect underwaterEffect in disabledUnderwaterEffects)
                {
                    if (underwaterEffect != null)
                        underwaterEffect.enabled = true;
                }

                disabledUnderwaterEffects.Clear();
                nextUnderwaterVisionCheck = 0f;
            }

            public static void PiggybackGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        TeleportPlayer(lockTarget.transform.position + new Vector3(0f, 0.5f, 0f));
                        GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void PiggybackAll()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig.LocalRig.transform.position = GetVRRigFromPlayer(Player).headMesh.transform.position;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };
            }

            public static void CopyMovementGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        CopyMovementPlayer(GetPlayerFromVRRig(lockTarget));

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void CopyMovementPlayer(NetPlayer player, bool fingers = true)
            {
                VRRig targetRig = GetVRRigFromPlayer(player);
                VRRig.LocalRig.enabled = false;

                VRRig.LocalRig.transform.position = targetRig.transform.position;
                VRRig.LocalRig.transform.rotation = targetRig.transform.rotation;

                VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.leftHandTransform.position;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.rightHandTransform.position;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = targetRig.leftHandTransform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = targetRig.rightHandTransform.rotation;

                if (fingers)
                {
                    VRRig.LocalRig.leftIndex.calcT = targetRig.leftIndex.calcT;
                    VRRig.LocalRig.leftMiddle.calcT = targetRig.leftMiddle.calcT;
                    VRRig.LocalRig.leftThumb.calcT = targetRig.leftThumb.calcT;

                    VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                    VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                    VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                    VRRig.LocalRig.rightIndex.calcT = targetRig.rightIndex.calcT;
                    VRRig.LocalRig.rightMiddle.calcT = targetRig.rightMiddle.calcT;
                    VRRig.LocalRig.rightThumb.calcT = targetRig.rightThumb.calcT;

                    VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                    VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                    VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
                }

                VRRig.LocalRig.head.rigTarget.transform.rotation = targetRig.headMesh.transform.rotation;
            }

            public static void CopyMovementAll()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        CopyMovementPlayer(Player, false);
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.enabled = true;

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            public static void FollowPlayer(NetPlayer player, bool fingers = true)
            {
                VRRig targetRig = GetVRRigFromPlayer(player);
                VRRig.LocalRig.enabled = false;

                Vector3 look = targetRig.transform.position - VRRig.LocalRig.transform.position;
                look.Normalize();

                Vector3 position = VRRig.LocalRig.transform.position + look * (FlySpeed / 2f * Time.deltaTime);

                VRRig.LocalRig.transform.position = position;
                VRRig.LocalRig.transform.LookAt(targetRig.transform.position);

                VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                FixRigHandRotation();

                if (fingers)
                {
                    VRRig.LocalRig.leftIndex.calcT = 0f;
                    VRRig.LocalRig.leftMiddle.calcT = 0f;
                    VRRig.LocalRig.leftThumb.calcT = 0f;

                    VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                    VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                    VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                    VRRig.LocalRig.rightIndex.calcT = 0f;
                    VRRig.LocalRig.rightMiddle.calcT = 0f;
                    VRRig.LocalRig.rightThumb.calcT = 0f;

                    VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                    VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                    VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
                }
            }

            public static void FollowPlayerGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        FollowPlayer(GetPlayerFromVRRig(lockTarget));

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static readonly Dictionary<VRRig, Vector3> followPositions = new Dictionary<VRRig, Vector3>();
            public static void FollowAllPlayers()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        Vector3 position = followPositions.GetValueOrDefault(targetRig, archivePos);

                        Vector3 look = targetRig.transform.position - position;
                        look.Normalize();

                        position += look * (FlySpeed / 2f * Time.deltaTime);

                        followPositions.Remove(targetRig);

                        followPositions.Add(targetRig, position);

                        VRRig.LocalRig.transform.position = position;
                        VRRig.LocalRig.transform.LookAt(targetRig.transform.position);

                        VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                        VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                        FixRigHandRotation();

                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            public static void OrbitPlayerGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        VRRig.LocalRig.enabled = false;

                        VRRig.LocalRig.transform.position = lockTarget.transform.position + new Vector3(Mathf.Cos(Time.frameCount / 20f), 0.5f, Mathf.Sin(Time.frameCount / 20f));
                        VRRig.LocalRig.transform.LookAt(lockTarget.transform.position);

                        VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                        VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                        FixRigHandRotation();

                        VRRig.LocalRig.leftIndex.calcT = 0f;
                        VRRig.LocalRig.leftMiddle.calcT = 0f;
                        VRRig.LocalRig.leftThumb.calcT = 0f;

                        VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                        VRRig.LocalRig.rightIndex.calcT = 0f;
                        VRRig.LocalRig.rightMiddle.calcT = 0f;
                        VRRig.LocalRig.rightThumb.calcT = 0f;

                        VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void OrbitAllPlayers()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position + new Vector3(Mathf.Cos(Time.frameCount / 20f), 0.5f, Mathf.Sin(Time.frameCount / 20f));
                        VRRig.LocalRig.transform.LookAt(targetRig.transform.position);

                        VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                        VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;

                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            public static void JumpscareGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        VRRig.LocalRig.enabled = false;

                        VRRig.LocalRig.transform.position = lockTarget.headMesh.transform.position + lockTarget.headMesh.transform.forward * Random.Range(0.1f, 0.5f);
                        VRRig.LocalRig.head.rigTarget.transform.LookAt(lockTarget.headMesh.transform.position);
                        Quaternion dirLook = VRRig.LocalRig.head.rigTarget.transform.rotation;

                        VRRig.LocalRig.transform.rotation = dirLook;

                        VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.headMesh.transform.position + lockTarget.headMesh.transform.right * 0.2f;
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.headMesh.transform.position + lockTarget.headMesh.transform.right * -0.2f;

                        VRRig.LocalRig.head.rigTarget.transform.rotation = dirLook;

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                        FixRigHandRotation();

                        VRRig.LocalRig.leftIndex.calcT = 0f;
                        VRRig.LocalRig.leftMiddle.calcT = 0f;
                        VRRig.LocalRig.leftThumb.calcT = 0f;

                        VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                        VRRig.LocalRig.rightIndex.calcT = 0f;
                        VRRig.LocalRig.rightMiddle.calcT = 0f;
                        VRRig.LocalRig.rightThumb.calcT = 0f;

                        VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void JumpscareAll()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.headMesh.transform.position + targetRig.headMesh.transform.forward * Random.Range(0.1f, 0.5f);
                        VRRig.LocalRig.head.rigTarget.transform.LookAt(targetRig.headMesh.transform.position);
                        Quaternion dirLook = VRRig.LocalRig.head.rigTarget.transform.rotation;

                        VRRig.LocalRig.transform.rotation = dirLook;

                        VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.headMesh.transform.position + targetRig.headMesh.transform.right * 0.2f;
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.headMesh.transform.position + targetRig.headMesh.transform.right * -0.2f;

                        VRRig.LocalRig.head.rigTarget.transform.rotation = dirLook;

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            private static bool annoyPlayerGunFailureLogged;
            private static bool intercourseGunFailureLogged;

            private static bool CanRunTargetedGun()
            {
                return VRRig.LocalRig != null
                    && VRRig.LocalRig.head != null
                    && VRRig.LocalRig.head.rigTarget != null
                    && VRRig.LocalRig.leftHand != null
                    && VRRig.LocalRig.leftHand.rigTarget != null
                    && VRRig.LocalRig.rightHand != null
                    && VRRig.LocalRig.rightHand.rigTarget != null
                    && VRRig.LocalRig.leftIndex != null
                    && VRRig.LocalRig.leftMiddle != null
                    && VRRig.LocalRig.leftThumb != null
                    && VRRig.LocalRig.rightIndex != null
                    && VRRig.LocalRig.rightMiddle != null
                    && VRRig.LocalRig.rightThumb != null
                    && GorillaTagger.Instance != null
                    && PhotonNetwork.InRoom;
            }

            private static void DisableBrokenTargetedGun(string buttonName, ref bool failureLogged, Exception exception)
            {
                if (!failureLogged)
                {
                    failureLogged = true;
                    LogManager.LogError(buttonName + " disabled because the current Gorilla Tag rig is incompatible: " + exception.Message);
                }

                gunLocked = false;
                lockTarget = null;
                if (VRRig.LocalRig != null)
                    VRRig.LocalRig.enabled = true;

                ButtonInfo button = Buttons.GetIndex(buttonName);
                if (button != null)
                    button.enabled = false;
            }

            public static void AnnoyPlayerGun()
            {
                if (!CanRunTargetedGun())
                {
                    gunLocked = false;
                    lockTarget = null;
                    return;
                }

                try
                {
                    if (!GetGunInput(false))
                    {
                        if (gunLocked)
                        {
                            gunLocked = false;
                            VRRig.LocalRig.enabled = true;
                        }

                        return;
                    }

                    var gunData = RenderGun();
                    RaycastHit ray = gunData.Ray;

                    if (gunLocked && (lockTarget == null || lockTarget.IsLocal()))
                    {
                        gunLocked = false;
                        lockTarget = null;
                        VRRig.LocalRig.enabled = true;
                    }

                    if (gunLocked && lockTarget != null)
                    {
                        VRRig.LocalRig.enabled = false;

                        Vector3 position = lockTarget.transform.position + RandomVector3();
                        VRRig.LocalRig.transform.position = position;
                        VRRig.LocalRig.transform.LookAt(lockTarget.transform.position);
                        VRRig.LocalRig.head.rigTarget.transform.rotation = RandomQuaternion();
                        VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.transform.position + RandomVector3();
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.transform.position + RandomVector3();
                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomQuaternion();
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomQuaternion();

                        VRRig.LocalRig.leftIndex.calcT = 0f;
                        VRRig.LocalRig.leftMiddle.calcT = 0f;
                        VRRig.LocalRig.leftThumb.calcT = 0f;
                        VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                        VRRig.LocalRig.rightIndex.calcT = 0f;
                        VRRig.LocalRig.rightMiddle.calcT = 0f;
                        VRRig.LocalRig.rightThumb.calcT = 0f;
                        VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.rightThumb.LerpFinger(1f, false);

                        Sound.SoundSpam(337, true);
                    }

                    if (GetGunInput(true) && ray.collider != null)
                    {
                        VRRig gunTarget = GetRigFromHit(ray);
                        if (gunTarget != null && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                catch (Exception exception)
                {
                    DisableBrokenTargetedGun("Annoy Player Gun", ref annoyPlayerGunFailureLogged, exception);
                }
            }

            public static void AnnoyAllPlayers()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        Vector3 position = targetRig.transform.position + RandomVector3();

                        VRRig.LocalRig.transform.position = position;
                        VRRig.LocalRig.transform.LookAt(targetRig.transform.position);

                        VRRig.LocalRig.head.rigTarget.transform.rotation = RandomQuaternion();
                        VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.transform.position + RandomVector3();
                        VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.transform.position + RandomVector3();

                        VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomQuaternion();
                        VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomQuaternion();

                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            public static void ConfusePlayerGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        VRRig.LocalRig.enabled = false;
                        VRRig.LocalRig.transform.position = lockTarget.transform.position - new Vector3(0f, 2f, 0f);

                        if (Time.time > Fun.splashDel)
                        {
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", GetPlayerFromVRRig(lockTarget), lockTarget.transform.position + RandomVector3(0.5f), RandomQuaternion(), 4f, 100f, true, false);
                            RPCProtection();
                            Fun.splashDel = Time.time + 0.1f;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void ConfuseAllPlayers()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position - Vector3.up * 2f;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };
            }

            public static void ConfuseAllPlayersSplash()
            {
                if (Time.time > Fun.splashDel)
                {
                    Fun.splashDel = Time.time + 0.05f;
                    VRRig rig = GetRandomVRRig(false);
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", GetPlayerFromVRRig(rig), rig.transform.position + RandomVector3(0.5f), RandomQuaternion(), 4f, 100f, true, false);
                }
            }

            public static bool tinnitusSelf;

            public static int targetHz = 6000;
            public static void ChangeTinnitusHz(bool positive = true)
            {
                if (positive)
                    targetHz += 500;
                else
                    targetHz -= 500;

                if (targetHz > 7500)
                    targetHz = 4000;
                if (targetHz < 4000)
                    targetHz = 7500;

                tinnitus = null;

                Buttons.GetIndex("Change Tinnitus Hertz").overlapText = "Change Tinnitus Hertz <color=grey>[</color><color=green>" + targetHz + "</color><color=grey>]</color>";
            }
            public static AudioClip CreateTinnitusSound()
            {
                int sampleRate = 48000;
                int samples = (int)(sampleRate * 180f);
                AudioClip clip = AudioClip.Create("Tinnitus", samples, 1, sampleRate, false);

                float[] data = new float[samples];
                int samplesPerWave = sampleRate / targetHz;

                for (int i = 0; i < samples; i++)
                {
                    data[i] = (i % samplesPerWave) < (samplesPerWave / 2) ? 1f : -1f;
                }

                clip.SetData(data, 0);
                return clip;
            }

            public static AudioClip tinnitus;
            public static void TinnitusGun()
            {

                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && !gunLocked)
                        {
                            if (!PhotonNetwork.InRoom) return;
                            gunLocked = true;
                            lockTarget = gunTarget;

                            if (tinnitus == null)
                                tinnitus = CreateTinnitusSound();
                            Sound.PlayAudio(tinnitus);

                            GorillaTagger.Instance.myRecorder.DebugEchoMode = tinnitusSelf;

                            SerializePatch.OverrideSerialization = () =>
                            {
                                NetPlayer target = GetPlayerFromVRRig(lockTarget);
                                MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                                Vector3 positionArchive = VRRig.LocalRig.transform.position;
                                VRRig.LocalRig.transform.position = lockTarget.transform.position - (lockTarget.headMesh.transform.forward * 0.2f);
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { target.ActorNumber } });

                                VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = PhotonNetwork.PlayerList.Where(plr => plr.ActorNumber != target.ActorNumber).Select(plr => plr.ActorNumber).ToArray() });

                                RPCProtection();
                                VRRig.LocalRig.transform.position = positionArchive;

                                return false;
                            };
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        Sound.FixMicrophone();
                        SerializePatch.OverrideSerialization = null;
                    }
                }
            }

            public static void TinnitusAll()
            {
                if (!PhotonNetwork.InRoom) return;
                if (tinnitus == null)
                    tinnitus = CreateTinnitusSound();
                Sound.PlayAudio(tinnitus);
                GorillaTagger.Instance.myRecorder.DebugEchoMode = tinnitusSelf;

                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position - (targetRig.headMesh.transform.forward * 0.2f);
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };
            }

            public static void DisableTinnitus()
            {
                SerializePatch.OverrideSerialization = null;
                Sound.FixMicrophone();
            }

            private static float hoverboardSpawnDelay;
            private static float soundSpamDelay;
            public static void OverstimulateGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > Fun.splashDel)
                        {
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", GetPlayerFromVRRig(lockTarget), lockTarget.headMesh.transform.TransformPoint(Vector3.forward * 0.2f), RandomQuaternion(), 4f, 100f, true, false);
                            Fun.splashDel = Time.time + 0.1f;
                        }

                        if (Random.Range(0f, 1f) > 0.5f)
                        {
                            if (Time.time > soundSpamDelay)
                            {
                                soundSpamDelay = Time.time + 0.1f;
                                GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", lockTarget.GetPhotonPlayer(), Random.Range(336, 338), false, 999999f);
                            }
                        }
                        else
                        {
                            if (Time.time > soundSpamDelay)
                            {
                                int[] sounds = {
                                Random.Range(40,54),
                                Random.Range(214,221)
                            };

                                soundSpamDelay = Time.time + 0.1f;
                                GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", lockTarget.GetPhotonPlayer(), sounds[Random.Range(0, 1)], false, 999999f);
                            }
                        }

                        if (Time.time > hoverboardSpawnDelay)
                        {
                            hoverboardSpawnDelay = Time.time + 0.25f;

                            FreeHoverboardManager.DataPerPlayer orCreatePlayerData = FreeHoverboardManager.instance.GetOrCreatePlayerData(NetworkSystem.Instance.LocalPlayer.ActorNumber);
                            int boardIndex = orCreatePlayerData.board0.gameObject.activeSelf ? ((!orCreatePlayerData.board1.gameObject.activeSelf) ? 1 : (1 - FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex)) : 0;

                            FreeHoverboardManager.instance.photonView.RPC("DropBoard_RPC", lockTarget.GetPhotonPlayer(), boardIndex == 1,
                                BitPackUtils.PackWorldPosForNetwork(lockTarget.headMesh.transform.TransformPoint(Vector3.forward * 0.2f)),
                                BitPackUtils.PackQuaternionForNetwork(RandomQuaternion()),
                                BitPackUtils.PackWorldPosForNetwork(RandomVector3(3)), BitPackUtils.PackWorldPosForNetwork(RandomVector3(3)),
                                BitPackUtils.PackColorForNetwork(RandomColor()));

                            FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex = boardIndex;
                        }

                        RPCProtection();
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && !gunLocked)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;

                            SerializePatch.OverrideSerialization = () =>
                            {
                                NetPlayer target = GetPlayerFromVRRig(lockTarget);
                                MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                                Vector3 positionArchive = VRRig.LocalRig.transform.position;
                                VRRig.LocalRig.transform.position = lockTarget.transform.position + RandomVector3();
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { target.ActorNumber } });

                                RPCProtection();
                                VRRig.LocalRig.transform.position = positionArchive;
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = PhotonNetwork.PlayerList.Where(plr => plr.ActorNumber != target.ActorNumber).Select(plr => plr.ActorNumber).ToArray() });

                                return false;
                            };
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        SerializePatch.OverrideSerialization = null;
                    }
                }
            }

            public static void OverstimulateAll()
            {
                SerializePatch.OverrideSerialization ??= () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });
                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);
                        VRRig.LocalRig.transform.position = targetRig.transform.position + RandomVector3();
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }
                    RPCProtection();
                    VRRig.LocalRig.transform.position = archivePos;
                    return false;
                };

                VRRig randomRig = GetRandomVRRig(false);

                if (Time.time > Fun.splashDel)
                {
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", GetPlayerFromVRRig(randomRig), randomRig.headMesh.transform.TransformPoint(Vector3.forward * 0.2f), RandomQuaternion(), 4f, 100f, true, false);
                    Fun.splashDel = Time.time + 0.1f;
                }

                if (Random.Range(0f, 1f) > 0.5f)
                {
                    if (Time.time > soundSpamDelay)
                    {
                        soundSpamDelay = Time.time + 0.1f;
                        GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", randomRig.GetPhotonPlayer(), Random.Range(336, 338), false, 999999f);
                    }
                }
                else
                {
                    if (Time.time > soundSpamDelay)
                    {
                        int[] sounds = {
                        Random.Range(40,54),
                        Random.Range(214,221)
                    };

                        soundSpamDelay = Time.time + 0.1f;
                        GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", randomRig.GetPhotonPlayer(), sounds[Random.Range(0, 1)], false, 999999f);
                    }
                }

                if (Time.time > hoverboardSpawnDelay)
                {
                    hoverboardSpawnDelay = Time.time + 0.25f;

                    FreeHoverboardManager.DataPerPlayer orCreatePlayerData = FreeHoverboardManager.instance.GetOrCreatePlayerData(NetworkSystem.Instance.LocalPlayer.ActorNumber);
                    int boardIndex = orCreatePlayerData.board0.gameObject.activeSelf ? ((!orCreatePlayerData.board1.gameObject.activeSelf) ? 1 : (1 - FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex)) : 0;

                    FreeHoverboardManager.instance.photonView.RPC("DropBoard_RPC", randomRig.GetPhotonPlayer(), boardIndex == 1,
                        BitPackUtils.PackWorldPosForNetwork(randomRig.headMesh.transform.TransformPoint(Vector3.forward * 0.2f)),
                        BitPackUtils.PackQuaternionForNetwork(RandomQuaternion()),
                        BitPackUtils.PackWorldPosForNetwork(RandomVector3(3)), BitPackUtils.PackWorldPosForNetwork(RandomVector3(3)),
                        BitPackUtils.PackColorForNetwork(RandomColor()));

                    FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex = boardIndex;
                }
            }

            public static void ShutdownHeadsetGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        Fun.HoverboardScreenTarget(lockTarget, Color.black);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;

                            Sound.PlayAudio(LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Fun/shutdown.ogg", "Audio/Mods/Fun/shutdown.ogg"));
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void ShutdownHeadsetAll() =>
                Fun.HoverboardScreenAll(Color.black);

            public static void SchizophrenicGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && !gunLocked)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;

                            SerializePatch.OverrideSerialization = () =>
                            {
                                NetPlayer target = GetPlayerFromVRRig(lockTarget);
                                MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                                Vector3 positionArchive = VRRig.LocalRig.transform.position;
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = PhotonNetwork.PlayerList.Where(plr => plr.ActorNumber != target.ActorNumber).Select(plr => plr.ActorNumber).ToArray() });

                                VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { target.ActorNumber } });

                                RPCProtection();
                                VRRig.LocalRig.transform.position = positionArchive;

                                return false;
                            };
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        SerializePatch.OverrideSerialization = null;
                    }
                }
            }

            public static void ReverseSchizoGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && !gunLocked)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;

                            SerializePatch.OverrideSerialization = () =>
                            {
                                NetPlayer target = GetPlayerFromVRRig(lockTarget);
                                MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                                Vector3 positionArchive = VRRig.LocalRig.transform.position;
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { target.ActorNumber } });

                                VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = PhotonNetwork.PlayerList.Where(plr => plr.ActorNumber != target.ActorNumber).Select(plr => plr.ActorNumber).ToArray() });

                                RPCProtection();
                                VRRig.LocalRig.transform.position = positionArchive;

                                return false;
                            };
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        SerializePatch.OverrideSerialization = null;
                    }
                }
            }

            public static void IntercourseGun()
            {
                if (!CanRunTargetedGun())
                {
                    gunLocked = false;
                    lockTarget = null;
                    return;
                }

                try
                {
                    if (GetGunInput(false))
                    {
                        var gunData = RenderGun();
                        RaycastHit ray = gunData.Ray;

                        if (gunLocked && (lockTarget == null || lockTarget.IsLocal()))
                        {
                            gunLocked = false;
                            lockTarget = null;
                            VRRig.LocalRig.enabled = true;
                        }

                        if (gunLocked && lockTarget != null)
                        {
                            VRRig.LocalRig.enabled = false;

                            if (!Buttons.GetIndex("Reverse Intercourse").enabled)
                            {
                                VRRig.LocalRig.transform.position = lockTarget.transform.position + lockTarget.transform.forward * -(0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f);
                                VRRig.LocalRig.transform.rotation = lockTarget.transform.rotation;
                                VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * -0.2f + lockTarget.transform.up * -0.4f;
                                VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * 0.2f + lockTarget.transform.up * -0.4f;
                                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = lockTarget.transform.rotation;
                                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = lockTarget.transform.rotation;
                            }
                            else
                            {
                                VRRig.LocalRig.transform.position = lockTarget.transform.position + lockTarget.transform.forward * (0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f);
                                VRRig.LocalRig.transform.rotation = lockTarget.transform.rotation;
                                VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * -0.2f + lockTarget.transform.up * -0.4f;
                                VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * 0.2f + lockTarget.transform.up * -0.4f;
                                VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                                VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                                VRRig.LocalRig.head.rigTarget.transform.rotation = lockTarget.transform.rotation;
                            }

                            FixRigHandRotation();
                            IntercourseNoises();

                            VRRig.LocalRig.leftIndex.calcT = 0f;
                            VRRig.LocalRig.leftMiddle.calcT = 0f;
                            VRRig.LocalRig.leftThumb.calcT = 0f;
                            VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                            VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                            VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
                            VRRig.LocalRig.rightIndex.calcT = 0f;
                            VRRig.LocalRig.rightMiddle.calcT = 0f;
                            VRRig.LocalRig.rightThumb.calcT = 0f;
                            VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                            VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                            VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
                            VRRig.LocalRig.head.rigTarget.transform.rotation = lockTarget.transform.rotation;
                        }

                        if (GetGunInput(true) && ray.collider != null)
                        {
                            VRRig gunTarget = GetRigFromHit(ray);
                            if (gunTarget != null && !gunTarget.IsLocal())
                            {
                                gunLocked = true;
                                lockTarget = gunTarget;
                            }
                        }
                    }
                    else if (gunLocked)
                    {
                        gunLocked = false;
                        lockTarget = null;
                        VRRig.LocalRig.enabled = true;
                    }
                }
                catch (Exception exception)
                {
                    DisableBrokenTargetedGun("Intercourse Gun", ref intercourseGunFailureLogged, exception);
                }
            }

            public static void IntercourseNoises()
            {
                if (Time.frameCount % 45 == 0)
                {
                    if (PhotonNetwork.InRoom)
                    {
                        GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 64, true, 999999f);

                        if (Buttons.GetIndex("Splash Intercourse").enabled)
                            Fun.BetaWaterSplash(VRRig.LocalRig.transform.position, VRRig.LocalRig.transform.rotation, 4f, 100f, true, false);

                        RPCProtection();
                    }
                    else
                        VRRig.LocalRig.PlayHandTapLocal(64, true, 999999f);
                }
            }

            public static void IntercourseAll()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        if (!Buttons.GetIndex("Reverse Intercourse").enabled)
                        {
                            VRRig.LocalRig.transform.position = targetRig.transform.position + targetRig.transform.forward * -(0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f);
                            VRRig.LocalRig.transform.rotation = targetRig.transform.rotation;

                            VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * -0.2f + targetRig.transform.up * -0.4f;
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * 0.2f + targetRig.transform.up * -0.4f;

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = targetRig.transform.rotation;
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = targetRig.transform.rotation;
                        }
                        else
                        {
                            VRRig.LocalRig.transform.position = targetRig.transform.position + targetRig.transform.forward * (0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f);
                            VRRig.LocalRig.transform.rotation = targetRig.transform.rotation;

                            VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * -0.2f + targetRig.transform.up * -0.4f;
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * 0.2f + targetRig.transform.up * -0.4f;

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.head.rigTarget.transform.rotation = targetRig.transform.rotation;
                        }

                        FixRigHandRotation();

                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            public static void HeadGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        VRRig.LocalRig.enabled = false;

                        if (!Buttons.GetIndex("Reverse Intercourse").enabled)
                        {
                            VRRig.LocalRig.transform.position = lockTarget.transform.position + lockTarget.transform.forward * (0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f) + lockTarget.transform.up * -0.4f;
                            VRRig.LocalRig.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * 0.2f + lockTarget.transform.up * -0.4f;
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * -0.2f + lockTarget.transform.up * -0.4f;

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                        }
                        else
                        {
                            VRRig.LocalRig.transform.position = lockTarget.transform.position + lockTarget.transform.forward * (0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f) + lockTarget.transform.up * 0.4f;
                            VRRig.LocalRig.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.leftHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * 0.2f + lockTarget.transform.up * 0.4f;
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = lockTarget.transform.position + lockTarget.transform.right * -0.2f + lockTarget.transform.up * 0.4f;

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                        }

                        VRRig.LocalRig.leftIndex.calcT = 0f;
                        VRRig.LocalRig.leftMiddle.calcT = 0f;
                        VRRig.LocalRig.leftThumb.calcT = 0f;

                        VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.leftThumb.LerpFinger(1f, false);

                        VRRig.LocalRig.rightIndex.calcT = 0f;
                        VRRig.LocalRig.rightMiddle.calcT = 0f;
                        VRRig.LocalRig.rightThumb.calcT = 0f;

                        VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
                        VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
                        VRRig.LocalRig.rightThumb.LerpFinger(1f, false);

                        FixRigHandRotation();
                        IntercourseNoises();
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void HeadAll()
            {
                SerializePatch.OverrideSerialization = () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;
                    Quaternion archiveRot = VRRig.LocalRig.transform.rotation;

                    Vector3 archivePosLeft = VRRig.LocalRig.leftHand.rigTarget.position;
                    Quaternion archiveRotLeft = VRRig.LocalRig.leftHand.rigTarget.rotation;

                    Vector3 archivePosRight = VRRig.LocalRig.rightHand.rigTarget.position;
                    Quaternion archiveRotRight = VRRig.LocalRig.rightHand.rigTarget.rotation;

                    Quaternion archiveHeadRot = VRRig.LocalRig.head.rigTarget.transform.rotation;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        if (!Buttons.GetIndex("Reverse Intercourse").enabled)
                        {
                            VRRig.LocalRig.transform.position = targetRig.transform.position + targetRig.transform.forward * (0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f) + targetRig.transform.up * -0.4f;
                            VRRig.LocalRig.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * 0.2f + targetRig.transform.up * -0.4f;
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * -0.2f + targetRig.transform.up * -0.4f;

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                        }
                        else
                        {
                            VRRig.LocalRig.transform.position = targetRig.transform.position + targetRig.transform.forward * (0.2f + Mathf.Sin(Time.frameCount / 8f) * 0.1f) + targetRig.transform.up * 0.4f;
                            VRRig.LocalRig.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.leftHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * 0.2f + targetRig.transform.up * 0.4f;
                            VRRig.LocalRig.rightHand.rigTarget.transform.position = targetRig.transform.position + targetRig.transform.right * -0.2f + targetRig.transform.up * 0.4f;

                            VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                            VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));

                            VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(targetRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
                        }

                        FixRigHandRotation();

                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;
                    VRRig.LocalRig.transform.rotation = archiveRot;

                    VRRig.LocalRig.leftHand.rigTarget.position = archivePosLeft;
                    VRRig.LocalRig.leftHand.rigTarget.rotation = archiveRotLeft;

                    VRRig.LocalRig.rightHand.rigTarget.position = archivePosRight;
                    VRRig.LocalRig.rightHand.rigTarget.rotation = archiveRotRight;

                    VRRig.LocalRig.head.rigTarget.transform.rotation = archiveHeadRot;

                    return false;
                };
            }

            public static void RemoveCopy()
            {
                gunLocked = false;
                lockTarget = null;
                VRRig.LocalRig.enabled = true;
            }

            public static void SpazHead()
            {
                if (VRRig.LocalRig.enabled)
                {
                    VRRig.LocalRig.head.trackingRotationOffset.x = Random.Range(0f, 360f);
                    VRRig.LocalRig.head.trackingRotationOffset.y = Random.Range(0f, 360f);
                    VRRig.LocalRig.head.trackingRotationOffset.z = Random.Range(0f, 360f);
                }
                else
                    VRRig.LocalRig.head.rigTarget.transform.rotation = RandomQuaternion();
            }

            public static float headspazDelay;
            public static bool headspazType;

            public static void RandomSpazHead()
            {
                if (headspazType)
                {
                    SpazHead();
                    if (Time.time > headspazDelay)
                    {
                        headspazType = false;
                        headspazDelay = Time.time + Random.Range(1000f, 4000f) / 1000f;
                    }
                }
                else
                {
                    Fun.FixHead();
                    if (Time.time > headspazDelay)
                    {
                        headspazType = true;
                        headspazDelay = Time.time + Random.Range(200f, 1000f) / 1000f;
                    }
                }
            }

            private static Vector3 headoffs = Vector3.zero;
            public static void EnableSpazHead() =>
                headoffs = VRRig.LocalRig.head.trackingPositionOffset;

            public static void SpazHeadPosition() =>
                VRRig.LocalRig.head.trackingPositionOffset = headoffs + new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));

            public static void FixHeadPosition() =>
                VRRig.LocalRig.head.trackingPositionOffset = headoffs;

            public static void RandomSpazHeadPosition()
            {
                if (headspazType)
                {
                    SpazHeadPosition();
                    if (Time.time > headspazDelay)
                    {
                        headspazType = false;
                        headspazDelay = Time.time + Random.Range(1000f, 4000f) / 1000f;
                    }
                }
                else
                {
                    FixHeadPosition();
                    if (Time.time > headspazDelay)
                    {
                        headspazType = true;
                        headspazDelay = Time.time + Random.Range(200f, 1000f) / 1000f;
                    }
                }
            }

            public static float laggyRigDelay;
            public static void LaggyRig()
            {
                VRRig.LocalRig.enabled = false;
                ghostException = true;
                if (Time.time > laggyRigDelay)
                {
                    VRRig.LocalRig.enabled = true;
                    VRRig.LocalRig.PostTick();
                    VRRig.LocalRig.enabled = false;

                    laggyRigDelay = Time.time + 0.5f;
                }
            }

            public static bool wasRightPrimaryPressed;
            public static void UpdateRig()
            {
                VRRig.LocalRig.enabled = false;
                ghostException = true;
                if (rightPrimary && !wasRightPrimaryPressed)
                {
                    VRRig.LocalRig.enabled = true;
                    VRRig.LocalRig.PostTick();
                    VRRig.LocalRig.enabled = false;
                }

                wasRightPrimaryPressed = rightPrimary;
            }

            public static int multiplicationAmount = 15;
            public static void MultiplicationAmount(bool positive = true)
            {
                if (positive)
                    multiplicationAmount++;
                else
                    multiplicationAmount--;

                multiplicationAmount %= 1281;
                if (multiplicationAmount < 0)
                    multiplicationAmount = 1280;

                Buttons.GetIndex("Knockback Multiplication Amount").overlapText = "Knockback Multiplication Amount <color=grey>[</color><color=green>" + (multiplicationAmount / 10f) + "</color><color=grey>]</color>";
            }

            private static float cannonballForce;
            private static float cannonballNextLaunch;
            private static float cannonballNextIncrease;

            public static void Enable_Cannonball()
            {
                cannonballForce = 10f;
                cannonballNextLaunch = 0f;
                cannonballNextIncrease = Time.time + 0.5f;
            }

            public static void CannonballUpdate()
            {
                if (Time.time >= cannonballNextIncrease)
                {
                    cannonballForce = Mathf.Min(cannonballForce + 2f, 80f);
                    cannonballNextIncrease = Time.time + 0.5f;
                }

                if (Time.time >= cannonballNextLaunch)
                {
                    cannonballNextLaunch = Time.time + 0.1f;

                    Vector3 direction = GorillaTagger.Instance.headCollider.transform.forward;
                    GorillaTagger.Instance.rigidbody.linearVelocity = direction * cannonballForce;
                }
            }

            public static void Disable_Cannonball() =>
                cannonballForce = 0f;

            private static float ladderJumpSpeed;
            private static bool ladderJumpSpeedSaved;

            public static void Enable_LadderAnywhere()
            {
                if (GTPlayer.Instance == null)
                    return;

                ladderJumpSpeed = GTPlayer.Instance.maxJumpSpeed;
                ladderJumpSpeedSaved = true;
                GTPlayer.Instance.maxJumpSpeed = 0f;
            }

            public static void LadderAnywhereUpdate()
            {
                if (GTPlayer.Instance == null || !(leftGrab || rightGrab))
                    return;

                Vector3 leftVelocity = GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0);
                Vector3 rightVelocity = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0);

                ZeroGravity();
                GorillaTagger.Instance.rigidbody.linearVelocity = (leftVelocity + rightVelocity) / 2f;
            }

            public static void Disable_LadderAnywhere()
            {
                if (GTPlayer.Instance != null && ladderJumpSpeedSaved)
                {
                    ladderJumpSpeedSaved = false;
                    GTPlayer.Instance.maxJumpSpeed = ladderJumpSpeed;
                }
            }

            public static bool handcuffActive;
            public static VRRig handcuffTarget;

            public static void Enable_Handcuff()
            {
                handcuffActive = true;
                NotificationManager.SendNotification("<color=grey>[</color><color=green>HANDCUFF</color><color=grey>]</color> Handcuff armed - shoot a player to cuff them to you");
            }

            public static void HandcuffUpdate()
            {
                if (!handcuffActive)
                    return;

                if (handcuffTarget == null)
                {
                    if (GetGunInput(false))
                    {
                        var GunData = RenderGun();
                        RaycastHit Ray = GunData.Ray;

                        if (GetGunInput(true))
                        {
                            VRRig gunTarget = GetRigFromHit(Ray);
                            if (gunTarget && !gunTarget.IsLocal())
                            {
                                gunLocked = true;
                                lockTarget = gunTarget;
                                handcuffTarget = gunTarget;
                            }
                        }
                    }
                }
                else
                {
                    Vector3 myPos = GorillaTagger.Instance.bodyCollider.transform.position;
                    Vector3 targetPos = handcuffTarget.transform.position;
                    float distance = Vector3.Distance(myPos, targetPos);

                    if (distance > 3f)
                    {
                        GorillaTagger.Instance.rigidbody.linearVelocity = (targetPos - myPos).normalized * (distance * 2f);
                        handcuffTarget.transform.position = myPos + (targetPos - myPos).normalized * 3f;
                    }
                }
            }

            public static void Disable_Handcuff()
            {
                handcuffActive = false;
                handcuffTarget = null;
                gunLocked = false;
                lockTarget = null;
                NotificationManager.SendNotification("<color=grey>[</color><color=red>HANDCUFF</color><color=grey>]</color> Handcuff removed");
            }

            public static readonly Queue<(Vector3 pos, Quaternion rot, Vector3 vel)> timeRewindBuffer = new Queue<(Vector3 pos, Quaternion rot, Vector3 vel)>();
            public static bool timeRewindReplaying;
            public static float timeRewindDelay;
            private static bool timeRewindWasGrabbing;
            private static List<(Vector3 pos, Quaternion rot, Vector3 vel)> timeRewindReplayList;
            private static int timeRewindReplayIndex;

            public static void Enable_TimeRewind()
            {
                timeRewindBuffer.Clear();
                timeRewindReplaying = false;
                timeRewindWasGrabbing = false;
                timeRewindReplayList = null;
                timeRewindReplayIndex = -1;
            }

            public static void TimeRewindUpdate()
            {
                if (GorillaTagger.Instance == null || GorillaTagger.Instance.rigidbody == null)
                    return;

                Rigidbody rigidbody = GorillaTagger.Instance.rigidbody;

                if (timeRewindReplaying)
                {
                    for (int i = 0; i < 10 && timeRewindReplayIndex >= 0; i++)
                    {
                        var (pos, rot, _) = timeRewindReplayList[timeRewindReplayIndex];
                        timeRewindReplayIndex--;

                        rigidbody.position = pos;
                        rigidbody.rotation = rot;
                        rigidbody.linearVelocity = Vector3.zero;
                    }

                    if (timeRewindReplayIndex < 0)
                    {
                        timeRewindReplaying = false;
                        timeRewindDelay = Time.time + 0.3f;
                        timeRewindBuffer.Clear();
                        timeRewindReplayList = null;
                    }

                    return;
                }

                timeRewindBuffer.Enqueue((rigidbody.position, rigidbody.rotation, rigidbody.linearVelocity));
                while (timeRewindBuffer.Count > 90)
                    timeRewindBuffer.Dequeue();

                bool pressed = rightGrab && !timeRewindWasGrabbing;
                timeRewindWasGrabbing = rightGrab;

                if (pressed && timeRewindBuffer.Count >= 10 && Time.time > timeRewindDelay)
                {
                    timeRewindReplayList = timeRewindBuffer.ToList();
                    timeRewindReplayIndex = timeRewindReplayList.Count - 1;
                    timeRewindBuffer.Clear();
                    timeRewindReplaying = true;
                }
            }

            public static void Disable_TimeRewind()
            {
                timeRewindBuffer.Clear();
                timeRewindReplaying = false;
                timeRewindReplayList = null;
                timeRewindReplayIndex = -1;
            }
        }
    }/*
 * ii Reborn
 * Portions Copyright (C) 2025–2026 Goldentrophy Software
 * Licensed under GNU GPL v3.0-or-later — see LICENSE and NOTICE.
 * This file is part of a derivative work; see NOTICE for attribution
 * and modification history. Do not remove this notice.
 */

using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaGameModes;
using GorillaLocomotion;
using GorillaLocomotion.Gameplay;
using GorillaNetworking;
using GorillaTagScripts;
using GorillaTagScripts.VirtualStumpCustomMaps;
using iiMenu.Classes.Menu;
using iiMenu.Extensions;
using iiMenu.Managers;
using iiMenu.Menu;
using iiMenu.Patches.Menu;
using iiMenu.Patches.Safety;
using iiMenu.Utilities;
using Ionic.Zlib;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice;
using Photon.Voice.PUN;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static iiMenu.Menu.Main;
using static iiMenu.Utilities.AssetUtilities;
using static iiMenu.Utilities.GameModeUtilities;
using static iiMenu.Utilities.RandomUtilities;
using static iiMenu.Utilities.RigUtilities;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using JoinType = GorillaNetworking.JoinType;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace iiMenu.Mods
    {
        public static class Overpowered
        {
            public static void SetGuardianTarget(NetPlayer target)
            {
                if (!NetworkSystem.Instance.IsMasterClient) { NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client."); return; }
                GorillaGuardianManager guardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
                if (guardianManager.IsPlayerGuardian(target))
                    return;

                foreach (TappableGuardianIdol tgi in GetAllType<TappableGuardianIdol>())
                {
                    if (tgi.manager && tgi.manager.photonView && !tgi.isChangingPositions)
                    {
                        GorillaGuardianZoneManager zoneManager = tgi.zoneManager;
                        if (zoneManager.IsZoneValid() && tgi.manager && zoneManager.CurrentGuardian == null)
                        {
                            zoneManager.SetGuardian(target);
                            return;
                        }
                    }
                }
            }

            public static void GuardianSelf() =>
                SetGuardianTarget(PhotonNetwork.LocalPlayer);

            private static float guardianDelay;
            public static void GuardianGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > guardianDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            SetGuardianTarget(GetPlayerFromVRRig(gunTarget));
                            guardianDelay = Time.time + 0.1f;
                        }
                    }
                }
            }

            public static void GuardianAll()
            {
                if (NetworkSystem.Instance.IsMasterClient)
                {
                    int i = 0;
                    foreach (var gorillaGuardianZoneManager in GorillaGuardianZoneManager.zoneManagers.Where(gorillaGuardianZoneManager => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()))
                    {
                        gorillaGuardianZoneManager.SetGuardian(PhotonNetwork.PlayerList[i]);
                        i++;
                    }
                }

            }

            public static void UnguardianSelf()
            {
                if (NetworkSystem.Instance.IsMasterClient)
                {
                    foreach (var gorillaGuardianZoneManager in GorillaGuardianZoneManager.zoneManagers.Where(gorillaGuardianZoneManager => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()).Where(gorillaGuardianZoneManager => gorillaGuardianZoneManager.CurrentGuardian == NetworkSystem.Instance.LocalPlayer))
                        gorillaGuardianZoneManager.SetGuardian(null);
                }

            }

            public static void UnguardianGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > guardianDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            if (NetworkSystem.Instance.IsMasterClient)
                            {
                                foreach (var gorillaGuardianZoneManager in GorillaGuardianZoneManager.zoneManagers.Where(gorillaGuardianZoneManager => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()).Where(gorillaGuardianZoneManager => gorillaGuardianZoneManager.CurrentGuardian == GetPlayerFromVRRig(gunTarget)))
                                    gorillaGuardianZoneManager.SetGuardian(null);
                            }

                            guardianDelay = Time.time + 0.1f;
                        }
                    }
                }
            }

            public static void UnguardianAll()
            {
                if (NetworkSystem.Instance.IsMasterClient)
                {
                    foreach (var gorillaGuardianZoneManager in GorillaGuardianZoneManager.zoneManagers.Where(gorillaGuardianZoneManager => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()))
                        gorillaGuardianZoneManager.SetGuardian(null);
                }

            }

            public static void SetPlayerColors(Dictionary<int, int> colors) // ActorNumber : Team // 0 = Blue, 1 = Red, -1 = None
            {
                var filteredPlayers = NetworkSystem.Instance.AllNetPlayers
                    .Where(p => colors.ContainsKey(p.ActorNumber));
                MonkeBallGame.Instance.photonView.RPC(
                    "RequestSetGameStateRPC",
                    RpcTarget.All,
                    (int)MonkeBallGame.GameState.Playing,
                    PhotonNetwork.Time + (MonkeBallGame.Instance.gameDuration - 1f),
                    filteredPlayers.Select(p => p.ActorNumber).ToArray(),
                    filteredPlayers.Select(p => colors[p.ActorNumber]).ToArray(),
                    new int[MonkeBallGame.Instance.team.Count],
                    MonkeBallGame.Instance.startingBalls
                        .Select(ball => BitPackUtils.PackHandPosRotForNetwork(ball.transform.position, ball.transform.rotation))
                        .ToArray(),
                    MonkeBallGame.Instance.startingBalls
                        .Select(ball => BitPackUtils.PackWorldPosForNetwork(ball.gameBall.GetVelocity()))
                        .ToArray()
                );
            }

            private static float playerColorDelay;
            public static void SetColorSelf(int color) =>
                SetPlayerColors(new Dictionary<int, int> { { NetworkSystem.Instance.LocalPlayer.ActorNumber, color } });

            public static void SetColorGun(int color)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > playerColorDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            playerColorDelay = Time.time + 0.1f;
                            if (PhotonNetwork.IsMasterClient)
                                SetPlayerColors(new Dictionary<int, int> { { GetPlayerFromVRRig(gunTarget).ActorNumber, color } });
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        }
                    }
                }
            }

            public static void SetColorAll(int color)
            {
                if (PhotonNetwork.IsMasterClient)
                    SetPlayerColors(NetworkSystem.Instance.AllNetPlayers.ToDictionary(p => p.ActorNumber, p => color));
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            public static void StrobeColorSelf()
            {
                if (Time.time > playerColorDelay)
                {
                    playerColorDelay = Time.time + 0.1f;
                    if (NetworkSystem.Instance.IsMasterClient)
                        SetColorSelf(Time.time % 0.2f > 0.1f ? 1 : 0);
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                }
            }

            public static void StrobeColorGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > playerColorDelay)
                        {
                            playerColorDelay = Time.time + 0.1f;
                            if (NetworkSystem.Instance.IsMasterClient)
                                SetPlayerColors(new Dictionary<int, int> { { GetPlayerFromVRRig(lockTarget).ActorNumber, Time.time % 0.2f > 0.1f ? 1 : 0 } });
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && !gunTarget.IsTagged())
                        {
                            if (PhotonNetwork.IsMasterClient)
                            {
                                gunLocked = true;
                                lockTarget = gunTarget;
                            }
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void StrobeColorAll()
            {
                if (Time.time > playerColorDelay)
                {
                    playerColorDelay = Time.time + 0.1f;
                    if (NetworkSystem.Instance.IsMasterClient)
                        SetColorAll(Time.time % 0.2f > 0.1f ? 1 : 0);
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                }
            }

            private static readonly Dictionary<VRRig, int> materialState = new Dictionary<VRRig, int>();
            public static float materialDelay;
            public static void MaterialTarget(VRRig rig)
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                    return;
                }

                NetPlayer player = GetPlayerFromVRRig(rig);
                materialState.TryGetValue(rig, out var state);

                state++;
                state %= 6;

                if (GorillaGameManager.instance.GameType() == GameModeType.Casual)
                {
                    if (state < 4)
                        state = 4;
                }

                materialState[rig] = state;

                switch (state)
                {
                    case 0:
                        AddInfected(player);
                        break;
                    case 1:
                        RemoveInfected(player);
                        break;
                    case 2:
                        AddRock(player);
                        break;
                    case 3:
                        RemoveRock(player);
                        break;
                    case 4:
                        SetPlayerColors(new Dictionary<int, int> { { player.ActorNumber, 0 } });
                        break;
                    case 5:
                        SetPlayerColors(new Dictionary<int, int> { { player.ActorNumber, 1 } });
                        break;
                }
            }

            public static void MaterialGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (!NetworkSystem.Instance.IsMasterClient)
                            NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        else
                        {
                            if (Time.time > materialDelay)
                            {
                                materialDelay = Time.time + 0.1f;
                                MaterialTarget(lockTarget);
                            }
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && !gunTarget.IsTagged())
                        {
                            if (PhotonNetwork.IsMasterClient)
                            {
                                gunLocked = true;
                                lockTarget = gunTarget;
                            }
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void MaterialAll()
            {
                if (Time.time > materialDelay)
                {
                    materialDelay = Time.time + 0.1f;
                    foreach (VRRig rig in VRRigCache.ActiveRigs)
                        MaterialTarget(rig);
                }
            }

            private static float guardianSpazDelay;
            private static bool guardianSpazToggle;
            public static void GuardianSpaz()
            {
                if (Time.time > guardianSpazDelay)
                {
                    guardianSpazDelay = Time.time + 0.1f;
                    guardianSpazToggle = !guardianSpazToggle;
                    if (guardianSpazToggle)
                        GuardianAll();
                    else
                        UnguardianAll();
                }
            }

            public static float alwaysGuardianDelay;
            public static void AlwaysGuardian()
            {
                if (PhotonNetwork.InRoom)
                {
                    if (GorillaGameManager.instance.GameType() != GameModeType.Guardian)
                        return;

                    if (NetworkSystem.Instance.IsMasterClient)
                    {
                        if (!VRRig.LocalRig.enabled)
                            VRRig.LocalRig.enabled = true;
                        GorillaGuardianManager guardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
                        if (!guardianManager.IsPlayerGuardian(PhotonNetwork.LocalPlayer))
                            SetGuardianTarget(PhotonNetwork.LocalPlayer);
                    }
                    else
                    {
                        GorillaGuardianManager guardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
                        foreach (TappableGuardianIdol tgi in GetAllType<TappableGuardianIdol>())
                        {
                            if (tgi.manager && tgi.manager.photonView && !tgi.isChangingPositions)
                            {
                                GorillaGuardianZoneManager zoneManager = tgi.zoneManager;
                                if (!guardianManager.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer) && zoneManager.IsZoneValid() && tgi.manager)
                                {
                                    VRRig.LocalRig.enabled = false;
                                    VRRig.LocalRig.transform.position = tgi.transform.position + RandomVector3(0.1f);
                                    VRRig.LocalRig.leftHand.rigTarget.transform.position = tgi.transform.position;
                                    VRRig.LocalRig.rightHand.rigTarget.transform.position = tgi.transform.position;

                                    if (Time.time > alwaysGuardianDelay)
                                    {
                                        alwaysGuardianDelay = Time.time + (zoneManager._currentActivationTime >= zoneManager.requiredActivationTime - 1f ? 0f : 0.2f);
                                        tgi.OnTap(Random.Range(0f, 1f));
                                        RPCProtection();
                                    }
                                }
                            }
                            else
                                VRRig.LocalRig.enabled = true;
                        }
                    }
                }
            }

            public static float guardianProtectorDelay;
            public static void GuardianProtector()
            {
                if (PhotonNetwork.InRoom)
                {
                    GorillaGuardianManager manager = (GorillaGuardianManager)GorillaGameManager.instance;

                    if (!manager.IsPlayerGuardian(PhotonNetwork.LocalPlayer)) return;
                    foreach (TappableGuardianIdol tgi in GetAllType<TappableGuardianIdol>())
                    {
                        if (!tgi.manager || !tgi.manager.photonView) continue;
                        foreach (var rig in VRRigCache.ActiveRigs.Where(rig => !rig.isLocal && Vector3.Distance(rig.transform.position, tgi.transform.position) < 2f && Time.time > guardianProtectorDelay))
                        {
                            BetaSetVelocityPlayer(GetPlayerFromVRRig(rig), (rig.transform.position - tgi.transform.position).normalized * 50f);
                            guardianProtectorDelay = Time.time + 0.1f;
                        }
                    }
                }
            }

            public static void GuardianKickTarget(NetPlayer target)
            {
                if (Time.time > crashAllDelay)
                {
                    crashAllDelay = Time.time + 0.1f;
                    VRRig rig = GetVRRigFromPlayer(target);
                    BetaSetVelocityPlayer(target, rig.transform.position.z < -28.5f ? (new Vector3(-47.82025f, 6.460508f, -29.04836f) - rig.transform.position).normalized * 50f : rig.transform.position.z < -23f ? new Vector3(-50f, 0f, 50f) : Vector3.left * 50f);
                    RPCProtection();
                }
            }

            private static float crashAllDelay;
            public static void GuardianKickGun() { }

            public static void GuardianKickAll() { }

            public static void CrashPlayer(NetPlayer target) { }

            public static void GuardianCrashGun() { }

            public static void GuardianCrashAll() { }

            public static void DriverStatus(bool locked)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, locked, PhotonNetwork.LocalPlayer.ActorNumber);
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            private static float spazDriverDelay;
            public static void SpazDriver()
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    if (Time.time > spazDriverDelay)
                    {
                        spazDriverDelay = Time.time + 0.1f;
                        // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, true, PhotonNetwork.LocalPlayer.ActorNumber);
                        // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, false, PhotonNetwork.LocalPlayer.ActorNumber);
                    }
                }
            }

            public static void DriverStatusGun(bool locked)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (PhotonNetwork.IsMasterClient)
                        {
                            // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, locked, lockTarget.GetPlayer().ActorNumber);
                        }
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SpazDriverStatusGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (PhotonNetwork.IsMasterClient)
                        {
                            if (Time.time > spazDriverDelay)
                            {
                                spazDriverDelay = Time.time + 0.1f;
                                // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, true, lockTarget.GetPlayer().ActorNumber);
                                // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, false, lockTarget.GetPlayer().ActorNumber);
                            }
                        }
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BecomeDriver()
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    // CustomMapsTerminal.instance.mapTerminalNetworkObject.SendRPC("SetTerminalControlStatus_RPC", true, true, PhotonNetwork.LocalPlayer.ActorNumber);
                }
                else
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                    return;
                }

                // CustomMapsTerminal.instance.mapTerminalNetworkObject.photonView.OwnerActorNr = PhotonNetwork.LocalPlayer.ActorNumber;
            }

            private static long? id;
            private static float setMapDelay;
            public static void VirtualStumpKickGun() { }

            public static void VirtualStumpKickAll() { }

            public const int ItemCrashCount = 500;
            public static void GameEntityCrash(GameEntityManager manager, object target, Vector3? targetPosition = null) { }

            public static int masterVisualizationType;
            public static void MasterVisualizationType(bool positive = true)
            {
                string[] visualizationTypes = {
                "Sphere",
                "Cube",
                "Tracer"
            };

                if (positive)
                    masterVisualizationType++;
                else
                    masterVisualizationType--;

                masterVisualizationType %= visualizationTypes.Length;
                if (masterVisualizationType < 0)
                    masterVisualizationType = visualizationTypes.Length - 1;

                Buttons.GetIndex("Master Visualization Type").overlapText = "Master Visualization Type <color=grey>[</color><color=green>" + visualizationTypes[masterVisualizationType] + "</color><color=grey>]</color>";
            }

            public static void VisualizeMasterClient()
            {
                if (Visuals.DoPerformanceCheck())
                    return;

                if (NetworkSystem.Instance.IsMasterClient)
                    return;

                VRRig rig = NetworkSystem.Instance.MasterClient.VRRig();
                if (rig == null)
                    return;

                long visualizeId = 2017928;
                switch (masterVisualizationType)
                {
                    case 0:
                        Visuals.VisualizeAura(rig.transform.position, 0.15f, Color.blue, visualizeId);
                        break;
                    case 1:
                        Visuals.VisualizeCube(rig.transform.position, Quaternion.Euler(Time.time * 90, Time.time * 60, Time.time * 30), new Vector3(0.3f, 0.3f, 0.3f), Color.blue);
                        break;
                    case 2:
                        LineRenderer line = Visuals.GetLineRender();

                        line.startColor = Color.blue;
                        line.endColor = Color.blue;
                        float width = 0.025f;
                        line.startWidth = width;
                        line.endWidth = width;
                        line.SetPosition(0, rig.transform.position);
                        line.SetPosition(1, GorillaTagger.Instance.rightHandTransform.position);
                        break;
                }
            }

            public static void VirtualStumpCrashGun() { }

            public static void VirtualStumpCrashAll() { }

            public static void GhostReactorCrashGun() { }

            public static void GhostReactorCrashAll() { }

            public static void SuperInfectionCrashGun() { }

            public static void SuperInfectionCrashAll() { }

            public static void SuperInfectionBreakAudioGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        CreateItem(lockTarget.GetPlayer(), GadgetByName["WristJetGadgetPropellor"], lockTarget.transform.position, RandomQuaternion(), Vector3.zero, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SuperInfectionBreakAudioAll() =>
                CreateItem(RpcTarget.Others, GadgetByName["WristJetGadgetPropellor"], GorillaTagger.Instance.bodyCollider.transform.position, RandomQuaternion(), Vector3.zero, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);

            private static float breakMovementDelay;
            public static void BreakMovement(NetPlayer target)
            {
                if (target == null || !PhotonNetwork.InRoom || Time.time < breakMovementDelay)
                    return;

                breakMovementDelay = Time.time + 0.15f;

                if (NetworkSystem.Instance.IsMasterClient)
                {
                    RoomSystem.SendStatusEffectToPlayer(RoomSystem.StatusEffects.TaggedTime, target);
                    RPCProtection();
                }
                else
                {
                    GameEntityManager gameEntityManager = GameEntityManager.activeManager ?? ManagerRegistry.GhostReactor.GameEntityManager ?? ManagerRegistry.SuperInfection.GameEntityManager;
                    if (gameEntityManager != null && gameEntityManager.IsAuthorityPlayer(PhotonNetwork.LocalPlayer))
                    {
                        GameEntity entity = gameEntityManager.entities.FirstOrDefault(e => e != null && e.isActiveAndEnabled);
                        int netId = entity != null ? entity.GetNetId() : gameEntityManager.CreateTypeNetId(ObjectByName.Values.FirstOrDefault());
                        if (entity == null)
                            CreateItem(RpcTarget.All, ObjectByName.Values.FirstOrDefault(), Vector3.zero, Quaternion.identity, Vector3.zero, Vector3.zero, 0L, gameEntityManager);

                        long packedPosRot = BitPackUtils.PackHandPosRotForNetwork(Vector3.zero, Quaternion.identity);
                        Player player = NetPlayerToPlayer(target);
                        gameEntityManager.photonView.RPC("GrabEntityRPC", RpcTarget.All, netId, true, packedPosRot, player);
                        gameEntityManager.photonView.RPC("GrabEntityRPC", RpcTarget.All, netId, false, packedPosRot, player);
                        RPCProtection();
                    }
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You need to be master client or have zone authority.");
                }
            }

            public static void BreakMovement(Player target) =>
                BreakMovement(NetworkSystem.Instance.GetPlayer(target.ActorNumber));

            public static void FixMovement(NetPlayer target)
            {
                if (target == null || !PhotonNetwork.InRoom || Time.time < breakMovementDelay)
                    return;

                breakMovementDelay = Time.time + 0.15f;

                if (NetworkSystem.Instance.IsMasterClient)
                {
                    RoomSystem.SendStatusEffectToPlayer(RoomSystem.StatusEffects.UnTagged, target);
                    RPCProtection();
                }
                else
                {
                    GameEntityManager gameEntityManager = GameEntityManager.activeManager ?? ManagerRegistry.GhostReactor.GameEntityManager ?? ManagerRegistry.SuperInfection.GameEntityManager;
                    if (gameEntityManager != null && gameEntityManager.IsAuthorityPlayer(PhotonNetwork.LocalPlayer))
                    {
                        Player player = NetPlayerToPlayer(target);
                        foreach (GameEntity entity in gameEntityManager.entities.Where(e => e != null && e.heldByActorNumber == player.ActorNumber))
                        {
                            int netId = entity.GetNetId();
                            gameEntityManager.photonView.RPC("ThrowEntityRPC", RpcTarget.All, netId, true, entity.transform.position, entity.transform.rotation, Vector3.zero, Vector3.zero, player, PhotonNetwork.Time);
                            gameEntityManager.photonView.RPC("ThrowEntityRPC", RpcTarget.All, netId, false, entity.transform.position, entity.transform.rotation, Vector3.zero, Vector3.zero, player, PhotonNetwork.Time);
                        }
                        RPCProtection();
                    }
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You need to be master client or have zone authority.");
                }
            }

            public static void FixMovement(Player target) =>
                FixMovement(NetworkSystem.Instance.GetPlayer(target.ActorNumber));

            public static void FixMovementSelf()
            {
                GTPlayer.Instance.disableMovement = false;
                if (GameBallPlayerLocal.instance != null)
                    GameBallPlayerLocal.instance.ClearAllGrabbed();
                if (GamePlayerLocal.instance != null)
                {
                    GamePlayerLocal.instance.ClearGrabbed(0);
                    GamePlayerLocal.instance.ClearGrabbed(1);
                }
            }

            public static void BreakMovementGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null && Time.time > breakMovementDelay)
                        BreakMovement(GetPlayerFromVRRig(lockTarget));

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BreakMovementAll()
            {
                if (Time.time < breakMovementDelay)
                    return;

                breakMovementDelay = Time.time + 0.15f;

                if (NetworkSystem.Instance.IsMasterClient)
                {
                    RoomSystem.SendStatusEffectAll(RoomSystem.StatusEffects.TaggedTime);
                    RPCProtection();
                }
                else
                {
                    foreach (Player player in PhotonNetwork.PlayerListOthers)
                        BreakMovement(player);
                }
            }

            public static void FixMovementGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null && Time.time > breakMovementDelay)
                        FixMovement(GetPlayerFromVRRig(lockTarget));

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void FixMovementAll()
            {
                if (Time.time < breakMovementDelay)
                    return;

                breakMovementDelay = Time.time + 0.15f;

                if (NetworkSystem.Instance.IsMasterClient)
                {
                    RoomSystem.SendStatusEffectAll(RoomSystem.StatusEffects.UnTagged);
                    RPCProtection();
                }
                else
                {
                    foreach (Player player in PhotonNetwork.PlayerListOthers)
                        FixMovement(player);
                }
            }

            private static float reportDelay;
            public static void DelayBanGun() { }

            public static void DelayBanAll() { }

            public static void ObliteratePlayer(NetPlayer target)
            {
                if (Time.time > crashAllDelay)
                {
                    crashAllDelay = Time.time + 0.1f;
                    VRRig rig = GetVRRigFromPlayer(target);
                    BetaSetVelocityPlayer(target, (rig.transform.position.y > 55f ? Vector3.right : Vector3.up) * 50f);
                    RPCProtection();
                }
            }

            public static void DirectionOnGrab(Vector3 direction)
            {
                VRRig.LocalRig.enabled = true;
                foreach (var rig in VRRigCache.ActiveRigs.Where(rig => !rig.isLocal).Where(rig => rig.leftHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer || rig.rightHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer))
                {
                    VRRig.LocalRig.enabled = false;
                    VRRig.LocalRig.transform.position += direction.normalized * 2000f;
                }
            }

            private static GameObject point;
            public static void TowardsPointOnGrab()
            {
                if (point == null)
                {
                    point = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    Object.Destroy(point.GetComponent<Collider>());
                    point.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                    point.transform.localScale = Vector3.one * 0.2f;
                }

                point.GetComponent<Renderer>().material.color = buttonColors[1].GetCurrentColor();

                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                        point.transform.position = NewPointer.transform.position + Vector3.up * 0.5f;
                }

                TowardsPositionOnGrab(point.transform.position);
            }

            public static void DisableTowardsPointOnGrab()
            {
                if (point != null)
                {
                    Object.Destroy(point);
                    point = null;
                }
            }

            public static void ForceGrab() { }

            public static void TowardsPositionOnGrab(Vector3 position)
            {
                VRRig.LocalRig.enabled = true;
                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.isLocal) /*&& rig.transform.position.x < 80)*/
                    {
                        if (rig.leftHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer || rig.rightHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer)
                        {
                            VRRig.LocalRig.enabled = false;
                            VRRig.LocalRig.transform.position = position;
                        }
                    }
                }
            }

            public static void FlingOnGrab()
            {
                VRRig.LocalRig.enabled = true;
                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.isLocal) /*&& rig.transform.position.x < 80)*/
                    {
                        if (rig.leftHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer || rig.rightHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer)
                        {
                            Vector3 velocity = (Vector3.up + GorillaTagger.Instance.bodyCollider.transform.forward * 1).normalized * 3f;
                            GetNetworkViewFromVRRig(VRRig.LocalRig).SendRPC("DroppedByPlayer", GetPlayerFromVRRig(rig), velocity);
                            rig.ApplyLocalTrajectoryOverride(velocity);
                            VRRig.LocalRig.leftHandLink.BreakLink();
                            VRRig.LocalRig.rightHandLink.BreakLink();
                        }
                    }
                }
            }

            private static float propHuntSpazDelay;
            private static bool propHuntSpazMode;
            public static void SpazPropHuntObjects() { }

            public static void SpazPropHunt() { }

            public static float ghostReactorDelay;
            public static float throwDelay;
            public static void CreateItem(object target, int hash, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angVelocity, long sendData = 0L, GameEntityManager manager = null)
            {
                GameEntityManager gameEntityManager = manager ?? ManagerRegistry.GhostReactor.GameEntityManager;
                if (gameEntityManager != null && gameEntityManager.IsAuthorityPlayer(PhotonNetwork.LocalPlayer))
                {
                    if (Time.time < ghostReactorDelay)
                        return;

                    ghostReactorDelay = Time.time + gameEntityManager.m_RpcSpamChecks.m_callLimiters[(int)GameEntityManager.RPC.CreateItem].GetDelay();

                    int netId = gameEntityManager.CreateTypeNetId(hash);

                    if (target is NetPlayer netPlayer)
                        target = NetPlayerToPlayer(netPlayer);

                    object[] createData = {
                    new[] { netId },
                    new[] { hash },
                    new[] { BitPackUtils.PackWorldPosForNetwork(position) },
                    new[] { BitPackUtils.PackQuaternionForNetwork(rotation) },
                    new[] { sendData },
                    new[] { gameEntityManager.GetInvalidNetId() }
                };

                    switch (target)
                    {
                        case RpcTarget rpcTarget:
                            gameEntityManager.photonView.RPC("CreateItemRPC", rpcTarget, createData);
                            break;
                        case Player player:
                            gameEntityManager.photonView.RPC("CreateItemRPC", player, createData);
                            break;
                    }

                    if ((velocity != Vector3.zero || angVelocity != Vector3.zero || Buttons.GetIndex("Entity Gravity").enabled) && Time.time > throwDelay)
                    {
                        throwDelay = Time.time + gameEntityManager.m_RpcSpamChecks.m_callLimiters[(int)GameEntityManager.RPC.ThrowEntity].GetDelay();

                        velocity = velocity.ClampSqrMagnitude(1600f);

                        object[] dropData = {
                        netId,
                        true,
                        position,
                        rotation,
                        velocity,
                        angVelocity,
                        PhotonNetwork.LocalPlayer,
                        PhotonNetwork.Time
                    };

                        switch (target)
                        {
                            case RpcTarget rpcTarget:
                                gameEntityManager.photonView.RPC("ThrowEntityRPC", rpcTarget, dropData);
                                break;
                            case Player player:
                                gameEntityManager.photonView.RPC("ThrowEntityRPC", player, dropData);
                                break;
                        }
                    }

                    RPCProtection();
                }
                else
                {
                    float maxDistance = 12f;
                    if (Vector3.Distance(ServerLeftHandPos, position) > maxDistance)
                        position = ServerLeftHandPos + (position - ServerLeftHandPos).normalized * maxDistance;

                    if (!GamePlayer.TryGetGamePlayer(PhotonNetwork.LocalPlayer, out GamePlayer gamePlayer))
                        gamePlayer = null;
                    if (gamePlayer != null && gamePlayer.IsHoldingEntity(gameEntityManager, true) && Time.time > ghostReactorDelay)
                    {
                        VRRig.LocalRig.enabled = true;
                        if (ServerLeftHandPos.Distance(position) < maxDistance)
                            gameEntityManager.GetGameEntity(gamePlayer.GetGrabbedGameEntityId(GamePlayer.GetHandIndex(true))).RequestThrow(true, position, rotation, velocity, angVelocity, gameEntityManager);
                        else
                            return;
                    }

                    List<GameEntity> entities = gameEntityManager.entities.Where(e =>
                        e != null &&
                        e.typeId == hash &&
                        Vector3.Distance(ServerLeftHandPos, e.transform.position) < maxDistance &&
                        Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, e.transform.position) > 3f &&
                        gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)).ToList();

                    if (entities.Count <= 0)
                        entities = gameEntityManager.entities.Where(e =>
                        e != null &&
                        e.typeId == hash &&
                        Vector3.Distance(ServerLeftHandPos, e.transform.position) < maxDistance &&
                        gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)).ToList();

                    if (entities.Count <= 0)
                        entities = gameEntityManager.entities.Where(e =>
                        e != null &&
                        e.typeId == hash &&
                        gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)).ToList();

                    if (entities.Count <= 0) // Desperate measures
                        entities = gameEntityManager.entities.Where(e =>
                        e != null &&
                        e.typeId == hash).ToList();

                    if (entities.Count <= 0)
                        return;

                    GameEntity entity = entities.OrderByDescending(entity => entity.transform.position.Distance(GorillaTagger.Instance.bodyCollider.transform.position)).FirstOrDefault();

                    if (Vector3.Distance(entity.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > maxDistance)
                    {
                        VRRig.LocalRig.enabled = false;
                        VRRig.LocalRig.transform.position = entity.transform.position - Vector3.one * 5f;

                        if (CritterCoroutine != null)
                            CoroutineManager.instance.StopCoroutine(CritterCoroutine);

                        CritterCoroutine = CoroutineManager.instance.StartCoroutine(RopeEnableRig());
                    }

                    if (Vector3.Distance(entity.transform.position, ServerPos) < maxDistance && Time.time > ghostReactorDelay)
                    {
                        ghostReactorDelay = Time.time + 0.1f;

                        entity.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        entity.transform.rotation = RandomQuaternion();

                        entity.RequestGrab(true, Vector3.zero, Quaternion.identity, gameEntityManager);
                        RPCProtection();
                    }
                }
            }

            public static void CreateItems(object target, int[] hashes, Vector3[] positions, Quaternion[] rotations, long[] sendData = null, GameEntityManager manager = null)
            {
                GameEntityManager gameEntityManager = manager ?? ManagerRegistry.GhostReactor.GameEntityManager;
                if (gameEntityManager.IsAuthorityPlayer(PhotonNetwork.LocalPlayer))
                {
                    if (Time.time < ghostReactorDelay)
                        return;

                    ghostReactorDelay = Time.time + gameEntityManager.m_RpcSpamChecks.m_callLimiters[(int)GameEntityManager.RPC.CreateItems].GetDelay();

                    if (target is NetPlayer netPlayer)
                        target = NetPlayerToPlayer(netPlayer);

                    sendData ??= Enumerable.Repeat(0L, hashes.Length).ToArray();

                    byte[] data = new byte[15360];
                    MemoryStream memoryStream = new MemoryStream(data);
                    BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
                    binaryWriter.Write(hashes.Length);

                    for (int i = 0; i < hashes.Length; i++)
                    {
                        binaryWriter.Write(gameEntityManager.CreateTypeNetId(hashes[i]));
                        binaryWriter.Write(hashes[i]);
                        binaryWriter.Write(BitPackUtils.PackWorldPosForNetwork(positions[i]));
                        binaryWriter.Write(BitPackUtils.PackQuaternionForNetwork(rotations[i]));
                        binaryWriter.Write(sendData[i]);
                        binaryWriter.Write(gameEntityManager.GetInvalidNetId());
                    }

                    byte[] array = GZipStream.CompressBuffer(data);

                    object[] createData = {
                    (int)gameEntityManager.zone,
                    array
                };

                    switch (target)
                    {
                        case RpcTarget rpcTarget:
                            gameEntityManager.photonView.RPC("CreateItemsRPC", rpcTarget, createData);
                            break;
                        case Player player:
                            gameEntityManager.photonView.RPC("CreateItemsRPC", player, createData);
                            break;
                    }

                    RPCProtection();
                }
                else
                    CreateItem(target, hashes[0], positions[0], rotations[0], Vector3.zero, Vector3.zero, sendData != null && sendData.Length > 0 ? sendData[0] : 0L, manager);
            }

            public static Dictionary<string, int> ObjectByName { get => GameEntityManager.itemPrefabFactory.ToDictionary(prefab => prefab.Value.name, prefab => prefab.Key); }

            public static void SpamObjectGrip(int objectId)
            {
                if (rightGrab)
                    CreateItem(RpcTarget.All, objectId, GorillaTagger.Instance.rightHandTransform.position, RandomQuaternion(), GorillaTagger.Instance.rightHandTransform.forward * ShootStrength, Vector3.zero);
            }

            public static void SpamEntityGrip()
            {
                int[] objectIds = ObjectByName.Select(x => x.Value).ToArray();
                SpamObjectGrip(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void ToolSpamGrip()
            {
                int[] objectIds = ObjectByName.Where(x => x.Key.Contains("Tool")).Select(x => x.Value).ToArray();
                SpamObjectGrip(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void ToolSpamGun()
            {
                int[] objectIds = ObjectByName.Where(x => x.Key.Contains("Tool")).Select(x => x.Value).ToArray();
                SpamObjectGun(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void SpamObjectGun(int objectId)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                        CreateItem(RpcTarget.All, objectId, NewPointer.transform.position, RandomQuaternion(), Vector3.zero, Vector3.zero);
                }
            }

            public static void SpamEntityGun()
            {
                int[] objectIds = ObjectByName.Select(x => x.Value).ToArray();
                SpamObjectGun(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void RainEntities()
            {
                int[] objectIds = ObjectByName.Select(x => x.Value).ToArray();
                CreateItem(RpcTarget.All, objectIds[Random.Range(0, objectIds.Length)], VRRig.LocalRig.transform.position + new Vector3(Random.Range(-3f, 3f), 4f, Random.Range(-3f, 3f)), Quaternion.identity, Vector3.down, Vector3.zero);
            }

            public static void EntityAura()
            {
                int[] objectIds = ObjectByName.Select(x => x.Value).ToArray();
                CreateItem(RpcTarget.All, objectIds[Random.Range(0, objectIds.Length)], VRRig.LocalRig.transform.position + RandomVector3().normalized * 2f, Quaternion.identity, Vector3.down, Vector3.zero);
            }

            public static void EntityFountain()
            {
                int[] objectIds = ObjectByName.Select(x => x.Value).ToArray();
                CreateItem(RpcTarget.All, objectIds[Random.Range(0, objectIds.Length)], VRRig.LocalRig.transform.position + Vector3.up * 3f, Quaternion.identity, RandomVector3(15f), Vector3.zero);
            }

            public static Dictionary<string, bool[][]> Letters = new Dictionary<string, bool[][]> {
            { "A", new[]
            {
                new[] { false, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
            } },
            { "B", new[]
            {
                new[] { true, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, true },
            } },
            { "C", new[]
            {
                new[] { false, true, true, true, true },
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
                new[] { false, true, true, true, true },
            } },
            { "D", new[]
            {
                new[] { true, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, false },
            } },
            { "E", new[]
            {
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, false },
                new[] { true, true, true, false, false },
                new[] { true, false, false, false, false },
                new[] { true, true, true, true, true },
            } },
            { "F", new[]
            {
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, false },
                new[] { true, true, true, false, false },
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
            } },
            { "G", new[]
            {
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, false },
                new[] { true, false, false, true, true },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, true },
            } },
            { "H", new[]
            {
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
            } },
            { "I", new[]
            {
                new[] { true, true, true, true, true },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
                new[] { true, true, true, true, true },
            } },
            { "J", new[]
            {
                new[] { false, false, false, false, true },
                new[] { false, false, false, false, true },
                new[] { false, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { false, true, true, true, false },
            } },
            { "K", new[]
            {
                new[] { true, false, false, false, true },
                new[] { true, false, false, true, false },
                new[] { true, true, true, false, false },
                new[] { true, false, false, true, false },
                new[] { true, false, false, false, true },
            } },
            { "L", new[]
            {
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
                new[] { true, true, true, true, true },
            } },
            { "M", new[]
            {
                new[] { true, true, false, true, true },
                new[] { true, false, true, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
            } },
            { "N", new[]
            {
                new[] { true, false, false, false, true },
                new[] { true, true, false, false, true },
                new[] { true, false, true, false, true },
                new[] { true, false, false, true, true },
                new[] { true, false, false, false, true },
            } },
            { "O", new[]
            {
                new[] { false, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { false, true, true, true, false },
            } },
            { "P", new[]
            {
                new[] { true, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, false },
                new[] { true, false, false, false, false },
                new[] { true, false, false, false, false },
            } },
            { "Q", new[]
            {
                new[] { false, true, true, true, false },
                new[] { true, false, false, false, true },
                new[] { true, false, true, false, true },
                new[] { true, false, false, true, false },
                new[] { false, true, true, false, true },
            } },
            { "R", new[]
            {
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, true },
                new[] { true, true, true, true, true },
                new[] { true, false, false, true, false },
                new[] { true, false, false, false, true },
            } },
            { "S", new[]
            {
                new[] { true, true, true, true, true },
                new[] { true, false, false, false, false },
                new[] { true, true, true, true, true },
                new[] { false, false, false, false, true },
                new[] { true, true, true, true, true },
            } },
            { "T", new[]
            {
                new[] { true, true, true, true, true },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
            } },
            { "U", new[]
            {
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { false, true, true, true, false },
            } },
            { "V", new[]
            {
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { false, true, false, true, false },
                new[] { false, true, false, true, false },
                new[] { false, false, true, false, false },
            } },
            { "W", new[]
            {
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, false, false, true },
                new[] { true, false, true, false, true },
                new[] { false, true, false, true, false },
            } },
            { "X", new[]
            {
                new[] { true, false, false, false, true },
                new[] { false, true, false, true, false },
                new[] { false, false, true, false, false },
                new[] { false, true, false, true, false },
                new[] { true, false, false, false, true },
            } },
            { "Y", new[]
            {
                new[] { true, false, false, false, true },
                new[] { false, true, false, true, false },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
                new[] { false, false, true, false, false },
            } },
            { "Z", new[]
            {
                new[] { true, true, true, true, true },
                new[] { false, false, false, true, false },
                new[] { false, false, true, false, false },
                new[] { false, true, false, false, false },
                new[] { true, true, true, true, true },
            } },
            { ".", new[]
            {
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
                new[] { false, false, true, false, false },
            } },
            { "/", new[]
            {
                new[] { false, false, false, false, true },
                new[] { false, false, false, true, false },
                new[] { false, false, true, false, false },
                new[] { false, true, false, false, false },
                new[] { true, false, false, false, false },
            } },
            { " ", new[]
            {
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
                new[] { false, false, false, false, false },
            } }
        };

            public static string textToRender;
            public static float textDelay;
            public static int characterIndex;
            public static Vector3? basePosition;

            public static void GhostReactorTextGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (basePosition == null)
                            basePosition = NewPointer.transform.position + Vector3.up;

                        if (Time.time > textDelay)
                        {
                            textDelay = Time.time + 0.1f;
                            bool[][] characterData = Letters[textToRender[characterIndex].ToString()];

                            List<Vector3> position = new List<Vector3>();
                            for (int i = 0; i < characterData.Length; i++)
                            {
                                bool[] column = characterData[i];

                                for (int j = 0; j < column.Length; j++)
                                {
                                    bool currentIndex = column[j];
                                    Vector3 offset = new Vector3((j * 0.2f) + (characterIndex * 1.2f), i * -0.2f, 0f);

                                    if (currentIndex)
                                        position.Add(basePosition.Value + offset);
                                }
                            }

                            CreateItems(RpcTarget.All, Enumerable.Repeat(ObjectByName["GhostReactorCollectibleFlower"], position.Count).ToArray(), position.ToArray(), Enumerable.Repeat(Quaternion.identity, position.Count).ToArray());
                            characterIndex++;
                        }
                    }
                    else
                    {
                        characterIndex = 0;
                        basePosition = null;
                    }
                }
            }

            public static void SuperInfectionTextGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (basePosition == null)
                            basePosition = NewPointer.transform.position + Vector3.up;

                        if (Time.time > textDelay)
                        {
                            textDelay = Time.time + 0.1f;
                            bool[][] characterData = Letters[textToRender[characterIndex].ToString()];

                            List<Vector3> position = new List<Vector3>();
                            for (int i = 0; i < characterData.Length; i++)
                            {
                                bool[] column = characterData[i];

                                for (int j = 0; j < column.Length; j++)
                                {
                                    bool currentIndex = column[j];
                                    Vector3 offset = new Vector3((j * 0.2f) + (characterIndex * 1.2f), i * -0.2f, 0f);

                                    if (currentIndex)
                                        position.Add(basePosition.Value + offset);
                                }
                            }

                            CreateItems(RpcTarget.All, Enumerable.Repeat(GadgetByName["SIGadgetDashYoyo"], position.Count).ToArray(), position.ToArray(), Enumerable.Repeat(Quaternion.identity, position.Count).ToArray(), null, ManagerRegistry.SuperInfection.GameEntityManager);
                            characterIndex++;
                        }
                    }
                    else
                    {
                        characterIndex = 0;
                        basePosition = null;
                    }
                }
            }

            public static IEnumerator DrawSmallDelay(Vector3 position, int id, GameEntityManager manager)
            {
                GameObject Temporary = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Temporary.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                Temporary.transform.position = position;
                Object.Destroy(Temporary.GetComponent<Collider>());
                yield return new WaitForSeconds(0.5f);
                CreateItem(RpcTarget.All, id, Temporary.transform.position + new Vector3(0f, 0.1f, 0f), RandomQuaternion(), Vector3.zero, Vector3.zero, manager: manager);
                Object.Destroy(Temporary);
                RPCProtection();
            }

            public static void GhostReactorDrawGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                        CoroutineManager.instance.StartCoroutine(DrawSmallDelay(NewPointer.transform.position, ObjectByName["GhostReactorCollectibleCore"], ManagerRegistry.GhostReactor.GameEntityManager));
                }
            }

            public static void SuperInfectionDrawGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        int[] objectIds = GadgetByName.Select(element => element.Value).ToArray();
                        CoroutineManager.instance.StartCoroutine(DrawSmallDelay(NewPointer.transform.position, objectIds[Random.Range(0, objectIds.Length)], ManagerRegistry.SuperInfection.GameEntityManager));
                    }
                }
            }

            private static float destroyDelay;
            public static void DestroyEntityGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (Time.time > destroyDelay)
                        {
                            GameEntity gameEntity = null;
                            float closestDist = float.MaxValue;

                            foreach (GameEntity entity in ManagerRegistry.GhostReactor.GameEntityManager.entities)
                            {
                                if (entity != null)
                                {
                                    float distance = Vector3.Distance(NewPointer.transform.position, entity.transform.position);
                                    if (distance < 0.75f && distance < closestDist)
                                    {
                                        gameEntity = entity;
                                        closestDist = distance;
                                    }
                                }
                            }

                            if (gameEntity != null)
                            {
                                destroyDelay = Time.time + 0.02f;
                                if (NetworkSystem.Instance.IsMasterClient)
                                {
                                    ManagerRegistry.GhostReactor.GameEntityManager.photonView.RPC("DestroyItemRPC", RpcTarget.All, new[] { gameEntity.GetNetId() });
                                    RPCProtection();
                                }
                                else
                                {
                                    gameEntity.RequestGrab(true, Vector3.zero, Quaternion.identity);
                                    gameEntity.RequestThrow(true, GorillaTagger.Instance.bodyCollider.transform.position - (Vector3.up * 14f), Quaternion.identity, Vector3.zero, Vector3.zero);
                                }
                            }
                        }
                    }
                }
            }

            private static float resourceIncrementDelay;
            public static void InfiniteResources()
            {
                var player = SIPlayer.Get(NetworkSystem.Instance.LocalPlayer.ActorNumber);
                for (int i = 0; i < player.CurrentProgression.resourceArray.Length; i++)
                    player.CurrentProgression.resourceArray[i] = int.MaxValue;

                if (Time.time > resourceIncrementDelay)
                {
                    resourceIncrementDelay = Time.time + 1f;
                    for (int i = 0; i < (int)SIResource.ResourceType.Count; i++)
                    {
                        var resourceType = (SIResource.ResourceType)i;
                        ProgressionManager.Instance.IncrementSIResource(resourceType.ToString(), OnFailure: (error) => resourceIncrementDelay = Time.time + 10f);
                    }
                }
            }

            public static void CompleteAllQuests()
            {
                for (int i = 0; i < SIProgression.Instance.activeQuestIds.Length; i++)
                {
                    RotatingQuest quest = SIProgression.Instance.questSourceList.GetQuestById(SIProgression.Instance.activeQuestIds[i]);
                    quest.SetProgress(quest.requiredOccurenceCount);
                }
            }

            public static void ClaimAllTerminals()
            {
                foreach (var terminal in ManagerRegistry.SuperInfection.ZoneSuperInfection.siTerminals)
                    terminal?.PlayerHandScanned(NetworkSystem.Instance.LocalPlayer.ActorNumber);
            }

            public static void UnlockAllGadgets()
            {
                foreach (var page in SIProgression.Instance.unlockedTechTreeData)
                {
                    for (int i = 0; i < page.Length; i++)
                        page[i] = true;
                }
            }

            public static void DebugBlasterAimbot()
            {
                List<NetPlayer> infected = InfectedList();
                List<VRRig> rigs = VRRigCache.ActiveRigs
                    .Where(rig => !rig.isLocal)
                    .Where(rig => !infected.Contains(GetPlayerFromVRRig(rig)))
                    .ToList();

                Transform head = GorillaTagger.Instance.headCollider.transform;
                VRRig targetRig = rigs
                    .Where(rig => rig != null)
                    .Select(rig => new {
                        Rig = rig,
                        ToRig = (rig.transform.position - head.position).normalized,
                        Distance = Vector3.Distance(head.position, rig.transform.position)
                    })
                    .OrderBy(x => Vector3.Angle(head.forward, x.ToRig)) // only angle matters
                    .ThenBy(x => x.Distance) // tiebreaker if multiple at same angle
                    .Select(x => x.Rig)
                    .FirstOrDefault();

                if (targetRig == null)
                    return;

                Visuals.VisualizeAura(targetRig.headMesh.transform.position, 0.1f, Color.green, -91752);
            }

            public static int? spawnedNetId;
            public static int spawnedFrame;

            public static SIGadgetChargeBlaster GetBlaster()
            {
                ControllerInputPoller.instance.leftGrab = true;
                ControllerInputPoller.instance.leftControllerGripFloat = 1f;

                int hash = GadgetByName["MegaChargeBlasterGadget"];

                GameEntityManager gameEntityManager = ManagerRegistry.SuperInfection.GameEntityManager;
                if (!GamePlayer.TryGetGamePlayer(PhotonNetwork.LocalPlayer, out GamePlayer gamePlayer))
                    gamePlayer = null;
                if (gamePlayer != null && gamePlayer.IsHoldingEntity(gameEntityManager, true))
                {
                    GameEntity entity = gameEntityManager.GetGameEntity(gamePlayer.GetGrabbedGameEntityId(GamePlayer.GetHandIndex(true)));
                    if (entity.gameObject.TryGetComponent<SIGadgetChargeBlaster>(out var blaster))
                        return blaster;
                    else
                        entity.RequestThrow(true, entity.transform.position, entity.transform.rotation, Vector3.zero, Vector3.zero, gameEntityManager);
                }
                else
                {
                    if (NetworkSystem.Instance.IsMasterClient)
                    {
                        if (spawnedNetId != null && spawnedFrame > Time.frameCount - 10)
                        {
                            GameEntity entity = gameEntityManager.GetGameEntity(spawnedNetId.Value);
                            entity.RequestGrab(true, Vector3.zero, Quaternion.identity, gameEntityManager);
                            if (entity.gameObject.TryGetComponent<SIGadgetChargeBlaster>(out var blaster))
                                return blaster;
                        }

                        if (Time.time < ghostReactorDelay)
                            return null;

                        ghostReactorDelay = Time.time + gameEntityManager.m_RpcSpamChecks.m_callLimiters[(int)GameEntityManager.RPC.CreateItem].GetDelay();

                        int netId = gameEntityManager.CreateTypeNetId(hash);

                        object[] createData = {
                        new[] { netId },
                        new[] { hash },
                        new[] { BitPackUtils.PackWorldPosForNetwork(GorillaTagger.Instance.leftHandTransform.position) },
                        new[] { BitPackUtils.PackQuaternionForNetwork(GorillaTagger.Instance.leftHandTransform.rotation) },
                        new[] { 0L },
                        new[] { gameEntityManager.GetInvalidNetId() }
                    };

                        gameEntityManager.photonView.RPC("CreateItemRPC", RpcTarget.All, createData);
                        spawnedNetId = netId;
                        spawnedFrame = Time.frameCount;

                        RPCProtection();
                    }
                    else
                    {
                        Vector3 position = GorillaTagger.Instance.leftHandTransform.position;

                        float maxDistance = 12f;
                        if (Vector3.Distance(ServerLeftHandPos, position) > maxDistance)
                            position = ServerLeftHandPos + (position - ServerLeftHandPos).normalized * maxDistance;

                        List<GameEntity> entities = gameEntityManager.entities.Where(e =>
                            e != null &&
                            e.typeId == hash &&
                            Vector3.Distance(ServerLeftHandPos, e.transform.position) < maxDistance &&
                            Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, e.transform.position) > 3f &&
                            gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)).ToList();

                        if (entities.Count <= 0)
                            entities = gameEntityManager.entities.Where(e =>
                            e != null &&
                            e.typeId == hash &&
                            Vector3.Distance(ServerLeftHandPos, e.transform.position) < maxDistance &&
                            gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)).ToList();

                        if (entities.Count <= 0)
                            entities = gameEntityManager.entities.Where(e =>
                            e != null &&
                            e.typeId == hash &&
                            gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)).ToList();

                        if (entities.Count <= 0) // Desperate measures
                            entities = gameEntityManager.entities.Where(e =>
                            e != null &&
                            e.typeId == hash).ToList();

                        if (entities.Count <= 0)
                            return null;

                        GameEntity entity = entities.OrderByDescending(entity => entity.transform.position.Distance(GorillaTagger.Instance.bodyCollider.transform.position)).FirstOrDefault();

                        if (Vector3.Distance(entity.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > maxDistance)
                        {
                            VRRig.LocalRig.enabled = false;
                            VRRig.LocalRig.transform.position = entity.transform.position - Vector3.one * 5f;

                            if (CritterCoroutine != null)
                                CoroutineManager.instance.StopCoroutine(CritterCoroutine);

                            CritterCoroutine = CoroutineManager.instance.StartCoroutine(RopeEnableRig());
                        }

                        if (Vector3.Distance(entity.transform.position, ServerPos) < maxDistance && Time.time > ghostReactorDelay)
                        {
                            ghostReactorDelay = Time.time + 0.1f;

                            entity.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                            entity.transform.rotation = RandomQuaternion();

                            entity.RequestGrab(true, Vector3.zero, Quaternion.identity, gameEntityManager);
                            RPCProtection();
                        }
                    }
                }

                return null;
            }

            public static float blasterDelay;
            public static Coroutine BlasterCoroutine;

            public static void BetaFireBlaster(Vector3 position, Vector3 direction)
            {
                SIGadgetChargeBlaster blaster = GetBlaster();
                if (blaster == null)
                    return;

                Quaternion rotation = Quaternion.LookRotation(direction);
                if (Time.time < blasterDelay)
                    return;

                blasterDelay = Time.time + SIPlayer.LocalPlayer.clientToClientRPCLimiter.GetDelay();

                if ((position - GorillaTagger.Instance.leftHandTransform.position).magnitude > blaster.blaster.maxLagDistance)
                {
                    SerializeWritePatch.positionOverride = position - Vector3.one;
                    try
                    {
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                    }
                    finally
                    {
                        SerializeWritePatch.positionOverride = null;
                    }
                }

                blaster.blaster.lastFired = 0f;
                blaster.FireProjectile(blaster.maxChargeDiff, blaster.blaster.NextFireId(), position, rotation);

                RPCProtection();
            }

            public static readonly Dictionary<NetPlayer, float> perPlayerDictionary = new Dictionary<NetPlayer, float>();
            public static void BetaFireBlaster(Vector3 position, Vector3 direction, NetPlayer target, bool ignoreDistnace = false)
            {
                perPlayerDictionary.TryGetValue(target, out float perPlayerDelay);

                Quaternion rotation = Quaternion.LookRotation(direction);
                if (Time.time < perPlayerDelay)
                    return;

                SIGadgetChargeBlaster blaster = GetBlaster();
                if (blaster == null)
                    return;

                perPlayerDictionary[target] = Time.time + SIPlayer.LocalPlayer.clientToClientRPCLimiter.GetDelay();

                if (!ignoreDistnace && (position - GorillaTagger.Instance.leftHandTransform.position).magnitude > blaster.blaster.maxLagDistance)
                {
                    SerializeWritePatch.positionOverride = position - Vector3.one;
                    try
                    {
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                    }
                    finally
                    {
                        SerializeWritePatch.positionOverride = null;
                    }
                }

                blaster.blaster.lastFired = 0f;
                SuperInfectionManager.GetSIManagerForZone(blaster.blaster.gameEntity.manager.zone)?.photonView.RPC("SIClientToClientRPC", target.GetPlayer(), new object[]
                {
                (int)SuperInfectionManager.ClientToClientRPC.CallEntityRPCData,
                new object[]
                {
                    blaster.blaster.gameEntity.GetNetId(),
                    0,
                    new object[]
                    {
                        blaster.maxChargeDiff,
                        blaster.blaster.NextFireId(),
                        position,
                        rotation
                    }
                }
                });

                RPCProtection();
            }

            public static void BlasterLaserSpam()
            {
                if (rightGrab)
                    BetaFireBlaster(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.forward);
            }

            public static void BlasterFlingGun(Vector3 direction)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        BetaFireBlaster(lockTarget.transform.position, direction.normalized);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BlasterFlingAll(Vector3 direction)
            {
                if (GetBlaster() == null)
                    SerializePatch.OverrideSerialization = null;
                else SerializePatch.OverrideSerialization ??= () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position - Vector3.up;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };

                foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                {
                    VRRig targetRig = GetVRRigFromPlayer(Player);
                    BetaFireBlaster(targetRig.transform.position, direction, Player, true);
                }
            }

            public static void BlasterFlingTowardsGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        BetaFireBlaster(lockTarget.transform.position, GorillaTagger.Instance.bodyCollider.transform.position - lockTarget.transform.position);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BlasterFlingTowardsAll()
            {
                if (GetBlaster() == null)
                    SerializePatch.OverrideSerialization = null;
                else SerializePatch.OverrideSerialization ??= () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position - Vector3.up;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };

                foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                {
                    VRRig targetRig = GetVRRigFromPlayer(Player);
                    BetaFireBlaster(targetRig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position - targetRig.transform.position, Player, true);
                }
            }

            public static void BlasterFlingAwayGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        BetaFireBlaster(lockTarget.transform.position, lockTarget.transform.position - GorillaTagger.Instance.bodyCollider.transform.position);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BlasterFlingAwayAll()
            {
                if (GetBlaster() == null)
                    SerializePatch.OverrideSerialization = null;
                else SerializePatch.OverrideSerialization ??= () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position - Vector3.up;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };

                foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                {
                    VRRig targetRig = GetVRRigFromPlayer(Player);
                    BetaFireBlaster(targetRig.transform.position, targetRig.transform.position - GorillaTagger.Instance.bodyCollider.transform.position, Player, true);
                }
            }

            public static void BlasterKickGun() { }

            public static void BlasterKickAll() { }

            public static void BlasterCrashGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        BetaFireBlaster(lockTarget.transform.position, lockTarget.transform.position.y > 55f ? Vector3.right : Vector3.up);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BlasterCrashAll()
            {
                if (GetBlaster() == null)
                    SerializePatch.OverrideSerialization = null;
                else SerializePatch.OverrideSerialization ??= () => {
                    MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                    Vector3 archivePos = VRRig.LocalRig.transform.position;

                    foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                    {
                        VRRig targetRig = GetVRRigFromPlayer(Player);

                        VRRig.LocalRig.transform.position = targetRig.transform.position - Vector3.up;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                    }

                    RPCProtection();

                    VRRig.LocalRig.transform.position = archivePos;

                    return false;
                };

                foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                {
                    VRRig targetRig = GetVRRigFromPlayer(Player);
                    BetaFireBlaster(targetRig.transform.position, targetRig.transform.position.y > 55f ? Vector3.right : Vector3.up, Player, true);
                }
            }

            public static void BlasterControlGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null && lockTarget.Distance(GorillaTagger.Instance.bodyCollider.transform.position) > 0.5f)
                        BetaFireBlaster(lockTarget.transform.position, GorillaTagger.Instance.bodyCollider.transform.position - lockTarget.transform.position);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static Dictionary<string, int> GadgetByName
            {
                get =>
                    GameEntityManager.itemPrefabFactory
                    .ToDictionary(prefab => prefab.Value.name, prefab => prefab.Key);
            }

            public static void SpamGadgetGrip(int objectId)
            {
                if (rightGrab)
                    CreateItem(RpcTarget.All, objectId, GorillaTagger.Instance.rightHandTransform.position, RandomQuaternion(), GorillaTagger.Instance.rightHandTransform.forward * ShootStrength, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
            }

            public static void SpamGadgetGun(int objectId)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                        CreateItem(RpcTarget.All, objectId, NewPointer.transform.position, RandomQuaternion(), Vector3.zero, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
                }
            }

            public static void GadgetSpamGrip()
            {
                int[] objectIds = GadgetByName.Select(element => element.Value).ToArray();
                SpamGadgetGrip(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void GadgetSpamGun()
            {
                int[] objectIds = GadgetByName.Select(element => element.Value).ToArray();
                SpamGadgetGun(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void RainGadgets()
            {
                int[] objectIds = GadgetByName.Select(element => element.Value).ToArray();
                CreateItem(RpcTarget.All, objectIds[Random.Range(0, objectIds.Length)], VRRig.LocalRig.transform.position + new Vector3(Random.Range(-3f, 3f), 4f, Random.Range(-3f, 3f)), Quaternion.identity, Vector3.down, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
            }

            public static void GadgetAura()
            {
                int[] objectIds = GadgetByName.Select(element => element.Value).ToArray();
                CreateItem(RpcTarget.All, objectIds[Random.Range(0, objectIds.Length)], VRRig.LocalRig.transform.position + RandomVector3().normalized * 2f, Quaternion.identity, Vector3.down, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
            }

            public static void GadgetFountain()
            {
                int[] objectIds = GadgetByName.Select(element => element.Value).ToArray();
                CreateItem(RpcTarget.All, objectIds[Random.Range(0, objectIds.Length)], VRRig.LocalRig.transform.position + Vector3.up * 3f, Quaternion.identity, RandomVector3(15f), Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
            }

            public static void ResourceSpamGrip()
            {
                int[] objectIds = GadgetByName.Where(x => x.Key.Contains("Resource")).Select(x => x.Value).ToArray();
                SpamGadgetGrip(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void ResourceSpamGun()
            {
                int[] objectIds = GadgetByName.Where(x => x.Key.Contains("Resource")).Select(x => x.Value).ToArray();
                SpamGadgetGun(objectIds[Random.Range(0, objectIds.Length)]);
            }

            public static void DestroyGadgetGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (Time.time > destroyDelay)
                        {
                            GameEntity gameEntity = null;
                            float closestDist = float.MaxValue;

                            foreach (GameEntity entity in ManagerRegistry.SuperInfection.GameEntityManager.entities)
                            {
                                if (entity != null)
                                {
                                    float distance = Vector3.Distance(NewPointer.transform.position, entity.transform.position);
                                    if (distance < 0.75f && distance < closestDist)
                                    {
                                        gameEntity = entity;
                                        closestDist = distance;
                                    }
                                }
                            }

                            if (gameEntity != null)
                            {
                                destroyDelay = Time.time + 0.02f;
                                if (NetworkSystem.Instance.IsMasterClient)
                                {
                                    ManagerRegistry.SuperInfection.GameEntityManager.photonView.RPC("DestroyItemRPC", RpcTarget.All, new[] { gameEntity.GetNetId() });
                                    RPCProtection();
                                }
                                else
                                {
                                    gameEntity.RequestGrab(true, Vector3.zero, Quaternion.identity, ManagerRegistry.SuperInfection.GameEntityManager);
                                    gameEntity.RequestThrow(true, GorillaTagger.Instance.bodyCollider.transform.position - (Vector3.up * 14f), Quaternion.identity, Vector3.zero, Vector3.zero, ManagerRegistry.SuperInfection.GameEntityManager);
                                }
                            }
                        }
                    }
                }
            }


            public static bool OwnsGhost(Photon.Pun.PhotonView view)
            {
                if (view == null) return false;
                if (!view.IsMine)
                {
                    view.RequestOwnership();
                    return false;
                }
                return true;
            }

            private static float lastLucyTime;
            private static HalloweenGhostChaser _lucy;
            public static HalloweenGhostChaser Lucy
            {
                get
                {
                    if (_lucy == null || UnityEngine.Time.time > lastLucyTime + 1f)
                    {
                        lastLucyTime = UnityEngine.Time.time;
                        HalloweenGhostChaser best = GameObject.Find("Environment Objects/05Maze_PersistentObjects/Ghosts/Halloween Ghost/FloatingChaseSkeleton")?.GetComponent<HalloweenGhostChaser>();
                        if (best == null || !best.gameObject.scene.isLoaded)
                        {
                            foreach (var lucy in UnityEngine.Resources.FindObjectsOfTypeAll<HalloweenGhostChaser>())
                            {
                                if (lucy.gameObject.scene.isLoaded)
                                {
                                    best = lucy;
                                    if (lucy.gameObject.activeInHierarchy) break;
                                }
                            }
                        }
                        _lucy = best;
                    }
                    return _lucy;
                }
            }

            private static float lastLurkerTime;
            private static LurkerGhost _lurker;
            public static LurkerGhost Lurker
            {
                get
                {
                    if (_lurker == null || UnityEngine.Time.time > lastLurkerTime + 1f)
                    {
                        lastLurkerTime = UnityEngine.Time.time;
                        LurkerGhost best = null;
                        foreach (var lurker in UnityEngine.Resources.FindObjectsOfTypeAll<LurkerGhost>())
                        {
                            if (lurker.gameObject.scene.isLoaded)
                            {
                                best = lurker;
                                if (lurker.gameObject.activeInHierarchy) break;
                            }
                        }
                        _lurker = best;
                    }
                    return _lurker;
                }
            }

            private static bool lucyEspApplied = false;

            public static void LucyESP()
            {
                if (lucyEspApplied) return;
                var lucy = Lucy;
                if (lucy != null && lucy.ghostBody != null)
                {
                    foreach (var renderer in lucy.ghostBody.GetComponentsInChildren<Renderer>(true))
                    {
                        renderer.material.shader = Shader.Find("GUI/Text Shader");
                        renderer.material.color = Color.magenta;
                    }
                    lucyEspApplied = true;
                }
            }

            public static void EnsureLucySummoned()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc == null) return;
                if (hgc.GetView != null && !hgc.GetView.IsMine)
                    hgc.GetView.RequestOwnership();
                if (hgc.currentState == HalloweenGhostChaser.ChaseState.Dormant || !hgc.isSummoned)
                {
                    hgc.timeGongStarted = Time.time;
                    hgc.currentState = HalloweenGhostChaser.ChaseState.Gong;
                    hgc.isSummoned = true;
                }
            }

            public static void SpawnLucy()
            {
                HalloweenGhostChaser lucy = Lucy;
                if (lucy != null)
                {
                    if (lucy.GetView != null && !lucy.GetView.IsMine)
                        lucy.GetView.RequestOwnership();
                    lucy.timeGongStarted = Time.time;
                    lucy.currentState = HalloweenGhostChaser.ChaseState.Gong;
                    lucy.isSummoned = false;
                }
            }

            public static void SpawnRedLucy()
            {
                HalloweenGhostChaser lucy = Lucy;
                if (lucy != null)
                {
                    if (lucy.GetView != null && !lucy.GetView.IsMine)
                        lucy.GetView.RequestOwnership();
                    lucy.timeGongStarted = Time.time;
                    lucy.currentState = HalloweenGhostChaser.ChaseState.Gong;
                    lucy.isSummoned = true;
                }
            }

            public static void DisableLucyESP()
            {
                var lucy = Lucy;
                if (lucy != null && lucy.ghostBody != null && lucy.ghostMaterial != null)
                {
                    foreach (var renderer in lucy.ghostBody.GetComponentsInChildren<Renderer>())
                    {
                        renderer.material = lucy.ghostMaterial;
                    }
                }
                lucyEspApplied = false;
            }

            public static void AntiLucy()
            {
                var lucy = Lucy;
                if (lucy != null)
                {
                    if (Vector3.Distance(lucy.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 5f)
                    {
                        lucy.transform.position = GorillaTagger.Instance.headCollider.transform.position + (GorillaTagger.Instance.headCollider.transform.forward * 10f);
                    }
                }
            }

            public static void FreezeLucy()
            {
                var lucy = Lucy;
                if (lucy != null)
                {
                    lucy.currentSpeed = 0f;
                }
            }

            public static void UnfreezeLucy()
            {
                var lucy = Lucy;
                if (lucy != null)
                {
                    lucy.currentSpeed = 6f;
                }
            }

            public static void BreakLucy()
            {
                SpazLucy();
                lucyDelay = 0f;
            }

            public static float lucyOrbitAngle;
            public static void LucyOrbit()
            {
                EnsureLucySummoned();
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    lucyOrbitAngle += Time.deltaTime * 180f;
                    Vector3 offset = Quaternion.Euler(0f, lucyOrbitAngle, 0f) * (Vector3.forward * 3f);
                    hgc.transform.position = GorillaTagger.Instance.headCollider.transform.position + offset + Vector3.up * 0.5f;
                    hgc.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
                }
            }

            public static float lucyVerticalOrbitAngle;
            public static void LucyOrbitVertical()
            {
                EnsureLucySummoned();
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    lucyVerticalOrbitAngle += Time.deltaTime * 180f;
                    Vector3 offset = Quaternion.Euler(lucyVerticalOrbitAngle, 0f, 0f) * (Vector3.forward * 3f);
                    hgc.transform.position = GorillaTagger.Instance.headCollider.transform.position + offset;
                    hgc.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
                }
            }

            public static float lucyCrownOrbitAngle;
            public static void LucyCrown()
            {
                EnsureLucySummoned();
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    lucyCrownOrbitAngle += Time.deltaTime * 360f;
                    Vector3 offset = Quaternion.Euler(0f, lucyCrownOrbitAngle, 0f) * (Vector3.forward * 0.6f);
                    hgc.transform.position = GorillaTagger.Instance.headCollider.transform.position + offset + Vector3.up * 0.6f;
                    hgc.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position + Vector3.up * 0.6f);
                }
            }

            public static void HelicopterLucy()
            {
                EnsureLucySummoned();
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                    hgc.transform.Rotate(Vector3.up * (Time.deltaTime * 1000f));
            }

            public static void HandGrabLucy()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    if (ControllerInputPoller.instance.rightControllerGripFloat > 0.5f)
                    {
                        hgc.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        hgc.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
                    }
                }
            }

            public static void LucyOrbitGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        EnsureLucySummoned();
                        HalloweenGhostChaser hgc = Lucy;
                        if (hgc != null && OwnsGhost(hgc.GetView))
                        {
                            lucyOrbitAngle += Time.deltaTime * 180f;
                            Vector3 offset = Quaternion.Euler(0f, lucyOrbitAngle, 0f) * (Vector3.forward * 3f);
                            hgc.transform.position = lockTarget.headMesh.transform.position + offset + Vector3.up * 0.5f;
                            hgc.transform.LookAt(lockTarget.headMesh.transform.position);
                        }

                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            private static float lucyBackshotOriginalCatch = -1f;

            public static void LucyBackshotsGun() => LucyThrustGun(false);

            public static void LucyHeadGun() => LucyThrustGun(true);

            private static void LucyThrustGun(bool underMode)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        EnsureLucySummoned();
                        HalloweenGhostChaser hgc = Lucy;
                        if (hgc != null && OwnsGhost(hgc.GetView))
                        {
                            if (lucyBackshotOriginalCatch < 0f)
                            {
                                lucyBackshotOriginalCatch = hgc.catchDistance;
                            }

                            if (hgc.currentState == HalloweenGhostChaser.ChaseState.Grabbing)
                            {
                                hgc.currentState = HalloweenGhostChaser.ChaseState.Chasing;
                            }
                            hgc.catchDistance = 0f;
                            hgc.targetPlayer = GetPlayerFromVRRig(lockTarget);
                            hgc.followTarget = lockTarget.headMesh.transform;

                            float thrust = (Mathf.Sin(Time.time * 7f) * 0.5f + 0.5f) * 0.35f;

                            if (underMode)
                            {
                                Vector3 fwd = lockTarget.headMesh.transform.forward;
                                fwd = new Vector3(fwd.x, 0f, fwd.z).normalized;
                                Vector3 chestBottom = lockTarget.headMesh.transform.position + fwd * 0.25f - Vector3.up * 0.95f;
                                Vector3 anchor = chestBottom - Vector3.up * 0.55f;
                                hgc.transform.position = anchor - fwd * thrust;
                                hgc.transform.LookAt(chestBottom);
                            }
                            else
                            {
                                Vector3 back = -lockTarget.headMesh.transform.forward;
                                back = new Vector3(back.x, 0f, back.z).normalized;
                                Vector3 basePos = lockTarget.headMesh.transform.position - Vector3.up * 0.45f + back * 0.45f;
                                hgc.transform.position = basePos - back * thrust;
                                hgc.transform.LookAt(new Vector3(lockTarget.headMesh.transform.position.x, hgc.transform.position.y, lockTarget.headMesh.transform.position.z));
                            }
                        }
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        lockTarget = null;

                        HalloweenGhostChaser hgc = Lucy;
                        if (hgc != null && lucyBackshotOriginalCatch >= 0f)
                        {
                            hgc.catchDistance = lucyBackshotOriginalCatch;
                            lucyBackshotOriginalCatch = -1f;
                        }
                    }
                }
            }

            public static void LucyBodyguard()
            {
                EnsureLucySummoned();
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    VRRig closestThreat = null;
                    float closestDist = 5f;
                    foreach (VRRig rig in VRRigCache.ActiveRigs)
                    {
                        if (rig != null && !rig.IsLocal())
                        {
                            float d = Vector3.Distance(GorillaTagger.Instance.headCollider.transform.position, rig.transform.position);
                            if (d < closestDist)
                            {
                                closestDist = d;
                                closestThreat = rig;
                            }
                        }
                    }

                    if (closestThreat != null)
                        LucyAttack(closestThreat.GetPlayer());
                    else
                    {
                        Vector3 guardPos = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * 2f;
                        hgc.transform.position = Vector3.MoveTowards(hgc.transform.position, guardPos, Time.deltaTime * 8f);
                    }
                }

            }

            public static void LucyFlingGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        HalloweenGhostChaser hgc = Lucy;
                        if (hgc != null && OwnsGhost(hgc.GetView))
                        {
                            hgc.transform.position = lockTarget.transform.position - Vector3.up * 1.5f;
                            hgc.currentState = HalloweenGhostChaser.ChaseState.Grabbing;
                            hgc.grabTime = Time.time;
                            hgc.targetPlayer = lockTarget.GetPlayer();
                            hgc.currentSpeed = 50f;
                        }

                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void RideLucy()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null)
                {
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    GorillaTagger.Instance.transform.position = (hgc.skullTransform != null ? hgc.skullTransform.position : hgc.transform.position) + Vector3.up * 0.3f;
                }
            }


            public static void DespawnLucy()
            {
                foreach (var hgc in UnityEngine.Resources.FindObjectsOfTypeAll<HalloweenGhostChaser>())
                {
                    if (hgc.gameObject.scene.isLoaded && OwnsGhost(hgc.GetView))
                    {
                        hgc.currentState = HalloweenGhostChaser.ChaseState.Dormant;
                        hgc.isSummoned = false;
                    }
                }
            }





            public static void LucyChase(NetPlayer player)
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    hgc.currentState = HalloweenGhostChaser.ChaseState.Chasing;
                    hgc.targetPlayer = player;
                    hgc.followTarget = GorillaTagger.Instance.offlineVRRig.transform;
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            public static void LucyChaseGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                            LucyChase(gunTarget.GetPlayer());
                    }
                }
            }

            public static void LucyAttack(NetPlayer player)
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    if (Time.time > hgc.grabTime + hgc.grabDuration + 0.1f)
                    {
                        if (hgc.targetPlayer != player)
                        {
                            hgc.currentState = HalloweenGhostChaser.ChaseState.Dormant;
                            SendSerialize(hgc.GetView);
                        }
                        hgc.currentState = HalloweenGhostChaser.ChaseState.Grabbing;
                        hgc.grabTime = Time.time;
                        hgc.targetPlayer = player;
                    }
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            public static void LucyAttackGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        LucyAttack(lockTarget.GetPlayer());

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void LucyHarassGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        EnsureLucySummoned();
                        HalloweenGhostChaser hgc = Lucy;
                        if (hgc != null && OwnsGhost(hgc.GetView))
                        {
                            if (Time.time > lucyDelay)
                            {
                                hgc.currentState = hgc.currentState == HalloweenGhostChaser.ChaseState.Grabbing ? HalloweenGhostChaser.ChaseState.Chasing : HalloweenGhostChaser.ChaseState.Grabbing;
                                hgc.transform.position = lockTarget.transform.position + Vector3.up;
                                hgc.currentSpeed = 0f;
                                hgc.targetPlayer = GetPlayerFromVRRig(lockTarget);
                                hgc.followTarget = lockTarget.transform;
                                lucyDelay = Time.time + 0.1f;
                            }
                        }
                        else
                            NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void LucyAttackAll()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (SerializePatch.OverrideSerialization != null)
                {
                    SerializePatch.OverrideSerialization = () => {
                        MassSerialize(true, new[] { hgc.GetView });
                        return false;
                    };
                }

                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    if (Time.time > hgc.grabTime + hgc.grabDuration + 0.1f)
                    {
                        foreach (NetPlayer player in NetworkSystem.Instance.PlayerListOthers)
                        {
                            hgc.currentState = HalloweenGhostChaser.ChaseState.Grabbing;
                            hgc.grabTime = Time.time;
                            hgc.targetPlayer = player;
                            SendSerialize(hgc.GetView, new RaiseEventOptions { TargetActors = new[] { player.ActorNumber } });
                        }
                    }
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            public static float lucyDelay;
            public static void SpazLucy()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    if (Time.time > lucyDelay)
                    {
                        hgc.timeGongStarted = hgc.timeGongStarted == 0f ? Time.time : 0f;
                        hgc.currentState = HalloweenGhostChaser.ChaseState.Gong;
                        hgc.isSummoned = true;
                        lucyDelay = Time.time + 0.1f;
                    }
                }

            }

            public static void AnnoyingLucy()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                {
                    if (Time.time > lucyDelay)
                    {
                        hgc.timeGongStarted = Time.time;
                        hgc.grabTime = Time.time;
                        hgc.currentState = hgc.currentState == HalloweenGhostChaser.ChaseState.Gong ? HalloweenGhostChaser.ChaseState.Grabbing : HalloweenGhostChaser.ChaseState.Gong;
                        hgc.targetPlayer = GetRandomPlayer(true);
                        lucyDelay = Time.time + 0.1f;
                    }
                }

            }

            public static void BecomeLucy()
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                    return;
                }

                if (Lucy != null)
                {
                    EnsureLucySummoned();
                    VRRig.LocalRig.enabled = false;
                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;

                    Lucy.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
                    Lucy.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                    Lucy.currentState = HalloweenGhostChaser.ChaseState.Chasing;
                    Lucy.targetPlayer = null;
                }
            }

            public static void MoveLucyGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        EnsureLucySummoned();
                        if (Lucy != null && OwnsGhost(Lucy.GetView))
                            Lucy.transform.position = NewPointer.transform.position + Vector3.up;
                    }
                }
            }

            public static void FastLucy()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                    hgc.currentSpeed = 10f;

            }

            public static void SlowLucy()
            {
                HalloweenGhostChaser hgc = Lucy;
                if (hgc != null && OwnsGhost(hgc.GetView))
                    hgc.currentSpeed = 1f;

            }

            public static void SpawnLurker()
            {
                if (Lurker != null && OwnsGhost(Lurker.GetView))
                    Lurker.currentState = LurkerGhost.ghostState.patrol;

            }

            public static void MoveLurkerGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (Lurker != null && OwnsGhost(Lurker.GetView))
                            Lurker.transform.position = NewPointer.transform.position + Vector3.up;

                    }
                }
            }

            public static void DespawnLurker()
            {
                if (Lurker != null && OwnsGhost(Lurker.GetView))
                {
                    Lurker.currentState = LurkerGhost.ghostState.patrol;
                }

            }

            public static void LurkerAttack(NetPlayer player)
            {
                if (Lurker != null && OwnsGhost(Lurker.GetView))
                {
                    if (Lurker.targetPlayer != player)
                    {
                        Lurker.ChangeState(LurkerGhost.ghostState.patrol);
                        SendSerialize(Lurker.GetView);
                    }

                    Lurker.currentState = LurkerGhost.ghostState.possess;
                    Lurker.targetPlayer = player;
                }

            }

            public static void LurkerAttackGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        LurkerAttack(lockTarget.GetPlayer());

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void LurkerAttackAll()
            {
                if (SerializePatch.OverrideSerialization != null)
                {
                    SerializePatch.OverrideSerialization = () => {
                        MassSerialize(true, new[] { Lurker.GetView });
                        return false;
                    };
                }

                if (Lurker != null && OwnsGhost(Lurker.GetView))
                {
                    if (Lurker.currentState != LurkerGhost.ghostState.possess)
                    {
                        foreach (NetPlayer player in NetworkSystem.Instance.PlayerListOthers)
                        {
                            Lurker.currentState = LurkerGhost.ghostState.possess;
                            Lurker.targetPlayer = player;
                            SendSerialize(Lurker.GetView, new RaiseEventOptions { TargetActors = new[] { player.ActorNumber } });
                        }
                    }
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            public static float lurkerDelay;
            public static void SpazLurker()
            {
                if (Lurker != null && OwnsGhost(Lurker.GetView))
                {
                    if (Time.time > lurkerDelay)
                    {
                        Lurker.currentState = Lurker.currentState == LurkerGhost.ghostState.charge ? LurkerGhost.ghostState.seek : LurkerGhost.ghostState.charge;
                        Lurker.targetPlayer = GetRandomPlayer(true);
                        lurkerDelay = Time.time + 0.1f;
                    }
                }

            }

            public static void BreakLurker()
            {
                if (Lurker != null && OwnsGhost(Lurker.GetView))
                {
                    Lurker.currentState = Lurker.currentState == LurkerGhost.ghostState.charge ? LurkerGhost.ghostState.possess : LurkerGhost.ghostState.charge;
                    Lurker.targetPlayer = GetRandomPlayer(true);

                    SendSerialize(Lurker.GetView);
                }

            }

            public static void AnnoyingLurker()
            {
                if (Lurker != null && OwnsGhost(Lurker.GetView))
                {
                    if (Time.time > lurkerDelay)
                    {
                        Lurker.currentState = Lurker.currentState == LurkerGhost.ghostState.possess ? LurkerGhost.ghostState.charge : LurkerGhost.ghostState.possess;
                        Lurker.targetPlayer = GetRandomPlayer(true);
                        lurkerDelay = Time.time + 0.1f;
                    }
                }

            }

            public static void BecomeLurker()
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                    return;
                }

                if (Lurker != null)
                {
                    VRRig.LocalRig.enabled = false;
                    VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;

                    Lurker.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
                    Lurker.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;

                    Lurker.currentState = LurkerGhost.ghostState.seek;
                    SerializePatch.OverrideSerialization = () => {
                        MassSerialize(true, new[] { GorillaTagger.Instance.myVRRig.GetView });

                        foreach (NetPlayer Player in NetworkSystem.Instance.PlayerListOthers)
                        {
                            Lurker.targetPlayer = Player;
                            SendSerialize(Lurker.GetView, new RaiseEventOptions { TargetActors = new[] { Player.ActorNumber } });
                        }

                        RPCProtection();

                        return false;
                    };
                }
            }

            public static void BetaSetVelocityPlayer(NetPlayer victim, Vector3 velocity)
            {
                if (velocity.sqrMagnitude > 20f)
                    velocity = Vector3.Normalize(velocity) * 20f;

                GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                {
                    GetNetworkViewFromVRRig(GetVRRigFromPlayer(victim)).SendRPC("GrabbedByPlayer", victim, true, false, false);
                    GetNetworkViewFromVRRig(GetVRRigFromPlayer(victim)).SendRPC("DroppedByPlayer", victim, velocity);
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");
            }

            public static void BetaSetVelocityTargetGroup(RpcTarget victim, Vector3 velocity)
            {
                if (velocity.sqrMagnitude > 20f)
                    velocity = Vector3.Normalize(velocity) * 20f;

                GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                {
                    switch (victim)
                    {
                        case RpcTarget.All:
                            {
                                foreach (VRRig rig in VRRigCache.ActiveRigs)
                                {
                                    GetNetworkViewFromVRRig(rig).SendRPC("GrabbedByPlayer", GetPlayerFromVRRig(rig), true, false, false);
                                    GetNetworkViewFromVRRig(rig).SendRPC("DroppedByPlayer", GetPlayerFromVRRig(rig), velocity);
                                }
                                break;
                            }
                        case RpcTarget.Others:
                            {
                                foreach (var rig in VRRigCache.ActiveRigs.Where(rig => !rig.isLocal))
                                {
                                    GetNetworkViewFromVRRig(rig).SendRPC("GrabbedByPlayer", GetPlayerFromVRRig(rig), true, false, false);
                                    GetNetworkViewFromVRRig(rig).SendRPC("DroppedByPlayer", GetPlayerFromVRRig(rig), velocity);
                                }

                                break;
                            }
                        case RpcTarget.MasterClient:
                            {
                                GetNetworkViewFromVRRig(GetVRRigFromPlayer(NetworkSystem.Instance.MasterClient)).SendRPC("GrabbedByPlayer", RpcTarget.Others, true, false, false);
                                GetNetworkViewFromVRRig(GetVRRigFromPlayer(NetworkSystem.Instance.MasterClient)).SendRPC("DroppedByPlayer", RpcTarget.Others, velocity);
                                break;
                            }
                    }
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");
            }

            private static float grabDelay;
            public static void GrabGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > grabDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                            if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                            {
                                GetNetworkViewFromVRRig(gunTarget).SendRPC("GrabbedByPlayer", RpcTarget.Others, true, false, false);
                                RPCProtection();
                            }
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");
                            grabDelay = Time.time + 0.1f;
                        }
                    }
                }
            }

            public static void GrabAll()
            {
                if (rightGrab && Time.time > grabDelay)
                {
                    grabDelay = Time.time + 0.1f;
                    GorillaGuardianManager guardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
                    if (guardianManager.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                    {
                        foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal))
                        {
                            GetNetworkViewFromVRRig(plr).SendRPC("GrabbedByPlayer", RpcTarget.Others, true, false, false);
                            RPCProtection();
                        }
                    }
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");
                }
            }

            private static float releaseDelay;
            public static void ReleaseGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > releaseDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                            if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                            {
                                GetNetworkViewFromVRRig(gunTarget).SendRPC("DroppedByPlayer", RpcTarget.Others, new Vector3(0f, 0f, 0f));
                                RPCProtection();
                            }
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");

                            releaseDelay = Time.time + 0.1f;
                        }
                    }
                }
            }

            public static void ReleaseAll()
            {
                if (rightTrigger > 0.5f && Time.time > releaseDelay)
                {
                    releaseDelay = Time.time + 0.1f;
                    GorillaGuardianManager guardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
                    if (guardianManager.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                    {
                        foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal))
                        {
                            GetNetworkViewFromVRRig(plr).SendRPC("DroppedByPlayer", RpcTarget.Others, new Vector3(0f, 0f, 0f));
                            RPCProtection();
                        }
                    }
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");
                }
            }

            private static float flingDelay;
            public static void FlingGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > flingDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            BetaSetVelocityPlayer(GetPlayerFromVRRig(gunTarget), new Vector3(0f, 19.9f, 0f));
                            RPCProtection();
                            flingDelay = Time.time + 0.1f;
                        }
                    }
                }
            }

            public static void FlingAll()
            {
                if (rightTrigger > 0.5f && Time.time > flingDelay)
                {
                    flingDelay = Time.time + 0.1f;

                    BetaSetVelocityTargetGroup(RpcTarget.Others, new Vector3(0f, 19.9f, 0f));
                    RPCProtection();
                }
            }

            public static void SpazPlayerGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > flingDelay)
                        {
                            BetaSetVelocityPlayer(GetPlayerFromVRRig(lockTarget), RandomVector3(50f));
                            RPCProtection();
                            flingDelay = Time.time + 0.1f;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SpazAllPlayers()
            {
                if (rightTrigger > 0.5f && Time.time > flingDelay)
                {
                    flingDelay = Time.time + 0.1f;
                    BetaSetVelocityTargetGroup(RpcTarget.Others, RandomVector3(50f));
                    RPCProtection();
                }
            }

            public static void BlockCrashGun() { }

            public static void BlockCrashAll() { }

            private static int archiveIncrement;
            public static int GetProjectileIncrement(Vector3 Position, Vector3 Velocity, float Scale)
            {
                try
                {
                    GameObject SlingshotProjectileGameObject = new GameObject("SlingshotProjectileHolder");
                    SlingshotProjectile SlingshotProjectile = SlingshotProjectileGameObject.AddComponent<SlingshotProjectile>();

                    int Data = ProjectileTracker.AddAndIncrementLocalProjectile(SlingshotProjectile, Velocity, Position, Scale);
                    archiveIncrement = Data;

                    Object.Destroy(SlingshotProjectileGameObject);
                    return Data;
                }
                catch
                {
                    LogManager.Log("Falling back to archiveIncrement");

                    archiveIncrement++;
                    return archiveIncrement;
                }
            }

            private static float timeSinceCallInvalidated;
            public static void DisableSnowballImpactEffect()
            {
                if (PhotonNetwork.InRoom && Time.time < snowballDelay + 0.15f && Time.time > timeSinceCallInvalidated)
                {
                    timeSinceCallInvalidated = Time.time + RoomSystem.callbackInstance.roomSettings.PlayerEffectLimiter.timeCooldown;

                    object[] playerEffectData = new object[6];
                    playerEffectData[0] = -1;
                    playerEffectData[1] = -1;

                    object[] sendEventData = new object[3];
                    sendEventData[0] = NetworkSystem.Instance.ServerTimestamp;
                    sendEventData[1] = (byte)6;
                    sendEventData[2] = playerEffectData;

                    PhotonNetwork.RaiseEvent(3, sendEventData, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendUnreliable);

                    RPCProtection();
                }
            }

            public static int snowballScale = 5;
            public static void ChangeSnowballScale(bool positive = true)
            {
                if (positive)
                    snowballScale++;
                else
                    snowballScale--;

                if (snowballScale > 5)
                    snowballScale = 0;

                if (snowballScale < 0)
                    snowballScale = 5;

                Buttons.GetIndex("Change Snowball Scale").overlapText = "Change Snowball Scale <color=grey>[</color><color=green>" + (snowballScale + 1) + "</color><color=grey>]</color>";
            }

            public static int snowballMultiplicationFactor = 1;
            public static void ChangeSnowballMultiplicationFactor(bool positive = true)
            {
                if (positive)
                    snowballMultiplicationFactor++;
                else
                    snowballMultiplicationFactor--;

                if (snowballMultiplicationFactor > 5)
                    snowballMultiplicationFactor = 1;

                if (snowballMultiplicationFactor < 1)
                    snowballMultiplicationFactor = 5;

                Buttons.GetIndex("Change Snowball Multiplication Factor").overlapText = "Change Snowball Multiplication Factor <color=grey>[</color><color=green>" + snowballMultiplicationFactor + "</color><color=grey>]</color>";
            }

            public static float _snowballSpawnDelay = 0.1f;
            public static float SnowballSpawnDelay
            {
                get { return _snowballSpawnDelay * snowballMultiplicationFactor; }
                set { _snowballSpawnDelay = value; }
            }

            public static Coroutine DisableCoroutine;
            public static IEnumerator DisableSnowball(bool rigDisabled)
            {
                yield return new WaitForSeconds(0.3f);

                DistancePatch.enabled = false;

                if (rigDisabled && VRRig.LocalRig != null)
                    VRRig.LocalRig.enabled = true;

                foreach (SnowballThrowable snowball in snowballDict?.Values ?? Enumerable.Empty<SnowballThrowable>())
                {
                    if (snowball == null)
                        continue;

                    try { snowball.SetSnowballActiveLocal(false); } catch { }
                }
            }

            public static IEnumerator InvisibleSnowball(Vector3 Pos, Vector3 Vel, int Mode, Player Target = null, int? customScale = null, bool ignoreMultiply = false)
            {
                if (!PhotonNetwork.InRoom || GorillaTagger.Instance == null || GorillaTagger.Instance.myVRRig == null || CoroutineManager.instance == null)
                    yield break;

                if (Mode == 2 && Target == null)
                    yield break;

                RaiseEventOptions options = null;
                switch (Mode)
                {
                    case 0:
                        options = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                        break;
                    case 1:
                        options = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
                        break;
                    case 2:
                        options = new RaiseEventOptions { TargetActors = new[] { Target.ActorNumber } };
                        break;
                }

                SnowballThrowable left = GetProjectile($"{Projectiles.SnowballName}LeftAnchor");
                SnowballThrowable right = GetProjectile($"{Projectiles.SnowballName}RightAnchor");

                if (left == null || right == null)
                    yield break;

                left.SetSnowballActiveLocal(true);
                right.SetSnowballActiveLocal(true);

                SendSerialize(GorillaTagger.Instance.myVRRig.reliableView, options);

                left.SetSnowballActiveLocal(false);
                right.SetSnowballActiveLocal(false);

                RPCProtection();

                yield return null;
                yield return null;

                InvisibleSnowballs = false;
                BetaSpawnSnowball(Pos, Vel, Mode, Target, customScale, ignoreMultiply);
                InvisibleSnowballs = true;

                foreach (SnowballThrowable snowball in snowballDict?.Values ?? Enumerable.Empty<SnowballThrowable>())
                {
                    if (snowball == null)
                        continue;

                    try { snowball.SetSnowballActiveLocal(false); } catch { }
                }

                SendSerialize(GorillaTagger.Instance.myVRRig.reliableView, options);
                RPCProtection();
            }

            public static bool SnowballHandIndex;
            public static bool NoTeleportSnowballs;
            public static bool InvisibleSnowballs;

            public static void BetaSpawnSnowball(Vector3 Pos, Vector3 Vel, int Mode, Player Target = null, int? customScale = null, bool ignoreMultiply = false)
            {
                if (InvisibleSnowballs)
                {
                    CoroutineManager.instance.StartCoroutine(InvisibleSnowball(Pos, Vel, Mode, Target, customScale, ignoreMultiply));
                    return;
                }

                try
                {
                    if (!PhotonNetwork.InRoom || GorillaTagger.Instance == null || GorillaTagger.Instance.bodyCollider == null || GorillaTagger.Instance.myVRRig == null)
                        return;

                    if (Mode == 2 && Target == null)
                        return;

                    if (CoroutineManager.instance == null)
                        return;

                    RaiseEventOptions options = null;
                    switch (Mode)
                    {
                        case 0:
                            options = new RaiseEventOptions { Receivers = ReceiverGroup.All };
                            break;
                        case 1:
                            options = new RaiseEventOptions { Receivers = ReceiverGroup.Others };
                            break;
                        case 2:
                            options = new RaiseEventOptions { TargetActors = new[] { Target.ActorNumber } };
                            break;
                    }

                    Vector3 archivePosition = VRRig.LocalRig != null ? VRRig.LocalRig.transform.position : Vector3.zero;
                    bool isTooFar = VRRig.LocalRig != null && Vector3.Distance(Pos, GorillaTagger.Instance.bodyCollider.transform.position) > 3.9f;
                    if (isTooFar)
                    {
                        if (!NoTeleportSnowballs)
                            VRRig.LocalRig.enabled = false;
                        VRRig.LocalRig.transform.position = Pos + new Vector3(0f, Vel.y > 0f ? -3f : 3f, 0f);
                    }

                    if (NoTeleportSnowballs && isTooFar)
                    {
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, options, -10);
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, options);
                    }

                    for (int i = 0; i < (ignoreMultiply ? 1 : snowballMultiplicationFactor); i++)
                    {
                        SnowballHandIndex = !SnowballHandIndex;
                        Vel = Vel.ClampMagnitudeSafe(50f);

                        GrowingSnowballThrowable GrowingSnowball = GetProjectile($"{Projectiles.SnowballName}{(SnowballHandIndex ? "Right" : "Left")}Anchor") as GrowingSnowballThrowable;
                        if (GrowingSnowball == null || GrowingSnowball.changeSizeEvent == null || GrowingSnowball.snowballThrowEvent == null)
                            return;

                        DistancePatch.enabled = true;

                        if (DisableCoroutine != null)
                            CoroutineManager.instance.StopCoroutine(DisableCoroutine);

                        DisableCoroutine = CoroutineManager.instance.StartCoroutine(DisableSnowball(isTooFar && !NoTeleportSnowballs));

                        PhotonNetwork.RaiseEvent(176, new object[]
                        {
                        GrowingSnowball.changeSizeEvent._eventId,
                        customScale ?? snowballScale,
                        }, options, new SendOptions
                        {
                            Reliability = false
                        });

                        PhotonNetwork.RaiseEvent(176, new object[]
                        {
                        GrowingSnowball.snowballThrowEvent._eventId,
                        Pos,
                        Vel,
                        GetProjectileIncrement(Pos, Vel, snowballScale)
                        }, options, new SendOptions
                        {
                            Reliability = false
                        });

                        GrowingSnowballThrowable nextGrowingSnowball = GetProjectile($"{Projectiles.SnowballName}{(SnowballHandIndex ? "Left" : "Right")}Anchor") as GrowingSnowballThrowable;
                        if (nextGrowingSnowball != null)
                            nextGrowingSnowball.SetSnowballActiveLocal(true);
                    }

                    if (NoTeleportSnowballs && isTooFar && VRRig.LocalRig != null)
                    {
                        VRRig.LocalRig.transform.position = archivePosition;
                        SendSerialize(GorillaTagger.Instance.myVRRig.GetView, options);
                    }
                }
                catch (Exception e)
                {
                    LogManager.LogError($"Error in BetaSpawnSnowball: {e}");
                }

                RPCProtection();
            }

            public static void BetaSnowballImpact(Player Target)
            {
                object[] playerEffectData = new object[6];
                playerEffectData[0] = Target.ActorNumber;
                playerEffectData[1] = 0;

                object[] sendEventData = new object[3];
                sendEventData[0] = NetworkSystem.Instance.ServerTimestamp;
                sendEventData[1] = (byte)6;
                sendEventData[2] = playerEffectData;

                PhotonNetwork.RaiseEvent(3, sendEventData, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendUnreliable);
                RPCProtection();
            }

            private static float snowballDelay;
            public static void SnowballAirstrikeGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(NewPointer.transform.position + new Vector3(0f, 50f, 0f), Vector3.zero, 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            private static Vector3? snowballNukePosition;
            private static Vector3 snowballNukeVelocity;
            public static void SnowballNukeGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        snowballNukePosition ??= NewPointer.transform.position + (Vector3.up * 50f);
                        snowballNukePosition += Time.unscaledDeltaTime * Physics.gravity;
                        snowballNukeVelocity += Time.unscaledDeltaTime * Physics.gravity;

                        if (Time.time > snowballDelay)
                        {
                            BetaSpawnSnowball(snowballNukePosition.Value + RandomVector3(snowballNukeVelocity.magnitude * 0.25f).X_Z(), snowballNukeVelocity, 0);
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                }
                else
                {
                    snowballNukePosition = null;
                    snowballNukeVelocity = Vector3.zero;
                }
            }

            public static void SnowballRain()
            {
                if (rightTrigger > 0.5f)
                {
                    if (Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(VRRig.LocalRig.transform.position + new Vector3(Random.Range(-5f, 5f), 5f, Random.Range(-5f, 5f)), Vector3.zero, 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballHail()
            {
                if (rightTrigger > 0.5f)
                {
                    if (Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(VRRig.LocalRig.transform.position + new Vector3(Random.Range(-5f, 5f), 5f, Random.Range(-5f, 5f)), new Vector3(0f, -50f, 0f), 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballFountain()
            {
                if (rightTrigger > 0.5f)
                {
                    if (Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(VRRig.LocalRig.transform.position + Vector3.up, new Vector3(Random.Range(-15f, 15f), Random.Range(20f, 25f), Random.Range(-15f, 15f)), 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static GameObject FountainObject;
            public static void SnowballPositionalFountain()
            {
                if (rightGrab)
                {
                    if (FountainObject == null)
                    {
                        FountainObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Object.Destroy(FountainObject.GetComponent<SphereCollider>());
                        FountainObject.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    FountainObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                }
                if (FountainObject != null)
                {
                    if (rightTrigger > 0.5f)
                    {
                        if (Time.time > snowballDelay)
                        {
                            BetaSpawnSnowball(FountainObject.transform.position, new Vector3(Random.Range(-15f, 15f), Random.Range(20f, 25f), Random.Range(-15f, 15f)), 0);
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                    else
                        FountainObject.GetComponent<Renderer>().material.color = buttonColors[0].GetColor(0);
                }
            }

            public static void DisableSnowballPositionalFountain()
            {
                if (FountainObject != null)
                {
                    Object.Destroy(FountainObject);
                    FountainObject = null;
                }
            }

            public static void SnowballOrbit()
            {
                if (rightTrigger > 0.5f)
                {
                    if (Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(Time.frameCount / 30f), 2f, MathF.Sin(Time.frameCount / 30f)), new Vector3(0f, 50f, 0f), 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballAura()
            {
                if (rightTrigger > 0.5f)
                {
                    if (Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(GorillaTagger.Instance.headCollider.transform.position + RandomVector3(), RandomVector3() * 20f, 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballMushroom()
            {
                if (rightTrigger > 0.5f)
                {
                    if (Time.time > snowballDelay)
                    {
                        int count = 15;

                        snowballDelay = Time.time + SnowballSpawnDelay * count;
                        for (int i = 0; i < count; i++)
                        {
                            float rotation = i == 0 ? 0f : (360f / count * i);
                            BetaSpawnSnowball(GorillaTagger.Instance.headCollider.transform.position + Vector3.up, (Vector3.up * 15f) + (Quaternion.Euler(0f, rotation, 0f) * Vector3.forward).normalized * 2.5f, 0);
                        }
                    }
                }
            }

            public static void SnowballSpam()
            {
                if ((rightGrab || Mouse.current.leftButton.isPressed) && Time.time > snowballDelay)
                {
                    Vector3 startpos = GorillaTagger.Instance.rightHandTransform.position;
                    Vector3 charvel = GTPlayer.Instance.RigidbodyVelocity;

                    if (Buttons.GetIndex("Shoot Projectiles").enabled)
                    {
                        charvel = GTPlayer.Instance.RigidbodyVelocity + GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength;
                        if (Mouse.current.leftButton.isPressed)
                        {
                            Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                            Physics.Raycast(ray, out var hit, 512f, NoInvisLayerMask());
                            charvel = hit.point - GorillaTagger.Instance.rightHandTransform.transform.position;
                            charvel.Normalize();
                            charvel *= ShootStrength * 2f;
                        }
                    }

                    if (Buttons.GetIndex("Random Direction").enabled)
                        charvel = RandomVector3(100f);

                    if (Buttons.GetIndex("Above Players").enabled)
                    {
                        VRRig targetRig = GetTargetPlayer();
                        startpos = targetRig.transform.position + Vector3.up;
                    }

                    if (Buttons.GetIndex("Rain Projectiles").enabled)
                    {
                        startpos = GorillaTagger.Instance.headCollider.transform.position + new Vector3(Random.Range(-2f, 2f), 2f, Random.Range(-2f, 2f));
                        charvel = Vector3.zero;
                    }

                    if (Buttons.GetIndex("Projectile Aura").enabled)
                    {
                        float time = Time.frameCount;
                        startpos = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(time / 20), 2, MathF.Sin(time / 20));
                    }

                    if (Buttons.GetIndex("True Projectile Aura").enabled)
                    {
                        startpos = GorillaTagger.Instance.headCollider.transform.position + RandomVector3();
                        charvel = RandomVector3(10f);
                    }

                    if (Buttons.GetIndex("Projectile Fountain").enabled)
                    {
                        startpos = GorillaTagger.Instance.headCollider.transform.position + new Vector3(0, 1, 0);
                        charvel = new Vector3(Random.Range(-10, 10), 15, Random.Range(-10, 10));
                    }

                    if (Buttons.GetIndex("Include Hand Velocity").enabled)
                        charvel = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0);

                    BetaSpawnSnowball(startpos, charvel, 0);
                    snowballDelay = Time.time + SnowballSpawnDelay;
                }
            }

            public static void SnowballGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(NewPointer.transform.position + Vector3.up, new Vector3(0f, 30f, 0f), 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballMinigun()
            {
                if ((rightGrab || Mouse.current.leftButton.isPressed) && Time.time > snowballDelay)
                {
                    Vector3 velocity = GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength;
                    if (Mouse.current.leftButton.isPressed)
                    {
                        Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                        Physics.Raycast(ray, out var hit, 512f, NoInvisLayerMask());
                        velocity = hit.point - GorillaTagger.Instance.rightHandTransform.transform.position;
                        velocity.Normalize();
                        velocity *= ShootStrength * 2f;
                    }

                    BetaSpawnSnowball(GorillaTagger.Instance.rightHandTransform.position, velocity, 0);
                    snowballDelay = Time.time + SnowballSpawnDelay;
                }
            }

            public static void SnowballShotgun()
            {
                if ((rightGrab || Mouse.current.leftButton.isPressed) && Time.time > snowballDelay)
                {
                    Vector3 velocity = GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength;
                    if (Mouse.current.leftButton.isPressed)
                    {
                        Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                        Physics.Raycast(ray, out var hit, 512f, NoInvisLayerMask());
                        velocity = hit.point - GorillaTagger.Instance.rightHandTransform.transform.position;
                        velocity.Normalize();
                        velocity *= ShootStrength * 2f;
                    }

                    for (int i = 0; i < 5; i++)
                        BetaSpawnSnowball(GorillaTagger.Instance.rightHandTransform.position, velocity + RandomVector3(5f), 0);

                    snowballDelay = Time.time + (SnowballSpawnDelay * 5f);
                }
            }

            public static void SnowballWall()
            {
                if ((rightGrab || Mouse.current.leftButton.isPressed) && Time.time > snowballDelay)
                {
                    Vector3 velocity = GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength;
                    if (Mouse.current.leftButton.isPressed)
                    {
                        Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                        Physics.Raycast(ray, out var hit, 512f, NoInvisLayerMask());
                        velocity = hit.point - GorillaTagger.Instance.rightHandTransform.transform.position;
                        velocity.Normalize();
                        velocity *= ShootStrength * 2f;
                    }

                    for (int x = -2; x <= 2; x++)
                    {
                        for (int y = -2; y <= 2; y++)
                        {
                            var (_, _, up, _, right) = ControllerUtilities.GetTrueRightHand();
                            BetaSpawnSnowball(GorillaTagger.Instance.rightHandTransform.position + (right * (x * 0.666f)) + (up * (y * 0.666f)), velocity, 0);
                        }
                    }

                    snowballDelay = Time.time + (SnowballSpawnDelay * 25f);
                }
            }

            public static GameObject BombObject;
            public static void SnowballBomb()
            {
                if (rightGrab)
                {
                    if (BombObject == null)
                    {
                        BombObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Object.Destroy(BombObject.GetComponent<SphereCollider>());
                        BombObject.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    }
                    BombObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                }
                if (BombObject != null)
                {
                    if (rightPrimary)
                    {
                        if (Time.time > snowballDelay)
                        {
                            for (int i = 0; i < 10; i++)
                                BetaSpawnSnowball(BombObject.transform.position, RandomVector3(500f), 0);

                            snowballDelay = Time.time + (SnowballSpawnDelay * 10f);
                        }

                        Object.Destroy(BombObject);
                        BombObject = null;
                    }
                    else
                        BombObject.GetComponent<Renderer>().material.color = buttonColors[0].GetColor(0);
                }
            }

            private static float rpgDelay;
            private static bool rpgShot;

            public static void SnowballGrenade()
            {
                if (rightGrab && !rpgShot)
                {
                    rpgShot = true;

                    SnowballThrowable Throwable = GetProjectile("SnowballRightAnchor");
                    Throwable.SetSnowballActiveLocal(true);

                    Color targetColor = new Color(0f, 0.6f, 0f, 1f);
                    VRRig.LocalRig.SetThrowableProjectileColor(true, targetColor);
                    Throwable.randomizeColor = true;
                    Throwable.ApplyColor(targetColor);
                }
            }

            public static void SnowballRPG()
            {
                if (rightGrab && Time.time > rpgDelay && Time.time > snowballDelay)
                {
                    rpgDelay = Time.time + 1f;
                    rpgShot = true;

                    BetaSpawnSnowball(GorillaTagger.Instance.rightHandTransform.position, GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength, 0);
                    snowballDelay = Time.time + SnowballSpawnDelay;
                }
            }

            public static void OnSnowballHit(SlingshotProjectile slingshotProjectile, Collision _)
            {
                if (rpgShot && slingshotProjectile.projectileOwner == NetworkSystem.Instance.LocalPlayer)
                {
                    rpgShot = false;
                    if (Time.time > snowballDelay)
                    {
                        for (int i = 0; i < 10; i++)
                            BetaSpawnSnowball(slingshotProjectile.transform.position + (Vector3.up * 0.3f), RandomVector3(500f), 0);

                        snowballDelay = Time.time + (SnowballSpawnDelay * 10f);
                    }
                }
            }

            public static void DisableBomb()
            {
                if (BombObject != null)
                {
                    Object.Destroy(BombObject);
                    BombObject = null;
                }
            }

            public static void GiveSnowballMinigun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null && Time.time > snowballDelay)
                    {
                        Vector3 velocity = lockTarget.rightHandTransform.transform.forward * ShootStrength;

                        BetaSpawnSnowball(lockTarget.rightHandTransform.transform.position, velocity, 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void SnowballParticleGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(NewPointer.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0f, 0f), 0);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballImpactEffectGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > snowballDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            snowballDelay = Time.time + SnowballSpawnDelay;
                            BetaSnowballImpact(NetPlayerToPlayer(GetPlayerFromVRRig(gunTarget)));
                        }
                    }
                }
            }

            public static void SnowballPunchMod()
            {
                if (Time.time > snowballDelay)
                {
                    foreach (VRRig rig in VRRigCache.ActiveRigs)
                    {
                        if (!rig.isLocal && (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, rig.headMesh.transform.position) < 0.25f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, rig.headMesh.transform.position) < 0.25f))
                        {
                            Vector3 targetDirection = GorillaTagger.Instance.headCollider.transform.position - rig.headMesh.transform.position;
                            BetaSpawnSnowball(GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(targetDirection.x, 0f, targetDirection.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(rig)));

                            if (Buttons.GetIndex("Graphic Punch Mod").enabled)
                                Projectiles.BetaFireProjectile("AppleLeftAnchor", rig.headMesh.transform.position, Vector3.down * 600f, new Color32(100, 0, 0, 255));

                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                }
            }

            private static readonly Dictionary<VRRig, float> boxingDelay = new Dictionary<VRRig, float> { };
            public static void SnowballBoxing()
            {
                foreach (VRRig rig1 in VRRigCache.ActiveRigs)
                {
                    if (Time.time < GetBoxingDelay(rig1))
                        continue;

                    foreach (VRRig rig2 in VRRigCache.ActiveRigs)
                    {
                        if (rig2 == rig1) continue;
                        if (Vector3.Distance(rig2.leftHandTransform.position, rig1.headMesh.transform.position) < 0.25f || Vector3.Distance(rig2.rightHandTransform.position, rig1.headMesh.transform.position) < 0.25f)
                        {
                            Vector3 targetDirection = rig2.headMesh.transform.position - rig1.headMesh.transform.position;
                            BetaSpawnSnowball(rig1.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(targetDirection.x, 0f, targetDirection.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), 2, rig1.GetPhotonPlayer());
                            SetBoxingDelay(rig1);
                        }
                    }
                }
            }

            public static void SnowballDash()
            {
                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (Time.time < GetBoxingDelay(rig))
                        return;

                    if (!rig.isOfflineVRRig && rig.rightThumb.calcT > 0.5f)
                    {
                        BetaSpawnSnowball(rig.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(-rig.headMesh.transform.forward.x, 0f, -rig.headMesh.transform.forward.z) * 1.5f, new Vector3(0f, -300f, 0f), 2, rig.GetPhotonPlayer());
                        SetBoxingDelay(rig);
                    }
                }
            }

            public static void SnowballHighJump()
            {
                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (Time.time < GetBoxingDelay(rig))
                        return;
                    Physics.Raycast(rig.bodyTransform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out var Ray, 512f, GTPlayer.Instance.locomotionEnabledLayers);

                    if (!rig.isOfflineVRRig && (Ray.distance > 0.12f && Ray.distance < 0.2f))
                    {
                        BetaSpawnSnowball(rig.headMesh.transform.position + new Vector3(0f, -0.7f, 0f), new Vector3(0f, -500f, 0f), 2, rig.GetPhotonPlayer());
                        SetBoxingDelay(rig);
                    }
                }
            }

            public static AudioClip KameStart;
            public static AudioClip KameStop;
            public static Guid KameSound;
            public static Coroutine KameStartCoroutine;

            public static void Enable_Kamehameha()
            {
                KameStart = LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Overpowered/Kamehameha/start.ogg", "Audio/Mods/Overpowered/Kamehameha/start.ogg");
                KameStop = LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Overpowered/Kamehameha/end.ogg", "Audio/Mods/Overpowered/Kamehameha/end.ogg");

            }

            public static void Kamehameha()
            {
                if (!PhotonNetwork.InRoom) return;
                bool attacking = leftGrab && rightGrab && leftTrigger > 0.5f && rightTrigger > 0.5f;
                switch (attacking)
                {
                    case true when KameStartCoroutine == null:
                        KameStartCoroutine = CoroutineManager.instance.StartCoroutine(StartKame());
                        break;
                    case false when KameStartCoroutine != null:
                        CoroutineManager.instance.StopCoroutine(KameStartCoroutine);
                        KameStartCoroutine = null;

                        CoroutineManager.instance.StartCoroutine(EndKame());
                        break;
                }
            }

            public static GameObject cursor;
            public static IEnumerator StartKame()
            {
                PlayKameSound(KameStart);
                yield return new WaitForSeconds(0.5f);

                GrowingSnowballThrowable leftSnowball = GetProjectile($"{Projectiles.SnowballName}LeftAnchor") as GrowingSnowballThrowable;
                GrowingSnowballThrowable rightSnowball = GetProjectile($"{Projectiles.SnowballName}RightAnchor") as GrowingSnowballThrowable;
                GrowingSnowballThrowable[] snowballs = { leftSnowball, rightSnowball };

                foreach (GrowingSnowballThrowable snowball in snowballs)
                    snowball.SetSnowballActiveLocal(true);

                float startTime = Time.time;

                while (true)
                {
                    try
                    {
                        if (cursor == null)
                        {
                            cursor = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                            cursor.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
                            cursor.GetComponent<Renderer>().material.color = Color.white;

                            Object.Destroy(cursor.GetComponent<Collider>());
                        }

                        Physics.Raycast(GorillaTagger.Instance.headCollider.transform.position, GorillaTagger.Instance.headCollider.transform.forward, out var RayPoint, 512f, GTPlayer.Instance.locomotionEnabledLayers);
                        cursor.transform.position = RayPoint.point == Vector3.zero ? (RayPoint.transform.position + (RayPoint.transform.forward * 20f)) : RayPoint.point;
                    }
                    catch { }

                    try
                    {
                        int sizeIndex = Mathf.Clamp((int)Mathf.Floor((Time.time - startTime) * 1.75f), 0, 5);

                        foreach (GrowingSnowballThrowable snowball in snowballs)
                        {
                            if (snowball.sizeLevel != sizeIndex)
                                snowball.SetSizeLevelAuthority(sizeIndex);
                        }

                        VRRig.LocalRig.SetThrowableProjectileColor(true, Color.white);
                        leftSnowball.randomizeColor = true;
                        leftSnowball.ApplyColor(Color.white);

                        VRRig.LocalRig.SetThrowableProjectileColor(false, Color.cyan);
                        rightSnowball.randomizeColor = true;
                        rightSnowball.ApplyColor(Color.cyan);
                    }
                    catch { }

                    Vector3 snowballPosition = GorillaTagger.Instance.leftHandTransform.position.Lerp(GorillaTagger.Instance.rightHandTransform.position, 0.5f);

                    foreach (Transform handTransform in new[] { GorillaTagger.Instance.leftHandTransform, GorillaTagger.Instance.rightHandTransform })
                    {
                        handTransform.position = snowballPosition;
                        handTransform.rotation = RandomQuaternion();
                    }

                    yield return null;
                }
            }

            public static IEnumerator EndKame()
            {
                PlayKameSound(KameStop);
                yield return new WaitForSeconds(0.5f);

                float startTime = Time.time;

                while (Time.time - startTime < 3f)
                {
                    if (cursor == null)
                    {
                        cursor = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        cursor.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
                        cursor.GetComponent<Renderer>().material.color = Color.white;

                        Object.Destroy(cursor.GetComponent<Collider>());
                    }

                    try
                    {
                        Physics.Raycast(GorillaTagger.Instance.headCollider.transform.position, GorillaTagger.Instance.headCollider.transform.forward, out var RayPoint, 512f, GTPlayer.Instance.locomotionEnabledLayers);
                        cursor.transform.position = RayPoint.point == Vector3.zero ? (RayPoint.transform.position + (RayPoint.transform.forward * 20f)) : RayPoint.point;
                    }
                    catch { }

                    Vector3 snowballPosition = GorillaTagger.Instance.leftHandTransform.position.Lerp(GorillaTagger.Instance.rightHandTransform.position, 0.5f);
                    Vector3 targetDirection = (cursor.transform.position - snowballPosition).normalized * 60f;

                    BetaSpawnSnowball(snowballPosition, targetDirection, 0);
                    yield return new WaitForSeconds(SnowballSpawnDelay);
                }

                Vector3 _ = GorillaTagger.Instance.leftHandTransform.position.Lerp(GorillaTagger.Instance.rightHandTransform.position, 0.5f);
                Vector3 __ = (cursor.transform.position - _).normalized * 30f;

                for (int i = 5; i >= 0; i--)
                {
                    BetaSpawnSnowball(_, __, 0, null, i);
                    yield return new WaitForSeconds(0.1f);
                }

                if (cursor != null)
                    Object.Destroy(cursor);
            }

            public static void PlayKameSound(AudioClip clip)
            {
                if (RecorderPatch.enabled)
                {
                    if (KameSound != Guid.Empty)
                    {
                        VoiceManager.Get().StopAudioClip(KameSound);
                        KameSound = Guid.Empty;
                    }
                    KameSound = VoiceManager.Get().AudioClip(clip);
                }
                else
                    Sound.PlayAudio(clip);
            }

            public static void Disable_Kamehameha()
            {
                VRRig.LocalRig.SetThrowableProjectileColor(false, Color.white);
                VRRig.LocalRig.SetThrowableProjectileColor(false, Color.white);
            }

            public static void SnowballSafetyBubble()
            {
                if (Time.time > snowballDelay)
                {
                    foreach (VRRig rig in VRRigCache.ActiveRigs)
                    {
                        if (!rig.isLocal)
                        {
                            if (Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, rig.transform.position) < 3f)
                            {
                                Vector3 targetDirection = GorillaTagger.Instance.headCollider.transform.position - rig.headMesh.transform.position;
                                BetaSpawnSnowball(GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(targetDirection.x, 0f, targetDirection.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(rig)));
                                snowballDelay = Time.time + SnowballSpawnDelay;
                                if (PhotonNetwork.InRoom)
                                {
                                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, 248, false, 999999f);
                                }
                                else
                                    VRRig.LocalRig.PlayHandTapLocal(248, false, 999999f);
                            }
                        }
                    }
                }
            }

            public static void FlingPlayer(NetPlayer player)
            {
                if (Time.time > snowballDelay)
                {
                    BetaSpawnSnowball(GetVRRigFromPlayer(player).transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized / 1.7f, new Vector3(0f, -500f, 0f), 2, NetPlayerToPlayer(player));
                    snowballDelay = Time.time + SnowballSpawnDelay;
                }
            }

            public static void FlingPlayer(VRRig player) => FlingPlayer(GetPlayerFromVRRig(player));

            public static void SnowballFlingGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        FlingPlayer(lockTarget);

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SnowballLaunchGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > snowballDelay)
                        {
                            int count = 10;

                            snowballDelay = Time.time + SnowballSpawnDelay * count;
                            for (int i = 0; i < count; i++)
                            {
                                float rotation = i == 0 ? 0f : (360f / count * i);
                                BetaSpawnSnowball(lockTarget.transform.position + new Vector3(0f, 0.5f, 0f) + (Quaternion.Euler(0f, rotation, 0f) * Vector3.forward).normalized / 1.7f, new Vector3(0f, -500f, 0f), 2, lockTarget.GetPhotonPlayer());
                            }
                        }
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static readonly List<GameObject> flingZones = new List<GameObject>();
            public static void SnowballFlingZone()
            {
                if (rightGrab)
                {
                    bool isNearCheckpoint = false;
                    foreach (var checkpoint in flingZones.Where(checkpoint => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.5f))
                    {
                        isNearCheckpoint = true;
                        checkpoint.transform.position = GorillaTagger.Instance.rightHandTransform.transform.position;
                        break;
                    }

                    if (!isNearCheckpoint)
                    {
                        GameObject newCheckpoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        Object.Destroy(newCheckpoint.GetComponent<SphereCollider>());
                        newCheckpoint.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        newCheckpoint.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        newCheckpoint.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
                        newCheckpoint.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 0.3f);
                        flingZones.Add(newCheckpoint);
                    }
                }

                if (rightTrigger > 0.5f)
                {
                    foreach (var checkpoint in flingZones.ToList().Where(checkpoint => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.5f))
                    {
                        flingZones.Remove(checkpoint);
                        Object.Destroy(checkpoint);
                    }
                }

                if (Time.time > snowballDelay)
                {
                    int flingCount = 0;
                    foreach (VRRig rig in VRRigCache.ActiveRigs.Where(rig => !rig.IsLocal()))
                    {
                        foreach (var checkpoint in flingZones)
                        {
                            if (Vector3.Distance(rig.transform.position, checkpoint.transform.position) < 0.5f || Vector3.Distance(rig.leftHandTransform.position, checkpoint.transform.position) < 0.5f || Vector3.Distance(rig.rightHandTransform.position, checkpoint.transform.position) < 0.5f)
                            {
                                BetaSpawnSnowball(checkpoint.transform.position, new Vector3(0f, -500f, 0f), 2, rig.GetPhotonPlayer());
                                flingCount++;
                            }
                        }
                    }

                    if (flingCount > 0)
                        snowballDelay = Time.time + SnowballSpawnDelay * flingCount;
                }
            }

            public static void DisableSnowballFlingZone()
            {
                foreach (GameObject checkpoint in flingZones)
                    Object.Destroy(checkpoint);

                flingZones.Clear();
            }

            public static void SnowballFlingAll()
            {
                if (rightTrigger > 0.5f)
                    FlingPlayer(GetTargetPlayer(SnowballSpawnDelay));
            }

            public static void SnowballFlingVerticalGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > snowballDelay)
                        {
                            BetaSpawnSnowball(lockTarget.headMesh.transform.position + new Vector3(0f, -0.7f, 0f), new Vector3(0f, -500f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(lockTarget)));
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SnowballFlingVerticalAll()
            {
                if (rightTrigger > 0.5f && Time.time > snowballDelay)
                {
                    snowballDelay = Time.time + SnowballSpawnDelay;

                    Player plr = NetPlayerToPlayer(GetPlayerFromVRRig(GetTargetPlayer(SnowballSpawnDelay)));
                    BetaSpawnSnowball(GetVRRigFromPlayer(plr).transform.position + new Vector3(0f, -0.7f, 0f), new Vector3(0f, -500f, 0f), 2, plr);
                }
            }

            public static void SnowballFlingTowardsGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && Time.time > snowballDelay)
                    {
                        snowballDelay = Time.time + SnowballSpawnDelay;
                        Player plr = NetPlayerToPlayer(GetPlayerFromVRRig(GetTargetPlayer(0.5f)));
                        Vector3 targetDirection = (NewPointer.transform.position - GetVRRigFromPlayer(plr).headMesh.transform.position).normalized;
                        BetaSpawnSnowball(GetVRRigFromPlayer(plr).transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(-targetDirection.x, 0f, -targetDirection.z) / 1.7f, new Vector3(0f, -500f, 0f), 2, plr);
                    }
                }
            }

            public static void SnowballFlingAwayGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && Time.time > snowballDelay)
                    {
                        BetaSpawnSnowball(NewPointer.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, -500f, 0f), 1);
                        snowballDelay = Time.time + SnowballSpawnDelay;
                    }
                }
            }

            public static void SnowballFlingPlayerTowardsGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > snowballDelay)
                        {
                            Vector3 targetDirection = (lockTarget.headMesh.transform.position - GorillaTagger.Instance.headCollider.transform.position).normalized;
                            BetaSpawnSnowball(lockTarget.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(targetDirection.x, 0f, targetDirection.z) * 1.5f, new Vector3(0f, -100f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(lockTarget)));
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SnowballFlingPlayerAwayGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > snowballDelay)
                        {
                            Vector3 targetDirection = (GorillaTagger.Instance.headCollider.transform.position - lockTarget.headMesh.transform.position).normalized;
                            BetaSpawnSnowball(lockTarget.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(targetDirection.x, 0f, targetDirection.z) * 1.5f, new Vector3(0f, -100f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(lockTarget)));
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SnowballPushGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > snowballDelay)
                        {
                            Vector3 targetDirection = GorillaTagger.Instance.headCollider.transform.position - lockTarget.headMesh.transform.position;
                            BetaSpawnSnowball(GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(targetDirection.x, 0f, targetDirection.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(lockTarget)));
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void SnowballStrongFlingGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > snowballDelay)
                        {
                            BetaSpawnSnowball(new Vector3(GorillaTagger.Instance.headCollider.transform.position.x, 1000f, GorillaTagger.Instance.headCollider.transform.position.z), new Vector3(0f, -9999f, 0f), 2, NetPlayerToPlayer(GetPlayerFromVRRig(lockTarget)));
                            snowballDelay = Time.time + SnowballSpawnDelay;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            private static float antiReportFlingDelay;
            public static void AntiReportFling()
            {
                if (Time.time > antiReportFlingDelay)
                {
                    Safety.AntiReport((vrrig, position) =>
                    {
                        NetPlayer reporter = GetPlayerFromVRRig(vrrig);
                        if (reporter == null) return;

                        antiReportFlingDelay = Time.time + 0.1f;
                        BetaSetVelocityPlayer(reporter, (vrrig.transform.position - position) * 50f);
                        NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + GetPlayerName(vrrig) + " attempted to report you, they have been flung.");
                    });
                }
            }

            public static void AntiReportSnowballFling()
            {
                if (Time.time > snowballDelay)
                {
                    Safety.AntiReport((vrrig, position) =>
                    {
                        NetPlayer reporter = GetPlayerFromVRRig(vrrig);
                        if (reporter == null) return;

                        snowballDelay = Time.time + SnowballSpawnDelay;
                        BetaSpawnSnowball(position, new Vector3(0f, -500f, 0f), 2, NetPlayerToPlayer(reporter));
                        NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + GetPlayerName(vrrig) + " attempted to report you, they have been flung.");
                    });
                }
            }

            public static bool SpecialTargetRPC(PhotonView photonView, string method, RaiseEventOptions options, params object[] parameters)
            {
                if (photonView != null && parameters != null && !string.IsNullOrEmpty(method))
                {
                    Hashtable rpcData = new Hashtable
                {
                    { 0, photonView.ViewID },
                    { 2, PhotonNetwork.ServerTimestamp },
                    { 3, method },
                    { 4, parameters }
                };

                    if (photonView.Prefix > 0)
                        rpcData[1] = (short)photonView.Prefix;

                    if (PhotonNetwork.PhotonServerSettings.RpcList.Contains(method))
                        rpcData[5] = (byte)PhotonNetwork.PhotonServerSettings.RpcList.IndexOf(method);

                    if (options.Receivers == ReceiverGroup.All || (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber)))
                    {
                        if (options.Receivers == ReceiverGroup.All)
                            options.Receivers = ReceiverGroup.Others;

                        if (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber))
                            options.TargetActors = options.TargetActors.Where(id => id != NetworkSystem.Instance.LocalPlayer.ActorNumber).ToArray();

                        PhotonNetwork.ExecuteRpc(rpcData, PhotonNetwork.LocalPlayer);
                    }

                    else
                    {
                        PhotonNetwork.NetworkingClient.LoadBalancingPeer.OpRaiseEvent(200, rpcData, options, new SendOptions
                        {
                            Reliability = true,
                            DeliveryMode = DeliveryMode.ReliableUnsequenced,
                            Encrypt = false
                        });
                    }
                }
                return false;
            }

            public static bool SpecialTimeRPC(PhotonView photonView, int timeOffset, string method, RaiseEventOptions options, params object[] parameters)
            {
                if (photonView != null && parameters != null && !string.IsNullOrEmpty(method))
                {
                    Hashtable rpcData = new Hashtable
                {
                    { 0, photonView.ViewID },
                    { 2, PhotonNetwork.ServerTimestamp + timeOffset },
                    { 3, method },
                    { 4, parameters }
                };

                    if (photonView.Prefix > 0)
                        rpcData[1] = (short)photonView.Prefix;

                    if (PhotonNetwork.PhotonServerSettings.RpcList.Contains(method))
                        rpcData[5] = (byte)PhotonNetwork.PhotonServerSettings.RpcList.IndexOf(method);

                    if (options.Receivers == ReceiverGroup.All || (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber)))
                    {
                        if (options.Receivers == ReceiverGroup.All)
                            options.Receivers = ReceiverGroup.Others;

                        if (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber))
                            options.TargetActors = options.TargetActors.Where(id => id != NetworkSystem.Instance.LocalPlayer.ActorNumber).ToArray();

                        PhotonNetwork.ExecuteRpc(rpcData, PhotonNetwork.LocalPlayer);
                    }

                    else
                    {
                        PhotonNetwork.NetworkingClient.LoadBalancingPeer.OpRaiseEvent(200, rpcData, options, new SendOptions
                        {
                            Reliability = true,
                            DeliveryMode = DeliveryMode.ReliableUnsequenced,
                            Encrypt = false
                        });
                    }
                }
                return false;
            }

            public static void PhysicalFreezeGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > flingDelay)
                        {
                            BetaSetVelocityPlayer(GetPlayerFromVRRig(lockTarget), Vector3.zero);
                            RPCProtection();
                            flingDelay = Time.time + 0.1f;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void PhysicalFreezeAll()
            {
                if (rightTrigger > 0.5f && Time.time > flingDelay)
                {
                    flingDelay = Time.time + 0.1f;
                    BetaSetVelocityTargetGroup(RpcTarget.Others, Vector3.zero);
                    RPCProtection();
                }
            }

            public static void BringPlayer(NetPlayer player)
            {
                if (Time.time > flingDelay)
                {
                    BetaSetVelocityPlayer(player, (GorillaTagger.Instance.bodyCollider.transform.position - GetVRRigFromPlayer(player).transform.position).normalized * 20f);
                    RPCProtection();
                    flingDelay = Time.time + 0.1f;
                }
            }

            public static void BringPlayerGun(NetPlayer player)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (Time.time > flingDelay)
                        {
                            BetaSetVelocityPlayer(player, Vector3.Normalize(NewPointer.transform.position - GetVRRigFromPlayer(player).transform.position) * 50f);
                            RPCProtection();
                            flingDelay = Time.time + 0.2f;
                        }
                    }
                }
            }

            public static void BringGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > flingDelay)
                        {
                            BetaSetVelocityPlayer(GetPlayerFromVRRig(lockTarget), (GorillaTagger.Instance.bodyCollider.transform.position - lockTarget.transform.position).normalized * 20f);
                            RPCProtection();
                            flingDelay = Time.time + 0.1f;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BringAll()
            {
                if (rightTrigger > 0.5f && Time.time > flingDelay)
                {
                    flingDelay = Time.time + 0.2f;
                    foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal))
                    {
                        BetaSetVelocityPlayer(GetPlayerFromVRRig(plr), (GorillaTagger.Instance.bodyCollider.transform.position - plr.transform.position).normalized * 20f);
                        RPCProtection();
                    }
                }
            }

            public static void BringAwayGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > flingDelay)
                        {
                            BetaSetVelocityPlayer(GetPlayerFromVRRig(lockTarget), (lockTarget.transform.position - GorillaTagger.Instance.bodyCollider.transform.position).normalized * 20f);
                            RPCProtection();
                            flingDelay = Time.time + 0.1f;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BringAwayAll()
            {
                if (rightTrigger > 0.5f && Time.time > flingDelay)
                {
                    flingDelay = Time.time + 0.2f;
                    foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal))
                    {
                        BetaSetVelocityPlayer(GetPlayerFromVRRig(plr), (plr.transform.position - GorillaTagger.Instance.bodyCollider.transform.position).normalized * 20f);
                        RPCProtection();
                    }
                }
            }

            public static void OrbitAll()
            {
                float scale = 5f;
                if (rightTrigger > 0.5f && Time.time > flingDelay)
                {
                    flingDelay = Time.time + 0.2f;
                    int index = 0;

                    VRRig[] rigs = VRRigCache.ActiveRigs.Where(rig => !rig.isLocal).ToArray();
                    foreach (VRRig rig in rigs)
                    {
                        float offset = 360f / rigs.Length * index;
                        Vector3 targetPosition = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(offset + Time.time) * scale, 2, MathF.Sin(offset + Time.time) * scale);

                        BetaSetVelocityPlayer(GetPlayerFromVRRig(rig), (targetPosition - rig.transform.position) * 1f);
                        RPCProtection();
                        index++;
                    }
                }
            }

            private static float thingdeb;
            public static void GiveFlyGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (Time.time > thingdeb)
                        {
                            if (lockTarget.rightThumb.calcT > 0.5f)
                            {
                                BetaSetVelocityPlayer(GetPlayerFromVRRig(lockTarget), lockTarget.headMesh.transform.forward * Movement._flySpeed);
                                RPCProtection();
                            }
                            thingdeb = Time.time + 0.1f;
                        }
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void GiveFlyAll()
            {
                if (Time.time > thingdeb)
                {
                    thingdeb = Time.time + 0.1f;
                    foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal).Where(plr => plr.rightThumb.calcT > 0.5f))
                    {
                        BetaSetVelocityPlayer(GetPlayerFromVRRig(plr), plr.headMesh.transform.forward * Movement._flySpeed);
                        RPCProtection();
                    }
                }
            }

            public static void PunchMod()
            {
                if (Time.time > thingdeb)
                {
                    foreach (VRRig rig in VRRigCache.ActiveRigs)
                    {
                        bool leftHand = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, rig.headMesh.transform.position) < 0.25f;
                        bool rightHand = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, rig.headMesh.transform.position) < 0.25f;

                        if (!rig.isLocal && (leftHand || rightHand))
                        {
                            Vector3 vel = rightHand ? GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0) : GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0);

                            BetaSetVelocityPlayer(GetPlayerFromVRRig(rig), vel);
                            thingdeb = Time.time + 0.1f;

                            if (Buttons.GetIndex("Graphic Punch Mod").enabled)
                                Projectiles.BetaFireProjectile("AppleLeftAnchor", rig.headMesh.transform.position, Vector3.down * 600f, new Color32(100, 0, 0, 255));
                        }
                    }
                }
            }

            private static float GetBoxingDelay(VRRig rig) =>
                boxingDelay.GetValueOrDefault(rig, -1);

            private static void SetBoxingDelay(VRRig rig)
            {
                boxingDelay.Remove(rig);

                boxingDelay.Add(rig, SnowballSpawnDelay);
            }

            public static void Boxing()
            {
                foreach (VRRig rig1 in VRRigCache.ActiveRigs)
                {
                    if (Time.time < GetBoxingDelay(rig1))
                        continue;

                    foreach (var targetDirection in from rig2 in VRRigCache.ActiveRigs where rig2 != rig1 where Vector3.Distance(rig2.leftHandTransform.position, rig1.headMesh.transform.position) < 0.25f || Vector3.Distance(rig2.rightHandTransform.position, rig1.headMesh.transform.position) < 0.25f select (rig1.headMesh.transform.position - rig2.headMesh.transform.position) * 20f)
                    {
                        BetaSetVelocityPlayer(GetPlayerFromVRRig(rig1), targetDirection);
                        SetBoxingDelay(rig1);
                    }
                }
            }

            public static void BringAllGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (Time.time > flingDelay)
                        {
                            foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal))
                                BetaSetVelocityPlayer(GetPlayerFromVRRig(plr), Vector3.Normalize(NewPointer.transform.position - plr.transform.position) * 50f);

                            RPCProtection();
                            flingDelay = Time.time + 0.2f;
                        }
                    }
                }
            }

            public static void BringAwayAllGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (Time.time > flingDelay)
                        {
                            foreach (var plr in VRRigCache.ActiveRigs.Where(plr => !plr.isLocal))
                                BetaSetVelocityPlayer(GetPlayerFromVRRig(plr), Vector3.Normalize(plr.transform.position - NewPointer.transform.position) * 50f);

                            RPCProtection();
                            flingDelay = Time.time + 0.2f;
                        }
                    }
                }
            }

            public static void AntiStump() { }

            private static float slamDel;
            private static bool flip;
            public static void EffectSpamHands()
            {
                if (rightGrab)
                {
                    if (Time.time > slamDel)
                    {
                        GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                        if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                        {
                            GameMode.ActiveNetworkHandler.NetView.GetView.RPC(flip ? "ShowSlamEffect" : "ShowSlapEffects", RpcTarget.All, GorillaTagger.Instance.rightHandTransform.position, new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                            RPCProtection();
                            flip = !flip;
                        }
                        else
                            NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");

                        slamDel = Time.time + 0.05f;
                    }
                }
                if (leftGrab)
                {
                    if (Time.time > slamDel)
                    {
                        GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                        if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                        {
                            GameMode.ActiveNetworkHandler.NetView.GetView.RPC(flip ? "ShowSlamEffect" : "ShowSlapEffects", RpcTarget.All, GorillaTagger.Instance.leftHandTransform.position, new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                            RPCProtection();
                            flip = !flip;
                        }
                        else
                            NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");

                        slamDel = Time.time + 0.05f;
                    }
                }
            }

            public static void EffectSpamGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        GorillaGuardianManager gman = (GorillaGuardianManager)GorillaGameManager.instance;
                        if (Time.time > slamDel)
                        {
                            if (gman.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
                            {
                                GameMode.ActiveNetworkHandler.NetView.GetView.RPC(flip ? "ShowSlamEffect" : "ShowSlapEffects", RpcTarget.All, NewPointer.transform.position, new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                                RPCProtection();
                                flip = !flip;
                            }
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.");

                            slamDel = Time.time + 0.05f;
                        }

                    }
                }
            }


            private static float closeRoomDelay;
            public static void CloseRoom()
            {
                if (!PhotonNetwork.InRoom) return;
                if (Time.time < closeRoomDelay) return;

                closeRoomDelay = Time.time + 0.1f;

                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Close Room is no longer supported.");

                RPCProtection();
            }

            public static float zaWarudoNotificationDelay;

            public static Coroutine ZaWarudo_StartCoroutineVariable;
            public static Coroutine ZaWarudo_EndCoroutineVariable;

            public static AudioClip ZaWarudo_Start;
            public static AudioClip ZaWarudo_Stop;

            public static void ZaWarudo_enableMethod()
            {
                ZaWarudo_Start = LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Overpowered/Timestop/start.ogg", "Audio/Mods/Overpowered/Timestop/start.ogg");
                ZaWarudo_Stop = LoadSoundFromURL($"{PluginInfo.ServerResourcePath}/Audio/Mods/Overpowered/Timestop/end.ogg", "Audio/Mods/Overpowered/Timestop/end.ogg");
            }

            private static bool zaWarudoTrigger;
            public static void ZaWarudo()
            {
                if (!PhotonNetwork.InRoom) return;

                if (rightTrigger > 0.5f)
                {
                    if (Buttons.GetIndex("No Freeze Za Warudo").enabled)
                    {
                        if (!Buttons.GetIndex("No Freeze Za Warudo").enabled)
                            SerializePatch.OverrideSerialization = () => false;

                        if (!zaWarudoTrigger)
                        {
                            if (ZaWarudo_StartCoroutineVariable != null)
                            {
                                CoroutineManager.instance.StopCoroutine(ZaWarudo_StartCoroutineVariable);
                                ZaWarudo_StartCoroutineVariable = null;
                            }

                            if (ZaWarudo_EndCoroutineVariable != null)
                            {
                                CoroutineManager.instance.StopCoroutine(ZaWarudo_StartCoroutineVariable);
                                ZaWarudo_EndCoroutineVariable = null;
                            }

                            ZaWarudo_StartCoroutineVariable = CoroutineManager.instance.StartCoroutine(ZaWarudo_StartCoroutine());
                        }

                        zaWarudoTrigger = true;

                        Movement.LowGravity();

                        if (!Buttons.GetIndex("No Freeze Za Warudo").enabled)
                            FreezeServer();
                    }
                }
                else
                {
                    if (zaWarudoTrigger)
                    {
                        if (ZaWarudo_StartCoroutineVariable != null)
                        {
                            CoroutineManager.instance.StopCoroutine(ZaWarudo_StartCoroutineVariable);
                            ZaWarudo_StartCoroutineVariable = null;
                        }

                        if (ZaWarudo_EndCoroutineVariable != null)
                        {
                            CoroutineManager.instance.StopCoroutine(ZaWarudo_EndCoroutineVariable);
                            ZaWarudo_EndCoroutineVariable = null;
                        }

                        ZaWarudo_EndCoroutineVariable = CoroutineManager.instance.StartCoroutine(ZaWarudo_StopCoroutine());
                    }

                    SerializePatch.OverrideSerialization = null;
                    zaWarudoTrigger = false;
                }
            }

            public static IEnumerator ZaWarudo_StartCoroutine()
            {
                Sound.PlayAudio(ZaWarudo_Start);
                yield return new WaitForSeconds(2.4f);

                float endWhiteFadeTime = Time.time;
                Vector3 originPoint = GorillaTagger.Instance.bodyCollider.transform.position;

                while (Time.time < endWhiteFadeTime + 0.2f)
                {
                    float t = (Time.time - endWhiteFadeTime) / 0.2f;
                    Fun.HueShift(Color.Lerp(Color.clear, Color.white, t));

                    TeleportPlayer(originPoint + RandomVector3(t * 0.2f));

                    yield return null;
                }

                float purpleFadeTime = Time.time;

                while (Time.time < purpleFadeTime + 2f)
                {
                    float t = (Time.time - purpleFadeTime) / 2f;
                    Fun.HueShift(Color.Lerp(Color.white, new Color32(120, 47, 196, 100), t));

                    TeleportPlayer(originPoint + RandomVector3((1 - t) * 0.2f));

                    yield return null;
                }

                TeleportPlayer(originPoint);

                Fun.HueShift(new Color32(120, 47, 196, 100));

                ZaWarudo_StartCoroutineVariable = null;
            }

            public static IEnumerator ZaWarudo_StopCoroutine()
            {
                Sound.PlayAudio(ZaWarudo_Stop);
                yield return new WaitForSeconds(0.5f);

                float purpleFadeTime = Time.time;

                while (Time.time < purpleFadeTime + 1f)
                {
                    float t = Time.time - purpleFadeTime;
                    Fun.HueShift(Color.Lerp(new Color32(120, 47, 196, 100), new Color32(120, 47, 196, 0), t));

                    yield return null;
                }

                Fun.HueShift(Color.clear);

                ZaWarudo_EndCoroutineVariable = null;
            }

            public const int DefaultLagIndex = 4;
            public const int DefaultLagAmount = 3500;
            public const float DefaultLagDelay = 8.5f;

            public static readonly int[] lagPowers = { 40, 113, 425, 1000, DefaultLagAmount };
            public static readonly float[] lagDelays = { 0.1f, 0.25f, 1f, 3f, DefaultLagDelay };
            public static readonly string[] lagPowerNames = { "Light", "Heavy", "Spike", "Stutter", "Freeze" };
            public static readonly string[] lagTypeNames = { "Party", "Destroy" };

            public static int lagIndex = DefaultLagIndex;
            public static int lagAmount = DefaultLagAmount;
            public static float lagDelay = DefaultLagDelay;
            public static void ChangeLagPower(bool positive = true)
            {
                if (positive)
                    lagIndex++;
                else
                    lagIndex--;

                RefreshLagPower();
            }

            public static void RefreshLagPower()
            {
                lagIndex %= lagPowers.Length;
                if (lagIndex < 0)
                    lagIndex += lagPowers.Length;

                lagAmount = lagPowers[lagIndex];
                lagDelay = lagDelays[lagIndex];

                Buttons.GetIndex("Change Lag Power").overlapText = "Change Lag Power <color=grey>[</color><color=green>" + lagPowerNames[lagIndex] + "</color><color=grey>]</color>";
            }

            public static int lagTypeIndex = 1;
            public static void ChangeLagType(bool positive = true)
            {
                if (positive)
                    lagTypeIndex++;
                else
                    lagTypeIndex--;

                RefreshLagType();
            }

            public static void RefreshLagType()
            {
                lagTypeIndex %= lagTypeNames.Length;
                if (lagTypeIndex < 0)
                    lagTypeIndex += lagTypeNames.Length;

                Buttons.GetIndex("Change Lag Type").overlapText = "Change Lag Type <color=grey>[</color><color=green>" + lagTypeNames[lagTypeIndex] + "</color><color=grey>]</color>";
            }

            public static bool IsLagMethodRPC()
            {
                return lagTypeIndex switch
                {
                    0 => true,
                    1 => false,

                    _ => true
                };
            }

            private static float lagDebounce;
            public static void LagTarget(object target)
            {
                if (!PhotonNetwork.InRoom) return;

                if (Time.time < lagDebounce)
                    return;

                if (target is VRRig rig)
                    target = rig.GetPhotonPlayer();

                if (target is NetPlayer legacyNetPlayerTarget)
                    target = legacyNetPlayerTarget.GetPlayer();

                lagDebounce = Time.time + lagDelay;

                if (IsLagMethodRPC())
                {
                    PhotonView view = lagTypeIndex switch
                    {
                        1 => GorillaTagger.Instance.myVRRig.GetView,
                        _ => FriendshipGroupDetection.Instance.photonView
                    };
                    string rpcName = lagTypeIndex switch
                    {
                        _ => "AddPartyMembers"
                    };
                    object[] data = lagTypeIndex switch
                    {
                        _ => new object[] { "Infection", (short)12, null }
                    };

                    switch (target)
                    {
                        case RpcTarget rpcTarget:
                            for (int i = 0; i < lagAmount; i++)
                                view.RPC(rpcName, rpcTarget, data);

                            break;
                        case Player player:
                            for (int i = 0; i < lagAmount; i++)
                                view.RPC(rpcName, player, data);

                            break;
                        case int[] actorNumbers:
                            if (actorNumbers.Length == 0)
                                break;

                            for (int i = 0; i < lagAmount; i++)
                                SpecialTargetRPC(view, rpcName, new RaiseEventOptions { TargetActors = actorNumbers }, data);

                            break;
                    }
                }
                else
                {
                    object[] data = { -2147483647, 76, float.NaN };

                    SendOptions sendOptions = new SendOptions { Encrypt = true, Reliability = false, DeliveryMode = DeliveryMode.Unreliable };

                    RaiseEventOptions raiseEventOptions = new RaiseEventOptions { CachingOption = EventCaching.DoNotCache };

                    switch (target)
                    {
                        case RpcTarget rpcTarget:
                            raiseEventOptions.Receivers = rpcTarget == RpcTarget.All ? ReceiverGroup.All : (rpcTarget == RpcTarget.Others ? ReceiverGroup.Others : (rpcTarget == RpcTarget.MasterClient ? ReceiverGroup.MasterClient : ReceiverGroup.Others));
                            break;
                        case Player player:
                            raiseEventOptions.TargetActors = new[] { player.ActorNumber };
                            break;
                        case int[] actorNumbers:
                            raiseEventOptions.TargetActors = actorNumbers;
                            break;
                    }

                    for (int i = 0; i < lagAmount; i++)
                        PhotonNetwork.NetworkingClient.OpRaiseEvent(202, data, raiseEventOptions, sendOptions);
                }

                RPCProtection();
            }

            public static void LagGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        LagTarget(lockTarget.GetPlayer());

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void LagAll() =>
                LagTarget(RpcTarget.Others);

            public static void LagAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<int> nearbyPlayers = new List<int>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsTagged())
                        nearbyPlayers.Add(GetPlayerFromVRRig(vrrig).ActorNumber);
                    else if (nearbyPlayers.Contains(GetPlayerFromVRRig(vrrig).ActorNumber))
                        nearbyPlayers.Remove(GetPlayerFromVRRig(vrrig).ActorNumber);
                }

                if (nearbyPlayers.Count > 0)
                    LagTarget(nearbyPlayers);
            }

            public static void LagOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<int> touchedPlayers = new List<int>();

                foreach (VRRig rig in VRRigCache.ActiveRigs.Where(rig => !rig.IsLocal()))
                {
                    if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                        Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        touchedPlayers.Add(GetPlayerFromVRRig(rig).ActorNumber);
                }

                if (touchedPlayers.Count > 0)
                    LagTarget(touchedPlayers);
            }

            public static void MuteTarget(object target)
            {
                RaiseEventOptions raiseOptions = new RaiseEventOptions();

                if (target is ReceiverGroup group)
                    raiseOptions.Receivers = group;
                else if (target is int[] actors)
                    raiseOptions.TargetActors = actors;
                else if (target is RaiseEventOptions options)
                    raiseOptions = options;
                else
                    return;

                SendOptions sendOptions = new SendOptions
                {
                    Reliability = false,
                    Channel = 0
                };


                Dictionary<byte, object> voiceData = new Dictionary<byte, object>
            {
                { 1, 255 },
                { 2, 48000 },
                { 3, 2 },
                { 4, 20000 },
                { 5, 30000 },
                { 10, null },
                { 11, (byte)0 },
                { 12, Codec.AudioOpus }
            };

                object[] eventData =
                {
                (byte)0,
                (byte)1,
                new object[] { voiceData }
            };

                PhotonVoiceNetwork.Instance.Client.OpRaiseEvent(
                    202,
                    eventData,
                    raiseOptions,
                    sendOptions
                );
            }

            public static void ServerMuteAll()
            {
                for (int i = 0; i < 2; i++)
                    MuteTarget(ReceiverGroup.All);
            }

            public static void DeafenGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        for (int i = 0; i < 2; i++)
                            MuteTarget(new int[] { lockTarget.GetPlayer().ActorNumber });
                    }


                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void DeafenAll()
            {
                for (int i = 0; i < 2; i++)
                    MuteTarget(ReceiverGroup.Others);
            }

            public static void BarrelFlingGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        SendBarrelProjectile(lockTarget.transform.position, new Vector3(0f, 50f, 0f), Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { GetPlayerFromVRRig(lockTarget).ActorNumber } });

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            private static float barrelAllDelay;
            public static void BarrelFlingAll()
            {
                SerializePatch.OverrideSerialization = () => false;

                foreach (var TargetRig in VRRigCache.ActiveRigs.Where(TargetRig => !TargetRig.IsTagged()))
                {
                    SendBarrelProjectile(TargetRig.transform.position, new Vector3(0f, 50f, 0f), Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { GetPlayerFromVRRig(TargetRig).ActorNumber } });

                    if (Time.time > barrelAllDelay)
                        throwableProjectileTimeout = 0f;
                }

                if (Time.time > barrelAllDelay)
                    barrelAllDelay = Time.time + 0.3f;
            }

            public static void BarrelPunchMod()
            {
                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.isLocal && (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, rig.headMesh.transform.position) < 0.25f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, rig.headMesh.transform.position) < 0.25f))
                    {
                        Vector3 targetDirection = rig.headMesh.transform.position - GorillaTagger.Instance.headCollider.transform.position;
                        SendBarrelProjectile(rig.transform.position + (GorillaTagger.Instance.headCollider.transform.position - rig.headMesh.transform.position).normalized * 0.1f, targetDirection.normalized * 50f, Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { NetPlayerToPlayer(GetPlayerFromVRRig(rig)).ActorNumber } });

                        if (Buttons.GetIndex("Graphic Punch Mod").enabled)
                            Projectiles.BetaFireProjectile("AppleLeftAnchor", rig.headMesh.transform.position, Vector3.down * 600f, new Color32(100, 0, 0, 255));
                    }
                }
            }

            public static void BarrelCrashGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        SendBarrelProjectile(lockTarget.transform.position, new Vector3(0f, 5000f, 0f), Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { GetPlayerFromVRRig(lockTarget).ActorNumber } });

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void BarrelCrashAll()
            {
                SerializePatch.OverrideSerialization = () => false;

                foreach (var TargetRig in VRRigCache.ActiveRigs.Where(TargetRig => !TargetRig.IsTagged()))
                {
                    SendBarrelProjectile(TargetRig.transform.position, new Vector3(0f, 5000f, 0f), Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { GetPlayerFromVRRig(TargetRig).ActorNumber } });
                    if (Time.time > barrelAllDelay)
                        throwableProjectileTimeout = 0f;
                }

                if (Time.time > barrelAllDelay)
                    barrelAllDelay = Time.time + 0.3f;
            }

            public const int BarrelIndex = 618;
            public static void SendBarrelProjectile(Vector3 pos, Vector3 vel, Quaternion rot, RaiseEventOptions options = null, bool disableCooldown = false)
            {
                options ??= new RaiseEventOptions { Receivers = ReceiverGroup.All };

                int index = BarrelIndex;
                DistancePatch.enabled = true;

                if (Fun.DisableThrowableCoroutine != null)
                    CoroutineManager.instance.StopCoroutine(Fun.DisableThrowableCoroutine);

                Fun.DisableThrowableCoroutine = CoroutineManager.instance.StartCoroutine(Fun.DisableThrowable(index));
                TransferrableObject transferrableObject = VRRig.LocalRig.myBodyDockPositions.allObjects[index];

                if (!CosmeticsOwned.Contains(transferrableObject.gameObject.name))
                {
                    VRRig.LocalRig.enabled = false;
                    VRRig.LocalRig.transform.position = TryOnRoom.transform.position;
                }

                if (!transferrableObject.gameObject.activeSelf)
                {
                    VRRig.LocalRig.SetActiveTransferrableObjectIndex(1, index);
                    transferrableObject.gameObject.SetActive(true);
                }

                transferrableObject.storedZone = BodyDockPositions.DropPositions.RightArm;
                transferrableObject.currentState = TransferrableObject.PositionState.InRightHand;

                if (transferrableObject.gameObject.activeSelf && Time.time > throwableProjectileTimeout)
                {
                    if (!disableCooldown)
                        throwableProjectileTimeout = Time.time + 0.3f;

                    Vector3 archivePosition = VRRig.LocalRig.transform.position;

                    VRRig.LocalRig.transform.position = pos;
                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView, options, -50);
                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView, options);

                    vel = vel.ClampMagnitudeSafe(50f);

                    DeployableObject barrel = transferrableObject.GetComponent<DeployableObject>();

                    object[] data = {
                    barrel._deploySignal._signalID,
                    PhotonNetwork.ServerTimestamp,
                    BitPackUtils.PackWorldPosForNetwork(pos),
                    BitPackUtils.PackQuaternionForNetwork(rot),
                    BitPackUtils.PackWorldPosForNetwork(vel * 100f)
                };

                    PhotonNetwork.RaiseEvent(177, data, options, SendOptions.SendReliable);

                    VRRig.LocalRig.transform.position = archivePosition;
                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView, options);

                    RPCProtection();
                }
            }

            public static void BarrelKickGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        Vector3 targetDirection = new Vector3(-71.33718f, 101.4977f, -93.09029f) - lockTarget.headMesh.transform.position;
                        SendBarrelProjectile(lockTarget.transform.position + (lockTarget.headMesh.transform.position - new Vector3(-71.33718f, 101.4977f, -93.09029f)).normalized * 0.1f, targetDirection.normalized * 50f, Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { GetPlayerFromVRRig(lockTarget).ActorNumber } });
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            private static float throwableProjectileTimeout;
            public static void BarrelKickAll()
            {
                SerializePatch.OverrideSerialization = () => false;

                foreach (VRRig TargetRig in VRRigCache.ActiveRigs)
                {
                    if (TargetRig.IsTagged()) continue;

                    Vector3 targetDirection = new Vector3(-71.33718f, 101.4977f, -93.09029f) - TargetRig.headMesh.transform.position;
                    SendBarrelProjectile(TargetRig.transform.position + (TargetRig.headMesh.transform.position - new Vector3(-71.33718f, 101.4977f, -93.09029f)).normalized * 0.1f, targetDirection.normalized * 50f, Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { GetPlayerFromVRRig(TargetRig).ActorNumber } });

                    if (Time.time > barrelAllDelay)
                        throwableProjectileTimeout = 0f;
                }

                if (Time.time > barrelAllDelay)
                    barrelAllDelay = Time.time + 0.3f;
            }

            public static void BarrelFlingTowardsGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        SendBarrelProjectile(lockTarget.transform.position + (GorillaTagger.Instance.headCollider.transform.position - lockTarget.headMesh.transform.position).normalized * 0.1f, (GorillaTagger.Instance.bodyCollider.transform.position - lockTarget.transform.position).normalized * 5000f, Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { NetPlayerToPlayer(GetPlayerFromVRRig(lockTarget)).ActorNumber } });

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void BarrelFlingTowardsAll()
            {
                SerializePatch.OverrideSerialization = () => false;

                if (Time.time > throwableProjectileTimeout)
                {
                    throwableProjectileTimeout = Time.time + 0.31f;
                    foreach (var TargetRig in VRRigCache.ActiveRigs.Where(TargetRig => !TargetRig.IsTagged()))
                        SendBarrelProjectile(TargetRig.transform.position + (GorillaTagger.Instance.headCollider.transform.position - TargetRig.headMesh.transform.position).normalized * 0.1f, (GorillaTagger.Instance.bodyCollider.transform.position - TargetRig.transform.position).normalized * 5000f, Quaternion.identity, new RaiseEventOptions { TargetActors = new[] { NetPlayerToPlayer(GetPlayerFromVRRig(TargetRig)).ActorNumber } }, true);
                }
            }

            public static void CityKickGun() { }

            public static void CityKickAll() { }

            private static float notifyTime;
            public static bool IsModded(bool notify)
            {
                if (!PhotonNetwork.InRoom) return false;
                bool modded = NetworkSystem.Instance.GameModeString.Contains("MODDED_");
                if (!modded && notify && Time.time > notifyTime)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a modded gamemode. Use Utilla to create one, or join an already existing one.");
                    notifyTime = Time.time + 1;
                }
                return modded;
            }

            public static float del;

            public static void ModdedCrashGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        if (!IsModded(true)) return;
                        if (Time.time > del)
                        {
                            PhotonNetwork.SetMasterClient(lockTarget.GetPhotonPlayer());
                            PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
                            del = Time.time + 0.02f;
                        }
                        RPCProtection();
                    }

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void BetaNearbyFollowCommand(GorillaFriendCollider friendCollider, Player player)
            {
                PhotonNetworkController.Instance.FriendIDList.Add(player.UserId);

                object[] groupJoinSendData = new object[2];
                groupJoinSendData[0] = PhotonNetworkController.Instance.shuffler;
                groupJoinSendData[1] = PhotonNetworkController.Instance.keyStr;
                NetEventOptions netEventOptions = new NetEventOptions { TargetActors = new[] { player.ActorNumber } };

                if (friendCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId) && friendCollider.playerIDsCurrentlyTouching.Contains(player.UserId) && player != PhotonNetwork.LocalPlayer)
                    RoomSystem.SendEvent(4, groupJoinSendData, netEventOptions, false);
                else if (!friendCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId))
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in stump.");
            }

            public static IEnumerator StumpKickDelay(Action action, Action action2, float extraDelay = 0f, bool changeQueue = false)
            {
                PhotonNetworkController.Instance.FriendIDList.Clear();
                yield return new WaitForSeconds(extraDelay);

                bool joinedRoomPatchEnabled = JoinedRoomPatch.enabled;

                string queueArchive = GorillaComputer.instance.currentQueue;
                if (changeQueue)
                    GorillaComputer.instance.currentQueue = RandomString();

                action?.Invoke();
                yield return new WaitForSeconds(0.3f);
                action2?.Invoke();
                yield return new WaitForSeconds(1f);

                if (changeQueue)
                    GorillaComputer.instance.currentQueue = queueArchive;

                yield return new WaitForSeconds(30f);

                JoinedRoomPatch.enabled = joinedRoomPatchEnabled;
            }

            public static bool kickToPublic;
            public static bool rejoinOnKick;
            public static string specificRoom;
            public static void CreateKickRoom()
            {
                if (rejoinOnKick)
                {
                    Important.BroadcastRoom(specificRoom ?? RandomString(), true, PhotonNetworkController.Instance.keyToFollow, PhotonNetworkController.Instance.shuffler);
                    Important.Reconnect();

                    return;
                }

                Important.CreateRoom(specificRoom ?? RandomString(), kickToPublic, JoinType.JoinWithNearby);
            }

            public static void CreateRoom(string name, string Mode,
                                          bool isPub = false,
                                          byte size = 0,
                                          JoinType type = JoinType.Solo)
            {
                // The original only prefixes "@" when the caller did not
                // already do so; the exact predicate is size <= 10 || !name
                // .StartsWith("@").
                if (size <= 10 || !name.StartsWith("@"))
                    name = "@" + name;

                var trigger = PhotonNetworkController.Instance.currentJoinTrigger;

                var cfg = new RoomConfig
                {
                    createIfMissing = true,
                    isJoinable = true,
                    isPublic = isPub,
                    MaxPlayers = size == 0
                                        ? trigger.GetRoomSize(
                                              SubscriptionManager.IsLocalSubscribed())
                                        : size,
                    CustomProps = new Hashtable()
                };

                cfg.CustomProps.Add("platform", "OTHER");
                cfg.CustomProps.Add("gameMode",
                    $"MODDED_private;" +
                    $"{GorillaComputer.instance.currentQueue.ToUpper()};" +
                    $"{Mode};;");
                cfg.CustomProps.Add("language",
                    System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName
                          .ToUpperInvariant());
                cfg.CustomProps.Add("fan_club", "false");
                cfg.CustomProps.Add("queueName", GorillaComputer.instance.currentQueue);

                // Only Party joins get the friend ID list in this game version.
                if (type == JoinType.JoinWithParty || type == JoinType.ForceJoinWithParty)
                    cfg.SetFriendIDs(PhotonNetworkController.Instance.FriendIDList);

                PhotonNetworkController.Instance.currentJoinType = type;

                NetworkSystem.Instance.ConnectToRoom(name, cfg);
            }

            private static float kickDelay;
            public static void StumpKickGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > kickDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            NetPlayer player = GetPlayerFromVRRig(gunTarget);
                            kickDelay = Time.time + 0.5f;

                            if (!GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(player.UserId))
                            {
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> The player must be in stump.");
                                return;
                            }

                            if (!NetworkSystem.Instance.SessionIsPrivate)
                            {
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be in a private room.");
                                return;
                            }

                            CoroutineManager.instance.StartCoroutine(StumpKickDelay(() =>
                            {
                                PhotonNetworkController.Instance.shuffler = Random.Range(0, 99).ToString().PadLeft(2, '0') + Random.Range(0, 99999999).ToString().PadLeft(8, '0');
                                PhotonNetworkController.Instance.keyStr = Random.Range(0, 99999999).ToString().PadLeft(8, '0');

                                BetaNearbyFollowCommand(GorillaComputer.instance.friendJoinCollider, NetPlayerToPlayer(player));
                                RPCProtection();
                            }, () =>
                            {
                                CreateKickRoom();
                            }));
                        }
                    }
                }
            }

            public static void StumpKickAll()
            {
                if (PhotonNetwork.InRoom)
                {
                    if (!NetworkSystem.Instance.SessionIsPrivate)
                    {
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be in a private room.");
                        return;
                    }

                    CoroutineManager.instance.StartCoroutine(StumpKickDelay(() =>
                    {
                        PhotonNetworkController.Instance.shuffler = Random.Range(0, 99).ToString().PadLeft(2, '0') + Random.Range(0, 99999999).ToString().PadLeft(8, '0');
                        PhotonNetworkController.Instance.keyStr = Random.Range(0, 99999999).ToString().PadLeft(8, '0');

                        foreach (VRRig rig in VRRigCache.ActiveRigs.Where(rig => !rig.IsLocal() && GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(rig.GetPlayer().UserId)))
                            BetaNearbyFollowCommand(GorillaComputer.instance.friendJoinCollider, NetPlayerToPlayer(GetPlayerFromVRRig(rig)));

                        RPCProtection();
                    }, () =>
                    {
                        CreateKickRoom();
                    }));
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a room.");
            }

            private static float elevatorKickDelay;
            public static void ElevatorKickGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && Time.time > elevatorKickDelay)
                        {
                            elevatorKickDelay = Time.time + 0.5f;

                            if (PhotonNetwork.IsMasterClient)
                                SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions { TargetActors = new[] { gunTarget.GetPlayer().ActorNumber } }, (int)GRElevatorManager._instance.currentLocation, 3, GRElevatorManager.LowestActorNumberInElevator());
                            else
                                GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, 3, (int)GRElevatorManager._instance.currentLocation);

                            RPCProtection();
                        }
                    }
                }
            }

            public static void ElevatorKickAll()
            {
                if (PhotonNetwork.IsMasterClient)
                    SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions { Receivers = ReceiverGroup.Others }, (int)GRElevatorManager._instance.currentLocation, 2, GRElevatorManager.LowestActorNumberInElevator());
                else
                    GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, 3, (int)GRElevatorManager._instance.currentLocation);
            }

            public static void ElevatorKickAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<VRRig> nearbyPlayers = new List<VRRig>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsLocal())
                        nearbyPlayers.Add(vrrig);
                    else if (nearbyPlayers.Contains(vrrig))
                        nearbyPlayers.Remove(vrrig);
                }

                if (nearbyPlayers.Count > 0)
                {
                    foreach (VRRig nearbyPlayer in nearbyPlayers)
                    {
                        if (PhotonNetwork.IsMasterClient)
                            SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions { TargetActors = new[] { nearbyPlayer.GetPlayer().ActorNumber } }, (int)GRElevatorManager._instance.currentLocation, 3, GRElevatorManager.LowestActorNumberInElevator());
                        else
                            GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, 3, (int)GRElevatorManager._instance.currentLocation);

                        RPCProtection();
                    }
                }
            }

            public static void ElevatorKickOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<VRRig> touchedPlayers = new List<VRRig>();

                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.IsLocal())
                    {
                        if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                            Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        {
                            touchedPlayers.Add(rig);
                        }
                    }
                }

                if (touchedPlayers.Count > 0)
                {
                    foreach (VRRig rig in touchedPlayers)
                    {
                        if (PhotonNetwork.IsMasterClient)
                            SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions { TargetActors = new[] { rig.GetPlayer().ActorNumber } }, (int)GRElevatorManager._instance.currentLocation, 3, GRElevatorManager.LowestActorNumberInElevator());
                        else
                            GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, 3, (int)GRElevatorManager._instance.currentLocation);

                        RPCProtection();
                    }
                }
            }

            public static Coroutine kickCoroutine;
            public static IEnumerator KickMasterClient() { yield break; }

            public static IEnumerator KickAll() { yield break; }

            public static void KickGun()
            {
                if (NetworkSystem.Instance.InRoom)
                    VisualizeMasterClient();

                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null && lockTarget.GetPlayer().IsMasterClient && kickCoroutine == null)
                        kickCoroutine = CoroutineManager.instance.StartCoroutine(KickMasterClient());

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void CacheKickGun() { }

            public static void EnableCacheKickAll() { }

            public static void CacheKickAll() { }

            public static float lagMasterDelay;

            public static void LagMasterClient()
            {
                if (NetworkSystem.Instance.IsMasterClient || !NetworkSystem.Instance.InRoom)
                    return;

                if (Time.time > lagMasterDelay)
                {
                    int view = PhotonNetwork.AllocateViewID(0);
                    for (int i = 0; i < lagAmount; i++)
                    {
                        PhotonNetwork.NetworkingClient.OpRaiseEvent(202, new Hashtable
                    {
                        { 0, "GameMode" },
                        { 6, PhotonNetwork.ServerTimestamp },
                        { 7, view }
                    }, new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.MasterClient
                    }, SendOptions.SendReliable);
                    }
                    lagMasterDelay = Time.time + lagDelay;
                }
            }

            public static void LagMasterClientGun() { }

            public static void CreatePeerBase()
            {
                PhotonNetwork.NetworkingClient.LoadBalancingPeer.TransportProtocol = ConnectionProtocol.Tcp;
                PhotonNetwork.NetworkingClient.LoadBalancingPeer.peerBase = new TPeer()
                {
                    DoFraming = true,
                    photonPeer = PhotonNetwork.NetworkingClient.LoadBalancingPeer,
                    usedTransportProtocol = ConnectionProtocol.Tcp
                };
            }

            public static void UnloadPeerBase()
            {
                PhotonNetwork.NetworkingClient.LoadBalancingPeer.TransportProtocol = ConnectionProtocol.Udp;
                PhotonNetwork.NetworkingClient.LoadBalancingPeer.peerBase = new EnetPeer
                {
                    photonPeer = PhotonNetwork.NetworkingClient.LoadBalancingPeer,
                    usedTransportProtocol = ConnectionProtocol.Udp
                };
                NetworkSystem.Instance.ReturnToSinglePlayer();
            }

            public static void BetaShuttleFollowCommand(Player player)
            {
                PhotonNetworkController.Instance.FriendIDList.Add(player.UserId);

                object[] groupJoinSendData = new object[2];
                groupJoinSendData[0] = PhotonNetworkController.Instance.shuffler;
                groupJoinSendData[1] = PhotonNetworkController.Instance.keyStr;
                NetEventOptions netEventOptions = new NetEventOptions { TargetActors = new[] { player.ActorNumber } };

                RoomSystem.SendEvent(11, groupJoinSendData, netEventOptions, false);
            }

            private static float greyZoneDelay;
            public static void ActivateGreyZoneGun(bool status, bool zeroGravity = false)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && Time.time > greyZoneDelay)
                        {
                            greyZoneDelay = Time.time + 0.1f;
                            ActivateGreyZone(status, gunTarget.GetPhotonPlayer(), zeroGravity);
                        }
                    }
                }
            }

            private static Coroutine wipeOverride;
            public static IEnumerator ClearOverride()
            {
                yield return new WaitUntil(() => !PhotonNetwork.InRoom);
                SerializePatch.OverrideSerialization = null;

                wipeOverride = null;
            }

            public static void ActivateGreyZone(bool status, Player target, bool zeroGravity = false)
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                    return;
                }

                SerializePatch.OverrideSerialization ??= () =>
                {
                    MassSerialize(true, new[] { GreyZoneManager.Instance.photonView });
                    return false;
                };

                wipeOverride ??= CoroutineManager.instance.StartCoroutine(ClearOverride());

                GreyZoneManager.Instance.greyZoneActive = status;
                GreyZoneManager.Instance.photonConnectedDuringActivation = PhotonNetwork.InRoom;
                GreyZoneManager.Instance.greyZoneActivationTime = (GreyZoneManager.Instance.photonConnectedDuringActivation ? PhotonNetwork.Time : ((double)Time.time));

                if (zeroGravity)
                    GreyZoneManager.Instance.gravityFactorOptionSelection = int.MaxValue;

                SendSerialize(GreyZoneManager.Instance.photonView, new RaiseEventOptions { TargetActors = new[] { target.ActorNumber } });
            }

            public static void ActivateGreyZone(bool status, bool zeroGravity = false)
            {
                if (NetworkSystem.Instance.InRoom)
                {
                    if (!NetworkSystem.Instance.IsMasterClient)
                    {
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        return;
                    }

                    if (status)
                    {
                        if (zeroGravity)
                            GreyZoneManager.Instance.gravityFactorOptionSelection = int.MaxValue;
                        else
                            GreyZoneManager.Instance.gravityFactorOptionSelection = 0;

                        GreyZoneManager.Instance.ActivateGreyZoneAuthority();
                    }

                    else if (!status)
                        GreyZoneManager.Instance.DeactivateGreyZoneAuthority();
                }
            }

            public static float spazGreyDelay;
            public static bool greyState;
            public static void SpazGreyZoneGun()
            {
                if (Time.time > spazGreyDelay)
                {
                    greyState = !greyState;
                    spazGreyDelay = Time.time + 0.1f;
                }

                ActivateGreyZoneGun(greyState);
            }

            public static void SpazGreyZone()
            {
                if (Time.time > spazGreyDelay)
                {
                    greyState = !greyState;
                    ActivateGreyZone(greyState);
                    spazGreyDelay = Time.time + 0.1f;
                }
            }

            public static void KickAllInParty()
            {
                if (FriendshipGroupDetection.Instance.IsInParty)
                {
                    partyLastCode = PhotonNetwork.CurrentRoom.Name;
                    waitForPlayerJoin = false;
                    PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(Important.RandomRoomName(), JoinType.ForceJoinWithParty);
                    partyTime = Time.time + 0.25f;
                    partyKickReconnecting = false;
                    amountPartying = FriendshipGroupDetection.Instance.myPartyMemberIDs.Count - 1;
                    NotificationManager.SendNotification("<color=grey>[</color><color=purple>PARTY</color><color=grey>]</color> Kicking " + amountPartying + " party members, please be patient..");
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a party.");
            }

            public static void BanAllInParty()
            {
                if (FriendshipGroupDetection.Instance.IsInParty)
                {
                    partyLastCode = PhotonNetwork.CurrentRoom.Name;
                    waitForPlayerJoin = true;
                    PhotonNetworkController.Instance.AttemptToJoinSpecificRoom("KKK", JoinType.ForceJoinWithParty);
                    partyTime = Time.time + 0.25f;
                    partyKickReconnecting = false;
                    amountPartying = FriendshipGroupDetection.Instance.myPartyMemberIDs.Count - 1;
                    NotificationManager.SendNotification("<color=grey>[</color><color=purple>PARTY</color><color=grey>]</color> Banning " + amountPartying + " party members, please be patient..");
                }
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a party.");
            }

            public static Coroutine partyKickDelayCoroutine;
            public static IEnumerator PartyKickDelay(bool ban)
            {
                yield return new WaitForSeconds(0.25f);

                if (ban)
                    BanAllInParty();
                else
                    KickAllInParty();

                Coroutine thisCoroutine = partyKickDelayCoroutine;
                partyKickDelayCoroutine = null;

                CoroutineManager.instance.StopCoroutine(thisCoroutine);
            }

            public static bool previousInParty;
            public static void AutoPartyKick()
            {
                if (FriendshipGroupDetection.Instance.IsInParty && !previousInParty)
                    partyKickDelayCoroutine ??= CoroutineManager.instance.StartCoroutine(PartyKickDelay(false));

                previousInParty = FriendshipGroupDetection.Instance.IsInParty;
            }

            public static void AutoPartyBan()
            {
                if (FriendshipGroupDetection.Instance.IsInParty && !previousInParty)
                    partyKickDelayCoroutine ??= CoroutineManager.instance.StartCoroutine(PartyKickDelay(true));

                previousInParty = FriendshipGroupDetection.Instance.IsInParty;
            }

            private static float breakDelay;
            public static void PartyBreakNetworkTriggers()
            {
                if (FriendshipGroupDetection.Instance.IsInParty && Time.time > breakDelay)
                {
                    breakDelay = Time.time + 1f;
                    FriendshipGroupDetection.Instance.photonView.RPC("PartyMemberIsAboutToGroupJoin", RpcTarget.All, Array.Empty<object>());
                }
            }

            public static bool legacyKickFreeze;

            private static bool _optimizeEvents;
            public static bool OptimizeEvents
            {
                get => _optimizeEvents;
                set
                {
                    if (_optimizeEvents != value)
                    {
                        _optimizeEvents = value;
                        if (_optimizeEvents)
                        {
                            if (legacyKickFreeze)
                                SerializePatch.OverrideSerialization = () => false;
                            else
                            {
                                PhotonNetwork.SerializationRate = 2;
                                RPCFilter.FilteredRPCs["OnHandTapRPC"] = () => false;
                                RPCFilter.FilteredRPCs["RPC_UpdateCosmeticsWithTryonPacked"] = () => false;

                                SerializePatch.OverrideSerialization = () =>
                                {
                                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                                    return true;
                                };
                            }
                        }
                        else
                        {
                            if (SerializePatch.OverrideSerialization != null)
                                SerializePatch.OverrideSerialization = null;

                            PhotonNetwork.SerializationRate = 10;
                            RPCFilter.FilteredRPCs.Remove("OnHandTapRPC");
                            RPCFilter.FilteredRPCs.Remove("RPC_UpdateCosmeticsWithTryonPacked");
                        }
                    }
                }
            }

            public static void PartyKickGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                        OptimizeEvents = true;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            if (lockTarget == null && FriendshipGroupDetection.Instance.IsInMyGroup(gunTarget.GetPlayer().UserId))
                            {
                                for (int i = 0; i < 3970; i++)
                                    FriendshipGroupDetection.Instance.photonView.RPC("RequestPartyGameMode", gunTarget.GetPhotonPlayer(),
                                        new object[] { GameMode.gameModeKeyByName.Keys.ToArray()[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)] });

                                RPCProtection();
                            }

                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    OptimizeEvents = false;
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void PartyKickAll()
            {
                OptimizeEvents = true;

                if (Time.time > kickDelay)
                {
                    kickDelay = Time.time + 10f;
                    for (int i = 0; i < 3970; i++)
                        SpecialTargetRPC
                        (
                            FriendshipGroupDetection.Instance.photonView,
                            "RequestPartyGameMode",
                            new RaiseEventOptions
                            {
                                TargetActors =
                                NetworkSystem.Instance.PlayerListOthers
                                    .Where(plr => FriendshipGroupDetection.Instance.IsInMyGroup(plr.UserId))
                                    .Select(plr => plr.ActorNumber).ToArray()
                            },
                            new object[]
                            {
                            GameMode.gameModeKeyByName.Keys.ToArray()[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)]
                            }
                        );

                    RPCProtection();
                }
            }

            public static void PartyKickAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<VRRig> nearbyPlayers = new List<VRRig>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsLocal())
                        nearbyPlayers.Add(vrrig);
                    else if (nearbyPlayers.Contains(vrrig))
                        nearbyPlayers.Remove(vrrig);
                }

                if (nearbyPlayers.Count > 0)
                {
                    OptimizeEvents = true;
                    foreach (VRRig nearbyPlayer in nearbyPlayers)
                    {
                        for (int i = 0; i < 3950; i++)
                            FriendshipGroupDetection.Instance.photonView.RPC("RequestPartyGameMode", nearbyPlayer.GetPhotonPlayer(),
                                new object[] { GameMode.gameModeKeyByName.Keys.ToArray()[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)] });

                        RPCProtection();
                    }
                }
                else
                    OptimizeEvents = false;
            }

            public static void PartyKickOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<VRRig> touchedPlayers = new List<VRRig>();

                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.IsLocal())
                    {
                        if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                            Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        {
                            touchedPlayers.Add(rig);
                        }
                    }
                }

                if (touchedPlayers.Count > 0)
                {
                    OptimizeEvents = true;
                    foreach (VRRig rig in touchedPlayers)
                    {
                        for (int i = 0; i < 3950; i++)
                            FriendshipGroupDetection.Instance.photonView.RPC("RequestPartyGameMode", rig.GetPhotonPlayer(),
                                new object[] { GameMode.gameModeKeyByName.Keys.ToArray()[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)] });

                        RPCProtection();
                    }
                }
                else
                    OptimizeEvents = false;
            }

            private static float antiReportLagDelay;
            public static void AntiReportLag()
            {
                if (Time.time > antiReportLagDelay)
                {
                    List<int> actors = new List<int>();

                    Safety.AntiReport((vrrig, position) =>
                    {
                        NetPlayer reporter = GetPlayerFromVRRig(vrrig);
                        if (reporter == null) return;

                        antiReportLagDelay = Time.time + 0.1f;
                        actors.Add(reporter.ActorNumber);
                        NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + GetPlayerName(vrrig) + " attempted to report you, they are being lagged.");
                    });

                    if (actors.Count > 0)
                        LagTarget(actors);
                }
            }

            public static void SetRoomStatus(bool status)
            {
                Dictionary<byte, object> dictionary = new Dictionary<byte, object>
            {
                { 251, new Hashtable { { 253, status }, { 254, status }, { 255, status ? 0 : PhotonNetworkController.Instance.currentJoinTrigger.GetRoomSize(SubscriptionManager.IsLocalSubscribed()) } } },
                { 250, true },
                { 231, null }
            };

                PhotonNetwork.CurrentRoom.LoadBalancingClient.LoadBalancingPeer.SendOperation(
                    252,
                    dictionary,
                    SendOptions.SendReliable
                );
                GorillaScoreboardTotalUpdater.instance.UpdateActiveScoreboards();
            }

            public static void DestroyGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > destroyDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            DestroyPlayer(NetPlayerToPlayer(GetPlayerFromVRRig(gunTarget)));
                            destroyDelay = Time.time + 0.5f;
                        }
                    }
                }
            }

            public static void DestroyAll()
            {
                foreach (Player player in PhotonNetwork.PlayerListOthers)
                    DestroyPlayer(player);
            }

            public static void DestroyAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<VRRig> nearbyPlayers = new List<VRRig>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsLocal())
                        nearbyPlayers.Add(vrrig);
                    else if (nearbyPlayers.Contains(vrrig))
                        nearbyPlayers.Remove(vrrig);
                }

                if (nearbyPlayers.Count > 0)
                {
                    foreach (VRRig nearbyPlayer in nearbyPlayers)
                    {
                        DestroyPlayer(NetPlayerToPlayer(GetPlayerFromVRRig(nearbyPlayer)));
                    }
                }
            }

            public static void DestroyOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<VRRig> touchedPlayers = new List<VRRig>();

                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.IsLocal())
                    {
                        if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                            Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        {
                            touchedPlayers.Add(rig);
                        }
                    }
                }

                if (touchedPlayers.Count > 0)
                {
                    foreach (VRRig rig in touchedPlayers)
                    {
                        DestroyPlayer(NetPlayerToPlayer(GetPlayerFromVRRig(rig)));
                    }
                }
            }

            public static void DestroyPlayer(NetPlayer player) =>
                PhotonNetwork.OpRemoveCompleteCacheOfPlayer(player.ActorNumber);

            public static void TargetSpam()
            {
                if (NetworkSystem.Instance.IsMasterClient)
                {
                    foreach (HitTargetNetworkState hitTargetNetworkState in GetAllType<HitTargetNetworkState>())
                    {
                        hitTargetNetworkState.hitCooldownTime = 0;
                        hitTargetNetworkState.TargetHit(Vector3.zero, Vector3.zero);
                    }
                }
            }

            public static void InfectionToTag()
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                else
                {
                    GorillaTagManager gorillaTagManager = (GorillaTagManager)GorillaGameManager.instance;
                    gorillaTagManager.infectedModeThreshold = PhotonNetwork.CurrentRoom.MaxPlayers + 1;
                }
            }

            public static void TagToInfection()
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                else
                {
                    GorillaTagManager gorillaTagManager = (GorillaTagManager)GorillaGameManager.instance;
                    gorillaTagManager.infectedModeThreshold = 1;
                }
            }

            public static void FixThreshold()
            {
                GorillaTagManager gorillaTagManager = (GorillaTagManager)GorillaGameManager.instance;
                gorillaTagManager.infectedModeThreshold = 4;
            }

            private static float rockDebounce;
            public static void RockSelf()
            {
                if (PhotonNetwork.IsMasterClient)
                    AddRock(NetworkSystem.Instance.LocalPlayer);
                else
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
            }

            public static void RockGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && Time.time > rockDebounce)
                        {
                            rockDebounce = Time.time + 0.1f;
                            if (PhotonNetwork.IsMasterClient)
                                AddRock(GetPlayerFromVRRig(gunTarget));
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        }
                    }
                }
            }

            public static void RockAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<VRRig> nearbyPlayers = new List<VRRig>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsLocal())
                        nearbyPlayers.Add(vrrig);
                    else if (nearbyPlayers.Contains(vrrig))
                        nearbyPlayers.Remove(vrrig);
                }

                if (nearbyPlayers.Count > 0)
                {
                    foreach (VRRig nearbyPlayer in nearbyPlayers)
                    {
                        if (Time.time > rockDebounce)
                        {
                            rockDebounce = Time.time + 0.1f;
                            if (PhotonNetwork.IsMasterClient)
                                AddRock(GetPlayerFromVRRig(nearbyPlayer));
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        }
                    }
                }
            }

            public static void RockOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<VRRig> touchedPlayers = new List<VRRig>();

                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.IsLocal())
                    {
                        if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                            Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        {
                            touchedPlayers.Add(rig);
                        }
                    }
                }

                if (touchedPlayers.Count > 0)
                {
                    foreach (VRRig rig in touchedPlayers)
                    {
                        if (Time.time > rockDebounce)
                        {
                            rockDebounce = Time.time + 0.1f;
                            if (PhotonNetwork.IsMasterClient)
                                AddRock(GetPlayerFromVRRig(rig));
                            else
                                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                        }
                    }
                }
            }

            public static void RockAll()
            {
                if (Time.time > rockDebounce)
                {
                    rockDebounce = Time.time + 0.1f;
                    if (PhotonNetwork.IsMasterClient)
                        AddRock(GetRandomPlayer(true));
                    else
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                }
            }

            public static void BetaSetStatus(RoomSystem.StatusEffects state, RaiseEventOptions reo)
            {
                if (!NetworkSystem.Instance.IsMasterClient)
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.");
                else
                {
                    object[] statusSendData = new object[1];
                    statusSendData[0] = (int)state;
                    object[] sendEventData = new object[3];
                    sendEventData[0] = NetworkSystem.Instance.ServerTimestamp;
                    sendEventData[1] = (byte)2;
                    sendEventData[2] = statusSendData;
                    PhotonNetwork.RaiseEvent(3, sendEventData, reo, SendOptions.SendUnreliable);
                }
            }

            public static void SlowSelf()
            {
                NetPlayer player = PhotonNetwork.LocalPlayer;
                BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions { TargetActors = new[] { player.ActorNumber } });
                RPCProtection();
            }

            private static float slowDelay;
            public static void SlowGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > slowDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            NetPlayer player = GetPlayerFromVRRig(gunTarget);
                            BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions { TargetActors = new[] { player.ActorNumber } });
                            RPCProtection();
                            slowDelay = Time.time + 1f;
                        }
                    }
                }
            }

            public static void SlowAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<VRRig> nearbyPlayers = new List<VRRig>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsLocal())
                        nearbyPlayers.Add(vrrig);
                    else if (nearbyPlayers.Contains(vrrig))
                        nearbyPlayers.Remove(vrrig);
                }

                if (nearbyPlayers.Count > 0)
                {
                    foreach (VRRig nearbyPlayer in nearbyPlayers)
                    {
                        NetPlayer player = GetPlayerFromVRRig(nearbyPlayer);
                        BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions { TargetActors = new[] { player.ActorNumber } });
                        RPCProtection();
                    }
                }
            }

            public static void SlowOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<VRRig> touchedPlayers = new List<VRRig>();

                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.IsLocal())
                    {
                        if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                            Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        {
                            touchedPlayers.Add(rig);
                        }
                    }
                }

                if (touchedPlayers.Count > 0)
                {
                    foreach (VRRig rig in touchedPlayers)
                    {
                        NetPlayer player = GetPlayerFromVRRig(rig);
                        BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions { TargetActors = new[] { player.ActorNumber } });
                        RPCProtection();
                    }
                }
            }

            public static void SlowAll()
            {
                if (Time.time > slowDelay)
                {
                    BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions { Receivers = ReceiverGroup.Others });
                    RPCProtection();
                    slowDelay = Time.time + 1f;
                }
            }

            public static void VibrateSelf()
            {
                NetPlayer owner = PhotonNetwork.LocalPlayer;
                BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions { TargetActors = new[] { owner.ActorNumber } });
                RPCProtection();
            }

            private static float vibrateDelay;
            public static void VibrateGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true) && Time.time > vibrateDelay)
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal())
                        {
                            NetPlayer owner = GetPlayerFromVRRig(gunTarget);
                            BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions { TargetActors = new[] { owner.ActorNumber } });
                            RPCProtection();
                            vibrateDelay = Time.time + 0.5f;
                        }
                    }
                }
            }

            public static void VibrateAura()
            {
                if (!PhotonNetwork.InRoom) return;
                List<VRRig> nearbyPlayers = new List<VRRig>();

                foreach (VRRig vrrig in VRRigCache.ActiveRigs)
                {
                    if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4 && !vrrig.IsLocal())
                        nearbyPlayers.Add(vrrig);
                    else if (nearbyPlayers.Contains(vrrig))
                        nearbyPlayers.Remove(vrrig);
                }

                if (nearbyPlayers.Count > 0)
                {
                    foreach (VRRig nearbyPlayer in nearbyPlayers)
                    {
                        NetPlayer owner = GetPlayerFromVRRig(nearbyPlayer);
                        BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions { TargetActors = new[] { owner.ActorNumber } });
                        RPCProtection();
                    }
                }
            }

            public static void VibrateOnTouch()
            {
                if (!PhotonNetwork.InRoom) return;

                List<VRRig> touchedPlayers = new List<VRRig>();

                foreach (VRRig rig in VRRigCache.ActiveRigs)
                {
                    if (!rig.IsLocal())
                    {
                        if (Vector3.Distance(rig.transform.position, VRRig.LocalRig.rightHandTransform.position) <= 0.35f ||
                            Vector3.Distance(rig.transform.position, VRRig.LocalRig.leftHandTransform.position) <= 0.35f)
                        {
                            touchedPlayers.Add(rig);
                        }
                    }
                }

                if (touchedPlayers.Count > 0)
                {
                    foreach (VRRig rig in touchedPlayers)
                    {
                        NetPlayer owner = GetPlayerFromVRRig(rig);
                        BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions { TargetActors = new[] { owner.ActorNumber } });
                        RPCProtection();
                    }
                }
            }

            public static void VibrateAll()
            {
                if (Time.time > vibrateDelay)
                {
                    BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions { Receivers = ReceiverGroup.Others });
                    RPCProtection();
                    vibrateDelay = Time.time + 0.5f;
                }
            }

            public static void GliderBlindGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }

                    if (gunLocked)
                    {
                        foreach (GliderHoldable glider in GetAllType<GliderHoldable>())
                        {
                            if (glider.GetView.Owner == PhotonNetwork.LocalPlayer)
                            {
                                glider.gameObject.transform.position = lockTarget.headMesh.transform.position;
                                glider.gameObject.transform.rotation = Quaternion.Euler(new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                            }
                            else
                                glider.OnHover(null, null);
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                        gunLocked = false;
                }
            }

            public static void GliderBlindAll()
            {
                GliderHoldable[] those = GetAllType<GliderHoldable>();
                int index = 0;
                foreach (var vrrig in VRRigCache.ActiveRigs.Where(vrrig => !vrrig.isLocal))
                {
                    try
                    {
                        GliderHoldable glider = those[index];
                        if (glider.GetView.Owner == PhotonNetwork.LocalPlayer)
                        {
                            glider.gameObject.transform.position = vrrig.headMesh.transform.position;
                            glider.gameObject.transform.rotation = Quaternion.Euler(new Vector3(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                        }
                        else
                            glider.OnHover(null, null);
                    }
                    catch { }
                    index++;
                }
            }

            public static void BreakAudioGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (gunLocked && lockTarget != null)
                    {
                        GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", GetPlayerFromVRRig(lockTarget), 111, false, 999999f);
                        RPCProtection();
                    }
                    if (GetGunInput(true))
                    {
                        VRRig gunTarget = iiMenu.Utilities.RigUtilities.GetRigFromHit(Ray);
                        if (gunTarget && !gunTarget.IsLocal() && gunTarget != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = gunTarget;
                        }
                    }
                }
                else
                {
                    if (gunLocked)
                    {
                        gunLocked = false;
                        VRRig.LocalRig.enabled = true;
                    }
                }
            }

            public static void BreakAudioAll()
            {
                if (rightTrigger > 0.5f)
                {
                    GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.Others, 111, false, 999999f);
                }
            }

            public static Coroutine RopeCoroutine;
            public static IEnumerator RopeEnableRig()
            {
                yield return new WaitForSeconds(0.3f);
                VRRig.LocalRig.enabled = true;
            }

            public static void BetaSetRopeVelocity(int RopeId, Vector3 Velocity)
            {
                Velocity = Velocity.ClampMagnitudeSafe(100f);

                if (RopeSwingManager.instance.ropes.TryGetValue(RopeId, out GorillaRopeSwing Rope))
                {
                    var ClosestNode = Rope.nodes
                        .Skip(1)
                        .Select((v, i) => new {
                            index = i,
                            transform = v,
                            distance = Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, v.transform.position)
                        })
                        .OrderBy(x => x.distance)
                        .First();

                    if (ClosestNode.distance > 5f)
                    {
                        if (RopeCoroutine != null)
                            CoroutineManager.instance.StopCoroutine(RopeCoroutine);

                        RopeCoroutine = CoroutineManager.instance.StartCoroutine(RopeEnableRig());

                        VRRig.LocalRig.enabled = false;
                        VRRig.LocalRig.transform.position = ClosestNode.transform.position;
                    }

                    if (Vector3.Distance(ServerPos, ClosestNode.transform.position) < 5f)
                        RopeSwingManager.instance.SendSetVelocity_RPC(RopeId, ClosestNode.index, Velocity.ClampMagnitudeSafe(100f), true);
                    else
                        RopeDelay = 0f;

                    RPCProtection();
                }
            }

            public static void BetaSetRopeVelocity(GorillaRopeSwing Rope, Vector3 Velocity) =>
                BetaSetRopeVelocity(RopeSwingManager.instance.ropes.FirstOrDefault(x => x.Value == Rope).Key, Velocity);

            private static float randomRopeDelay;
            private static GorillaRopeSwing randomRope;
            public static GorillaRopeSwing GetRandomRope()
            {
                if (Time.time > randomRopeDelay)
                {
                    randomRopeDelay = Time.time + 0.5f;
                    randomRope = RopeSwingManager.instance.ropes.Values.OrderBy(_ => Random.value).FirstOrDefault();
                }
                return randomRope;
            }

            private static float RopeDelay;
            public static void JoystickRopeControl() // Thanks to ShibaGT for the fix
            {
                if ((Mathf.Abs(rightJoystick.x) > 0.05f || Mathf.Abs(rightJoystick.y) > 0.05f) && Time.time > RopeDelay)
                {
                    RopeDelay = Time.time + 0.125f;

                    GorillaRopeSwing rope = GetRandomType<GorillaRopeSwing>(0.25f);
                    BetaSetRopeVelocity(rope, new Vector3(rightJoystick.x * 100f, rightJoystick.y * 100f, 0f));
                }
            }

            public static void SpazRopeGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        GorillaRopeSwing gunTarget = Ray.collider.GetComponentInParent<GorillaRopeSwing>();
                        if (gunTarget && Time.time > RopeDelay)
                        {
                            RopeDelay = Time.time + 0.25f;
                            BetaSetRopeVelocity(gunTarget, RandomVector3(100f));
                        }
                    }
                }
            }

            public static void SpazAllRopes()
            {
                if (rightTrigger > 0.5f && Time.time > RopeDelay)
                {
                    RopeDelay = Time.time + 0.125f;

                    GorillaRopeSwing rope = GetRandomRope();
                    BetaSetRopeVelocity(rope, RandomVector3(100f));
                }
            }

            public static void SpazGrabbedRopes()
            {
                if (Time.time > RopeDelay)
                {
                    RopeDelay = Time.time + 0.125f;
                    VRRig randomRig = VRRigCache.ActiveRigs
                        .Where(rig => rig.currentRopeSwing != null)
                        .OrderBy(_ => Random.value)
                        .FirstOrDefault();

                    if (randomRig != null)
                        BetaSetRopeVelocity(randomRig.currentRopeSwing, RandomVector3(100f));
                }
            }

            public static void FlingRopeGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;

                    if (GetGunInput(true))
                    {
                        GorillaRopeSwing gunTarget = Ray.collider.GetComponentInParent<GorillaRopeSwing>();

                        if (gunTarget && Time.time > RopeDelay)
                        {
                            RopeDelay = Time.time + 0.125f;
                            BetaSetRopeVelocity(gunTarget, RandomVector3(100f));
                        }
                    }
                }
            }

            public static void FlingAllRopesGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true) && Time.time > RopeDelay)
                    {
                        RopeDelay = Time.time + 0.125f;

                        GorillaRopeSwing rope = GetRandomRope();
                        BetaSetRopeVelocity(rope, (NewPointer.transform.position - rope.transform.position).normalized * 100f);
                    }
                }
            }

            public static void EffectSpam(CrittersManager.CritterEvent critterEvent)
            {
                if (rightGrab)
                {
                    if (PhotonNetwork.IsMasterClient)
                    {
                        CrittersPawn[] critters = CrittersManager.instance.crittersPawns.ToArray();
                        if (critters.Length > 0)
                        {
                            CrittersPawn critter = critters[0];
                            critter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                            int actorId = critter.actorId;
                            CrittersManager.instance.TriggerEvent(critterEvent, actorId, critter.transform.position, Quaternion.LookRotation(critter.transform.up));
                        }
                    }
                    else
                    {
                        CrittersActor.CrittersActorType type = CrittersActor.CrittersActorType.StickyTrap;
                        Vector3 velocity = Vector3.down * 20f;
                        switch (critterEvent)
                        {
                            case CrittersManager.CritterEvent.StunExplosion:
                                type = CrittersActor.CrittersActorType.StunBomb;
                                break;
                            case CrittersManager.CritterEvent.StickyDeployed:
                            case CrittersManager.CritterEvent.StickyTriggered:
                                type = CrittersActor.CrittersActorType.StickyTrap;
                                break;
                            case CrittersManager.CritterEvent.NoiseMakerTriggered:
                                type = CrittersActor.CrittersActorType.NoiseMaker;
                                break;
                        }

                        CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                        List<CrittersActor> critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        if (critters.Count <= 0)
                            critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        if (critters.Count <= 0)
                            critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        CrittersActor critter = critters[Random.Range(0, critters.Count)];

                        if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                        {
                            SerializeWritePatch.positionOverride = critter.transform.position - Vector3.one * 5f;
                            try
                            {
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                            }
                            finally
                            {
                                SerializeWritePatch.positionOverride = null;
                            }

                            ServerPos = critter.transform.position - Vector3.one * 5f;
                        }

                        if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && Time.time > critterGrabDelay)
                        {
                            critterGrabDelay = Time.time + 0.1f;

                            critter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                            critter.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;

                            if (critter)
                                critter.SetImpulseVelocity(velocity, Vector3.zero);

                            if (localGrabber != null)
                                CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                    CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                    Quaternion.identity, Vector3.zero, false);
                            CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, velocity, Vector3.zero);
                        }
                    }
                }
            }

            public static void EffectGun(CrittersManager.CritterEvent critterEvent)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (PhotonNetwork.IsMasterClient)
                        {
                            CrittersPawn[] critters = CrittersManager.instance.crittersPawns.ToArray();
                            if (critters.Length > 0)
                            {
                                CrittersPawn critter = critters[0];
                                critter.transform.position = NewPointer.transform.position;
                                int actorId = critter.actorId;
                                CrittersManager.instance.TriggerEvent(critterEvent, actorId, critter.transform.position, Quaternion.LookRotation(critter.transform.up));
                            }
                        }
                        else
                        {
                            CrittersActor.CrittersActorType type = CrittersActor.CrittersActorType.StickyTrap;
                            Vector3 velocity = -Ray.normal * 50f;
                            switch (critterEvent)
                            {
                                case CrittersManager.CritterEvent.StunExplosion:
                                    type = CrittersActor.CrittersActorType.StunBomb;
                                    break;
                                case CrittersManager.CritterEvent.StickyDeployed:
                                case CrittersManager.CritterEvent.StickyTriggered:
                                    type = CrittersActor.CrittersActorType.StickyTrap;
                                    break;
                                case CrittersManager.CritterEvent.NoiseMakerTriggered:
                                    type = CrittersActor.CrittersActorType.NoiseMaker;
                                    break;
                            }

                            CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                            List<CrittersActor> critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count <= 0)
                                critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count <= 0)
                                critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            CrittersActor critter = critters[Random.Range(0, critters.Count)];

                            if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                            {
                                SerializeWritePatch.positionOverride = critter.transform.position - Vector3.one * 5f;
                                try
                                {
                                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                                }
                                finally
                                {
                                    SerializeWritePatch.positionOverride = null;
                                }

                                ServerPos = critter.transform.position - Vector3.one * 5f;
                            }

                            if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && Time.time > critterGrabDelay)
                            {
                                critterGrabDelay = Time.time + 0.05f;

                                critter.transform.position = NewPointer.transform.position + Ray.normal;
                                critter.transform.rotation = RandomQuaternion();

                                if (critter)
                                    critter.SetImpulseVelocity(velocity, Vector3.zero);

                                if (localGrabber != null)
                                    CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                        CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                        Quaternion.identity, Vector3.zero, false);
                                CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, velocity, Vector3.zero);
                            }
                        }
                    }
                }
            }

            public static void CritterSpam()
            {
                if (rightGrab)
                {
                    if (PhotonNetwork.IsMasterClient)
                    {
                        List<CrittersPawn> critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null).ToList();

                        CrittersPawn targetCritter = critters[Random.Range(0, critters.Count)];
                        targetCritter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        targetCritter.transform.rotation = RandomQuaternion();
                    }
                    else
                    {
                        CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                        List<CrittersPawn> critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).ToList();

                        if (critters.Count <= 0)
                            critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).ToList();

                        if (critters.Count <= 0)
                            critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null).ToList();

                        if (critters.Count <= 0)
                            return;

                        CrittersPawn critter = critters[Random.Range(0, critters.Count)];

                        if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                        {
                            VRRig.LocalRig.enabled = false;
                            VRRig.LocalRig.transform.position = critter.transform.position - Vector3.one * 5f;

                            if (CritterCoroutine != null)
                                CoroutineManager.instance.StopCoroutine(CritterCoroutine);

                            CritterCoroutine = CoroutineManager.instance.StartCoroutine(RopeEnableRig());
                        }

                        if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && critter.currentState != CrittersPawn.CreatureState.Grabbed && Time.time > critterGrabDelay)
                        {
                            critterGrabDelay = Time.time + 0.05f;

                            critter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                            critter.transform.rotation = RandomQuaternion();

                            if (localGrabber != null)
                                CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                    CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                    Quaternion.identity, Vector3.zero, false);
                            CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, Vector3.zero, Vector3.zero);
                        }
                    }
                }
            }

            public static void CritterMinigun()
            {
                if (rightGrab)
                {
                    if (PhotonNetwork.IsMasterClient)
                    {
                        List<CrittersPawn> critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null).ToList();

                        CrittersPawn targetCritter = critters[Random.Range(0, critters.Count)];
                        targetCritter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                        targetCritter.transform.rotation = RandomQuaternion();

                        if (targetCritter.usesRB)
                            targetCritter.SetImpulseVelocity(GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength, RandomVector3(100f));
                    }
                    else
                    {
                        CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                        List<CrittersPawn> critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        if (critters.Count <= 0)
                            critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        if (critters.Count <= 0)
                            critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        CrittersPawn critter = critters[Random.Range(0, critters.Count)];

                        if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                        {
                            VRRig.LocalRig.enabled = false;
                            VRRig.LocalRig.transform.position = critter.transform.position - Vector3.one * 5f;

                            if (CritterCoroutine != null)
                                CoroutineManager.instance.StopCoroutine(CritterCoroutine);

                            CritterCoroutine = CoroutineManager.instance.StartCoroutine(RopeEnableRig());
                        }

                        if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && Time.time > critterGrabDelay)
                        {
                            critterGrabDelay = Time.time + 0.05f;

                            critter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                            critter.transform.rotation = RandomQuaternion();

                            if (localGrabber != null)
                                CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                    CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                    Quaternion.identity, Vector3.zero, false);
                            CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength, Vector3.zero);
                        }
                    }
                }
            }

            private static Coroutine CritterCoroutine;
            private static float critterGrabDelay;
            public static void CritterGun()
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (CrittersManager.instance == null)
                            return;

                        if (PhotonNetwork.IsMasterClient)
                        {
                            List<CrittersPawn> critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null).ToList();

                            if (critters.Count == 0)
                                return;

                            CrittersPawn targetCritter = critters[Random.Range(0, critters.Count)];
                            targetCritter.transform.position = NewPointer.transform.position;
                            targetCritter.transform.rotation = RandomQuaternion();
                        }
                        else
                        {
                            CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                            List<CrittersPawn> critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count <= 0)
                                critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count <= 0)
                                critters = CrittersManager.instance.crittersPawns.Where(critter => critter != null).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count == 0)
                                return;

                            CrittersPawn critter = critters[Random.Range(0, critters.Count)];

                            if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                            {
                                SerializeWritePatch.positionOverride = critter.transform.position - Vector3.one * 5f;
                                try
                                {
                                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                                }
                                finally
                                {
                                    SerializeWritePatch.positionOverride = null;
                                }

                                ServerPos = critter.transform.position - Vector3.one * 5f;
                            }

                            if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && Time.time > critterGrabDelay)
                            {
                                critterGrabDelay = Time.time + 0.05f;

                                critter.transform.position = NewPointer.transform.position + Vector3.up;
                                critter.transform.rotation = RandomQuaternion();

                                if (localGrabber != null)
                                    CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                        CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                        Quaternion.identity, Vector3.zero, false);
                                CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, Vector3.zero, Vector3.zero);
                            }
                        }
                    }
                }
            }

            public static void ObjectSpam(CrittersActor.CrittersActorType type)
            {
                if (rightGrab)
                {
                    if (PhotonNetwork.IsMasterClient)
                    {
                        CrittersActor Object = CrittersManager.instance.SpawnActor(type);
                        Object.MoveActor(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation);

                        if (Object.usesRB)
                            Object.SetImpulseVelocity(GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength, RandomVector3(100f));
                    }
                    else
                    {
                        Vector3 velocity = GetGunDirection(GorillaTagger.Instance.rightHandTransform) * ShootStrength;
                        switch (type)
                        {
                            case CrittersActor.CrittersActorType.LoudNoise:
                                type = CrittersActor.CrittersActorType.NoiseMaker;
                                velocity = Vector3.down * 50f;
                                break;
                            case CrittersActor.CrittersActorType.StickyGoo:
                                type = CrittersActor.CrittersActorType.StickyTrap;
                                velocity = Vector3.down * 50f;
                                break;
                        }

                        CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                        List<CrittersActor> critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        if (critters.Count <= 0)
                            critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        if (critters.Count <= 0)
                            critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                        CrittersActor critter = critters[Random.Range(0, critters.Count)];

                        if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                        {
                            SerializeWritePatch.positionOverride = critter.transform.position - Vector3.one * 5f;
                            try
                            {
                                SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                            }
                            finally
                            {
                                SerializeWritePatch.positionOverride = null;
                            }

                            ServerPos = critter.transform.position - Vector3.one * 5f;
                        }

                        if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && Time.time > critterGrabDelay)
                        {
                            critterGrabDelay = Time.time + 0.05f;

                            critter.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                            critter.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;

                            if (critter)
                                critter.SetImpulseVelocity(velocity, Vector3.zero);

                            if (localGrabber != null)
                                CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                    CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                    Quaternion.identity, Vector3.zero, false);
                            CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, velocity, Vector3.zero);
                        }
                    }
                }
            }

            public static void ObjectGun(CrittersActor.CrittersActorType type)
            {
                if (GetGunInput(false))
                {
                    var GunData = RenderGun();
                    RaycastHit Ray = GunData.Ray;
                    GameObject NewPointer = GunData.NewPointer;

                    if (GetGunInput(true))
                    {
                        if (PhotonNetwork.IsMasterClient)
                        {
                            CrittersActor Object = CrittersManager.instance.SpawnActor(type);
                            Object.MoveActor(NewPointer.transform.position + Vector3.up, RandomQuaternion());
                        }
                        else
                        {
                            Vector3 velocity = Vector3.zero;
                            Vector3 position = NewPointer.transform.position + Vector3.up;

                            switch (type)
                            {
                                case CrittersActor.CrittersActorType.LoudNoise:
                                    type = CrittersActor.CrittersActorType.NoiseMaker;
                                    velocity = Ray.normal * -20f;
                                    position = NewPointer.transform.position + Ray.normal;
                                    break;
                                case CrittersActor.CrittersActorType.StickyGoo:
                                    type = CrittersActor.CrittersActorType.StickyTrap;
                                    velocity = Ray.normal * -20f;
                                    position = NewPointer.transform.position + Ray.normal;
                                    break;
                            }

                            CrittersGrabber localGrabber = GetAllType<CrittersGrabber>().Where(grabber => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft).FirstOrDefault();
                            List<CrittersActor> critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count <= 0)
                                critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            if (critters.Count <= 0)
                                critters = GetAllType<CrittersActor>().Where(critter => critter != null && critter.crittersActorType == type).OrderByDescending(critter => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)).ToList();

                            CrittersActor critter = critters[Random.Range(0, critters.Count)];

                            if (Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
                            {
                                SerializeWritePatch.positionOverride = critter.transform.position - Vector3.one * 5f;
                                try
                                {
                                    SendSerialize(GorillaTagger.Instance.myVRRig.GetView);
                                }
                                finally
                                {
                                    SerializeWritePatch.positionOverride = null;
                                }

                                ServerPos = critter.transform.position - Vector3.one * 5f;
                            }

                            if (Vector3.Distance(critter.transform.position, ServerPos) < 25f && Time.time > critterGrabDelay)
                            {
                                critterGrabDelay = Time.time + 0.1f;

                                critter.transform.position = position;
                                critter.transform.rotation = RandomQuaternion();

                                if (critter)
                                    critter.SetImpulseVelocity(velocity, Vector3.zero);

                                if (localGrabber != null)
                                    CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby",
                                        CrittersManager.instance.guard.currentOwner, critter.actorId, localGrabber.actorId,
                                        Quaternion.identity, Vector3.zero, false);
                                CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, critter.actorId, false, critter.transform.rotation, critter.transform.position, velocity, Vector3.zero);
                            }
                        }
                    }
                }
            }

            public static bool muteOnFreeze;

            public static void FreezeServer(float delay = 0.6f, int times = 20)
            {
                if (!PhotonNetwork.InRoom) return;
                CoroutineManager.instance.StartCoroutine(FreezeServerRoutine(delay, times));
            }

            private static IEnumerator FreezeServerRoutine(float delay, int times)
            {
                for (int i = 0; i < times; i++)
                {
                    if (!PhotonNetwork.InRoom) yield break;

                    PhotonNetwork.RaiseEvent(186, new object[1] { "x" }, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);

                    yield return new WaitForSeconds(delay);
                }
            }

            private static float antiAutoMuteDelay;

            public static void AntiAutoMute()
            {
                GorillaTagger.moderationMutedTime = -1f;

                if (Time.time > antiAutoMuteDelay)
                {
                    antiAutoMuteDelay = Time.time + 1f;

                    if (GorillaComputer.instance != null)
                    {
                        GorillaComputer.instance.anywhereTwoWeek = new string[0];
                        GorillaComputer.instance.anywhereOneWeek = new string[0];
                        GorillaComputer.instance.exactOneWeek = new string[0];
                    }

                    PlayerPrefs.SetInt("autoMute", 0);
                }
            }

            private static float effectOverloadDelay;
            private static float effectOverloadFxDelay;
            private static float effectOverloadProjDelay;
            private static int[] cachedEffectIds = Array.Empty<int>();
            private static float effectIdCacheTime;
            private static readonly RaiseEventOptions othersOnlyOptions = new RaiseEventOptions
            {
                Receivers = ReceiverGroup.Others
            };

            public static void EffectOverload()
            {
                if (!FloodReady())
                {
                    if (!PhotonNetwork.InRoom)
                        NotifyNoRoom();
                    return;
                }

                List<VRRig> rigs = VRRigCache.ActiveRigs.Where(rig => !rig.IsLocal()).ToList();

                if (rigs.Count > 0 && Time.time >= effectOverloadDelay)
                {
                    effectOverloadDelay = Time.time + 0.03f;

                    foreach (VRRig victim in rigs)
                    {
                        NetPlayer victimPlayer = SafeRigPlayer(victim);
                        if (victimPlayer == null)
                            continue;

                        if (!GovernorGate("DeserializePlayerEffect", PlayerEffectTrackerBudget) ||
                            !GovernorGate("TotalEvents", TotalEventBudget))
                            break;

                        try { RoomSystem.SendEvent(6, new object[] { victimPlayer.ActorNumber, (int)PlayerEffect.SNOWBALL_IMPACT }, victimPlayer, false); }
                        catch { }
                    }
                }

                if (Time.time >= effectOverloadFxDelay)
                {
                    effectOverloadFxDelay = Time.time + 0.03f;

                    if (Time.time - effectIdCacheTime > 5f)
                    {
                        effectIdCacheTime = Time.time;
                        try { cachedEffectIds = RoomSystem.s_effects.Keys.ToArray(); } catch { cachedEffectIds = Array.Empty<int>(); }
                    }

                    if (cachedEffectIds.Length > 0)
                    {
                        try
                        {
                            NetEventOptions options = new NetEventOptions();
                            foreach (int effectId in cachedEffectIds)
                            {
                                if (!GovernorGate("TotalEvents", TotalEventBudget))
                                    break;

                                RoomSystem.SendEvent(14, new object[] { effectId }, options, false);
                            }
                        }
                        catch { }
                    }
                }

                if (Time.time >= effectOverloadProjDelay)
                {
                    effectOverloadProjDelay = Time.time + 0.025f;

                    string anchor = UnityEngine.Random.Range(0, 2) == 0 ? "SnowballLeftAnchor" : "SnowballRightAnchor";

                    HoldProjectileDocked(anchor);

                    Projectiles.projDebounce = 0f;
                    Projectiles.BetaFireProjectile(anchor, GorillaTagger.Instance.rightHandTransform.position, RandomVector3(25f), Color.white, othersOnlyOptions);
                }

                RPCProtectionThrottled();
            }

            private static void HoldProjectileDocked(string anchor)
            {
                try
                {
                    SnowballThrowable throwable = GetProjectile(anchor);
                    if (throwable != null && !throwable.gameObject.activeSelf)
                        throwable.SetSnowballActiveLocal(true);
                }
                catch { }
            }

            public static void ReleaseProjectileDocks()
            {
                try
                {
                    foreach (string anchor in new[] { "SnowballLeftAnchor", "SnowballRightAnchor" })
                    {
                        SnowballThrowable throwable = GetProjectile(anchor);
                        if (throwable != null && throwable.gameObject.activeSelf)
                            throwable.SetSnowballActiveLocal(false);
                    }
                }
                catch { }
            }

            public static void SnowballSpamOff() => ReleaseProjectileDocks();

            private static float stumpJoinDelay;
            private static bool stumpJoinNotified;
            private static bool stumpDragging;

            public static void StumpGroupJoin()
            {
                if (!PhotonNetwork.InRoom)
                {
                    NotifyNoRoom();
                    return;
                }

                if (stumpDragging || Time.time < stumpJoinDelay)
                    return;

                stumpJoinDelay = Time.time + 4f;

                GorillaFriendCollider collider = GorillaComputer.instance.friendJoinCollider;
                if (collider == null || !collider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId))
                {
                    if (!stumpJoinNotified)
                    {
                        stumpJoinNotified = true;
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Go to the stump first so they can follow you.");
                    }
                    return;
                }

                List<VRRig> stumpRigs = VRRigCache.ActiveRigs
                    .Where(rig => !rig.IsLocal() && collider.playerIDsCurrentlyTouching.Contains(rig.GetPlayer().UserId))
                    .ToList();

                if (stumpRigs.Count == 0)
                    return;

                if (!NetworkSystem.Instance.SessionIsPrivate)
                {
                    if (!stumpJoinNotified)
                    {
                        stumpJoinNotified = true;
                        NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be in a modded private room.");
                    }
                    return;
                }

                stumpDragging = true;
                stumpJoinNotified = false;

                NotificationManager.SendNotification($"<color=grey>[</color><color=green>STUMP</color><color=grey>]</color> Dragging {stumpRigs.Count} player(s) into a fresh private...");

                CoroutineManager.instance.StartCoroutine(StumpKickDelay(() =>
                {
                    PhotonNetworkController.Instance.shuffler = Random.Range(0, 99).ToString().PadLeft(2, '0') + Random.Range(0, 99999999).ToString().PadLeft(8, '0');
                    PhotonNetworkController.Instance.keyStr = Random.Range(0, 99999999).ToString().PadLeft(8, '0');

                    foreach (VRRig rig in stumpRigs)
                        BetaNearbyFollowCommand(collider, NetPlayerToPlayer(GetPlayerFromVRRig(rig)));

                    RPCProtection();
                }, () =>
                {
                    specificRoom = null;
                    kickToPublic = true;
                    CreateRoom(RandomString(), GorillaComputer.instance.currentGameMode.Value ?? "CASUAL", isPub: false, type: JoinType.JoinWithNearby);
                    stumpDragging = false;
                }));
            }

            private static bool bugPhysActive;
            private static GameObject bugPhysObj;
            private static Rigidbody bugPhysBody;
            private static bool bugPhysGrabbing;
            private static bool bugBecomeActive;
            private static ThrowableBug bugPhysBug;

            private static ThrowableBug GetNearestBug()
            {
                ThrowableBug[] bugs = UnityEngine.Object.FindObjectsByType<ThrowableBug>(FindObjectsSortMode.None);
                ThrowableBug best = null;
                float bestDist = float.MaxValue;
                Vector3 myPos = GorillaTagger.Instance.offlineVRRig.transform.position;
                foreach (ThrowableBug bug in bugs)
                {
                    if (bug == null) continue;
                    float dist = Vector3.Distance(bug.transform.position, myPos);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        best = bug;
                    }
                }
                return best;
            }

            private static bool GetBugControl()
            {
                ThrowableBug bug = GetNearestBug();
                if (bug == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>BUG</color><color=grey>]</color> No throwable bugs in this map.");
                    return false;
                }
                bug.WorldShareableRequestOwnership();
                return true;
            }

            public static void Enable_BugPhysics()
            {
                if (!GetBugControl()) return;
                bugPhysBug = GetNearestBug();
                if (bugPhysBug == null) return;
                bugPhysActive = true;
                NotificationManager.SendNotification("<color=grey>[</color><color=green>BUG</color><color=grey>]</color> Bug physics on - grab it with your grips.");
            }

            public static void Disable_BugPhysics()
            {
                bugPhysActive = false;
                bugPhysGrabbing = false;
                if (bugPhysObj != null)
                {
                    UnityEngine.Object.Destroy(bugPhysObj);
                    bugPhysObj = null;
                }
            }

            private static void BugPhysTick()
            {
                ThrowableBug bug = bugPhysBug;
                if (bug == null)
                {
                    bug = GetNearestBug();
                    if (bug == null) return;
                    bugPhysBug = bug;
                }

                if (bugPhysObj == null)
                {
                    bugPhysObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bugPhysObj.name = "bugphys";
                    bugPhysObj.AddComponent<Rigidbody>();
                    bugPhysObj.layer = 3;
                    bugPhysObj.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                    bugPhysObj.transform.position = bug.transform.position;
                    bugPhysObj.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = Color.red };
                }

                Transform rightHand = GorillaTagger.Instance.offlineVRRig.rightHandTransform;
                Transform leftHand = GorillaTagger.Instance.offlineVRRig.leftHandTransform;
                Rigidbody body = bugPhysBody != null ? bugPhysBody : bugPhysObj.GetComponent<Rigidbody>();
                if (bugPhysBody == null) bugPhysBody = body;

                if (Vector3.Distance(bug.transform.position, rightHand.position) < 0.7f && rightGrab)
                {
                    if (!bugPhysGrabbing)
                    {
                        bugPhysGrabbing = true;
                        bug.targetVelocity = Vector3.zero;
                        bug.thrownVeloicity = Vector3.zero;
                        bug.bugRotationalVelocity = Quaternion.identity;
                        bug.thrownYVelocity = 0f;
                    }
                    bugPhysObj.transform.SetPositionAndRotation(rightHand.position, rightHand.rotation);
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                else if (Vector3.Distance(bug.transform.position, leftHand.position) < 0.7f && leftGrab)
                {
                    if (!bugPhysGrabbing)
                    {
                        bugPhysGrabbing = true;
                        bug.targetVelocity = Vector3.zero;
                        bug.thrownVeloicity = Vector3.zero;
                        bug.bugRotationalVelocity = Quaternion.identity;
                        bug.thrownYVelocity = 0f;
                    }
                    bugPhysObj.transform.SetPositionAndRotation(leftHand.position, leftHand.rotation);
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                else if (bugPhysGrabbing)
                {
                    bugPhysGrabbing = false;
                    if (Vector3.Distance(bug.transform.position, rightHand.position) < 0.7f)
                    {
                        body.velocity = GorillaLocomotion.GTPlayer.Instance.rightHand.velocityTracker.GetAverageVelocity();
                        body.angularVelocity = body.velocity * 10f;
                    }
                    else if (Vector3.Distance(bug.transform.position, leftHand.position) < 0.7f)
                    {
                        body.velocity = GorillaLocomotion.GTPlayer.Instance.leftHand.velocityTracker.GetAverageVelocity();
                        body.angularVelocity = body.velocity * 10f;
                    }
                }

                if ((bugPhysObj.transform.position - bug.transform.position).sqrMagnitude > 0.0001f)
                {
                    bug.transform.position = bugPhysObj.transform.position;
                    bug.transform.rotation = bugPhysObj.transform.rotation;
                }
            }

            public static void BouncyBugShot()
            {
                if (bugPhysObj == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>BUG</color><color=grey>]</color> Enable Bug Physics first.");
                    return;
                }
                SphereCollider collider = bugPhysObj.GetComponent<SphereCollider>();
                collider.material.bounciness = 0.7f;
                collider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
                collider.material.dynamicFriction = 0f;
                NotificationManager.SendNotification("<color=grey>[</color><color=green>BUG</color><color=grey>]</color> Bug is now bouncy.");
            }

            public static void Enable_BecomeBug()
            {
                if (!GetBugControl()) return;
                bugBecomeActive = true;
                GorillaTagger.Instance.offlineVRRig.enabled = false;
                NotificationManager.SendNotification("<color=grey>[</color><color=green>BUG</color><color=grey>]</color> You are the bug.");
            }

            public static void Disable_BecomeBug()
            {
                bugBecomeActive = false;
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            private static void BugBecomeTick()
            {
                ThrowableBug bug = GetNearestBug();
                if (bug == null) return;

                bug.WorldShareableRequestOwnership();
                bug.transform.position = GorillaLocomotion.GTPlayer.Instance.headCollider.transform.position;
                bug.transform.rotation = GorillaLocomotion.GTPlayer.Instance.headCollider.transform.rotation;
            }

            public static void FreezeTheBug()
            {
                ThrowableBug bug = GetNearestBug();
                if (bug == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>BUG</color><color=grey>]</color> No throwable bugs in this map.");
                    return;
                }
                GetBugControl();
                bug.bugRotationalVelocity = Quaternion.identity;
                bug.targetVelocity = Vector3.zero;
                bug.thrownVeloicity = Vector3.zero;
                bug.thrownYVelocity = 0f;
                if (bug.reliableState != null)
                {
                    bug.reliableState.travelingDirection = Vector3.zero;
                }
                NotificationManager.SendNotification("<color=grey>[</color><color=green>BUG</color><color=grey>]</color> Bug frozen in place.");
            }

            public static void BugPhysToggle()
            {
                if (!bugPhysActive) return;
                if (!NetworkSystem.Instance.InRoom) return;
                BugPhysTick();
            }

            public static void BugBecomeToggle()
            {
                if (!bugBecomeActive) return;
                if (!NetworkSystem.Instance.InRoom) return;
                BugBecomeTick();
            }

            public static void BugFollowMe()
            {
                ThrowableBug bug = GetNearestBug();
                if (bug == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>BUG</color><color=grey>]</color> No throwable bugs in this map.");
                    return;
                }
                GetBugControl();
                bug.followingRig = GorillaTagger.Instance.myVRRig.GetComponent<VRRig>();
                NotificationManager.SendNotification("<color=grey>[</color><color=green>BUG</color><color=grey>]</color> Bug is now following you.");
            }

            private static float lucyOriginalCatch = -1f;
            private static bool lucyPhysActive;
            private static GameObject lucyPhysObj;
            private static bool lucyPhysGrabbing;
            private static HalloweenGhostChaser lucyPhysGhost;
            private static HalloweenGhostChaser GetNearestGhost()
            {
                HalloweenGhostChaser[] ghosts = UnityEngine.Object.FindObjectsByType<HalloweenGhostChaser>(FindObjectsSortMode.None);
                HalloweenGhostChaser best = null;
                float bestDist = float.MaxValue;
                Vector3 myPos = GorillaTagger.Instance.offlineVRRig.transform.position;
                foreach (HalloweenGhostChaser ghost in ghosts)
                {
                    if (ghost == null) continue;
                    float dist = Vector3.Distance(ghost.transform.position, myPos);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        best = ghost;
                    }
                }
                return best;
            }

            public static void Enable_LucyPhysics()
            {
                HalloweenGhostChaser ghost = GetNearestGhost();
                if (ghost == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>LUCY</color><color=grey>]</color> No Lucy in this map.");
                    return;
                }
                ghost.GetView.RequestOwnership();
                lucyPhysGhost = ghost;
                if (lucyOriginalCatch < 0f)
                    lucyOriginalCatch = ghost.catchDistance;
                ghost.Allowed(true);
                ghost.currentState = HalloweenGhostChaser.ChaseState.Chasing;
                ghost.currentSpeed = 0f;
                ghost.velocityStep = 0f;
                ghost.catchDistance = 0f;
                ghost.ResetPath();
                if (ghost.ghostBody != null)
                    ghost.ghostBody.SetActive(true);
                lucyPhysActive = true;
                NotificationManager.SendNotification("<color=grey>[</color><color=green>LUCY</color><color=grey>]</color> Lucy physics on - grab her with your grips.");
            }

            public static void Disable_LucyPhysics()
            {
                lucyPhysActive = false;
                lucyPhysGrabbing = false;
                if (lucyPhysObj != null)
                {
                    UnityEngine.Object.Destroy(lucyPhysObj);
                    lucyPhysObj = null;
                }
                HalloweenGhostChaser ghost = lucyPhysGhost;
                lucyPhysGhost = null;
                if (ghost != null)
                {
                    ghost.Allowed(true);
                    if (lucyOriginalCatch >= 0f)
                    {
                        ghost.catchDistance = lucyOriginalCatch;
                        lucyOriginalCatch = -1f;
                    }
                    ghost.currentState = HalloweenGhostChaser.ChaseState.Dormant;
                    ghost.nextTimeToChasePlayer = Time.time;
                    ghost.ResetPath();
                }
            }

            public static void LucyPhysToggle()
            {
                if (!lucyPhysActive) return;
                if (!NetworkSystem.Instance.InRoom) return;

                HalloweenGhostChaser ghost = lucyPhysGhost;
                if (ghost == null) return;
                ghost.currentSpeed = 0f;

                if (lucyPhysObj == null)
                {
                    lucyPhysObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    lucyPhysObj.name = "lucyphys";
                    lucyPhysObj.AddComponent<Rigidbody>();
                    lucyPhysObj.layer = 3;
                    lucyPhysObj.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                    lucyPhysObj.transform.position = ghost.transform.position;
                    lucyPhysObj.GetComponent<Renderer>().material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(0.7f, 0.9f, 1f, 1f) };
                }

                Transform rightHand = GorillaTagger.Instance.offlineVRRig.rightHandTransform;
                Transform leftHand = GorillaTagger.Instance.offlineVRRig.leftHandTransform;
                Rigidbody body = lucyPhysObj.GetComponent<Rigidbody>();

                if (Vector3.Distance(ghost.transform.position, rightHand.position) < 1.5f && rightGrab)
                {
                    lucyPhysGrabbing = true;
                    lucyPhysObj.transform.SetPositionAndRotation(rightHand.position, rightHand.rotation);
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                else if (Vector3.Distance(ghost.transform.position, leftHand.position) < 1.5f && leftGrab)
                {
                    lucyPhysGrabbing = true;
                    lucyPhysObj.transform.SetPositionAndRotation(leftHand.position, leftHand.rotation);
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                else if (lucyPhysGrabbing)
                {
                    lucyPhysGrabbing = false;
                    if (Vector3.Distance(ghost.transform.position, rightHand.position) < 1.5f)
                    {
                        body.velocity = GorillaLocomotion.GTPlayer.Instance.rightHand.velocityTracker.GetAverageVelocity();
                        body.angularVelocity = body.velocity * 5f;
                    }
                    else if (Vector3.Distance(ghost.transform.position, leftHand.position) < 1.5f)
                    {
                        body.velocity = GorillaLocomotion.GTPlayer.Instance.leftHand.velocityTracker.GetAverageVelocity();
                        body.angularVelocity = body.velocity * 5f;
                    }
                }

                ghost.transform.position = lucyPhysObj.transform.position;
            }

            public static void BouncyLucy()
            {
                if (lucyPhysObj == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>LUCY</color><color=grey>]</color> Enable Lucy Physics first.");
                    return;
                }
                SphereCollider collider = lucyPhysObj.GetComponent<SphereCollider>();
                collider.material.bounciness = 0.7f;
                collider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
                collider.material.dynamicFriction = 0f;
                NotificationManager.SendNotification("<color=grey>[</color><color=green>LUCY</color><color=grey>]</color> Lucy is now bouncy.");
            }

            public static void LucyFollowMe()
            {
                HalloweenGhostChaser ghost = GetNearestGhost();
                if (ghost == null)
                {
                    NotificationManager.SendNotification("<color=grey>[</color><color=red>LUCY</color><color=grey>]</color> No Lucy in this map.");
                    return;
                }
                ghost.GetView.RequestOwnership();
                if (lucyOriginalCatch < 0f)
                    lucyOriginalCatch = ghost.catchDistance;
                ghost.Allowed(true);
                ghost.followTarget = GorillaLocomotion.GTPlayer.Instance.headCollider.transform;
                ghost.targetPlayer = NetworkSystem.Instance.LocalPlayer;
                ghost.currentState = HalloweenGhostChaser.ChaseState.Chasing;
                ghost.currentSpeed = 3f;
                ghost.velocityStep = 0f;
                ghost.catchDistance = 0f;
                ghost.ResetPath();
                NotificationManager.SendNotification("<color=grey>[</color><color=green>LUCY</color><color=grey>]</color> Lucy is following you.");
            }

            private static bool spinCosmeticsActive;
            private static HarmonyLib.Harmony spinCosmeticsHarmony;
            private static readonly System.Collections.Generic.List<SpinParametricAnimation> spinCosmeticsAdded = new System.Collections.Generic.List<SpinParametricAnimation>();

            public static void Enable_SpinCosmetics()
            {
                if (spinCosmeticsActive) return;

                spinCosmeticsHarmony = new HarmonyLib.Harmony("iiReborn.SpinCosmetics");
                var original = HarmonyLib.AccessTools.Method(typeof(GorillaNetworking.CosmeticItemRegistry), "InitializeCosmetic");
                var postfix = new HarmonyLib.HarmonyMethod(typeof(Overpowered).GetMethod(nameof(Postfix_SpinCosmetics), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static));
                if (original != null && postfix != null)
                {
                    spinCosmeticsHarmony.Patch(original, null, postfix);
                }

                spinCosmeticsActive = true;

                if (GorillaTagger.Instance != null && GorillaTagger.Instance.myVRRig != null)
                {
                    GorillaTagger.Instance.myVRRig.GetComponent<VRRig>().RefreshCosmetics();
                }

                NotificationManager.SendNotification("<color=grey>[</color><color=green>SPIN</color><color=grey>]</color> All enabled cosmetics now spinning.");
            }

            public static void Disable_SpinCosmetics()
            {
                if (!spinCosmeticsActive) return;

                try
                {
                    spinCosmeticsHarmony?.UnpatchSelf();
                }
                catch { }
                spinCosmeticsHarmony = null;

                foreach (SpinParametricAnimation spin in spinCosmeticsAdded)
                {
                    if (spin != null) UnityEngine.Object.Destroy(spin);
                }
                spinCosmeticsAdded.Clear();
                spinCosmeticsActive = false;

                if (GorillaTagger.Instance != null && GorillaTagger.Instance.myVRRig != null)
                {
                    GorillaTagger.Instance.myVRRig.GetComponent<VRRig>().RefreshCosmetics();
                }

                NotificationManager.SendNotification("<color=grey>[</color><color=grey>SPIN</color><color=grey>]</color> Cosmetics restored.");
            }

            private static void Postfix_SpinCosmetics(GorillaNetworking.CosmeticItemRegistry __instance, GameObject cosmeticGObj)
            {
                if (!spinCosmeticsActive) return;
                if (__instance == null || __instance.Rig == null || cosmeticGObj == null) return;
                if (GorillaTagger.Instance == null || GorillaTagger.Instance.myVRRig == null) return;
                if (__instance.Rig != GorillaTagger.Instance.myVRRig.GetComponent<VRRig>()) return;
                if (cosmeticGObj.GetComponent<SpinParametricAnimation>() != null) return;

                SpinParametricAnimation spin = cosmeticGObj.AddComponent<SpinParametricAnimation>();
                spin.axis = Vector3.up;
                spin.WorldSpaceRotation = false;
                spin.revolutionsPerSecond = 0.5f;
                spin.timeCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
                spinCosmeticsAdded.Add(spin);
            }

            public static void NotifyState(string tag, bool on) =>
                NotificationManager.SendNotification($"<color=grey>[</color><color={(on ? "green" : "red")}>{tag}</color><color=grey>]</color> {(on ? "enabled" : "disabled")}.");

            private static void NotifyNoRoom() =>
                NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a room.");

            private static bool FloodReady() =>
                PhotonNetwork.InRoom && NetworkSystem.Instance != null;

            private static NetPlayer SafeRigPlayer(VRRig rig)
            {
                try { return rig != null ? rig.GetPlayer() : null; }
                catch { return null; }
            }

            private const int PlayerEffectTrackerBudget = 400;
            private const int TotalEventBudget = 800;
            private static readonly Dictionary<string, KeyValuePair<float, int>> governorCounters = new Dictionary<string, KeyValuePair<float, int>>();

            private static bool GovernorGate(string key, int budget)
            {
                float now = Time.time;
                if (!governorCounters.TryGetValue(key, out KeyValuePair<float, int> counter) || now - counter.Key >= 1f)
                {
                    governorCounters[key] = new KeyValuePair<float, int>(now, 1);
                    return true;
                }
                if (counter.Value >= budget)
                    return false;
                governorCounters[key] = new KeyValuePair<float, int>(counter.Key, counter.Value + 1);
                return true;
            }

            private static float rpcProtectThrottleDelay;

            private static void RPCProtectionThrottled()
            {
                if (Time.time < rpcProtectThrottleDelay) return;
                rpcProtectThrottleDelay = Time.time + 1f;
                RPCProtection();
            }

            private static bool crittersRepeatActive;
            private static float crashGunDelay;

            public static void CrittersFreeze()
            {
                if (!NetworkSystem.Instance.InRoom || crittersRepeatActive) return;
                crittersRepeatActive = true;
                CoroutineManager.instance.StartCoroutine(CrittersFreezeRoutine());
            }

            private static IEnumerator CrittersFreezeRoutine()
            {
                int lastFrozenActor = -1;
                for (int attempt = 0; attempt < 40 && crittersRepeatActive; attempt++)
                {
                    if (!PhotonNetwork.InRoom) break;
                    CrittersManager instance = CrittersManager.instance;
                    if (instance != null && instance.guard != null && instance.guard.currentOwner != null && !instance.LocalAuthority() && !instance.guard.currentOwner.IsLocal && instance.guard.currentOwner.ActorNumber != lastFrozenActor)
                    {
                        if (TryFreezeCrittersAuthority(false))
                        {
                            lastFrozenActor = instance.guard.currentOwner.ActorNumber;
                            yield return new WaitForSeconds(2.5f);
                            continue;
                        }
                    }
                    yield return new WaitForSeconds(0.5f);
                }
                crittersRepeatActive = false;
            }

            public static void CrashLobby()
            {
                if (!NetworkSystem.Instance.InRoom || !NetworkSystem.Instance.IsMasterClient) return;
                CrittersManager instance = CrittersManager.instance;
                if (instance == null || instance.guard == null) return;
                CrittersActor crittersActor = null;
                float num = float.MaxValue;
                CrittersActor[] allType = GetAllType<CrittersActor>();
                foreach (CrittersActor crittersActor2 in allType)
                {
                    if ((bool)crittersActor2 && crittersActor2.crittersActorType != CrittersActor.CrittersActorType.Grabber && crittersActor2.parentActorId == -1)
                    {
                        float num2 = Vector3.Distance(crittersActor2.transform.position, VRRig.LocalRig.transform.position);
                        if (num2 < num)
                        {
                            num = num2;
                            crittersActor = crittersActor2;
                        }
                    }
                }
                if (crittersActor == null) return;
                FireCrashLobby(instance, crittersActor.actorId);
                RPCProtection();
                CoroutineManager.instance.StartCoroutine(CrashLobbyRoutine(crittersActor.actorId));
            }

            private static int FireCrashLobby(CrittersManager manager, int actorId)
            {
                int num = 0;
                AntiCrashCritterCore.BeginLocalTransfer();
                try
                {
                    foreach (VRRig activeRig in VRRigCache.ActiveRigs)
                    {
                        if ((bool)activeRig && !activeRig.IsLocal())
                        {
                            NetPlayer playerFromVRRig = GetPlayerFromVRRig(activeRig);
                            if (playerFromVRRig != null && !playerFromVRRig.IsLocal)
                            {
                                manager.guard.TransferOwnership(playerFromVRRig);
                                manager.SendRPC("RemoteCrittersActorGrabbedby", playerFromVRRig, actorId, actorId, Quaternion.identity, Vector3.zero, false);
                                manager.SendRPC("RemoteCritterActorReleased", playerFromVRRig, actorId, false, Quaternion.identity, Vector3.zero, Vector3.zero, Vector3.zero);
                                num++;
                            }
                        }
                    }
                }
                finally
                {
                    AntiCrashCritterCore.EndLocalTransfer();
                }
                return num;
            }

            private static IEnumerator CrashLobbyRoutine(int actorId)
            {
                yield return new WaitForSeconds(0.35f);
                if (PhotonNetwork.InRoom && NetworkSystem.Instance.IsMasterClient)
                {
                    CrittersManager manager = CrittersManager.instance;
                    if (manager != null && manager.guard != null)
                    {
                        FireCrashLobby(manager, actorId);
                        RPCProtection();
                    }
                }
            }

            public static void CrashGun()
            {
                if (GetGunInput(false))
                {
                    var (hit, _) = RenderGun();
                    if (gunLocked && lockTarget != null && Time.time > crashGunDelay)
                    {
                        crashGunDelay = Time.time + 0.4f;
                        TryCrashTarget(lockTarget);
                    }
                    if (GetGunInput(true))
                    {
                        VRRig rigFromHit = GetRigFromHit(hit);
                        if ((bool)rigFromHit && !rigFromHit.IsLocal() && rigFromHit != lockTarget)
                        {
                            gunLocked = true;
                            lockTarget = rigFromHit;
                        }
                    }
                }
                else if (gunLocked)
                    gunLocked = false;
            }

            private static void TryCrashTarget(VRRig target)
            {
                if (!NetworkSystem.Instance.IsMasterClient) return;
                CrittersManager instance = CrittersManager.instance;
                if (instance == null || instance.guard == null) return;
                NetPlayer playerFromVRRig = GetPlayerFromVRRig(target);
                if (playerFromVRRig == null || playerFromVRRig.IsLocal) return;
                CrittersActor crittersActor = null;
                float num = float.MaxValue;
                CrittersActor[] allType = GetAllType<CrittersActor>();
                foreach (CrittersActor crittersActor2 in allType)
                {
                    if ((bool)crittersActor2 && crittersActor2.crittersActorType != CrittersActor.CrittersActorType.Grabber && crittersActor2.parentActorId == -1)
                    {
                        float num2 = Vector3.Distance(crittersActor2.transform.position, target.transform.position);
                        if (num2 < num)
                        {
                            num = num2;
                            crittersActor = crittersActor2;
                        }
                    }
                }
                if (crittersActor == null) return;
                AntiCrashCritterCore.BeginLocalTransfer();
                try
                {
                    instance.guard.TransferOwnership(playerFromVRRig);
                }
                finally
                {
                    AntiCrashCritterCore.EndLocalTransfer();
                }
                instance.SendRPC("RemoteCrittersActorGrabbedby", playerFromVRRig, crittersActor.actorId, crittersActor.actorId, Quaternion.identity, Vector3.zero, false);
                instance.SendRPC("RemoteCritterActorReleased", playerFromVRRig, crittersActor.actorId, false, Quaternion.identity, Vector3.zero, Vector3.zero, Vector3.zero);
                RPCProtection();
            }

            private static bool TryFreezeCrittersAuthority(bool notify)
            {
                CrittersManager instance = CrittersManager.instance;
                if (instance == null || instance.guard == null || instance.guard.currentOwner == null) return false;
                if (instance.LocalAuthority() || instance.guard.currentOwner.IsLocal) return false;
                CrittersActor crittersActor = null;
                CrittersActor crittersActor2 = null;
                float num = float.MaxValue;
                CrittersActor[] allType = GetAllType<CrittersActor>();
                foreach (CrittersActor crittersActor3 in allType)
                {
                    if (!crittersActor3 || crittersActor3.crittersActorType == CrittersActor.CrittersActorType.Grabber || crittersActor3.parentActorId != -1) continue;
                    foreach (CrittersActor crittersActor4 in allType)
                    {
                        if (crittersActor4 != crittersActor3 && (bool)crittersActor4 && crittersActor4.crittersActorType != CrittersActor.CrittersActorType.Grabber && crittersActor4.parentActorId == -1)
                        {
                            float num2 = Vector3.Distance(crittersActor3.transform.position, crittersActor4.transform.position);
                            if (num2 < num)
                            {
                                num = num2;
                                crittersActor = crittersActor3;
                                crittersActor2 = crittersActor4;
                            }
                        }
                    }
                }
                if (crittersActor == null || crittersActor2 == null || num > instance.maxGrabDistance) return false;
                NetPlayer currentOwner = instance.guard.currentOwner;
                instance.SendRPC("RemoteCrittersActorGrabbedby", currentOwner, crittersActor.actorId, crittersActor2.actorId, Quaternion.identity, Vector3.zero, false);
                instance.SendRPC("RemoteCrittersActorGrabbedby", currentOwner, crittersActor2.actorId, crittersActor.actorId, Quaternion.identity, Vector3.zero, false);
                instance.SendRPC("RemoteCritterActorReleased", currentOwner, crittersActor.actorId, false, Quaternion.identity, Vector3.zero, Vector3.zero, Vector3.zero);
                RPCProtection();
                return true;
            }
        }
    }
                if (go == null) { tr = tr.parent; continue; }
                foreach (var bb in buttons)
                {
                    if (bb == null || bb.go == null) continue;
                    if (!bb.go.activeSelf) continue;
                    if (bb.go == go)
                    {
                        btn = bb;
                        return true;
                    }
                }
                tr = tr.parent;
            }
            return false;
        }

        const float LaserAimForwardMinDot = 0.28f;

        static Vector3 PickHandPointerDirection(Transform hand, Vector3 menuWorldPos)
        {
            Vector3 towardMenu = menuWorldPos - hand.position;
            if (towardMenu.sqrMagnitude < 1e-8f)
                return hand.forward.normalized;

            Vector3 towardN = towardMenu.normalized;

            float fwdBestDot = -2f;
            Vector3 fwdBest = hand.forward;
            Vector3 f = hand.forward;
            if (f.sqrMagnitude > 1e-10f)
            {
                f.Normalize();
                float s = Vector3.Dot(f, towardN);
                fwdBestDot = s;
                fwdBest = f;
            }
            Vector3 nf = -hand.forward;
            if (nf.sqrMagnitude > 1e-10f)
            {
                nf.Normalize();
                float s = Vector3.Dot(nf, towardN);
                if (s > fwdBestDot)
                {
                    fwdBestDot = s;
                    fwdBest = nf;
                }
            }
            if (fwdBestDot >= LaserAimForwardMinDot)
                return fwdBest;

            float best = -1f;
            Vector3 pick = hand.forward;

            void Consider(Vector3 d)
            {
                if (d.sqrMagnitude < 1e-10f) return;
                d.Normalize();
                float s = Vector3.Dot(d, towardN);
                if (s > best)
                {
                    best = s;
                    pick = d;
                }
            }

            Consider(hand.forward);
            Consider(-hand.forward);
            Consider(hand.up);
            Consider(-hand.up);
            Consider(hand.right);
            Consider(-hand.right);

            if (best < 0.02f)
                return Vector3.zero;
            return pick;
        }

        static readonly Comparison<RaycastHit> _hitDistanceCompare = (a, b) => a.distance.CompareTo(b.distance);

        void UpdateLaser(Transform hand, LineRenderer lr, GameObject dot, bool isLeft)
        {
            if (hand == null || lr == null || dot == null)
            {
                if (lr != null) lr.enabled = false;
                if (dot != null) dot.SetActive(false);
                if (isLeft) _laserHoveredL = null;
                else _laserHoveredR = null;
                return;
            }

            if (_menuDisplayScale <= MenuLaserOpenThreshold || _root == null)
            {
                lr.enabled = false;
                dot.SetActive(false);
                if (isLeft) _laserHoveredL = null;
                else _laserHoveredR = null;
                return;
            }

            Vector3 origin = hand.position;
            Vector3 dir = PickHandPointerDirection(hand, _root.transform.position);
            if (dir.sqrMagnitude < 1e-10f)
            {
                lr.enabled = false;
                dot.SetActive(false);
                if (isLeft) _laserHoveredL = null;
                else _laserHoveredR = null;
                return;
            }

            Vector3 menuFwd = _root.transform.forward;
            // Reject only when the aim is clearly along the panel outward normal (away from the menu).
            // VR hand poses vary; keep this permissive so the ray still draws toward the panel.
            if (Vector3.Dot(dir, menuFwd) > 0.55f)
            {
                lr.enabled = false;
                dot.SetActive(false);
                if (isLeft) _laserHoveredL = null;
                else _laserHoveredR = null;
                return;
            }

            const float handClearance = 0.04f;
            const float menuRayLen = 12f;
            Vector3 rayOrigin = origin + dir * handClearance;

            var hits = Physics.RaycastAll(
                new Ray(rayOrigin, dir), menuRayLen, ~0, QueryTriggerInteraction.Collide);
            System.Array.Sort(hits, _hitDistanceCompare);

            MenuButton hovered = null;
            Vector3 hitPoint = rayOrigin + dir * menuRayLen;
            bool hitMenu = false;

            foreach (var hit in hits)
            {
                Transform ctr = hit.collider?.transform;
                if (!IsUnderMenuRoot(ctr)) continue;
                hitMenu = true;
                hitPoint = hit.point;
                if (TryResolveMenuButtonHit(hit, _btns, out hovered) && hovered != null)
                    break;
            }

            if (hitMenu && hovered == null && !_laserResolveDebugOnce)
            {
                _laserResolveDebugOnce = true;
                Plugin.Log?.LogDebug("Menu laser: hit under menu root but no MenuButton resolved.");
            }

            lr.enabled = true;
            lr.SetPosition(0, origin);
            if (!hitMenu)
            {
                Vector3 missEnd = rayOrigin + dir * menuRayLen;
                lr.SetPosition(1, missEnd);
                dot.SetActive(false);
                Color acLo = THEMES[_themeIdx].acc;
                _laserMat.color = new Color(acLo.r, acLo.g, acLo.b, 0.38f);
                if (isLeft) _laserHoveredL = null;
                else _laserHoveredR = null;
                return;
            }

            lr.SetPosition(1, hitPoint);

            if (hovered != null)
            {
                dot.SetActive(true);
                dot.transform.position = hitPoint;
                Color ac = THEMES[_themeIdx].acc;
                _laserMat.color = new Color(ac.r, ac.g, ac.b, 0.95f);
            }
            else
            {
                dot.SetActive(false);
                Color acLo = THEMES[_themeIdx].acc;
                _laserMat.color = new Color(acLo.r, acLo.g, acLo.b, 0.55f);
            }

            if (isLeft) _laserHoveredL = hovered;
            else _laserHoveredR = hovered;
        }

        void HideLasers()
        {
            if (_laserL != null) _laserL.enabled = false;
            if (_laserR != null) _laserR.enabled = false;
            if (_dotL != null) _dotL.SetActive(false);
            if (_dotR != null) _dotR.SetActive(false);
        }

        static bool XrHandPressed(InputDevice dev)
        {
            if (!dev.isValid) return false;
            dev.TryGetFeatureValue(CommonUsages.trigger, out float tr);
            dev.TryGetFeatureValue(CommonUsages.grip, out float gr);
            dev.TryGetFeatureValue(CommonUsages.triggerButton, out bool trB);
            dev.TryGetFeatureValue(CommonUsages.gripButton, out bool grB);
            return tr > XrPressThreshold || gr > XrPressThreshold || trB || grB;
        }

        void CheckControllerTrigger()
        {
            bool firedL = false, firedR = false;

            try
            {
                GorillaTriggerBridge.Sample(out float gL, out float gR);
                bool downL = GorillaTriggerBridge.IsPressed(gL);
                bool downR = GorillaTriggerBridge.IsPressed(gR);
                bool edgeGL = downL && !GorillaTriggerBridge.IsPressed(_prevGorillaL);
                bool edgeGR = downR && !GorillaTriggerBridge.IsPressed(_prevGorillaR);
                _prevGorillaL = gL;
                _prevGorillaR = gR;

                if (edgeGL && _laserHoveredL != null)
                {
                    Press(_laserHoveredL);
                    firedL = true;
                }
                if (edgeGR && _laserHoveredR != null)
                {
                    Press(_laserHoveredR);
                    firedR = true;
                }
            }
            catch
            {
                _prevGorillaL = _prevGorillaR = 0f;
            }

            try
            {
                bool trigL = false, trigR = false;

                var leftXr = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
                var rightXr = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
                bool xrLeftOk = leftXr.isValid;
                bool xrRightOk = rightXr.isValid;

                if (xrLeftOk || xrRightOk)
                {
                    if (xrLeftOk) trigL = XrHandPressed(leftXr);
                    if (xrRightOk) trigR = XrHandPressed(rightXr);
                }
                else
                {
                    var gp = UnityEngine.InputSystem.Gamepad.current;
                    if (gp != null)
                    {
                        trigL = gp.leftTrigger.ReadValue() > 0.7f;
                        trigR = gp.rightTrigger.ReadValue() > 0.7f;
                    }
                }

                bool edgeXL = trigL && !_prevTrigL;
                bool edgeXR = trigR && !_prevTrigR;
                _prevTrigL = trigL;
                _prevTrigR = trigR;

                if (!firedL && edgeXL && _laserHoveredL != null)
                    Press(_laserHoveredL);
                if (!firedR && edgeXR && _laserHoveredR != null)
                    Press(_laserHoveredR);
            }
            catch { }
        }

        void Click()
        {
            var cam = iiMenu.Menu.Main.TPC != null ? iiMenu.Menu.Main.TPC : Camera.main;
            if (cam == null) return;
            var ms = UnityEngine.InputSystem.Mouse.current;
            if (ms == null) return;
            Vector2 mp = ms.position.ReadValue();
            var ray = cam.ScreenPointToRay(new Vector3(mp.x, mp.y, 0f));

            if (ResolveAndPress(ray))
                return;

            if (Physics.SphereCast(ray, PickRadius, 60f, ~0, QueryTriggerInteraction.Collide))
                ResolveAndPress(ray, PickRadius);
        }

        const float PickRadius = 0.010f;

        bool ResolveAndPress(Ray ray, float radius = 0f)
        {
            var hits = radius > 0f
                ? Physics.SphereCastAll(ray, radius, 60f, ~0, QueryTriggerInteraction.Collide)
                : Physics.RaycastAll(ray, 60f, ~0, QueryTriggerInteraction.Collide);

            System.Array.Sort(hits, _hitDistanceCompare);

            for (int i = 0; i < hits.Length; i++)
            {
                if (!IsUnderMenuRoot(hits[i].collider?.transform)) continue;
                if (TryResolveMenuButtonHit(hits[i], _btns, out MenuButton mb) && mb != null)
                {
                    Press(mb);
                    return true;
                }
            }

            return false;
        }

        static void Kill(GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            Destroy(go);
        }

        void PurgeContentChildren()
        {
            if (_modsContentRoot == null) return;

            for (int i = _modsContentRoot.childCount - 1; i >= 0; i--)
                Kill(_modsContentRoot.GetChild(i).gameObject);

            _keyScratch.Clear();
            _keyScratch.AddRange(_pressFlashT.Keys);
            foreach (var btn in _keyScratch)
            {
                if (btn == null || btn.go == null)
                {
                    _pressFlashT.Remove(btn);
                    continue;
                }

                if (btn.go.transform.IsChildOf(_modsContentRoot))
                {
                    _pressFlashT.Remove(btn);
                    _rowSlideT.Remove(btn);
                    _rowBasePos.Remove(btn);
                    _btns.Remove(btn);
                    _modDynamicBtns.Remove(btn);
                }
            }
        }

        void ClearDynamicModButtons()
        {
            if (_homePanelRoot != null)
            {
                Kill(_homePanelRoot);
                _homePanelRoot = null;
            }

            foreach (var b in _modDynamicBtns)
            {
                _btns.Remove(b);
                _rowSlideT.Remove(b);
                _rowBasePos.Remove(b);
                _pressFlashT.Remove(b);
                Kill(b.go);
            }
            _modDynamicBtns.Clear();


        }

        internal void RebuildModsCategory(bool animate = true)
        {
            if (_modsContentRoot == null) return;
            ClearDynamicModButtons();
            PurgeContentChildren();
            int cat = _currentCategory;

            float y0 = _modsCH * 0.5f - RH * 0.5f - 0.006f;

            if (iiMenu.Menu.Main.isSearching)
            {
                BuildSearchFieldOverlay(y0);
                BuildSearchResults(y0);
                KickRowSlide();
                return;
            }

            int effPageSize = (cat == 0) ? (ModsPageSize - 1) : ModsPageSize;

            if (cat == 0)
            {
                BuildSearchBar(y0);
                y0 -= (RH + RG) * 1.15f;
            }

            var matrix = Buttons.buttons;
            if (matrix == null || cat < 0 || cat >= matrix.Length) return;
            var list = matrix[cat];
            if (list == null || list.Length == 0) return;

            int rowIdx = 0;
            int total = list.Length;
            int pageCount = Mathf.Max(1, Mathf.CeilToInt(total / (float)effPageSize));
            _modsPage = Mathf.Clamp(_modsPage, 0, pageCount - 1);
            int pageStart = _modsPage * effPageSize;
            int pageCountRows = Mathf.Min(effPageSize, total - pageStart);

            for (int i = pageStart; i < pageStart + pageCountRows; i++)
            {
                var info = list[i];

                if (info.navTarget != int.MinValue && info.navTarget == cat)
                    continue;

                string title;
                title = string.IsNullOrEmpty(info.overlapText) ? info.buttonText : info.overlapText;

                string desc = info.toolTip ?? "";
                bool isReturnRow = info.buttonText.IndexOf("return to", StringComparison.OrdinalIgnoreCase) >= 0;
                bool isRealToggle = info.isTogglable
                    && (info.enableMethod != null || info.disableMethod != null);
                int tk = ModToggleKey(cat, i);
                if (isRealToggle && !_modToggleState.ContainsKey(tk))
                    _modToggleState[tk] = info.enabled;

                float rowY = Y(y0, rowIdx);
                rowIdx++;

                if (isReturnRow)
                {
                    MenuButton btn = null;
                    System.Action act = () => info.method?.Invoke();

                    btn = Row(_modsContentRoot, "m" + i, rowY, _modsCW, -1, title, desc, null, null, act);
                    _modDynamicBtns.Add(btn);
                }
                else if (isRealToggle)
                {
                    var btn = TR(_modsContentRoot, "m" + i, rowY, _modsCW, -1, title, desc,
                        () =>
                        {
                            bool on = _modToggleState[tk];
                            if (on)
                            {
                                info.disableMethod?.Invoke();
                                _modToggleState[tk] = false;
                                info.enabled = false;
                            }
                            else
                            {
                                info.enableMethod?.Invoke();
                                _modToggleState[tk] = true;
                                info.enabled = true;
                            }
                        },
                        () => _modToggleState[tk],
                        false, false);
                    _modDynamicBtns.Add(btn);
                }
                else
                {
                    MenuButton btn = null;
                    System.Action act = () => info.method?.Invoke();

                    btn = Row(_modsContentRoot, "m" + i, rowY, _modsCW, -1, title, desc, null, null, act);
                    _modDynamicBtns.Add(btn);
                }
            }

            RefreshModsPager(pageCount);
            if (!pagerLogged) { pagerLogged = true; Debug.Log("[ii Reborn] mods pager ready. cat=" + cat + " rows=" + total + " pages=" + pageCount + " root=" + (_modsPagerRoot != null)); }

            if (animate)
                KickRowSlide();
        }

        void BuildModsPager(int pageCount)
        {
            for (int i = _modsPagerBtns.Count - 1; i >= 0; i--)
            {
                MenuButton old = _modsPagerBtns[i];
                _btns.Remove(old);
                Kill(old.go);
                _modsPagerBtns.RemoveAt(i);
            }

            if (_modsPageLabel != null)
            {
                Kill(_modsPageLabel.gameObject);
                _modsPageLabel = null;
            }

            float y = -_modsCH * 0.5f + ModsPagerHeight * 0.5f + 0.004f;
            float bw = 0.048f;
            float gap = 0.006f;
            float halfW = _modsCW * 0.5f - 0.008f;
            float slot = bw * 0.5f + gap * 0.5f;

            MenuButton Add(string name, float x, string glyph, System.Action act)
            {
                MenuButton btn = HBtn(_modsContentRoot, name, x, y, bw, ModsPagerHeight,
                    glyph, _mPAGER, TS_BTN * 1.15f);
                btn.onPress = act;
                _btns.Add(btn);
                _modsPagerBtns.Add(btn);
                return btn;
            }

            Add("MFirst", -halfW + slot, "|◀", () =>
            {
                if (_modsPage == 0) return;
                _modsPage = 0;
                RebuildModsCategory();
                PlaySound(SoundId.TabSwitch);
            });

            Add("MPrev", -halfW + slot * 3f, "◀", () =>
            {
                if (_modsPage <= 0) return;
                _modsPage--;
                RebuildModsCategory();
                PlaySound(SoundId.TabSwitch);
            });

            Add("MNext", halfW - slot * 3f, "▶", () =>
            {
                if (_modsPage >= pageCount - 1) return;
                _modsPage++;
                RebuildModsCategory();
                PlaySound(SoundId.TabSwitch);
            });

            Add("MLast", halfW - slot, "▶|", () =>
            {
                if (_modsPage >= pageCount - 1) return;
                _modsPage = pageCount - 1;
                RebuildModsCategory();
                PlaySound(SoundId.TabSwitch);
            });

            _modsPageLabel = TM(_modsContentRoot, "MLabel",
                (_modsPage + 1) + " / " + pageCount,
new Vector3(0f, y, -0.004f), TS_ROW * 0.9f, THEMES[_themeIdx].sub, TextAnchor.MiddleCenter);
        }

        float _modsCW, _modsCH;

        public void ApplyExternalTheme(Color bg, Color sb, Color bar, Color row, Color acc,
            Color txt, Color sub, Color onC, Color offC, Color red, Color dark)
        {
            int index = Mathf.Clamp(_themeIdx, 0, THEMES.Length - 1);

            ThemePreset t = THEMES[index];
            t.bg = bg; t.sb = sb; t.bar = bar; t.row = row; t.acc = acc;
            t.txt = txt; t.sub = sub; t.on_c = onC; t.off_c = offC;
            t.red = red; t.grn = acc; t.dark = dark;

            THEMES[index] = t;

            ApplyTheme(t);
            ApplyModRowThemeColorsForAll();
            RefreshSidebarHighlights();
        }

        void ApplyModRowThemeColorsForAll()
        {
            var t = THEMES[Mathf.Clamp(_themeIdx, 0, THEMES.Length - 1)];

            if (_homePanelRoot != null)
                ApplyModRowThemeColors(_homePanelRoot.transform, t);

            foreach (var b in _modDynamicBtns)
                if (b != null && b.go != null)
                    ApplyModRowThemeColors(b.go.transform, t);

            if (_modsPageLabel != null)
                _modsPageLabel.color = t.sub;

            if (_mPAGER != null) _mPAGER.color = Color.Lerp(t.row, t.acc, 0.26f);
        }

        void BuildModsContent(Transform p, float cW, float cH)
        {
            _modsCW = cW;
            _modsCH = cH;
            var rootGo = Anchor(p, "ModsRoot", Vector3.zero);
            _modsContentRoot = rootGo.transform;
            BuildModsPager();
            RebuildModsCategory();
        }

        void RefreshModsPager(int pageCount)
        {
            _modsPageCount = pageCount;

            bool show = pageCount > 1;
            int pages = Mathf.Max(1, pageCount);

            if (_modsPageLabel != null)
                _modsPageLabel.text = (_modsPage + 1) + " / " + pages;

            foreach (MenuButton btn in _modsPagerBtns)
            {
                if (btn == null || btn.go == null) continue;
                btn.go.SetActive(show);
            }
        }

        void BuildModsPager()
        {
            if (_modsPagerBtns.Count > 0)
                return;

            _modsPagerRoot = Anchor(_modsContentRoot.parent, "ModsPager", Vector3.zero).transform;

            float y = -_modsCH * 0.5f + ModsPagerHeight * 0.5f + 0.004f;
            float bw = 0.048f;
            float gap = 0.006f;
            float halfW = _modsCW * 0.5f - 0.008f;
            float slot = bw * 0.5f + gap * 0.5f;

            MenuButton Add(string name, float x, string glyph, System.Action act)
            {
                MenuButton btn = HBtn(_modsPagerRoot, name, x, y, bw, ModsPagerHeight,
                    glyph, _mPAGER, TS_BTN * 1.15f);
                btn.onPress = act;
                _btns.Add(btn);
                _modsPagerBtns.Add(btn);
                return btn;
            }

            Add("MFirst", -halfW + slot, "|◀", () => GoToModPage(0));
            Add("MPrev", -halfW + slot * 3f, "◀", () => GoToModPage(_modsPage - 1));
            Add("MNext", halfW - slot * 3f, "▶", () => GoToModPage(_modsPage + 1));
            Add("MLast", halfW - slot, "▶|", () => GoToModPage(_modsPageCount - 1));

            _modsPageLabel = TM(_modsPagerRoot, "MLabel", "1 / 1",
                new Vector3(0f, y, -0.004f), TS_ROW * 0.9f, THEMES[_themeIdx].sub,
                TextAnchor.MiddleCenter);
        }

        void GoToModPage(int target)
        {
            int clamped = Mathf.Clamp(target, 0, Mathf.Max(0, _modsPageCount - 1));

            if (clamped == _modsPage)
                return;

            _modsPage = clamped;
            RebuildModsCategory();
            PlaySound(SoundId.TabSwitch);
        }

        float Y(float y0, float i) => y0 - i * (RH + RG);

        MenuButton Row(Transform p, string n, float y, float cW, int tab,
            string title, string desc,
            Action press, Func<bool> state, Action action = null)
        {
            float rW = cW - 0.008f;
            var anc = Anchor(p, n, new Vector3(0f, y, 0f));

            Material rowMat = new Material(_mROW.shader) { color = THEMES[_themeIdx].row };

            Cube(anc.transform, "Bg", Vector3.zero,
                 new Vector3(rW, RH, 0.007f), rowMat);

            Color edgeLight = new Material(_mROW.shader).color;
            edgeLight = Color.Lerp(THEMES[_themeIdx].row, THEMES[_themeIdx].bar, 0.55f);

            Cube(anc.transform, "EdgeHi", new Vector3(0f, RH * 0.5f - 0.0011f, -0.0035f),
                 new Vector3(rW - 0.024f, 0.0016f, 0.001f),
                 new Material(_mROW.shader) { color = edgeLight });

            Cube(anc.transform, "EdgeLo", new Vector3(0f, -RH * 0.5f + 0.0011f, -0.0035f),
                 new Vector3(rW - 0.012f, 0.0016f, 0.001f), _mDark);

            Cube(anc.transform, "Bar", new Vector3(-rW * 0.5f + 0.003f, 0f, -0.0035f),
                 new Vector3(0.004f, RH * 0.62f, 0.002f), _mACC);
            float rHalf = RH * 0.5f;
            TM(anc.transform, "T", title,
               new Vector3(-rW * 0.5f + 0.014f, rHalf * 0.34f, -0.004f),
               TS_ROW, THEMES[_themeIdx].txt, TextAnchor.MiddleLeft);
            TM(anc.transform, "D", desc,
               new Vector3(-rW * 0.5f + 0.014f, -rHalf * 0.42f, -0.004f),
               TS_DESC, THEMES[_themeIdx].sub, TextAnchor.MiddleLeft);
            var col = anc.AddComponent<BoxCollider>();
            col.isTrigger = true; col.size = new Vector3(rW, RH, 0.060f);
            var rb = anc.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            var btn = new MenuButton { go = anc, tab = tab, rowBgRend = anc.transform.Find("Bg")?.GetComponent<Renderer>() };
            btn.onPress = action ?? press; btn.isOn = state;
            anc.AddComponent<MenuButtonCollider>().Set(btn, this);
            btn.neutralToggleRow = false;
            _btns.Add(btn);
            return btn;
        }

        MenuButton TR(Transform p, string n, float y, float cW, int tab,
            string title, string desc, Action rowPress, Func<bool> state,
            bool neutralRow = false, bool suppressToggleStatus = false)
        {
            var btn = Row(p, n, y, cW, tab, title, desc, rowPress, state);
            btn.neutralToggleRow = neutralRow;
            btn.suppressToggleStatus = suppressToggleStatus;
            float rW = cW - 0.008f;
            float pW = 0.050f, pH = 0.023f;
            var pAnc = Anchor(btn.go.transform, "PillAnc", new Vector3(rW * 0.5f - 0.028f, 0f, -0.004f));
            Cube(pAnc.transform, "Pill", Vector3.zero, new Vector3(pW - pH, pH, 0.005f), _mOff);
            btn.pillRend = pAnc.transform.Find("Pill")?.GetComponent<Renderer>();
            PillCap(pAnc.transform, "CapL", new Vector3(-(pW - pH) * 0.5f, 0f, 0f), pH * 1.04f, _mOff);
            PillCap(pAnc.transform, "CapR", new Vector3((pW - pH) * 0.5f, 0f, 0f), pH * 1.04f, _mOff);
            PillCap(pAnc.transform, "Dot", new Vector3(-(pW - pH) * 0.5f, 0f, -0.001f), pH * 0.68f,
                new Material(Shader.Find("Unlit/Color") ?? Shader.Find("GUI/Text Shader")) { color = Color.white });

            if (!suppressToggleStatus)
            {
                TM(btn.go.transform, "St", "OFF",
                   new Vector3(rW * 0.5f - 0.086f, -RH * 0.015f, -0.004f),
                   TS_ROW * 0.9f, THEMES[_themeIdx].sub, TextAnchor.MiddleRight);
                btn.statusTM = btn.go.transform.Find("St").GetComponent<TextMesh>();
            }
            else btn.statusTM = null;

            var titleTm = btn.go.transform.Find("T")?.GetComponent<TextMesh>();
            if (titleTm != null)
            {
                var lp = titleTm.transform.localPosition;
                lp.x = -rW * 0.5f + 0.012f;
                titleTm.transform.localPosition = lp;
                titleTm.characterSize = TS_ROW * 0.88f * 0.5f;
            }

            return btn;
        }

        static Mesh _sharedDiskMesh;

        /// <summary>Unit-diameter flat disc in XY, +Z normal — UVs map square texture to a circular crop (Discord-style).</summary>
        static Mesh SharedDiskMesh()
        {
            if (_sharedDiskMesh != null) return _sharedDiskMesh;
            const int segments = 64;
            var m = new Mesh { name = "iiMenu.CanvasMenuUIAvatarDisk" };
            var verts = new Vector3[segments + 1];
            var uvs = new Vector2[segments + 1];
            var norms = new Vector3[segments + 1];
            verts[0] = Vector3.zero;
            uvs[0] = new Vector2(0.5f, 0.5f);
            norms[0] = Vector3.forward;
            const float r = 0.5f;
            for (int i = 0; i < segments; i++)
            {
                float ang = (i / (float)segments) * Mathf.PI * 2f;
                float x = Mathf.Cos(ang) * r;
                float y = Mathf.Sin(ang) * r;
                verts[i + 1] = new Vector3(x, y, 0f);
                uvs[i + 1] = new Vector2(0.5f + x, 0.5f + y);
                norms[i + 1] = Vector3.forward;
            }
            var tris = new int[segments * 3];
            for (int i = 0; i < segments; i++)
            {
                tris[i * 3] = 0;
                tris[i * 3 + 1] = 1 + i;
                tris[i * 3 + 2] = 1 + ((i + 1) % segments);
            }
            m.vertices = verts;
            m.uv = uvs;
            m.normals = norms;
            m.triangles = tris;
            m.RecalculateBounds();
            _sharedDiskMesh = m;
            return m;
        }

        static GameObject Anchor(Transform p, string n, Vector3 lp)
        { var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = lp; return g; }

        static GameObject Cube(Transform p, string n, Vector3 lp, Vector3 sc, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(g.GetComponent<Collider>());
            g.name = n; g.transform.SetParent(p, false);
            g.transform.localPosition = lp; g.transform.localScale = sc;
            g.GetComponent<Renderer>().material = m; return g;
        }

        static GameObject PillCap(Transform p, string n, Vector3 lp, float d, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(g.GetComponent<Collider>());
            g.name = n; g.transform.SetParent(p, false);
            g.transform.localPosition = lp;
            g.transform.localScale = new Vector3(d, d, 0.005f);
            g.GetComponent<Renderer>().material = m; return g;
        }

        static GameObject RoundDot(Transform p, string n, Vector3 lp, float d, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(g.GetComponent<Collider>());
            g.name = n; g.transform.SetParent(p, false);
            g.transform.localPosition = lp;
            g.transform.localScale = new Vector3(d, d, 0.006f);
            g.GetComponent<Renderer>().material = m; return g;
        }

        MenuButton HBtn(Transform p, string n, float x, float y, float w, float h, string lbl, Material m, float ts)
        {
            var anc = Anchor(p, n, new Vector3(x, y, -0.004f));
            Cube(anc.transform, "Bg", Vector3.zero, new Vector3(w, h, 0.006f), m);
            var col = anc.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(w, h, 0.060f);
            col.center = new Vector3(0f, 0f, -0.004f);
            var rb = anc.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            TM(anc.transform, n + "L", lbl, new Vector3(0f, 0f, -0.004f), ts, Color.white, TextAnchor.MiddleCenter);
            var btn = new MenuButton { go = anc };
            anc.AddComponent<MenuButtonCollider>().Set(btn, this);
            return btn;
        }

        TextMesh TM(Transform p, string n, string txt, Vector3 lp, float cs, Color col, TextAnchor anchor)
        {
            return TM(p, n, txt, lp, cs, col, anchor, null);
        }

        TextMesh TM(Transform p, string n, string txt, Vector3 lp, float cs, Color col, TextAnchor anchor, Font fontOverride)
        {
            var g = new GameObject(n); g.transform.SetParent(p, false);
            g.transform.localPosition = lp; g.transform.localRotation = Quaternion.identity;
            g.transform.localScale = Vector3.one;
            var tm = g.AddComponent<TextMesh>();
            tm.text = txt; tm.fontSize = 200; tm.characterSize = cs * 0.5f;
            tm.color = col; tm.anchor = anchor; tm.alignment = TextAlignment.Left; tm.richText = true;
            Font f = fontOverride ?? _font;
            if (f != null) tm.font = f;
            var mr = g.GetComponent<MeshRenderer>();
            if (f != null) mr.material = f.material;
            mr.sortingOrder = 30; return tm;
        }

        void KickRowSlide()
        {
            var visible = new System.Collections.Generic.List<MenuButton>();
            foreach (var b in _modDynamicBtns)
                visible.Add(b);

            visible.Sort((a, b2) =>
                b2.go.transform.localPosition.y.CompareTo(
                 a.go.transform.localPosition.y));

            for (int i = 0; i < visible.Count; i++)
            {
                var btn = visible[i];
                _rowSlideT[btn] = -(i * RowSlideCascade);
                if (!_rowBasePos.ContainsKey(btn))
                    _rowBasePos[btn] = btn.go.transform.localPosition;
            }
        }

        void UpdateRowSlides(float dt)
        {
            _keyScratch.Clear();
            _keyScratch.AddRange(_rowSlideT.Keys);
            foreach (var btn in _keyScratch)
            {
                if (btn.go == null) continue;
                _rowSlideT[btn] += dt;
                float t = Mathf.Clamp01(_rowSlideT[btn]);
                float ease = 1f - (1f - t) * (1f - t) * (1f - t);

                if (_rowBasePos.TryGetValue(btn, out Vector3 baseP))
                {
                    float offsetX = Mathf.Lerp(RowSlideOffset, 0f, ease);
                    btn.go.transform.localPosition = new Vector3(
                        baseP.x + offsetX, baseP.y, baseP.z);
                }

                if (t >= 1f) _rowSlideT.Remove(btn);
            }
        }

        void UpdatePressFlash(float dt)
        {
            if (_pressFlashT.Count == 0)
                return;

            _keyScratch.Clear();
            _keyScratch.AddRange(_pressFlashT.Keys);
            foreach (var btn in _keyScratch)
            {
                if (btn == null || btn.go == null)
                {
                    _pressFlashT.Remove(btn);
                    if (_pressFlashBase.TryGetValue(btn, out Color dead)) _pressFlashBase.Remove(btn);
                    continue;
                }

                _pressFlashT[btn] -= dt * 6f;
                float f = Mathf.Clamp01(_pressFlashT[btn]);

                var bgRend = btn.go.transform.Find("Bg")?.GetComponent<Renderer>();

                if (bgRend != null && !_pressFlashBase.ContainsKey(btn))
                    _pressFlashBase[btn] = bgRend.material.color;

                bool toggleRow = btn.pillRend != null;
                if (bgRend != null && !toggleRow)
                {
                    Color flashCol = Color.Lerp(THEMES[_themeIdx].row, THEMES[_themeIdx].acc, f * 0.35f);
                    bgRend.material.color = flashCol;
                }

                if (_pressFlashT[btn] <= 0f)
                {
                    if (bgRend != null && _pressFlashBase.TryGetValue(btn, out Color baseColor))
                        bgRend.material.color = baseColor;

                    _pressFlashBase.Remove(btn);
                    _pressFlashT.Remove(btn);
                }
            }
        }

        readonly Dictionary<MenuButton, Color> _pressFlashBase = new Dictionary<MenuButton, Color>();

        readonly List<string> _featureHudScratch = new List<string>(32);
        static Texture2D _hudWhite;

        static void HudFill(Rect r, Color c)
        {
            Color p = GUI.color;
            GUI.color = c;
            if (_hudWhite == null)
            {
                _hudWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _hudWhite.SetPixel(0, 0, Color.white);
                _hudWhite.Apply(false, true);
            }
            GUI.DrawTexture(r, _hudWhite);
            GUI.color = p;
        }

        void OnGUI()
        {

            var th = THEMES[_themeIdx];
            Color hudAccent = new Color(th.acc.r, th.acc.g, th.acc.b, 0.45f);
            Color hudTxt = new Color(th.txt.r, th.txt.g, th.txt.b, 0.96f);
            Color hudSub = new Color(th.sub.r, th.sub.g, th.sub.b, 0.92f);

            CollectEnabledFeatureLabels(_featureHudScratch);
            GUI.depth = -125;
            const float listW = 268f;
            const float lineH = 23f;
            const float titleH = 22f;
            float lx = 12f;
            float ly = 10f;
            int n = _featureHudScratch.Count;

            var hdr = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                alignment = TextAnchor.UpperLeft,
                fontStyle = FontStyle.Bold
            };
            hdr.normal.textColor = hudTxt;

            var rowSt = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false
            };
            rowSt.normal.textColor = hudTxt;

            GUI.Label(new Rect(lx, ly, listW, titleH), "Array List", hdr);

            Color sepCol = new Color(th.acc.r, th.acc.g, th.acc.b, 0.55f);
            float sepY = ly + titleH + 6f;
            HudFill(new Rect(lx, sepY, listW, 1f), sepCol);

            const float accentBarW = 3f;
            float rowTop = sepY + 12f;
            Color barCol = new Color(hudAccent.r * 1.1f, hudAccent.g * 1.1f, hudAccent.b * 1.15f, 0.75f);

            for (int i = 0; i < n; i++)
            {
                float ry = rowTop + i * lineH;
                float innerBarH = lineH - 6f;
                HudFill(new Rect(lx, ry + 3f, accentBarW, innerBarH), barCol);
                GUI.Label(new Rect(lx + accentBarW + 10f, ry, listW - accentBarW - 12f, lineH),
                    _featureHudScratch[i], rowSt);
            }

            if (n == 0)
            {
                float ry = rowTop;
                float innerBarH = lineH - 6f;
                HudFill(new Rect(lx, ry + 3f, accentBarW, innerBarH), barCol);
                var empty = new GUIStyle(rowSt);
                empty.fontStyle = FontStyle.Italic;
                empty.normal.textColor = hudSub;
                GUI.Label(new Rect(lx + accentBarW + 10f, ry, listW - accentBarW - 12f, lineH),
                    "No modules enabled", empty);
            }

            GUI.depth = -120;
            int fps = Mathf.Max(0, Mathf.RoundToInt(1f / Mathf.Max(Time.unscaledDeltaTime, 1e-5f)));
            string pingStr = TryHudPing();
            float sw = Screen.width;
            float barW = Mathf.Clamp(sw * 0.42f, 280f, 520f);
            float barH = 28f;
            float x = (sw - barW) * 0.5f;
            float y = 8f;

            Color menuFace = new Color(
                Mathf.Lerp(th.bg.r, th.row.r, 0.52f),
                Mathf.Lerp(th.bg.g, th.row.g, 0.52f),
                Mathf.Lerp(th.bg.b, th.row.b, 0.52f), 0.97f);
            Color menuBorder = new Color(th.bar.r, th.bar.g, th.bar.b, 0.94f);
            Color menuAccentLine = new Color(th.acc.r, th.acc.g, th.acc.b, 0.5f);
            Color menuShadow = new Color(th.dark.r, th.dark.g, th.dark.b, 0.45f);

            HudFill(new Rect(x + 2f, y + 3f, barW, barH), menuShadow);
            HudFill(new Rect(x - 1f, y - 1f, barW + 2f, barH + 2f), menuBorder);
            HudFill(new Rect(x, y, barW, barH), menuFace);
            HudFill(new Rect(x + 1f, y + 1f, barW - 2f, 1f), new Color(1f, 1f, 1f, 0.07f));
            HudFill(new Rect(x + 4f, y + 2f, 2f, barH - 4f), new Color(th.acc.r, th.acc.g, th.acc.b, 0.65f));
            HudFill(new Rect(x + 4f, y + barH - 2f, barW - 8f, 1f), menuAccentLine);

            const string wideSep = "      \u00B7      ";
            string barLine = "\u25C6" + wideSep + PluginInfo.Name + wideSep + "v" + PluginInfo.Version
                + wideSep + pingStr + wideSep + fps + " FPS";

            var barSt = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            barSt.normal.textColor = hudTxt;
            barSt.padding = new RectOffset(14, 14, 2, 2);
            GUI.Label(new Rect(x, y, barW, barH), barLine, barSt);
        }

        static string TryHudPing()
        {
            try
            {
                return global::Photon.Pun.PhotonNetwork.GetPing() + " ms";
            }
            catch
            {
                return "\u2014 ms";
            }
        }
    }
}
 