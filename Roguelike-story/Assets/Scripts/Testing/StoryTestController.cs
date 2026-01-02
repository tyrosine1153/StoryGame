using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

/// <summary>
/// InGameTest 씬을 위한 테스트 컨트롤러
/// 스토리 시스템의 모든 기능을 테스트할 수 있는 UI 제공
/// </summary>
public class StoryTestController : MonoBehaviour
{
    [Header("Story System")]
    [SerializeField] private StoryUIDebug storyUI;
    
    [Header("Test Controls")]
    [SerializeField] private TMP_InputField chapterIdInput;
    [SerializeField] private Button startChapterButton;
    [SerializeField] private Button resetButton;
    
    [Header("Save/Load Controls")]
    [SerializeField] private TMP_InputField saveSlotInput;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private TMP_Text saveStatusText;
    
    [Header("Variable Inspector")]
    [SerializeField] private TMP_Text sessionVarsText;
    [SerializeField] private TMP_Text persistentVarsText;
    [SerializeField] private Button refreshVarsButton;
    
    [Header("Debug Info")]
    [SerializeField] private TMP_Text debugInfoText;
    [SerializeField] private Toggle autoRefreshToggle;
    
    private StoryRunner _runner;
    private GameState _state;
    
    private void Start()
    {
        SetupButtons();
        UpdateDebugInfo("Test Controller Initialized. Enter chapter ID and click 'Start Chapter'.");
        
        // 기본값 설정
        if (chapterIdInput != null)
            chapterIdInput.text = "CH1";
        if (saveSlotInput != null)
            saveSlotInput.text = "0";
    }
    
    private void Update()
    {
        // 자동 새로고침이 활성화되어 있으면 매 프레임 변수 업데이트
        if (autoRefreshToggle != null && autoRefreshToggle.isOn)
        {
            RefreshVariableDisplay();
        }
    }
    
    private void SetupButtons()
    {
        if (startChapterButton != null)
            startChapterButton.onClick.AddListener(OnStartChapter);
        
        if (resetButton != null)
            resetButton.onClick.AddListener(OnReset);
        
        if (saveButton != null)
            saveButton.onClick.AddListener(OnSave);
        
        if (loadButton != null)
            loadButton.onClick.AddListener(OnLoad);
        
        if (deleteButton != null)
            deleteButton.onClick.AddListener(OnDeleteSave);
        
        if (refreshVarsButton != null)
            refreshVarsButton.onClick.AddListener(RefreshVariableDisplay);
    }
    
    private void OnStartChapter()
    {
        if (storyUI == null)
        {
            UpdateDebugInfo("ERROR: StoryUI not assigned!");
            return;
        }
        
        string chapterId = chapterIdInput != null ? chapterIdInput.text : "CH1";
        
        if (string.IsNullOrWhiteSpace(chapterId))
        {
            UpdateDebugInfo("ERROR: Chapter ID is empty!");
            return;
        }
        
        try
        {
            // StoryUI를 통해 스토리 시작
            storyUI.StartChapter(chapterId);
            
            // StoryUI의 runner와 state 참조 가져오기 (리플렉션 사용)
            var runnerField = typeof(StoryUIDebug).GetField("_runner", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var stateField = typeof(StoryUIDebug).GetField("_state", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (runnerField != null)
                _runner = runnerField.GetValue(storyUI) as StoryRunner;
            if (stateField != null)
                _state = stateField.GetValue(storyUI) as GameState;
            
            UpdateDebugInfo($"Started Chapter: {chapterId}");
            RefreshVariableDisplay();
        }
        catch (System.Exception ex)
        {
            UpdateDebugInfo($"ERROR: Failed to start chapter '{chapterId}'\n{ex.Message}");
            Debug.LogError($"Failed to start chapter: {ex}");
        }
    }
    
    private void OnReset()
    {
        if (_state != null)
        {
            _state.SessionVars.Clear();
            _state.PersistentVars.Clear();
            UpdateDebugInfo("Game state reset. All variables cleared.");
            RefreshVariableDisplay();
        }
        else
        {
            UpdateDebugInfo("No active game state to reset.");
        }
    }
    
    private void OnSave()
    {
        if (_runner == null || _state == null)
        {
            UpdateSaveStatus("ERROR: No active story to save!");
            return;
        }
        
        if (!int.TryParse(saveSlotInput.text, out int slotIndex) || slotIndex < 0 || slotIndex > 9)
        {
            UpdateSaveStatus("ERROR: Invalid slot number (0-9)");
            return;
        }
        
        try
        {
            var saveData = _runner.CreateSaveData();
            SaveManager.SaveToSlot(slotIndex, saveData);
            UpdateSaveStatus($"✓ Saved to slot {slotIndex}\n{saveData}");
            UpdateDebugInfo($"Game saved to slot {slotIndex}");
        }
        catch (System.Exception ex)
        {
            UpdateSaveStatus($"ERROR: {ex.Message}");
            Debug.LogError($"Save failed: {ex}");
        }
    }
    
    private void OnLoad()
    {
        if (!int.TryParse(saveSlotInput.text, out int slotIndex) || slotIndex < 0 || slotIndex > 9)
        {
            UpdateSaveStatus("ERROR: Invalid slot number (0-9)");
            return;
        }
        
        try
        {
            var saveData = SaveManager.LoadFromSlot(slotIndex);
            
            if (storyUI == null)
            {
                UpdateSaveStatus("ERROR: StoryUI not assigned!");
                return;
            }
            
            // StoryUI를 통해 저장된 데이터 로드
            storyUI.LoadFromSaveData(saveData);
            
            // runner와 state 참조 업데이트
            var runnerField = typeof(StoryUIDebug).GetField("_runner", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var stateField = typeof(StoryUIDebug).GetField("_state", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (runnerField != null)
                _runner = runnerField.GetValue(storyUI) as StoryRunner;
            if (stateField != null)
                _state = stateField.GetValue(storyUI) as GameState;
            
            UpdateSaveStatus($"✓ Loaded from slot {slotIndex}\n{saveData}");
            UpdateDebugInfo($"Game loaded from slot {slotIndex}");
            RefreshVariableDisplay();
        }
        catch (System.Exception ex)
        {
            UpdateSaveStatus($"ERROR: {ex.Message}");
            Debug.LogError($"Load failed: {ex}");
        }
    }
    
    private void OnDeleteSave()
    {
        if (!int.TryParse(saveSlotInput.text, out int slotIndex) || slotIndex < 0 || slotIndex > 9)
        {
            UpdateSaveStatus("ERROR: Invalid slot number (0-9)");
            return;
        }
        
        try
        {
            SaveManager.DeleteSlot(slotIndex);
            UpdateSaveStatus($"✓ Deleted slot {slotIndex}");
            UpdateDebugInfo($"Save slot {slotIndex} deleted");
        }
        catch (System.Exception ex)
        {
            UpdateSaveStatus($"ERROR: {ex.Message}");
            Debug.LogError($"Delete failed: {ex}");
        }
    }
    
    private void RefreshVariableDisplay()
    {
        if (_state == null)
        {
            if (sessionVarsText != null)
                sessionVarsText.text = "No active game state";
            if (persistentVarsText != null)
                persistentVarsText.text = "No active game state";
            return;
        }
        
        // 세션 변수 표시
        if (sessionVarsText != null)
        {
            var sessionSnapshot = _state.SessionVars.Snapshot();
            if (sessionSnapshot.Count == 0)
            {
                sessionVarsText.text = "(Empty)";
            }
            else
            {
                sessionVarsText.text = string.Join("\n", 
                    sessionSnapshot.Select(kv => $"• {kv.Key} = {FormatVarValue(kv.Value)}"));
            }
        }
        
        // 영구 변수 표시
        if (persistentVarsText != null)
        {
            var persistentSnapshot = _state.PersistentVars.Snapshot();
            if (persistentSnapshot.Count == 0)
            {
                persistentVarsText.text = "(Empty)";
            }
            else
            {
                persistentVarsText.text = string.Join("\n", 
                    persistentSnapshot.Select(kv => $"• {kv.Key} = {FormatVarValue(kv.Value)}"));
            }
        }
        
        // 디버그 정보 업데이트
        if (_runner != null)
        {
            UpdateDebugInfo($"Chapter: {_runner.CurrentChapterId ?? "None"} | Node: {_runner.CurrentNodeId}");
        }
    }
    
    private string FormatVarValue(VarValue v)
    {
        return v.Type switch
        {
            VarType.Int => $"{v.IntValue} (int)",
            VarType.Float => $"{v.FloatValue:F2} (float)",
            VarType.Bool => $"{v.BoolValue} (bool)",
            VarType.String => $"\"{v.StringValue}\" (string)",
            _ => "Unknown"
        };
    }
    
    private void UpdateDebugInfo(string message)
    {
        if (debugInfoText != null)
        {
            debugInfoText.text = $"[{System.DateTime.Now:HH:mm:ss}] {message}";
        }
        Debug.Log($"[StoryTestController] {message}");
    }
    
    private void UpdateSaveStatus(string message)
    {
        if (saveStatusText != null)
        {
            saveStatusText.text = message;
        }
        Debug.Log($"[Save/Load] {message}");
    }
    
    private void OnDestroy()
    {
        // 버튼 리스너 정리
        if (startChapterButton != null)
            startChapterButton.onClick.RemoveAllListeners();
        if (resetButton != null)
            resetButton.onClick.RemoveAllListeners();
        if (saveButton != null)
            saveButton.onClick.RemoveAllListeners();
        if (loadButton != null)
            loadButton.onClick.RemoveAllListeners();
        if (deleteButton != null)
            deleteButton.onClick.RemoveAllListeners();
        if (refreshVarsButton != null)
            refreshVarsButton.onClick.RemoveAllListeners();
    }
}
