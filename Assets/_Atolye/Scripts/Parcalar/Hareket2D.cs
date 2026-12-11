using UnityEngine;
using UnityEngine.InputSystem;

namespace Workshop
{
    // Reads input, walks the character left and right, makes it jump.
    // Turns the arrow keys into speed and Space into a jump; checks the ground layer to know if it is grounded.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Hareket2D")]
    public class Hareket2D : MonoBehaviour
    {
        [Tooltip("Sağa sola yürüme hızı (birim/saniye).")]
        [SerializeField] private float hiz = 6f;

        [Tooltip("Zıplarken yukarı verilen hız. Büyüdükçe daha yükseğe zıplar.")]
        [SerializeField] private float ziplamaGucu = 15f;

        [Tooltip("Hangi katman zemin sayılır? Zemin'i seç. Boşsa zıplama çalışmaz.")]
        [SerializeField] private LayerMask zeminKatmani;

        // Feel tuning, deliberately not in the Inspector: the cards only talk about speed and jump force.
        private const float CoyoteTime = 0.1f;      // can still jump this long after walking off a ledge
        private const float JumpBufferTime = 0.12f; // a press this early before landing still counts
        private const float FallMultiplier = 1.6f;  // falls faster than it rises: a snappier arc
        private const float JumpCutFactor = 0.5f;   // releasing the key early gives a shorter jump

        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int GroundedParam = Animator.StringToHash("Grounded");
        private static readonly int VerticalSpeedParam = Animator.StringToHash("VerticalSpeed");

        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private float horizontal;
        private bool jumpHeld;
        private bool jumpCut;
        private float lastJumpPressTime = float.NegativeInfinity;
        private float lastGroundedTime = float.NegativeInfinity;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            if (body == null) Debug.LogWarning($"{name}'da Rigidbody 2D yok — Görev kartı 1, adım 2", this);
            if (bodyCollider == null) Debug.LogWarning($"{name}'da Box Collider 2D yok — Görev kartı 1, adım 3", this);
        }

        private void Start()
        {
            if (zeminKatmani.value == 0) Debug.LogWarning("Hareket2D'nin Zemin Katmanı boş, zıplama çalışmaz — Görev kartı 1, adım 4", this);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                horizontal = 0f;
                if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) horizontal -= 1f;
                if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) horizontal += 1f;

                jumpHeld = keyboard.spaceKey.isPressed || keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed;
                if (keyboard.spaceKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
                    lastJumpPressTime = Time.time;
            }

            if (spriteRenderer != null && horizontal != 0f) spriteRenderer.flipX = horizontal < 0f;
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (body == null) return;

            bool grounded = IsGrounded();
            if (grounded) lastGroundedTime = Time.time;

            var velocity = body.linearVelocity;
            velocity.x = horizontal * hiz;

            bool jumpBuffered = Time.time - lastJumpPressTime <= JumpBufferTime;
            bool canJump = Time.time - lastGroundedTime <= CoyoteTime;
            if (jumpBuffered && canJump)
            {
                velocity.y = ziplamaGucu;
                lastJumpPressTime = float.NegativeInfinity;
                lastGroundedTime = float.NegativeInfinity;
                jumpCut = false;
            }
            else if (!jumpHeld && !jumpCut && !grounded && velocity.y > 0f)
            {
                velocity.y *= JumpCutFactor;
                jumpCut = true;
            }

            if (velocity.y < 0f)
                velocity.y += Physics2D.gravity.y * body.gravityScale * (FallMultiplier - 1f) * Time.fixedDeltaTime;

            body.linearVelocity = velocity;
        }

        public bool IsGrounded()
        {
            if (zeminKatmani.value == 0) return false;
            Vector2 feet = bodyCollider != null
                ? new Vector2(bodyCollider.bounds.center.x, bodyCollider.bounds.min.y)
                : (Vector2)transform.position;
            return Physics2D.OverlapCircle(feet, 0.15f, zeminKatmani) != null;
        }

        // Feeds the Animator that comes ready on Oyuncu (idle / run / jump / fall).
        private void UpdateAnimator()
        {
            if (animator == null || animator.runtimeAnimatorController == null || body == null) return;
            animator.SetFloat(SpeedParam, Mathf.Abs(body.linearVelocity.x));
            animator.SetBool(GroundedParam, IsGrounded());
            animator.SetFloat(VerticalSpeedParam, body.linearVelocity.y);
        }
    }
}
