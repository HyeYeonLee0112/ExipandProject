# EXIPAND PROJECT 코드 역공학 문서

> 이 문서는 현재 코드가 실제로 어떻게 실행되는지 따라가기 위한 지도다. 개선 작업은 [리팩터링 체크리스트](03_REFACTORING_CHECKLIST.md)에 분리했다.

## 한 줄 요약

Unity 씬 하나를 계속 유지한 채, `Managers`가 게임 상태·데이터·스토리·순위·UI를 전역으로 제공하고 UI 프리팹을 교체하면서 육성 루틴과 리듬 게임을 진행하는 구조다.

## 1. 먼저 볼 전체 흐름

```mermaid
flowchart TD
    A["GameScene.unity 시작"] --> B["Managers 생성 및 유지"]
    B --> C["JSON 데이터 로드"]
    C --> D["GameManager 초기화"]
    D --> E["타이틀 UI"]
    E --> F["새 게임"]
    F --> G["스토리"]
    G --> H["캐릭터 선택과 튜토리얼"]
    H --> I["홈과 주간 훈련"]
    I --> J["스토리·곡 선택"]
    J --> K["리듬 게임"]
    K --> L["결과와 베네핏"]
    L --> M["순위·탈락 판정"]
    M -->|"생존"| I
    M -->|"탈락/최종"| N["엔딩 스토리와 크레딧"]
```

## 2. 프로젝트 실행점

빌드에 등록된 Unity 씬은 `Assets/Scenes/GameScene.unity` 하나다. 타이틀, 홈, 스토리, 순위 화면은 별도 Unity 씬이 아니라 이 씬 위에 생성되는 UI 프리팹이다.

### `Managers.cs`

`Managers`는 게임에서 공용으로 사용하는 기능의 입구다.

| 접근 | 실제 객체 | 역할 |
| --- | --- | --- |
| `Managers.Game` | `GameManagerEx` | 진행 상태, 루틴, 능력치, 저장 |
| `Managers.Data` | `DataManager` | JSON 데이터 로드와 보관 |
| `Managers.UI` | `UIManager` | 장면 UI와 팝업 생성·제거 |
| `Managers.Resource` | `ResourceManager` | `Resources` 에셋 로드 |
| `Managers.Story` | `StoryManager` | 대사 흐름과 캐릭터 스토리 |
| `Managers.Rank` | `RankManager` | 66명 순위와 탈락자 계산 |
| `Managers.Sound` | `SoundManager` | BGM과 효과음 |
| `Managers.Input` | `InputManager` | 키 입력 이벤트 전달 |

실행 순서는 다음과 같다.

1. `Managers.Start()`가 저장 경로를 만든다.
2. `DataManager.Init()`이 `Resources/2Data/Json`의 데이터를 읽는다.
3. `SoundManager`, `GameManagerEx`, `RankManager`를 초기화한다.
4. `@Scene` 오브젝트가 없으면 만들고 `GameScene`을 붙인다.
5. `GameScene`이 데이터 로드를 기다린 뒤 타이틀 UI를 보여 준다.

`@Managers`, `@Scene`, `@UI_Root`는 `DontDestroyOnLoad`로 유지된다.

## 3. 데이터가 들어오는 경로

```text
Resources/2Data/Json/*.json
  → ResourceManager.Load<TextAsset>()
  → DataManager.LoadData<T>()
  → JsonUtility.FromJson<T>()
  → DataManager의 Dictionary 또는 데이터 객체
```

| JSON | 사용하는 곳 | 내용 |
| --- | --- | --- |
| `StartData.json` | `GameManagerEx.StartNewGame()` | 시작 스테이지와 루틴 |
| `ValanceData.json` | 훈련·리듬·순위 | 판정 범위, 점수, 탈락 기준, 훈련 증가량 |
| `CharacterData.json` | 캐릭터 선택·스토리·UI | 이름, 콘셉트, 주요 능력치, 이미지 경로 |
| `SongData.json` | 곡 선택·리듬 게임 | 곡 이름, BPM, 콘셉트, 시너지 능력치 |
| `StoryData.json` | 공통 스토리 | 대사, 화자, 배경, 캐릭터 위치 |
| 캐릭터별 `*Data.json` | 캐릭터 스토리 | 선택 캐릭터 전용 대사 |
| `RankingData.json` | 순위 발표 | 참가자 이름과 탈락자 기록 |
| `Songs/*.json` | 리듬 게임 | 노트 시간과 레인 |

문자열로 저장된 캐릭터, 콘셉트, 능력치는 로드 직후 C# enum으로 변환된다.

## 4. 새 게임부터 첫 훈련까지

### 실제 입력 예시: “지안을 선택하고 보컬을 훈련한다”

1. `UI_TitleScene.StartButton()`이 `GameManagerEx.StartNewGame()`을 부른다.
2. 새 `GameData`에 스테이지 1, 3주, 7월 1일, 빈 능력치 배열을 설정한다.
3. 도입 스토리 UI인 `UI_StoryScene`을 연다.
4. 첫 스토리가 끝나면 `UI_Character`로 이동한다.
5. `UI_Character.ConfirmSelection()`이 지안 데이터를 `MainCharacter`에 넣는다.
6. 홈 화면과 튜토리얼 팝업을 연다.
7. `SubUI_Schedule`에서 월~금 훈련 과목을 `Subjects` 배열에 저장한다.
8. `UI_Training`이 각 과목에 대해 `GameManagerEx.Training()`을 호출한다.
9. 지안의 첫 주요 능력치인 보컬에는 일반 훈련보다 높은 증가 범위를 적용한다.
10. 훈련 결과 확인이 끝나면 `RoutineExcute()`가 다음 진행 화면을 정한다.

## 5. 게임 진행을 결정하는 상태

`GameManagerEx`의 핵심 상태는 `GameData`에 들어 있다.

| 상태 | 의미 |
| --- | --- |
| `Stage` | 현재 경연 단계 |
| `Routine` | 경연 안에서 현재 진행할 순서 |
| `Week` | 다음 경연까지 남은 주 |
| `StoryStage` | 현재 스토리 회차 |
| `Stats` | 6개 육성 능력치 |
| `PreBenefit`, `CurBenefit` | 이전·현재 누적 베네핏 |
| `MainCharacter` | 선택한 연습생 |
| `SongID`, `PlayableSong` | 선택 곡과 남은 후보곡 |
| `HasCompletedOnboarding` | 캐릭터 선택과 튜토리얼 완료 여부 |

`RoutineExcute()`는 `Routine` 값을 확인해 순위 발표, 곡 선택, 홈, 스토리, 리듬 게임 중 다음 화면을 연다. `Stage == 5`부터는 최종 순위와 데뷔·탈락 스토리, 크레딧 순서로 전환한다.

## 6. UI가 만들어지는 방식

`UIManager`는 `Resources/1Prefabs/UI` 아래 프리팹을 경로 문자열로 불러온다.

- 장면 UI: 한 번에 하나를 `_sceneUI`에 보관한다.
- 팝업 UI: 스택에 쌓아 가장 나중에 연 팝업부터 닫는다.
- 생성된 UI는 `@UI_Root` 아래에 둔다.

### enum 이름 기반 바인딩

각 UI 클래스의 내부 enum 이름은 프리팹 자식 오브젝트 이름과 연결된다.

```text
UI_Home.Texts.DateText
  → 프리팹 안에서 이름이 DateText인 TextMeshProUGUI 검색
  → _objects 딕셔너리에 저장
  → GetText(index)로 사용
```

이 규칙 덕분에 Inspector 필드를 일일이 연결하지 않아도 되지만, enum과 프리팹의 이름이 다르면 실행 중에 찾지 못한다.

## 7. 스토리 실행 흐름

`StoryManager`는 현재 대사 ID를 보관하고, `UI_StoryScene`은 그 ID의 데이터를 화면에 그린다.

```mermaid
sequenceDiagram
    participant UI as UI_StoryScene
    participant SM as StoryManager
    participant DM as DataManager
    participant RM as ResourceManager

    UI->>SM: 현재 회차의 시작 ID 요청
    SM->>DM: 공통/캐릭터 스토리 Dictionary 갱신
    UI->>SM: Line 조회
    SM-->>UI: DialogueData
    UI->>RM: 배경과 캐릭터 이미지 로드
    UI-->>UI: 이름·대사·좌우 인물 표시
    UI->>SM: NextLine 또는 PrevLine
```

스토리 ID는 회차를 구분한다.

- `1001`, `2001` 등: 회차별 일반 스토리
- `1`부터 시작: 중간 탈락 캐릭터 스토리
- `7001`: 최종 데뷔 스토리
- `8001`: 최종 탈락 스토리

`UI_StoryScene`은 대사 로그, 배경 교체, 좌우 캐릭터, 앞·뒤 이동, 스킵과 설정 패널도 함께 처리한다.

## 8. 리듬 게임 실행 흐름

리듬 게임의 중심은 `GameScene`이다.

```mermaid
sequenceDiagram
    participant GM as GameManagerEx
    participant GS as GameScene
    participant DM as DataManager
    participant IM as InputManager
    participant NC as NoteController
    participant UI as UI_RythmGameScene

    GM->>GS: RythmInitAction
    GS->>DM: 선택 곡 노트 JSON 로드
    GS->>GS: 큐·점수·시간 초기화
    GS->>GS: 노트 시간에 맞춰 프리팹 생성
    IM->>GS: D/F/J/K 입력 전달
    GS->>NC: 레인 맨 앞 노트 확인
    GS->>GS: Perfect/Good/Bad 판정과 점수 계산
    NC->>GS: 판정 구역을 벗어나면 Miss 알림
    GS->>UI: 판정·콤보·점수 갱신
    GS->>GM: 종료 후 베네핏 누적
```

레인별 `Queue<NoteController>`는 같은 레인에서 가장 먼저 도착한 노트부터 판정하기 위해 사용한다. 노트의 목표 시간과 현재 게임 시간 차이가 작을수록 높은 판정을 받는다.

## 9. 베네핏과 순위

### 베네핏

`CalculateBenefit()`은 여섯 능력치를 합치면서 선택 곡의 주요 능력치에 1.5배를 적용한 뒤 평균을 낸다. 이 값과 리듬 게임 점수를 곱해 현재 베네핏에 더한다.

### 순위

`UI_Ranking`이 열리면 `RankManager.CreateDummyRankingData()`가 최대 66명의 순위를 만든다.

1. 현재 단계의 생존 인원과 탈락 기준을 읽는다.
2. 플레이어 베네핏으로 플레이어 순위를 정한다.
3. NPC에게 플레이어 베네핏 주변의 임의 값을 준다.
4. 주요 캐릭터와 일반 NPC를 정해진 규칙에 따라 배치한다.
5. 이번 단계의 탈락자를 `RankingData.eliminatedEntries`에 기록한다.
6. `UI_Ranking`이 낮은 순위부터 페이지 단위로 보여 준 뒤 상위 6명을 표시한다.

## 10. 저장과 불러오기

`GameManagerEx.SaveGame()`은 `GameData`를 JSON으로 바꿔 다음 경로에 저장한다.

```text
Application.persistentDataPath/SaveData.json
```

`LoadGame()`은 파일을 다시 `GameData`로 읽고 캐릭터 enum을 복구한 뒤 홈 UI를 연다. 저장 대상에는 게임 진행, 능력치, 캐릭터, 곡, 음량, 온보딩 상태가 포함된다.

## 11. 개발용 도구

`Assets/Scripts/Editor/RhythmNoteEditor.cs`는 Unity 메뉴의 리듬 노트 편집기다.

- 음악 재생과 속도 조절
- 키 입력으로 레인별 노트 생성
- BPM 기준 스냅
- 노트 이동·삭제
- 실행 취소와 다시 실행
- 리듬 노트 JSON 저장과 불러오기

`DownloadJson.cs`는 외부 JSON을 받아 프로젝트 데이터 폴더에 저장하는 편집기 도구다.

## 12. 코드에서 확인되는 주의 지점

- `GameManagerEx`, `RankManager`, `StoryManager`, `UI_StoryScene`, `UI_Ranking`에 많은 역할이 모여 있다.
- 여러 시스템이 `Managers.*`를 직접 호출하므로 서로 강하게 연결되어 있다.
- 순위는 무작위로 계산되며, 화면 표시와 탈락 확인 과정에서 다시 계산되는 경로가 있다.
- 리듬 판정 배열과 일부 정적 이벤트의 생명주기를 주의해야 한다.
- 일부 소스의 한글 주석이 깨져 있어 파일 인코딩을 통일할 필요가 있다.

구체적인 수정 순서와 완료 기준은 리팩터링 문서에 정리했다.

## 13. 추천 코드 읽기 순서

1. `Managers/Managers.cs` — 전체 시스템 생성과 진입점
2. `Managers/GameManagerEx.cs` — 게임 상태와 루틴
3. `UI/Scene/UI_TitleScene.cs` — 새 게임 시작
4. `UI/Scene/UI_Character.cs` — 캐릭터 선택
5. `UI/Popup/UI_Home/SubUI_Schedule.cs` — 훈련 일정 입력
6. `Scenes/GameScene.cs`와 `NoteController.cs` — 리듬 게임
7. `Managers/RankManager.cs`와 `UI_Ranking.cs` — 순위와 탈락
8. `Managers/StoryManager.cs`와 `UI_StoryScene.cs` — 스토리
9. `UI/UI_Base.cs`, `UIManager.cs`, `ResourceManager.cs` — 공통 기반

처음 읽을 때는 `Editor` 폴더와 외부 에셋 코드를 건너뛰어도 게임 실행 흐름을 이해하는 데 문제가 없다.

## 14. 이해 확인 질문

- 새 게임에서 캐릭터 선택 화면으로 이동시키는 조건은 무엇인가?
- `Routine` 값이 바뀌면 어떤 UI가 열리는가?
- 리듬 노트가 Miss로 처리되는 시점은 언제인가?
- 캐릭터 능력치가 경연 베네핏에 어떻게 반영되는가?
- 화면에 표시한 순위와 실제 탈락 판정이 같은 계산 결과를 쓰는가?
