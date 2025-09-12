using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "StoryChapter", menuName = "Story/Chapter")]
public class StoryChapterSO : ScriptableObject
{
    public string chapterId = "CH1";
    public string defaultTitle = "Title";
    public int entryNodeId = 1;

    [SerializeReference] public List<StoryNodeSOBase> Nodes = new();

    public StoryGraph ToGraph()
    {
        var g = new StoryGraph
        {
            ChapterId = chapterId,
            DefaultTitle = defaultTitle,
            EntryNodeId = entryNodeId,
            Nodes = new Dictionary<int, StoryNode>()
        };

        foreach (var so in Nodes)
        {
            var node = so.ToRuntime();
            g.Nodes[node.id] = node;
        }
        return g;
    }

    public void FromGraph(StoryGraph g)
    {
        chapterId = g.ChapterId;
        defaultTitle = g.DefaultTitle;
        entryNodeId = g.EntryNodeId;

        Nodes.Clear();
        foreach (var kv in g.Nodes)
        {
            Nodes.Add(StoryNodeSOBase.FromRuntime(kv.Value));
        }
    }

    // JSON 변환 (Newtonsoft 사용)
    public string ToJson()
    {
        var g = ToGraph();
        return Newtonsoft.Json.JsonConvert.SerializeObject(g, Newtonsoft.Json.Formatting.Indented,
            new Newtonsoft.Json.JsonSerializerSettings
            {
                TypeNameHandling = Newtonsoft.Json.TypeNameHandling.Auto // $type 포함(다형성)
            });
    }

    public void FromJson(string json)
    {
        var g = Newtonsoft.Json.JsonConvert.DeserializeObject<StoryGraph>(json,
            new Newtonsoft.Json.JsonSerializerSettings
            {
                TypeNameHandling = Newtonsoft.Json.TypeNameHandling.Auto
            });
        FromGraph(g);
    }
}

[Serializable]
public abstract class StoryNodeSOBase
{
    public int id;
    public abstract StoryNode ToRuntime();

    public static StoryNodeSOBase FromRuntime(StoryNode n)
    {
        switch (n)
        {
            case DialogueNode d:
                return new DialogueNodeSO
                {
                    id = d.id,
                    nextId = d.NextId,
                    backgroundImage = d.backgroundImage,
                    texts = d.texts == null ? new List<DialogueNode.TextWithPortrait>() : new List<DialogueNode.TextWithPortrait>(d.texts)
                };
            case MultipleChoiceNode m:
                return new MultipleChoiceNodeSO
                {
                    id = m.id,
                    questionText = m.questionText,
                    choices = m.choices == null ? new List<MultipleChoiceNode.Choice>() : new List<MultipleChoiceNode.Choice>(m.choices)
                };
            case SetVariableNode s:
                return new SetVariableNodeSO
                {
                    id = s.id,
                    nextId = s.nextId,
                    varName = s.varName,
                    op = s.op,
                    value = s.value
                };
            case IfNode f:
                return new IfNodeSO
                {
                    id = f.id,
                    conditions = f.conditions == null ? new List<Condition>() : new List<Condition>(f.conditions),
                    trueNextId = f.trueNextId,
                    falseNextId = f.falseNextId
                };
            case EndNode e:
                return new EndNodeSO
                {
                    id = e.id,
                    nextId = e.nextId
                };
            default:
                throw new Exception("Unknown node type");
        }
    }
}

[Serializable]
public class DialogueNodeSO : StoryNodeSOBase
{
    public int nextId;
    public List<DialogueNode.TextWithPortrait> texts = new();
    public string backgroundImage;

    public override StoryNode ToRuntime() => new DialogueNode
    {
        id = id,
        nextId = nextId,
        texts = texts,
        backgroundImage = backgroundImage
    };
}

[Serializable]
public class MultipleChoiceNodeSO : StoryNodeSOBase
{
    public string questionText;
    public List<MultipleChoiceNode.Choice> choices = new();

    public override StoryNode ToRuntime() => new MultipleChoiceNode
    {
        id = id,
        questionText = questionText,
        choices = choices
    };
}

[Serializable]
public class SetVariableNodeSO : StoryNodeSOBase
{
    public int nextId;
    public string varName;
    public string op;
    public string value;

    public override StoryNode ToRuntime() => new SetVariableNode
    {
        id = id,
        nextId = nextId,
        varName = varName,
        op = op,
        value = value
    };
}

[Serializable]
public class IfNodeSO : StoryNodeSOBase
{
    public List<Condition> conditions = new();
    public int trueNextId = -1;
    public int falseNextId = -1;

    public override StoryNode ToRuntime() => new IfNode
    {
        id = id,
        conditions = conditions,
        trueNextId = trueNextId,
        falseNextId = falseNextId
    };
}

[Serializable]
public class EndNodeSO : StoryNodeSOBase
{
    public int nextId = -1;

    public override StoryNode ToRuntime() => new EndNode
    {
        id = id,
        nextId = nextId
    };
}
