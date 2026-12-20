# LEapsTTT 작업 안내

Unity 버전은 `ProjectSettings/ProjectVersion.txt`를 따릅니다. 실제 게임은 `Assets/Scenes/SampleScene.unity`에서 시작합니다. 아래 경로의 기준은 `Assets/Scripts/`입니다.

| 변경할 동작 | 먼저 읽을 파일 | 검증 |
| --- | --- | --- |
| 고정 스텝 예약, 콜백 순서 | `Simulation/StepScheduler.cs`, `Simulation/SimulationGroup.cs` | Logic |
| 셀, 활성 영역, 승리 조건 | `Core/Board.cs`, `Core/Board.Extension.cs` | PlayMode |
| 판 시작·종료, 공수 교대 | `System/UltimateGamePlay.cs`, `System/MatchSession.cs` | EditMode |
| 클릭과 AI 배치 | `Node/SimplePlaceAction.cs`, `Node/AutoSimplePlaceAction.cs`, `Players/Enemy.cs` | EditMode |
| 충돌과 점유 | `System/SubSystems/SymbolToCellObserver.cs`, `System/LightweightSystems/` | EditMode |
| 승리 연출, 화면 표시 | `MatchController.cs`, `WinSequence.cs`, `Map/UICell.cs` | EditMode |
| 풀과 객체 ID | `System/UltimatePrefabManager.cs`, `System/PrefabPoolable.cs` | EditMode |
| 에디터와 플레이어 경계 | `Assets/Editor/GameBuild.cs` (저장소 루트 기준) | Build |

## 작은 변경을 검증하는 방법

- `pwsh -File Tools/Check.ps1 -Suite Logic`은 Unity가 필요 없습니다. Scripts, Tests, Editor의 스크립트와 어셈블리 정의 파일에 .meta가 있는지, GUID가 중복되는지 확인하고 실제 시뮬레이션 소스를 .NET 8로 컴파일합니다. 새 규칙의 예제는 `Tools/LogicChecks/Program.cs`에 추가합니다.
- `pwsh -File Tools/Check.ps1 -Suite PlayMode`는 `Assets/Tests/PlayMode`의 Core 테스트를 실행합니다.
- `pwsh -File Tools/Check.ps1 -Suite EditMode`는 에디터에서 실제 Play 모드에 들어갑니다. 씬을 이용하는 검사는 `Assets/Tests/Editor/MatchLifecycleTests.cs`에 있습니다.
- `pwsh -File Tools/Check.ps1 -Suite Build`는 `Builds/Windows/TicTacToe.exe`를 만듭니다. `-Suite All`은 위 검사를 순서대로 실행합니다.
- 에디터가 작업 폴더를 사용 중이면 `-Isolated`를 붙입니다. 출력된 폴더의 `Logs/Checks`에서 실행별 XML과 로그를 확인합니다. 실패하면 먼저 첫 번째 컴파일 오류 또는 실패한 테스트의 스택을 확인합니다.

## 경계와 호환성

- `TTT.Simulation`은 Unity에 의존하지 않습니다. 스텝을 명시적으로 전달합니다. MonoBehaviour, Time, 씬 검색은 어댑터에 둡니다.
- `Core`는 보드와 이벤트를 담당합니다. 이 어셈블리에서 Assembly-CSharp에 정의된 매니저를 직접 참조할 수 없습니다.
- 경로를 변경할 때 Unity의 `.meta`도 함께 옮깁니다. 필드 이름 변경은 직렬화된 씬과 프리팹을 확인하고 필요하면 FormerlySerializedAs를 사용합니다. SerializeReference로 연결된 노드의 타입·네임스페이스·어셈블리를 바꾸면 Timeline 데이터도 확인합니다.
- Editor API는 Editor 폴더 또는 `#if UNITY_EDITOR` 안에 둡니다. 새 에셋의 `.meta`가 누락되지 않았는지 확인합니다. Library, Temp, Logs, Builds와 IDE 생성 파일은 코드 변경에 포함하지 않습니다.
- 입력 구독은 노드가 끝날 때 해제합니다. 예약 작업은 해당 판이 끝날 때 만료되어야 합니다. 풀 객체의 지연 콜백은 반환 시 중지합니다.

자세한 순서와 변경 예시는 [docs/runtime.md](docs/runtime.md)에 있습니다.
