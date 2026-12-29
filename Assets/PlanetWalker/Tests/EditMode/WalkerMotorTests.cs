using NUnit.Framework;
using UnityEngine;

namespace PlanetWalker.Tests
{
    public sealed class WalkerMotorTests
    {
        private const float DeltaTime = 0.02f;
        private const float Gravity = 9.81f;

        private WalkerConfig config;
        private WalkerMotor motor;

        [SetUp]
        public void SetUp()
        {
            config = ScriptableObject.CreateInstance<WalkerConfig>();
            motor = new WalkerMotor(config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(config);
        }

        /// <summary>최대 경사보다 가파른 면은 걸을 수 없다.</summary>
        [Test]
        public void GroundContact_SteeperThanLimit_IsNotWalkable()
        {
            Assert.That(GroundAtSlope(config.MaxSlopeAngle - 1f).IsWalkable, Is.True);
            Assert.That(GroundAtSlope(config.MaxSlopeAngle + 1f).IsWalkable, Is.False);
        }

        /// <summary>오르막에서는 지면을 따라 최고 속도로 이동한다.</summary>
        [Test]
        public void NextVelocity_OnUphill_ReachesMoveSpeedAlongGround()
        {
            GroundContact ground = GroundAtSlope(30f);
            Vector3 velocity = Vector3.zero;

            for (int i = 0; i < 50; i++)
            {
                velocity = motor.NextVelocity(
                    velocity, Vector3.forward, Vector3.up, ground, Vector3.zero, 1f, DeltaTime);
            }

            Assert.That(velocity.magnitude, Is.EqualTo(config.MoveSpeed).Within(0.01f));
            Assert.That(Vector3.Dot(velocity, ground.Normal), Is.EqualTo(0f).Within(0.01f));
            Assert.That(velocity.y, Is.GreaterThan(0f));
        }

        /// <summary>공중에서 입력이 없으면 속도를 유지한다.</summary>
        [Test]
        public void NextVelocity_InAirWithoutInput_KeepsVelocity()
        {
            Vector3 velocity = new Vector3(1f, -2f, 3f);

            Vector3 result = motor.NextVelocity(
                velocity, Vector3.forward, Vector3.up, GroundContact.None, Vector3.zero, 0f, DeltaTime);

            Assert.That(Vector3.Distance(result, velocity), Is.LessThan(0.001f));
        }

        /// <summary>점프하면 설정한 높이까지 오른다.</summary>
        [Test]
        public void Jump_ReachesConfiguredHeight()
        {
            Vector3 velocity = motor.Jump(Vector3.zero, Vector3.up, Gravity);

            float reachedHeight = velocity.y * velocity.y / (2f * Gravity);

            Assert.That(reachedHeight, Is.EqualTo(config.JumpHeight).Within(0.001f));
        }

        /// <summary>극점을 지나 행성을 한 바퀴 돌아도 방향이 뒤집히지 않고 출발점으로 돌아와야 한다.</summary>
        [Test]
        public void NextVelocity_FullLapOverPoles_ReturnsToStart()
        {
            const float radius = 20f;
            Vector3 start = Vector3.right * radius;
            Vector3 position = start;
            Vector3 heading = Vector3.up;
            Vector3 velocity = heading * config.MoveSpeed;

            float circumference = 2f * Mathf.PI * radius;
            int steps = Mathf.RoundToInt(circumference / (config.MoveSpeed * DeltaTime));

            for (int i = 0; i < steps; i++)
            {
                Vector3 up = position.normalized;
                Vector3 previousHeading = heading;
                heading = SurfaceMath.HeadingOnSurface(heading, up);

                Assert.That(Vector3.Dot(previousHeading, heading), Is.GreaterThan(0.99f));

                GroundContact ground = GroundContact.FromNormal(up, up, config.MaxSlopeAngle);
                velocity = motor.NextVelocity(velocity, heading, up, ground, Vector3.zero, 1f, DeltaTime);

                // 물리 엔진 대신 표면 위로 되돌린다.
                position = (position + velocity * DeltaTime).normalized * radius;
            }

            Assert.That(Vector3.Distance(position, start), Is.LessThan(0.5f));
            Assert.That(Vector3.Dot(heading, Vector3.up), Is.GreaterThan(0.99f));
        }

        private GroundContact GroundAtSlope(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            Vector3 normal = new Vector3(0f, Mathf.Cos(radians), -Mathf.Sin(radians));
            return GroundContact.FromNormal(normal, Vector3.up, config.MaxSlopeAngle);
        }
    }
}
