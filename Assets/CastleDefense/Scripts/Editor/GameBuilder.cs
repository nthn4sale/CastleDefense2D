using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Menu: Castle Defense > Build Game.
/// Creates placeholder sprites, the 10 UnitData assets and both scenes (MainMenu + Battle),
/// and registers the scenes in the build list.
/// Re-running is safe for your work in Art/ and Units/: existing sprites and UnitData assets
/// are NOT overwritten. The two scenes ARE rebuilt from scratch.
/// </summary>
public static class GameBuilder
{
    const string Root = "Assets/CastleDefense";
    const string ArtDir = Root + "/Art";
    const string PlayerUnitDir = Root + "/Units/Player";
    const string EnemyUnitDir = Root + "/Units/Enemy";
    const string SceneDir = Root + "/Scenes";
    const string MenuScenePath = SceneDir + "/" + SceneNames.MainMenu + ".unity";
    const string BattleScenePath = SceneDir + "/" + SceneNames.Battle + ".unity";

    static Font font;
    static Sprite pixel, circle, roundBox, cardBox, uiCircle, iconPause, castleBlue, castleRed;

    static readonly Color Yellow = new Color(1f, 0.8f, 0.15f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.25f);
    static readonly Color Wood = new Color(0.45f, 0.3f, 0.19f);
    static readonly Color DarkWood = new Color(0.32f, 0.2f, 0.12f);
    static readonly Color Cream = new Color(0.96f, 0.91f, 0.78f);

    [MenuItem("Castle Defense/Build Game")]
    public static void Build()
    {
        foreach (var d in new[] { ArtDir, PlayerUnitDir, EnemyUnitDir, SceneDir }) Directory.CreateDirectory(d);
        AssetDatabase.Refresh();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        MakeCommonArt();
        var (playerDeck, enemies) = MakeUnits();

        BuildMainMenuScene();
        BuildBattleScene(playerDeck, enemies);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(BattleScenePath, true),
        };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(MenuScenePath);
        Debug.Log("[Castle Defense] Game built. Open MainMenu and press Play!");
    }

    // =====================================================================
    // Art + units
    // =====================================================================

    static void MakeCommonArt()
    {
        var center = new Vector2(0.5f, 0.5f);
        pixel = MakeSprite("Pixel", 4, 4, (x, y) => Color.white, center, 4);
        circle = MakeSprite("Circle", 128, 128, (x, y) => new Color(1, 1, 1, DiscA(x, y, 64, 64, 63)), center, 128);
        roundBox = MakeSprite("UI_RoundBox", 64, 64, (x, y) => RoundBoxPixel(x, y, 64, 64, 20, 0), center, 100, 24);
        cardBox = MakeSprite("UI_CardBox", 64, 64, (x, y) => RoundBoxPixel(x, y, 64, 64, 20, 6), center, 100, 24);
        uiCircle = MakeSprite("UI_Circle", 128, 128, (x, y) => OutlinedDisc(x, y, 64, 64, 62, 6), center, 128);
        iconPause = MakeSprite("Icon_Pause", 64, 64, PausePixel, center, 64);
        castleBlue = MakeSprite("Castle_Player_Blue", 256, 320, (x, y) => CastlePixel(x, y, 256, 320,
            new Color(0.55f, 0.66f, 0.92f), new Color(0.15f, 0.3f, 0.85f)), new Vector2(0.5f, 0f), 100);
        castleRed = MakeSprite("Castle_Enemy_Red", 256, 320, (x, y) => CastlePixel(x, y, 256, 320,
            new Color(0.88f, 0.5f, 0.45f), new Color(0.6f, 0.08f, 0.08f)), new Vector2(0.5f, 0f), 100);
    }

    static (UnitData[] deck, UnitData[] enemies) MakeUnits()
    {
        Sprite Char(string n, int w, int h, Color body, Color accent, Color eyes) =>
            MakeSprite(n, w, h, (x, y) => CharacterPixel(x, y, w, h, body, accent, eyes), new Vector2(0.5f, 0f), 100);

        var arrow = MakeSprite("Projectile_Arrow", 48, 8, (x, y) => ArrowPixel(x, y, 48, 8, new Color(0.55f, 0.38f, 0.2f)), new Vector2(0.5f, 0.5f), 100);
        var bolt = MakeSprite("Projectile_Bolt", 36, 8, (x, y) => ArrowPixel(x, y, 36, 8, new Color(0.25f, 0.22f, 0.2f)), new Vector2(0.5f, 0.5f), 100);
        Color black = Color.black, red = new Color(1f, 0.25f, 0.15f);

        // ----- player units -----     file           name             sprite                                                                        hp   dmg  int  range speed cost  cd   height width
        var deck = new[]
        {
            Unit(PlayerUnitDir, "MilitiaSpear", "Militia Spear", Char("Player_MilitiaSpear", 100, 115, new Color(0.75f, 0.8f, 0.95f), new Color(0.55f, 0.4f, 0.25f), black), 110, 12, 1.0f, 0.6f, 1.6f, 50, 2f, 0.9f, 0.6f),
            Unit(PlayerUnitDir, "Archer", "Archer", Char("Player_Archer", 100, 120, new Color(0.45f, 0.65f, 0.95f), new Color(0.25f, 0.5f, 0.3f), black), 70, 14, 1.4f, 3.5f, 1.4f, 100, 4f, 0.95f, 0.6f, arrow),
            Unit(PlayerUnitDir, "Shieldman", "Shieldman", Char("Player_Shieldman", 130, 125, new Color(0.62f, 0.66f, 0.76f), new Color(0.3f, 0.4f, 0.8f), black), 450, 8, 1.3f, 0.3f, 1.1f, 150, 6f, 1.0f, 0.8f),
            Unit(PlayerUnitDir, "Paladin", "Paladin", Char("Player_Paladin", 120, 150, new Color(0.92f, 0.92f, 0.97f), new Color(1f, 0.8f, 0.25f), black), 550, 40, 1.3f, 0.5f, 1.3f, 300, 12f, 1.2f, 0.8f),
            Unit(PlayerUnitDir, "Warlord", "Warlord", Char("Player_Warlord", 150, 175, new Color(0.2f, 0.32f, 0.72f), new Color(0.85f, 0.2f, 0.2f), black), 1400, 95, 1.8f, 0.7f, 1.0f, 600, 25f, 1.45f, 1.0f),
        };

        // ----- enemy units (cost/cooldown unused: the AI spawns on its own timers) -----
        var enemies = new[]
        {
            Unit(EnemyUnitDir, "GoblinSpear", "Goblin Spear", Char("Enemy_GoblinSpear", 95, 90, new Color(0.55f, 0.8f, 0.35f), new Color(0.5f, 0.35f, 0.2f), black), 80, 9, 1.0f, 0.5f, 1.7f, 0, 0f, 0.75f, 0.6f),
            Unit(EnemyUnitDir, "OrcSword", "Orc Sword", Char("Enemy_OrcSword", 115, 125, new Color(0.35f, 0.6f, 0.3f), new Color(0.45f, 0.45f, 0.5f), black), 220, 20, 1.2f, 0.4f, 1.3f, 0, 0f, 1.05f, 0.75f),
            Unit(EnemyUnitDir, "OrcCrossbow", "Orc Crossbow", Char("Enemy_OrcCrossbow", 110, 120, new Color(0.45f, 0.6f, 0.3f), new Color(0.4f, 0.3f, 0.2f), black), 120, 20, 1.6f, 3.2f, 1.2f, 0, 0f, 1.0f, 0.7f, bolt),
            Unit(EnemyUnitDir, "BlackOrcMace", "Black Orc Mace", Char("Enemy_BlackOrcMace", 130, 145, new Color(0.22f, 0.27f, 0.22f), new Color(0.6f, 0.1f, 0.1f), red), 600, 45, 1.5f, 0.5f, 1.0f, 0, 0f, 1.25f, 0.9f),
            Unit(EnemyUnitDir, "OrcJuggernaut", "Orc Juggernaut", Char("Enemy_OrcJuggernaut", 180, 190, new Color(0.3f, 0.45f, 0.25f), new Color(0.35f, 0.35f, 0.4f), red), 1800, 110, 2.2f, 0.6f, 0.7f, 0, 0f, 1.7f, 1.3f),
        };
        return (deck, enemies);
    }

    static UnitData Unit(string dir, string file, string name, Sprite sprite, int hp, int dmg, float interval, float range,
                         float speed, int cost, float cooldown, float height, float width, Sprite projectile = null)
    {
        string path = $"{dir}/{file}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<UnitData>(path);
        if (existing != null) return existing; // keep the user's changes

        var d = ScriptableObject.CreateInstance<UnitData>();
        d.displayName = name; d.sprite = sprite; d.spriteFacesRight = true;
        d.maxHealth = hp; d.damage = dmg; d.attackInterval = interval; d.range = range; d.moveSpeed = speed;
        d.cost = cost; d.spawnCooldown = cooldown; d.height = height; d.width = width;
        d.projectileSprite = projectile;
        AssetDatabase.CreateAsset(d, path);
        return d;
    }

    // =====================================================================
    // Scenes
    // =====================================================================

    static void SetupCameraAndWorld(bool withCastleComponents, out Castle player, out Castle enemy)
    {
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.36f, 0.68f, 0.96f);
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        camGo.AddComponent<UniversalAdditionalCameraData>();
        camGo.AddComponent<CameraFit>();

        // URP 2D uses lit sprites: without a light everything renders black
        var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.intensity = 1f;

        var env = new GameObject("Environment").transform;
        foreach (var c in new[] { new Vector3(-4.5f, 3.4f), new Vector3(2.5f, 3.8f), new Vector3(6f, 2.6f), new Vector3(-1f, 1.9f) })
            for (int i = 0; i < 3; i++)
                Quad("Cloud", env, circle, Color.white, c + new Vector3(i * 0.6f - 0.6f, i == 1 ? 0.25f : 0f),
                     new Vector2(i == 1 ? 1.2f : 0.9f, i == 1 ? 1f : 0.75f), -70);
        Quad("Mountain", env, circle, new Color(0.42f, 0.58f, 0.86f), new Vector3(-5f, -3f), new Vector2(9f, 7f), -60);
        Quad("Mountain", env, circle, new Color(0.45f, 0.6f, 0.88f), new Vector3(4f, -3.3f), new Vector2(11f, 7.5f), -60);
        Quad("Hill", env, circle, new Color(0.4f, 0.72f, 0.45f), new Vector3(-6f, -3.2f), new Vector2(10f, 6f), -50);
        Quad("Hill", env, circle, new Color(0.36f, 0.68f, 0.42f), new Vector3(1f, -3.4f), new Vector2(12f, 6f), -50);
        Quad("Hill", env, circle, new Color(0.4f, 0.72f, 0.45f), new Vector3(8f, -3.2f), new Vector2(10f, 6f), -50);
        Quad("Grass", env, pixel, new Color(0.47f, 0.78f, 0.32f), new Vector3(0f, -1.75f), new Vector2(40f, 1.9f), -10);
        Quad("Path", env, pixel, new Color(0.86f, 0.77f, 0.52f), new Vector3(0f, -1.6f), new Vector2(40f, 0.45f), -9);
        Quad("Dirt", env, pixel, new Color(0.5f, 0.33f, 0.2f), new Vector3(0f, -4.35f), new Vector2(40f, 3.3f), -10);

        // enemy (red) on the LEFT, player (blue) on the RIGHT
        enemy = MakeCastle("Enemy Castle (Red)", Team.Enemy, castleRed, new Vector3(-7.3f, -1.25f), withCastleComponents);
        player = MakeCastle("Player Castle (Blue)", Team.Player, castleBlue, new Vector3(7.3f, -1.25f), withCastleComponents);
    }

    static void BuildMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCameraAndWorld(false, out _, out _);
        new GameObject("AudioManager").AddComponent<AudioManager>();
        MakeEventSystem();
        var root = MakeCanvas("Canvas").transform;
        var menu = root.gameObject.AddComponent<MainMenu>();

        Txt(Rect("Title", root, TopCenter, TopCenter, TopCenter, new Vector2(0, -110), new Vector2(1200, 150)),
            "CASTLE DEFENSE", 110, Gold, TextAnchor.MiddleCenter);

        var buttons = Rect("MenuButtons", root, Center, Center, Center, new Vector2(0, -60), new Vector2(400, 400));
        menu.menuButtons = buttons.gameObject;
        menu.playButton = TextButton(buttons, "Play", new Vector2(0, 110), Yellow);
        menu.settingsButton = TextButton(buttons, "Settings", new Vector2(0, 0), new Color(0.45f, 0.7f, 1f));
        menu.quitButton = TextButton(buttons, "Quit", new Vector2(0, -110), new Color(0.9f, 0.45f, 0.3f));
        menu.settingsPanel = MakeSettingsPanel(root);

        EditorSceneManager.SaveScene(scene, MenuScenePath);
    }

    static void BuildBattleScene(UnitData[] deck, UnitData[] enemies)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCameraAndWorld(true, out var playerCastle, out var enemyCastle);

        var battle = new GameObject("Battle");
        var bm = battle.AddComponent<BattleManager>();
        bm.playerCastle = playerCastle;
        bm.enemyCastle = enemyCastle;

        var ai = battle.AddComponent<EnemyAI>();
        float[] unlockAt = { 0f, 40f, 80f, 120f, 170f };
        float[] interval = { 4.5f, 10f, 14f, 22f, 38f };
        for (int i = 0; i < enemies.Length; i++)
            ai.entries.Add(new EnemyAI.Entry { unit = enemies[i], unlockAtSecond = unlockAt[i], interval = interval[i] });

        new GameObject("AudioManager").AddComponent<AudioManager>();
        MakeEventSystem();

        MakeBaseHealthBar(enemyCastle, "Enemy Base", new Color(0.9f, 0.2f, 0.2f));
        MakeBaseHealthBar(playerCastle, "Player Base", new Color(0.2f, 0.5f, 1f));

        var root = MakeCanvas("Canvas").transform;
        var ui = root.gameObject.AddComponent<BattleUI>();

        // ---- top: pause button
        var pauseRt = Rect("PauseButton", root, TopCenter, TopCenter, TopCenter, new Vector2(0, -20), new Vector2(90, 90));
        var pauseImg = Img(pauseRt, uiCircle, Yellow);
        Img(Stretch("Icon", pauseRt, 24), iconPause, Color.white).raycastTarget = false;
        ui.pauseButton = Btn(pauseRt, pauseImg);

        // ---- bottom panel
        var panel = Rect("BottomPanel", root, Vector2.zero, new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 215));
        Img(panel, pixel, Wood);
        Img(Rect("Edge", panel, new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 10)), pixel, DarkWood);

        // ---- bottom left: economy
        var econRt = Rect("Economy", panel, BL, BL, BL, new Vector2(15, 12), new Vector2(440, 185));
        Img(econRt, cardBox, DarkWood, true);
        var econ = econRt.gameObject.AddComponent<EconomyUI>();
        econ.moneyText = Txt(Rect("Money", econRt, TL, TL, TL, new Vector2(22, -22), new Vector2(260, 80)), "$50/250", 50, Gold, TextAnchor.MiddleLeft);
        econ.incomeText = Txt(Rect("Income", econRt, TL, TL, TL, new Vector2(22, -105), new Vector2(260, 50)), "Lv.1   +10/s", 28, Color.white, TextAnchor.MiddleLeft);
        var upRt = Rect("UpgradeButton", econRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(140, 155));
        var upImg = Img(upRt, cardBox, Yellow, true);
        econ.upgradeButton = Btn(upRt, upImg);
        econ.upgradeText = Txt(Stretch("Text", upRt, 0), "UPGRADE\n$80", 28, Color.white, TextAnchor.MiddleCenter);
        econ.upgradeDarkOverlay = Overlay(upRt, roundBox);

        // ---- bottom right: recruitment panel
        const float cardW = 175f, gap = 12f;
        var cards = new RecruitCard[deck.Length];
        for (int i = 0; i < deck.Length; i++)
        {
            float x = -(15f + (deck.Length - 1 - i) * (cardW + gap));
            var card = Rect("Recruit_" + deck[i].displayName, panel, BR, BR, BR, new Vector2(x, 14), new Vector2(cardW, 185));
            var bg = Img(card, cardBox, Cream, true);
            var rc = card.gameObject.AddComponent<RecruitCard>();
            rc.unit = deck[i];
            rc.button = Btn(card, bg);

            var iconRt = Stretch("Icon", card, 0);
            iconRt.offsetMin = new Vector2(16, 48);
            iconRt.offsetMax = new Vector2(-16, -38);
            rc.icon = Img(iconRt, deck[i].sprite, Color.white);
            rc.icon.preserveAspect = true;
            rc.icon.raycastTarget = false;

            rc.nameText = Txt(Rect("Name", card, new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(-12, 32)),
                              deck[i].displayName, 22, Color.white, TextAnchor.MiddleCenter);
            rc.costText = Txt(Rect("Cost", card, Vector2.zero, new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(0, 46)),
                              "$" + deck[i].cost, 36, Gold, TextAnchor.MiddleCenter);
            rc.darkOverlay = Overlay(card, roundBox);
            rc.cooldownText = Txt(Stretch("Cooldown", card, 0), "2.0s", 46, Color.white, TextAnchor.MiddleCenter);
            rc.cooldownText.gameObject.SetActive(false);
            cards[i] = rc;
        }
        ui.recruitCards = cards;
        ui.economy = econ;

        // ---- pause menu
        var pausePanel = Stretch("PausePanel", root, 0);
        Img(pausePanel, pixel, new Color(0f, 0f, 0f, 0.6f));
        var pauseMenu = Box(pausePanel, "PauseMenu", new Vector2(520, 600));
        Txt(Rect("Title", pauseMenu, new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 90)),
            "PAUSED", 64, Color.white, TextAnchor.MiddleCenter);
        ui.continueButton = TextButton(pauseMenu, "Continue", new Vector2(0, 120), Yellow);
        ui.settingsButton = TextButton(pauseMenu, "Settings", new Vector2(0, 10), new Color(0.45f, 0.7f, 1f));
        ui.restartButton = TextButton(pauseMenu, "Restart", new Vector2(0, -100), new Color(0.9f, 0.6f, 0.3f));
        ui.mainMenuButton = TextButton(pauseMenu, "Main Menu", new Vector2(0, -210), new Color(0.9f, 0.45f, 0.3f));
        ui.pausePanel = pausePanel.gameObject;
        ui.pauseMenu = pauseMenu.gameObject;
        ui.settingsPanel = MakeSettingsPanel(root);

        // ---- result screen
        var resultPanel = Stretch("ResultPanel", root, 0);
        Img(resultPanel, pixel, new Color(0f, 0f, 0f, 0.6f));
        var resultBox = Box(resultPanel, "ResultBox", new Vector2(560, 460));
        ui.resultTitle = Txt(Rect("Title", resultBox, new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -35), new Vector2(0, 120)),
                             "VICTORY!", 84, Gold, TextAnchor.MiddleCenter);
        ui.resultRestartButton = TextButton(resultBox, "Restart", new Vector2(0, -20), Yellow);
        ui.resultMainMenuButton = TextButton(resultBox, "Main Menu", new Vector2(0, -130), new Color(0.9f, 0.45f, 0.3f));
        ui.resultPanel = resultPanel.gameObject;

        pausePanel.gameObject.SetActive(false);
        resultPanel.gameObject.SetActive(false);

        EditorSceneManager.SaveScene(scene, BattleScenePath);
    }

    // =====================================================================
    // Shared UI pieces
    // =====================================================================

    static SettingsPanel MakeSettingsPanel(Transform root)
    {
        var dim = Stretch("SettingsPanel", root, 0);
        Img(dim, pixel, new Color(0f, 0f, 0f, 0.35f));
        var box = Box(dim, "Box", new Vector2(680, 440));
        var sp = dim.gameObject.AddComponent<SettingsPanel>();
        Txt(Rect("Title", box, new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(0, 80)),
            "SETTINGS", 56, Color.white, TextAnchor.MiddleCenter);
        sp.musicSlider = SliderRow(box, "Music", new Vector2(0, 50), out sp.musicValue);
        sp.sfxSlider = SliderRow(box, "SFX", new Vector2(0, -50), out sp.sfxValue);
        sp.backButton = TextButton(box, "Back", new Vector2(0, -150), Yellow);
        dim.gameObject.SetActive(false);
        return sp;
    }

    static Slider SliderRow(Transform parent, string label, Vector2 pos, out Text valueText)
    {
        var row = Rect(label + "Row", parent, Center, Center, Center, pos, new Vector2(600, 70));
        Txt(Rect("Label", row, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(130, 60)),
            label, 36, Color.white, TextAnchor.MiddleLeft);
        valueText = Txt(Rect("Value", row, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(110, 60)),
                        "70%", 36, Gold, TextAnchor.MiddleRight);

        var sRt = Rect("Slider", row, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(10, 0), new Vector2(-280, 30));
        var slider = sRt.gameObject.AddComponent<Slider>();
        Img(Stretch("Background", sRt, 0), roundBox, new Color(0.15f, 0.1f, 0.06f), true);
        var fillArea = Stretch("Fill Area", sRt, 0);
        fillArea.offsetMin = new Vector2(6, 6); fillArea.offsetMax = new Vector2(-6, -6);
        var fill = Stretch("Fill", fillArea, 0);
        Img(fill, roundBox, Yellow, true);
        var handleArea = Stretch("Handle Slide Area", sRt, 0);
        handleArea.offsetMin = new Vector2(15, 0); handleArea.offsetMax = new Vector2(-15, 0);
        var handle = Rect("Handle", handleArea, Vector2.zero, new Vector2(0, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 18));
        var handleImg = Img(handle, uiCircle, Color.white);

        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0; slider.maxValue = 100; slider.wholeNumbers = true;
        slider.value = 70;
        return slider;
    }

    static void MakeBaseHealthBar(Castle castle, string title, Color color)
    {
        var go = new GameObject("HP Bar (World UI)", typeof(RectTransform));
        go.layer = 5;
        var rt = (RectTransform)go.transform;
        rt.SetParent(castle.transform, false);
        rt.localPosition = new Vector3(0f, 3.75f, 0f);
        rt.sizeDelta = new Vector2(240, 80);
        rt.localScale = Vector3.one * 0.01f;
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1000;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 4f;

        Txt(Rect("Title", rt, new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 36)),
            title, 26, Color.white, TextAnchor.MiddleCenter);
        var bar = Rect("Bar", rt, Vector2.zero, new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 38));
        Img(bar, roundBox, new Color(0.08f, 0.08f, 0.12f), true);
        var fill = Img(Stretch("Fill", bar, 5), pixel, color);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        var hb = go.AddComponent<BaseHealthBar>();
        hb.castle = castle;
        hb.fill = fill;
        hb.label = Txt(Stretch("Label", bar, 0), castle.maxHealth + " / " + castle.maxHealth, 24, Color.white, TextAnchor.MiddleCenter);
    }

    static GameObject MakeCanvas(string name)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = 5 };
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void MakeEventSystem()
    {
        var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        var module = es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        // use the UI action map from the Universal 2D template's input actions asset
        var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        if (asset != null)
        {
            UnityEngine.InputSystem.InputActionReference R(string a) =>
                UnityEngine.InputSystem.InputActionReference.Create(asset.FindAction("UI/" + a));
            module.actionsAsset = asset;
            module.point = R("Point");
            module.leftClick = R("Click");
            module.rightClick = R("RightClick");
            module.middleClick = R("MiddleClick");
            module.scrollWheel = R("ScrollWheel");
            module.move = R("Navigate");
            module.submit = R("Submit");
            module.cancel = R("Cancel");
            module.trackedDevicePosition = R("TrackedDevicePosition");
            module.trackedDeviceOrientation = R("TrackedDeviceOrientation");
        }
        else Debug.LogWarning("[Castle Defense] Assets/InputSystem_Actions.inputactions not found; select the EventSystem and assign UI actions.");
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }

    static RectTransform Box(Transform parent, string name, Vector2 size)
    {
        var box = Rect(name, parent, Center, Center, Center, Vector2.zero, size);
        Img(box, cardBox, Wood, true);
        return box;
    }

    static Button TextButton(Transform parent, string label, Vector2 pos, Color color)
    {
        var rt = Rect(label.Replace(" ", "") + "Button", parent, Center, Center, Center, pos, new Vector2(340, 90));
        var img = Img(rt, cardBox, color, true);
        Txt(Stretch("Text", rt, 0), label, 42, Color.white, TextAnchor.MiddleCenter);
        return Btn(rt, img);
    }

    static Image Overlay(RectTransform parent, Sprite shape)
    {
        var o = Img(Stretch("DarkOverlay", parent, 0), shape, new Color(0f, 0f, 0f, 0.45f), true);
        o.raycastTarget = false;
        o.enabled = false;
        return o;
    }

    // =====================================================================
    // UI helpers
    // =====================================================================

    static readonly Vector2 TL = new Vector2(0, 1), BL = Vector2.zero, BR = new Vector2(1, 0),
                            TopCenter = new Vector2(0.5f, 1), Center = new Vector2(0.5f, 0.5f);

    static RectTransform Rect(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = 5 };
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static RectTransform Stretch(string name, Transform parent, float inset)
    {
        var rt = Rect(name, parent, Vector2.zero, Vector2.one, Center, Vector2.zero, Vector2.zero);
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
        return rt;
    }

    static Image Img(RectTransform rt, Sprite s, Color c, bool sliced = false)
    {
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = s; img.color = c;
        if (sliced) img.type = Image.Type.Sliced;
        return img;
    }

    static Text Txt(RectTransform rt, string content, int size, Color c, TextAnchor anchor)
    {
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font; t.text = content; t.fontSize = size; t.fontStyle = FontStyle.Bold;
        t.color = c; t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        var o = rt.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0.1f, 0.06f, 0.03f, 0.9f);
        o.effectDistance = new Vector2(2.5f, -2.5f);
        return t;
    }

    static Button Btn(RectTransform rt, Image target)
    {
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = target;
        return b;
    }

    // =====================================================================
    // World helpers
    // =====================================================================

    static void Quad(string name, Transform parent, Sprite sprite, Color color, Vector3 pos, Vector2 worldSize, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = color; sr.sortingOrder = order;
        var b = sprite.bounds.size;
        go.transform.localScale = new Vector3(worldSize.x / b.x, worldSize.y / b.y, 1f);
    }

    static Castle MakeCastle(string name, Team team, Sprite sprite, Vector3 pos, bool addComponent)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        visual.AddComponent<SpriteRenderer>().sprite = sprite;
        if (!addComponent) return null;

        var castle = go.AddComponent<Castle>();
        castle.visual = visual.transform;
        castle.maxHealth = 2500;
        castle.halfWidth = 1.1f;
        var so = new SerializedObject(castle);
        so.FindProperty("team").enumValueIndex = (int)team;
        so.ApplyModifiedPropertiesWithoutUndo();
        return castle;
    }

    // =====================================================================
    // Procedural placeholder art (replace the PNGs in Art/ with your own)
    // =====================================================================

    static Sprite MakeSprite(string name, int w, int h, Func<int, int, Color> pixelFn, Vector2 pivot, float ppu, int border = 0)
    {
        string path = $"{ArtDir}/{name}.png";
        if (!File.Exists(path))
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = pixelFn(x, y);
            tex.SetPixels(px);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = pivot;
            s.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(s);
            if (border > 0) ti.spriteBorder = new Vector4(border, border, border, border);
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static readonly Color Ink = new Color(0.13f, 0.11f, 0.12f);

    static float RoundRect(int x, int y, float x0, float y0, float x1, float y1, float r)
    {
        float px = x + 0.5f, py = y + 0.5f;
        if (px < x0 || px > x1 || py < y0 || py > y1) return 0f;
        float dx = Mathf.Max(x0 + r - px, px - (x1 - r), 0f);
        float dy = Mathf.Max(y0 + r - py, py - (y1 - r), 0f);
        return Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
    }

    static float DiscA(int x, int y, float cx, float cy, float r)
    {
        float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
        return Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
    }

    static Color OutlinedDisc(int x, int y, float cx, float cy, float r, float outline)
    {
        var c = Color.Lerp(new Color(0.25f, 0.2f, 0.15f), Color.white, DiscA(x, y, cx, cy, r - outline));
        c.a = DiscA(x, y, cx, cy, r);
        return c;
    }

    static Color RoundBoxPixel(int x, int y, int w, int h, float r, float outline)
    {
        float outer = RoundRect(x, y, 0, 0, w, h, r);
        if (outline <= 0f) return new Color(1, 1, 1, outer);
        var c = Color.Lerp(new Color(0.25f, 0.18f, 0.12f), Color.white, RoundRect(x, y, outline, outline, w - outline, h - outline, r - outline));
        c.a = outer;
        return c;
    }

    static Color Over(Color under, Color over, float a)
    {
        if (a <= 0f) return under;
        var c = Color.Lerp(under, over, a);
        c.a = Mathf.Max(under.a, a);
        return c;
    }

    static Color CharacterPixel(int x, int y, int w, int h, Color body, Color accent, Color eyes)
    {
        const float m = 3f, o = 5f;
        float r = Mathf.Min(w, h) * 0.32f;
        float outer = RoundRect(x, y, m, m + 6, w - m, h - m, r);
        float inner = RoundRect(x, y, m + o, m + 6 + o, w - m - o, h - m - o, r - o);
        var c = Color.Lerp(Ink, y > h * 0.74f ? accent : body, inner);
        c.a = outer;
        c = Over(c, Ink, DiscA(x, y, w * 0.3f, 9, 8));   // feet
        c = Over(c, Ink, DiscA(x, y, w * 0.7f, 9, 8));
        float ey = h * 0.55f, er = Mathf.Max(4f, h * 0.05f);  // eyes, facing right
        c = Over(c, eyes, DiscA(x, y, w * 0.66f, ey, er));
        c = Over(c, eyes, DiscA(x, y, w * 0.84f, ey, er));
        return c;
    }

    static Color ArrowPixel(int x, int y, int w, int h, Color shaft)
    {
        float cy = h * 0.5f, py = Mathf.Abs(y + 0.5f - cy);
        if (x >= w - 10) return py <= (w - x) * 0.4f ? new Color(0.75f, 0.75f, 0.8f) : Color.clear; // tip
        if (x < 8) return py <= 3.5f ? new Color(0.95f, 0.95f, 0.95f) : Color.clear;              // fletching
        return py <= 1.5f ? shaft : Color.clear;
    }

    static bool CastleShape(int x, int y, int w, int h)
    {
        float fx = x / (float)w, fy = y / (float)h;
        bool merlon = ((int)(x / (w * 0.07f)) % 2) == 0;
        bool tower = (fx < 0.3f || fx > 0.7f) && (fy < 0.84f || (fy < 0.94f && merlon));
        bool keep = fx > 0.38f && fx < 0.62f && (fy < 0.9f || (fy < 0.98f && merlon));
        bool wall = fx > 0.1f && fx < 0.9f && (fy < 0.62f || (fy < 0.7f && merlon));
        return tower || keep || wall;
    }

    static Color CastlePixel(int x, int y, int w, int h, Color stone, Color banner)
    {
        if (!CastleShape(x, y, w, h)) return Color.clear;
        const int o = 4;
        if (!CastleShape(x - o, y, w, h) || !CastleShape(x + o, y, w, h) || !CastleShape(x, y + o, w, h) || y < o || x < o || x >= w - o)
            return Ink;
        float fx = x / (float)w, fy = y / (float)h, doorX = Mathf.Abs(fx - 0.5f);
        if (doorX < 0.1f && (fy < 0.22f || (fy < 0.3f && doorX * doorX + (fy - 0.22f) * (fy - 0.22f) * 1.6f < 0.01f)))
            return new Color(0.3f, 0.18f, 0.1f);
        if (doorX < 0.08f && fy > 0.42f && fy < 0.66f) return banner;
        float wx = fx < 0.5f ? Mathf.Abs(fx - 0.15f) : Mathf.Abs(fx - 0.85f);
        if (wx < 0.03f && ((fy > 0.6f && fy < 0.7f) || (fy > 0.35f && fy < 0.45f))) return Ink;
        bool brickLine = (y % 22) < 2 || ((x + ((y / 22) % 2) * 18) % 36) < 2;
        return brickLine ? stone * 0.85f + new Color(0, 0, 0, 0.15f) : stone;
    }

    static Color PausePixel(int x, int y)
    {
        float a = Mathf.Max(RoundRect(x, y, 14, 10, 27, 54, 3), RoundRect(x, y, 37, 10, 50, 54, 3));
        return new Color(Ink.r, Ink.g, Ink.b, a);
    }
}
