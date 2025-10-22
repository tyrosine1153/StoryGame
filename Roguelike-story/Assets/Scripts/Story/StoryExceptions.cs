using System;

/// <summary>
/// 스토리 시스템에서 발생하는 예외의 기본 클래스
/// Base exception class for story system errors
/// </summary>
public class StoryException : Exception
{
    public StoryException(string message) : base(message) { }
    public StoryException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// 존재하지 않거나 잘못된 노드 ID를 참조할 때 발생하는 예외
/// Thrown when referencing a non-existent or invalid node ID
/// </summary>
public class InvalidNodeException : StoryException
{
    public int NodeId { get; }
    public string ChapterId { get; }

    public InvalidNodeException(int nodeId, string chapterId)
        : base($"Invalid node ID '{nodeId}' in chapter '{chapterId}'")
    {
        NodeId = nodeId;
        ChapterId = chapterId;
    }

    public InvalidNodeException(int nodeId, string chapterId, string message)
        : base(message)
    {
        NodeId = nodeId;
        ChapterId = chapterId;
    }
}

/// <summary>
/// 잘못된 선택지 인덱스를 선택했을 때 발생하는 예외
/// Thrown when an invalid choice index is selected
/// </summary>
public class InvalidChoiceException : StoryException
{
    public int ChoiceIndex { get; }
    public int MaxChoices { get; }

    public InvalidChoiceException(int choiceIndex, int maxChoices)
        : base($"Invalid choice index {choiceIndex}. Valid range: 0-{maxChoices - 1}")
    {
        ChoiceIndex = choiceIndex;
        MaxChoices = maxChoices;
    }

    public InvalidChoiceException(int choiceIndex, int maxChoices, string message)
        : base(message)
    {
        ChoiceIndex = choiceIndex;
        MaxChoices = maxChoices;
    }
}

/// <summary>
/// 스토리 데이터 로딩, 파싱, 직렬화 중 발생하는 예외
/// Thrown when there are errors loading, parsing, or serializing story data
/// </summary>
public class StoryDataException : StoryException
{
    public string DataSource { get; }

    public StoryDataException(string dataSource, string message)
        : base($"Story data error in '{dataSource}': {message}")
    {
        DataSource = dataSource;
    }

    public StoryDataException(string dataSource, string message, Exception innerException)
        : base($"Story data error in '{dataSource}': {message}", innerException)
    {
        DataSource = dataSource;
    }
}

/// <summary>
/// 변수 파싱/변환 중 발생하는 예외
/// Thrown when variable parsing or type conversion fails
/// </summary>
public class VariableParseException : StoryException
{
    public string VariableName { get; }
    public string RawValue { get; }
    public VarType? ExpectedType { get; }

    public VariableParseException(string variableName, string rawValue, VarType? expectedType = null)
        : base($"Failed to parse variable '{variableName}' with value '{rawValue}'" +
               (expectedType.HasValue ? $" as type {expectedType.Value}" : ""))
    {
        VariableName = variableName;
        RawValue = rawValue;
        ExpectedType = expectedType;
    }

    public VariableParseException(string variableName, string rawValue, Exception innerException, VarType? expectedType = null)
        : base($"Failed to parse variable '{variableName}' with value '{rawValue}'" +
               (expectedType.HasValue ? $" as type {expectedType.Value}" : ""), innerException)
    {
        VariableName = variableName;
        RawValue = rawValue;
        ExpectedType = expectedType;
    }
}