using UnityEngine;
using System.IO;

public class JsonStoryRepository : IStoryRepository
{
    public StoryGraph LoadChapter(string chapterId)
    {
        var path = Path.Combine(Application.streamingAssetsPath, "Story", $"{chapterId}.json");
        var json = File.ReadAllText(path);
        return StoryJson.FromJson(json);
    }
}

public class SOStoryRepository : IStoryRepository
{
    public StoryGraph LoadChapter(string chapterId)
    {
        var so = Resources.Load<StoryChapterSO>($"Story/{chapterId}");
        if (!so) throw new System.Exception($"StoryChapterSO not found: {chapterId}");
        return so.ToGraph();
    }
}