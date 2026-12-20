# 런타임 구조

## 판과 프레임

```mermaid
flowchart TD
    C[MatchController] --> G[UltimateGamePlay]
    G --> S[UltimateSimulationManager]
    S --> M[MatchSession]
    M --> D[MeasureDirector · Timeline]
    D --> N[FlowNode]
    I[InputPlaneSubSystem] --> N
    N --> Q[StepScheduler]
    Q --> A[ActionEvent]
    A --> P[Symbol · Rigidbody]
    P --> O[SymbolToCellObserver]
    O --> B[Core.Board]
    B --> V[UICell]
    B --> C
    C --> W[WinSequence]
    W --> G
```

- 씬의 `MatchController`가 PlayerMeta 두 개로 Hero와 Enemy를 만들고 게임을 시작합니다. `UltimateGamePlay`는 재시작 전에 기존 연출을 취소하고 세션, 풀, 스킬, 활성 애니메이션을 정리합니다.
- `UltimateSimulationManager`가 Unity의 FixedUpdate와 Update를 받습니다. `MatchSession`의 수명은 NewGame부터 ClearGame까지입니다. 판에 속한 시계, 예약 작업, 기록, 생성한 마디 목록을 함께 관리합니다.
- FixedUpdate는 물리 전 로직, 예약 콜백, 액션 실행, 스텝 증가, 수동 물리 연산 순서입니다. 같은 스텝의 콜백은 나중에 등록한 순서, 액션은 등록 순서입니다. 한 콜백이 같은 스텝에 만든 액션은 그 스텝에서 실행됩니다.
- Update에서 시계를 보간하고 마디 경계를 넘으면 공격·수비를 교대합니다. 현재 설정은 한 스텝 0.02초, 한 마디 100스텝입니다. Timeline 실행 중 추가한 시뮬레이션 참여자는 다음 순회부터 실행됩니다.
- `SymbolToCellObserver`는 충돌 상태와 위치로 점유를 갱신합니다. 같은 칸에 여러 말이 있으면 먼저 도착한 말이 우선합니다. 보드의 인덱서는 `[y, x]`, 벡터는 `(x, y)`입니다.
- 승리 조건은 한 줄의 활성 칸이 세 개 이상이며 모두 같은 플레이어 소유인 경우입니다. 활성 칸이 네 개인 줄은 네 칸이 모두 필요합니다. 일반 프레임에서는 `TryGetWin`을 사용합니다. 승리한 줄만 복사하므로 이전 결과와 검사 버퍼가 섞이지 않습니다.
- 승리하면 `WinSequence`가 다음 마디 생성을 보류하고 카메라와 속도를 바꿉니다. 승리 연출 도중 새 게임을 시작하면 현재 시퀀스를 취소하고 이전 카메라와 속도를 복원합니다.

## 변경 예시

### 새 공격 패턴

1. `Assets/Resources/Measure`에서 비슷한 Timeline과 MeasureMeta의 입력 포트 및 플레이어 연결을 확인합니다.
2. 시간에 맞춰 실행할 처리는 `Node/`에서 예약하고 물리 상태 변경은 `Actions/`에서 실행합니다. `Measures/Measure.cs`의 RegisterStepEventTask가 마디 안의 상대 스텝을 전역 스텝으로 변환합니다.
3. `Players/Enemy.cs`의 선택 분기와 `Assets/Resources/Player/Enemy.asset`의 Skills를 확인합니다. 대상이 남지 않았을 때 이전 마디의 셀이나 스킬 파라미터가 재사용되지 않는지 확인합니다.
4. 시뮬레이션 순서는 Logic으로, 장면 연결과 재시작은 EditMode로 검증합니다.

### 승리 규칙

`Core/Board.cs`에서 줄의 구성을, `Core/Board.Extension.cs`에서 한 줄의 승자를 판정합니다. 규칙을 수정할 때는 `Assets/Tests/PlayMode/BoardTests.cs`에 같은 입력의 기대 결과를 추가합니다. 승리 카메라만 바꿀 때는 `WinSequence.cs`를 수정합니다.

## 검증 범위

Logic 검사는 예약 및 순회 코드를 게임과 공유합니다. 이 검사는 Unity 물리나 Timeline을 실행하지 않습니다. EditMode 통합 검사는 실제 게임 씬에서 재시작, 풀 반환, 승리와 연출 취소를 확인합니다. 실제 마우스 타이밍, 음향, 카메라 구도는 수동 플레이로도 확인합니다.
