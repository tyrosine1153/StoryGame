using System;

public enum NodeType
{
    Narration,
    Dialogue,
    Choice,
    Command,
    Jump,
    End
}

// 실제 제작은 ScriptableObject/JSON 중 선택. 초기엔 JSON으로 빠르게 반복, 안정화되면 에디터 툴로 SO 생성하는 이중화 추천.
// {playerName} 같은 문자열 치환 지원.
// 이미지 키를 간단한 표현식으로도 고를 수 있게 여지(open string)를 둠. (런타임에서 해석)
[Serializable]
public class StoryNode
{
    public string Id; // 유니크
    public NodeType Type;
    public string ChapterTitle; // (옵션) 챕터 제목
    public string Text; // 지문/대사(문자열 치환 지원: {playerName})
    public string Speaker; // Dialogue용 화자명
    public string Portrait; // 화자 초상 이미지 키
    public string Image; // 연출 이미지 키(스틸컷/배경)
    public string Next; // 다음 노드 Id (단선형일 때)
    public ChoiceItem[] Choices; // Type == Choice 일 때
    public Effect[] Effects; // Type == Command/Narration/Dialogue 처리 직후 적용 가능
    public Condition[] ShowIf; // 노드 자체 표시 조건(스킵 용)
}

[Serializable]
public class ChoiceItem
{
    public string Text; // 버튼 라벨(치환 가능)
    public Condition[] EnableIf; // 비활성/가림 조건
    public Effect[] OnChoose; // 변수 변경 등
    public string Next; // 선택 후 이동할 노드
}

[Serializable]
public class Condition
{
    public string Left; // "session.affinity.alice" or "$varName" or 숫자/문자 리터럴
    public string Op; // "==", "!=", ">", "<", ">=", "<=", "contains", "exists", "true"
    public string Right; // 비교 우항(옵션)
    public bool UsePermScope; // 안전장치(선택): true면 perm에서 우선 조회
}

[Serializable]
public class Effect
{
    public string Op; // "set", "add", "mul", "toggle", "append", "min", "max"
    public string Target; // "session.gold", "perm.unlock.secretA" 등
    public string Value; // 우항 값(리터럴 또는 $변수 참조)
}