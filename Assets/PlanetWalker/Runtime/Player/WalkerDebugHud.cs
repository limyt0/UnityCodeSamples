using UnityEngine;

namespace PlanetWalker
{
    /// <summary>데모 확인용으로 지면 상태를 화면에 표시한다.</summary>
    public sealed class WalkerDebugHud : MonoBehaviour
    {
        [SerializeField] private SurfaceWalker walker;

        private void OnGUI()
        {
            GroundContact ground = walker.Ground;
            string state = ground.IsWalkable ? "지면" : "공중 / 가파른 경사";
            GUI.Label(new Rect(16f, 16f, 400f, 24f), "W/S 이동   A/D 회전   Space 점프");
            GUI.Label(new Rect(16f, 40f, 400f, 24f), $"{state}   경사 {ground.SlopeAngle:F0}°");
        }
    }
}
