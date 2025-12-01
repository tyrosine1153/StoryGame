using UnityEngine;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using System.IO;
using System.Linq;

[CustomTimelineEditor(typeof(FloatingTextTrack))]
public class FloatingTextTrackEditor : TrackEditor
{
    public override TrackDrawOptions GetTrackOptions(TrackAsset track, Object binding)
    {
        var options = base.GetTrackOptions(track, binding);
        options.trackColor = new Color(0.8f, 0.4f, 0.2f);
        return options;
    }

    public override void OnCreate(TrackAsset track, TrackAsset copiedFrom)
    {
        base.OnCreate(track, copiedFrom);
        track.name = "Floating Text";

        // 트랙 생성 시 자동으로 바인딩 + 클립 생성
        EditorApplication.delayCall += () => AutoSetupTrack(track);
    }

    [MenuItem("Tools/Floating Text/JSON에서 클립 다시 생성")]
    private static void RegenerateClipsFromJSON()
    {
        var director = TimelineEditor.inspectedDirector;
        if (director == null)
        {
            Debug.LogWarning("Timeline 창에서 타임라인을 선택해주세요.");
            return;
        }

        var timelineAsset = director.playableAsset as TimelineAsset;
        if (timelineAsset == null) return;

        // FloatingTextTrack 찾기
        FloatingTextTrack track = null;
        foreach (var t in timelineAsset.GetOutputTracks())
        {
            if (t is FloatingTextTrack ft)
            {
                track = ft;
                break;
            }
        }

        if (track == null)
        {
            Debug.LogWarning("FloatingTextTrack을 찾을 수 없습니다.");
            return;
        }

        // 기존 클립 삭제
        var existingClips = track.GetClips().ToList();
        foreach (var clip in existingClips)
        {
            timelineAsset.DeleteClip(clip);
        }

        // JSON에서 새로 생성
        GenerateClipsFromJSON(track, timelineAsset);
    }

    private static void AutoSetupTrack(TrackAsset track)
    {
        var timelineAsset = track.timelineAsset;
        if (timelineAsset == null) return;

        // PlayableDirector 찾기
        var director = TimelineEditor.inspectedDirector;
        if (director == null) return;

        // FloatingTextController 자동 찾기 및 바인딩
        AutoBindController(track, director);

        // JSON에서 클립 자동 생성
        AutoGenerateClips(track, timelineAsset);
    }

    private static void AutoBindController(TrackAsset track, PlayableDirector director)
    {
        // 이미 바인딩되어 있으면 스킵
        var existingBinding = director.GetGenericBinding(track);
        if (existingBinding != null) return;

        // Director의 자식에서 FloatingTextController 찾기
        var controller = director.GetComponentInChildren<FloatingTextController>(true);
        if (controller != null)
        {
            director.SetGenericBinding(track, controller);
            EditorUtility.SetDirty(director);
            Debug.Log($"FloatingTextController auto-bound: {controller.name}");
        }
        else
        {
            Debug.LogWarning("FloatingTextController not found in hierarchy. Please add FloatingTextUI to the prefab.");
        }
    }

    private static void AutoGenerateClips(TrackAsset track, TimelineAsset timelineAsset)
    {
        // 이미 클립이 있으면 스킵
        if (track.GetClips().Any()) return;

        GenerateClipsFromJSON(track, timelineAsset);
    }

    private static void GenerateClipsFromJSON(TrackAsset track, TimelineAsset timelineAsset)
    {

        string timelinePath = AssetDatabase.GetAssetPath(timelineAsset);
        string directory = Path.GetDirectoryName(timelinePath);
        string timelineName = Path.GetFileNameWithoutExtension(timelinePath);
        string jsonPath = Path.Combine(directory, timelineName + ".json");

        if (!File.Exists(jsonPath))
        {
            Debug.Log($"JSON file not found: {jsonPath}");
            return;
        }

        string jsonContent = File.ReadAllText(jsonPath);
        FloatingTextData data;

        try
        {
            data = JsonUtility.FromJson<FloatingTextData>(jsonContent);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"JSON 파싱 실패. 문법을 확인해주세요: {jsonPath}\n{e.Message}");
            return;
        }

        if (data == null || data.floating_texts == null || data.floating_texts.Count == 0)
        {
            Debug.LogWarning($"JSON에 floating_texts가 없거나 비어있습니다: {jsonPath}");
            return;
        }

        // 클립 생성
        var floatingTextTrack = track as FloatingTextTrack;
        double frameRate = timelineAsset.editorSettings.frameRate;
        double startOffset = 60.0 / frameRate; // 첫 클립 시작 오프셋 (60프레임)
        double currentTime = startOffset;

        foreach (var entry in data.floating_texts)
        {
            var clip = floatingTextTrack.CreateClip<FloatingTextClip>();
            clip.start = currentTime;

            // 클릭 대기 모드는 fade_in + fade_out 만큼, 아니면 전체 duration
            bool isClickMode = entry.GetAdvanceMode() == FloatingTextAdvanceMode.WaitForClick;
            if (isClickMode)
            {
                // 페이드 인/아웃 시간 + 약간의 여유 (0.2초)
                clip.duration = entry.fade_in + entry.fade_out + 0.2;
            }
            else
            {
                clip.duration = entry.duration + entry.fade_in + entry.fade_out;
            }

            clip.displayName = entry.text.Length > 20 ? entry.text.Substring(0, 20) + "..." : entry.text;

            var clipAsset = clip.asset as FloatingTextClip;
            if (clipAsset != null)
            {
                clipAsset.text = entry.text;
                clipAsset.positionPreset = entry.GetPositionPreset();
                clipAsset.customPosition = entry.GetCustomPosition();
                clipAsset.animationType = entry.GetAnimationType();
                clipAsset.fadeInDuration = entry.fade_in;
                clipAsset.fadeOutDuration = entry.fade_out;
                clipAsset.textAlignment = entry.GetTextAlignment();
                clipAsset.backgroundWidth = entry.width;
                clipAsset.backgroundHeight = entry.height;
                clipAsset.advanceMode = entry.GetAdvanceMode();

                if (!string.IsNullOrEmpty(entry.background))
                {
                    string bgPath = $"Cutscene/FloatingText/{entry.background}";
                    clipAsset.backgroundImage = Resources.Load<Sprite>(bgPath);
                }
            }

            currentTime += clip.duration;
        }

        EditorUtility.SetDirty(timelineAsset);
        AssetDatabase.SaveAssets();
        TimelineEditor.Refresh(RefreshReason.ContentsAddedOrRemoved);

        Debug.Log($"Generated {data.floating_texts.Count} clips from JSON");
    }
}
