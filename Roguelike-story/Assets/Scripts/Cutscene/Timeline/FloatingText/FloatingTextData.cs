using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[Serializable]
public class FloatingTextData
{
    public string ending_id;
    public string ending_name;
    public List<FloatingTextEntry> floating_texts = new List<FloatingTextEntry>();
}

[Serializable]
public class FloatingTextEntry
{
    public string text = "";
    public string position = "center";
    public float duration = 2f;
    public float fade_in = 0.3f;
    public float fade_out = 0.3f;
    public string background = "";
    public float width = 0f;
    public float height = 0f;
    public string align = "center";
    public string animation = "fade";
    public string font = "";
    public string advance = "auto"; // "auto" or "click"
    
    public FloatingTextPosition GetPositionPreset()
    {
        if (string.IsNullOrEmpty(position)) return FloatingTextPosition.Center;

        // 커스텀 위치 형식 감지: "{x,y}"
        if (position.StartsWith("{") && position.EndsWith("}"))
        {
            return FloatingTextPosition.Custom;
        }

        switch (position.ToLower())
        {
            case "top": return FloatingTextPosition.Top;
            case "center": return FloatingTextPosition.Center;
            case "bottom": return FloatingTextPosition.Bottom;
            default: return FloatingTextPosition.Center;
        }
    }

    public Vector2 GetCustomPosition()
    {
        // 형식: "{0.35,0.78}" -> Vector2(0.35, 0.78)
        if (string.IsNullOrEmpty(position)) return new Vector2(0.5f, 0.5f);

        if (position.StartsWith("{") && position.EndsWith("}"))
        {
            string inner = position.Substring(1, position.Length - 2); // 중괄호 제거
            string[] parts = inner.Split(',');
            if (parts.Length == 2)
            {
                if (float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                {
                    return new Vector2(x, y);
                }
            }
        }

        return new Vector2(0.5f, 0.5f);
    }
    
    public FloatingTextAnimation GetAnimationType()
    {
        switch (animation?.ToLower())
        {
            case "fade": return FloatingTextAnimation.Fade;
            case "typing": return FloatingTextAnimation.Typing;
            case "slide_up": return FloatingTextAnimation.SlideUp;
            case "slide_down": return FloatingTextAnimation.SlideDown;
            case "slide_left": return FloatingTextAnimation.SlideLeft;
            case "slide_right": return FloatingTextAnimation.SlideRight;
            default: return FloatingTextAnimation.Fade;
        }
    }
    
    public TextAnchor GetTextAlignment()
    {
        switch (align?.ToLower())
        {
            case "left": return TextAnchor.MiddleLeft;
            case "center": return TextAnchor.MiddleCenter;
            case "right": return TextAnchor.MiddleRight;
            default: return TextAnchor.MiddleCenter;
        }
    }

    public FloatingTextAdvanceMode GetAdvanceMode()
    {
        switch (advance?.ToLower())
        {
            case "click": return FloatingTextAdvanceMode.WaitForClick;
            case "auto":
            default: return FloatingTextAdvanceMode.Auto;
        }
    }
}