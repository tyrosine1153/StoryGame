# InGameTest Scene Setup Guide

## Scene Overview
InGameTest 씬은 스토리 시스템의 모든 기능을 테스트할 수 있는 환경을 제공합니다.

## Setup Instructions

### 1. Scene Hierarchy

```
InGameTest
├── Canvas (Canvas, CanvasScaler, GraphicRaycaster)
│   ├── TestControlPanel (왼쪽 패널 - 테스트 컨트롤)
│   │   ├── TitleText (TextMeshPro)
│   │   ├── ChapterGroup
│   │   │   ├── ChapterLabel
│   │   │   ├── ChapterIdInput (TMP_InputField)
│   │   │   ├── StartChapterButton (Button)
│   │   │   └── ResetButton (Button)
│   │   ├── SaveLoadGroup
│   │   │   ├── SaveLoadLabel
│   │   │   ├── SlotInput (TMP_InputField)
│   │   │   ├── SaveButton (Button)
│   │   │   ├── LoadButton (Button)
│   │   │   ├── DeleteButton (Button)
│   │   │   └── SaveStatusText (TextMeshPro)
│   │   ├── VariableGroup
│   │   │   ├── SessionVarsLabel
│   │   │   ├── SessionVarsText (TextMeshPro)
│   │   │   ├── PersistentVarsLabel
│   │   │   ├── PersistentVarsText (TextMeshPro)
│   │   │   ├── RefreshButton (Button)
│   │   │   └── AutoRefreshToggle (Toggle)
│   │   └── DebugInfoText (TextMeshPro)
│   └── StoryDisplayPanel (오른쪽 패널 - StoryUI 표시)
│       └── StoryUI GameObject (기존 StoryUI 프리팹 또는 설정)
├── EventSystem
└── TestController (GameObject with StoryTestController component)

```

### 2. Component Configuration

#### Canvas Settings
- Render Mode: Screen Space - Overlay
- Canvas Scaler:
  - UI Scale Mode: Scale With Screen Size
  - Reference Resolution: 1920 x 1080
  - Match: 0.5

#### TestControlPanel (RectTransform)
- Anchor: Left
- Pivot: (0, 0.5)
- Position: (0, 0)
- Size: (500, 1080)
- Background Color: Semi-transparent (0.2, 0.2, 0.2, 0.9)

#### StoryDisplayPanel (RectTransform)
- Anchor: Stretch (right side)
- Anchor Min: (0.26, 0)
- Anchor Max: (1, 1)
- Offset Min: (0, 0)
- Offset Max: (0, 0)

### 3. StoryTestController Field Assignment

Inspector에서 다음 필드들을 할당:

- **Story System**
  - Story UI: StoryDisplayPanel 하위의 StoryUI GameObject

- **Test Controls**
  - Chapter Id Input: ChapterIdInput
  - Start Chapter Button: StartChapterButton
  - Reset Button: ResetButton

- **Save/Load Controls**
  - Save Slot Input: SlotInput
  - Save Button: SaveButton
  - Load Button: LoadButton
  - Delete Button: DeleteButton
  - Save Status Text: SaveStatusText

- **Variable Inspector**
  - Session Vars Text: SessionVarsText
  - Persistent Vars Text: PersistentVarsText
  - Refresh Vars Button: RefreshButton

- **Debug Info**
  - Debug Info Text: DebugInfoText
  - Auto Refresh Toggle: AutoRefreshToggle

### 4. Quick Setup using Unity Editor

1. **메뉴에서 실행**: Window → UI Toolkit → UI Builder (선택사항)
2. **또는 수동으로**:
   - Hierarchy에서 우클릭 → UI → Canvas
   - Canvas 하위에 Panel, Button, InputField, Text (TextMeshPro) 추가
   - 위 구조대로 배치

### 5. Testing Workflow

1. Play 버튼 클릭
2. Chapter ID 입력 (기본값: "CH1")
3. "Start Chapter" 버튼 클릭
4. StoryUI에서 스토리 진행
5. 중간에 Save 버튼으로 저장 (슬롯 0-9)
6. Load 버튼으로 저장된 상태 복원
7. Variable Inspector에서 실시간 변수 확인
8. Auto Refresh 토글 ON 시 매 프레임 변수 업데이트

### 6. Test Features

✅ **Chapter Loading**: 챕터 ID 입력하여 로드
✅ **Save/Load**: 10개 슬롯에 저장/로드
✅ **Variable Inspection**: 세션/영구 변수 실시간 모니터링
✅ **Debug Info**: 현재 챕터, 노드 정보 표시
✅ **Error Handling**: 잘못된 입력 시 에러 메시지 표시

### 7. Sample Test Scenarios

#### Test 1: Basic Flow
1. Start Chapter "CH1"
2. 스토리 진행하며 선택지 선택
3. 변수 값 변화 확인

#### Test 2: Save/Load
1. 스토리 중간까지 진행
2. Slot 0에 저장
3. 계속 진행
4. Slot 0에서 로드
5. 저장 시점으로 복원 확인

#### Test 3: Variable Persistence
1. 영구 변수 설정하는 선택지 선택
2. Reset 버튼으로 세션 변수만 초기화
3. 영구 변수는 유지되는지 확인

#### Test 4: Conditional Choices
1. CH1에서 카운터 증가 선택
2. "조건부 선택" 이 활성화되는지 확인
3. Variable Inspector에서 test_counter 값 확인

### 8. Pre-built Prefab (Optional)

프리팹을 만들려면:
1. TestController GameObject 전체 선택
2. Project 윈도우의 Assets/Prefabs 폴더로 드래그
3. 이름: "InGameTestSetup"
4. 다른 씬에서 재사용 가능

### 9. Troubleshooting

**Q: StoryUI가 표시되지 않는다**
- StoryDisplayPanel 하위에 StoryUI GameObject가 있는지 확인
- StoryUI 컴포넌트가 올바르게 설정되었는지 확인

**Q: 버튼 클릭이 안 된다**
- EventSystem이 있는지 확인
- Canvas에 GraphicRaycaster가 있는지 확인

**Q: CH1.json을 찾을 수 없다**
- Assets/StreamingAssets/Story/CH1.json 경로 확인
- 파일이 빌드에 포함되는지 확인

**Q: 변수가 업데이트되지 않는다**
- Auto Refresh Toggle을 ON으로 설정
- 또는 Refresh 버튼을 수동으로 클릭

### 10. Next Steps

- [ ] 더 복잡한 테스트 챕터 추가 (CH2, CH3)
- [ ] Unit Test 작성
- [ ] Performance Profiling
- [ ] UI/UX 개선

---

**Created**: 2025-10-23
**Scene**: InGameTest.unity
**Script**: StoryTestController.cs
**Test Data**: CH1.json
