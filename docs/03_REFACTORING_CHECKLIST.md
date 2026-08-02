# EXIPAND PROJECT 리팩터링 체크리스트

> **목표:** 게임의 내용과 화면을 유지하면서, 결과가 달라지는 오류를 먼저 막고 각 시스템을 작은 단위로 정리한다.
>
> **진행 원칙:** 한 번에 전체 구조를 바꾸지 않는다. 체크 항목 하나를 수정한 뒤 새 게임부터 해당 기능까지 다시 플레이한다.

## 이번 리팩터링에서 하지 않을 것

- 스토리, 캐릭터, 곡 같은 신규 콘텐츠 추가
- 모든 `Managers.*` 호출을 한 번에 제거
- ECS나 의존성 주입 컨테이너처럼 현재 규모에 큰 구조 도입
- 성능 측정 없이 모든 프리팹에 오브젝트 풀 적용
- JSON 데이터를 전부 ScriptableObject로 재작성

## 우선순위 요약

| 우선순위 | 목표 | 대표 작업 |
| --- | --- | --- |
| P0 | 플레이 결과가 틀어지는 문제 수정 | 순위 재계산, 리듬 판정 초기화, 이벤트·큐 안전성 |
| P1 | 코드 역할 분리 | 게임 루틴, 순위, 스토리, UI 바인딩 정리 |
| P2 | 데이터와 저장 안정화 | 로드 검증, 저장 버전, 리소스 캐시 |
| P3 | 필요할 때 성능 개선 | 노트 풀링, UI 탐색 감소 |

---

## 0. 수정 전 기준 플레이 만들기

- [ ] 새 게임을 시작한다.
- [ ] 6명 중 한 명을 선택하고 튜토리얼을 끝낸다.
- [ ] 5일 스케줄을 입력하고 능력치 결과를 확인한다.
- [ ] 스토리의 다음·이전·로그·스킵을 확인한다.
- [ ] 곡을 선택하고 리듬 게임을 끝낸다.
- [ ] Perfect, Good, Bad, Miss 개수와 점수를 기록한다.
- [ ] 순위 화면의 플레이어 순위와 탈락 여부를 기록한다.
- [ ] 저장 후 게임을 다시 시작해 불러온다.
- [ ] 생존과 탈락 경로를 각각 확인한다.
- [ ] Unity Console의 오류와 경고를 저장한다.

**완료 기준:** 이후 각 리팩터링 작업 뒤에 관련 항목을 다시 실행해 이전과 비교할 수 있다.

---

## P0. 결과가 달라지는 오류부터 수정

### 1. 순위를 한 번만 계산하고 같은 결과를 재사용

현재 `UI_Ranking`은 `CreateDummyRankingData()`로 표시용 순위를 만든다. 이후 `IsPlayerEliminated()`가 같은 메서드를 다시 호출하므로 무작위 순위가 다시 만들어지고 탈락자 목록도 다시 변경될 수 있다.

- [ ] 한 경연의 순위 결과를 담는 `RankingSnapshot`을 만든다.
- [ ] 순위 화면을 열 때 한 번만 계산한다.
- [ ] UI 표시, 탈락 판정, 엔딩 분기가 같은 `RankingSnapshot`을 읽게 한다.
- [ ] `IsPlayerEliminated()`가 순위를 새로 생성하지 않게 한다.
- [ ] 단순 조회 메서드는 `eliminatedEntries`를 변경하지 않게 한다.
- [ ] 테스트용 무작위 seed를 주입할 수 있게 한다.

**대상:** `RankManager.cs`, `UI_Ranking.cs`, `GameManagerEx.cs`

**완료 기준:** 한 순위 발표 안에서 화면의 플레이어 순위와 탈락 스토리 분기가 항상 일치한다.

### 2. 리듬 게임 결과를 경연마다 완전히 초기화

`Score`와 시간은 초기화되지만 정적 배열 `comboArr`는 새 경연 시작 시 비워지지 않는다. 여러 곡을 플레이하면 이전 판정 수가 남을 수 있다.

- [ ] 리듬 게임 시작 시 `comboArr`의 모든 값을 0으로 초기화한다.
- [ ] `preComboType`과 `numsOfCombo`도 초기화한다.
- [ ] 결과 UI 반복문이 Miss 항목까지 포함하도록 수정한다.
- [ ] 두 곡을 연속 플레이해 두 번째 결과에 첫 번째 판정 수가 섞이지 않는지 확인한다.

**대상:** `GameScene.cs`, `UI_RGResult.cs`

**완료 기준:** 매 경연의 Perfect·Good·Bad·Miss 합계가 그 곡의 노트 수와 일치한다.

### 3. 정적 이벤트를 안전하게 호출하고 해제

일부 이벤트는 구독자가 없을 때도 `.Invoke()`로 바로 호출된다. UI가 아직 생성되지 않았거나 파괴된 순간에는 오류가 날 수 있다.

- [ ] `RythmInitAction`, `QuitAction`, `MissNoteAction`, `UpdateScoreAction` 호출을 안전하게 처리한다.
- [ ] 구독은 `OnEnable`, 해제는 `OnDisable` 또는 `OnDestroy`로 기준을 통일한다.
- [ ] 게임을 재시작하거나 UI를 여러 번 열어도 같은 함수가 중복 호출되지 않게 한다.
- [ ] `GameScene.Clear()`에서도 남은 구독을 정리한다.

**대상:** `GameScene.cs`, `UI_RythmGameScene.cs`, `Managers.cs`

**완료 기준:** 리듬 UI를 열고 닫거나 스킵해도 `NullReferenceException`과 중복 호출이 없다.

### 4. 노트 큐의 빈 상태와 중복 Miss 방지

`MissNote()`는 큐가 비어 있지 않다고 가정하고 바로 `Dequeue()`한다. 충돌 이벤트와 키 입력이 가까운 순간에 같은 노트를 두 번 처리할 가능성을 막아야 한다.

- [ ] 큐 개수를 확인한 뒤 노트를 꺼낸다.
- [ ] 노트에 `Pending`, `Hit`, `Missed`, `Disposed` 상태 중 하나만 갖게 한다.
- [ ] Hit 또는 Miss 처리를 한 함수에서 큐 제거와 오브젝트 제거를 함께 끝낸다.
- [ ] 런타임 종료에서 `DestroyImmediate` 대신 `Destroy`를 사용한다.

**대상:** `GameScene.cs`, `NoteController.cs`

**완료 기준:** 같은 노트가 Hit와 Miss로 동시에 집계되지 않고 빈 큐 오류가 없다.

### 5. 데이터 로드 실패를 시작 화면에서 처리

현재 `DataManager.Init()`은 로드 실패 후에도 곧바로 `.MakeDict()`를 호출할 수 있다. `IsPreloaded`도 데이터 검증 전에 완료로 바뀐다.

- [ ] 각 필수 JSON의 존재와 파싱 성공을 검사한다.
- [ ] 실패 결과를 `DataLoadResult`에 파일명과 원인으로 기록한다.
- [ ] 모든 필수 데이터가 성공했을 때만 프리로드 완료로 표시한다.
- [ ] 실패하면 무한 대기 대신 오류 안내 화면과 재시도 방법을 보여 준다.
- [ ] 노트 데이터가 비었을 때 마지막 노트를 읽지 않도록 처리한다.

**대상:** `DataManager.cs`, `Managers.cs`, `GameScene.cs`

**완료 기준:** 필수 JSON 하나를 임시로 빼도 원인을 알려 주고 게임이 멈추거나 연쇄 오류를 내지 않는다.

---

## P1. 큰 클래스의 역할 분리

### 6. `GameManagerEx`에서 진행 순서 분리

`GameManagerEx`는 저장 데이터, 날짜, 훈련, 베네핏, 화면 전환, 엔딩을 함께 처리한다.

- [ ] `GameData`: 저장할 값만 보관한다.
- [ ] `GameFlowController`: Stage와 Routine에 따른 다음 단계 결정만 담당한다.
- [ ] `TrainingService`: 능력치 증가 계산을 담당한다.
- [ ] `BenefitCalculator`: 능력치와 점수로 베네핏을 계산한다.
- [ ] `SaveService`: 파일 저장과 불러오기를 담당한다.
- [ ] 기존 `Managers.Game`은 전환 기간 동안 위 객체를 연결하는 창구로 유지한다.

**진행 순서:** 베네핏 계산 → 훈련 계산 → 저장 → 화면 진행 순서로 하나씩 옮긴다.

**완료 기준:** 순수 계산 코드를 Unity UI 없이 테스트할 수 있다.

### 7. `Routine` switch를 명시적인 진행 상태로 바꾸기

- [ ] `goto case`를 제거한다.
- [ ] `Week1`, `Ranking`, `SelectSong` 같은 상태 이름과 실제 화면 의미를 맞춘다.
- [ ] 각 상태에 `Enter`, `Complete`, `Next` 흐름을 둔다.
- [ ] `Stage == 5` 같은 숫자를 `FinalStage` 설정값으로 바꾼다.
- [ ] 다음 상태가 없는 경우 명확한 오류를 출력한다.

**대상:** `GameManagerEx.RoutineExcute()`

**완료 기준:** 현재 상태와 다음 상태를 로그 한 줄로 확인할 수 있고 분기 추가 시 기존 switch 전체를 수정하지 않는다.

### 8. `RankManager`를 계산 단계별로 분리

현재 순위 관리 코드는 800줄 이상이며 계산, 무작위 배치, 탈락 기록을 모두 수행한다.

- [ ] `RankingRules`: 단계별 생존 인원과 컷 제공
- [ ] `RankingCalculator`: 입력 데이터로 순위 결과 계산
- [ ] `NpcRankingGenerator`: NPC 베네핏과 배치 생성
- [ ] `EliminationTracker`: 확정된 탈락자만 기록
- [ ] 화면용 페이지 분리는 `UI_Ranking` 또는 별도 presenter에서 처리
- [ ] 캐릭터 이름 하드코딩 목록을 JSON 또는 캐릭터 데이터 속성으로 옮긴다.

**완료 기준:** 같은 입력과 같은 seed로 항상 같은 순위가 나오며 계산 함수가 게임 전역 상태를 직접 변경하지 않는다.

### 9. 스토리 데이터 선택과 화면 표시 분리

`StoryManager`와 `UI_StoryScene`에는 회차 선택, JSON 합치기, ID 규칙, 초상화 파싱, 패널 조작이 섞여 있다.

- [ ] `StoryRepository`: 공통·캐릭터 JSON을 읽고 대사를 제공
- [ ] `StorySequence`: 현재 대사와 앞·뒤 이동 관리
- [ ] `StoryRouteResolver`: 일반·탈락·데뷔 스토리 시작점 결정
- [ ] `StoryPresenter`: 이름, 대사, 배경, 좌우 초상화만 UI에 전달
- [ ] `7001`, `8001` 같은 특별 ID를 이름 있는 상수나 데이터 필드로 바꾼다.

**완료 기준:** UI 없이 스토리 시작 ID와 다음 대사 흐름을 테스트할 수 있다.

### 10. UI 바인딩 실패를 시작 시점에 찾기

현재 enum 이름과 프리팹 자식 이름이 다르면 null이 나중에 사용될 때까지 발견하기 어렵다.

- [ ] `Bind` 실패 시 UI 클래스, 타입, 찾지 못한 이름을 오류로 출력한다.
- [ ] `BindNested`에서 부모가 null이면 자식 탐색 전에 중단한다.
- [ ] 필수 UI 참조를 검증하는 Editor 검사 도구를 만든다.
- [ ] 자주 수정되는 복잡한 화면은 `SerializeField` 또는 전용 View 컴포넌트로 점진적으로 전환한다.
- [ ] `UIManager.ShowSceneUI()`가 기존 장면 UI의 존재를 명시적으로 처리하게 한다.

**대상:** `UI_Base.cs`, `Util.cs`, `UIManager.cs`

**완료 기준:** 프리팹 이름 하나를 바꾸면 Play 직후 어떤 참조가 끊겼는지 바로 알 수 있다.

---

## P2. 데이터·저장·프로젝트 위생 개선

### 11. 저장 파일에 버전과 오류 복구 추가

- [ ] `GameData`에 `saveVersion`을 추가한다.
- [ ] 임시 파일에 먼저 쓴 뒤 성공하면 본 파일로 교체한다.
- [ ] 잘못된 JSON, 빈 파일, 이전 버전을 구분해 안내한다.
- [ ] 로드 후 `Stats`, `PlayableSong`, `Character` 같은 필수 값의 null을 보정한다.
- [ ] 새 게임을 시작할 때 이전 런타임 상태를 모두 초기화하는 테스트를 만든다.

**대상:** `GameManagerEx.cs`에서 시작해 이후 `SaveService`로 이동

**완료 기준:** 저장 파일을 일부 손상시켜도 앱이 종료되지 않고 새 게임 또는 백업 복구를 선택할 수 있다.

### 12. 리소스 로드를 한 번만 수행하고 캐시

`ResourceManager.Load<T>()`는 같은 경로에 `Resources.Load`를 두 번 호출한다.

- [ ] 한 번 로드한 결과를 지역 변수에 담아 반환한다.
- [ ] 자주 쓰는 캐릭터 이미지와 프리팹은 경로별 캐시를 검토한다.
- [ ] 로드 실패 로그에 요청 타입과 전체 경로를 포함한다.
- [ ] 게임 종료 또는 새 세션에서 캐시를 비울 기준을 정한다.

**대상:** `ResourceManager.cs`

**완료 기준:** 한 번의 요청당 `Resources.Load` 호출이 한 번만 발생한다.

### 13. 파일 인코딩과 이름 정리

- [ ] 깨진 한글 주석이 있는 `Util.cs`, `BaseScene.cs`를 UTF-8로 복구한다.
- [ ] `.editorconfig`와 `.gitattributes`에 C#·JSON·Markdown의 UTF-8 기준을 기록한다.
- [ ] `Rythm`, `Valance`, `Traning`, `Displate` 같은 오탈자는 저장 데이터와 프리팹 참조 영향을 확인한 뒤 단계적으로 수정한다.
- [ ] `Ettect.cs`, `HitEffectManagercs.cs`, `s.cs` 같은 실험 파일은 Unity 참조 여부를 확인한 후 보관 또는 제거한다.
- [ ] 파일 전체가 비정상 줄바꿈으로 저장된 `RhythmNoteEditor.cs`를 일반 줄바꿈으로 정규화한다.

**완료 기준:** 다른 개발 환경에서도 한글 주석과 diff가 정상적으로 보인다.

### 14. 개발용 설정을 빌드와 분리

- [ ] 한글 이름의 테스트 필드를 `DevelopmentSettings`로 모은다.
- [ ] 개발 빌드에서만 테스트 설정을 적용한다.
- [ ] 출시 빌드에서는 리듬 스킵, 순위 강제 설정, 주인공 강제 설정을 비활성화한다.
- [ ] 기본 Inspector 값이 실제 플레이를 건너뛰지 않는지 확인한다.

**대상:** `Managers.cs`

**완료 기준:** 새로 연 프로젝트에서 별도 설정 없이 정상 게임 흐름이 실행된다.

---

## P3. 측정 후 적용할 성능 개선

- [ ] Profiler에서 노트 생성·삭제가 프레임 저하를 만드는지 확인한다.
- [ ] 문제가 확인되면 노트와 타격 이펙트에 오브젝트 풀을 적용한다.
- [ ] `GameObject.Find`, `FindObjectsOfType`, 재귀 이름 탐색의 호출 횟수를 측정한다.
- [ ] 자주 쓰는 UI 참조는 초기화 때 한 번만 찾아 저장한다.
- [ ] 큰 스토리 JSON을 반복해서 다시 읽는 구간을 측정하고 필요할 때 캐시한다.

현재 프로젝트에서는 P0~P2가 끝나기 전까지 이 작업을 먼저 진행하지 않는다.

---

## 자동 테스트 후보

### EditMode 테스트

- [ ] 일반 능력치와 캐릭터 주요 능력치의 훈련 범위
- [ ] 능력치 최대 100 제한
- [ ] 시너지 능력치가 포함된 베네핏 계산
- [ ] 같은 순위 입력과 seed에서 같은 결과 생성
- [ ] 단계별 생존 인원 66 → 48 → 30 → 18 → 6
- [ ] 공통·캐릭터·탈락·데뷔 스토리 시작 ID
- [ ] 저장 데이터 이전 버전 보정

### PlayMode 테스트

- [ ] 새 게임 → 캐릭터 선택 → 홈 진입
- [ ] 스케줄 → 훈련 결과 → 다음 루틴
- [ ] 두 번 연속 리듬 게임 후 판정 배열 초기화
- [ ] 순위 표시와 탈락 분기 일치
- [ ] UI 반복 생성·제거 후 이벤트 중복 없음

---

## 추천 커밋 순서

1. `fix: reuse a single ranking result per stage`
2. `fix: reset rhythm result state between songs`
3. `fix: guard rhythm events and note queues`
4. `fix: validate required game data on startup`
5. `refactor: extract training and benefit calculations`
6. `refactor: introduce explicit game flow states`
7. `refactor: split ranking calculation from persistence`
8. `refactor: split story routing from presentation`
9. `refactor: validate UI prefab bindings`
10. `refactor: version and validate save data`
11. `chore: normalize source encoding and remove dead scripts`

## 가장 먼저 할 세 가지

1. 순위 결과를 한 번만 생성해 화면과 탈락 판정에서 공유한다.
2. 경연 시작 시 판정 배열을 초기화하고 결과 화면에 Miss까지 표시한다.
3. 리듬 이벤트와 노트 큐에 null·빈 상태 검사를 추가한다.

이 세 작업은 구조 개선보다 먼저 처리해야 하는 **실제 플레이 결과의 신뢰성 문제**다.
