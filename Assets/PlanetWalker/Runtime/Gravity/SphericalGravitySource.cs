using UnityEngine;

namespace PlanetWalker
{
    /// <summary>행성처럼 중심으로 끌어당기는 중력.</summary>
    public sealed class SphericalGravitySource : GravitySource
    {
        [SerializeField, Min(0.1f)] private float surfaceRadius = 20f;
        [SerializeField, Min(0f)] private float surfaceGravity = 9.81f;
        [Tooltip("켜면 표면 밖에서 거리의 제곱에 반비례해 약해진다.")]
        [SerializeField] private bool weakenWithDistance;

        public override Vector3 GetGravity(Vector3 position)
        {
            float strength = SurfaceMath.GravityStrength(
                Vector3.Distance(position, transform.position),
                surfaceRadius, surfaceGravity, weakenWithDistance);

            return -GetUp(position) * strength;
        }

        public override Vector3 GetUp(Vector3 position)
        {
            Vector3 up = (position - transform.position).normalized;

            // 정확히 중심에 있으면 방향이 없으므로 임의의 축을 쓴다.
            return up == Vector3.zero ? Vector3.up : up;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, surfaceRadius);
        }
    }
}
