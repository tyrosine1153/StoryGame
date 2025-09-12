// 조건/표현식 평가기 (안전한 미니 DSL)
// 운영 중 버그 줄이려면 단항/이항 연산 제한된 평가기 권장.
// 문자열 치환은 {var.path}와 {cond ? A : B} 정도만 지원.
// C# DataTable.Compute 같은 위험한 건 금지. 간단 파서 직접.
public interface IExpressionEvaluator
{
    bool Evaluate(Condition cond, GameState state);
    string Interpolate(string raw, GameState state); // {playerName}, 삼항 간단판
    VarValue Resolve(string token, GameState state); // "$x" or "session.x"
}