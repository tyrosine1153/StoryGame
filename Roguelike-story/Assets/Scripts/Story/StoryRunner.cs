using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StoryRunner
{
    private readonly GameState _state;
    private readonly IStoryRepository _repo;
    private readonly IExpressionEvaluator _eval;

    private StoryGraph _graph;
    private StoryNode _current;
    private string _currentChapterId;

    public event Action<StoryNode> OnNodeEnter; // UI는 이 이벤트만 구독
    public event Action OnEnd;

    /// <summary>현재 챕터 ID</summary>
    public string CurrentChapterId => _currentChapterId;

    /// <summary>현재 노드 ID</summary>
    public int CurrentNodeId => _current?.id ?? -1;

    /// <summary>게임 상태 (읽기 전용 접근)</summary>
    public GameState State => _state;

    public StoryRunner(GameState state, IStoryRepository repo, IExpressionEvaluator eval)
    {
        _state = state;
        _repo = repo;
        _eval = eval;
    }

    /// <summary>
    /// 지정된 챕터를 시작합니다.
    /// </summary>
    /// <param name="chapterId">시작할 챕터 ID</param>
    public void StartChapter(string chapterId)
    {
        _currentChapterId = chapterId;
        _graph = _repo.LoadChapter(chapterId);

        MoveTo(_graph.EntryNodeId);
    }

    /// <summary>
    /// 선택지 노드에서 특정 인덱스의 선택지를 선택합니다.
    /// </summary>
    /// <param name="index">선택할 선택지의 인덱스</param>
    public void Choose(int index)
    {
        if (_current is not MultipleChoiceNode choiceNode)
        {
            Debug.LogError($"Choose() called but current node is not MultipleChoiceNode (current: {_current?.GetType().Name ?? "null"})");
            return;
        }

        if (index < 0 || index >= choiceNode.choices.Count)
        {
            Debug.LogError($"Choice index {index} out of range (0-{choiceNode.choices.Count - 1})");
            return;
        }

        var choice = choiceNode.choices[index];
        if (!IsEnabled(choice))
        {
            Debug.LogWarning($"Choice {index} is disabled by conditions");
            return;
        }

        MoveTo(choice.nextId);
    }

    /// <summary>
    /// 지정된 노드 ID로 이동합니다.
    /// </summary>
    /// <param name="nodeId">이동할 노드의 ID</param>
    private void MoveTo(int nodeId)
    {
        if (!_graph.Nodes.TryGetValue(nodeId, out _current))
        {
            Debug.LogError($"Invalid node ID: {nodeId}. Ending story.");
            OnEnd?.Invoke();
            return;
        }

        // Todo : 노드 별 동작 (애니메이션, 사운드 등)

        OnNodeEnter?.Invoke(_current);
    }

    // 문자열 치환/이미지 표현식 해석 예시
    private string ResolveText(string text) => _eval.Interpolate(text, _state);

    private bool AllTrue(List<Condition> conditions) => conditions.All(c => _eval.Evaluate(c, _state));

    private bool IsEnabled(MultipleChoiceNode.Choice c) => c.conditions == null || c.conditions.Count == 0 || AllTrue(c.conditions);
    
    /// <summary>
    /// 현재 상태를 SaveData로 캡처합니다.
    /// </summary>
    /// <returns>현재 상태의 SaveData</returns>
    /// <exception cref="InvalidOperationException">챕터가 시작되지 않았을 때</exception>
    public SaveData CreateSaveData()
    {
        if (string.IsNullOrEmpty(_currentChapterId))
        {
            throw new InvalidOperationException("Cannot create save data: No chapter is currently loaded");
        }

        if (_current == null)
        {
            throw new InvalidOperationException("Cannot create save data: No current node");
        }

        return new SaveData(_currentChapterId, _current.id, _state);
    }

    /// <summary>
    /// SaveData로부터 게임 상태를 복원하고 해당 위치로 이동합니다.
    /// </summary>
    /// <param name="data">복원할 SaveData</param>
    /// <exception cref="ArgumentNullException">데이터가 null일 때</exception>
    /// <exception cref="InvalidOperationException">데이터가 유효하지 않을 때</exception>
    public void LoadFromSaveData(SaveData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data), "Save data cannot be null");
        }

        if (!data.IsValid())
        {
            throw new InvalidOperationException("Save data is invalid");
        }

        try
        {
            // 챕터 로드
            _currentChapterId = data.chapterId;
            _graph = _repo.LoadChapter(data.chapterId);

            // 변수 복원
            _state.SessionVars.Restore(data.sessionVars);
            _state.PersistentVars.Restore(data.persistentVars);

            // 노드 이동
            MoveTo(data.currentNodeId);

            Debug.Log($"Game loaded successfully: {data}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load save data: {ex.Message}");
            throw new InvalidOperationException("Failed to load save data", ex);
        }
    }

    /// <summary>
    /// 세션 변수를 모두 초기화합니다 (챕터 종료 시 사용).
    /// </summary>
    public void ClearSessionVars()
    {
        _state.SessionVars.Clear();
        Debug.Log("Session variables cleared");
    }

    /// <summary>
    /// 다음 노드로 진행합니다 (선택지 없는 노드용).
    /// </summary>
    public void Next()
    {
        // 대사/세트/분기/엔드 등 "선택지 없이" 진행될 때 사용
        switch (_current)
        {
            case DialogueNode d:
                MoveTo(d.NextId);
                break;
            case SetVariableNode s:
                ApplySetVariable(s);
                MoveTo(s.NextId);
                break;
            case IfNode ifn:
                var goTrue = AllTrue(ifn.conditions);
                var next = goTrue ? ifn.trueNextId : ifn.falseNextId;
                MoveTo(next);
                break;
            case EndNode:
                OnEnd?.Invoke();
                break;
            default:
                // MultipleChoiceNode는 Next가 아닌 Choose로 진행
                break;
        }
    }

    private void ApplySetVariable(SetVariableNode node)
    {
        // op: "set","add","toggle"
        // varName 예: "session.affinity.alice" / "perm.flags.has_key"
        var cur = _state.Get(node.varName);
        // 우선 문자열 value를 타입으로 변환
        var parsed = ParseLike(cur, node.value);

        switch (node.op?.ToLowerInvariant())
        {
            case "set":
                _state.Set(node.varName, parsed);
                break;
            case "add":
                if (cur.HasValue)
                {
                    var c = cur.Value;
                    if (c.Type == VarType.Int)
                        _state.Set(node.varName, VarValue.From(c.IntValue + parsed.IntValue));
                    else if (c.Type == VarType.Float)
                        _state.Set(node.varName, VarValue.From(c.FloatValue + parsed.FloatValue));
                }
                else
                {
                    // 변수 미존재 시 새로 생성
                    _state.Set(node.varName, parsed);
                }

                break;
            case "toggle":
                if (cur.HasValue && cur.Value.Type == VarType.Bool)
                    _state.Set(node.varName, VarValue.From(!cur.Value.BoolValue));
                break;
            default:
                _state.Set(node.varName, parsed);
                break;
        }
    }

    /// <summary>
    /// 문자열을 변수 타입에 맞게 파싱합니다.
    /// </summary>
    /// <param name="cur">현재 변수 값 (타입 추론에 사용)</param>
    /// <param name="raw">파싱할 문자열</param>
    /// <returns>파싱된 VarValue</returns>
    private VarValue ParseLike(VarValue? cur, string raw)
    {
        if (cur.HasValue)
        {
            try
            {
                return cur.Value.Type switch
                {
                    VarType.Int => VarValue.From(int.Parse(raw)),
                    VarType.Float => VarValue.From(float.Parse(raw, System.Globalization.CultureInfo.InvariantCulture)),
                    VarType.Bool => VarValue.From(bool.Parse(raw)),
                    _ => VarValue.From(raw)
                };
            }
            catch (FormatException ex)
            {
                Debug.LogError($"Failed to parse '{raw}' as {cur.Value.Type}: {ex.Message}. Using default value.");
                return cur.Value.Type switch
                {
                    VarType.Int => VarValue.From(0),
                    VarType.Float => VarValue.From(0f),
                    VarType.Bool => VarValue.From(false),
                    _ => VarValue.From(raw)
                };
            }
            catch (OverflowException ex)
            {
                Debug.LogError($"Overflow parsing '{raw}' as {cur.Value.Type}: {ex.Message}. Using default value.");
                return cur.Value.Type switch
                {
                    VarType.Int => VarValue.From(0),
                    VarType.Float => VarValue.From(0f),
                    _ => VarValue.From(raw)
                };
            }
        }

        // 변수 최초 생성도 허용하고 싶다면 숫자/불리언/문자열 추정 파싱
        if (int.TryParse(raw, out var i)) return VarValue.From(i);
        if (float.TryParse(raw, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var f)) return VarValue.From(f);
        if (bool.TryParse(raw, out var b)) return VarValue.From(b);
        return VarValue.From(raw);
    }
}