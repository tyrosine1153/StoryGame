# Roguelike Story Game - 작업 계획

## 완료된 작업

- [x] 코어 아키텍처 (StoryRunner, StoryGraph, GameState, VariableStore)
- [x] DialogueLine 다형성 시스템 (TextLine, ChapterLine, BackgroundLine, ImageLine, EffectLine, DividerLine)
- [x] 다형성 UI 위젯 (TextLineWidget, ChapterTitleWidget, InlineImageWidget, DividerWidget, MultipleChoiceLineWidget)
- [x] Save/Load 시스템 (SaveManager 10슬롯, SaveData, 22개 단위 테스트)
- [x] 변수 치환 시스템 (SimpleExpressionEvaluator.Interpolate)
- [x] 선택지 조건 UI (활성/비활성 표시, AND 로직)
- [x] StoryGraphValidator (nextId/ID 검증, EntryNodeId 검증, 9개 테스트)
- [x] 커스텀 예외 계층 (StoryExceptions.cs)
- [x] SpriteCache 리소스 캐싱
- [x] 에디터 도구 (StoryUIBuilder, InGameTestSceneSetup)
- [x] 디버그 UI 패널 (실시간 변수 표시, 세이브/로드 컨트롤)
- [x] 커트씬 시스템 (Timeline FloatingText 트랙, CutsceneEndNotifier)
- [x] 포스트 프로세싱 컨트롤러 (VignetteController, ColorAdjustmentsController)
- [x] 프로덕션 스토리 챕터 (101.json, 1st_mon_001.json)

---

## 남은 작업

### High Priority

#### StoryGraphValidator 추가 규칙
- [ ] 도달 불가능한 노드 검출
- [ ] 순환 참조 검출 (무한 루프 방지)
- [ ] 미사용 변수 리포트

#### ScreenEffectManager 구현 완성
- [ ] FlashEffect 코루틴 구현 (현재 stub)
- [ ] ShakeEffect 코루틴 구현 (현재 stub)
- [ ] FadeEffect 코루틴 구현 (현재 stub)

#### 예외 처리 검증
- [ ] 존재하지 않는 챕터 ID 로드 시나리오
- [ ] 손상된 JSON 파일 로드 시나리오
- [ ] 잘못된 노드 ID 참조 시나리오
- [ ] 범위 밖 choice 인덱스 시나리오

### Medium Priority

#### 메모리 / 성능
- [ ] Unity Profiler로 메모리 추적 (씬 전환 반복)
- [ ] Object Pooling (위젯 Instantiate/Destroy → Pool 재사용)

#### 콘텐츠
- [ ] 추가 스토리 챕터 작성
- [ ] 에셋 누락 시 대체 이미지 처리

### Low Priority

- [ ] Addressables 통합 (IAssetResolver 인터페이스 정의 완료, 구현 미완)
- [ ] 텍스트 타이핑 애니메이션
- [ ] 선택지/포트레이트/배경 전환 애니메이션

---

## 주요 파일 위치

- `Assets/Scripts/Story/StoryRunner.cs` - 코어 스토리 엔진
- `Assets/Scripts/Story/Data/StoryNode.cs` - 노드 + DialogueLine 타입 정의
- `Assets/Scripts/UI/StoryUI.cs` - 메인 UI 컨트롤러
- `Assets/Scripts/UI/ScreenEffectManager.cs` - 화면 연출 (stub)
- `Assets/Scripts/Story/Data/StoryGraphValidator.cs` - 그래프 검증
- `Assets/StreamingAssets/Story/` - JSON 챕터 파일
