using NUnit.Framework;
using UnityEngine;

namespace PlanetWalker.Tests
{
    public sealed class SurfaceMathTests
    {
        private const float Tolerance = 0.001f;

        /// <summary>거리 감쇠를 켜면 반지름 두 배 거리에서 중력이 4분의 1이 된다.</summary>
        [Test]
        public void GravityStrength_AtTwiceRadius_IsQuarter()
        {
            float strength = SurfaceMath.GravityStrength(20f, 10f, 8f, true);

            Assert.That(strength, Is.EqualTo(2f).Within(Tolerance));
        }

        /// <summary>표면 안쪽에서는 중력이 표면 값보다 커지지 않는다.</summary>
        [Test]
        public void GravityStrength_InsideSurface_IsClamped()
        {
            float strength = SurfaceMath.GravityStrength(0.01f, 10f, 8f, true);

            Assert.That(strength, Is.EqualTo(8f).Within(Tolerance));
        }

        /// <summary>진행 방향이 위쪽과 평행해도 접평면 방향을 돌려준다.</summary>
        [Test]
        public void HeadingOnSurface_ParallelToUp_ReturnsTangent()
        {
            foreach (Vector3 up in new[] { Vector3.up, Vector3.down, Vector3.right, Vector3.forward })
            {
                Vector3 heading = SurfaceMath.HeadingOnSurface(up, up);

                Assert.That(heading.magnitude, Is.EqualTo(1f).Within(Tolerance));
                Assert.That(Vector3.Dot(heading, up), Is.EqualTo(0f).Within(Tolerance));
            }
        }

        /// <summary>양수 각도로 돌면 오른쪽을 향한다.</summary>
        [Test]
        public void Turn_PositiveAngle_TurnsRight()
        {
            Vector3 heading = SurfaceMath.Turn(Vector3.forward, Vector3.up, 90f);

            Assert.That(Vector3.Distance(heading, Vector3.right), Is.LessThan(Tolerance));
        }

        /// <summary>가파른 면으로 파고드는 속도만 제거하고 옆으로 가는 속도는 남긴다.</summary>
        [Test]
        public void RemoveVelocityInto_MovingIntoSlope_KeepsSidewaysVelocity()
        {
            Vector3 wallNormal = Vector3.back;
            Vector3 velocity = new Vector3(2f, 0f, 3f);

            Vector3 result = SurfaceMath.RemoveVelocityInto(velocity, wallNormal, Vector3.up);

            Assert.That(Vector3.Distance(result, new Vector3(2f, 0f, 0f)), Is.LessThan(Tolerance));
        }

        /// <summary>가파른 면에서 멀어지는 속도는 그대로 둔다.</summary>
        [Test]
        public void RemoveVelocityInto_MovingAway_KeepsVelocity()
        {
            Vector3 velocity = new Vector3(0f, 0f, -3f);

            Vector3 result = SurfaceMath.RemoveVelocityInto(velocity, Vector3.back, Vector3.up);

            Assert.That(Vector3.Distance(result, velocity), Is.LessThan(Tolerance));
        }
    }
}
