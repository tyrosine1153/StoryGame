using NUnit.Framework;
using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// SaveManager 단위 테스트
/// Week 1.1 - SaveManager 단위 테스트 작성
/// </summary>
[TestFixture]
public class SaveManagerTests
{
    [SetUp]
    public void SetUp()
    {
        // 테스트 전 모든 저장 파일 삭제
        SaveManager.DeleteAllSaves();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트 후 정리
        SaveManager.DeleteAllSaves();
    }
    
    // 테스트 1.1.1: SaveToSlot 기능 검증 - 유효한 데이터 저장
    [Test]
    public void SaveToSlot_WithValidData_ShouldCreateSaveFile()
    {
        // Arrange
        var state = new GameState();
        state.SessionVars.Set("health", VarValue.From(100));
        state.PersistentVars.Set("gold", VarValue.From(50));
        
        var saveData = new SaveData("CH1", 5, state);
        int slotIndex = 0;
        
        // Act
        SaveManager.SaveToSlot(slotIndex, saveData);
        
        // Assert
        Assert.IsFalse(SaveManager.IsSlotEmpty(slotIndex), "Save slot should not be empty after saving");
    }
    
    // 테스트 1.1.2: SaveToSlot 기능 검증 - 슬롯 범위 검증
    [Test]
    public void SaveToSlot_WithInvalidSlotIndex_ShouldThrowException()
    {
        // Arrange
        var state = new GameState();
        var saveData = new SaveData("CH1", 1, state);
        
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.SaveToSlot(-1, saveData));
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.SaveToSlot(10, saveData));
    }
    
    // 테스트 1.1.3: SaveToSlot 기능 검증 - null 데이터 검증
    [Test]
    public void SaveToSlot_WithNullData_ShouldThrowException()
    {
        // Arrange
        int slotIndex = 0;
        SaveData nullData = null;
        
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => SaveManager.SaveToSlot(slotIndex, nullData));
    }
    
    // 테스트 1.1.4: SaveToSlot 기능 검증 - 잘못된 SaveData 검증
    [Test]
    public void SaveToSlot_WithInvalidSaveData_ShouldThrowException()
    {
        // Arrange
        int slotIndex = 0;
        var invalidData = new SaveData(); // chapterId가 null인 상태

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => SaveManager.SaveToSlot(slotIndex, invalidData));
    }

    // 테스트 1.1.5: LoadFromSlot 기능 검증 - 유효한 저장 파일 로드
    [Test]
    public void LoadFromSlot_WithValidSaveFile_ShouldReturnSaveData()
    {
        // Arrange
        var state = new GameState();
        state.SessionVars.Set("health", VarValue.From(100));
        state.SessionVars.Set("mana", VarValue.From(50));
        state.PersistentVars.Set("gold", VarValue.From(200));
        state.PersistentVars.Set("level", VarValue.From(5));

        var originalData = new SaveData("CH2", 10, state);
        int slotIndex = 1;

        SaveManager.SaveToSlot(slotIndex, originalData);

        // Act
        var loadedData = SaveManager.LoadFromSlot(slotIndex);

        // Assert
        Assert.IsNotNull(loadedData, "Loaded data should not be null");
        Assert.AreEqual(originalData.chapterId, loadedData.chapterId, "Chapter ID should match");
        Assert.AreEqual(originalData.currentNodeId, loadedData.currentNodeId, "Current node ID should match");

        // Verify session variables
        Assert.AreEqual(100, loadedData.sessionVars["health"].IntValue, "Session health should match");
        Assert.AreEqual(50, loadedData.sessionVars["mana"].IntValue, "Session mana should match");

        // Verify persistent variables
        Assert.AreEqual(200, loadedData.persistentVars["gold"].IntValue, "Persistent gold should match");
        Assert.AreEqual(5, loadedData.persistentVars["level"].IntValue, "Persistent level should match");
    }

    // 테스트 1.1.6: LoadFromSlot 기능 검증 - 슬롯 범위 검증
    [Test]
    public void LoadFromSlot_WithInvalidSlotIndex_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.LoadFromSlot(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.LoadFromSlot(10));
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.LoadFromSlot(100));
    }

    // 테스트 1.1.7: LoadFromSlot 기능 검증 - 빈 슬롯에서 로드
    [Test]
    public void LoadFromSlot_FromEmptySlot_ShouldThrowFileNotFoundException()
    {
        // Arrange
        int emptySlotIndex = 5;

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => SaveManager.LoadFromSlot(emptySlotIndex));
    }

    // 테스트 1.1.8: LoadFromSlot 기능 검증 - 손상된 JSON 파일
    [Test]
    public void LoadFromSlot_WithCorruptedJson_ShouldThrowInvalidOperationException()
    {
        // Arrange
        int slotIndex = 3;
        var savePath = Path.Combine(Application.persistentDataPath, $"save{slotIndex}.json");

        // Create corrupted JSON file
        var corruptedJson = "{ this is not valid json }";
        File.WriteAllText(savePath, corruptedJson);

        // Expect error log from SaveManager
        LogAssert.Expect(LogType.Error, new Regex($"Failed to parse save file in slot {slotIndex}"));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => SaveManager.LoadFromSlot(slotIndex));
    }

    // 테스트 1.1.9: LoadFromSlot 기능 검증 - 유효하지 않은 SaveData
    [Test]
    public void LoadFromSlot_WithInvalidSaveData_ShouldThrowInvalidOperationException()
    {
        // Arrange
        int slotIndex = 4;
        var savePath = Path.Combine(Application.persistentDataPath, $"save{slotIndex}.json");

        // Create JSON with invalid SaveData (missing chapterId)
        var invalidJson = @"{
            ""version"": 1,
            ""chapterId"": """",
            ""currentNodeId"": 0,
            ""timestamp"": ""2025-10-22T00:00:00Z"",
            ""sessionVars"": {},
            ""persistentVars"": {}
        }";
        File.WriteAllText(savePath, invalidJson);

        // Expect error log from SaveManager
        LogAssert.Expect(LogType.Error, new Regex($"Failed to load game from slot {slotIndex}"));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => SaveManager.LoadFromSlot(slotIndex));
    }

    // 테스트 1.1.10: DeleteSlot 기능 검증 - 유효한 슬롯 삭제
    [Test]
    public void DeleteSlot_WithValidSlot_ShouldDeleteSaveFile()
    {
        // Arrange
        var state = new GameState();
        state.SessionVars.Set("health", VarValue.From(100));
        var saveData = new SaveData("CH1", 5, state);
        int slotIndex = 2;

        SaveManager.SaveToSlot(slotIndex, saveData);
        Assert.IsFalse(SaveManager.IsSlotEmpty(slotIndex), "Slot should not be empty before deletion");

        // Act
        SaveManager.DeleteSlot(slotIndex);

        // Assert
        Assert.IsTrue(SaveManager.IsSlotEmpty(slotIndex), "Slot should be empty after deletion");
    }

    // 테스트 1.1.11: DeleteSlot 기능 검증 - 이미 빈 슬롯 삭제 (에러 없이 처리)
    [Test]
    public void DeleteSlot_OnEmptySlot_ShouldNotThrowException()
    {
        // Arrange
        int emptySlotIndex = 7;
        Assert.IsTrue(SaveManager.IsSlotEmpty(emptySlotIndex), "Slot should be empty initially");

        // Act & Assert - Should not throw any exception
        Assert.DoesNotThrow(() => SaveManager.DeleteSlot(emptySlotIndex));
    }

    // 테스트 1.1.12: DeleteSlot 기능 검증 - 슬롯 범위 검증
    [Test]
    public void DeleteSlot_WithInvalidSlotIndex_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.DeleteSlot(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.DeleteSlot(10));
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveManager.DeleteSlot(999));
    }

    // 테스트 1.1.13: DeleteSlot 기능 검증 - 다중 슬롯 독립성
    [Test]
    public void DeleteSlot_ShouldOnlyDeleteSpecifiedSlot()
    {
        // Arrange
        var state1 = new GameState();
        state1.SessionVars.Set("slot", VarValue.From(0));
        var saveData1 = new SaveData("CH1", 1, state1);

        var state2 = new GameState();
        state2.SessionVars.Set("slot", VarValue.From(1));
        var saveData2 = new SaveData("CH2", 2, state2);

        var state3 = new GameState();
        state3.SessionVars.Set("slot", VarValue.From(2));
        var saveData3 = new SaveData("CH3", 3, state3);

        SaveManager.SaveToSlot(0, saveData1);
        SaveManager.SaveToSlot(1, saveData2);
        SaveManager.SaveToSlot(2, saveData3);

        // Act - Delete only slot 1
        SaveManager.DeleteSlot(1);

        // Assert
        Assert.IsFalse(SaveManager.IsSlotEmpty(0), "Slot 0 should still exist");
        Assert.IsTrue(SaveManager.IsSlotEmpty(1), "Slot 1 should be deleted");
        Assert.IsFalse(SaveManager.IsSlotEmpty(2), "Slot 2 should still exist");

        // Verify data integrity of remaining slots
        var loadedData0 = SaveManager.LoadFromSlot(0);
        var loadedData2 = SaveManager.LoadFromSlot(2);

        Assert.AreEqual("CH1", loadedData0.chapterId, "Slot 0 data should remain intact");
        Assert.AreEqual("CH3", loadedData2.chapterId, "Slot 2 data should remain intact");
    }

    // 테스트 1.1.14: GetAllSaveSlots 기능 검증 - 모든 슬롯 비어있을 때
    [Test]
    public void GetAllSaveSlots_WhenAllEmpty_ShouldReturnEmptySlots()
    {
        // Act
        var slots = SaveManager.GetAllSaveSlots();

        // Assert
        Assert.IsNotNull(slots, "Slots array should not be null");
        Assert.AreEqual(10, slots.Length, "Should return 10 slots");

        for (int i = 0; i < slots.Length; i++)
        {
            Assert.IsNotNull(slots[i], $"Slot {i} should not be null");
            Assert.AreEqual(i, slots[i].slotIndex, $"Slot index should be {i}");
            Assert.IsTrue(slots[i].isEmpty, $"Slot {i} should be marked as empty");
        }
    }

    // 테스트 1.1.15: GetAllSaveSlots 기능 검증 - 일부 슬롯에 데이터 있을 때
    [Test]
    public void GetAllSaveSlots_WithSomeData_ShouldReturnMixedSlots()
    {
        // Arrange
        var state1 = new GameState();
        state1.SessionVars.Set("test", VarValue.From(1));
        var saveData1 = new SaveData("CH1", 10, state1);

        var state3 = new GameState();
        state3.SessionVars.Set("test", VarValue.From(3));
        var saveData3 = new SaveData("CH3", 30, state3);

        var state7 = new GameState();
        state7.SessionVars.Set("test", VarValue.From(7));
        var saveData7 = new SaveData("CH7", 70, state7);

        SaveManager.SaveToSlot(1, saveData1);
        SaveManager.SaveToSlot(3, saveData3);
        SaveManager.SaveToSlot(7, saveData7);

        // Act
        var slots = SaveManager.GetAllSaveSlots();

        // Assert
        Assert.AreEqual(10, slots.Length, "Should return 10 slots");

        // Check non-empty slots
        Assert.IsFalse(slots[1].isEmpty, "Slot 1 should not be empty");
        Assert.AreEqual("CH1", slots[1].chapterId, "Slot 1 should have CH1");
        Assert.IsNotNull(slots[1].timestamp, "Slot 1 should have timestamp");

        Assert.IsFalse(slots[3].isEmpty, "Slot 3 should not be empty");
        Assert.AreEqual("CH3", slots[3].chapterId, "Slot 3 should have CH3");

        Assert.IsFalse(slots[7].isEmpty, "Slot 7 should not be empty");
        Assert.AreEqual("CH7", slots[7].chapterId, "Slot 7 should have CH7");

        // Check empty slots
        for (int i = 0; i < 10; i++)
        {
            if (i != 1 && i != 3 && i != 7)
            {
                Assert.IsTrue(slots[i].isEmpty, $"Slot {i} should be empty");
            }
        }
    }

    // 테스트 1.1.16: GetAllSaveSlots 기능 검증 - 모든 슬롯에 데이터 있을 때
    [Test]
    public void GetAllSaveSlots_WhenAllFull_ShouldReturnAllNonEmptySlots()
    {
        // Arrange - Fill all 10 slots
        for (int i = 0; i < 10; i++)
        {
            var state = new GameState();
            state.SessionVars.Set("slotNumber", VarValue.From(i));
            var saveData = new SaveData($"CH{i}", i * 10, state);
            SaveManager.SaveToSlot(i, saveData);
        }

        // Act
        var slots = SaveManager.GetAllSaveSlots();

        // Assert
        Assert.AreEqual(10, slots.Length, "Should return 10 slots");

        for (int i = 0; i < 10; i++)
        {
            Assert.IsFalse(slots[i].isEmpty, $"Slot {i} should not be empty");
            Assert.AreEqual(i, slots[i].slotIndex, $"Slot {i} index should match");
            Assert.AreEqual($"CH{i}", slots[i].chapterId, $"Slot {i} should have correct chapter ID");
            Assert.IsNotNull(slots[i].timestamp, $"Slot {i} should have timestamp");
        }
    }

    // 테스트 1.1.17: GetAllSaveSlots 기능 검증 - 손상된 파일 처리
    [Test]
    public void GetAllSaveSlots_WithCorruptedFile_ShouldMarkAsEmpty()
    {
        // Arrange
        var state = new GameState();
        var saveData = new SaveData("CH1", 5, state);
        SaveManager.SaveToSlot(2, saveData);

        // Create corrupted file in slot 5
        var corruptedPath = Path.Combine(Application.persistentDataPath, "save5.json");
        File.WriteAllText(corruptedPath, "{ invalid json content }");

        // Act
        var slots = SaveManager.GetAllSaveSlots();

        // Assert
        Assert.AreEqual(10, slots.Length, "Should return 10 slots");
        Assert.IsFalse(slots[2].isEmpty, "Slot 2 should have valid data");
        Assert.IsTrue(slots[5].isEmpty, "Slot 5 should be marked as empty due to corruption");

        // Verify other slots are correctly reported as empty
        for (int i = 0; i < 10; i++)
        {
            if (i != 2 && i != 5)
            {
                Assert.IsTrue(slots[i].isEmpty, $"Slot {i} should be empty");
            }
        }
    }

    // 테스트 1.1.18: 파일 손상 시나리오 - 빈 파일
    [Test]
    public void LoadFromSlot_WithEmptyFile_ShouldThrowInvalidOperationException()
    {
        // Arrange
        int slotIndex = 6;
        var savePath = Path.Combine(Application.persistentDataPath, $"save{slotIndex}.json");
        File.WriteAllText(savePath, "");

        // Expect error log from SaveManager (empty file deserializes to null, triggering validation error)
        LogAssert.Expect(LogType.Error, new Regex($"Failed to load game from slot {slotIndex}"));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => SaveManager.LoadFromSlot(slotIndex));
    }

    // 테스트 1.1.19: 파일 손상 시나리오 - 불완전한 JSON
    [Test]
    public void LoadFromSlot_WithIncompleteJson_ShouldThrowInvalidOperationException()
    {
        // Arrange
        int slotIndex = 7;
        var savePath = Path.Combine(Application.persistentDataPath, $"save{slotIndex}.json");

        // JSON that's incomplete (missing closing braces)
        var incompleteJson = @"{
            ""version"": 1,
            ""chapterId"": ""CH1"",
            ""currentNodeId"": 5,
            ""timestamp"": ""2025-10-22T00:00:00Z"",
            ""sessionVars"": {";
        File.WriteAllText(savePath, incompleteJson);

        // Expect error log from SaveManager
        LogAssert.Expect(LogType.Error, new Regex($"Failed to parse save file in slot {slotIndex}"));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => SaveManager.LoadFromSlot(slotIndex));
    }

    // 테스트 1.1.20: 파일 손상 시나리오 - 타입 불일치
    [Test]
    public void LoadFromSlot_WithTypeMismatch_ShouldThrowInvalidOperationException()
    {
        // Arrange
        int slotIndex = 8;
        var savePath = Path.Combine(Application.persistentDataPath, $"save{slotIndex}.json");

        // JSON with type mismatches (currentNodeId as string instead of int)
        var typeMismatchJson = @"{
            ""version"": 1,
            ""chapterId"": ""CH1"",
            ""currentNodeId"": ""not_a_number"",
            ""timestamp"": ""2025-10-22T00:00:00Z"",
            ""sessionVars"": {},
            ""persistentVars"": {}
        }";
        File.WriteAllText(savePath, typeMismatchJson);

        // Expect error log from SaveManager
        LogAssert.Expect(LogType.Error, new Regex($"Failed to parse save file in slot {slotIndex}"));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => SaveManager.LoadFromSlot(slotIndex));
    }

    // 테스트 1.1.21: 파일 손상 시나리오 - 누락된 필수 필드 (int 필드는 기본값 0으로 처리됨)
    [Test]
    public void LoadFromSlot_WithMissingIntField_ShouldUseDefaultValue()
    {
        // Arrange
        int slotIndex = 9;
        var savePath = Path.Combine(Application.persistentDataPath, $"save{slotIndex}.json");

        // JSON missing currentNodeId field - JSON deserialization assigns default value 0
        var missingFieldJson = @"{
            ""version"": 1,
            ""chapterId"": ""CH1"",
            ""timestamp"": ""2025-10-22T00:00:00Z"",
            ""sessionVars"": {},
            ""persistentVars"": {}
        }";
        File.WriteAllText(savePath, missingFieldJson);

        // Act - Should load successfully with default value for missing int field
        var loadedData = SaveManager.LoadFromSlot(slotIndex);

        // Assert - Missing int field defaults to 0
        Assert.IsNotNull(loadedData, "Should load successfully");
        Assert.AreEqual("CH1", loadedData.chapterId, "ChapterId should be loaded correctly");
        Assert.AreEqual(0, loadedData.currentNodeId, "Missing currentNodeId should default to 0");
    }

    // 테스트 1.1.22: 파일 손상 시나리오 - 저장/로드 사이클 후 데이터 무결성
    [Test]
    public void SaveAndLoad_MultipleTimes_ShouldMaintainDataIntegrity()
    {
        // Arrange
        int slotIndex = 0;
        var originalState = new GameState();
        originalState.SessionVars.Set("health", VarValue.From(100));
        originalState.SessionVars.Set("mana", VarValue.From(50));
        originalState.SessionVars.Set("name", VarValue.From("Hero"));
        originalState.SessionVars.Set("critical", VarValue.From(true));
        originalState.PersistentVars.Set("gold", VarValue.From(1500));
        originalState.PersistentVars.Set("level", VarValue.From(10));
        originalState.PersistentVars.Set("completion", VarValue.From(0.75f));

        var originalData = new SaveData("CH5", 123, originalState);

        // Act - Save and load multiple times
        for (int i = 0; i < 5; i++)
        {
            SaveManager.SaveToSlot(slotIndex, originalData);
            var loadedData = SaveManager.LoadFromSlot(slotIndex);

            // Assert - Verify all data types are preserved
            Assert.AreEqual("CH5", loadedData.chapterId, $"Iteration {i}: Chapter ID should match");
            Assert.AreEqual(123, loadedData.currentNodeId, $"Iteration {i}: Node ID should match");

            // Session vars
            Assert.AreEqual(100, loadedData.sessionVars["health"].IntValue, $"Iteration {i}: health");
            Assert.AreEqual(50, loadedData.sessionVars["mana"].IntValue, $"Iteration {i}: mana");
            Assert.AreEqual("Hero", loadedData.sessionVars["name"].StringValue, $"Iteration {i}: name");
            Assert.AreEqual(true, loadedData.sessionVars["critical"].BoolValue, $"Iteration {i}: critical");

            // Persistent vars
            Assert.AreEqual(1500, loadedData.persistentVars["gold"].IntValue, $"Iteration {i}: gold");
            Assert.AreEqual(10, loadedData.persistentVars["level"].IntValue, $"Iteration {i}: level");
            Assert.AreEqual(0.75f, loadedData.persistentVars["completion"].FloatValue, 0.001f, $"Iteration {i}: completion");
        }
    }
}
