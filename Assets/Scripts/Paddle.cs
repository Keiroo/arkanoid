using UnityEngine;
using UnityEngine.InputSystem;

namespace Scripts
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Paddle : MonoBehaviour
    {
        public float Speed = 1f;

        private Rigidbody2D rb;
        private Vector2 currentInput = Vector2.zero;

        private void Start()
        {
            if (!TryGetComponent(out rb))
                Debug.LogError("Rigidbody component missing from Paddle.");
        }

        private void FixedUpdate()
        {
            rb.MovePosition(rb.position + currentInput * Speed * Time.fixedDeltaTime);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            var moveInput = context.ReadValue<Vector2>();
            currentInput = new Vector2(moveInput.x, 0);
        }
    }
}
