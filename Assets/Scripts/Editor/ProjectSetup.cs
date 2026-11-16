using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace DreamCase.EditorTools
{
    /// <summary>
    /// One-time project setup, kept as menu items so the result can be rebuilt at any time:
    /// sprite import settings, the GameAssets catalogue, and the two scenes with their
    /// hierarchies and serialized references.
    /// </summary>
    public static class ProjectSetup
    {
        private const string ArtRoot = "Assets/Art";
        private const string ScenesRoot = "Assets/Scenes";
        private const string GameAssetsPath = "Assets/Resources/GameAssets.asset";
        private const string FontSourcePath = "Assets/Fonts/Fredoka-Bold.ttf";
        private const string FontAssetPath = "Assets/Fonts/Fredoka-Bold SDF.asset";
        private const string TmpEssentialsPackage = "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";

        private static readonly Vector2 ReferenceResolution = new Vector2(1125f, 2000f);
        private static readonly Color DarkText = new Color(0.36f, 0.2f, 0.09f);

        // Sprites that are stretched with 9-slicing: left, bottom, right, top borders in pixels.
        private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
        {
            { "grid_background", new Vector4(28, 28, 28, 28) },
            { "button", new Vector4(72, 0, 4, 0) },
            { "button_frame", new Vector4(72, 0, 4, 0) },
            { "popup_base", new Vector4(160, 260, 160, 160) },
        };

        [MenuItem("Dream Games/Setup/1. Import TextMesh Pro Essentials")]
        public static void ImportTextMeshPro()
        {
            if (TmpReady())
            {
                Debug.Log("TextMesh Pro essentials are already imported.");
                return;
            }

            AssetDatabase.ImportPackage(TmpEssentialsPackage, false);
        }

        [MenuItem("Dream Games/Setup/2. Configure Sprites And Assets")]
        public static void ConfigureAssets()
        {
            ConfigureSprites();
            BuildGameAssets();

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.companyName = "Case Study";
            PlayerSettings.productName = "Dream Games Case Study";
            AssetDatabase.SaveAssets();
            Debug.Log("Sprites and GameAssets configured.");
        }

        [MenuItem("Dream Games/Setup/3. Build Scenes")]
        public static void BuildScenes()
        {
            if (!TmpReady())
            {
                Debug.LogError("Import TextMesh Pro essentials first (Dream Games > Setup > 1).");
                return;
            }

            Directory.CreateDirectory(ScenesRoot);
            string mainPath = BuildMainScene();
            string levelPath = BuildLevelScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(mainPath, true),
                new EditorBuildSettingsScene(levelPath, true)
            };

            EditorSceneManager.OpenScene(mainPath);
            PlayFromMainScene.SetStartScene();
            Debug.Log("MainScene and LevelScene built.");
        }

        private static bool TmpReady()
        {
            return File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset");
        }

        // ------------------------------------------------------------------ sprites and assets

        private static void ConfigureSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtRoot }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer == null) continue;

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 4096;

                // Full-rect meshes are required for sliced sprites and keep sprite bounds equal to the image size.
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);

                Borders.TryGetValue(Path.GetFileNameWithoutExtension(path), out Vector4 border);
                importer.spriteBorder = border;

                importer.SaveAndReimport();
            }
        }

        private static void BuildGameAssets()
        {
            var assets = AssetDatabase.LoadAssetAtPath<GameAssets>(GameAssetsPath);
            if (assets == null)
            {
                assets = ScriptableObject.CreateInstance<GameAssets>();
                AssetDatabase.CreateAsset(assets, GameAssetsPath);
            }

            assets.cubes = new[]
            {
                Cube(CubeColor.Red, "red"),
                Cube(CubeColor.Green, "green"),
                Cube(CubeColor.Blue, "blue"),
                Cube(CubeColor.Yellow, "yellow")
            };

            assets.rocketHorizontal = Art("SpecialItems/Rocket/horizontal_rocket");
            assets.rocketVertical = Art("SpecialItems/Rocket/vertical_rocket");
            assets.rocketPartLeft = Art("SpecialItems/Rocket/horizontal_rocket_part_left");
            assets.rocketPartRight = Art("SpecialItems/Rocket/horizontal_rocket_part_right");
            assets.rocketPartTop = Art("SpecialItems/Rocket/vertical_rocket_part_top");
            assets.rocketPartBottom = Art("SpecialItems/Rocket/vertical_rocket_part_bottom");
            assets.rocketStar = Art("SpecialItems/Rocket/Particles/particle_star");
            assets.rocketSmoke = Art("SpecialItems/Rocket/Particles/particle_smoke");

            assets.tnt = Art("SpecialItems/TNT/TNT");
            assets.tntParticles = ArtFolder("SpecialItems/TNT/Particles");

            assets.vaseFull = Art("Obstacles/Vase/vase_01");
            assets.vaseDamaged = Art("Obstacles/Vase/vase_02");
            assets.vaseParticles = ArtFolder("Obstacles/Vase/Particles");

            assets.stone = Art("Obstacles/Stone/stone");
            assets.stoneParticles = ArtFolder("Obstacles/Stone/Particles");

            assets.chaliceBoxBase = Art("Obstacles/ChaliceBox/ChaliceBoxBg");
            assets.chaliceBoxDoors = Art("Obstacles/ChaliceBox/ChaliceBoxDoors");
            assets.chalice = Art("Obstacles/ChaliceBox/Chalice");
            assets.chaliceDoorParticles = ArtFolder("Obstacles/ChaliceBox/Particles/DoorParticles");
            assets.chaliceBaseParticles = ArtFolder("Obstacles/ChaliceBox/Particles/BaseParticles");

            EditorUtility.SetDirty(assets);
        }

        private static GameAssets.CubeSprites Cube(CubeColor color, string name)
        {
            return new GameAssets.CubeSprites
            {
                color = color,
                normal = Art($"Cubes/DefaultState/{name}"),
                rocketHint = Art($"Cubes/RocketState/{name}_rocket"),
                tntHint = Art($"Cubes/TntState/{name}_tnt"),
                particle = Art($"Cubes/Particles/particle_{name}")
            };
        }

        private static Sprite Art(string relativePath)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtRoot}/{relativePath}.png");
            if (sprite == null) Debug.LogWarning($"Sprite not found: {relativePath}");
            return sprite;
        }

        private static Sprite[] ArtFolder(string relativeFolder)
        {
            var sprites = new List<Sprite>();
            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { $"{ArtRoot}/{relativeFolder}" });
            var paths = new List<string>();
            foreach (string guid in guids) paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            paths.Sort();
            foreach (string path in paths)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite != null) sprites.Add(sprite);
            }

            return sprites.ToArray();
        }

        // ------------------------------------------------------------------ main scene

        private static string BuildMainScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera(new Color(0.1f, 0.1f, 0.15f));
            RectTransform canvas = CreateCanvas("Canvas");
            CreateEventSystem();

            // Envelope the screen so the area image always fills it, whatever the aspect ratio.
            Sprite backgroundSprite = Art("Menu/background");
            Image background = CreateImage(canvas, "Background", backgroundSprite);
            Stretch(background.rectTransform);
            var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = backgroundSprite.rect.width / backgroundSprite.rect.height;

            Button levelButton = CreateButton(canvas, "LevelButton", new Vector2(520f, 220f), "Level 1", 84f, out TMP_Text label);
            var buttonRect = (RectTransform)levelButton.transform;
            buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(0.5f, 0f);
            buttonRect.anchoredPosition = new Vector2(0f, 330f);

            var controller = new GameObject("MainMenu").AddComponent<MainMenuController>();
            Wire(controller, "levelButton", levelButton);
            Wire(controller, "levelLabel", label);

            string path = $"{ScenesRoot}/{SceneNames.Main}.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // ------------------------------------------------------------------ level scene

        private static string BuildLevelScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Camera camera = CreateCamera(new Color(0.16f, 0.1f, 0.3f));
            camera.orthographicSize = 10f;
            var cameraShake = camera.gameObject.AddComponent<CameraShake>();

            var background = new GameObject("Background").AddComponent<SpriteRenderer>();
            background.sprite = Art("Menu/background");
            background.sortingOrder = -100;

            // Board with its frame, mask and item container.
            var boardObject = new GameObject("Board");
            var board = boardObject.AddComponent<Board>();
            var layout = boardObject.AddComponent<BoardLayout>();

            var frame = CreateChild(boardObject.transform, "Frame").AddComponent<SpriteRenderer>();
            frame.sprite = Art("UI/Gameplay/grid_background");
            frame.drawMode = SpriteDrawMode.Sliced;
            frame.sortingOrder = -20;

            var mask = CreateChild(boardObject.transform, "ItemMask").AddComponent<SpriteMask>();
            Transform itemsRoot = CreateChild(boardObject.transform, "Items").transform;

            Wire(board, "itemsRoot", itemsRoot);
            Wire(layout, "worldCamera", camera);
            Wire(layout, "background", background);
            Wire(layout, "frame", frame);
            Wire(layout, "itemMask", mask);

            // Gameplay systems.
            var systems = new GameObject("Systems");
            var controller = systems.AddComponent<LevelController>();
            var explosions = systems.AddComponent<ExplosionSystem>();
            var fallSystem = systems.AddComponent<FallSystem>();
            var input = systems.AddComponent<BoardInput>();
            var effects = CreateChild(systems.transform, "Effects").AddComponent<EffectsPlayer>();

            Wire(input, "worldCamera", camera);
            Wire(input, "board", board);

            // UI.
            RectTransform canvas = CreateCanvas("Canvas");
            CreateEventSystem();
            LevelHud hud = BuildHud(canvas, camera);
            FailPopup failPopup = BuildFailPopup(canvas);
            WinCelebration winCelebration = BuildWinCelebration(canvas);

            Wire(controller, "board", board);
            Wire(controller, "layout", layout);
            Wire(controller, "input", input);
            Wire(controller, "explosions", explosions);
            Wire(controller, "fallSystem", fallSystem);
            Wire(controller, "effects", effects);
            Wire(controller, "cameraShake", cameraShake);
            Wire(controller, "hud", hud);
            Wire(controller, "failPopup", failPopup);
            Wire(controller, "winCelebration", winCelebration);

            string path = $"{ScenesRoot}/{SceneNames.Level}.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static LevelHud BuildHud(RectTransform canvas, Camera worldCamera)
        {
            // The bar art is 1125x650 px. Children are positioned in the art's own pixel coordinates.
            Image bar = CreateImage(canvas, "TopBar", Art("UI/Gameplay/Top/top_ui"));
            RectTransform barRect = bar.rectTransform;
            barRect.anchorMin = new Vector2(0.5f, 1f);
            barRect.anchorMax = new Vector2(0.5f, 1f);
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.sizeDelta = new Vector2(1125f, 650f);
            barRect.anchoredPosition = new Vector2(0f, 60f);

            var hud = bar.gameObject.AddComponent<LevelHud>();

            PlaceInBar(CreateText(barRect, "GoalTitle", "Goal", 56f, Color.white).rectTransform, 180f, 137f, new Vector2(280f, 80f));
            PlaceInBar(CreateText(barRect, "MoveTitle", "Move", 56f, Color.white).rectTransform, 945f, 137f, new Vector2(280f, 80f));

            RectTransform goalBox = CreateRect(barRect, "GoalBox");
            PlaceInBar(goalBox, 178f, 359f, new Vector2(260f, 260f));

            var goalViews = new Object[3];
            for (int i = 0; i < goalViews.Length; i++) goalViews[i] = BuildGoalView(goalBox, i);

            TMP_Text movesLabel = CreateText(barRect, "MovesLabel", "20", 130f, DarkText);
            PlaceInBar(movesLabel.rectTransform, 950f, 359f, new Vector2(260f, 220f));

            WireArray(hud, "goalViews", goalViews);
            Wire(hud, "movesLabel", movesLabel);

            // Collected goal icons fly across this layer, above the bar but under the popups.
            RectTransform flyLayer = CreateRect(canvas, "GoalFlyLayer");
            Stretch(flyLayer);
            Wire(hud, "worldCamera", worldCamera);
            Wire(hud, "flyLayer", flyLayer);
            return hud;
        }

        private static GoalView BuildGoalView(RectTransform parent, int index)
        {
            RectTransform root = CreateRect(parent, $"Goal{index + 1}");
            root.sizeDelta = new Vector2(120f, 120f);
            var view = root.gameObject.AddComponent<GoalView>();

            Image icon = CreateImage(root, "Icon", Art("Obstacles/Stone/stone"));
            icon.rectTransform.sizeDelta = new Vector2(92f, 92f);
            icon.rectTransform.anchoredPosition = new Vector2(-8f, 8f);
            icon.preserveAspect = true;

            TMP_Text count = CreateText(root, "Count", "0", 54f, DarkText);
            count.rectTransform.sizeDelta = new Vector2(120f, 60f);
            count.rectTransform.anchoredPosition = new Vector2(42f, -40f);

            Image check = CreateImage(root, "Check", Art("UI/Gameplay/Top/goal_check"));
            check.rectTransform.sizeDelta = new Vector2(56f, 56f);
            check.rectTransform.anchoredPosition = new Vector2(34f, -38f);
            check.preserveAspect = true;

            Wire(view, "icon", icon);
            Wire(view, "countLabel", count);
            Wire(view, "checkMark", check);
            return view;
        }

        private static FailPopup BuildFailPopup(RectTransform canvas)
        {
            RectTransform root = CreateRect(canvas, "FailPopup");
            Stretch(root);
            var popup = root.gameObject.AddComponent<FailPopup>();

            Image dim = CreateImage(root, "Dim", null);
            dim.color = new Color(0f, 0f, 0f, 0.72f);
            dim.raycastTarget = true;
            Stretch(dim.rectTransform);
            var dimGroup = dim.gameObject.AddComponent<CanvasGroup>();

            Image panel = CreateImage(root, "Panel", Art("UI/Gameplay/Popup/popup_base"));
            panel.type = Image.Type.Sliced;
            panel.rectTransform.sizeDelta = new Vector2(900f, 900f);

            Image ribbon = CreateImage(panel.rectTransform, "Ribbon", Art("UI/Gameplay/Popup/popup_ribbon"));
            ribbon.rectTransform.sizeDelta = new Vector2(962f, 327f);
            ribbon.rectTransform.anchoredPosition = new Vector2(0f, 340f);

            TMP_Text title = CreateText(ribbon.rectTransform, "Title", "Out of Moves!", 84f, Color.white);
            title.rectTransform.sizeDelta = new Vector2(800f, 140f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 20f);

            TMP_Text message = CreateText(panel.rectTransform, "Message", "You were so close.\nGive it another go!", 60f, Color.white);
            message.rectTransform.sizeDelta = new Vector2(760f, 260f);
            message.rectTransform.anchoredPosition = new Vector2(0f, 20f);

            Button tryAgain = CreateButton(panel.rectTransform, "TryAgainButton", new Vector2(520f, 200f), "Try Again", 72f, out _);
            ((RectTransform)tryAgain.transform).anchoredPosition = new Vector2(0f, -260f);

            Image closeImage = CreateImage(panel.rectTransform, "CloseButton", Art("UI/Gameplay/Popup/close_button"));
            closeImage.raycastTarget = true;
            closeImage.rectTransform.sizeDelta = new Vector2(150f, 150f);
            closeImage.rectTransform.anchoredPosition = new Vector2(420f, 420f);
            var close = closeImage.gameObject.AddComponent<Button>();
            close.targetGraphic = closeImage;
            closeImage.gameObject.AddComponent<ButtonPressFeedback>();

            Wire(popup, "dim", dimGroup);
            Wire(popup, "panel", panel.rectTransform);
            Wire(popup, "closeButton", close);
            Wire(popup, "tryAgainButton", tryAgain);

            root.gameObject.SetActive(false);
            return popup;
        }

        private static WinCelebration BuildWinCelebration(RectTransform canvas)
        {
            RectTransform root = CreateRect(canvas, "WinCelebration");
            Stretch(root);
            var celebration = root.gameObject.AddComponent<WinCelebration>();

            Image dim = CreateImage(root, "Dim", null);
            dim.color = new Color(0.05f, 0f, 0.15f, 0.78f);
            dim.raycastTarget = true;
            Stretch(dim.rectTransform);
            var dimGroup = dim.gameObject.AddComponent<CanvasGroup>();

            TMP_Text title = CreateText(root, "Title", "Perfect!", 150f, Color.white);
            title.rectTransform.sizeDelta = new Vector2(1000f, 220f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 480f);

            RectTransform sparkles = CreateRect(root, "Sparkles");
            sparkles.anchoredPosition = new Vector2(0f, 60f);

            Image star = CreateImage(root, "Star", Art("UI/Gameplay/Celebration/star"));
            star.rectTransform.sizeDelta = new Vector2(560f, 527f);
            star.rectTransform.anchoredPosition = new Vector2(0f, 60f);

            TMP_Text tap = CreateText(root, "TapLabel", "Tap To Continue", 70f, Color.white);
            tap.rectTransform.sizeDelta = new Vector2(1000f, 120f);
            tap.rectTransform.anchoredPosition = new Vector2(0f, -560f);

            Wire(celebration, "dim", dimGroup);
            Wire(celebration, "title", title.rectTransform);
            Wire(celebration, "star", star.rectTransform);
            Wire(celebration, "tapLabel", tap.rectTransform);
            Wire(celebration, "sparkleRoot", sparkles);
            Wire(celebration, "sparkleSprite", Art("UI/Gameplay/Celebration/Particles/additive_particle_star"));

            root.gameObject.SetActive(false);
            return celebration;
        }

        // ------------------------------------------------------------------ building blocks

        private static Camera CreateCamera(Color backgroundColor)
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = backgroundColor;
            cameraObject.AddComponent<AudioListener>();
            return camera;
        }

        private static RectTransform CreateCanvas(string name)
        {
            var canvasObject = new GameObject(name, typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            // Expand keeps the whole 1125x2000 design area on screen at any aspect ratio, at the
            // same 100 px per world unit scale that BoardLayout gives the camera.
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            canvasObject.AddComponent<GraphicRaycaster>();
            return (RectTransform)canvasObject.transform;
        }

        private static void CreateEventSystem()
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        private static GameObject CreateChild(Transform parent, string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child;
        }

        private static RectTransform CreateRect(Transform parent, string name)
        {
            var rectObject = new GameObject(name, typeof(RectTransform));
            rectObject.transform.SetParent(parent, false);
            return (RectTransform)rectObject.transform;
        }

        private static Image CreateImage(Transform parent, string name, Sprite sprite)
        {
            RectTransform rect = CreateRect(parent, name);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            if (sprite != null) rect.sizeDelta = sprite.rect.size;
            return image;
        }

        private static TMP_Text CreateText(Transform parent, string name, string content, float size, Color color)
        {
            RectTransform rect = CreateRect(parent, name);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.font = LoadOrCreateFont();
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>
        /// Returns the TextMesh Pro font asset used by all UI text, creating it from the Fredoka
        /// TTF the first time. The atlas is filled with the printable ASCII set and then made
        /// static, so playing the game never modifies the asset.
        /// </summary>
        private static TMP_FontAsset LoadOrCreateFont()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (existing != null) return existing;

            var source = AssetDatabase.LoadAssetAtPath<Font>(FontSourcePath);
            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);

            AssetDatabase.CreateAsset(fontAsset, FontAssetPath);
            fontAsset.material.name = "Fredoka-Bold Atlas Material";
            fontAsset.atlasTexture.name = "Fredoka-Bold Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);

            var characters = new System.Text.StringBuilder();
            for (char c = ' '; c <= '~'; c++) characters.Append(c);
            fontAsset.TryAddCharacters(characters.ToString());
            fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        /// <summary>
        /// Builds a green button from the half-button art: each sprite is the left half, so it is
        /// drawn once normally and once mirrored, with an orange frame behind.
        /// </summary>
        private static Button CreateButton(Transform parent, string name, Vector2 size, string caption, float fontSize, out TMP_Text label)
        {
            RectTransform root = CreateRect(parent, name);
            root.sizeDelta = size;

            // An invisible full-size graphic receives the clicks for the whole button.
            var hitArea = root.gameObject.AddComponent<Image>();
            hitArea.color = new Color(1f, 1f, 1f, 0f);

            CreateMirroredHalves(root, "Frame", Art("UI/Menu/button_frame"), 14f);
            CreateMirroredHalves(root, "Fill", Art("UI/Menu/button"), 0f);

            label = CreateText(root, "Label", caption, fontSize, Color.white);
            Stretch(label.rectTransform);

            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = hitArea;
            button.transition = Selectable.Transition.None;
            root.gameObject.AddComponent<ButtonPressFeedback>();
            return button;
        }

        private static void CreateMirroredHalves(RectTransform parent, string name, Sprite halfSprite, float outset)
        {
            RectTransform holder = CreateRect(parent, name);
            Stretch(holder);
            holder.offsetMin = new Vector2(-outset, -outset);
            holder.offsetMax = new Vector2(outset, outset);

            for (int side = 0; side < 2; side++)
            {
                Image half = CreateImage(holder, side == 0 ? "Left" : "Right", halfSprite);
                half.type = Image.Type.Sliced;
                RectTransform rect = half.rectTransform;
                rect.anchorMin = new Vector2(side * 0.5f, 0f);
                rect.anchorMax = new Vector2(side * 0.5f + 0.5f, 1f);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                if (side == 1) rect.localScale = new Vector3(-1f, 1f, 1f);
            }
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        /// <summary>Positions a rect by its centre, given in pixels from the top-left corner of the bar art.</summary>
        private static void PlaceInBar(RectTransform rect, float x, float yFromTop, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = new Vector2(x, -yFromTop);
        }

        /// <summary>Assigns a private [SerializeField] reference by name, the same way the Inspector would.</summary>
        private static void Wire(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"Field '{field}' was not found on {target.GetType().Name}.");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireArray(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
