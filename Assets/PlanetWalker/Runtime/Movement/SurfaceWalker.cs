using UnityEngine;

namespace PlanetWalker
{
    /// <summary>
    /// 곡면 위를 걷는 캐릭터. 지면 검사와 Rigidbody 적용만 맡고, 속도 계산은 WalkerMotor가 한다.
    /// 피벗은 캡슐의 발밑에 있다고 가정한다.
    /// </summary>
    [RequireComponent(typeof(GravityBody), typeof(CapsuleCollider), typeof(PlayerInputReader))]
    public sealed class SurfaceWalker : MonoBehaviour
    {
        // 점프 직후에는 발이 아직 지면 근처라 바로 착지로 판정되므로 잠시 검사를 쉰다.
        private const float GroundIgnoreTimeAfterJump = 0.15f;

        // 시작 위치에서 지면과 겹치면 SphereCast가 그 지면을 무시하므로 캡슐보다 작게 쏜다.
        private const float ProbeRadiusRatio = 0.9f;

        [SerializeField] private WalkerConfig config;

        private Rigidbody body;
        private CapsuleCollider capsule;
        private GravityBody gravityBody;
        private PlayerInputReader input;
        private WalkerMotor motor;

        private Vector3 heading;
        private Vector3 steepNormal;
        private float groundIgnoreTimer;

        public GroundContact Ground { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            capsule = GetComponent<CapsuleCollider>();
            gravityBody = GetComponent<GravityBody>();
            input = GetComponent<PlayerInputReader>();

            if (config == null)
            {
                Debug.LogError($"{name}: WalkerConfig가 지정되지 않았습니다.", this);
                enabled = false;
                return;
            }

            motor = new WalkerMotor(config);
            heading = transform.forward;

            // 회전은 직접 계산하므로 충돌로 넘어지지 않게 막는다.
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;
            Vector3 up = gravityBody.Up;
            Vector3 gravity = gravityBody.Gravity;

            groundIgnoreTimer -= deltaTime;
            Ground = groundIgnoreTimer > 0f ? GroundContact.None : ProbeGround(up);

            heading = SurfaceMath.HeadingOnSurface(heading, up);
            heading = SurfaceMath.Turn(heading, up, input.Turn * config.TurnSpeed * deltaTime);

            Vector3 velocity = motor.NextVelocity(
                body.GetVelocity(), heading, up, Ground, steepNormal, input.Forward, deltaTime);

            if (Ground.IsWalkable)
            {
                if (input.ConsumeJump())
                {
                    velocity = motor.Jump(velocity, up, gravity.magnitude);
                    groundIgnoreTimer = GroundIgnoreTimeAfterJump;
                }
                else
                {
                    // 걸을 수 있는 경사에서 가만히 있을 때 미끄러지지 않도록 경사 방향 중력을 상쇄한다.
                    Vector3 downhill = Vector3.ProjectOnPlane(gravity, Ground.Normal);
                    body.AddForce(-downhill, ForceMode.Acceleration);
                }
            }

            body.SetVelocity(velocity);
            body.MoveRotation(Quaternion.LookRotation(heading, up));

            // 충돌 콜백은 FixedUpdate 다음에 오므로 다음 스텝에 쓸 값을 새로 모은다.
            steepNormal = Vector3.zero;
        }

        private void OnCollisionEnter(Collision collision) => CollectSteepNormals(collision);

        private void OnCollisionStay(Collision collision) => CollectSteepNormals(collision);

        private GroundContact ProbeGround(Vector3 up)
        {
            float probeRadius = capsule.radius * ProbeRadiusRatio;
            Vector3 origin = body.position + up * capsule.radius;
            float distance = capsule.radius - probeRadius + config.GroundProbeDistance;

            bool hasHit = Physics.SphereCast(
                origin, probeRadius, -up, out RaycastHit hit, distance,
                config.GroundMask, QueryTriggerInteraction.Ignore);

            return hasHit
                ? GroundContact.FromNormal(hit.normal, up, config.MaxSlopeAngle)
                : GroundContact.None;
        }

        private void CollectSteepNormals(Collision collision)
        {
            if (!enabled)
            {
                return;
            }

            // 움직이는 물체는 벽으로 취급하지 않아야 밀 수 있다.
            if (collision.rigidbody != null && !collision.rigidbody.isKinematic)
            {
                return;
            }

            Vector3 up = gravityBody.Up;
            for (int i = 0; i < collision.contactCount; i++)
            {
                Vector3 normal = collision.GetContact(i).normal;
                bool isCeiling = Vector3.Dot(normal, up) < -0.1f;
                if (!isCeiling && Vector3.Angle(normal, up) > config.MaxSlopeAngle)
                {
                    steepNormal += normal;
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || body == null)
            {
                return;
            }

            Gizmos.color = Ground.IsWalkable ? Color.green : Color.red;
            Gizmos.DrawRay(body.position, Ground.Normal * 2f);
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(body.position, heading * 2f);
        }
    }
}
