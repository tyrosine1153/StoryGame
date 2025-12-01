using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class FloatingTextBehaviour : PlayableBehaviour
{
    public string text;
    public FloatingTextPosition positionPreset;
    public Vector2 customPosition;
    public FloatingTextAnimation animationType;
    public float fadeInDuration;
    public float fadeOutDuration;
    public TextAnchor textAlignment;
    public TMPro.TMP_FontAsset font;
    public Sprite backgroundImage;
    public float backgroundWidth;
    public float backgroundHeight;
    public FloatingTextAdvanceMode advanceMode;
}