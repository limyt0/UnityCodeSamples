using UnityEngine;

namespace PlanetWalker
{
    /// <summary>
    /// Rigidbody에 GravitySource의 중력을 적용한다.
    /// Physics.gravity는 씬 전체가 공유하므로 바꾸지 않고, 물체마다 따로 계산한다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class GravityBody : MonoBehaviour
    {
        [SerializeField] private GravitySource source;

        private Rigidbody body;

        public Vector3 Gravity => source.GetGravity(body.position);
        public Vector3 Up => source.GetUp(body.position);

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = false;

            if (source == null)
            {
                Debug.LogError($"{name}: GravitySource가 지정되지 않았습니다.", this);
                gameObject.SetActive(false);
            }
        }

        private void FixedUpdate()
        {
            // Acceleration 모드는 질량을 무시한다. 기본값(Force)이면 무거운 물체가 더 느리게 떨어진다.
            body.AddForce(Gravity, ForceMode.Acceleration);
        }
    }
}
