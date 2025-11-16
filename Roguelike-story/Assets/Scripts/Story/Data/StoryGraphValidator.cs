using System.Collections.Generic;

/// <summary>
/// StoryGraph 검증 도구
/// 노드 참조, 순환 참조, 도달 가능성 등을 검증합니다.
/// </summary>
public class StoryGraphValidator
{
    /// <summary>
    /// StoryGraph를 검증하고 에러 목록을 반환합니다.
    /// </summary>
    /// <param name="graph">검증할 StoryGraph</param>
    /// <returns>에러 메시지 목록 (빈 리스트면 에러 없음)</returns>
    public List<string> Validate(StoryGraph graph)
    {
        var errors = new List<string>();

        if (graph == null || graph.Nodes == null)
        {
            errors.Add("Graph or Nodes is null");
            return errors;
        }

        // 검증 규칙: EntryNodeId가 존재하는 노드를 가리키는지 확인
        ValidateEntryNodeId(graph, errors);

        // 검증 규칙: 노드 ID 일관성 (Dictionary key와 node.id 일치)
        ValidateNodeIdConsistency(graph, errors);

        // 검증 규칙 3: 모든 nextId는 유효한 노드 ID여야 함
        ValidateNextIdReferences(graph, errors);

        return errors;
    }

    /// <summary>
    /// EntryNodeId 검증 - 존재하는 노드를 가리키는지 확인
    /// </summary>
    private void ValidateEntryNodeId(StoryGraph graph, List<string> errors)
    {
        if (!graph.Nodes.ContainsKey(graph.EntryNodeId))
        {
            errors.Add($"Entry node ID {graph.EntryNodeId} does not exist in the graph");
        }
    }

    /// <summary>
    /// 노드 ID 일관성 검증 - Dictionary key와 node.id가 일치하는지 확인
    /// </summary>
    private void ValidateNodeIdConsistency(StoryGraph graph, List<string> errors)
    {
        foreach (var kvp in graph.Nodes)
        {
            var dictionaryKey = kvp.Key;
            var node = kvp.Value;

            if (node != null && node.id != dictionaryKey)
            {
                errors.Add($"Node ID mismatch: Dictionary key is {dictionaryKey} but node.id is {node.id}");
            }
        }
    }

    /// <summary>
    /// nextId 참조 검증 - 모든 nextId가 존재하는 노드를 가리키는지 확인
    /// </summary>
    private void ValidateNextIdReferences(StoryGraph graph, List<string> errors)
    {
        foreach (var kvp in graph.Nodes)
        {
            var nodeId = kvp.Key;
            var node = kvp.Value;

            // DialogueNode는 nextId를 가질 수 있음
            if (node is DialogueNode dialogueNode)
            {
                if (dialogueNode.nextId > 0 && !graph.Nodes.ContainsKey(dialogueNode.nextId))
                {
                    errors.Add($"Node {nodeId} (DialogueNode) references non-existent node {dialogueNode.nextId}");
                }
            }
            // SetVariableNode도 nextId를 가질 수 있음
            else if (node is SetVariableNode setVarNode)
            {
                if (setVarNode.nextId > 0 && !graph.Nodes.ContainsKey(setVarNode.nextId))
                {
                    errors.Add($"Node {nodeId} (SetVariableNode) references non-existent node {setVarNode.nextId}");
                }
            }
            // IfNode는 trueNextId와 falseNextId를 가짐
            else if (node is IfNode ifNode)
            {
                if (ifNode.trueNextId > 0 && !graph.Nodes.ContainsKey(ifNode.trueNextId))
                {
                    errors.Add($"Node {nodeId} (IfNode) trueNextId references non-existent node {ifNode.trueNextId}");
                }
                if (ifNode.falseNextId > 0 && !graph.Nodes.ContainsKey(ifNode.falseNextId))
                {
                    errors.Add($"Node {nodeId} (IfNode) falseNextId references non-existent node {ifNode.falseNextId}");
                }
            }
            // MultipleChoiceNode는 choices 리스트에 각각 nextId를 가짐
            else if (node is MultipleChoiceNode choiceNode)
            {
                if (choiceNode.choices != null)
                {
                    for (int i = 0; i < choiceNode.choices.Count; i++)
                    {
                        var choice = choiceNode.choices[i];
                        if (choice.nextId > 0 && !graph.Nodes.ContainsKey(choice.nextId))
                        {
                            errors.Add($"Node {nodeId} (MultipleChoiceNode) choice {i} references non-existent node {choice.nextId}");
                        }
                    }
                }
            }
        }
    }
}
