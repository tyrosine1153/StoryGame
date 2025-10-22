using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// 게임 세이브/로드 관리 클래스
/// 여러 슬롯에 데이터를 저장하고 불러오는 기능 제공
/// </summary>
public class SaveManager
{
    private const int MaxSaveSlots = 10;
    private const string SaveFilePrefix = "save";
    private const string SaveFileExtension = ".json";

    private static string SaveDirectory => Application.persistentDataPath;

    /// <summary>
    /// 세이브 슬롯 정보
    /// </summary>
    [Serializable]
    public class SaveSlotInfo
    {
        public int slotIndex;
        public string chapterId;
        public string timestamp;
        public bool isEmpty;

        public SaveSlotInfo(int index)
        {
            slotIndex = index;
            isEmpty = true;
        }

        public SaveSlotInfo(int index, SaveData data)
        {
            slotIndex = index;
            chapterId = data.chapterId;
            timestamp = data.timestamp;
            isEmpty = false;
        }
    }

    /// <summary>
    /// 지정된 슬롯에 게임 데이터를 저장합니다.
    /// </summary>
    /// <param name="slotIndex">저장할 슬롯 번호 (0-9)</param>
    /// <param name="data">저장할 세이브 데이터</param>
    /// <exception cref="ArgumentOutOfRangeException">슬롯 번호가 유효 범위를 벗어날 때</exception>
    /// <exception cref="ArgumentNullException">데이터가 null일 때</exception>
    /// <exception cref="InvalidOperationException">저장 실패 시</exception>
    public static void SaveToSlot(int slotIndex, SaveData data)
    {
        if (slotIndex < 0 || slotIndex >= MaxSaveSlots)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex),
                $"Save slot index must be between 0 and {MaxSaveSlots - 1}");
        }

        if (data == null)
        {
            throw new ArgumentNullException(nameof(data), "Save data cannot be null");
        }

        if (!data.IsValid())
        {
            throw new InvalidOperationException("Save data is invalid");
        }

        try
        {
            var path = GetSaveFilePath(slotIndex);
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);

            // 디렉토리가 없으면 생성
            var directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, json);
            Debug.Log($"Game saved to slot {slotIndex}: {path}\n{data}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to save game to slot {slotIndex}: {ex.Message}");
            throw new InvalidOperationException($"Failed to save to slot {slotIndex}", ex);
        }
    }

    /// <summary>
    /// 지정된 슬롯에서 게임 데이터를 불러옵니다.
    /// </summary>
    /// <param name="slotIndex">불러올 슬롯 번호 (0-9)</param>
    /// <returns>불러온 세이브 데이터</returns>
    /// <exception cref="ArgumentOutOfRangeException">슬롯 번호가 유효 범위를 벗어날 때</exception>
    /// <exception cref="FileNotFoundException">세이브 파일이 없을 때</exception>
    /// <exception cref="InvalidOperationException">로드 실패 시</exception>
    public static SaveData LoadFromSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSaveSlots)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex),
                $"Save slot index must be between 0 and {MaxSaveSlots - 1}");
        }

        var path = GetSaveFilePath(slotIndex);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"No save file found in slot {slotIndex}");
        }

        try
        {
            var json = File.ReadAllText(path);
            var data = JsonConvert.DeserializeObject<SaveData>(json);

            if (data == null || !data.IsValid())
            {
                throw new InvalidOperationException($"Save data in slot {slotIndex} is corrupted or invalid");
            }

            Debug.Log($"Game loaded from slot {slotIndex}: {data}");
            return data;
        }
        catch (JsonException ex)
        {
            Debug.LogError($"Failed to parse save file in slot {slotIndex}: {ex.Message}");
            throw new InvalidOperationException($"Save file in slot {slotIndex} is corrupted", ex);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load game from slot {slotIndex}: {ex.Message}");
            throw new InvalidOperationException($"Failed to load from slot {slotIndex}", ex);
        }
    }

    /// <summary>
    /// 지정된 슬롯의 세이브 데이터를 삭제합니다.
    /// </summary>
    /// <param name="slotIndex">삭제할 슬롯 번호 (0-9)</param>
    /// <exception cref="ArgumentOutOfRangeException">슬롯 번호가 유효 범위를 벗어날 때</exception>
    public static void DeleteSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSaveSlots)
        {
            throw new ArgumentOutOfRangeException(nameof(slotIndex),
                $"Save slot index must be between 0 and {MaxSaveSlots - 1}");
        }

        var path = GetSaveFilePath(slotIndex);

        if (File.Exists(path))
        {
            try
            {
                File.Delete(path);
                Debug.Log($"Save slot {slotIndex} deleted");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to delete save slot {slotIndex}: {ex.Message}");
                throw new InvalidOperationException($"Failed to delete slot {slotIndex}", ex);
            }
        }
    }

    /// <summary>
    /// 모든 세이브 슬롯의 정보를 가져옵니다.
    /// </summary>
    /// <returns>세이브 슬롯 정보 배열 (빈 슬롯 포함)</returns>
    public static SaveSlotInfo[] GetAllSaveSlots()
    {
        var slots = new SaveSlotInfo[MaxSaveSlots];

        for (int i = 0; i < MaxSaveSlots; i++)
        {
            var path = GetSaveFilePath(i);

            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var data = JsonConvert.DeserializeObject<SaveData>(json);

                    if (data != null && data.IsValid())
                    {
                        slots[i] = new SaveSlotInfo(i, data);
                    }
                    else
                    {
                        slots[i] = new SaveSlotInfo(i);
                        Debug.LogWarning($"Slot {i} contains invalid data");
                    }
                }
                catch (Exception ex)
                {
                    slots[i] = new SaveSlotInfo(i);
                    Debug.LogWarning($"Failed to read slot {i}: {ex.Message}");
                }
            }
            else
            {
                slots[i] = new SaveSlotInfo(i);
            }
        }

        return slots;
    }

    /// <summary>
    /// 지정된 슬롯이 비어있는지 확인합니다.
    /// </summary>
    /// <param name="slotIndex">확인할 슬롯 번호 (0-9)</param>
    /// <returns>비어있으면 true, 아니면 false</returns>
    public static bool IsSlotEmpty(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= MaxSaveSlots)
        {
            return true;
        }

        return !File.Exists(GetSaveFilePath(slotIndex));
    }

    /// <summary>
    /// 슬롯 번호에 해당하는 파일 경로를 반환합니다.
    /// </summary>
    private static string GetSaveFilePath(int slotIndex)
    {
        return Path.Combine(SaveDirectory, $"{SaveFilePrefix}{slotIndex}{SaveFileExtension}");
    }

    /// <summary>
    /// 모든 세이브 파일을 삭제합니다 (디버깅용).
    /// </summary>
    public static void DeleteAllSaves()
    {
        int deleted = 0;
        for (int i = 0; i < MaxSaveSlots; i++)
        {
            var path = GetSaveFilePath(i);
            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                    deleted++;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Failed to delete slot {i}: {ex.Message}");
                }
            }
        }
        Debug.Log($"Deleted {deleted} save file(s)");
    }
}