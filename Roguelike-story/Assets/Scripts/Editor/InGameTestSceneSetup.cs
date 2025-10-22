using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.Linq;

/// <summary>
/// InGameTest 씬을 자동으로 설정하는 에디터 스크립트
/// 메뉴: Tools → Story → Setup InGameTest Scene
/// </summary>
public class InGameTestSceneSetup : Editor
{
    [MenuItem("Tools/Story/Setup InGameTest Scene")]
    public static void SetupScene()
    {
        // 1. Canvas 설정
        var canvas = FindOrCreateCanvas();
        ConfigureCanvas(canvas);

        // 2. EventSystem 생성
        FindOrCreateEventSystem();

        // 3. TestControlPanel 생성 (왼쪽)
        var testPanel = CreateTestControlPanel(canvas);

        // 4. StoryDisplayPanel 생성 (오른쪽)
        var storyPanel = CreateStoryDisplayPanel(canvas);

        // 5. TestController GameObject 생성
        var testController = CreateTestController();

        // 6. StoryUI 생성 또는 찾기
        var storyUI = FindOrCreateStoryUI(storyPanel);

        // 7. TestController와 UI 연결
        ConnectTestController(testController, testPanel, storyUI);

        Debug.Log("InGameTest Scene setup complete!");
        EditorUtility.DisplayDialog("Setup Complete", 
            "InGameTest scene has been set up successfully!\n\n" +
            "You can now:\n" +
            "1. Press Play\n" +
            "2. Enter 'CH1' as Chapter ID\n" +
            "3. Click 'Start Chapter'\n" +
            "4. Test the story system!", 
            "OK");
    }

    private static Canvas FindOrCreateCanvas()
    {
        var existing = GameObject.Find("Canvas");
        if (existing != null && existing.GetComponent<Canvas>() != null)
            return existing.GetComponent<Canvas>();

        var go = new GameObject("Canvas");
        var canvas = go.AddComponent<Canvas>();
        go.AddComponent<CanvasScaler>();
        go.AddComponent<GraphicRaycaster>();
        
        return canvas;
    }

    private static void ConfigureCanvas(Canvas canvas)
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
    }

    private static void FindOrCreateEventSystem()
    {
        if (GameObject.Find("EventSystem") != null)
            return;

        var go = new GameObject("EventSystem");
        go.AddComponent<UnityEngine.EventSystems.EventSystem>();
        go.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    private static GameObject CreateTestControlPanel(Canvas canvas)
    {
        var panel = new GameObject("TestControlPanel");
        panel.transform.SetParent(canvas.transform, false);

        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(500, 0);

        var image = panel.AddComponent<Image>();
        image.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        // UI 요소들 생성
        CreateTitle(panel);
        CreateChapterControls(panel);
        CreateSaveLoadControls(panel);
        CreateVariableInspector(panel);
        CreateDebugInfo(panel);

        return panel;
    }

    private static void CreateTitle(GameObject parent)
    {
        var title = new GameObject("TitleText");
        title.transform.SetParent(parent.transform, false);

        var rect = title.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, -10);
        rect.sizeDelta = new Vector2(-20, 50);

        var text = title.AddComponent<TextMeshProUGUI>();
        text.text = "Story System Test";
        text.fontSize = 24;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
    }

    private static void CreateChapterControls(GameObject parent)
    {
        var group = CreateUIGroup(parent, "ChapterGroup", -70, 150);

        CreateLabel(group, "Chapter Controls", -5);
        CreateInputField(group, "ChapterIdInput", "Chapter ID", "CH1", -40);
        CreateButton(group, "StartChapterButton", "Start Chapter", -75);
        CreateButton(group, "ResetButton", "Reset Variables", -110);
    }

    private static void CreateSaveLoadControls(GameObject parent)
    {
        var group = CreateUIGroup(parent, "SaveLoadGroup", -240, 240);

        CreateLabel(group, "Save/Load Controls", -5);
        CreateInputField(group, "SlotInput", "Slot (0-9)", "0", -40);
        CreateButton(group, "SaveButton", "Save", -75);
        CreateButton(group, "LoadButton", "Load", -110);
        CreateButton(group, "DeleteButton", "Delete", -145);
        
        var status = CreateText(group, "SaveStatusText", -180, 80);
        status.text = "Ready";
        status.fontSize = 12;
        status.color = Color.green;
    }

    private static void CreateVariableInspector(GameObject parent)
    {
        var group = CreateUIGroup(parent, "VariableGroup", -500, 350);

        CreateLabel(group, "Variable Inspector", -5);
        
        var sessionLabel = CreateLabel(group, "Session Variables:", -40);
        sessionLabel.fontSize = 14;
        
        var sessionText = CreateText(group, "SessionVarsText", -65, 100);
        sessionText.text = "(Empty)";
        sessionText.fontSize = 11;
        sessionText.enableWordWrapping = true;
        sessionText.alignment = TextAlignmentOptions.TopLeft;
        
        var permLabel = CreateLabel(group, "Persistent Variables:", -175);
        permLabel.fontSize = 14;
        
        var permText = CreateText(group, "PersistentVarsText", -200, 100);
        permText.text = "(Empty)";
        permText.fontSize = 11;
        permText.enableWordWrapping = true;
        permText.alignment = TextAlignmentOptions.TopLeft;

        CreateButton(group, "RefreshVarsButton", "Refresh", -310);
        CreateToggle(group, "AutoRefreshToggle", "Auto Refresh", -340);
    }

    private static void CreateDebugInfo(GameObject parent)
    {
        var text = CreateText(parent, "DebugInfoText", -870, 60);
        text.text = "[Debug] Ready";
        text.fontSize = 10;
        text.color = Color.yellow;
        text.alignment = TextAlignmentOptions.BottomLeft;
    }

    private static GameObject CreateStoryDisplayPanel(Canvas canvas)
    {
        var panel = new GameObject("StoryDisplayPanel");
        panel.transform.SetParent(canvas.transform, false);

        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.26f, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return panel;
    }

    private static GameObject CreateTestController()
    {
        var existing = GameObject.Find("TestController");
        if (existing != null)
            DestroyImmediate(existing);

        var go = new GameObject("TestController");
        go.AddComponent<StoryTestController>();

        return go;
    }

    private static StoryUI FindOrCreateStoryUI(GameObject parent)
    {
        // 먼저 씬에서 찾기
        var existing = GameObject.FindObjectOfType<StoryUI>();
        if (existing != null)
        {
            existing.transform.SetParent(parent.transform, false);
            var rect = existing.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
            return existing;
        }

        // 없으면 새로 생성
        var go = new GameObject("StoryUI");
        go.transform.SetParent(parent.transform, false);
        
        var storyUI = go.AddComponent<StoryUI>();
        
        var rect2 = go.GetComponent<RectTransform>();
        rect2.anchorMin = Vector2.zero;
        rect2.anchorMax = Vector2.one;
        rect2.offsetMin = Vector2.zero;
        rect2.offsetMax = Vector2.zero;

        Debug.LogWarning("StoryUI created but needs manual configuration in Inspector!");
        
        return storyUI;
    }

    private static void ConnectTestController(GameObject controller, GameObject testPanel, StoryUI storyUI)
    {
        var testController = controller.GetComponent<StoryTestController>();
        if (testController == null)
            return;

        // StoryUI 연결
        var storyUIField = typeof(StoryTestController).GetField("storyUI", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (storyUIField != null)
            storyUIField.SetValue(testController, storyUI);

        // 필드 연결을 위한 리플렉션 (SerializedObject 사용)
        var serialized = new SerializedObject(testController);

        SetField(serialized, "chapterIdInput", FindInChildren<TMP_InputField>(testPanel, "ChapterIdInput"));
        SetField(serialized, "startChapterButton", FindInChildren<Button>(testPanel, "StartChapterButton"));
        SetField(serialized, "resetButton", FindInChildren<Button>(testPanel, "ResetButton"));
        
        SetField(serialized, "saveSlotInput", FindInChildren<TMP_InputField>(testPanel, "SlotInput"));
        SetField(serialized, "saveButton", FindInChildren<Button>(testPanel, "SaveButton"));
        SetField(serialized, "loadButton", FindInChildren<Button>(testPanel, "LoadButton"));
        SetField(serialized, "deleteButton", FindInChildren<Button>(testPanel, "DeleteButton"));
        SetField(serialized, "saveStatusText", FindInChildren<TextMeshProUGUI>(testPanel, "SaveStatusText"));
        
        SetField(serialized, "sessionVarsText", FindInChildren<TextMeshProUGUI>(testPanel, "SessionVarsText"));
        SetField(serialized, "persistentVarsText", FindInChildren<TextMeshProUGUI>(testPanel, "PersistentVarsText"));
        SetField(serialized, "refreshVarsButton", FindInChildren<Button>(testPanel, "RefreshVarsButton"));
        
        SetField(serialized, "debugInfoText", FindInChildren<TextMeshProUGUI>(testPanel, "DebugInfoText"));
        SetField(serialized, "autoRefreshToggle", FindInChildren<Toggle>(testPanel, "AutoRefreshToggle"));

        serialized.ApplyModifiedProperties();
    }

    // Helper Methods

    private static GameObject CreateUIGroup(GameObject parent, string name, float y, float height)
    {
        var group = new GameObject(name);
        group.transform.SetParent(parent.transform, false);

        var rect = group.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(-20, height);

        return group;
    }

    private static TextMeshProUGUI CreateLabel(GameObject parent, string text, float y = 0)
    {
        var go = new GameObject(text.Replace(" ", "").Replace(":", "Label"));
        go.transform.SetParent(parent.transform, false);

        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(10, y);
        rect.sizeDelta = new Vector2(-20, 25);

        var label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = 16;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;

        return label;
    }

    private static TextMeshProUGUI CreateText(GameObject parent, string name, float y, float height)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(10, y);
        rect.sizeDelta = new Vector2(-20, height);

        var text = go.AddComponent<TextMeshProUGUI>();
        text.fontSize = 12;
        text.color = Color.white;

        return text;
    }

    private static void CreateInputField(GameObject parent, string name, string placeholder, string defaultValue, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(-20, 30);

        var image = go.AddComponent<Image>();
        image.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);

        var inputField = go.AddComponent<TMP_InputField>();
        inputField.text = defaultValue;

        // Text area
        var textArea = new GameObject("TextArea");
        textArea.transform.SetParent(go.transform, false);
        var taRect = textArea.AddComponent<RectTransform>();
        taRect.anchorMin = Vector2.zero;
        taRect.anchorMax = Vector2.one;
        taRect.offsetMin = new Vector2(10, 5);
        taRect.offsetMax = new Vector2(-10, -5);

        // Placeholder
        var ph = new GameObject("Placeholder");
        ph.transform.SetParent(textArea.transform, false);
        var phRect = ph.AddComponent<RectTransform>();
        phRect.anchorMin = Vector2.zero;
        phRect.anchorMax = Vector2.one;
        phRect.offsetMin = Vector2.zero;
        phRect.offsetMax = Vector2.zero;
        var phText = ph.AddComponent<TextMeshProUGUI>();
        phText.text = placeholder;
        phText.fontSize = 14;
        phText.color = new Color(1, 1, 1, 0.5f);

        // Text
        var txt = new GameObject("Text");
        txt.transform.SetParent(textArea.transform, false);
        var txtRect = txt.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;
        var txtText = txt.AddComponent<TextMeshProUGUI>();
        txtText.fontSize = 14;
        txtText.color = Color.white;

        inputField.textViewport = taRect;
        inputField.textComponent = txtText;
        inputField.placeholder = phText;
    }

    private static void CreateButton(GameObject parent, string name, string text, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(-20, 30);

        var image = go.AddComponent<Image>();
        image.color = new Color(0.3f, 0.5f, 0.8f, 1f);

        var button = go.AddComponent<Button>();

        // Button text
        var txtGo = new GameObject("Text");
        txtGo.transform.SetParent(go.transform, false);
        var txtRect = txtGo.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        var txt = txtGo.AddComponent<TextMeshProUGUI>();
        txt.text = text;
        txt.fontSize = 14;
        txt.alignment = TextAlignmentOptions.Center;
        txt.color = Color.white;
    }

    private static void CreateToggle(GameObject parent, string name, string label, float y)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(10, y);
        rect.sizeDelta = new Vector2(-20, 25);

        var toggle = go.AddComponent<Toggle>();

        // Background
        var bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0.5f);
        bgRect.anchorMax = new Vector2(0, 0.5f);
        bgRect.pivot = new Vector2(0, 0.5f);
        bgRect.anchoredPosition = Vector2.zero;
        bgRect.sizeDelta = new Vector2(20, 20);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.1f, 0.1f, 1f);

        // Checkmark
        var check = new GameObject("Checkmark");
        check.transform.SetParent(bg.transform, false);
        var checkRect = check.AddComponent<RectTransform>();
        checkRect.anchorMin = Vector2.zero;
        checkRect.anchorMax = Vector2.one;
        checkRect.offsetMin = new Vector2(2, 2);
        checkRect.offsetMax = new Vector2(-2, -2);
        var checkImg = check.AddComponent<Image>();
        checkImg.color = Color.green;

        toggle.targetGraphic = bgImg;
        toggle.graphic = checkImg;

        // Label
        var lblGo = new GameObject("Label");
        lblGo.transform.SetParent(go.transform, false);
        var lblRect = lblGo.AddComponent<RectTransform>();
        lblRect.anchorMin = new Vector2(0, 0);
        lblRect.anchorMax = new Vector2(1, 1);
        lblRect.offsetMin = new Vector2(30, 0);
        lblRect.offsetMax = Vector2.zero;

        var lbl = lblGo.AddComponent<TextMeshProUGUI>();
        lbl.text = label;
        lbl.fontSize = 12;
        lbl.color = Color.white;
    }

    private static T FindInChildren<T>(GameObject parent, string name) where T : Component
    {
        return parent.GetComponentsInChildren<T>(true)
            .FirstOrDefault(c => c.gameObject.name == name);
    }

    private static void SetField(SerializedObject obj, string fieldName, Object value)
    {
        var prop = obj.FindProperty(fieldName);
        if (prop != null)
        {
            prop.objectReferenceValue = value;
        }
    }
}
