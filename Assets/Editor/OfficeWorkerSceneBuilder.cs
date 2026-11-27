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

        [MenuItem("Tools/OfficeWorker/Build Main Scene & Configure Android")]
        public static void BuildMainSceneAndConfigure()
        {
            ConfigureAndroidSettings();
            Sprite whiteSprite = EnsureWhiteSpriteAsset();
            BuildScene(whiteSprite);
            RegisterSceneInBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[OfficeWorker] MainGame scene & Android settings built successfully.");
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

        private static Sprite EnsureWhiteSpriteAsset()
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

            var importer = AssetImporter.GetAtPath(WhiteSpritePath) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(WhiteSpritePath);
        }

        private static void BuildScene(Sprite whiteSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Font font = KoreanFontProvider.GetFont();

            // Camera
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.09f, 0.11f, 0.15f, 1f);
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

            // 1. Top HUD (top 22%)
            var topHud = CreatePanel("TopHUD", safeGo.transform, new Color(0.12f, 0.14f, 0.19f, 0.96f));
            SetAnchors(topHud, new Vector2(0f, 0.78f), new Vector2(1f, 1f));

            Text rankBadge = CreateText("RankBadge", topHud.transform, font, 32, FontStyle.Bold, new Color(0.45f, 0.78f, 1f, 1f), TextAnchor.MiddleLeft);
            SetAnchors(rankBadge.rectTransform, new Vector2(0.04f, 0.72f), new Vector2(0.60f, 0.96f));

            Text prestigeBadge = CreateText("PrestigeBadge", topHud.transform, font, 26, FontStyle.Bold, new Color(1f, 0.80f, 0.30f, 1f), TextAnchor.MiddleRight);
            SetAnchors(prestigeBadge.rectTransform, new Vector2(0.60f, 0.72f), new Vector2(0.96f, 0.96f));

            Text moneyText = CreateText("MoneyText", topHud.transform, font, 54, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            SetAnchors(moneyText.rectTransform, new Vector2(0.04f, 0.42f), new Vector2(0.96f, 0.74f));

            Text cpsText = CreateText("CpsText", topHud.transform, font, 26, FontStyle.Normal, new Color(0.55f, 0.92f, 0.65f, 1f), TextAnchor.MiddleLeft);
            SetAnchors(cpsText.rectTransform, new Vector2(0.04f, 0.22f), new Vector2(0.50f, 0.42f));

            Text tapText = CreateText("TapIncomeText", topHud.transform, font, 26, FontStyle.Normal, new Color(0.95f, 0.82f, 0.42f, 1f), TextAnchor.MiddleRight);
            SetAnchors(tapText.rectTransform, new Vector2(0.50f, 0.22f), new Vector2(0.96f, 0.42f));

            // Fever Bar
            var feverBg = CreatePanel("FeverBarBg", topHud.transform, new Color(0.20f, 0.23f, 0.29f, 1f));
            SetAnchors(feverBg, new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.19f));

            var feverFillGo = CreateUIObject("FeverFill", feverBg.transform);
            var feverFillRect = feverFillGo.GetComponent<RectTransform>();
            StretchFull(feverFillRect);
            var feverFillImage = feverFillGo.AddComponent<Image>();
            feverFillImage.sprite = whiteSprite;
            feverFillImage.type = Image.Type.Filled;
            feverFillImage.fillMethod = Image.FillMethod.Horizontal;
            feverFillImage.fillOrigin = 0;
            feverFillImage.fillAmount = 0f;
            feverFillImage.color = new Color(0.24f, 0.78f, 0.92f, 1f);

            Text feverStatus = CreateText("FeverStatusText", feverBg.transform, font, 22, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(feverStatus.rectTransform);

            // 2. Center Tap Stage (43% ~ 78%)
            var centerStage = CreatePanel("CenterTapStage", safeGo.transform, new Color(0.11f, 0.13f, 0.18f, 1f));
            SetAnchors(centerStage, new Vector2(0f, 0.43f), new Vector2(1f, 0.78f));

            // Desk
            var desk = CreatePanel("OfficeDesk", centerStage.transform, new Color(0.38f, 0.27f, 0.18f, 1f));
            SetAnchors(desk, new Vector2(0.14f, 0.10f), new Vector2(0.86f, 0.26f));

            // Protagonist Character
            var charGo = CreatePanel("ProtagonistCharacter", centerStage.transform, new Color(0.45f, 0.52f, 0.62f, 1f));
            SetAnchors(charGo, new Vector2(0.32f, 0.26f), new Vector2(0.68f, 0.78f));
            var charImage = charGo.GetComponent<Image>();
            Text charCaption = CreateText("CharacterCaption", charGo.transform, font, 32, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
            StretchFull(charCaption.rectTransform);

            // Floating Bonus Card Button ("법인카드 찬스!")
            var bonusGo = CreatePanel("BonusCardButton", centerStage.transform, new Color(0.95f, 0.70f, 0.10f, 1f));
            SetAnchors(bonusGo, new Vector2(0.64f, 0.74f), new Vector2(0.96f, 0.92f));
            var bonusBtn = bonusGo.gameObject.AddComponent<Button>();
            Text bonusText = CreateText("BonusCardLabel", bonusGo.transform, font, 24, FontStyle.Bold, Color.black, TextAnchor.MiddleCenter);
            bonusText.text = "법인카드\n찬스!";
            StretchFull(bonusText.rectTransform);
            bonusGo.gameObject.SetActive(false);

            // Floating text container & Input
            var fxContainer = CreateUIObject("FloatingTextContainer", centerStage.transform).GetComponent<RectTransform>();
            StretchFull(fxContainer);

            var tapInput = centerStage.gameObject.AddComponent<TapAreaInput>();
            tapInput.Configure(gameManager, centerStage, canvas);

            var fxSpawner = centerStage.gameObject.AddComponent<TapFeedbackSpawner>();
            fxSpawner.Configure(gameManager, fxContainer, charGo);

            // 3. Bottom Tab Bar (36% ~ 43%)
            var tabBar = CreatePanel("BottomTabBar", safeGo.transform, new Color(0.10f, 0.12f, 0.16f, 1f));
            SetAnchors(tabBar, new Vector2(0f, 0.36f), new Vector2(1f, 0.43f));
            var tabLayout = tabBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            tabLayout.spacing = 8f;
            tabLayout.padding = new RectOffset(10, 10, 8, 8);
            tabLayout.childControlWidth = true;
            tabLayout.childControlHeight = true;
            tabLayout.childForceExpandWidth = true;
            tabLayout.childForceExpandHeight = true;

            string[] tabTitles = { "업무/승진", "팀원 채용", "재테크", "기업/이직" };
            var tabButtons = new Button[tabTitles.Length];
            for (int i = 0; i < tabTitles.Length; i++)
            {
                var btnGo = CreatePanel($"TabBtn_{i}", tabBar.transform, new Color(0.18f, 0.21f, 0.27f, 1f));
                tabButtons[i] = btnGo.gameObject.AddComponent<Button>();
                Text tabLbl = CreateText("Label", btnGo.transform, font, 26, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
                tabLbl.text = tabTitles[i];
                StretchFull(tabLbl.rectTransform);
            }

            // 4. Bottom Scroll Area (0% ~ 36%)
            var scrollGo = CreatePanel("UpgradeScrollView", safeGo.transform, new Color(0.08f, 0.10f, 0.13f, 1f));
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
            vlg.spacing = 12f;
            vlg.padding = new RectOffset(16, 16, 16, 24);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewport;
            scrollRect.content = content;

            var listView = scrollGo.gameObject.AddComponent<UpgradeListView>();
            listView.Configure(gameManager, content, tabButtons);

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
                charImage,
                charCaption,
                bonusBtn);

            // 5. Offline Reward Modal Popup
            var modalDim = CreatePanel("OfflineRewardModal", safeGo.transform, new Color(0f, 0f, 0f, 0.72f));
            StretchFull(modalDim);

            var modalBox = CreatePanel("ModalBox", modalDim.transform, new Color(0.16f, 0.19f, 0.25f, 1f));
            SetAnchors(modalBox, new Vector2(0.10f, 0.34f), new Vector2(0.90f, 0.66f));

            Text modalTitle = CreateText("Title", modalBox.transform, font, 38, FontStyle.Bold, new Color(1f, 0.84f, 0.28f, 1f), TextAnchor.MiddleCenter);
            modalTitle.text = "오프라인 퇴근 수익";
            SetAnchors(modalTitle.rectTransform, new Vector2(0.06f, 0.72f), new Vector2(0.94f, 0.94f));

            Text modalMsg = CreateText("Message", modalBox.transform, font, 28, FontStyle.Normal, Color.white, TextAnchor.MiddleCenter);
            SetAnchors(modalMsg.rectTransform, new Vector2(0.06f, 0.32f), new Vector2(0.94f, 0.70f));

            var claimGo = CreatePanel("ClaimButton", modalBox.transform, new Color(0.20f, 0.68f, 0.38f, 1f));
            SetAnchors(claimGo, new Vector2(0.20f, 0.08f), new Vector2(0.80f, 0.28f));
            var claimBtn = claimGo.gameObject.AddComponent<Button>();
            Text claimLbl = CreateText("Label", claimGo.transform, font, 30, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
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
