using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "StoryGraph", menuName = "Story/Chapter")]
public class StoryGraphSO : ScriptableObject
{
    public string chapterId = "CH1";
    public string defaultTitle = "Title";
    public int entryNodeId = 1;

    [SerializeReference] public List<StoryNode> Nodes = new();

    /// <summary>
    /// ScriptableObject를 StoryGraph로 변환합니다.
    /// </summary>
    /// <returns>변환된 StoryGraph</returns>
    public StoryGraph ToGraph()
    {
        var g = new StoryGraph
        {
            ChapterId = chapterId,
            DefaultTitle = defaultTitle,
            EntryNodeId = entryNodeId,
            Nodes = new Dictionary<int, StoryNode>()
        };

        // 중복 ID 검증
        var seenIds = new HashSet<int>();
        foreach (var node in Nodes)
        {
            if (seenIds.Contains(node.id))
            {
                Debug.LogError($"Duplicate node ID {node.id} found in chapter '{chapterId}'. This will cause the previous node to be overwritten!");
            }

            seenIds.Add(node.id);
            g.Nodes[node.id] = node;
        }

        return g;
    }

    /// <summary>
    /// StoryGraph에서 ScriptableObject로 변환합니다.
    /// </summary>
    /// <param name="g">변환할 StoryGraph</param>
    public void FromGraph(StoryGraph g)
    {
        if (g == null)
        {
            Debug.LogError("Cannot convert from null StoryGraph");
            return;
        }

        chapterId = g.ChapterId;
        defaultTitle = g.DefaultTitle;
        entryNodeId = g.EntryNodeId;

        Nodes.Clear();
        foreach (var (_, value) in g.Nodes)
        {
            Nodes.Add(value);
        }
    }

    /// <summary>
    /// StoryGraph를 JSON 문자열로 변환합니다 (StoryJson.Settings 사용).
    /// </summary>
    /// <returns>JSON 문자열</returns>
    public string ToJson()
    {
        var g = ToGraph();
        return StoryGraphJson.ToJson(g); // StoryJson의 통합 설정 사용 (보안 바인더 포함)
    }

    /// <summary>
    /// JSON 문자열에서 StoryGraph를 역직렬화하여 적용합니다 (StoryJson.Settings 사용).
    /// </summary>
    /// <param name="json">JSON 문자열</param>
    public void FromJson(string json)
    {
        try
        {
            var g = StoryGraphJson.FromJson(json); // StoryJson의 통합 설정 사용 (보안 바인더 포함)
            FromGraph(g);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Failed to deserialize JSON to StoryGraph: {ex.Message}");
        }
    }
}