### 스토리 매니저 (UI와 분리) `StoryRunner.cs`
- UI 레이어는 OnNodeEnter만 받아서
  - DialogueLine 다형성 타입별 위젯 바인딩 (TextLine, ChapterLine, BackgroundLine, ImageLine, EffectLine, DividerLine)
  - NodeType이 MultipleChoice면 버튼 최대 4개 생성 및 조건별 활성/비활성 표시
  - Next 버튼 누르면 Next(), 선택지면 Choose(i)

### 세이브 & 다회차
- 저장 포맷: chapterId, currentNodeId, SessionVars(Dictionary), PersistentVars(Dictionary).
- 세이브 슬롯 단위로 JSON 직렬화 (SaveManager, 10슬롯).
- 챕터 종료 시 PersistentVars만 남기고 SessionVars 초기화 → New Game+ 루프.

### 왜 이 구조가 유지보수에 유리한가
데이터/로직/UI 완전 분리: 데이터 변경만으로 분기·연출 수정 가능.
미니 DSL(Condition/Effect/Interpolate): 스크립팅 자유도를 확보하면서도 안전.
스코프드 변수(session/perm): 다회차·루트 플래그 확장 쉬움.
리소스 간접 참조: 이미지/사운드 교체도 데이터만 수정.
리포지토리 인터페이스: JSON↔SO, 원격 패치 등 소스 교체 용이.
