using NUnit.Framework;
using UnityEngine;

namespace PlanetWalker.Tests
{
    public sealed class SurfaceMathTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void 거리_감쇠를_켜면_반지름_두_배_거리에서_중력이_4분의_1이_된다()
        {
            float strength = SurfaceMath.GravityStrength(20f, 10f, 8f, true);

            Assert.That(strength, Is.EqualTo(2f).Within(Tolerance));
        }

        [Test]
        public void 표면_안쪽에서는_중력이_표면_값보다_커지지_않는다()
        {
            float strength = SurfaceMath.GravityStrength(0.01f, 10f, 8f, true);

            Assert.That(strength, Is.EqualTo(8f).Within(Tolerance));
        }

        [Test]
        public void 진행_방향이_위쪽과_평행해도_접평면_방향을_돌려준다()
        {
            foreach (Vector3 up in new[] { Vector3.up, Vector3.down, Vector3.right, Vector3.forward })
            {
                Vector3 heading = SurfaceMath.HeadingOnSurface(up, up);

                Assert.That(heading.magnitude, Is.EqualTo(1f).Within(Tolerance));
                Assert.That(Vector3.Dot(heading, up), Is.EqualTo(0f).Within(Tolerance));
            }
        }

        [Test]
        public void 양수_각도로_돌면_오른쪽을_향한다()
        {
            Vector3 heading = SurfaceMath.Turn(Vector3.forward, Vector3.up, 90f);

            Assert.That(Vector3.Distance(heading, Vector3.right), Is.LessThan(Tolerance));
        }

        [Test]
        public void 가파른_면으로_파고드는_속도만_제거하고_옆으로_가는_속도는_남긴다()
        {
            Vector3 wallNormal = Vector3.back;
            Vector3 velocity = new Vector3(2f, 0f, 3f);

            Vector3 result = SurfaceMath.RemoveVelocityInto(velocity, wallNormal, Vector3.up);

            Assert.That(Vector3.Distance(result, new Vector3(2f, 0f, 0f)), Is.LessThan(Tolerance));
        }

        [Test]
        public void 가파른_면에서_멀어지는_속도는_그대로_둔다()
        {
            Vector3 velocity = new Vector3(0f, 0f, -3f);

            Vector3 result = SurfaceMath.RemoveVelocityInto(velocity, Vector3.back, Vector3.up);

            Assert.That(Vector3.Distance(result, velocity), Is.LessThan(Tolerance));
        }
    }
}
