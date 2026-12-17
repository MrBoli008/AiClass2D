using UnityEngine;
using UnityEngine.InputSystem;

namespace LanternHollow
{
    // Beat-'em-up style movement along the front sidewalk, with the new Input System.
    // Keys: A / D move left and right, W / S move up and down the sidewalk,
    // Space jumps, hold E to run.
    // The feet stay on a "ground point" inside the lane (Tuning.LaneTop..LaneBottom); a jump only adds height above it.
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int RunningParam = Animator.StringToHash("Running");
        private static readonly int GroundedParam = Animator.StringToHash("Grounded");

        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction runAction;

        private Rigidbody2D body;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private Vector2 groundPoint;   // where the feet touch the ground
        private float height;          // how far above the ground the feet are
        private float verticalSpeed;   // jump speed, up is positive
        private bool jumpQueued;

        private bool IsGrounded => height <= 0f;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            // The script moves the body itself, so Unity's gravity and pushing are off.
            body.bodyType = RigidbodyType2D.Kinematic;
            body.freezeRotation = true;

            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            runAction = new InputAction("Run", InputActionType.Button, "<Keyboard>/e");
        }

        private void OnEnable()
        {
            moveAction.Enable();
            jumpAction.Enable();
            runAction.Enable();

            groundPoint = ClampToLane(transform.position);
            height = 0f;
            verticalSpeed = 0f;
            jumpQueued = false;
            body.position = groundPoint;
        }

        private void OnDisable()
        {
            moveAction.Disable();
            jumpAction.Disable();
            runAction.Disable();
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            jumpAction.Dispose();
            runAction.Dispose();
        }

        private void Update()
        {
            // While paused, ignore the keys so nothing is queued for later.
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (jumpAction.WasPressedThisFrame())
            {
                jumpQueued = true;
            }

            Vector2 move = moveAction.ReadValue<Vector2>();
            if (move.x > 0f)
            {
                spriteRenderer.flipX = false;
            }
            else if (move.x < 0f)
            {
                spriteRenderer.flipX = true;
            }

            animator.SetFloat(SpeedParam, move.magnitude);
            animator.SetBool(RunningParam, runAction.IsPressed() && move != Vector2.zero);
            animator.SetBool(GroundedParam, IsGrounded);
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            Vector2 move = moveAction.ReadValue<Vector2>();
            float speed = runAction.IsPressed() ? Tuning.RunSpeed : Tuning.MoveSpeed;

            // Left / right always; up / down the lane only with both feet on it.
            groundPoint.x += move.x * speed * dt;
            if (IsGrounded)
            {
                groundPoint.y += move.y * speed * Tuning.DepthSpeedFactor * dt;
            }
            groundPoint = ClampToLane(groundPoint);

            if (jumpQueued && IsGrounded)
            {
                verticalSpeed = Tuning.JumpSpeed;
            }
            jumpQueued = false;

            if (!IsGrounded || verticalSpeed > 0f)
            {
                verticalSpeed -= Tuning.Gravity * dt;
                height += verticalSpeed * dt;
                if (height <= 0f)
                {
                    height = 0f;
                    verticalSpeed = 0f;
                }
            }

            body.MovePosition(groundPoint + new Vector2(0f, height));
        }

        private static Vector2 ClampToLane(Vector2 point)
        {
            return new Vector2(
                Mathf.Clamp(point.x, -Tuning.LevelHalfWidth, Tuning.LevelHalfWidth),
                Mathf.Clamp(point.y, Tuning.LaneBottom, Tuning.LaneTop));
        }
    }
}
