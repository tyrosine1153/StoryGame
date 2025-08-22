# 🎮 1회차 플로우차트 - 평범한 직장인의 일주일

## 📋 시스템 참조
> 게임의 상세한 시스템 메커니즘은 [System.md](System.md) 문서를 참조하세요.
> - 컨디션, 약물 시스템
> - 상태 변화 공식 및 사망 조건
> - 시간 시스템

---

## 🗺️ 전체 플로우차트

```mermaid
flowchart TD
    Start([🎮 게임 시작<br/>컨디션: 50<br/>약물: 0]) --> Monday[📅 월요일<br/>또 다른 한 주의 시작]
    
    %% 월요일 상세 플로우
    Monday --> Mon630{06:30 기상}
    Mon630 -->|머리가 울린다| Mon730{07:30 출근길}
    
    Mon730 -->|지하철| Mon730A[군인 조우<br/>머리가 핑 돈다]
    Mon730 -->|버스| Mon730B[학생들 소란]
    Mon730 -->|도보| Mon730C[20분 걷기]
    
    Mon730A --> Mon800{08:00 편의점}
    Mon730B --> Mon800
    Mon730C -->|편의점 들르기| Mon800
    Mon730C -->|회사로| Mon900
    
    Mon800 -->|삼각김밥+우유| Mon800A[3,800원]
    Mon800 -->|김밥+커피| Mon800B[다른 선택]
    Mon800 -->|나가기| Mon800C[입맛 없음]
    
    Mon800A --> Mon900{09:00 회사 도착}
    Mon800B --> Mon900
    Mon800C --> Mon900
    
    Mon900 -->|A의 빈 자리 확인| Mon900Event{A 관련 선택}
    Mon900Event -->|문자 보내기| Mon900A[부모님 전화<br/>주취폭력 구속]
    Mon900Event -->|동료에게 묻기| Mon900B[뉴스 확인<br/>정신과 왜곡보도]
    Mon900Event -->|기다리기| Mon900C[그냥 넘어감]
    
    Mon900A --> Mon930{09:30 팀장 등장}
    Mon900B --> Mon930
    Mon900C --> Mon930
    
    Mon930 -->|팀장 갑질 시작| Mon1000{10:00 보고서}
    Mon1000 -->|재작성 명령| Mon1200{12:00 점심}
    
    Mon1200 -->|약국| Mon1200A{약국 선택}
    Mon1200 -->|점심 먹기| Mon1200B[일반 점심]
    
    Mon1200A -->|진통제 구매| MonPharm[3,000원<br/>진통제 획득]
    Mon1200A -->|대량 구매| MonPharmBulk[권장량 초과 경고]
    
    MonPharm --> Mon1600{16:00 흡연실}
    MonPharmBulk --> Mon1600
    Mon1200B --> Mon1600
    
    Mon1600 -->|팀장과 흡연실| Mon1700{17:00 커피 심부름}
    Mon1700 -->|평범하게 타줌| Mon1700A[커피 제공]
    Mon1700A --> Mon1800{18:00}
    Mon1800 -->|야근| Mon2100[21:00 야근]
    Mon2100 -->|약 복용| Mon2100A[진통제 1캡슐<br/>컨디션 회복]
    Mon2100 -->|참기| Mon2100B[컨디션 하락]
    
    Mon2100A --> Mon2200{22:00 귀가}
    Mon2100B --> Mon2200
    
    Mon2200 -->|침대 옆 약통| MonNight[약 복용 가능]
    MonNight --> Tuesday[📅 화요일]
    
    %% 화요일 플로우
    Tuesday --> Tue630{06:30 기상}
    Tue630 -->|극심한 피로| Tue730{07:30 출근}
    
    Tue730 -->|지하철| TueSubway{컨디션 체크}
    Tue730 -->|버스| Tue730B[안전 이동]
    Tue730 -->|도보| Tue730C[천천히 걷기]
    
    TueSubway -->|컨디션 > 15| Tue900[회사 도착]
    TueSubway -->|컨디션 ≤ 15| TueDeath[지하철 질식사<br/>게임 오버]
    
    Tue730B --> Tue900
    Tue730C --> Tue900
    
    Tue900 --> Tue1000{10:00 회의}
    Tue1000 -->|팀장 질책| Tue1200{12:00 점심}
    
    Tue1200 -->|약국| TuePharm[약사: 자주 오시네요]
    Tue1200 -->|공원| TuePark[벤치에서 휴식]
    Tue1200 -->|병원| TueHosp[진료 대기]
    
    TuePharm --> Tue1400{14:00 오후}
    TuePark --> Tue1400
    TueHosp --> Tue1400
    
    Tue1400 -->|극심한 두통| Tue1330{13:30 커피 심부름}
    Tue1330 -->|그냥 타기| Tue1330A[일반 커피]
    Tue1330 -->|침 뱉기| Tue1330B[비위 상함]
    
    Tue1330A --> Tue1400B{14:00 동료 부탁}
    Tue1330B --> Tue1400B
    Tue1400B --> Tue1830{18:30 야근}
    Tue1830 --> Tue2100[21:00 야근]
    
    Tue2100 -->|약 복용| TueMeds[진통제 사용]
    Tue2100 -->|참기| TueEndure[컨디션 급락]
    
    TueMeds --> Wednesday[📅 수요일]
    TueEndure --> Wednesday
    
    %% 수요일 플로우
    Wednesday --> Wed630{06:30 기상}
    Wed630 -->|부모님 전화| Wed630A[걱정하는 부모님<br/>컨디션 +5]
    Wed630 -->|무시| Wed630B[컨디션 -2]
    
    Wed630A --> Wed900[09:00 출근]
    Wed630B --> Wed900
    
    Wed900 --> Wed1130{11:30 커피 타기}
    Wed1130 -->|그냥 타기| Wed1130A[일반]
    Wed1130 -->|이상한 것 넣기| Wed1130B[CCTV 주의]
    
    Wed1130A --> Wed1200{12:00 점심}
    Wed1130B --> Wed1200
    
    Wed1200 -->|약국| WedPharm[약 구매]
    Wed1200 -->|편의점| WedConv[간단한 식사]
    Wed1200 -->|회사 식당| WedCafe[동료들과 식사]
    
    WedPharm --> Wed1800{18:00 야근}
    WedConv --> Wed1800
    WedCafe --> Wed1800
    
    Wed1800 --> Wed2300{23:00 퇴근}
    Wed2300 -->|옥상| WedRoof{옥상 이벤트}
    Wed2300 -->|바로 귀가| WedHome{귀가 선택}
    
    WedRoof -->|컨디션 > 10| WedRoofSafe[안전]
    WedRoof -->|컨디션 ≤ 10| WedFall[추락사<br/>게임 오버]
    
    WedHome -->|도보| WedWalk{컨디션 체크}
    WedHome -->|택시| Thursday[목요일로]
    
    WedWalk -->|컨디션 > 8| Thursday
    WedWalk -->|컨디션 ≤ 8| WedAccident[교통사고사<br/>게임 오버]
    
    WedRoofSafe --> Thursday
    
    %% 목요일 플로우 (극한의 날)
    Thursday --> Thu630{06:30 기상}
    Thu630 -->|컨디션 체크| ThuCondCheck{상태 확인}
    
    ThuCondCheck -->|컨디션 ≤ 10| ThuCritical[즉사 위험]
    ThuCondCheck -->|컨디션 > 10| Thu900[09:00 출근]
    
    ThuCritical -->|생존| Thu900
    ThuCritical -->|사망| GameOver[과로사]
    
    Thu900 --> Thu1200{12:00 점심}
    Thu1200 -->|약국 긴급| ThuPharmUrgent[동료B: 나도 4-5개씩 먹어]
    Thu1200 -->|병원| ThuHosp[응급실 권유]
    Thu1200 -->|의무실| ThuMedOffice[변비약 획득]
    
    ThuPharmUrgent --> Thu1630{16:30 커피}
    ThuHosp --> Thu1630
    ThuMedOffice --> Thu1630
    
    Thu1630 -->|변비약 넣기| ThuRevenge[팀장 화장실<br/>CCTV 촬영]
    Thu1630 -->|그냥 타기| Thu1630B[일반]
    
    ThuRevenge --> ThuPolice[경찰 수사 시작]
    Thu1630B --> Thu2100{21:00}
    ThuPolice --> Friday
    
    Thu2100 -->|약 과다복용| ThuOverdose{복용량 체크}
    Thu2100 -->|참기| Friday
    
    ThuOverdose -->|4캡슐 이상| ThuODDeath[과다복용 사망]
    ThuOverdose -->|3캡슐 이하| Friday
    
    ThuODDeath --> GameOver
    
    %% 금요일 플로우 (마지막 날)
    Friday --> Fri730{07:30 경찰 전화}
    Fri730 -->|받기| FriPolice[CCTV 증거<br/>출두 요청]
    Fri730 -->|무시| Fri900[09:00 출근]
    
    FriPolice -->|출두| FriArrest[구속<br/>게임 오버]
    FriPolice -->|거부| Fri900
    
    Fri900 --> Fri1200{12:00 점심}
    Fri1200 -->|약국| FriPharm[마지막 약 구매]
    Fri1200 -->|작별| FriGoodbye[약사와 대화]
    
    FriPharm --> Fri1800{18:00 회식}
    FriGoodbye --> Fri1800
    
    Fri1800 -->|참석| FriDrink{음주 여부}
    Fri1800 -->|거부| Weekend[주말로]
    
    FriDrink -->|약 먹고 술| FriPoisoning[급성 중독사<br/>게임 오버]
    FriDrink -->|거부| FriDrinkRefuse[팀장 강요]
    FriDrink -->|마시기| Weekend
    
    FriDrinkRefuse -->|계속 거부| Weekend
    FriDrinkRefuse -->|강제 음주| FriPoisoning
    
    %% 주말 플로우
    Weekend --> Saturday{토요일}
    Saturday -->|06:00 기상| SatHike[등산 강요]
    SatHike -->|참가| SatMount[북한산 등산]
    SatHike -->|거부| SatRefuse[경고 메시지]
    
    SatMount --> SatDrink[하산 후 회식]
    SatRefuse --> Sunday
    SatDrink --> Sunday
    
    Sunday --> Sun1400{14:00 출근 명령}
    Sun1400 -->|출근| SunWork[주말 근무]
    Sun1400 -->|거부| SunRefuse[월요일 징계 예고]
    
    SunWork --> Sun2100[21:00 퇴근]
    SunRefuse --> Sun2330
    Sun2100 --> Sun2330{23:30 잠들기 전}
    
    Sun2330 -->|약 복용| SunMeds[진통제 복용]
    Sun2330 -->|그냥 자기| SunSleep[약 없이]
    
    SunMeds --> SunDeath[일요일 밤<br/>과로사]
    SunSleep --> SunDeath
    
    SunDeath --> GameOver[1회차 종료<br/>다시 월요일로]
    
    %% 엔딩 연결
    TueDeath --> GameOver
    WedFall --> GameOver
    WedAccident --> GameOver
    FriArrest --> GameOver
    FriPoisoning --> GameOver
    GameOver --> Start
    
    %% 스타일링
    style Start fill:#4CAF50,color:#fff
    style GameOver fill:#F44336,color:#fff
    style TueDeath fill:#F44336,color:#fff
    style WedFall fill:#F44336,color:#fff
    style WedAccident fill:#F44336,color:#fff
    style FriArrest fill:#FF9800,color:#fff
    style FriPoisoning fill:#F44336,color:#fff
    style SunDeath fill:#F44336,color:#fff
```

---

## 💊 약물 시스템 플로우

```mermaid
flowchart TD
    MedStart[약물 복용 결정] --> Check{복용량 확인}
    
    Check -->|1-2캡슐| Safe[정상 복용<br/>컨디션 회복]
    Check -->|3캡슐| Warning[경고 상태<br/>부작용 시작]
    Check -->|4캡슐| Danger[위험<br/>심각한 부작용]
    Check -->|5캡슐+| Death[과다복용 사망]
    
    Safe --> Continue[게임 진행]
    Warning --> SideEffect{부작용}
    
    SideEffect -->|daily_medicine >= 4| Nausea[메스꺼움<br/>속 쓰림]
    SideEffect -->|daily_medicine >= 6| Severe[손 떨림<br/>시야 흐림<br/>심장 두근거림]
    
    Danger --> Emergency{응급 상황}
    Emergency -->|병원| Survive[생존 가능]
    Emergency -->|무시| Death
    
    subgraph "약물+알코올"
        Alcohol[술 섭취] --> MedCheck{약물 복용 여부}
        MedCheck -->|복용함| Poisoning[급성 중독]
        MedCheck -->|안 함| Drunk[일반 취함]
        Poisoning --> Death
    end
    
    style Death fill:#F44336,color:#fff
    style Danger fill:#FF9800,color:#fff
    style Warning fill:#FFC107,color:#000
```

---

## 🏢 주요 캐릭터 관계도

```mermaid
graph TD
    Player[플레이어<br/>평범한 직장인] 
    
    Boss[팀장<br/>갑질의 화신]
    ColleagueA[동료 A<br/>구속됨]
    ColleagueB[동료 B<br/>약물 조언]
    ColleagueC[동료 C<br/>결근/실종]
    Pharmacist[약사<br/>약물 공급]
    Parents[부모님<br/>걱정하는 전화]
    
    Boss -->|갑질/괴롭힘| Player
    Player -->|복종/반항| Boss
    
    ColleagueA -.->|경고 사례| Player
    ColleagueB -->|위험한 조언| Player
    ColleagueC -.->|불안한 부재| Player
    
    Pharmacist -->|약물 판매| Player
    Pharmacist -->|건강 충고| Player
    
    Parents -->|걱정/위로| Player
    
    style Boss fill:#F44336,color:#fff
    style ColleagueA fill:#9E9E9E,color:#fff
    style Pharmacist fill:#2196F3,color:#fff
```

---

## 🎭 1회차 주요 엔딩

### 사망 엔딩
1. **과로사** - 일요일 밤, 누적된 피로로 사망
2. **지하철 질식사** - 화요일, 컨디션 15 이하
3. **추락사** - 수요일 밤, 옥상에서 컨디션 10 이하
4. **교통사고사** - 수요일 밤, 도보 귀가 중 컨디션 8 이하
5. **약물 과다복용** - 일일 5캡슐 이상 복용
6. **급성 중독사** - 약물 복용 후 음주

### 특수 엔딩
7. **구속 엔딩** - 커피 조작 CCTV 발각으로 체포
8. **응급실 생존** - 제때 119 호출로 생존

---

## 💡 1회차 핵심 포인트

### 플레이어가 인지하는 것
- 극심한 직장 스트레스
- 약물에 대한 의존
- 동료들의 이상한 행동
- 반복되는 악몽 같은 일상

### 플레이어가 모르는 것
- 자신이 이미 죽었다는 사실
- 시간이 반복되고 있다는 사실
- 동료들도 대부분 죽었다는 사실
- 좀비 아포칼립스의 진실

---

*"또 월요일이다. 일어나야 한다."*