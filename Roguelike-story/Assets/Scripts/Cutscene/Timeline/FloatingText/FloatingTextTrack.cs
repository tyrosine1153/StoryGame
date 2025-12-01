using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackColor(0.8f, 0.4f, 0.2f)]
[TrackClipType(typeof(FloatingTextClip))]
[TrackBindingType(typeof(FloatingTextController))]
public class FloatingTextTrack : TrackAsset
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var playable = ScriptPlayable<FloatingTextMixerBehaviour>.Create(graph, inputCount);
        var mixer = playable.GetBehaviour();

        // Director 전달
        var director = go.GetComponent<PlayableDirector>();
        if (director != null)
        {
            mixer.SetDirector(director);
        }

        return playable;
    }
}