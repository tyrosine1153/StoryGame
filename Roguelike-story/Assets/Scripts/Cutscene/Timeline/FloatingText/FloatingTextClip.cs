using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class FloatingTextClip : PlayableAsset, ITimelineClipAsset
{
    [Header("텍스트 설정")]
    [TextArea(3, 5)]
    public string text = "";
    
    [Header("위치")]
    public FloatingTextPosition positionPreset = FloatingTextPosition.Center;
    public Vector2 customPosition = new Vector2(0.5f, 0.5f);
    
    [Header("애니메이션")]
    public FloatingTextAnimation animationType = FloatingTextAnimation.Fade;

    [Range(0f, 2f)]
    public float fadeInDuration = 0.3f;

    [Range(0f, 2f)]
    public float fadeOutDuration = 0.3f;

    [Header("진행 방식")]
    public FloatingTextAdvanceMode advanceMode = FloatingTextAdvanceMode.Auto;
    
    [Header("스타일")]
    public TextAnchor textAlignment = TextAnchor.MiddleCenter;
    public TMPro.TMP_FontAsset font;
    
    [Header("배경")]
    public Sprite backgroundImage;
    public float backgroundWidth = 1018f; // 기본 너비
    public float backgroundHeight = 0f; // 0이면 텍스트에 맞춤
    
    public ClipCaps clipCaps => ClipCaps.Blending;
    
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<FloatingTextBehaviour>.Create(graph);
        var behaviour = playable.GetBehaviour();
        
        behaviour.text = text;
        behaviour.positionPreset = positionPreset;
        behaviour.customPosition = customPosition;
        behaviour.animationType = animationType;
        behaviour.fadeInDuration = fadeInDuration;
        behaviour.fadeOutDuration = fadeOutDuration;
        behaviour.textAlignment = textAlignment;
        behaviour.font = font;
        behaviour.backgroundImage = backgroundImage;
        behaviour.backgroundWidth = backgroundWidth;
        behaviour.backgroundHeight = backgroundHeight;
        behaviour.advanceMode = advanceMode;

        return playable;
    }
}

public enum FloatingTextAdvanceMode
{
    Auto,       // 자동으로 다음 클립으로 진행
    WaitForClick // 클릭할 때까지 대기
}

public enum FloatingTextPosition
{
    Top,
    Center,
    Bottom,
    Custom
}

public enum FloatingTextAnimation
{
    Fade,
    Typing,
    SlideUp,
    SlideDown,
    SlideLeft,
    SlideRight
}