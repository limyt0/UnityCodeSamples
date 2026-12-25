using UnityEngine;

namespace PlanetWalker
{
    /// <summary>
    /// 입력과 지면 상태로 다음 속도를 계산한다.
    /// MonoBehaviour에서 분리해 물리 씬 없이 이동 규칙을 테스트한다.
    /// </summary>
    public sealed class WalkerMotor
    {
        private readonly WalkerConfig config;

        public WalkerMotor(WalkerConfig config)
        {
            this.config = config;
        }

        /// <param name="steepNormal">닿아 있는 가파른 면의 법선. 없으면 Vector3.zero.</param>
        public Vector3 NextVelocity(
            Vector3 velocity, Vector3 heading, Vector3 up,
            GroundContact ground, Vector3 steepNormal, float forwardInput, float deltaTime)
        {
            return ground.IsWalkable
                ? MoveOnGround(velocity, heading, up, ground.Normal, steepNormal, forwardInput, deltaTime)
                : MoveInAir(velocity, heading, up, steepNormal, forwardInput, deltaTime);
        }

        /// <summary>목표 높이까지 오르는 데 필요한 속도로 위쪽 속도를 바꾼다. (v = √2gh)</summary>
        public Vector3 Jump(Vector3 velocity, Vector3 up, float gravityStrength)
        {
            float jumpSpeed = Mathf.Sqrt(2f * gravityStrength * config.JumpHeight);
            return Vector3.ProjectOnPlane(velocity, up) + up * jumpSpeed;
        }

        private Vector3 MoveOnGround(
            Vector3 velocity, Vector3 heading, Vector3 up, Vector3 groundNormal,
            Vector3 steepNormal, float forwardInput, float deltaTime)
        {
            // 지면을 따라 움직여야 오르막에서 파고들거나 내리막에서 뜨지 않는다.
            Vector3 direction = Vector3.ProjectOnPlane(heading, groundNormal).normalized;
            Vector3 target = direction * (forwardInput * config.MoveSpeed);
            target = SurfaceMath.RemoveVelocityInto(target, steepNormal, up);

            Vector3 along = Vector3.MoveTowards(
                Vector3.ProjectOnPlane(velocity, groundNormal), target,
                config.GroundAcceleration * deltaTime);

            // 튀어 오르는 속도는 버리고, 지면으로 내려가는 속도만 유지한다.
            float intoGround = Mathf.Min(Vector3.Dot(velocity, groundNormal), 0f);
            return along + groundNormal * intoGround;
        }

        private Vector3 MoveInAir(
            Vector3 velocity, Vector3 heading, Vector3 up,
            Vector3 steepNormal, float forwardInput, float deltaTime)
        {
            // 입력이 없으면 관성을 유지한다.
            if (Mathf.Approximately(forwardInput, 0f))
            {
                return velocity;
            }

            Vector3 horizontal = Vector3.ProjectOnPlane(velocity, up);
            Vector3 vertical = velocity - horizontal;
            Vector3 target = heading * (forwardInput * config.MoveSpeed);

            horizontal = Vector3.MoveTowards(horizontal, target, config.AirAcceleration * deltaTime);
            horizontal = SurfaceMath.RemoveVelocityInto(horizontal, steepNormal, up);
            return horizontal + vertical;
        }
    }
}
