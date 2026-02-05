using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

/// <summary>
/// DialogueNode 마이그레이션 테스트
/// - backgroundImage 필드 제거 검증
/// - texts → contents 필드명 변경 검증
/// </summary>
public class DialogueNodeMigrationTests
{
    [Test]
    public void DialogueNode_NoLongerHasBackgroundImageField()
    {
        // Reflection으로 backgroundImage 필드가 없는지 확인
        var fields = typeof(DialogueNode).GetFields(BindingFlags.Public | BindingFlags.Instance);
        var hasBackgroundImage = fields.Any(f => f.Name == "backgroundImage");

        Assert.IsFalse(hasBackgroundImage, "backgroundImage field should be removed");
    }

    [Test]
    public void DialogueNode_HasContentsField()
    {
        // contents 필드가 존재하는지 확인
        var fields = typeof(DialogueNode).GetFields(BindingFlags.Public | BindingFlags.Instance);
        var contentsField = fields.FirstOrDefault(f => f.Name == "contents");

        Assert.IsNotNull(contentsField, "contents field should exist");
        Assert.AreEqual(typeof(List<DialogueLine>), contentsField.FieldType, "contents should be List<DialogueLine>");
    }

    [Test]
    public void DialogueNode_NoLongerHasTextsField()
    {
        // texts 필드가 없는지 확인
        var fields = typeof(DialogueNode).GetFields(BindingFlags.Public | BindingFlags.Instance);
        var hasTexts = fields.Any(f => f.Name == "texts");

        Assert.IsFalse(hasTexts, "texts field should be removed (replaced by contents)");
    }

    [Test]
    public void DialogueNode_CanHaveBackgroundLineInContents()
    {
        var node = new DialogueNode
        {
            contents = new List<DialogueLine>
            {
                new BackgroundLine { imageKey = "bg_morning" }
            }
        };

        Assert.AreEqual(1, node.contents.Count);
        Assert.IsInstanceOf<BackgroundLine>(node.contents[0]);
    }

    [Test]
    public void DialogueNode_CanHaveMixedLineTypes()
    {
        var node = new DialogueNode
        {
            id = 1,
            nextId = 2,
            contents = new List<DialogueLine>
            {
                new ChapterLine { title = "06:30 - 기상" },
                new BackgroundLine { imageKey = "bg_morning" },
                new TextLine { portrait = "narrator", text = "알람이 울린다." },
                new DividerLine()
            }
        };

        Assert.AreEqual(4, node.contents.Count);
        Assert.IsInstanceOf<ChapterLine>(node.contents[0]);
        Assert.IsInstanceOf<BackgroundLine>(node.contents[1]);
        Assert.IsInstanceOf<TextLine>(node.contents[2]);
        Assert.IsInstanceOf<DividerLine>(node.contents[3]);
    }
}
