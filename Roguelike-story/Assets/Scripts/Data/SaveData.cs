using System;
using System.Collections.Generic;

/// <summary>
/// 게임 세이브 데이터 구조체
/// JSON 직렬화를 위해 [Serializable] 속성 적용
/// </summary>
[Serializable]
public class SaveData
{
    /// <summary>세이브 데이터 버전 (호환성 관리용)</summary>
    public int saveVersion = 1;

    /// <summary>현재 진행 중인 챕터 ID</summary>
    public string chapterId;

    /// <summary>현재 위치한 노드 ID</summary>
    public int currentNodeId;

    /// <summary>세션 변수 스냅샷 (챕터 종료 시 초기화됨)</summary>
    public Dictionary<string, VarValue> sessionVars;

    /// <summary>영구 변수 스냅샷 (다회차 누적 데이터)</summary>
    public Dictionary<string, VarValue> persistentVars;

    /// <summary>세이브 생성 시간 (ISO 8601 형식)</summary>
    public string timestamp;

    /// <summary>
    /// 기본 생성자 (JSON 역직렬화용)
    /// </summary>
    public SaveData()
    {
        sessionVars = new Dictionary<string, VarValue>();
        persistentVars = new Dictionary<string, VarValue>();
        timestamp = DateTime.UtcNow.ToString("o"); // ISO 8601
    }

    /// <summary>
    /// GameState와 현재 진행 정보로 SaveData를 생성합니다.
    /// </summary>
    /// <param name="chapterId">현재 챕터 ID</param>
    /// <param name="currentNodeId">현재 노드 ID</param>
    /// <param name="state">현재 게임 상태</param>
    public SaveData(string chapterId, int currentNodeId, GameState state)
    {
        this.saveVersion = 1;
        this.chapterId = chapterId;
        this.currentNodeId = currentNodeId;
        this.sessionVars = state.SessionVars.Snapshot();
        this.persistentVars = state.PersistentVars.Snapshot();
        this.timestamp = DateTime.UtcNow.ToString("o");
    }

    /// <summary>
    /// 세이브 데이터의 유효성을 검증합니다.
    /// </summary>
    /// <returns>유효하면 true, 아니면 false</returns>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(chapterId) &&
               currentNodeId >= 0 &&
               sessionVars != null &&
               persistentVars != null;
    }

    /// <summary>
    /// 세이브 데이터의 정보를 문자열로 반환합니다 (디버깅용).
    /// </summary>
    public override string ToString()
    {
        return $"SaveData[v{saveVersion}] Chapter={chapterId}, Node={currentNodeId}, " +
               $"SessionVars={sessionVars?.Count ?? 0}, PersistentVars={persistentVars?.Count ?? 0}, " +
               $"Time={timestamp}";
    }
}