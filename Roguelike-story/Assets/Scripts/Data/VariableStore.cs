using System;
using System.Collections.Generic;

public interface IVariableStore
{
    bool TryGet(string key, out VarValue value);
    void Set(string key, VarValue value);
    bool Has(string key);
}

/// <summary>
/// 변수를 저장하고 관리하는 Dictionary 기반 스토어
/// </summary>
[Serializable]
public class VariableStore : IVariableStore
{
    private readonly Dictionary<string, VarValue> _map = new();

    /// <summary>
    /// 변수 값을 가져옵니다.
    /// </summary>
    /// <param name="key">변수 키</param>
    /// <param name="v">출력 값</param>
    /// <returns>변수가 존재하면 true, 아니면 false</returns>
    public bool TryGet(string key, out VarValue v) => _map.TryGetValue(key, out v);

    /// <summary>
    /// 변수 값을 설정합니다.
    /// </summary>
    /// <param name="key">변수 키</param>
    /// <param name="v">설정할 값</param>
    public void Set(string key, VarValue v)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            UnityEngine.Debug.LogError("VariableStore.Set: Key cannot be null or empty");
            return;
        }

        _map[key] = v;
    }

    /// <summary>
    /// 변수가 존재하는지 확인합니다.
    /// </summary>
    /// <param name="key">변수 키</param>
    /// <returns>존재하면 true, 아니면 false</returns>
    public bool Has(string key) => _map.ContainsKey(key);

    /// <summary>
    /// 인덱서를 통한 안전한 접근 (존재하지 않으면 기본값 반환)
    /// </summary>
    /// <param name="key">변수 키</param>
    /// <returns>변수 값 또는 빈 문자열 VarValue</returns>
    public VarValue this[string key]
    {
        get
        {
            if (_map.TryGetValue(key, out var value))
            {
                return value;
            }

            UnityEngine.Debug.LogWarning($"VariableStore: Key '{key}' not found, returning default empty string");
            return VarValue.From("");
        }
    }

    /// <summary>
    /// 모든 변수를 초기화합니다.
    /// </summary>
    public void Clear()
    {
        _map.Clear();
    }

    /// <summary>
    /// 현재 상태의 스냅샷을 생성합니다 (세이브용).
    /// </summary>
    /// <returns>변수의 복사본</returns>
    public Dictionary<string, VarValue> Snapshot() => new(_map);

    /// <summary>
    /// 스냅샷에서 상태를 복원합니다 (로드용).
    /// </summary>
    /// <param name="snap">복원할 스냅샷</param>
    public void Restore(Dictionary<string, VarValue> snap)
    {
        if (snap == null)
        {
            UnityEngine.Debug.LogWarning("VariableStore.Restore: Snapshot is null, clearing store");
            _map.Clear();
            return;
        }

        _map.Clear();
        foreach (var kv in snap)
        {
            if (!string.IsNullOrWhiteSpace(kv.Key))
            {
                _map[kv.Key] = kv.Value;
            }
        }
    }
}