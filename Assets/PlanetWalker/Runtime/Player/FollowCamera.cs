using UnityEngine;

namespace PlanetWalker
{
    /// <summary>대상의 "위" 방향까지 따라 도는 3인칭 카메라.</summary>
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);
        [SerializeField] private float lookHeight = 1.5f;
        [SerializeField, Min(0.1f)] private float followSharpness = 8f;

        private Quaternion orbit;

        private void Start()
        {
            orbit = target.rotation;
        }

        private void LateUpdate()
        {
            // 지수 감쇠를 써서 프레임레이트가 달라도 따라오는 속도가 같다.
            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            orbit = Quaternion.Slerp(orbit, target.rotation, blend);

            Vector3 up = orbit * Vector3.up;
            Vector3 position = target.position + orbit * offset;
            Vector3 lookPoint = target.position + up * lookHeight;
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookPoint - position, up));
        }
    }
}
