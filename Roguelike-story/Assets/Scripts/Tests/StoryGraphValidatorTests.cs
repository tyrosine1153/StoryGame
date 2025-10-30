using NUnit.Framework;
using System.Collections.Generic;

/// <summary>
/// StoryGraphValidator 단위 테스트
/// Week 3.1 - Story Graph 검증 도구
/// TDD 접근법으로 구현
/// </summary>
[TestFixture]
public class StoryGraphValidatorTests
{
    // 테스트 1: 유효한 단일 노드 그래프 - 에러 없음
    [Test]
    public void Validate_WithSingleEndNode_ShouldReturnNoErrors()
    {
        // Arrange
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new EndNode { id = 1 } }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(0, errors.Count, "Valid graph should have no errors");
    }

    // 테스트 2: 잘못된 nextId 참조 검출 - DialogueNode
    [Test]
    public void Validate_WithInvalidNextId_ShouldReturnError()
    {
        // Arrange - DialogueNode pointing to non-existent node 999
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
                        texts = new System.Collections.Generic.List<TextWithPortrait>
                        {
                            new TextWithPortrait { portrait = "narrator", text = "Test" }
                        },
                        nextId = 999  // Invalid reference
                    }
                }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("999"), "Error message should mention the invalid node ID");
        Assert.IsTrue(errors[0].Contains("1"), "Error message should mention the source node ID");
    }

    // 테스트 3: 잘못된 nextId 참조 검출 - SetVariableNode
    [Test]
    public void Validate_WithInvalidNextIdInSetVariableNode_ShouldReturnError()
    {
        // Arrange - SetVariableNode pointing to non-existent node
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new SetVariableNode
                    {
                        id = 1,
                        varName = "test",
                        op = "set",
                        value = "100",
                        nextId = 888  // Invalid reference
                    }
                }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("888"), "Error message should mention the invalid node ID");
        Assert.IsTrue(errors[0].Contains("1"), "Error message should mention the source node ID");
    }

    // 테스트 4: 잘못된 nextId 참조 검출 - IfNode (trueNextId)
    [Test]
    public void Validate_WithInvalidTrueNextIdInIfNode_ShouldReturnError()
    {
        // Arrange - IfNode with invalid trueNextId
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new EndNode { id = 2 } },  // Valid target for falseNextId
                { 2, new IfNode
                    {
                        id = 2,
                        conditions = new System.Collections.Generic.List<Condition>
                        {
                            new Condition { varName = "test", op = "==", value = "1" }
                        },
                        trueNextId = 777,  // Invalid reference
                        falseNextId = 1     // Valid reference
                    }
                }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("777"), "Error message should mention the invalid node ID");
        Assert.IsTrue(errors[0].Contains("2"), "Error message should mention the source node ID");
    }

    // 테스트 5: 잘못된 nextId 참조 검출 - IfNode (falseNextId)
    [Test]
    public void Validate_WithInvalidFalseNextIdInIfNode_ShouldReturnError()
    {
        // Arrange - IfNode with invalid falseNextId
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new EndNode { id = 1 } },  // Valid target for trueNextId
                { 2, new IfNode
                    {
                        id = 2,
                        conditions = new System.Collections.Generic.List<Condition>
                        {
                            new Condition { varName = "test", op = "==", value = "1" }
                        },
                        trueNextId = 1,     // Valid reference
                        falseNextId = 666   // Invalid reference
                    }
                }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("666"), "Error message should mention the invalid node ID");
        Assert.IsTrue(errors[0].Contains("2"), "Error message should mention the source node ID");
    }

    // 테스트 6: 잘못된 nextId 참조 검출 - JumpNode
    [Test]
    public void Validate_WithInvalidNextIdInJumpNode_ShouldReturnError()
    {
        // Arrange - JumpNode pointing to non-existent node
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new JumpNode
                    {
                        id = 1,
                        nextId = 555  // Invalid reference
                    }
                }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("555"), "Error message should mention the invalid node ID");
        Assert.IsTrue(errors[0].Contains("1"), "Error message should mention the source node ID");
    }

    // 테스트 7: 잘못된 nextId 참조 검출 - MultipleChoiceNode
    [Test]
    public void Validate_WithInvalidNextIdInChoices_ShouldReturnError()
    {
        // Arrange - MultipleChoiceNode with invalid choice nextId
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new EndNode { id = 1 } },  // Valid target for choice 1
                { 2, new MultipleChoiceNode
                    {
                        id = 2,
                        questionText = "Choose:",
                        choices = new System.Collections.Generic.List<Choice>
                        {
                            new Choice
                            {
                                text = "Choice 1",
                                nextId = 1  // Valid
                            },
                            new Choice
                            {
                                text = "Choice 2",
                                nextId = 444  // Invalid reference
                            }
                        }
                    }
                }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("444"), "Error message should mention the invalid node ID");
        Assert.IsTrue(errors[0].Contains("2"), "Error message should mention the source node ID");
    }

    // 테스트 8: 노드 ID 일관성 검증 - Dictionary Key와 Node.id 불일치
    [Test]
    public void Validate_WithInconsistentNodeId_ShouldReturnError()
    {
        // Arrange - Node.id가 Dictionary key와 다름
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 1,
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new EndNode { id = 999 } }  // Key is 1, but node.id is 999
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("1"), "Error message should mention the dictionary key");
        Assert.IsTrue(errors[0].Contains("999"), "Error message should mention the node.id value");
    }

    // 테스트 9: EntryNodeId 검증 - 존재하지 않는 노드
    [Test]
    public void Validate_WithInvalidEntryNodeId_ShouldReturnError()
    {
        // Arrange - EntryNodeId가 존재하지 않는 노드를 가리킴
        var graph = new StoryGraph
        {
            ChapterId = "TEST",
            DefaultTitle = "Test Chapter",
            EntryNodeId = 999,  // 존재하지 않는 노드
            Nodes = new Dictionary<int, StoryNode>
            {
                { 1, new EndNode { id = 1 } }
            }
        };

        var validator = new StoryGraphValidator();

        // Act
        var errors = validator.Validate(graph);

        // Assert
        Assert.IsNotNull(errors, "Errors list should not be null");
        Assert.AreEqual(1, errors.Count, "Should have exactly 1 error");
        Assert.IsTrue(errors[0].Contains("999"), "Error message should mention the EntryNodeId");
        Assert.IsTrue(errors[0].ToLower().Contains("entry"), "Error message should mention entry node");
    }
}
