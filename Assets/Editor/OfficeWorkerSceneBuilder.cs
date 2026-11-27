using System.Collections.Generic;
using System.IO;
using OfficeWorker.Runtime;
using OfficeWorker.Runtime.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OfficeWorker.Editor
{
    public static class OfficeWorkerSceneBuilder
    {
        private const string MainScenePath = "Assets/Scenes/MainGame.unity";
        private const string WhiteSpritePath = "Assets/Art/WhiteSquare.png";

        private struct ArtPack
        {
            public Sprite White;
            public Sprite RoundedCard;
            public Sprite RoundedButton;
            public Sprite PillBadge;
            public Sprite ProgressBar;
            public Sprite TabButton;
            public Sprite SpeechBubble;

            public Sprite CoinIcon;
            public Sprite BonusCard;

            public Sprite OfficeWindow;
            public Sprite OfficeDesk;
            public Sprite Laptop;
            public Sprite CoffeeMug;
            public Sprite PlantPot;

            public Sprite CharBody;
            public Sprite CharTie;
            public Sprite CharHead;
            public Sprite CharHair;
            public Sprite CharEyesOpen;
            public Sprite CharEyesBlink;
            public Sprite CharEyesHappy;
            public Sprite CharMouthSmile;
            public Sprite CharMouthFever;
            public Sprite CharHand;
            public Sprite CharGlasses;
            public Sprite CharCrown;
        }

        [MenuItem("Tools/OfficeWorker/Build Main Scene & Configure Android")]
        public static void BuildMainSceneAndConfigure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.playModeStateChanged -= OnPlayModeExitedForBuild;
                EditorApplication.playModeStateChanged += OnPlayModeExitedForBuild;
                EditorApplication.ExitPlaymode();
                Debug.Log("[OfficeWorker] Exiting Play Mode to rebuild MainGame scene...");
                return;
            }

            ConfigureAndroidSettings();
            AssetDatabase.Refresh();
            ArtPack art = LoadAndConfigureArtPack();
            BuildScene(art);
            RegisterSceneInBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[OfficeWorker] MainGame scene & Android settings built successfully.");
        }

        private static void OnPlayModeExitedForBuild(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.playModeStateChanged -= OnPlayModeExitedForBuild;
                BuildMainSceneAndConfigure();
            }
        }

        public static void BuildMainSceneBatch()
        {
            BuildMainSceneAndConfigure();
        }

        private static void ConfigureAndroidSettings()
        {
            PlayerSettings.companyName = "OfficeWorkerStudio";
            PlayerSettings.productName = "회사원 키우기";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.officeworker.idle");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        }

        private static ArtPack LoadAndConfigureArtPack()
        {
            EnsureWhiteSpriteAsset();

            return new ArtPack
            {
                White = LoadSprite(WhiteSpritePath),
                RoundedCard = LoadSprite("Assets/Art/UI/RoundedCard.png", new Vector4(28, 28, 28, 28)),
                RoundedButton = LoadSprite("Assets/Art/UI/RoundedButton.png", new Vector4(28, 28, 28, 28)),
                PillBadge = LoadSprite("Assets/Art/UI/PillBadge.png", new Vector4(28, 28, 28, 28)),
                ProgressBar = LoadSprite("Assets/Art/UI/ProgressBar.png", new Vector4(20, 20, 20, 20)),
                TabButton = LoadSprite("Assets/Art/UI/TabButton.png", new Vector4(24, 24, 24, 24)),
                SpeechBubble = LoadSprite("Assets/Art/UI/SpeechBubble.png", new Vector4(28, 36, 28, 28)),

                CoinIcon = LoadSprite("Assets/Art/Icons/CoinIcon.png"),
                BonusCard = LoadSprite("Assets/Art/Icons/BonusCard.png"),

                OfficeWindow = LoadSprite("Assets/Art/Office/OfficeWindow.png"),
                OfficeDesk = LoadSprite("Assets/Art/Office/OfficeDesk.png"),
                Laptop = LoadSprite("Assets/Art/Office/Laptop.png"),
                CoffeeMug = LoadSprite("Assets/Art/Office/CoffeeMug.png"),
                PlantPot = LoadSprite("Assets/Art/Office/PlantPot.png"),

                CharBody = LoadSprite("Assets/Art/Character/CharBody.png"),
                CharTie = LoadSprite("Assets/Art/Character/CharTie.png"),
                CharHead = LoadSprite("Assets/Art/Character/CharHead.png"),
                CharHair = LoadSprite("Assets/Art/Character/CharHair.png"),
                CharEyesOpen = LoadSprite("Assets/Art/Character/CharEyesOpen.png"),
                CharEyesBlink = LoadSprite("Assets/Art/Character/CharEyesBlink.png"),
                CharEyesHappy = LoadSprite("Assets/Art/Character/CharEyesHappy.png"),
                CharMouthSmile = LoadSprite("Assets/Art/Character/CharMouthSmile.png"),
                CharMouthFever = LoadSprite("Assets/Art/Character/CharMouthFever.png"),
                CharHand = LoadSprite("Assets/Art/Character/CharHand.png"),
                CharGlasses = LoadSprite("Assets/Art/Character/CharGlasses.png"),
                CharCrown = LoadSprite("Assets/Art/Character/CharCrown.png")
            };
        }

        private static Sprite LoadSprite(string path, Vector4 border = default)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }
                if (border != default && importer.spriteBorder != border)
                {
                    importer.spriteBorder = border;
                    dirty = true;
                }
                if (!importer.alphaIsTransparency)
                {
                    importer.alphaIsTransparency = true;
                    dirty = true;
                }
                if (dirty)
                {
                    importer.SaveAndReimport();
                }
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void EnsureWhiteSpriteAsset()
        {
            string dir = Path.GetDirectoryName(WhiteSpritePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            if (!File.Exists(WhiteSpritePath))
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color32[16];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = new Color32(255, 255, 255, 255);
                }
                tex.SetPixels32(pixels);
                tex.Apply();
                File.WriteAllBytes(WhiteSpritePath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(WhiteSpritePath, ImportAssetOptions.ForceUpdate);
            }
        }

        private static void BuildScene(ArtPack art)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Font font = KoreanFontProvider.GetFont();

            // Camera
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.10f, 0.15f, 1f);
            camGo.tag = "MainCamera";

            // EventSystem (New Input System UI Module)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // GameManager
            var gmGo = new GameObject("GameManager", typeof(GameManager));
            var gameManager = gmGo.GetComponent<GameManager>();

            // Root Canvas (1080x1920 Portrait)
            var canvasGo = new GameObject("MainCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            // SafeArea container
            var safeGo = CreateUIObject("SafeArea", canvasGo.transform);
            StretchFull(safeGo.GetComponent<RectTransform>());
            safeGo.AddComponent<SafeAreaFitter>();

            // =========================================================================
            // 1. Top HUD (top 22%: 0.78 ~ 1.0)
            // =========================================================================
            var topHud = CreatePanel("TopHUD", safeGo.transform, new Color(0.10f, 0.13f, 0.19f, 0.98f));
            SetAnchors(topHud, new Vector2(0f, 0.78f), new Vector2(1f, 1f));

            // Header divider line
            var headerDivider = CreatePanel("HeaderDivider", topHud.transform, new Color(0.22f, 0.28f, 0.38f, 0.8f));
            SetAnchors(headerDivider, new Vector2(0f, 0f), new Vector2(1f, 0.015f));

            // Rank & Prestige Pill Badges
            var rankBg = CreateSlicedPanel("RankBadgeBg", topHud.transform, art.PillBadge, new Color(0.17f, 0.23f, 0.34f, 1f));
            SetAnchors(rankBg, new Vector2(0.04f, 0.74f), new Vector2(0.56f, 0.94f));
            Text rankBadge = CreateText("RankBadge", rankBg.transform, font, 30, FontStyle.Bold, new Color(0.48f, 0.84f, 1f, 1f), TextAnchor.MiddleCenter);
            StretchFull(rankBadge.rectTransform);

            var prestigeBg = CreateSlicedPanel("PrestigeBadgeBg", topHud.transform, art.PillBadge, new Color(0.24f, 0.20f, 0.14f, 1f));
            SetAnchors(prestigeBg, new Vector2(0.60f, 0.74f), new Vector2(0.96f, 0.94f));
            Text prestigeBadge = CreateText("PrestigeBadge", prestigeBg.transform, font, 26, FontStyle.Bold, new Color(1f, 0.82f, 0.28f, 1f), TextAnchor.MiddleCenter);
            StretchFull(prestigeBadge.rectTransform);

            // Money Row (CoinIcon + MoneyText)
            var moneyRow = CreateUIObject("MoneyRow", topHud.transform).GetComponent<RectTransform>();
            SetAnchors(moneyRow, new Vector2(0.05f, 0.43f), new Vector2(0.95f, 0.72f));

            var coinGo = CreateSpriteImage("CoinIcon", moneyRow.transform, art.CoinIcon, Color.white);
            coinGo.anchorMin = new Vector2(0.08f, 0.12f);
            coinGo.anchorMax = new Vector2(0.20f, 0.88f);
            coinGo.offsetMin = Vector2.zero;
            coinGo.offsetMax = Vector2.zero;
            coinGo.GetComponent<Image>().preserveAspect = true;

            Text moneyText = CreateText("MoneyText", moneyRow.transform, font, 56, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchors(moneyText.rectTransform, new Vector2(0.16f, 0f), new Vector2(0.94f, 1f));
            var moneyOutline = moneyText.gameObject.AddComponent<Outline>();
            moneyOutline.effectColor = new Color(0f, 0f, 0f, 0.55f);
            moneyOutline.effectDistance = new Vector2(2f, -2f);

            // CPS & Tap Income Pill Badges
            var cpsBg = CreateSlicedPanel("CpsBadgeBg", topHud.transform, art.PillBadge, new Color(0.14f, 0.21f, 0.24f, 1f));
            SetAnchors(cpsBg, new Vector2(0.04f, 0.23f), new Vector2(0.49f, 0.41f));
            Text cpsText = CreateText("CpsText", cpsBg.transform, font, 24, FontStyle.Bold, new Color(0.48f, 0.94f, 0.66f, 1f), TextAnchor.MiddleCenter);
            StretchFull(cpsText.rectTransform);

            var tapBg = CreateSlicedPanel("TapBadgeBg", topHud.transform, art.PillBadge, new Color(0.22f, 0.19f, 0.15f, 1f));
            SetAnchors(tapBg, new Vector2(0.51f, 0.23f), new Vector2(0.96f, 0.41f));
            Text tapText = CreateText("TapIncomeText", tapBg.transform, font, 24, FontStyle.Bold, new Color(1f, 0.84f, 0.36f, 1f), TextAnchor.MiddleCenter);
            StretchFull(tapText.rectTransform);

            // Fever Bar
            var feverBg = CreateSlicedPanel("FeverBarBg", topHud.transform, art.ProgressBar, new Color(0.16f, 0.20f, 0.28f, 1f));
            SetAnchors(feverBg, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.19f));

            var feverFillGo = CreateUIObject("FeverFill", feverBg.transform);
            var feverFillRect = feverFillGo.GetComponent<RectTransform>();
            StretchFull(feverFillRect);
            var feverFillImage = feverFillGo.AddComponent<Image>();
            feverFillImage.sprite = art.ProgressBar != null ? art.ProgressBar : art.White;
            feverFillImage.type = Image.Type.Filled;
            feverFillImage.fillMethod = Image.FillMethod.Horizontal;
            feverFillImage.fillOrigin = 0;
            feverFillImage.fillAmount = 0f;
            feverFillImage.color = new Color(0.22f, 0.78f, 0.96f, 1f);

            Text feverStatus = CreateText("FeverStatusText", feverBg.transform, font, 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(feverStatus.rectTransform);
            var feverOutline = feverStatus.gameObject.AddComponent<Outline>();
            feverOutline.effectColor = new Color(0f, 0f, 0f, 0.65f);
            feverOutline.effectDistance = new Vector2(1.5f, -1.5f);

            // =========================================================================
            // 2. Center Tap Stage (43% ~ 78%)
            // =========================================================================
            var centerStage = CreatePanel("CenterTapStage", safeGo.transform, new Color(0.13f, 0.17f, 0.25f, 1f));
            SetAnchors(centerStage, new Vector2(0f, 0.43f), new Vector2(1f, 0.78f));

            // Office Floor strip
            var floor = CreatePanel("OfficeFloor", centerStage.transform, new Color(0.09f, 0.12f, 0.18f, 1f));
            SetAnchors(floor, new Vector2(0f, 0f), new Vector2(1f, 0.24f));

            // Office Window (left-top)
            var windowRect = CreateSpriteImage("OfficeWindow", centerStage.transform, art.OfficeWindow, Color.white);
            SetAnchors(windowRect, new Vector2(0.05f, 0.50f), new Vector2(0.36f, 0.92f));
            windowRect.GetComponent<Image>().preserveAspect = true;

            // Character Fever Aura
            var auraRect = CreateSpriteImage("FeverAura", centerStage.transform, art.PillBadge, new Color(1f, 0.80f, 0.18f, 0f));
            SetAnchors(auraRect, new Vector2(0.28f, 0.24f), new Vector2(0.72f, 0.86f));
            auraRect.gameObject.SetActive(false);

            // Protagonist Character (behind desk)
            var charRoot = CreateUIObject("OfficeWorkerCharacter", centerStage.transform).GetComponent<RectTransform>();
            SetAnchors(charRoot, new Vector2(0.32f, 0.22f), new Vector2(0.68f, 0.86f));

            // Body + Tie
            var bodyRect = CreateSpriteImage("CharBody", charRoot.transform, art.CharBody, new Color(0.48f, 0.54f, 0.62f, 1f));
            SetAnchors(bodyRect, new Vector2(0.14f, 0.02f), new Vector2(0.86f, 0.46f));
            bodyRect.GetComponent<Image>().preserveAspect = true;
            var suitImage = bodyRect.GetComponent<Image>();

            var tieRect = CreateSpriteImage("CharTie", bodyRect.transform, art.CharTie, new Color(0.32f, 0.72f, 0.96f, 1f));
            SetAnchors(tieRect, new Vector2(0.40f, 0.10f), new Vector2(0.60f, 0.68f));
            tieRect.GetComponent<Image>().preserveAspect = true;
            var tieImage = tieRect.GetComponent<Image>();

            // Head + Hair + Face parts
            var headRect = CreateSpriteImage("CharHead", charRoot.transform, art.CharHead, Color.white);
            SetAnchors(headRect, new Vector2(0.18f, 0.36f), new Vector2(0.82f, 0.86f));
            headRect.GetComponent<Image>().preserveAspect = true;

            var hairRect = CreateSpriteImage("CharHair", headRect.transform, art.CharHair, Color.white);
            SetAnchors(hairRect, new Vector2(-0.04f, 0.46f), new Vector2(1.04f, 1.06f));
            hairRect.GetComponent<Image>().preserveAspect = true;

            var eyesRect = CreateSpriteImage("CharEyes", headRect.transform, art.CharEyesOpen, Color.white);
            SetAnchors(eyesRect, new Vector2(0.16f, 0.38f), new Vector2(0.84f, 0.62f));
            eyesRect.GetComponent<Image>().preserveAspect = true;
            var eyesImage = eyesRect.GetComponent<Image>();

            var mouthRect = CreateSpriteImage("CharMouth", headRect.transform, art.CharMouthSmile, Color.white);
            SetAnchors(mouthRect, new Vector2(0.32f, 0.18f), new Vector2(0.68f, 0.36f));
            mouthRect.GetComponent<Image>().preserveAspect = true;
            var mouthImage = mouthRect.GetComponent<Image>();

            var glassesRect = CreateSpriteImage("CharGlasses", headRect.transform, art.CharGlasses, Color.white);
            SetAnchors(glassesRect, new Vector2(0.15f, 0.36f), new Vector2(0.85f, 0.64f));
            glassesRect.GetComponent<Image>().preserveAspect = true;
            var glassesImage = glassesRect.GetComponent<Image>();
            glassesImage.gameObject.SetActive(false);

            var crownRect = CreateSpriteImage("CharCrown", headRect.transform, art.CharCrown, Color.white);
            SetAnchors(crownRect, new Vector2(0.24f, 0.86f), new Vector2(0.76f, 1.22f));
            crownRect.GetComponent<Image>().preserveAspect = true;
            var crownImage = crownRect.GetComponent<Image>();
            crownImage.gameObject.SetActive(false);

            // Speech Bubble
            var bubbleRect = CreateSlicedPanel("SpeechBubble", centerStage.transform, art.SpeechBubble, Color.white);
            SetAnchors(bubbleRect, new Vector2(0.62f, 0.66f), new Vector2(0.97f, 0.90f));
            Text bubbleText = CreateText("BubbleText", bubbleRect.transform, font, 22, FontStyle.Bold, new Color(0.14f, 0.18f, 0.26f, 1f), TextAnchor.MiddleCenter);
            SetAnchors(bubbleText.rectTransform, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.92f));
            bubbleRect.gameObject.SetActive(false);

            // Desk (in front of character torso)
            var deskRect = CreateSpriteImage("OfficeDesk", centerStage.transform, art.OfficeDesk, Color.white);
            SetAnchors(deskRect, new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.30f));

            // Desk Props: Coffee Mug (left), Laptop (center), Plant Pot (right)
            var mugRect = CreateSpriteImage("CoffeeMug", centerStage.transform, art.CoffeeMug, Color.white);
            SetAnchors(mugRect, new Vector2(0.16f, 0.22f), new Vector2(0.26f, 0.40f));
            mugRect.GetComponent<Image>().preserveAspect = true;

            var laptopRect = CreateSpriteImage("Laptop", centerStage.transform, art.Laptop, Color.white);
            SetAnchors(laptopRect, new Vector2(0.38f, 0.20f), new Vector2(0.62f, 0.42f));
            laptopRect.GetComponent<Image>().preserveAspect = true;

            var plantRect = CreateSpriteImage("PlantPot", centerStage.transform, art.PlantPot, Color.white);
            SetAnchors(plantRect, new Vector2(0.74f, 0.22f), new Vector2(0.85f, 0.44f));
            plantRect.GetComponent<Image>().preserveAspect = true;

            // Typing Hands on Laptop
            var leftHandRect = CreateSpriteImage("LeftHand", centerStage.transform, art.CharHand, Color.white);
            SetAnchors(leftHandRect, new Vector2(0.39f, 0.19f), new Vector2(0.45f, 0.27f));
            leftHandRect.GetComponent<Image>().preserveAspect = true;

            var rightHandRect = CreateSpriteImage("RightHand", centerStage.transform, art.CharHand, Color.white);
            SetAnchors(rightHandRect, new Vector2(0.55f, 0.19f), new Vector2(0.61f, 0.27f));
            rightHandRect.GetComponent<Image>().preserveAspect = true;

            // Character Caption / Tap Hint at bottom of stage
            Text charCaption = CreateText("CharacterCaption", centerStage.transform, font, 24, FontStyle.Bold, new Color(0.76f, 0.84f, 0.96f, 0.92f), TextAnchor.MiddleCenter);
            SetAnchors(charCaption.rectTransform, new Vector2(0.10f, 0.01f), new Vector2(0.90f, 0.08f));

            // OfficeWorkerCharacterView component
            var characterView = charRoot.gameObject.AddComponent<OfficeWorkerCharacterView>();
            characterView.Configure(
                gameManager,
                charRoot,
                headRect,
                leftHandRect,
                rightHandRect,
                suitImage,
                tieImage,
                eyesImage,
                mouthImage,
                glassesImage,
                crownImage,
                auraRect.GetComponent<Image>(),
                bubbleRect.gameObject,
                bubbleText,
                art.CharEyesOpen,
                art.CharEyesBlink,
                art.CharEyesHappy,
                art.CharMouthSmile,
                art.CharMouthFever);

            // Floating Bonus Card Button ("법인카드 찬스!")
            var bonusGo = CreateSlicedPanel("BonusCardButton", centerStage.transform, art.RoundedButton, new Color(0.98f, 0.72f, 0.12f, 1f));
            SetAnchors(bonusGo, new Vector2(0.66f, 0.68f), new Vector2(0.96f, 0.94f));
            var bonusBtn = bonusGo.gameObject.AddComponent<Button>();

            var bonusIcon = CreateSpriteImage("BonusCardIcon", bonusGo.transform, art.BonusCard, Color.white);
            SetAnchors(bonusIcon, new Vector2(0.18f, 0.42f), new Vector2(0.82f, 0.92f));
            bonusIcon.GetComponent<Image>().preserveAspect = true;

            Text bonusText = CreateText("BonusCardLabel", bonusGo.transform, font, 22, FontStyle.Bold, new Color(0.14f, 0.10f, 0.04f, 1f), TextAnchor.MiddleCenter);
            bonusText.text = "법인카드 찬스!";
            SetAnchors(bonusText.rectTransform, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.42f));
            bonusGo.gameObject.SetActive(false);

            // Floating text container & Input
            var fxContainer = CreateUIObject("FloatingTextContainer", centerStage.transform).GetComponent<RectTransform>();
            StretchFull(fxContainer);

            var tapInput = centerStage.gameObject.AddComponent<TapAreaInput>();
            tapInput.Configure(gameManager, centerStage, canvas);

            var fxSpawner = centerStage.gameObject.AddComponent<TapFeedbackSpawner>();
            fxSpawner.Configure(gameManager, fxContainer, charRoot);

            // =========================================================================
            // 3. Bottom Tab Bar (36% ~ 43%)
            // =========================================================================
            var tabBar = CreatePanel("BottomTabBar", safeGo.transform, new Color(0.09f, 0.11f, 0.16f, 1f));
            SetAnchors(tabBar, new Vector2(0f, 0.36f), new Vector2(1f, 0.43f));
            var tabLayout = tabBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            tabLayout.spacing = 10f;
            tabLayout.padding = new RectOffset(14, 14, 10, 6);
            tabLayout.childControlWidth = true;
            tabLayout.childControlHeight = true;
            tabLayout.childForceExpandWidth = true;
            tabLayout.childForceExpandHeight = true;

            string[] tabTitles = { "업무/승진", "팀원 채용", "재테크", "기업/이직" };
            var tabButtons = new Button[tabTitles.Length];
            for (int i = 0; i < tabTitles.Length; i++)
            {
                var btnGo = CreateSlicedPanel($"TabBtn_{i}", tabBar.transform, art.TabButton, new Color(0.16f, 0.20f, 0.28f, 1f));
                tabButtons[i] = btnGo.gameObject.AddComponent<Button>();
                Text tabLbl = CreateText("Label", btnGo.transform, font, 26, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                tabLbl.text = tabTitles[i];
                StretchFull(tabLbl.rectTransform);
            }

            // =========================================================================
            // 4. Bottom Scroll Area (0% ~ 36%)
            // =========================================================================
            var scrollGo = CreatePanel("UpgradeScrollView", safeGo.transform, new Color(0.08f, 0.10f, 0.14f, 1f));
            SetAnchors(scrollGo, new Vector2(0f, 0f), new Vector2(1f, 0.36f));
            var scrollRect = scrollGo.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Elastic;

            var viewport = CreateUIObject("Viewport", scrollGo.transform).GetComponent<RectTransform>();
            StretchFull(viewport);
            viewport.gameObject.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
            var mask = viewport.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var content = CreateUIObject("Content", viewport).GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.padding = new RectOffset(16, 16, 14, 24);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewport;
            scrollRect.content = content;

            var listView = scrollGo.gameObject.AddComponent<UpgradeListView>();
            listView.Configure(gameManager, content, tabButtons, art.RoundedCard, art.RoundedButton, art.PillBadge);

            // HUD Controller
            var hudView = topHud.gameObject.AddComponent<MainHUDView>();
            hudView.Configure(
                gameManager,
                rankBadge,
                moneyText,
                cpsText,
                tapText,
                prestigeBadge,
                feverFillImage,
                feverStatus,
                suitImage,
                charCaption,
                bonusBtn,
                characterView);

            // =========================================================================
            // 5. Offline Reward Modal Popup
            // =========================================================================
            var modalDim = CreatePanel("OfflineRewardModal", safeGo.transform, new Color(0f, 0f, 0f, 0.76f));
            StretchFull(modalDim);

            var modalBox = CreateSlicedPanel("ModalBox", modalDim.transform, art.RoundedCard, new Color(0.14f, 0.18f, 0.26f, 1f));
            SetAnchors(modalBox, new Vector2(0.08f, 0.33f), new Vector2(0.92f, 0.67f));

            var modalBanner = CreateSlicedPanel("TitleBanner", modalBox.transform, art.PillBadge, new Color(0.22f, 0.28f, 0.40f, 1f));
            SetAnchors(modalBanner, new Vector2(0.10f, 0.74f), new Vector2(0.90f, 0.92f));
            Text modalTitle = CreateText("Title", modalBanner.transform, font, 34, FontStyle.Bold, new Color(1f, 0.84f, 0.28f, 1f), TextAnchor.MiddleCenter);
            modalTitle.text = "오프라인 퇴근 수익";
            StretchFull(modalTitle.rectTransform);

            Text modalMsg = CreateText("Message", modalBox.transform, font, 28, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter);
            SetAnchors(modalMsg.rectTransform, new Vector2(0.06f, 0.32f), new Vector2(0.94f, 0.70f));

            var claimGo = CreateSlicedPanel("ClaimButton", modalBox.transform, art.RoundedButton, new Color(0.20f, 0.74f, 0.44f, 1f));
            SetAnchors(claimGo, new Vector2(0.18f, 0.08f), new Vector2(0.82f, 0.28f));
            var claimBtn = claimGo.gameObject.AddComponent<Button>();
            Text claimLbl = CreateText("Label", claimGo.transform, font, 32, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            claimLbl.text = "수령하기";
            StretchFull(claimLbl.rectTransform);

            var offlinePopup = safeGo.gameObject.AddComponent<OfflineRewardPopup>();
            offlinePopup.Configure(gameManager, modalDim.gameObject, modalMsg, claimBtn);
            modalDim.gameObject.SetActive(false);

            // Save Scene
            string sceneDir = Path.GetDirectoryName(MainScenePath);
            if (!string.IsNullOrEmpty(sceneDir) && !Directory.Exists(sceneDir))
            {
                Directory.CreateDirectory(sceneDir);
            }

            EditorSceneManager.SaveScene(scene, MainScenePath);
        }

        private static void RegisterSceneInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static RectTransform CreateSlicedPanel(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
            }
            img.color = color;
            return go.GetComponent<RectTransform>();
        }

        private static RectTransform CreateSpriteImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return go.GetComponent<RectTransform>();
        }

        private static Text CreateText(
            string name,
            Transform parent,
            Font font,
            int fontSize,
            FontStyle style,
            Color color,
            TextAnchor alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
