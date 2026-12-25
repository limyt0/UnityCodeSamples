using UnityEngine;

namespace PlanetWalker
{
    /// <summary>이동 수치. 코드 수정 없이 캐릭터별 에셋으로 조절한다.</summary>
    [CreateAssetMenu(menuName = "Planet Walker/Walker Config", fileName = "WalkerConfig")]
    public sealed class WalkerConfig : ScriptableObject
    {
        [Header("이동")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [SerializeField, Min(0f)] private float groundAcceleration = 40f;
        [SerializeField, Min(0f)] private float airAcceleration = 8f;
        [SerializeField, Min(0f)] private float turnSpeed = 160f;

        [Header("점프")]
        [SerializeField, Min(0f)] private float jumpHeight = 1.5f;

        [Header("지면")]
        [SerializeField, Range(0f, 89f)] private float maxSlopeAngle = 45f;
        [SerializeField, Min(0.01f)] private float groundProbeDistance = 0.1f;
        [SerializeField] private LayerMask groundMask = ~0;

        public float MoveSpeed => moveSpeed;
        public float GroundAcceleration => groundAcceleration;
        public float AirAcceleration => airAcceleration;
        public float TurnSpeed => turnSpeed;
        public float JumpHeight => jumpHeight;
        public float MaxSlopeAngle => maxSlopeAngle;
        public float GroundProbeDistance => groundProbeDistance;
        public LayerMask GroundMask => groundMask;
    }
}
