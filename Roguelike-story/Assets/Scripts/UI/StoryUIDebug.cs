using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class StoryUIDebug : StoryUI
{
    [Header("Debug UI Refs")]
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private TMP_Text sessionVarsText;
    [SerializeField] private TMP_Text persistentVarsText;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private TMP_Dropdown slotDropdown;
    [SerializeField] private TMP_Text slotInfoText;

    protected int _currentSaveSlot = 0; // 현재 선택된 세이브 슬롯
    
    private void Update()
    {
        // 디버그 패널이 활성화되어 있으면 변수 표시 갱신
        if (debugPanel && debugPanel.activeSelf)
        {
            UpdateVariablesDisplay();
        }
    }

    private void Initialize()
    {
        if (_runner != null) return; // 이미 초기화됨

        _state = new GameState();
        var repo = new JsonStoryRepository();
        _evaluator = new SimpleExpressionEvaluator();

        _runner = new StoryRunner(_state, repo, _evaluator);
        _runner.OnNodeEnter += HandleNode;
        _runner.OnEnd += HandleEnd;
        InitializeDebugUI();
    }

    /// <summary>
    /// 디버그 UI를 초기화합니다.
    /// </summary>
    private void InitializeDebugUI()
    {
        if (saveButton) saveButton.onClick.AddListener(OnSaveClicked);
        if (loadButton) loadButton.onClick.AddListener(OnLoadClicked);
        if (slotDropdown)
        {
            slotDropdown.onValueChanged.AddListener(OnSlotChanged);
            // 드롭다운 옵션 초기화 (Slot 0 ~ 9)
            slotDropdown.ClearOptions();
            var options = new List<string>();
            for (int i = 0; i < 10; i++)
            {
                options.Add($"Slot {i}");
            }
            slotDropdown.AddOptions(options);
        }

        UpdateSlotInfo();
        UpdateVariablesDisplay();
    }

    /// <summary>
    /// 지정된 챕터를 시작합니다 (테스트용 public 메서드).
    /// </summary>
    /// <param name="chapterId">시작할 챕터 ID</param>
    public void StartChapter(string chapterId)
    {
        Initialize();
        _runner.StartChapter(chapterId);
    }

    /// <summary>
    /// 저장된 데이터로부터 스토리를 복원합니다 (테스트용 public 메서드).
    /// </summary>
    /// <param name="saveData">복원할 저장 데이터</param>
    public void LoadFromSaveData(SaveData saveData)
    {
        Initialize();
        _runner.LoadFromSaveData(saveData);
    }

    /// <summary>
    /// 컴포넌트 파괴 시 이벤트 구독 해제 (메모리 누수 방지)
    /// </summary>
    private void OnDestroy()
    {
        if (saveButton) saveButton.onClick.RemoveListener(OnSaveClicked);
        if (loadButton) loadButton.onClick.RemoveListener(OnLoadClicked);
        if (slotDropdown) slotDropdown.onValueChanged.RemoveListener(OnSlotChanged);
    }

    #region Debug UI Methods

    /// <summary>
    /// 변수 표시를 갱신합니다.
    /// </summary>
    private void UpdateVariablesDisplay()
    {
        if (_runner == null || _state == null) return;

        // 세션 변수 표시
        if (sessionVarsText)
        {
            var sessionVars = _state.SessionVars.Snapshot();
            var sessionText = "=== Session Variables ===\n";
            if (sessionVars.Count == 0)
            {
                sessionText += "(Empty)\n";
            }
            else
            {
                foreach (var kvp in sessionVars)
                {
                    sessionText += $"{kvp.Key}: {FormatVarValue(kvp.Value)}\n";
                }
            }
            sessionVarsText.text = sessionText;
        }

        // 영구 변수 표시
        if (persistentVarsText)
        {
            var persistentVars = _state.PersistentVars.Snapshot();
            var persistentText = "=== Persistent Variables ===\n";
            if (persistentVars.Count == 0)
            {
                persistentText += "(Empty)\n";
            }
            else
            {
                foreach (var kvp in persistentVars)
                {
                    persistentText += $"{kvp.Key}: {FormatVarValue(kvp.Value)}\n";
                }
            }
            persistentVarsText.text = persistentText;
        }
    }

    /// <summary>
    /// VarValue를 읽기 쉬운 문자열로 포맷합니다.
    /// </summary>
    private string FormatVarValue(VarValue value)
    {
        return value.Type switch
        {
            VarType.Int => value.IntValue.ToString(),
            VarType.Float => value.FloatValue.ToString("F2"),
            VarType.Bool => value.BoolValue.ToString(),
            VarType.String => $"\"{value.StringValue}\"",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// 슬롯 정보를 갱신합니다.
    /// </summary>
    private void UpdateSlotInfo()
    {
        if (!slotInfoText) return;

        try
        {
            var slotInfo = SaveManager.GetAllSaveSlots()[_currentSaveSlot];

            if (slotInfo.isEmpty)
            {
                slotInfoText.text = $"Slot {_currentSaveSlot}: Empty";
            }
            else
            {
                slotInfoText.text = $"Slot {_currentSaveSlot}:\n{slotInfo.chapterId}\n{slotInfo.timestamp}";
            }
        }
        catch (System.Exception ex)
        {
            slotInfoText.text = $"Error: {ex.Message}";
        }
    }

    /// <summary>
    /// Save 버튼 클릭 핸들러
    /// </summary>
    private void OnSaveClicked()
    {
        if (_runner == null) return;

        try
        {
            var saveData = _runner.CreateSaveData();
            SaveManager.SaveToSlot(_currentSaveSlot, saveData);
            UpdateSlotInfo();
            Debug.Log($"Game saved to slot {_currentSaveSlot}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to save: {ex.Message}");
        }
    }

    /// <summary>
    /// Load 버튼 클릭 핸들러
    /// </summary>
    private void OnLoadClicked()
    {
        if (_runner == null) return;

        try
        {
            var saveData = SaveManager.LoadFromSlot(_currentSaveSlot);
            LoadFromSaveData(saveData);
            Debug.Log($"Game loaded from slot {_currentSaveSlot}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to load: {ex.Message}");
        }
    }

    /// <summary>
    /// 슬롯 드롭다운 변경 핸들러
    /// </summary>
    private void OnSlotChanged(int slotIndex)
    {
        _currentSaveSlot = slotIndex;
        UpdateSlotInfo();
    }

    #endregion
}
