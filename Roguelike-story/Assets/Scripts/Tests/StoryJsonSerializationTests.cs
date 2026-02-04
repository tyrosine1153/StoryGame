using NUnit.Framework;
using System.Collections.Generic;

/// <summary>
/// JSON 직렬화/역직렬화 테스트 (다형성)
/// </summary>
public class StoryJsonSerializationTests
{
    [Test]
    public void StoryGraphJson_SerializesPolymorphicDialogueLines()
    {
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new DialogueNode
                    {
                        id = 1,
                        nextId = 2,
                        contents = new List<DialogueLine>
                        {
                            new ChapterLine { title = "06:30 - 기상" },
                            new BackgroundLine { imageKey = "bg_morning" },
                            new TextLine { portrait = "narrator", text = "아침이다" },
                            new EffectLine { effectKey = "flash" },
                            new ImageLine { imageKey = "img_001" },
                            new DividerLine(),
                            new TextLine { portrait = "player", text = "일어나자" }
                        }
                    }
                }
            }
        };

        var json = StoryGraphJson.ToJson(graph);

        // JSON에 $type 필드가 포함되어 있는지 확인
        Assert.IsTrue(json.Contains("\"$type\":"), "JSON should contain $type fields for polymorphic serialization");
        Assert.IsTrue(json.Contains("ChapterLine"), "JSON should contain ChapterLine type");
        Assert.IsTrue(json.Contains("TextLine"), "JSON should contain TextLine type");
        Assert.IsTrue(json.Contains("BackgroundLine"), "JSON should contain BackgroundLine type");

        // 역직렬화 검증
        var restored = StoryGraphJson.FromJson(json);
        var node = (DialogueNode)restored.Nodes[1];

        Assert.AreEqual(7, node.contents.Count);
        Assert.IsInstanceOf<ChapterLine>(node.contents[0]);
        Assert.IsInstanceOf<BackgroundLine>(node.contents[1]);
        Assert.IsInstanceOf<TextLine>(node.contents[2]);
        Assert.IsInstanceOf<EffectLine>(node.contents[3]);
        Assert.IsInstanceOf<ImageLine>(node.contents[4]);
        Assert.IsInstanceOf<DividerLine>(node.contents[5]);
        Assert.IsInstanceOf<TextLine>(node.contents[6]);

        var chapterLine = (ChapterLine)node.contents[0];
        Assert.AreEqual("06:30 - 기상", chapterLine.title);

        var textLine = (TextLine)node.contents[2];
        Assert.AreEqual("narrator", textLine.portrait);
        Assert.AreEqual("아침이다", textLine.text);
    }

    [Test]
    public void StoryGraphJson_DeserializesTextLine()
    {
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new DialogueNode
                    {
                        id = 1,
                        nextId = 2,
                        contents = new List<DialogueLine>
                        {
                            new TextLine { portrait = "player", text = "Hello" }
                        }
                    }
                }
            }
        };

        var json = StoryGraphJson.ToJson(graph);
        var restored = StoryGraphJson.FromJson(json);

        var node = (DialogueNode)restored.Nodes[1];
        Assert.AreEqual(1, node.contents.Count);

        var line = node.contents[0] as TextLine;
        Assert.IsNotNull(line);
        Assert.AreEqual("player", line.portrait);
        Assert.AreEqual("Hello", line.text);
    }
}
