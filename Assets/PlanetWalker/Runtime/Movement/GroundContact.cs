using UnityEngine;

namespace PlanetWalker
{
    /// <summary>발밑 지면 검사 결과.</summary>
    public readonly struct GroundContact
    {
        public static readonly GroundContact None = new GroundContact(false, Vector3.zero, 0f);

        /// <summary>걸을 수 있는 면에 서 있는지.</summary>
        public readonly bool IsWalkable;
        public readonly Vector3 Normal;
        public readonly float SlopeAngle;

        private GroundContact(bool isWalkable, Vector3 normal, float slopeAngle)
        {
            IsWalkable = isWalkable;
            Normal = normal;
            SlopeAngle = slopeAngle;
        }

        public static GroundContact FromNormal(Vector3 normal, Vector3 up, float maxSlopeAngle)
        {
            float angle = Vector3.Angle(normal, up);
            return new GroundContact(angle <= maxSlopeAngle, normal, angle);
        }
    }
}
