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

#region DialogueLine Classes

/// <summary>
/// 스토리 이벤트의 베이스 클래스 (추상)
/// Newtonsoft.Json의 TypeNameHandling.Auto로 다형성 직렬화
/// </summary>
[Serializable]
public abstract class DialogueLine
{
    // 공통 필드 없음 (각 서브클래스가 필요한 필드만 가짐)
}

/// <summary>
/// 텍스트 대사 라인 (독백/본인/NPC)
/// </summary>
[Serializable]
public class TextLine : DialogueLine
{
    public string portrait;   // narrator/player/npc_name
    public string text;       // 대사 내용 (변수 치환 지원)
}

/// <summary>
/// 챕터 명칭 표시
/// </summary>
[Serializable]
public class ChapterLine : DialogueLine
{
    public string title;      // 예: "06:30 - 기상"
}

/// <summary>
/// 배경/헤더 이미지 설정
/// </summary>
[Serializable]
public class BackgroundLine : DialogueLine
{
    public string imageKey;   // Resources/Backgrounds/{imageKey}
}

/// <summary>
/// 인라인 이미지 삽입
/// </summary>
[Serializable]
public class ImageLine : DialogueLine
{
    public string imageKey;   // Resources/InlineImages/{imageKey}
}

/// <summary>
/// 화면 연출 효과
/// </summary>
[Serializable]
public class EffectLine : DialogueLine
{
    public string effectKey;  // flash/shake/fade/etc
}

/// <summary>
/// 구분선
/// </summary>
[Serializable]
public class DividerLine : DialogueLine
{
    // 필드 없음 (단순 시각적 구분)
}

#endregion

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
    public List<DialogueLine> contents;  // texts → contents로 변경, List<DialogueLine>로 타입 변경
    // backgroundImage 삭제 (BackgroundLine으로 대체)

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