using UnityEngine;

namespace HW7
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerCatcher : MonoBehaviour
    {
        public GameDirector director;
        [Min(0)] public float moveSpeed = 8;
        [Min(0)] public float horizontalLimit = 6.6f;

        private Rigidbody body;
        private float direction;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            bool left = false;
            bool right = false;
#if ENABLE_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null)
            {
                left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
                right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
#endif
            direction = (right ? 1 : 0) - (left ? 1 : 0);
        }

        private void FixedUpdate()
        {
            if (!director.IsPlaying)
                return;

            Vector3 position = body.position;
            position.x = Mathf.Clamp(position.x + direction * moveSpeed * Time.fixedDeltaTime,
                -horizontalLimit, horizontalLimit);
            body.MovePosition(position);
        }

        public bool TryCatch(int value)
        {
            if (!director.IsPlaying)
                return false;

            director.AddMoney(value);
            return true;
        }
    }
}
