### 스토리 매니저 (UI와 분리) `StoryRunner.cs`
- UI 레이어는 OnNodeEnter만 받아서
  - 챕터 제목/지문/이미지/화자/선택지 버튼에 바인딩
  - NodeType이 Choice면 버튼 최대 4개 생성 및 IsEnabled로 활성/비활성 표시 
  - Next 버튼 누르면 NextAuto(), 선택지면 Choose(i)

### 세이브 & 다회차
- 저장 포맷: chapterId, currentNodeId, SessionVars(Dictionary), PersistentVars(Dictionary).
- 세이브 슬롯 단위로 JSON 직렬화.
- 챕터 종료 시 PersistentVars만 남기고 SessionVars 초기화 → New Game+ 루프.

### 에디터/파이프라인 추천
- 유효성 검사: 빌드 전에
  - 미정의 노드 참조, 순환/고립 노드, 이미지 키 누락, 미사용 변수 등 리포트
- 프리뷰 툴: 에디터 윈도우에서 JSON/SO 선택 → 가짜 GameState로 시뮬레이션
- 로컬라이제이션: TextId로 분리하거나 JSON을 언어별 분리(키 일치 검증)
- 어드레서블 키 자동화: 폴더 스캔하여 키-리소스 매핑 SO 생성

### 왜 이 구조가 유지보수에 유리한가
데이터/로직/UI 완전 분리: 데이터 변경만으로 분기·연출 수정 가능.
미니 DSL(Condition/Effect/Interpolate): 스크립팅 자유도를 확보하면서도 안전.
스코프드 변수(session/perm): 다회차·루트 플래그 확장 쉬움.
리소스 간접 참조: 이미지/사운드 교체도 데이터만 수정.
리포지토리 인터페이스: JSON↔SO, 원격 패치 등 소스 교체 용이.

### 시킬만한 것들
- MiniEvaluator의 실제 구현(연산자 처리/타입 캐스팅/문자열 치환),
- Addressables 로더,
- JsonStoryRepository,
- 간단한 유니티 UI 바인딩 코드