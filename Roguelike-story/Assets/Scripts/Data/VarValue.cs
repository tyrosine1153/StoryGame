using System;

public enum VarType
{
    Int,
    Float,
    Bool,
    String
}

[Serializable]
public struct VarValue
{
    public VarType Type;
    public int IntValue;
    public float FloatValue;
    public bool BoolValue;
    public string StringValue;

    public static VarValue From(int v) => new VarValue { Type = VarType.Int, IntValue = v };
    public static VarValue From(float v) => new VarValue { Type = VarType.Float, FloatValue = v };
    public static VarValue From(bool v) => new VarValue { Type = VarType.Bool, BoolValue = v };
    public static VarValue From(string v) => new VarValue { Type = VarType.String, StringValue = v };
}
