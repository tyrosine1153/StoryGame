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

    private void ApplySetVariable(SetVariableNode node)
    {
        // target 스코프 파싱, Value 해석, 타입 변환, 연산(op) 적용
        // 안전성 위해 int/float/bool/string 별도 처리
    }
    
    // Todo : Save/Load Current State
    
}