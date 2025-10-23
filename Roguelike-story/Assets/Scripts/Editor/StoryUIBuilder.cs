using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.Reflection;

namespace RoguelikeStory.Editor
{
    /// <summary>
    /// StoryUI를 위한 완전한 UGUI 구조를 생성하는 에디터 도구
    /// </summary>
    public static class StoryUIBuilder
    {
        [MenuItem("Tools/Story/Build StoryUI")]
        public static void BuildCompleteStoryUI()
        {
            // 1. StoryUI GameObject 찾기 또는 생성
            var storyUIObj = GameObject.Find("StoryUI");
            if (storyUIObj == null)
            {
                Debug.LogError("StoryUI GameObject not found in scene!");
                return;
            }

            // 2. StoryUI 컴포넌트 확인
            var storyUI = storyUIObj.GetComponent<StoryUI>();
            if (storyUI == null)
            {
                storyUI = storyUIObj.AddComponent<StoryUI>();
            }

            // 3. 기존 하위 오브젝트 정리 (자동)
            Debug.Log("Clearing existing children of StoryUI...");
            while (storyUIObj.transform.childCount > 0)
            {
                Object.DestroyImmediate(storyUIObj.transform.GetChild(0).gameObject);
            }

            // 4. RectTransform 설정 (전체 화면)
            var rect = storyUIObj.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // 5. Background 생성
            var background = CreateBackground(rect);

            // 6. DialoguePanel 생성
            var dialoguePanel = CreateDialoguePanel(rect);
            var dialogueRoot = CreateDialogueRoot(dialoguePanel.GetComponent<RectTransform>());

            // 7. ChoicesPanel 생성
            var choicesPanel = CreateChoicesPanel(rect);
            var choicesRoot = CreateChoicesRoot(choicesPanel.GetComponent<RectTransform>());

            // 8. NextButton 생성
            var nextButton = CreateNextButton(rect);

            // 9. ChapterTitle 생성 (선택적)
            var chapterTitle = CreateChapterTitle(rect);

            // 10. StoryUI 컴포넌트에 참조 설정
            var so = new SerializedObject(storyUI);
            so.FindProperty("background").objectReferenceValue = background.GetComponent<Image>();
            so.FindProperty("dialogueRoot").objectReferenceValue = dialogueRoot.transform;
            so.FindProperty("choicesRoot").objectReferenceValue = choicesRoot.transform;
            so.FindProperty("nextButton").objectReferenceValue = nextButton.GetComponent<Button>();
            so.FindProperty("chapterTitle").objectReferenceValue = chapterTitle.GetComponent<TextMeshProUGUI>();

            // DialogueLineWidget 프리팹 참조는 수동으로 설정 필요
            so.FindProperty("linePrefab").objectReferenceValue = null;
            so.FindProperty("choiceButtonPrefab").objectReferenceValue = null;

            so.ApplyModifiedProperties();

            // 11. 씬 저장
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("StoryUI structure built successfully! " +
                      "Please assign linePrefab and choiceButtonPrefab manually in the Inspector.");
        }

        private static GameObject CreateBackground(RectTransform parent)
        {
            var bg = new GameObject("Background", typeof(RectTransform));
            bg.transform.SetParent(parent, false);
            bg.transform.SetAsFirstSibling(); // 맨 뒤에 배치

            var rect = bg.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = bg.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.1f, 1f); // 어두운 회색 배경

            return bg;
        }

        private static GameObject CreateDialoguePanel(RectTransform parent)
        {
            var panel = new GameObject("DialoguePanel", typeof(RectTransform));
            panel.transform.SetParent(parent, false);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.1f, 0.3f);
            rect.anchorMax = new Vector2(0.9f, 0.7f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // 반투명 검은 배경
            var image = panel.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.7f);

            return panel;
        }

        private static GameObject CreateDialogueRoot(RectTransform parent)
        {
            var root = new GameObject("DialogueRoot", typeof(RectTransform));
            root.transform.SetParent(parent, false);

            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(20, 20);
            rect.offsetMax = new Vector2(-20, -20);

            // VerticalLayoutGroup 추가 (대화 라인들을 위아래로 배치)
            var layout = root.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var contentSizeFitter = root.AddComponent<ContentSizeFitter>();
            contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return root;
        }

        private static GameObject CreateChoicesPanel(RectTransform parent)
        {
            var panel = new GameObject("ChoicesPanel", typeof(RectTransform));
            panel.transform.SetParent(parent, false);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.2f, 0.1f);
            rect.anchorMax = new Vector2(0.8f, 0.25f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            return panel;
        }

        private static GameObject CreateChoicesRoot(RectTransform parent)
        {
            var root = new GameObject("ChoicesRoot", typeof(RectTransform));
            root.transform.SetParent(parent, false);

            var rect = root.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // VerticalLayoutGroup 추가 (선택지 버튼들을 위아래로 배치)
            var layout = root.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            return root;
        }

        private static GameObject CreateNextButton(RectTransform parent)
        {
            var btnObj = new GameObject("NextButton", typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);

            var rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.8f, 0.05f);
            rect.anchorMax = new Vector2(0.95f, 0.12f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var button = btnObj.AddComponent<Button>();
            var image = btnObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.6f, 1f, 1f);

            // 버튼 텍스트
            var textObj = new GameObject("Text", typeof(RectTransform));
            textObj.transform.SetParent(btnObj.transform, false);

            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = "다음";
            text.fontSize = 24;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;

            return btnObj;
        }

        private static GameObject CreateChapterTitle(RectTransform parent)
        {
            var titleObj = new GameObject("ChapterTitle", typeof(RectTransform));
            titleObj.transform.SetParent(parent, false);

            var rect = titleObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.9f);
            rect.anchorMax = new Vector2(0.95f, 0.98f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var text = titleObj.AddComponent<TextMeshProUGUI>();
            text.text = "Chapter Title";
            text.fontSize = 36;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            text.fontStyle = FontStyles.Bold;

            return titleObj;
        }

        [MenuItem("Tools/Story/Create DialogueLineWidget Prefab")]
        public static void CreateDialogueLineWidgetPrefab()
        {
            // DialogueLineWidget 프리팹 생성
            var widget = new GameObject("DialogueLineWidget");
            var rect = widget.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(800, 100);

            // HorizontalLayoutGroup 추가
            var layout = widget.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 15;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
            layout.padding = new RectOffset(10, 10, 10, 10);

            // Background
            var bg = widget.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // Portrait Image
            var portraitObj = new GameObject("Portrait");
            var portraitRect = portraitObj.AddComponent<RectTransform>();
            portraitObj.transform.SetParent(widget.transform, false);
            portraitRect.sizeDelta = new Vector2(80, 80);

            var portraitImage = portraitObj.AddComponent<Image>();
            portraitImage.preserveAspect = true;

            // Text
            var textObj = new GameObject("Text");
            var textRect = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(widget.transform, false);
            textRect.sizeDelta = new Vector2(680, 80);

            var text = textObj.AddComponent<TextMeshProUGUI>();
            text.fontSize = 24;
            text.alignment = TextAlignmentOptions.Left;
            text.color = Color.white;
            text.text = "Dialogue text goes here...";

            // DialogueLineWidget 컴포넌트 추가
            var widgetComponent = widget.AddComponent<DialogueLineWidget>();

            // Reflection을 통해 private 필드 설정
            var widgetType = typeof(DialogueLineWidget);
            var portraitField = widgetType.GetField("portraitImage", BindingFlags.NonPublic | BindingFlags.Instance);
            var textField = widgetType.GetField("textLabel", BindingFlags.NonPublic | BindingFlags.Instance);

            if (portraitField != null) portraitField.SetValue(widgetComponent, portraitImage);
            if (textField != null) textField.SetValue(widgetComponent, text);

            // SerializedObject를 통해 변경사항 저장
            EditorUtility.SetDirty(widget);

            // ContentSizeFitter 추가
            var fitter = widget.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Prefab 저장
            string path = "Assets/Prefabs/DialogueLineWidget.prefab";
            System.IO.Directory.CreateDirectory("Assets/Prefabs");

            PrefabUtility.SaveAsPrefabAsset(widget, path);
            Object.DestroyImmediate(widget);

            AssetDatabase.Refresh();
            Debug.Log($"DialogueLineWidget prefab created at {path}");
        }

        [MenuItem("Tools/Story/Create ChoiceButton Prefab")]
        public static void CreateChoiceButtonPrefab()
        {
            // ChoiceButton 프리팹 생성
            var button = new GameObject("ChoiceButton");
            var rect = button.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(600, 50);

            var btnComponent = button.AddComponent<Button>();
            var image = button.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.8f, 1f);

            // ColorBlock 설정
            var colors = btnComponent.colors;
            colors.normalColor = new Color(0.3f, 0.3f, 0.8f, 1f);
            colors.highlightedColor = new Color(0.4f, 0.4f, 0.9f, 1f);
            colors.pressedColor = new Color(0.2f, 0.2f, 0.6f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            btnComponent.colors = colors;

            // 버튼 텍스트
            var textObj = new GameObject("Text");
            var textRect = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(button.transform, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(20, 0);
            textRect.offsetMax = new Vector2(-20, 0);

            var text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = "Choice Text";
            text.fontSize = 20;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;

            // Prefab 저장
            string path = "Assets/Prefabs/ChoiceButton.prefab";
            System.IO.Directory.CreateDirectory("Assets/Prefabs");

            PrefabUtility.SaveAsPrefabAsset(button, path);
            Object.DestroyImmediate(button);

            AssetDatabase.Refresh();
            Debug.Log($"ChoiceButton prefab created at {path}");
        }

        [MenuItem("Tools/Story/Create Placeholder Resources")]
        public static void CreatePlaceholderResources()
        {
            // Resources 폴더 구조 생성
            System.IO.Directory.CreateDirectory("Assets/Resources/Portraits");
            System.IO.Directory.CreateDirectory("Assets/Resources/Backgrounds");

            // 플레이스홀더 텍스처 생성 (Narrator)
            CreatePlaceholderSprite("Assets/Resources/Portraits/narrator.png", Color.gray);
            CreatePlaceholderSprite("Assets/Resources/Backgrounds/default.png", new Color(0.2f, 0.3f, 0.5f));

            AssetDatabase.Refresh();
            Debug.Log("Placeholder resources created in Assets/Resources/");
        }

        private static void CreatePlaceholderSprite(string path, Color color)
        {
            int size = path.Contains("Portrait") ? 256 : 1920;
            int height = path.Contains("Portrait") ? 256 : 1080;

            Texture2D tex = new Texture2D(size, height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    tex.SetPixel(x, y, color);
                }
            }
            tex.Apply();

            byte[] bytes = tex.EncodeToPNG();
            System.IO.File.WriteAllBytes(path, bytes);
            Object.DestroyImmediate(tex);
        }
    }
}
