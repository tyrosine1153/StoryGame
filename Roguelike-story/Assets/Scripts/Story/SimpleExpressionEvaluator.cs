using System;
using System.Text.RegularExpressions;

public class SimpleExpressionEvaluator : IExpressionEvaluator
{
    // 컴파일된 정규식 (성능 향상)
    private static readonly Regex InterpolationRegex = new Regex(
        @"\{([^\}]+)\}",
        RegexOptions.Compiled
    );

    /// <summary>
    /// 조건을 평가합니다.
    /// </summary>
    /// <param name="cond">평가할 조건</param>
    /// <param name="state">현재 게임 상태</param>
    /// <returns>조건이 참이면 true, 거짓이거나 변수가 없으면 false</returns>
    public bool Evaluate(Condition cond, GameState state)
    {
        var cur = state.Get(cond.varName);
        if (!cur.HasValue) return false;

        var rhs = ParseLike(cur.Value.Type, cond.value);

        try
        {
            return cur.Value.Type switch
            {
                VarType.Int => Compare(cur.Value.IntValue, int.Parse(rhs)),
                VarType.Float => Compare(cur.Value.FloatValue, float.Parse(rhs, System.Globalization.CultureInfo.InvariantCulture)),
                VarType.Bool => Compare(cur.Value.BoolValue, bool.Parse(rhs)),
                VarType.String => Compare(cur.Value.StringValue ?? "", rhs ?? ""),
                _ => false
            };
        }
        catch (FormatException ex)
        {
            UnityEngine.Debug.LogError($"Condition evaluation failed: Cannot parse '{rhs}' as {cur.Value.Type} for variable '{cond.varName}'. Error: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"Unexpected error evaluating condition for '{cond.varName}': {ex.Message}");
            return false;
        }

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

    /// <summary>
    /// 문자열 내의 변수 참조를 실제 값으로 치환합니다.
    /// </summary>
    /// <param name="raw">치환할 원본 문자열 (예: "Hello {session.name}")</param>
    /// <param name="state">현재 게임 상태</param>
    /// <returns>변수가 치환된 문자열</returns>
    public string Interpolate(string raw, GameState state)
    {
        if (string.IsNullOrEmpty(raw)) return raw;

        // {session.affinity.alice} 치환
        return InterpolationRegex.Replace(raw, m =>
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

    /// <summary>
    /// 토큰을 해석하여 변수 값을 반환합니다.
    /// </summary>
    /// <param name="token">변수 이름</param>
    /// <param name="state">현재 게임 상태</param>
    /// <returns>변수 값 또는 빈 문자열</returns>
    public VarValue Resolve(string token, GameState state)
    {
        var v = state.Get(token);
        return v ?? VarValue.From("");
    }

    private string ParseLike(VarType t, string s) => s; // 위 Evaluate 내에서 타입별 parse 처리
}
