# Planet Walker

구형 행성 위를 걷고 점프하는 캐릭터 이동 샘플입니다. 물체마다 다른 방향의 중력을 적용하고, 경사에 따라 이동을 제한합니다.

〔제출 전 교체: 플레이 영상 링크 또는 GIF〕

- **환경:** Unity 2022.3 LTS, Built-in 렌더 파이프라인
- **외부 에셋:** 없음 (Unity 기본 도형만 사용)

## 핵심 코드

### 1. 물체마다 다른 방향의 중력 적용

행성 중심 방향의 중력을 물체별로 계산합니다. `Physics.gravity`는 씬 전체가 공유하는 값이라, 캐릭터에 맞춰 바꾸면 행성 반대편 물체의 중력까지 바뀌기 때문입니다.

```csharp
private void FixedUpdate()
{
    // Acceleration 모드는 질량을 무시한다. 기본값(Force)이면 무거운 물체가 더 느리게 떨어진다.
    body.AddForce(Gravity, ForceMode.Acceleration);
}
```

[GravityBody.cs](Assets/PlanetWalker/Runtime/Gravity/GravityBody.cs)

### 2. 극점에서도 뒤집히지 않는 방향 계산

이전 진행 방향을 현재 위치의 접평면에 투영합니다. 오일러 각이나 위도/경도로 관리하면 극점에서 방향이 급격히 바뀔 수 있어 벡터로 보관합니다.

```csharp
public static Vector3 HeadingOnSurface(Vector3 heading, Vector3 up)
{
    Vector3 tangent = Vector3.ProjectOnPlane(heading, up).normalized;
    if (tangent != Vector3.zero)
    {
        return tangent;
    }

    // heading이 up과 평행하면 접평면 위의 아무 방향이나 고른다.
    Vector3 helper = Mathf.Abs(up.y) < 0.9f ? Vector3.up : Vector3.right;
    return Vector3.Cross(up, helper).normalized;
}
```

[SurfaceMath.cs](Assets/PlanetWalker/Runtime/Movement/SurfaceMath.cs)

### 3. 지면을 따라가는 이동

이동 방향을 지면에 맞춰 기울이고, 가파른 면으로 파고드는 속도는 제거합니다. 물리 씬 없이 테스트할 수 있도록 속도 계산만 별도 클래스로 분리했습니다.

```csharp
// 지면을 따라 움직여야 오르막에서 파고들거나 내리막에서 뜨지 않는다.
Vector3 direction = Vector3.ProjectOnPlane(heading, groundNormal).normalized;
Vector3 target = direction * (forwardInput * config.MoveSpeed);
target = SurfaceMath.RemoveVelocityInto(target, steepNormal, up);

Vector3 along = Vector3.MoveTowards(
    Vector3.ProjectOnPlane(velocity, groundNormal), target,
    config.GroundAcceleration * deltaTime);
```

[WalkerMotor.cs](Assets/PlanetWalker/Runtime/Movement/WalkerMotor.cs)

### 4. 경사에서 미끄러짐 방지

벽에 매달리지 않도록 캡슐의 마찰을 0으로 두면 완만한 경사에서도 미끄러집니다. 걸을 수 있는 경사에서만 경사 방향 중력을 상쇄해 두 문제를 함께 해결했습니다.

```csharp
// 걸을 수 있는 경사에서 가만히 있을 때 미끄러지지 않도록 경사 방향 중력을 상쇄한다.
Vector3 downhill = Vector3.ProjectOnPlane(gravity, Ground.Normal);
body.AddForce(-downhill, ForceMode.Acceleration);
```

[SurfaceWalker.cs](Assets/PlanetWalker/Runtime/Movement/SurfaceWalker.cs)

## 구조

```
GravitySource ──▶ GravityBody ──▶ SurfaceWalker ──▶ WalkerMotor
(중력 방향 계산)   (물체별 적용)    (물리 엔진 연결)    (속도 계산, 순수 C#)
                                      ▲
                               PlayerInputReader
```

`GravitySource`를 상속하면 이동 코드를 고치지 않고 다른 모양의 중력을 추가할 수 있습니다.

## 테스트

EditMode 테스트 11개로 중력 감쇠, 경사 제한, 점프 높이를 확인합니다. [극점을 지나 행성을 한 바퀴 돌아 출발점으로 돌아오는 테스트](Assets/PlanetWalker/Tests/EditMode/WalkerMotorTests.cs)도 있습니다.
`Window > General > Test Runner > EditMode`에서 실행합니다.

## 실행 방법

1. Unity Hub에서 이 폴더를 프로젝트로 엽니다.
2. `Assets/PlanetWalker/Demo/PlanetWalkerDemo` 씬을 엽니다. 씬이 없으면 상단 메뉴 `Tools > Planet Walker > Create Demo Scene`으로 만듭니다.
3. Play를 누릅니다.

조작은 `W/S` 이동, `A/D` 회전, `Space` 점프입니다. 파란 경사(30°)는 걸어 올라갈 수 있고, 빨간 경사(70°)는 막힙니다.

## 한계와 개선 방향

- 중력원은 물체마다 하나만 지정할 수 있습니다. 여러 행성을 오가려면 중력원을 전환하거나 합치는 규칙이 필요합니다.
- 계단처럼 낮은 턱을 자동으로 오르는 처리는 없습니다.
- 움직이는 발판의 속도는 캐릭터에 반영되지 않습니다.
- 매우 큰 행성에서는 `float` 좌표의 정밀도가 떨어지므로 원점 이동(floating origin)이 필요합니다.

## 작성 범위

공개된 일반 기법으로 새로 작성한 개인 샘플입니다. 초안 작성에 AI 도구를 사용했습니다.
〔제출 전 교체: 직접 검토하고 수정한 부분〕
