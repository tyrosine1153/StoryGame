using System;
using System.Collections.Generic;

public interface IStoryRepository
{
    StoryGraph LoadChapter(string chapterId);
}

[Serializable]
public class StoryGraph
{
    public string ChapterId;
    public string DefaultTitle;
    public int EntryNodeId;
    public Dictionary<int, StoryNode> Nodes = new();
}

