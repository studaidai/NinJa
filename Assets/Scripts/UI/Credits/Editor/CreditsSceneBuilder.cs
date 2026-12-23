using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RubyAdventure.Credits.Editor
{
    public static class CreditsSceneBuilder
    {
        private const string FinalScenePath = "Assets/Scenes/Final.unity";
        private const string FontAssetPath = "Assets/NotoSansSC-Regular SDF.asset";
        private const string DataFolderPath = "Assets/Data/Credits";
        private const string DataAssetPath = DataFolderPath + "/CreditsData.asset";
        private const string CreditsRootName = "CreditsRoot";
        private const string MenuSceneName = "Menu";

        [MenuItem("Tools/Credits/Rebuild Final Credits")]
        public static void BuildFinalCredits()
        {
            if (SceneManager.GetActiveScene().path != FinalScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(FinalScenePath, OpenSceneMode.Single);
            }

            BuildInActiveScene();
            Selection.activeGameObject = GameObject.Find(CreditsRootName);
        }

        public static void BuildFinalCreditsBatch()
        {
            Scene scene = EditorSceneManager.OpenScene(FinalScenePath, OpenSceneMode.Single);
            BuildInActiveScene();

            if (!EditorSceneManager.SaveScene(scene))
            {
                throw new System.InvalidOperationException("Failed to save " + FinalScenePath);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Final credits scene built.");
        }

        private static void BuildInActiveScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != FinalScenePath)
            {
                throw new System.InvalidOperationException("Open " + FinalScenePath + " before building credits.");
            }

            Canvas canvas = FindCanvas(scene);
            if (canvas == null)
            {
                throw new System.InvalidOperationException("The Final scene has no Canvas.");
            }

            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (font == null)
            {
                throw new System.InvalidOperationException("Missing TMP font asset at " + FontAssetPath);
            }

            CreditsData data = LoadOrCreateData();

            Transform existingRoot = canvas.transform.Find(CreditsRootName);
            if (existingRoot != null)
            {
                Object.DestroyImmediate(existingRoot.gameObject);
            }

            GameObject root = CreateUIObject(CreditsRootName, canvas.transform);
            Stretch(root.GetComponent<RectTransform>());

            GameObject viewportObject = CreateUIObject("Viewport", root.transform);
            RectTransform viewportRect = viewportObject.GetComponent<RectTransform>();
            viewportRect.anchorMin = new Vector2(0.12f, 0f);
            viewportRect.anchorMax = new Vector2(0.88f, 1f);
            viewportRect.pivot = new Vector2(0.5f, 0.5f);
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;

            RectMask2D mask = viewportObject.AddComponent<RectMask2D>();
            mask.padding = Vector4.zero;

            GameObject contentObject = CreateUIObject("Content", viewportObject.transform);
            RectTransform contentRect = contentObject.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.5f, 0.5f);
            contentRect.anchorMax = new Vector2(0.5f, 0.5f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(1200f, 100f);

            TextMeshProUGUI text = contentObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = 36f;
            text.enableAutoSizing = false;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Top;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            text.richText = true;
            text.raycastTarget = false;
            text.text = data.BuildRichText();

            Vector2 preferred = text.GetPreferredValues(text.text, 1200f, 0f);
            contentRect.sizeDelta = new Vector2(1200f, Mathf.Ceil(Mathf.Max(preferred.y, 1f)) + 2f);
            text.ForceMeshUpdate();

            CreditsScroller scroller = root.AddComponent<CreditsScroller>();
            SerializedObject serializedScroller = new SerializedObject(scroller);
            serializedScroller.FindProperty("viewport").objectReferenceValue = viewportRect;
            serializedScroller.FindProperty("content").objectReferenceValue = contentRect;
            serializedScroller.FindProperty("contentText").objectReferenceValue = text;
            serializedScroller.FindProperty("credits").objectReferenceValue = data;
            serializedScroller.FindProperty("scrollSpeed").floatValue = 120f;
            serializedScroller.FindProperty("startGap").floatValue = 40f;
            serializedScroller.FindProperty("endGap").floatValue = 40f;
            serializedScroller.FindProperty("horizontalPadding").floatValue = 80f;
            serializedScroller.FindProperty("loop").boolValue = false;
            serializedScroller.FindProperty("playOnEnable").boolValue = true;
            serializedScroller.FindProperty("loadSceneOnFinish").boolValue = true;
            serializedScroller.FindProperty("nextSceneName").stringValue = MenuSceneName;
            serializedScroller.FindProperty("loadSceneDelay").floatValue = 0.5f;
            serializedScroller.FindProperty("returnToMenuOnEscape").boolValue = true;
            serializedScroller.FindProperty("menuSceneName").stringValue = MenuSceneName;
            serializedScroller.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
        }

        private static CreditsData LoadOrCreateData()
        {
            EnsureFolder("Assets/Data");
            EnsureFolder(DataFolderPath);

            CreditsData data = AssetDatabase.LoadAssetAtPath<CreditsData>(DataAssetPath);
            if (data != null) return data;

            data = ScriptableObject.CreateInstance<CreditsData>();
            data.Title = "制作人员名单";
            data.Subtitle = "感谢游玩";
            data.Sections.Add(new CreditsSection("游戏策划", "玩法设计\n关卡设计\n系统设计"));
            data.Sections.Add(new CreditsSection("程序开发", "客户端程序\n玩法程序\n工具支持"));
            data.Sections.Add(new CreditsSection("美术设计", "角色原画\n场景美术\n界面设计\n特效制作"));
            data.Sections.Add(new CreditsSection("音频制作", "音乐制作\n音效设计"));
            data.Sections.Add(new CreditsSection("测试与反馈", "测试团队\n社区反馈"));
            data.Sections.Add(new CreditsSection("特别鸣谢", "所有参与测试与反馈的玩家\n感谢你们的支持与陪伴"));

            AssetDatabase.CreateAsset(data, DataAssetPath);
            EditorUtility.SetDirty(data);
            return data;
        }

        private static Canvas FindCanvas(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Canvas canvas = root.GetComponentInChildren<Canvas>(true);
                if (canvas != null) return canvas;
            }

            return null;
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.layer = LayerMask.NameToLayer("UI");
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.localRotation = Quaternion.identity;
            gameObject.transform.localScale = Vector3.one;
            return gameObject;
        }

        private static void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            int slashIndex = path.LastIndexOf('/');
            string parent = path.Substring(0, slashIndex);
            string folder = path.Substring(slashIndex + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
