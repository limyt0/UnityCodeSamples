using UnityEngine;

namespace PlanetWalker
{
    /// <summary>곡면 이동에 쓰는 순수 계산. 씬 없이 테스트할 수 있도록 상태를 갖지 않는다.</summary>
    public static class SurfaceMath
    {
        public static float GravityStrength(
            float distance, float surfaceRadius, float surfaceGravity, bool weakenWithDistance)
        {
            // 표면 안쪽에서는 값이 무한히 커지지 않도록 표면 중력으로 고정한다.
            if (!weakenWithDistance || distance <= surfaceRadius)
            {
                return surfaceGravity;
            }

            float ratio = surfaceRadius / distance;
            return surfaceGravity * ratio * ratio;
        }

        /// <summary>
        /// 이전 진행 방향을 새 위치의 접평면으로 옮긴다.
        /// 위도/경도나 오일러 각을 쓰지 않아서 극점에서도 방향이 뒤집히지 않는다.
        /// </summary>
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

        /// <summary>up을 축으로 진행 방향을 돌린다. 양수면 오른쪽이다.</summary>
        public static Vector3 Turn(Vector3 heading, Vector3 up, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            Vector3 right = Vector3.Cross(up, heading);
            return (heading * Mathf.Cos(radians) + right * Mathf.Sin(radians)).normalized;
        }

        /// <summary>
        /// 가파른 면을 향해 파고드는 수평 속도만 제거한다. 면을 따라 옆으로 가는 속도는 남는다.
        /// </summary>
        public static Vector3 RemoveVelocityInto(Vector3 velocity, Vector3 steepNormal, Vector3 up)
        {
            Vector3 awayFromSlope = Vector3.ProjectOnPlane(steepNormal, up).normalized;
            float speedAway = Vector3.Dot(velocity, awayFromSlope);
            return speedAway < 0f ? velocity - awayFromSlope * speedAway : velocity;
        }
    }
}
