using System;
using System.Collections.Generic;

public enum NodeType
{
    Dialogue,
    MultipleChoice,
    SetVariable,
    If,
    Jump,
    End
}

[Serializable]
public class StoryNode
{
    public int id;
    public virtual int NextId { get; }
}

[Serializable]
public class DialogueNode : StoryNode
{
    [Serializable]
    public class TextWithPortrait
    {
        public string portrait;
        public string text;
    }

    public int nextId;
    public List<TextWithPortrait> texts;
    public string backgroundImage;

    public override int NextId => nextId;
}

[Serializable]
public class MultipleChoiceNode : StoryNode
{
    [Serializable]
    public class Choice
    {
        public string text;
        public List<Condition> conditions;
        public int nextId;
    }

    public string questionText;
    public List<Choice> choices;
}

[Serializable]
public class SetVariableNode : StoryNode
{
    public int nextId;
    public string varName;
    public string op;  // op: "set","add","toggle"
    public string value;

    public override int NextId => nextId;
}

[Serializable]
public class IfNode : StoryNode
{
    public List<Condition> conditions;
    public int trueNextId = -1;
    public int falseNextId = -1;
}

[Serializable]
public class EndNode : StoryNode
{
    public int nextId = -1;
    public override int NextId => nextId;
}