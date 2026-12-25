# Planet Walker

구형 행성 위를 걷고 점프하는 캐릭터 이동 샘플입니다. 물체마다 다른 방향의 중력을 적용하고, 경사에 따라 이동을 제한합니다.

〔제출 전 교체: 플레이 영상 링크 또는 GIF〕

- **환경:** Unity 2022.3 LTS, Built-in 렌더 파이프라인
- **외부 에셋:** 없음 (Unity 기본 도형만 사용)

## 실행 방법

1. Unity Hub에서 이 폴더를 프로젝트로 엽니다.
2. `Assets/PlanetWalker/Demo/PlanetWalkerDemo` 씬을 엽니다. 씬이 없으면 상단 메뉴 `Tools > Planet Walker > Create Demo Scene`으로 만듭니다.
3. Play를 누릅니다.

조작은 `W/S` 이동, `A/D` 회전, `Space` 점프입니다. 파란 경사(30°)는 걸어 올라갈 수 있고, 빨간 경사(70°)는 막힙니다.

## 먼저 볼 파일

| 파일 | 볼 내용 |
|---|---|
| [`WalkerMotor.cs`](Assets/PlanetWalker/Runtime/Movement/WalkerMotor.cs) | 지면과 공중의 속도 계산 규칙 |
| [`SurfaceWalker.cs`](Assets/PlanetWalker/Runtime/Movement/SurfaceWalker.cs) | 지면 검사, 가파른 면 처리, Rigidbody 적용 |
| [`WalkerMotorTests.cs`](Assets/PlanetWalker/Tests/EditMode/WalkerMotorTests.cs) | 극점을 지나 행성을 한 바퀴 도는 테스트 |

## 구조

```
GravitySource ──▶ GravityBody ──▶ SurfaceWalker ──▶ WalkerMotor
(중력 방향 계산)   (물체별 적용)    (물리 엔진 연결)    (속도 계산, 순수 C#)
                                      ▲
                               PlayerInputReader
```

`GravitySource`를 상속하면 이동 코드를 고치지 않고 다른 모양의 중력을 추가할 수 있습니다.

## 설계 판단

**`Physics.gravity`를 바꾸지 않은 이유**
씬 전체가 공유하는 값이라 캐릭터 위치에 맞춰 바꾸면 행성 반대편 상자의 중력까지 바뀝니다. 그래서 물체마다 `AddForce`로 중력을 적용했습니다. 질량에 따라 낙하 속도가 달라지지 않도록 `ForceMode.Acceleration`을 사용합니다.

**진행 방향을 벡터로 보관한 이유**
오일러 각이나 위도/경도로 방향을 관리하면 극점에서 방향이 급격히 바뀔 수 있습니다. 매 스텝 이전 진행 방향을 현재 접평면에 투영해 이 문제를 피했습니다.

**속도 계산을 `WalkerMotor`로 분리한 이유**
이동 규칙을 물리 씬 없이 빠르게 테스트하기 위해서입니다. `SurfaceWalker`는 물리 엔진과 연결하는 일만 맡습니다.

**경사 방향 중력을 상쇄한 이유**
벽에 매달리지 않도록 캡슐의 마찰을 0으로 두면, 완만한 경사에서도 미끄러집니다. 걸을 수 있는 경사에서만 경사 방향 중력을 상쇄해 두 조건을 함께 만족시켰습니다.

## 테스트

`Window > General > Test Runner > EditMode`에서 11개 테스트를 실행할 수 있습니다. 중력 감쇠, 경사 제한, 점프 높이, 극점 통과를 확인합니다.

## 한계와 개선 방향

- 중력원은 물체마다 하나만 지정할 수 있습니다. 여러 행성을 오가려면 중력원을 전환하거나 합치는 규칙이 필요합니다.
- 계단처럼 낮은 턱을 자동으로 오르는 처리는 없습니다.
- 움직이는 발판의 속도는 캐릭터에 반영되지 않습니다.
- 매우 큰 행성에서는 `float` 좌표의 정밀도가 떨어지므로 원점 이동(floating origin)이 필요합니다.

## 작성 범위

공개된 일반 기법으로 새로 작성한 개인 샘플입니다. 초안 작성에 AI 도구를 사용했습니다.
〔제출 전 교체: 직접 검토하고 수정한 부분〕
