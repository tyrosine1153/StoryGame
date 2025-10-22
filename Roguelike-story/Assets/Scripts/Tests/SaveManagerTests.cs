using NUnit.Framework;
using System;
using System.IO;
using UnityEngine;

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
}
