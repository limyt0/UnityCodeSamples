using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PlanetWalker
{
    /// <summary>
    /// Update에서 읽은 입력을 FixedUpdate에서 쓸 수 있게 보관한다.
    /// 두 주기가 달라서 FixedUpdate에서 직접 키 입력을 읽으면 점프를 놓칠 수 있다.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        // 착지 직전에 누른 점프도 인정하는 시간.
        private const float JumpBufferTime = 0.12f;

        private float jumpBufferTimer;

        public float Turn { get; private set; }
        public float Forward { get; private set; }

        /// <summary>대기 중인 점프 입력이 있으면 소비하고 true를 돌려준다.</summary>
        public bool ConsumeJump()
        {
            bool requested = jumpBufferTimer > 0f;
            jumpBufferTimer = 0f;
            return requested;
        }

        private void Update()
        {
            jumpBufferTimer -= Time.deltaTime;
            Read(out float turn, out float forward, out bool jumpPressed);

            Turn = turn;
            Forward = forward;
            if (jumpPressed)
            {
                jumpBufferTimer = JumpBufferTime;
            }
        }

#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
        private static void Read(out float turn, out float forward, out bool jumpPressed)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                turn = 0f;
                forward = 0f;
                jumpPressed = false;
                return;
            }

            turn = Axis(keyboard.dKey.isPressed, keyboard.aKey.isPressed);
            forward = Axis(keyboard.wKey.isPressed, keyboard.sKey.isPressed);
            jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
        }
#else
        private static void Read(out float turn, out float forward, out bool jumpPressed)
        {
            turn = Axis(Input.GetKey(KeyCode.D), Input.GetKey(KeyCode.A));
            forward = Axis(Input.GetKey(KeyCode.W), Input.GetKey(KeyCode.S));
            jumpPressed = Input.GetKeyDown(KeyCode.Space);
        }
#endif

        private static float Axis(bool positive, bool negative)
        {
            return (positive ? 1f : 0f) - (negative ? 1f : 0f);
        }
    }
}
