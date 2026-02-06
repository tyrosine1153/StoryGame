using System.Collections.Generic;
using UnityEngine;

public class SpriteCache
{
    private readonly Dictionary<string, Sprite> _cache = new();

    public Sprite Load(string resourcePath)
    {
        if (string.IsNullOrEmpty(resourcePath)) return null;

        if (_cache.TryGetValue(resourcePath, out var cached))
            return cached;

        var sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite)
            _cache[resourcePath] = sprite;
        else
            Debug.LogWarning($"Sprite not found: {resourcePath}");

        return sprite;
    }

    public Sprite LoadPortrait(string key)
        => Load($"Portraits/{key}");

    public Sprite LoadBackground(string key)
        => Load($"Backgrounds/{key}");

    public Sprite LoadInlineImage(string key)
        => Load($"InlineImages/{key}");

    public void Clear() => _cache.Clear();
}
