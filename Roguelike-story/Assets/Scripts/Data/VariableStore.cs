using System;
using System.Collections.Generic;

public interface IVariableStore
{
    bool TryGet(string key, out VarValue value);
    void Set(string key, VarValue value);
    bool Has(string key);
}

[Serializable]
public class VariableStore : IVariableStore
{
    private readonly Dictionary<string, VarValue> _map = new();
    public bool TryGet(string key, out VarValue v) => _map.TryGetValue(key, out v);
    public void Set(string key, VarValue v) => _map[key] = v;
    public bool Has(string key) => _map.ContainsKey(key);
    
    public VarValue this[string key] => _map[key];
    
    // snapshot for save/load
    public Dictionary<string, VarValue> Snapshot() => new(_map);
    public void Restore(Dictionary<string, VarValue> snap)
    {
        _map.Clear();
        foreach (var kv in snap)
            _map[kv.Key] = kv.Value;
    }
}