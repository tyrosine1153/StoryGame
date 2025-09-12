using Newtonsoft.Json;

public static class StoryJson
{
    public static readonly JsonSerializerSettings Settings = new()
    {
        TypeNameHandling = TypeNameHandling.Auto,
        Formatting = Formatting.Indented
        // (프로토타입이면 바인더/화이트리스트 생략)
    };

    public static string ToJson(StoryGraph g)
        => JsonConvert.SerializeObject(g, Settings);

    public static StoryGraph FromJson(string json)
        => JsonConvert.DeserializeObject<StoryGraph>(json, Settings);
}