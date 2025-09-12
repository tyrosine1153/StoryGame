public class GameState
{
    // 런타임 변수와 영구 변수를 분리
    public VariableStore SessionVars { get; } = new();
    public VariableStore PersistentVars { get; } = new(); // 다회차 누적

    public VarValue? Get(string scopeDotKey)
    {
        // "session.health", "perm.affinity.alice" 같은 키 지원
        var parts = scopeDotKey.Split('.', 2);
        var (scope, key) = (parts[0], parts.Length > 1 ? parts[1] : "");
        IVariableStore store = scope == "perm" ? PersistentVars : SessionVars;
        return store.TryGet(key, out var v) ? v : null;
    }

    public void Set(string scopeDotKey, VarValue v)
    {
        var parts = scopeDotKey.Split('.', 2);
        var (scope, key) = (parts[0], parts.Length > 1 ? parts[1] : "");
        IVariableStore store = scope == "perm" ? PersistentVars : SessionVars;
        store.Set(key, v);
    }
}