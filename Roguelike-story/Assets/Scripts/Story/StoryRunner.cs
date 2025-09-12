using System;
using System.Collections.Generic;
using System.Linq;

public class StoryRunner
{
    private readonly GameState _state;
    private readonly IStoryRepository _repo;
    private readonly IExpressionEvaluator _eval;

    private StoryGraph _graph;
    private StoryNode _current;

    public event Action<StoryNode> OnNodeEnter; // UI는 이 이벤트만 구독
    public event Action OnEnd;

    public StoryRunner(GameState state, IStoryRepository repo, IExpressionEvaluator eval)
    {
        _state = state;
        _repo = repo;
        _eval = eval;
    }

    public void StartChapter(string chapterId)
    {
        _graph = _repo.LoadChapter(chapterId);

        MoveTo(_graph.EntryNodeId);
    }

    public void Choose(int index)
    {
        if (_current is not MultipleChoiceNode choiceNode)
        {
            // 잘못된 호출. todo : Exception 처리
            return;
        }

        var choice = choiceNode.choices[index];
        if (!IsEnabled(choice)) return;
        MoveTo(choice.nextId);
    }

    private void MoveTo(int nodeId)
    {
        if (!_graph.Nodes.TryGetValue(nodeId, out _current))
        {
            // 잘못된 노드 ID. todo : Exception 처리
            OnEnd?.Invoke();
            return;
        }

        // Todo : 노드 별 동작

        OnNodeEnter?.Invoke(_current);
    }

    // 문자열 치환/이미지 표현식 해석 예시
    private string ResolveText(string text) => _eval.Interpolate(text, _state);

    private bool AllTrue(List<Condition> conditions) => conditions.All(c => _eval.Evaluate(c, _state));

    private bool IsEnabled(MultipleChoiceNode.Choice c) => c.conditions == null || c.conditions.Count == 0 || AllTrue(c.conditions);
    
    // Todo : Save/Load Current State
    // StoryRunner.cs에 보강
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
        // op: "set","add","toggle" 정도로 가정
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

    private VarValue ParseLike(VarValue? cur, string raw)
    {
        if (cur.HasValue)
        {
            return cur.Value.Type switch
            {
                VarType.Int => VarValue.From(int.Parse(raw)),
                VarType.Float => VarValue.From(float.Parse(raw, System.Globalization.CultureInfo.InvariantCulture)),
                VarType.Bool => VarValue.From(bool.Parse(raw)),
                _ => VarValue.From(raw)
            };
        }

        // 변수 최초 생성도 허용하고 싶다면 숫자/불리언/문자열 추정 파싱
        if (int.TryParse(raw, out var i)) return VarValue.From(i);
        if (float.TryParse(raw, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var f)) return VarValue.From(f);
        if (bool.TryParse(raw, out var b)) return VarValue.From(b);
        return VarValue.From(raw);
    }
}