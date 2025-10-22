using System;

public enum VarType
{
    Int,
    Float,
    Bool,
    String
}

/// <summary>
/// 다형성 변수 값을 저장하는 구조체
/// </summary>
[Serializable]
public struct VarValue
{
    public VarType Type;
    public int IntValue;
    public float FloatValue;
    public bool BoolValue;
    public string StringValue;

    /// <summary>
    /// 정수형 VarValue를 생성합니다.
    /// </summary>
    public static VarValue From(int v) => new VarValue { Type = VarType.Int, IntValue = v };

    /// <summary>
    /// 부동소수점형 VarValue를 생성합니다.
    /// </summary>
    public static VarValue From(float v) => new VarValue { Type = VarType.Float, FloatValue = v };

    /// <summary>
    /// 불리언형 VarValue를 생성합니다.
    /// </summary>
    public static VarValue From(bool v) => new VarValue { Type = VarType.Bool, BoolValue = v };

    /// <summary>
    /// 문자열형 VarValue를 생성합니다.
    /// </summary>
    public static VarValue From(string v) => new VarValue { Type = VarType.String, StringValue = v };

    /// <summary>
    /// 디버깅을 위해 VarValue를 문자열로 표현합니다.
    /// </summary>
    /// <returns>타입과 값이 포함된 문자열</returns>
    public override string ToString()
    {
        return Type switch
        {
            VarType.Int => $"Int({IntValue})",
            VarType.Float => $"Float({FloatValue})",
            VarType.Bool => $"Bool({BoolValue})",
            VarType.String => $"String(\"{StringValue ?? "null"}\")",
            _ => $"Unknown({Type})"
        };
    }
}
