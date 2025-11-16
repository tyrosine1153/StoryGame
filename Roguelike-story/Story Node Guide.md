# Story Node Guide

**스토리 작성자를 위한 노드 사용 가이드**

이 문서는 게임 스토리를 작성하는 작가들을 위한 실용적인 가이드입니다. 각 노드 타입의 역할, 사용법, 그리고 실전 예시를 제공합니다.

---

## 목차

1. [기본 개념](#기본-개념)
2. [노드 타입 개요](#노드-타입-개요)
3. [DialogueNode (대사 노드)](#dialoguenode-대사-노드)
4. [MultipleChoiceNode (선택지 노드)](#multiplechoicenode-선택지-노드)
5. [SetVariableNode (변수 설정 노드)](#setvariablenode-변수-설정-노드)
6. [IfNode (조건 분기 노드)](#ifnode-조건-분기-노드)
7. [EndNode (종료 노드)](#endnode-종료-노드)
8. [변수 시스템](#변수-시스템)
9. [조건 시스템](#조건-시스템)
10. [실전 시나리오 예시](#실전-시나리오-예시)

---

## 기본 개념

### 스토리 그래프란?
스토리는 여러 개의 **노드(Node)**로 구성됩니다. 각 노드는 대사, 선택지, 변수 변경 등의 역할을 수행하며, `nextId`를 통해 다음 노드로 연결됩니다.

### 노드 ID
- 각 노드는 고유한 ID를 가집니다
- ID는 정수형이며 중복되어서는 안 됩니다
- `EntryNodeId`는 챕터가 시작될 때 처음 실행되는 노드의 ID입니다

### 노드 연결
```
[노드 1: 대사] → nextId=2 → [노드 2: 선택지] → 선택에 따라 → [노드 3 또는 4]
```

---

## 노드 타입 개요

| 노드 타입 | 역할 | 주요 사용 사례 |
|-----------|------|----------------|
| **DialogueNode** | 캐릭터 대사 출력 | 스토리 전개, 캐릭터 대화 |
| **MultipleChoiceNode** | 플레이어 선택 제시 | 스토리 분기, 의사 결정 |
| **SetVariableNode** | 게임 상태 변경 | 호감도 변경, 아이템 획득 |
| **IfNode** | 조건에 따른 분기 | 호감도 체크, 플래그 확인 |
| **EndNode** | 챕터 종료 | 엔딩, 챕터 마무리 |

---

## DialogueNode (대사 노드)

### 역할
캐릭터의 대사를 화면에 표시합니다. 초상화와 함께 여러 줄의 대사를 순차적으로 출력할 수 있습니다.

### 필드 설명

| 필드 | 타입 | 설명 |
|------|------|------|
| `id` | int | 노드 고유 ID |
| `nextId` | int | 다음으로 이동할 노드 ID |
| `texts` | List | 대사 목록 (초상화 + 텍스트 쌍) |
| `backgroundImage` | string | 배경 이미지 키 (선택사항) |

### texts 구조
```json
{
  "portrait": "캐릭터 초상화 키",
  "text": "대사 내용"
}
```

### 예시 1: 단순 대사

```json
{
  "$type": "DialogueNode",
  "id": 1,
  "nextId": 2,
  "texts": [
    {
      "portrait": "alice",
      "text": "안녕, 처음 뵙겠습니다."
    }
  ],
  "backgroundImage": "forest_day"
}
```

**동작**:
1. 배경을 "forest_day"로 변경
2. 앨리스의 초상화와 대사 표시
3. 플레이어가 화면을 탭하면 노드 2로 이동

### 예시 2: 여러 줄 대사

```json
{
  "$type": "DialogueNode",
  "id": 5,
  "nextId": 6,
  "texts": [
    {
      "portrait": "bob",
      "text": "여기는 위험한 곳이야."
    },
    {
      "portrait": "bob",
      "text": "혼자 다니면 안 돼."
    },
    {
      "portrait": "alice",
      "text": "고마워요, 조심할게요."
    }
  ],
  "backgroundImage": "dark_alley"
}
```

**동작**:
1. 배경을 "dark_alley"로 변경
2. 첫 번째 탭: 밥의 첫 번째 대사 표시
3. 두 번째 탭: 밥의 두 번째 대사 표시
4. 세 번째 탭: 앨리스의 대사 표시
5. 네 번째 탭: 노드 6으로 이동

### 예시 3: 변수 삽입 (보간)

```json
{
  "$type": "DialogueNode",
  "id": 10,
  "nextId": 11,
  "texts": [
    {
      "portrait": "merchant",
      "text": "현재 소지금은 {session.gold} 골드입니다."
    },
    {
      "portrait": "merchant",
      "text": "호감도는 {session.affinity.alice}입니다."
    }
  ]
}
```

**동작**: `{변수명}` 형태로 변수 값을 대사에 삽입할 수 있습니다.

---

## MultipleChoiceNode (선택지 노드)

### 역할
플레이어에게 여러 선택지를 제시하고, 선택에 따라 다른 스토리로 분기합니다.

### 필드 설명

| 필드 | 타입 | 설명 |
|------|------|------|
| `id` | int | 노드 고유 ID |
| `questionText` | string | 선택지 위에 표시될 질문 또는 상황 설명 |
| `choices` | List | 선택지 목록 |

### Choice 구조
```json
{
  "text": "선택지 텍스트",
  "conditions": [ /* 조건 목록 */ ],
  "nextId": 다음_노드_ID
}
```

### 예시 1: 단순 선택지

```json
{
  "$type": "MultipleChoiceNode",
  "id": 20,
  "questionText": "어떻게 하시겠습니까?",
  "choices": [
    {
      "text": "도와준다",
      "conditions": [],
      "nextId": 21
    },
    {
      "text": "거절한다",
      "conditions": [],
      "nextId": 22
    }
  ]
}
```

**동작**: 플레이어가 선택하면 해당 `nextId`로 이동

### 예시 2: 조건부 선택지

```json
{
  "$type": "MultipleChoiceNode",
  "id": 25,
  "questionText": "무엇을 하시겠습니까?",
  "choices": [
    {
      "text": "진심으로 사과한다",
      "conditions": [
        {
          "varName": "session.affinity.alice",
          "op": ">=",
          "value": "30"
        }
      ],
      "nextId": 26
    },
    {
      "text": "둘러댄다",
      "conditions": [],
      "nextId": 27
    },
    {
      "text": "[고급 화술] 설득한다",
      "conditions": [
        {
          "varName": "perm.skills.persuasion",
          "op": "==",
          "value": "true"
        }
      ],
      "nextId": 28
    }
  ]
}
```

**동작**:
- "진심으로 사과한다": 앨리스 호감도가 30 이상일 때만 선택 가능
- "둘러댄다": 항상 선택 가능
- "[고급 화술] 설득한다": 설득 스킬을 보유했을 때만 선택 가능
- 조건이 충족되지 않은 선택지는 비활성화되어 표시됩니다

---

## SetVariableNode (변수 설정 노드)

### 역할
게임 내 변수를 추가하거나 변경합니다. 호감도, 아이템, 플래그 등을 관리하는 데 사용됩니다.

### 필드 설명

| 필드 | 타입 | 설명 |
|------|------|------|
| `id` | int | 노드 고유 ID |
| `nextId` | int | 다음으로 이동할 노드 ID |
| `varName` | string | 변수 이름 (scope 포함) |
| `op` | string | 연산 타입: "set", "add", "toggle" |
| `value` | string | 설정할 값 (문자열 형태) |

### 연산 타입

| op | 설명 | 예시 |
|----|------|------|
| **set** | 변수를 특정 값으로 설정 | 호감도를 50으로 설정 |
| **add** | 현재 값에 더하기/빼기 | 호감도에 +10 또는 -5 |
| **toggle** | boolean 변수 반전 | true ↔ false |

### 예시 1: 호감도 증가

```json
{
  "$type": "SetVariableNode",
  "id": 30,
  "nextId": 31,
  "varName": "session.affinity.alice",
  "op": "add",
  "value": "10"
}
```

**동작**: 앨리스 호감도를 +10 증가시키고 노드 31로 이동

### 예시 2: 골드 차감

```json
{
  "$type": "SetVariableNode",
  "id": 35,
  "nextId": 36,
  "varName": "session.gold",
  "op": "add",
  "value": "-100"
}
```

**동작**: 골드를 -100 (100 골드 소비)

### 예시 3: 플래그 설정

```json
{
  "$type": "SetVariableNode",
  "id": 40,
  "nextId": 41,
  "varName": "perm.flags.met_alice",
  "op": "set",
  "value": "true"
}
```

**동작**: 영구 변수 "앨리스를 만났음" 플래그를 true로 설정

### 예시 4: 초기화

```json
{
  "$type": "SetVariableNode",
  "id": 45,
  "nextId": 46,
  "varName": "session.battle_count",
  "op": "set",
  "value": "0"
}
```

**동작**: 전투 카운트를 0으로 초기화

### 예시 5: boolean 토글

```json
{
  "$type": "SetVariableNode",
  "id": 50,
  "nextId": 51,
  "varName": "session.is_hiding",
  "op": "toggle",
  "value": ""
}
```

**동작**: is_hiding 값을 반전 (true → false 또는 false → true)

---

## IfNode (조건 분기 노드)

### 역할
조건을 확인하여 스토리를 다른 방향으로 분기합니다. 선택지 없이 자동으로 분기할 때 사용합니다.

### 필드 설명

| 필드 | 타입 | 설명 |
|------|------|------|
| `id` | int | 노드 고유 ID |
| `conditions` | List | 조건 목록 (모두 만족해야 true) |
| `trueNextId` | int | 조건이 true일 때 이동할 노드 ID |
| `falseNextId` | int | 조건이 false일 때 이동할 노드 ID |

### 예시 1: 호감도 체크

```json
{
  "$type": "IfNode",
  "id": 60,
  "conditions": [
    {
      "varName": "session.affinity.alice",
      "op": ">=",
      "value": "50"
    }
  ],
  "trueNextId": 61,
  "falseNextId": 62
}
```

**동작**:
- 앨리스 호감도 ≥ 50 → 노드 61로 이동 (호감도 높음 루트)
- 그렇지 않음 → 노드 62로 이동 (호감도 낮음 루트)

### 예시 2: 복수 조건 (AND)

```json
{
  "$type": "IfNode",
  "id": 65,
  "conditions": [
    {
      "varName": "session.gold",
      "op": ">=",
      "value": "100"
    },
    {
      "varName": "perm.flags.has_merchant_license",
      "op": "==",
      "value": "true"
    }
  ],
  "trueNextId": 66,
  "falseNextId": 67
}
```

**동작**: 골드가 100 이상 **그리고** 상인 면허를 보유했을 때만 trueNextId로 이동

### 예시 3: 플래그 체크

```json
{
  "$type": "IfNode",
  "id": 70,
  "conditions": [
    {
      "varName": "perm.flags.ending_a_complete",
      "op": "==",
      "value": "true"
    }
  ],
  "trueNextId": 71,
  "falseNextId": 72
}
```

**동작**: 이미 A 엔딩을 본 경우 다른 대사 표시 (New Game+ 기능)

---

## EndNode (종료 노드)

### 역할
챕터나 스토리를 종료합니다. 엔딩 화면으로 이동하거나 다음 챕터로 진행합니다.

### 필드 설명

| 필드 | 타입 | 설명 |
|------|------|------|
| `id` | int | 노드 고유 ID |

### 예시

```json
{
  "$type": "EndNode",
  "id": 999
}
```

**동작**: 스토리 종료 이벤트 발생

---

## 변수 시스템

### 변수 스코프

변수는 두 가지 스코프를 가집니다:

| 스코프 | 접두사 | 생명주기 | 용도 |
|--------|--------|----------|------|
| **Session** | `session.` | 챕터 종료 시 초기화 | 임시 데이터 (호감도, 골드, 상태) |
| **Persistent** | `perm.` | 게임 전체에서 유지 | 영구 데이터 (스킬, 엔딩 플래그, 도전과제) |

### 변수 명명 규칙

```
scope.category.name
```

**예시**:
- `session.affinity.alice` - 세션 스코프, 호감도 카테고리, 앨리스
- `perm.flags.met_bob` - 영구 스코프, 플래그 카테고리, 밥을 만났음
- `session.gold` - 세션 스코프, 골드 (카테고리 없이 직접 사용도 가능)
- `perm.skills.persuasion` - 영구 스코프, 스킬 카테고리, 설득 스킬

### 변수 타입

시스템은 자동으로 타입을 감지합니다:

| 타입 | 예시 값 | 용도 |
|------|---------|------|
| **int** | "42", "0", "-10" | 호감도, 골드, 카운터 |
| **float** | "3.14", "0.5" | 확률, 비율 |
| **bool** | "true", "false" | 플래그, 상태 |
| **string** | "hello", "문자열" | 이름, 텍스트 |

---

## 조건 시스템

### 조건 구조

```json
{
  "varName": "변수명",
  "op": "연산자",
  "value": "비교값"
}
```

### 지원되는 연산자

| 연산자 | 의미 | 사용 예시 |
|--------|------|-----------|
| `==` | 같음 | 호감도가 정확히 50 |
| `!=` | 같지 않음 | 상태가 "idle"이 아님 |
| `>` | 초과 | 골드가 100보다 많음 |
| `>=` | 이상 | 호감도가 50 이상 |
| `<` | 미만 | 체력이 30 미만 |
| `<=` | 이하 | 레벨이 10 이하 |

### 조건 예시

```json
// 호감도 체크
{
  "varName": "session.affinity.alice",
  "op": ">=",
  "value": "50"
}

// 플래그 체크
{
  "varName": "perm.flags.has_key",
  "op": "==",
  "value": "true"
}

// 골드 체크
{
  "varName": "session.gold",
  "op": ">=",
  "value": "100"
}

// 문자열 비교
{
  "varName": "session.current_location",
  "op": "==",
  "value": "tavern"
}
```

### 복수 조건 (AND 연산)

조건 리스트의 모든 조건이 만족되어야 true입니다:

```json
{
  "$type": "IfNode",
  "id": 100,
  "conditions": [
    {
      "varName": "session.affinity.alice",
      "op": ">=",
      "value": "50"
    },
    {
      "varName": "session.gold",
      "op": ">=",
      "value": "100"
    },
    {
      "varName": "perm.flags.chapter1_complete",
      "op": "==",
      "value": "true"
    }
  ],
  "trueNextId": 101,
  "falseNextId": 102
}
```

**동작**: 호감도 ≥ 50 **그리고** 골드 ≥ 100 **그리고** 챕터1 완료 → true

---

## 실전 시나리오 예시

### 시나리오: NPC와의 첫 만남 → 선택 → 호감도 변화 → 결과 확인

```json
{
  "ChapterId": "CH1",
  "DefaultTitle": "앨리스와의 만남",
  "EntryNodeId": 1,
  "Nodes": {
    "1": {
      "$type": "DialogueNode",
      "id": 1,
      "nextId": 2,
      "texts": [
        {
          "portrait": "alice",
          "text": "안녕하세요, 처음 뵙겠습니다."
        },
        {
          "portrait": "alice",
          "text": "저는 앨리스라고 해요."
        }
      ],
      "backgroundImage": "town_square"
    },

    "2": {
      "$type": "MultipleChoiceNode",
      "id": 2,
      "questionText": "어떻게 응답하시겠습니까?",
      "choices": [
        {
          "text": "반갑습니다. 저는 여행자입니다.",
          "conditions": [],
          "nextId": 3
        },
        {
          "text": "당신은 누구죠? (무례하게)",
          "conditions": [],
          "nextId": 4
        }
      ]
    },

    "3": {
      "$type": "SetVariableNode",
      "id": 3,
      "nextId": 5,
      "varName": "session.affinity.alice",
      "op": "add",
      "value": "10"
    },

    "4": {
      "$type": "SetVariableNode",
      "id": 4,
      "nextId": 5,
      "varName": "session.affinity.alice",
      "op": "add",
      "value": "-5"
    },

    "5": {
      "$type": "IfNode",
      "id": 5,
      "conditions": [
        {
          "varName": "session.affinity.alice",
          "op": ">=",
          "value": "10"
        }
      ],
      "trueNextId": 6,
      "falseNextId": 7
    },

    "6": {
      "$type": "DialogueNode",
      "id": 6,
      "nextId": 8,
      "texts": [
        {
          "portrait": "alice",
          "text": "좋은 분이시네요. 다음에 또 봬요!"
        }
      ]
    },

    "7": {
      "$type": "DialogueNode",
      "id": 7,
      "nextId": 8,
      "texts": [
        {
          "portrait": "alice",
          "text": "...실례하겠습니다."
        }
      ]
    },

    "8": {
      "$type": "SetVariableNode",
      "id": 8,
      "nextId": 999,
      "varName": "perm.flags.met_alice",
      "op": "set",
      "value": "true"
    },

    "999": {
      "$type": "EndNode",
      "id": 999
    }
  }
}
```

### 스토리 흐름 설명

1. **노드 1 (DialogueNode)**: 앨리스가 자기소개
2. **노드 2 (MultipleChoiceNode)**: 플레이어에게 두 가지 응답 선택지 제시
   - 선택 1 (정중하게): 노드 3으로
   - 선택 2 (무례하게): 노드 4로
3. **노드 3 (SetVariableNode)**: 호감도 +10
4. **노드 4 (SetVariableNode)**: 호감도 -5
5. **노드 5 (IfNode)**: 호감도가 10 이상인지 확인
   - True: 노드 6 (긍정적 반응)
   - False: 노드 7 (부정적 반응)
6. **노드 6/7 (DialogueNode)**: 호감도에 따른 다른 대사
7. **노드 8 (SetVariableNode)**: 영구 플래그 설정 (앨리스를 만났음)
8. **노드 999 (EndNode)**: 챕터 종료

---

## 작성 팁

### 1. 노드 ID 관리
- 10 단위로 구분하면 관리가 편합니다
  - 1-9: 오프닝
  - 10-19: 첫 번째 장면
  - 20-29: 선택지 분기
  - 990-999: 엔딩

### 2. 변수 명명 컨벤션
```
session.affinity.alice      // 좋음: 명확한 계층 구조
session.alice_affinity      // 괜찮음
session.aff_alice           // 나쁨: 약어 사용
```

### 3. 조건 충족 불가능한 선택지 처리
- `conditions: []`를 사용하면 항상 선택 가능
- 조건이 충족되지 않은 선택지는 자동으로 비활성화됩니다
- 중요한 선택지는 조건 없이 항상 제공하는 것을 권장

### 4. 호감도 설계 권장사항
- 초기값: 0
- 일반적인 증가: +5 ~ +10
- 큰 호의: +15 ~ +20
- 작은 불쾌감: -5
- 큰 실수: -10 ~ -20
- 주요 분기점: 30, 50, 70

### 5. 영구 플래그 사용 예시
```
perm.flags.met_alice              // NPC와 만났는지 여부
perm.flags.chapter1_complete      // 챕터 완료 여부
perm.flags.ending_a_seen          // 엔딩 본 여부 (New Game+)
perm.skills.persuasion            // 스킬 보유 여부
```

### 6. 디버깅 팁
- 각 중요한 분기점에 대사 노드로 현재 변수 값을 출력하면 디버깅이 쉽습니다
  ```json
  {
    "$type": "DialogueNode",
    "id": 500,
    "nextId": 501,
    "texts": [
      {
        "portrait": "system",
        "text": "디버그: 현재 호감도 = {session.affinity.alice}"
      }
    ]
  }
  ```

---

## 자주 묻는 질문

### Q1: 조건이 여러 개일 때 OR 연산은 어떻게 하나요?
**A**: 현재 시스템은 AND 연산만 지원합니다. OR 연산이 필요하면 IfNode를 중첩하거나, 선택지를 여러 개 만들어 각각 다른 조건을 부여하세요.

```json
// OR 연산 예시: 골드 >= 100 OR 스킬 보유
{
  "$type": "IfNode",
  "id": 10,
  "conditions": [
    { "varName": "session.gold", "op": ">=", "value": "100" }
  ],
  "trueNextId": 20,
  "falseNextId": 11
},
{
  "$type": "IfNode",
  "id": 11,
  "conditions": [
    { "varName": "perm.skills.persuasion", "op": "==", "value": "true" }
  ],
  "trueNextId": 20,
  "falseNextId": 30
}
```

### Q2: DialogueNode에서 배경 이미지를 바꾸지 않으려면?
**A**: `backgroundImage` 필드를 생략하거나 빈 문자열로 설정하세요.

### Q3: 변수가 존재하지 않으면 어떻게 되나요?
**A**: 조건 체크 시 false로 처리됩니다. 변수를 사용하기 전에 SetVariableNode로 초기화하는 것을 권장합니다.

### Q4: 대사 없이 바로 다음 노드로 넘어가려면?
**A**: SetVariableNode, IfNode는 자동으로 다음 노드로 넘어갑니다. 대사가 필요 없으면 이 노드들을 사용하세요.

### Q5: float 변수는 어떻게 사용하나요?
**A**: 값에 소수점을 포함하면 자동으로 float로 인식됩니다.
```json
{
  "varName": "session.critical_chance",
  "op": "set",
  "value": "0.25"
}
```

---

## 추가 자료

- **CLAUDE.md**: 전체 아키텍처 문서
- **Todo.md**: 구현 진행 상황
- **StoryGraphValidator**: 스토리 그래프 검증 도구 (개발 중)

---

**작성일**: 2025-11-14
**버전**: 1.0
**대상**: 스토리 작가, 기획자
