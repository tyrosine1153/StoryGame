using System;
using System.Text.RegularExpressions;

public class SimpleExpressionEvaluator : IExpressionEvaluator
{
    public bool Evaluate(Condition cond, GameState state)
    {
        var cur = state.Get(cond.varName);
        if (!cur.HasValue) return false;

        var rhs = ParseLike(cur.Value.Type, cond.value);

        return cur.Value.Type switch
        {
            VarType.Int => Compare(cur.Value.IntValue, int.Parse(rhs)),
            VarType.Float => Compare(cur.Value.FloatValue, float.Parse(rhs, System.Globalization.CultureInfo.InvariantCulture)),
            VarType.Bool => Compare(cur.Value.BoolValue, bool.Parse(rhs)),
            VarType.String => Compare(cur.Value.StringValue, rhs),
            _ => false
        };

        bool Compare<T>(T a, T b) where T : IComparable<T>
        {
            var op = cond.op;
            int cmp = a.CompareTo(b);
            return op switch
            {
                "==" => cmp == 0,
                "!=" => cmp != 0,
                ">"  => cmp > 0,
                ">=" => cmp >= 0,
                "<"  => cmp < 0,
                "<=" => cmp <= 0,
                _ => false
            };
        }
    }

    public string Interpolate(string raw, GameState state)
    {
        // {session.affinity.alice} 치환
        return Regex.Replace(raw, @"\{([^\}]+)\}", m =>
        {
            var key = m.Groups[1].Value;
            var v = state.Get(key);
            if (!v.HasValue) return "";
            return v.Value.Type switch
            {
                VarType.Int => v.Value.IntValue.ToString(),
                VarType.Float => v.Value.FloatValue.ToString(System.Globalization.CultureInfo.InvariantCulture),
                VarType.Bool => v.Value.BoolValue ? "true" : "false",
                VarType.String => v.Value.StringValue ?? "",
                _ => ""
            };
        });
    }

    public VarValue Resolve(string token, GameState state)
    {
        var v = state.Get(token);
        return v ?? VarValue.From("");
    }

    private string ParseLike(VarType t, string s) => s; // 위 Evaluate 내에서 타입별 parse 처리
}
