using UnityEngine;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using Cinemachine;

[CustomTimelineEditor(typeof(CinemachineTrack))]
public class CinemachineTrackAutoBindEditor : TrackEditor
{
    public override void OnCreate(TrackAsset track, TrackAsset copiedFrom)
    {
        base.OnCreate(track, copiedFrom);
        
        // 트랙 생성 시 자동으로 바인딩
        EditorApplication.delayCall += () => AutoBindCinemachineBrain(track);
    }

    private static void AutoBindCinemachineBrain(TrackAsset track)
    {
        var director = TimelineEditor.inspectedDirector;
        if (director == null) return;

        // 이미 바인딩되어 있으면 스킵
        var existingBinding = director.GetGenericBinding(track);
        if (existingBinding != null) return;

        // Director의 자식에서 CinemachineBrain 찾기
        var brain = director.GetComponentInChildren<CinemachineBrain>(true);
        if (brain != null)
        {
            director.SetGenericBinding(track, brain);
            EditorUtility.SetDirty(director);
            Debug.Log($"CinemachineBrain auto-bound: {brain.name}");
        }
        else
        {
            Debug.LogWarning("CinemachineBrain not found in hierarchy. Please add CinemachineBrain to a camera.");
        }
    }
}
