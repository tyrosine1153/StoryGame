using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

/// <summary>
/// 타임라인 종료 시 이벤트를 발생시키는 컴포넌트
/// PlayableDirector와 같은 오브젝트에 추가하세요
/// </summary>
[RequireComponent(typeof(PlayableDirector))]
public class CutsceneEndNotifier : MonoBehaviour
{
    [Header("종료 이벤트")]
    [Tooltip("타임라인이 끝까지 재생되면 호출됩니다")]
    public UnityEvent OnCutsceneEnd;
    
    private PlayableDirector director;
    
    private void Awake()
    {
        director = GetComponent<PlayableDirector>();
    }
    
    private void OnEnable()
    {
        if (director != null)
        {
            director.stopped += OnDirectorStopped;
        }
    }
    
    private void OnDisable()
    {
        if (director != null)
        {
            director.stopped -= OnDirectorStopped;
        }
    }
    
    private void OnDirectorStopped(PlayableDirector dir)
    {
        Debug.Log($"[CutsceneEndNotifier] Timeline ended: {dir.playableAsset?.name}");
        OnCutsceneEnd?.Invoke();
    }
}
