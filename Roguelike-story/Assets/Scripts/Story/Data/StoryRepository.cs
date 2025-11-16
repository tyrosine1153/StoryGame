using UnityEngine;
using System.IO;
using System;

/// <summary>
/// JSON 파일에서 스토리 챕터를 로드하는 Repository 구현
/// </summary>
public class JsonStoryRepository : IStoryRepository
{
    /// <summary>
    /// 지정된 챕터 ID의 스토리 그래프를 로드합니다.
    /// </summary>
    /// <param name="chapterId">로드할 챕터 ID (예: "CH1")</param>
    /// <returns>로드된 StoryGraph</returns>
    /// <exception cref="FileNotFoundException">파일이 존재하지 않을 때</exception>
    /// <exception cref="InvalidOperationException">JSON 파싱 실패 시</exception>
    public StoryGraph LoadChapter(string chapterId)
    {
        try
        {
            var path = Path.Combine(Application.streamingAssetsPath, "Story", $"{chapterId}.json");

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Story chapter file not found: {path}");
            }

            var json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidOperationException($"Story chapter file is empty: {path}");
            }

            var graph = StoryGraphJson.FromJson(json);

            if (graph == null)
            {
                throw new InvalidOperationException($"Failed to deserialize story chapter: {chapterId}");
            }

            Debug.Log($"Successfully loaded story chapter '{chapterId}' from {path}");
            return graph;
        }
        catch (FileNotFoundException ex)
        {
            Debug.LogError($"Story file not found for chapter '{chapterId}': {ex.Message}");
            throw;
        }
        catch (IOException ex)
        {
            Debug.LogError($"IO error loading chapter '{chapterId}': {ex.Message}");
            throw new InvalidOperationException($"Failed to load chapter '{chapterId}' due to IO error", ex);
        }
        catch (Newtonsoft.Json.JsonException ex)
        {
            Debug.LogError($"JSON parsing error for chapter '{chapterId}': {ex.Message}");
            throw new InvalidOperationException($"Failed to parse chapter '{chapterId}' JSON", ex);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Unexpected error loading chapter '{chapterId}': {ex.Message}");
            throw;
        }
    }
}

/// <summary>
/// ScriptableObject에서 스토리 챕터를 로드하는 Repository 구현
/// </summary>
public class SOStoryRepository : IStoryRepository
{
    /// <summary>
    /// 지정된 챕터 ID의 스토리 그래프를 로드합니다.
    /// </summary>
    /// <param name="chapterId">로드할 챕터 ID (예: "CH1")</param>
    /// <returns>로드된 StoryGraph</returns>
    /// <exception cref="InvalidOperationException">ScriptableObject를 찾을 수 없거나 변환 실패 시</exception>
    public StoryGraph LoadChapter(string chapterId)
    {
        try
        {
            var resourcePath = $"Story/{chapterId}";
            var so = Resources.Load<StoryGraphSO>(resourcePath);

            if (!so)
            {
                throw new InvalidOperationException($"StoryChapterSO not found at Resources/{resourcePath}");
            }

            var graph = so.ToGraph();

            if (graph == null)
            {
                throw new InvalidOperationException($"Failed to convert StoryChapterSO to graph for chapter '{chapterId}'");
            }

            Debug.Log($"Successfully loaded story chapter '{chapterId}' from ScriptableObject");
            return graph;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error loading ScriptableObject chapter '{chapterId}': {ex.Message}");
            throw;
        }
    }
}