using System;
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
        _current = _graph.Nodes[_graph.EntryNodeId];
        StepIntoSkippable(); // ShowIf 조건 충족 안 되면 스킵
    }

    public void NextAuto()
    {
        if (_current.Type == NodeType.Choice) return; // 선택 대기
        ApplyEffects(_current.Effects);
        MoveTo(_current.Next);
    }

    public void Choose(int index)
    {
        var choice = _current.Choices[index];
        if (!IsEnabled(choice)) return;
        ApplyEffects(choice.OnChoose);
        MoveTo(choice.Next);
    }

    private void MoveTo(string nextId)
    {
        if (string.IsNullOrEmpty(nextId) || !_graph.Nodes.TryGetValue(nextId, out _current))
        {
            OnEnd?.Invoke();
            return;
        }

        StepIntoSkippable();
    }

    private void StepIntoSkippable()
    {
        // 노드 ShowIf 조건을 만족할 때까지 진행 (Jump/Command에도 사용 가능)
        while (_current.ShowIf != null && _current.ShowIf.Length > 0 && !AllTrue(_current.ShowIf))
        {
            ApplyEffects(_current.Effects); // 스킵에도 부작용 허용 여부는 정책으로
            if (string.IsNullOrEmpty(_current.Next))
            {
                OnEnd?.Invoke();
                return;
            }

            if (!_graph.Nodes.TryGetValue(_current.Next, out _current))
            {
                OnEnd?.Invoke();
                return;
            }
        }

        // 문자열 치환/이미지 표현식 해석
        _current.Text = _eval.Interpolate(_current.Text, _state);
        _current.Image = _eval.Interpolate(_current.Image, _state);
        _current.Speaker = _eval.Interpolate(_current.Speaker, _state);
        OnNodeEnter?.Invoke(_current);
        if (_current.Type != NodeType.Choice && string.IsNullOrEmpty(_current.Next))
            OnEnd?.Invoke();
    }

    private bool AllTrue(Condition[] conds) => conds.All(c => _eval.Evaluate(c, _state));

    private bool IsEnabled(ChoiceItem c) =>
        c.EnableIf == null || c.EnableIf.Length == 0 || AllTrue(c.EnableIf);

    private void ApplyEffects(Effect[] effects)
    {
        if (effects == null) return;
        foreach (var e in effects) Apply(e);
    }

    private void Apply(Effect e)
    {
        // target 스코프 파싱, Value 해석, 타입 변환, 연산(op) 적용
        // 안전성 위해 int/float/bool/string 별도 처리
    }
}