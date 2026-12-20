using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Martha.Portfolio.Editor {
    // Creates illustrative desktop scenes; does not reconstruct original XR scenes.
    public static class PortfolioDemoBuilder {
        private const string Folder = "Assets/MARTHA/GeneratedScenes";
        private static readonly string[] Names = {"MARTHA_Menu", "MARTHA_VR", "MARTHA_AR", "MARTHA_ELECTRO"};
        private static readonly Color Ink = new Color(0.08f, 0.15f, 0.22f);
        private static readonly Color Teal = new Color(0.04f, 0.44f, 0.48f);
        private static readonly Color Light = new Color(0.91f, 0.95f, 0.96f);

        [MenuItem("MARTHA/Generate Portfolio Demo")]
        public static void Generate() {
            if (Names.Any(n => File.Exists($"{Folder}/{n}.unity"))) {
                EditorUtility.DisplayDialog("MARTHA", "Generated scenes already exist. Move or rename them before regenerating.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();
            for (int i = 0; i < Names.Length; i++) {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                var root = new GameObject("MARTHA Portfolio", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(SceneChanger));
                var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                var scaler = root.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1280, 720);
                scaler.matchWidthOrHeight = .5f;
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                var panel = new GameObject("Background", typeof(RectTransform), typeof(Image));
                panel.transform.SetParent(root.transform, false);
                var bg = panel.GetComponent<RectTransform>(); bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one;
                bg.offsetMin = Vector2.zero; bg.offsetMax = Vector2.zero; panel.GetComponent<Image>().color = Light;
                var nav = root.GetComponent<SceneChanger>();
                Label(panel.transform, "M.A.R.T.H.A.  /  XR RESEARCH", 23, Teal, 0, 294, 1000, 45);
                if (i == 0) {
                    Label(panel.transform, "Biomedical training in mixed reality", 38, Ink, 0, 214, 1100, 76);
                    Label(panel.transform, "2025 academic project — desktop portfolio reconstruction", 21, Ink, 0, 147, 1050, 40);
                    Link(panel.transform, "Virtual laboratory", 48, nav, Names[1]);
                    Link(panel.transform, "Passthrough module", -25, nav, Names[2]);
                    Link(panel.transform, "Electrosurgery module", -98, nav, Names[3]);
                    Label(panel.transform, "Illustrative demo · original XR interaction is not restored", 17, Teal, 0, -225, 1050, 36);
                } else if (i == 1) {
                    Label(panel.transform, "Virtual laboratory", 38, Ink, 0, 212, 1050, 68);
                    var pageText = Label(panel.transform, "", 27, Ink, 0, 40, 860, 180);
                    var count = Label(panel.transform, "", 20, Teal, 0, -84, 300, 40);
                    var prev = MakeButton(panel.transform, "Previous", -160, -150, 245, 54);
                    var next = MakeButton(panel.transform, "Next", 160, -150, 245, 54);
                    var gallery = root.AddComponent<ImageGalleryVR>();
                    gallery.ConfigureExample(new[] {
                        "1. Training overview\n\nExplore an illustrative equipment information panel.",
                        "2. Multimedia resources\n\nThe original project linked videos and audio to interactions.",
                        "3. Documentation viewer\n\nThe original gallery displayed technical manual pages."
                    }, pageText, count, prev, next);
                    UnityEventTools.AddPersistentListener(prev.onClick, gallery.ShowPreviousImage);
                    UnityEventTools.AddPersistentListener(next.onClick, gallery.ShowNextImage);
                    Link(panel.transform, "Back to menu", -250, nav, Names[0]);
                } else {
                    Label(panel.transform, i == 2 ? "Passthrough module" : "Electrosurgery module", 38, Ink, 0, 212, 1050, 68);
                    Label(panel.transform, i == 2
                        ? "Original experience: spatial information panels and hand tracking.\n\nMeta XR restoration is pending."
                        : "Original compiled scene: 4 ELECTRO.\n\nEquipment-specific assets and XR interactions remain pending.", 27, Ink, 0, 40, 900, 210);
                    Link(panel.transform, "Back to menu", -250, nav, Names[0]);
                }
                if (!EditorSceneManager.SaveScene(scene, $"{Folder}/{Names[i]}.unity"))
                    throw new IOException("Could not save generated demo scene.");
            }
            var existing = EditorBuildSettings.scenes.Where(s => !Names.Any(n => s.path == $"{Folder}/{n}.unity"));
            EditorBuildSettings.scenes = existing.Concat(Names.Select(n => new EditorBuildSettingsScene($"{Folder}/{n}.unity", true))).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene($"{Folder}/{Names[0]}.unity");
            Debug.Log("MARTHA portfolio demo created. Press Play to explore.");
        }

        private static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height) {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = new Vector2(x, y); rt.sizeDelta = new Vector2(width, height);
            return rt;
        }
        private static Text Label(Transform parent, string content, int size, Color color, float x, float y, float w, float h) {
            var rt = Rect(parent, "Label", x, y, w, h);
            var text = rt.gameObject.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content; text.fontSize = size; text.color = color; text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false; return text;
        }
        private static Button MakeButton(Transform parent, string title, float x, float y, float w = 450, float h = 58) {
            var rt = Rect(parent, title, x, y, w, h);
            var image = rt.gameObject.AddComponent<Image>(); image.color = Teal;
            var button = rt.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            Label(rt, title, 22, Color.white, 0, 0, w, h);
            return button;
        }
        private static void Link(Transform parent, string title, float y, SceneChanger nav, string scene) {
            var button = MakeButton(parent, title, 0, y);
            UnityEventTools.AddStringPersistentListener(button.onClick, nav.ChangeScene, scene);
        }
    }
}
