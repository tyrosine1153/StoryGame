/// <summary>
/// 게임 상태를 관리하는 클래스
/// 세션 변수(일시적)와 영구 변수(다회차 누적)를 분리 관리
/// </summary>
public class GameState
{
    // 런타임 변수와 영구 변수를 분리
    public VariableStore SessionVars { get; } = new();
    public VariableStore PersistentVars { get; } = new(); // 다회차 누적

    /// <summary>
    /// 스코프가 포함된 키로 변수 값을 가져옵니다.
    /// </summary>
    /// <param name="scopeDotKey">스코프가 포함된 키 (예: "session.health", "perm.affinity.alice")</param>
    /// <returns>변수 값 또는 null (존재하지 않을 경우)</returns>
    public VarValue? Get(string scopeDotKey)
    {
        if (string.IsNullOrWhiteSpace(scopeDotKey))
        {
            UnityEngine.Debug.LogWarning("GameState.Get: Empty or null key provided");
            return null;
        }

        // "session.health", "perm.affinity.alice" 같은 키 지원
        var parts = scopeDotKey.Split('.', 2);

        if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
        {
            UnityEngine.Debug.LogWarning($"GameState.Get: Invalid key format '{scopeDotKey}'. Expected format: 'scope.variableName'");
            return null;
        }

        var (scope, key) = (parts[0], parts[1]);
        IVariableStore store = scope == "perm" ? PersistentVars : SessionVars;
        return store.TryGet(key, out var v) ? v : null;
    }

    /// <summary>
    /// 스코프가 포함된 키로 변수 값을 설정합니다.
    /// </summary>
    /// <param name="scopeDotKey">스코프가 포함된 키 (예: "session.health", "perm.affinity.alice")</param>
    /// <param name="v">설정할 값</param>
    public void Set(string scopeDotKey, VarValue v)
    {
        if (string.IsNullOrWhiteSpace(scopeDotKey))
        {
            UnityEngine.Debug.LogError("GameState.Set: Empty or null key provided");
            return;
        }

        var parts = scopeDotKey.Split('.', 2);

        if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
        {
            UnityEngine.Debug.LogError($"GameState.Set: Invalid key format '{scopeDotKey}'. Expected format: 'scope.variableName'");
            return;
        }

        var (scope, key) = (parts[0], parts[1]);
        IVariableStore store = scope == "perm" ? PersistentVars : SessionVars;
        store.Set(key, v);
    }
}