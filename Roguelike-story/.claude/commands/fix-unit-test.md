---
description: 테스트 결과 파일을 분석하여, 실패한 테스트 케이스들을 수정합니다. (Unity의 TestRunner에서 Export Result로 얻을 수 있음)
argument-hint: "TestResults_{날짜}_{시간}.xml" 형식의 테스트 결과 파일 경로
---

## Fix Unit Tests from Test Results
"$ARGUMENTS" 파일에서 테스트 결과를 읽고 다음을 수행해주세요:

1. 실패한 테스트 케이스를 식별합니다
2. 각 실패의 원인을 분석합니다
3. 관련 소스 코드를 찾아 수정합니다