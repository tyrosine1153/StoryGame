using UnityEngine;

namespace UI
{
    public class InGameDebugPanel : MonoBehaviour
    {
        [SerializeField] private StoryUI storyUI;
    
        protected StoryRunner _runner;
        protected int _currentSaveSlot = 0; // 현재 선택된 세이브 슬롯

        /// <summary>
        /// 지정된 챕터를 시작합니다 (테스트용 public 메서드).
        /// </summary>
        /// <param name="chapterId">시작할 챕터 ID</param>
        public void StartChapter(string chapterId)
        {
            var state = new GameState();
            var repo = new JsonStoryRepository();
            var evaluator = new SimpleExpressionEvaluator();
            _runner = new StoryRunner(state, repo, evaluator);

            storyUI.Initialize(_runner, state, evaluator);
            _runner.StartChapter(chapterId);
        }

        /// <summary>
        /// 저장된 데이터로부터 스토리를 복원합니다 (테스트용 public 메서드).
        /// </summary>
        /// <param name="saveData">복원할 저장 데이터</param>
        public void LoadFromSaveData(SaveData saveData)
        {
            var state = new GameState();
            var repo = new JsonStoryRepository();
            var evaluator = new SimpleExpressionEvaluator();
            _runner = new StoryRunner(state, repo, evaluator);

            storyUI.Initialize(_runner, state, evaluator);
            _runner.LoadFromSaveData(saveData);
        }
        
        /// <summary>
        /// Save 버튼 클릭 핸들러
        /// </summary>
        public void OnSaveClicked()
        {
            if (_runner == null) return;

            try
            {
                var saveData = _runner.CreateSaveData();
                SaveManager.SaveToSlot(_currentSaveSlot, saveData);
                // UpdateSlotInfo();
                Debug.Log($"Game saved to slot {_currentSaveSlot}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to save: {ex.Message}");
            }
        }

        /// <summary>
        /// Load 버튼 클릭 핸들러
        /// </summary>
        public void OnLoadClicked()
        {
            if (_runner == null) return;

            try
            {
                var saveData = SaveManager.LoadFromSlot(_currentSaveSlot);
                LoadFromSaveData(saveData);
                Debug.Log($"Game loaded from slot {_currentSaveSlot}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to load: {ex.Message}");
            }
        }
    }
}