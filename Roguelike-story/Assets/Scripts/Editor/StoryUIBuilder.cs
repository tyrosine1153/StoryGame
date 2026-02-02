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
        [MenuItem("Tools/Story/Setup Complete UI")]
        public static void CompleteStoryUISetup()
        {
            Debug.Log("=== Starting Complete StoryUI Setup ===");

            // 1. StoryUI GameObject 찾기
            var storyUIObj = GameObject.Find("StoryUI");
            if (storyUIObj == null)
            {
                Debug.LogError("StoryUI GameObject not found in scene!");
                return;
            }

            // 2. 기존 하위 오브젝트 모두 정리
            Debug.Log("Step 1/5: Cleaning up existing children...");
            while (storyUIObj.transform.childCount > 0)
            {
                Object.DestroyImmediate(storyUIObj.transform.GetChild(0).gameObject);
            }

            // 3. UI 구조 생성
            Debug.Log("Step 2/5: Building UI structure...");
            BuildCompleteStoryUI();

            // 4. 프리팹 생성 및 저장
            Debug.Log("Step 3/5: Creating prefabs...");
            CreateAndSavePrefabs(storyUIObj);

            // 5. StoryUI 참조 설정
            Debug.Log("Step 4/5: Assigning references...");
            AssignStoryUIReferences(storyUIObj);

            // 6. 씬 저장
            Debug.Log("Step 5/5: Saving scene...");
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

            Debug.Log("=== StoryUI Setup Complete! Ready to play! ===");
        }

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
            var storyUI = storyUIObj.GetComponent<StoryUIDebug>();
            if (storyUI == null)
            {
                storyUI = storyUIObj.AddComponent<StoryUIDebug>();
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

            // 10. DebugPanel 생성
            var debugPanel = CreateDebugPanel(rect);

            // 11. 프리팹 생성 및 저장
            Debug.Log("Creating and saving prefabs...");
            CreateAndSavePrefabs(storyUIObj);

            // 12. StoryUI 컴포넌트에 참조 설정
            Debug.Log("Assigning references to StoryUI...");
            AssignStoryUIReferences(storyUIObj);

            // 13. 씬 저장
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();

            Debug.Log("=== StoryUI Setup Complete! All references assigned. Ready to play! ===");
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
            var widgetComponent = widget.AddComponent<DialogueLineWidget_Demo>();

            // Reflection을 통해 private 필드 설정
            var widgetType = typeof(DialogueLineWidget_Demo);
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

        /// <summary>
        /// 씬의 DialogueLineWidget와 ChoiceButton을 찾아서 프리팹으로 저장
        /// </summary>
        private static void CreateAndSavePrefabs(GameObject storyUIObj)
        {
            // Prefabs 폴더 생성
            string prefabsFolder = "Assets/Prefabs";
            if (!AssetDatabase.IsValidFolder(prefabsFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }

            // 1. DialogueLineWidget 프리팹 생성
            var dialogueWidget = CreateDialogueWidgetInScene();
            if (dialogueWidget != null)
            {
                string dialoguePath = $"{prefabsFolder}/DialogueLineWidget.prefab";

                // 기존 프리팹이 있으면 삭제
                if (AssetDatabase.LoadAssetAtPath<GameObject>(dialoguePath) != null)
                {
                    AssetDatabase.DeleteAsset(dialoguePath);
                }

                PrefabUtility.SaveAsPrefabAsset(dialogueWidget, dialoguePath);
                Object.DestroyImmediate(dialogueWidget);
                Debug.Log($"DialogueLineWidget prefab created: {dialoguePath}");
            }

            // 2. ChoiceButton 프리팹 생성
            var choiceButton = CreateChoiceButtonInScene();
            if (choiceButton != null)
            {
                string choicePath = $"{prefabsFolder}/ChoiceButton.prefab";

                // 기존 프리팹이 있으면 삭제
                if (AssetDatabase.LoadAssetAtPath<GameObject>(choicePath) != null)
                {
                    AssetDatabase.DeleteAsset(choicePath);
                }

                PrefabUtility.SaveAsPrefabAsset(choiceButton, choicePath);
                Object.DestroyImmediate(choiceButton);
                Debug.Log($"ChoiceButton prefab created: {choicePath}");
            }

            AssetDatabase.Refresh();
        }

        /// <summary>
        /// DialogueLineWidget GameObject를 씬에 생성
        /// </summary>
        private static GameObject CreateDialogueWidgetInScene()
        {
            var widget = new GameObject("DialogueLineWidget");
            var rect = widget.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(800, 100);

            // HorizontalLayoutGroup
            var layout = widget.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 15;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.padding = new RectOffset(10, 10, 10, 10);

            // Background
            var bg = widget.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // Portrait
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

            // DialogueLineWidget 컴포넌트
            var widgetComponent = widget.AddComponent<DialogueLineWidget_Demo>();

            // Reflection으로 private 필드 설정
            var widgetType = typeof(DialogueLineWidget_Demo);
            var portraitField = widgetType.GetField("portraitImage", BindingFlags.NonPublic | BindingFlags.Instance);
            var textField = widgetType.GetField("textLabel", BindingFlags.NonPublic | BindingFlags.Instance);

            if (portraitField != null) portraitField.SetValue(widgetComponent, portraitImage);
            if (textField != null) textField.SetValue(widgetComponent, text);

            // ContentSizeFitter
            var fitter = widget.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return widget;
        }

        /// <summary>
        /// ChoiceButton GameObject를 씬에 생성
        /// </summary>
        private static GameObject CreateChoiceButtonInScene()
        {
            var button = new GameObject("ChoiceButton");
            var rect = button.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(600, 50);

            var btnComponent = button.AddComponent<Button>();
            var image = button.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.8f, 1f);

            // ColorBlock
            var colors = btnComponent.colors;
            colors.normalColor = new Color(0.3f, 0.3f, 0.8f, 1f);
            colors.highlightedColor = new Color(0.4f, 0.4f, 0.9f, 1f);
            colors.pressedColor = new Color(0.2f, 0.2f, 0.6f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            btnComponent.colors = colors;

            // Text
            var textObj = new GameObject("Text");
            var textRect = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(button.transform, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(20, 0);
            textRect.offsetMax = new Vector2(-20, 0);

            var text = textObj.AddComponent<TextMeshProUGUI>();
            text.fontSize = 20;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;

            return button;
        }

        /// <summary>
        /// StoryUI 컴포넌트에 모든 참조를 자동으로 할당
        /// </summary>
        private static void AssignStoryUIReferences(GameObject storyUIObj)
        {
            var storyUI = storyUIObj.GetComponent<StoryUIDebug>();
            if (storyUI == null)
            {
                Debug.LogError("StoryUI component not found!");
                return;
            }

            var so = new SerializedObject(storyUI);

            // Background 찾기
            var background = storyUIObj.transform.Find("Background");
            if (background != null)
            {
                so.FindProperty("background").objectReferenceValue = background.GetComponent<Image>();
                Debug.Log("✓ Background assigned");
            }

            // DialogueRoot 찾기
            var dialoguePanel = storyUIObj.transform.Find("DialoguePanel");
            if (dialoguePanel != null)
            {
                var dialogueRoot = dialoguePanel.Find("DialogueRoot");
                if (dialogueRoot != null)
                {
                    so.FindProperty("dialogueRoot").objectReferenceValue = dialogueRoot;
                    Debug.Log("✓ DialogueRoot assigned");
                }
            }

            // ChoicesRoot 찾기
            var choicesPanel = storyUIObj.transform.Find("ChoicesPanel");
            if (choicesPanel != null)
            {
                var choicesRoot = choicesPanel.Find("ChoicesRoot");
                if (choicesRoot != null)
                {
                    so.FindProperty("choicesRoot").objectReferenceValue = choicesRoot;
                    Debug.Log("✓ ChoicesRoot assigned");
                }
            }

            // NextButton 찾기
            var nextButton = storyUIObj.transform.Find("NextButton");
            if (nextButton != null)
            {
                so.FindProperty("nextButton").objectReferenceValue = nextButton.GetComponent<Button>();
                Debug.Log("✓ NextButton assigned");
            }

            // ChapterTitle 찾기
            var chapterTitle = storyUIObj.transform.Find("ChapterTitle");
            if (chapterTitle != null)
            {
                so.FindProperty("chapterTitle").objectReferenceValue = chapterTitle.GetComponent<TextMeshProUGUI>();
                Debug.Log("✓ ChapterTitle assigned");
            }

            // 프리팹 참조 할당
            string prefabsFolder = "Assets/Prefabs";

            var dialoguePrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{prefabsFolder}/DialogueLineWidget.prefab");
            if (dialoguePrefab != null)
            {
                var widgetComponent = dialoguePrefab.GetComponent<DialogueLineWidget_Demo>();
                so.FindProperty("linePrefab").objectReferenceValue = widgetComponent;
                Debug.Log("✓ DialogueLineWidget prefab assigned");
            }

            var choicePrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{prefabsFolder}/ChoiceButton.prefab");
            if (choicePrefab != null)
            {
                var buttonComponent = choicePrefab.GetComponent<Button>();
                so.FindProperty("choiceButtonPrefab").objectReferenceValue = buttonComponent;
                Debug.Log("✓ ChoiceButton prefab assigned");
            }

            // Debug UI 참조 할당
            var debugPanel = storyUIObj.transform.Find("DebugPanel");
            if (debugPanel != null)
            {
                so.FindProperty("debugPanel").objectReferenceValue = debugPanel.gameObject;
                Debug.Log("✓ DebugPanel assigned");

                // Variables Text
                var variablesScrollView = debugPanel.Find("VariablesScrollView");
                if (variablesScrollView != null)
                {
                    var variablesContent = variablesScrollView.Find("Viewport/VariablesContent");
                    if (variablesContent != null)
                    {
                        var sessionVarsText = variablesContent.Find("SessionVarsText");
                        if (sessionVarsText != null)
                        {
                            so.FindProperty("sessionVarsText").objectReferenceValue = sessionVarsText.GetComponent<TextMeshProUGUI>();
                            Debug.Log("✓ SessionVarsText assigned");
                        }

                        var persistentVarsText = variablesContent.Find("PersistentVarsText");
                        if (persistentVarsText != null)
                        {
                            so.FindProperty("persistentVarsText").objectReferenceValue = persistentVarsText.GetComponent<TextMeshProUGUI>();
                            Debug.Log("✓ PersistentVarsText assigned");
                        }
                    }
                }

                // Save/Load Controls
                var saveLoadPanel = debugPanel.Find("SaveLoadPanel");
                if (saveLoadPanel != null)
                {
                    var saveButton = saveLoadPanel.Find("SaveButton");
                    if (saveButton != null)
                    {
                        so.FindProperty("saveButton").objectReferenceValue = saveButton.GetComponent<Button>();
                        Debug.Log("✓ SaveButton assigned");
                    }

                    var loadButton = saveLoadPanel.Find("LoadButton");
                    if (loadButton != null)
                    {
                        so.FindProperty("loadButton").objectReferenceValue = loadButton.GetComponent<Button>();
                        Debug.Log("✓ LoadButton assigned");
                    }

                    var slotDropdown = saveLoadPanel.Find("SlotDropdown");
                    if (slotDropdown != null)
                    {
                        so.FindProperty("slotDropdown").objectReferenceValue = slotDropdown.GetComponent<TMP_Dropdown>();
                        Debug.Log("✓ SlotDropdown assigned");
                    }

                    var slotInfoText = saveLoadPanel.Find("SlotInfoText");
                    if (slotInfoText != null)
                    {
                        so.FindProperty("slotInfoText").objectReferenceValue = slotInfoText.GetComponent<TextMeshProUGUI>();
                        Debug.Log("✓ SlotInfoText assigned");
                    }
                }
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(storyUI);
        }

        #region Debug Panel Creation

        private static GameObject CreateDebugPanel(RectTransform parent)
        {
            var debugPanel = new GameObject("DebugPanel");
            var rect = debugPanel.AddComponent<RectTransform>();
            debugPanel.transform.SetParent(parent, false);

            // 우측 상단에 배치
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-10, -10);
            rect.sizeDelta = new Vector2(400, 600);

            // 반투명 배경
            var bg = debugPanel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.8f);

            // VerticalLayoutGroup 추가
            var layout = debugPanel.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            // Variables ScrollView 생성
            CreateVariablesScrollView(rect);

            // Save/Load Panel 생성
            CreateSaveLoadPanel(rect);

            return debugPanel;
        }

        private static GameObject CreateVariablesScrollView(RectTransform parent)
        {
            // ScrollView 생성
            var scrollView = new GameObject("VariablesScrollView");
            var scrollRect = scrollView.AddComponent<RectTransform>();
            scrollView.transform.SetParent(parent, false);

            scrollRect.sizeDelta = new Vector2(0, 350);

            // ScrollRect 컴포넌트
            var scroll = scrollView.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.scrollSensitivity = 30;

            // Viewport 생성
            var viewport = new GameObject("Viewport");
            var viewportRect = viewport.AddComponent<RectTransform>();
            viewport.transform.SetParent(scrollView.transform, false);
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;

            var viewportMask = viewport.AddComponent<Mask>();
            viewportMask.showMaskGraphic = false;
            var viewportImage = viewport.AddComponent<Image>();
            viewportImage.color = new Color(0.1f, 0.1f, 0.1f, 0.5f);

            scroll.viewport = viewportRect;

            // Content 생성
            var content = new GameObject("VariablesContent");
            var contentRect = content.AddComponent<RectTransform>();
            content.transform.SetParent(viewport.transform, false);
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0, 400);

            scroll.content = contentRect;

            // ContentSizeFitter
            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // VerticalLayoutGroup
            var contentLayout = content.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 5;
            contentLayout.padding = new RectOffset(5, 5, 5, 5);
            contentLayout.childAlignment = TextAnchor.UpperLeft;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;

            // SessionVarsText 생성
            CreateVariableText(contentRect, "SessionVarsText", "=== Session Variables ===\n(Empty)");

            // PersistentVarsText 생성
            CreateVariableText(contentRect, "PersistentVarsText", "=== Persistent Variables ===\n(Empty)");

            return scrollView;
        }

        private static GameObject CreateVariableText(RectTransform parent, string name, string initialText)
        {
            var textObj = new GameObject(name);
            var textRect = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(parent, false);

            textRect.sizeDelta = new Vector2(0, 150);

            var text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = initialText;
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.textWrappingMode = TextWrappingModes.Normal;

            // LayoutElement for proper sizing
            var layoutElement = textObj.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 150;
            layoutElement.flexibleHeight = 1;

            return textObj;
        }

        private static GameObject CreateSaveLoadPanel(RectTransform parent)
        {
            var panel = new GameObject("SaveLoadPanel");
            var panelRect = panel.AddComponent<RectTransform>();
            panel.transform.SetParent(parent, false);

            panelRect.sizeDelta = new Vector2(0, 200);

            // VerticalLayoutGroup
            var layout = panel.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5;
            layout.padding = new RectOffset(5, 5, 5, 5);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            // SlotDropdown 생성
            CreateSlotDropdown(panelRect);

            // SlotInfoText 생성
            CreateSlotInfoText(panelRect);

            // Buttons Panel (Save & Load)
            var buttonsPanel = new GameObject("ButtonsPanel");
            var buttonsPanelRect = buttonsPanel.AddComponent<RectTransform>();
            buttonsPanel.transform.SetParent(panel.transform, false);
            buttonsPanelRect.sizeDelta = new Vector2(0, 40);

            var buttonsLayout = buttonsPanel.AddComponent<HorizontalLayoutGroup>();
            buttonsLayout.spacing = 10;
            buttonsLayout.childAlignment = TextAnchor.MiddleCenter;
            buttonsLayout.childControlWidth = true;
            buttonsLayout.childControlHeight = true;
            buttonsLayout.childForceExpandWidth = true;
            buttonsLayout.childForceExpandHeight = true;

            // SaveButton
            CreateSaveLoadButton(buttonsPanelRect, "SaveButton", "Save");

            // LoadButton
            CreateSaveLoadButton(buttonsPanelRect, "LoadButton", "Load");

            return panel;
        }

        private static GameObject CreateSlotDropdown(RectTransform parent)
        {
            var dropdown = new GameObject("SlotDropdown");
            var dropdownRect = dropdown.AddComponent<RectTransform>();
            dropdown.transform.SetParent(parent, false);

            dropdownRect.sizeDelta = new Vector2(0, 30);

            // Image (background)
            var image = dropdown.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            // TMP_Dropdown
            var tmpDropdown = dropdown.AddComponent<TMP_Dropdown>();

            // Label
            var label = new GameObject("Label");
            var labelRect = label.AddComponent<RectTransform>();
            label.transform.SetParent(dropdown.transform, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(10, 0);
            labelRect.offsetMax = new Vector2(-30, 0);

            var labelText = label.AddComponent<TextMeshProUGUI>();
            labelText.text = "Slot 0";
            labelText.fontSize = 16;
            labelText.color = Color.white;
            labelText.alignment = TextAlignmentOptions.Left;

            tmpDropdown.captionText = labelText;

            // Arrow
            var arrow = new GameObject("Arrow");
            var arrowRect = arrow.AddComponent<RectTransform>();
            arrow.transform.SetParent(dropdown.transform, false);
            arrowRect.anchorMin = new Vector2(1, 0);
            arrowRect.anchorMax = new Vector2(1, 1);
            arrowRect.pivot = new Vector2(1, 0.5f);
            arrowRect.sizeDelta = new Vector2(20, 0);
            arrowRect.anchoredPosition = new Vector2(-5, 0);

            var arrowImage = arrow.AddComponent<Image>();
            arrowImage.color = Color.white;

            // Template (간단하게 설정)
            var template = new GameObject("Template");
            var templateRect = template.AddComponent<RectTransform>();
            template.transform.SetParent(dropdown.transform, false);
            templateRect.anchorMin = new Vector2(0, 0);
            templateRect.anchorMax = new Vector2(1, 0);
            templateRect.pivot = new Vector2(0.5f, 1);
            templateRect.anchoredPosition = new Vector2(0, 0);
            templateRect.sizeDelta = new Vector2(0, 150);

            template.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 1f);
            var templateScroll = template.AddComponent<ScrollRect>();

            // Template Viewport
            var templateViewport = new GameObject("Viewport");
            var templateViewportRect = templateViewport.AddComponent<RectTransform>();
            templateViewport.transform.SetParent(template.transform, false);
            templateViewportRect.anchorMin = Vector2.zero;
            templateViewportRect.anchorMax = Vector2.one;
            templateViewportRect.offsetMin = Vector2.zero;
            templateViewportRect.offsetMax = Vector2.zero;

            templateViewport.AddComponent<Image>();
            templateViewport.AddComponent<Mask>();

            // Template Content
            var templateContent = new GameObject("Content");
            var templateContentRect = templateContent.AddComponent<RectTransform>();
            templateContent.transform.SetParent(templateViewport.transform, false);
            templateContentRect.anchorMin = new Vector2(0, 1);
            templateContentRect.anchorMax = new Vector2(1, 1);
            templateContentRect.pivot = new Vector2(0.5f, 1);
            templateContentRect.anchoredPosition = Vector2.zero;
            templateContentRect.sizeDelta = new Vector2(0, 28);

            templateScroll.content = templateContentRect;
            templateScroll.viewport = templateViewportRect;

            // Template Item
            var item = new GameObject("Item");
            var itemRect = item.AddComponent<RectTransform>();
            item.transform.SetParent(templateContent.transform, false);
            itemRect.sizeDelta = new Vector2(0, 20);

            var itemToggle = item.AddComponent<Toggle>();
            item.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 1f);

            // Item Label
            var itemLabel = new GameObject("Item Label");
            var itemLabelRect = itemLabel.AddComponent<RectTransform>();
            itemLabel.transform.SetParent(item.transform, false);
            itemLabelRect.anchorMin = Vector2.zero;
            itemLabelRect.anchorMax = Vector2.one;
            itemLabelRect.offsetMin = new Vector2(10, 0);
            itemLabelRect.offsetMax = new Vector2(-10, 0);

            var itemLabelText = itemLabel.AddComponent<TextMeshProUGUI>();
            itemLabelText.text = "Option A";
            itemLabelText.fontSize = 14;
            itemLabelText.color = Color.white;

            itemToggle.targetGraphic = item.GetComponent<Image>();
            tmpDropdown.itemText = itemLabelText;

            tmpDropdown.template = templateRect;
            template.SetActive(false);

            return dropdown;
        }

        private static GameObject CreateSlotInfoText(RectTransform parent)
        {
            var textObj = new GameObject("SlotInfoText");
            var textRect = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(parent, false);

            textRect.sizeDelta = new Vector2(0, 60);

            var text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = "Slot 0: Empty";
            text.fontSize = 14;
            text.color = Color.yellow;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.textWrappingMode = TextWrappingModes.Normal;

            var layoutElement = textObj.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 60;

            return textObj;
        }

        private static GameObject CreateSaveLoadButton(RectTransform parent, string name, string text)
        {
            var button = new GameObject(name);
            var buttonRect = button.AddComponent<RectTransform>();
            button.transform.SetParent(parent, false);

            buttonRect.sizeDelta = new Vector2(160, 40);

            var buttonImage = button.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.6f, 1f, 1f);

            var btn = button.AddComponent<Button>();
            btn.targetGraphic = buttonImage;

            // Button colors
            var colors = btn.colors;
            colors.normalColor = new Color(0.2f, 0.6f, 1f, 1f);
            colors.highlightedColor = new Color(0.3f, 0.7f, 1f, 1f);
            colors.pressedColor = new Color(0.1f, 0.5f, 0.9f, 1f);
            btn.colors = colors;

            // Button Text
            var textObj = new GameObject("Text");
            var textRect = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(button.transform, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var buttonText = textObj.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 18;
            buttonText.color = Color.white;
            buttonText.alignment = TextAlignmentOptions.Center;

            return button;
        }

        #endregion
    }
}
