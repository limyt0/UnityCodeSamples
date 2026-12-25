using UnityEngine;

namespace PlanetWalker
{
    /// <summary>위치에 따라 중력을 계산하는 대상. 평면이나 원통 중력을 추가할 때 상속한다.</summary>
    public abstract class GravitySource : MonoBehaviour
    {
        /// <summary>해당 위치의 중력 가속도(m/s²).</summary>
        public abstract Vector3 GetGravity(Vector3 position);

        /// <summary>해당 위치에서 "위"를 가리키는 단위 벡터.</summary>
        public abstract Vector3 GetUp(Vector3 position);
    }
}
