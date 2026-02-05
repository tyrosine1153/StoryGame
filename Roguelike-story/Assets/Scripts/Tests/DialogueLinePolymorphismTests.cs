using NUnit.Framework;

/// <summary>
/// DialogueLine 다형성 및 서브클래스 단위 테스트
/// </summary>
public class DialogueLinePolymorphismTests
{
    [Test]
    public void TextLine_HasPortraitAndText()
    {
        var line = new TextLine { portrait = "player", text = "Hello" };
        Assert.AreEqual("player", line.portrait);
        Assert.AreEqual("Hello", line.text);
    }

    [Test]
    public void ChapterLine_HasTitle()
    {
        var line = new ChapterLine { title = "06:30 - 기상" };
        Assert.AreEqual("06:30 - 기상", line.title);
    }

    [Test]
    public void BackgroundLine_HasImageKey()
    {
        var line = new BackgroundLine { imageKey = "bg_morning" };
        Assert.AreEqual("bg_morning", line.imageKey);
    }

    [Test]
    public void ImageLine_HasImageKey()
    {
        var line = new ImageLine { imageKey = "img_001" };
        Assert.AreEqual("img_001", line.imageKey);
    }

    [Test]
    public void EffectLine_HasEffectKey()
    {
        var line = new EffectLine { effectKey = "flash" };
        Assert.AreEqual("flash", line.effectKey);
    }

    [Test]
    public void DividerLine_CanBeInstantiated()
    {
        var line = new DividerLine();
        Assert.IsNotNull(line);
        Assert.IsInstanceOf<DialogueLine>(line);
    }

    [Test]
    public void AllLines_AreInstancesOfDialogueLine()
    {
        DialogueLine textLine = new TextLine();
        DialogueLine chapterLine = new ChapterLine();
        DialogueLine backgroundLine = new BackgroundLine();
        DialogueLine imageLine = new ImageLine();
        DialogueLine effectLine = new EffectLine();
        DialogueLine dividerLine = new DividerLine();

        Assert.IsInstanceOf<DialogueLine>(textLine);
        Assert.IsInstanceOf<DialogueLine>(chapterLine);
        Assert.IsInstanceOf<DialogueLine>(backgroundLine);
        Assert.IsInstanceOf<DialogueLine>(imageLine);
        Assert.IsInstanceOf<DialogueLine>(effectLine);
        Assert.IsInstanceOf<DialogueLine>(dividerLine);
    }
}
