using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class StoryUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Refs")]
    [SerializeField] private TMP_Text chapterTitle;  // 원하면 repo에서 Title 꺼내 뿌려도 됨
    [SerializeField] private Image background;
    [SerializeField] private Transform dialogueRoot;
    [SerializeField] private DialogueLineWidget linePrefab;
    [SerializeField] private Transform choicesRoot;
    [SerializeField] private Button choiceButtonPrefab;
    [SerializeField] private Button nextButton; // "다음" 버튼(전체 화면 터치와 동일 동작)

    [Header("Debug UI Refs")]
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private TMP_Text sessionVarsText;
    [SerializeField] private TMP_Text persistentVarsText;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private TMP_Dropdown slotDropdown;
    [SerializeField] private TMP_Text slotInfoText;

    private StoryRunner _runner;
    private GameState _state;
    private IExpressionEvaluator _evaluator;
    private DialogueNode _currentDialogue;
    private int _lineIndex = -1; // 현재 DialogueNode 내 출력한 마지막 인덱스
    private int _currentSaveSlot = 0; // 현재 선택된 세이브 슬롯

    // 리소스 캐싱 (반복 로드 방지)
    private readonly Dictionary<string, Sprite> _backgroundCache = new();

    void Start()
    {
        Initialize();
        InitializeDebugUI();
        _runner.StartChapter("CH1");
    }

    void Update()
    {
        // 디버그 패널이 활성화되어 있으면 변수 표시 갱신
        if (debugPanel != null && debugPanel.activeSelf)
        {
            UpdateVariablesDisplay();
        }
    }

    /// <summary>
    /// StoryUI를 초기화합니다 (외부에서 호출 가능).
    /// </summary>
    private void Initialize()
    {
        if (_runner != null) return; // 이미 초기화됨

        _state = new GameState();
        var repo = new JsonStoryRepository();
        _evaluator = new SimpleExpressionEvaluator();

        _runner = new StoryRunner(_state, repo, _evaluator);
        _runner.OnNodeEnter += HandleNode;
        _runner.OnEnd += HandleEnd;

        if (nextButton) nextButton.onClick.AddListener(OnNextRequested);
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

    public void OnPointerClick(PointerEventData eventData)
    {
        // 전체 화면 탭 → 다음
        OnNextRequested();
    }

    private void OnNextRequested()
    {
        if (_currentDialogue != null)
        {
            // 대사 한 줄씩 진행
            if (TryAdvanceLine(_currentDialogue)) return;

            // 대사 끝 → 다음 노드
            _currentDialogue = null;
            _runner.Next();
            return;
        }

        // 대사 중이 아니면(선택지/세트/분기 등) Runner에게 Next 위임
        _runner.Next();
    }

    private void HandleNode(StoryNode node)
    {
        // 리셋
        foreach (Transform c in dialogueRoot) Destroy(c.gameObject);
        foreach (Transform c in choicesRoot) Destroy(c.gameObject);
        _currentDialogue = null;
        _lineIndex = -1;

        switch (node)
        {
            case DialogueNode d:
                ApplyBackground(d.backgroundImage);
                _currentDialogue = d;
                TryAdvanceLine(d); // 첫 줄 즉시 출력
                break;

            case MultipleChoiceNode m:
                // 질문문도 하나의 말풍선처럼 (변수 치환 적용)
                if (!string.IsNullOrEmpty(m.questionText))
                {
                    var interpolatedQuestion = _evaluator.Interpolate(m.questionText, _state);
                    var q = Instantiate(linePrefab, dialogueRoot);
                    q.Set(null, interpolatedQuestion);
                }

                // 선택지 생성 (조건부 활성화 포함, 변수 치환 적용)
                for (int i = 0; i < m.choices.Count; i++)
                {
                    var choice = m.choices[i];
                    var btn = Instantiate(choiceButtonPrefab, choicesRoot);
                    var btnText = btn.GetComponentInChildren<TMP_Text>();

                    if (btnText != null)
                    {
                        // 선택지 텍스트에도 변수 치환 적용
                        var interpolatedChoiceText = _evaluator.Interpolate(choice.text, _state);
                        btnText.text = interpolatedChoiceText;
                    }

                    // 조건 체크하여 버튼 활성화/비활성화
                    bool isEnabled = IsChoiceEnabled(choice);
                    btn.interactable = isEnabled;

                    // 비활성화된 선택지는 시각적으로 회색 처리
                    if (!isEnabled)
                    {
                        var colors = btn.colors;
                        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                        btn.colors = colors;
                    }

                    int index = i;
                    btn.onClick.AddListener(() => _runner.Choose(index));
                }
                break;

            case SetVariableNode:
            case IfNode:
                // 이 노드들은 UI 표시할 게 없으므로, OnNextRequested에서 runner.Next()가 처리
                // 혹은 여기서 바로 _runner.Next() 호출해도 됨(자동 진행).
                break;

            case EndNode:
                HandleEnd();
                break;
        }
    }

    private bool TryAdvanceLine(DialogueNode d)
    {
        if (d.texts == null || d.texts.Count == 0) return false;
        if (_lineIndex + 1 >= d.texts.Count) return false;

        _lineIndex++;
        var t = d.texts[_lineIndex];

        // 변수 치환 적용
        var interpolatedText = _evaluator.Interpolate(t.text, _state);

        var w = Instantiate(linePrefab, dialogueRoot);
        w.Set(t.portrait, interpolatedText);
        return true;
    }

    /// <summary>
    /// 선택지가 조건을 만족하는지 확인합니다.
    /// </summary>
    /// <param name="choice">확인할 선택지</param>
    /// <returns>조건을 만족하면 true, 아니면 false</returns>
    private bool IsChoiceEnabled(MultipleChoiceNode.Choice choice)
    {
        if (choice.conditions == null || choice.conditions.Count == 0)
        {
            return true; // 조건이 없으면 항상 활성화
        }

        // 모든 조건이 참이어야 함 (AND 연산)
        foreach (var condition in choice.conditions)
        {
            if (!_evaluator.Evaluate(condition, _runner.State))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 배경 이미지를 적용합니다 (캐싱 포함).
    /// </summary>
    /// <param name="key">배경 이미지 키</param>
    private void ApplyBackground(string key)
    {
        if (string.IsNullOrEmpty(key)) return;

        // 캐시 확인
        if (!_backgroundCache.TryGetValue(key, out var sprite))
        {
            // 캐시 미스 - 리소스 로드
            sprite = Resources.Load<Sprite>($"Backgrounds/{key}");

            if (sprite != null)
            {
                _backgroundCache[key] = sprite;
            }
            else
            {
                Debug.LogWarning($"Background sprite not found: Backgrounds/{key}");
                return;
            }
        }

        background.sprite = sprite;
    }

    private void HandleEnd()
    {
        Debug.Log("스토리 종료");
        // 엔딩 화면, 메인으로 등
    }

    /// <summary>
    /// 컴포넌트 파괴 시 이벤트 구독 해제 (메모리 누수 방지)
    /// </summary>
    private void OnDestroy()
    {
        if (_runner != null)
        {
            _runner.OnNodeEnter -= HandleNode;
            _runner.OnEnd -= HandleEnd;
        }

        if (nextButton) nextButton.onClick.RemoveListener(OnNextRequested);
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
        if (sessionVarsText != null)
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
        if (persistentVarsText != null)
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
        if (slotInfoText == null) return;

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
