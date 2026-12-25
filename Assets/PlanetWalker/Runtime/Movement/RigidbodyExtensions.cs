using UnityEngine;

namespace PlanetWalker
{
    /// <summary>Unity 6에서 velocity가 linearVelocity로 바뀐 차이를 한곳에서 처리한다.</summary>
    internal static class RigidbodyExtensions
    {
        public static Vector3 GetVelocity(this Rigidbody body)
        {
#if UNITY_6000_0_OR_NEWER
            return body.linearVelocity;
#else
            return body.velocity;
#endif
        }

        public static void SetVelocity(this Rigidbody body, Vector3 velocity)
        {
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = velocity;
#else
            body.velocity = velocity;
#endif
        }
    }
}
