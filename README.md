# LEapsTTT

Unity 2022.3.16f1로 만든 리듬 틱택토 게임입니다. 3×3으로 시작하는 판에서 두 플레이어가 번갈아 공격합니다. 마우스 왼쪽 버튼으로 말을 놓거나 타이밍에 맞춰 상대의 스킬에 대응합니다.

## 실행

Unity Hub에서 이 폴더를 열고 [SampleScene](Assets/Scenes/SampleScene.unity)을 재생합니다. 개발 중에는 F1으로 보드 정리, F2로 시뮬레이션 정지와 재개, F5로 재시작, F6으로 종료할 수 있습니다.

## 검증

PowerShell 7에서 저장소 루트를 기준으로 실행합니다.

```powershell
pwsh -File Tools/Check.ps1
pwsh -File Tools/Check.ps1 -Suite All -Isolated
```

첫 번째 명령은 .NET 8 SDK만 사용해 시뮬레이션을 검사합니다. 두 번째는 Windows에서 Unity 씬 테스트, PlayMode 테스트, 실제 Windows 빌드까지 실행합니다. Unity Hub 기본 경로와 설치 위치가 다르면 `-UnityPath`에 Unity.exe 경로를 전달합니다.

`-Isolated`는 실행할 때마다 로컬 앱 데이터의 `LEapsTTT/Checks` 아래에 별도 프로젝트를 만듭니다. 실행 중인 에디터와 동시에 검사할 때 유용합니다. 캐시와 결과물은 출력된 경로에 남으므로 반복 작업 시 디스크 사용량을 확인하세요. 에디터가 닫혀 있다면 이 옵션을 빼고 기존 프로젝트의 Library 캐시를 재사용할 수 있습니다.

작업별 진입점은 [AGENTS.md](AGENTS.md), 동작 순서와 확장 예시는 [런타임 구조](docs/runtime.md)를 참조하세요.
