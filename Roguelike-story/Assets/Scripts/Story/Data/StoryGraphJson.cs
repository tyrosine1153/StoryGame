using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;

/// <summary>
/// 보안을 위한 JSON 직렬화 바인더 - 허용된 타입만 역직렬화 가능
/// </summary>
public class StorySerializationBinder : ISerializationBinder
{
    private static readonly string[] AllowedTypes = new[]
    {
        "StoryGraph",
        "StoryNode",
        "DialogueNode",
        "MultipleChoiceNode",
        "SetVariableNode",
        "IfNode",
        "EndNode",
        "DialogueNode+TextWithPortrait",
        "MultipleChoiceNode+Choice",
        "Condition",
        "VarValue",
        // DialogueLine 다형성 타입들
        "DialogueLine",
        "TextLine",
        "ChapterLine",
        "BackgroundLine",
        "ImageLine",
        "EffectLine",
        "DividerLine",
        "System.Collections.Generic.Dictionary`2[[System.Int32],[StoryNode]]",
        "System.Collections.Generic.List`1[[DialogueNode+TextWithPortrait]]",
        "System.Collections.Generic.List`1[[DialogueLine]]",
        "System.Collections.Generic.List`1[[MultipleChoiceNode+Choice]]",
        "System.Collections.Generic.List`1[[Condition]]",
        "System.Collections.Generic.Dictionary`2[[System.String],[VarValue]]"
    };

    public Type BindToType(string assemblyName, string typeName)
    {
        // 허용 목록에 있는 타입만 역직렬화 허용
        bool isAllowed = false;
        foreach (var allowed in AllowedTypes)
        {
            if (typeName.Contains(allowed))
            {
                isAllowed = true;
                break;
            }
        }

        if (!isAllowed)
        {
            throw new JsonSerializationException($"Type '{typeName}' is not allowed for deserialization (security policy).");
        }

        // 타입 해석
        return Type.GetType($"{typeName}, {assemblyName}") ?? Type.GetType(typeName);
    }

    public void BindToName(Type serializedType, out string assemblyName, out string typeName)
    {
        assemblyName = null;
        typeName = serializedType.FullName;
    }
}

public static class StoryGraphJson
{
    public static readonly JsonSerializerSettings Settings = new()
    {
        TypeNameHandling = TypeNameHandling.Auto,
        Formatting = Formatting.Indented,
        SerializationBinder = new StorySerializationBinder() // 보안 강화: 허용된 타입만 역직렬화
    };

    /// <summary>
    /// StoryGraph를 JSON 문자열로 직렬화합니다.
    /// </summary>
    /// <param name="g">직렬화할 StoryGraph</param>
    /// <returns>JSON 문자열</returns>
    public static string ToJson(StoryGraph g)
        => JsonConvert.SerializeObject(g, Settings);

    /// <summary>
    /// JSON 문자열을 StoryGraph로 역직렬화합니다.
    /// </summary>
    /// <param name="json">역직렬화할 JSON 문자열</param>
    /// <returns>StoryGraph 객체</returns>
    /// <exception cref="JsonException">JSON 파싱 실패 또는 허용되지 않은 타입 포함 시</exception>
    public static StoryGraph FromJson(string json)
        => JsonConvert.DeserializeObject<StoryGraph>(json, Settings);
}