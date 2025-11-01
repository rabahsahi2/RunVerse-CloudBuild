using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

[RequireComponent(typeof(CharacterController))]
public class PlayerControllerNewInput : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 moveVector;
    public float forwardSpeed = 8f;
    public float laneDistance = 3f;
    private int desiredLane = 1;
    public float laneChangeSpeed = 10f;

    // Jump
    public float jumpForce = 8f;
    private float verticalVelocity = 0f;
    public float gravity = -20f;

    // Swipe detection (touch input system)
    public float minSwipeDistancePixels = 80f;
    private Vector2 touchStartPos;
    private bool isSwiping = false;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        Touch.onFingerDown += OnFingerDown;
        Touch.onFingerUp += OnFingerUp;
    }

    void OnDisable()
    {
        Touch.onFingerDown -= OnFingerDown;
        Touch.onFingerUp -= OnFingerUp;
        EnhancedTouchSupport.Disable();
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Auto-forward
        moveVector = Vector3.forward * forwardSpeed;

        // Editor fallback: keyboard controls
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) MoveLane(-1);
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) MoveLane(1);
            if (Keyboard.current.spaceKey.wasPressedThisFrame) TryJump();
        }

        // Compute target position from lane
        Vector3 targetPosition = transform.position.z * Vector3.forward;
        float xTarget = (desiredLane - 1) * laneDistance; // -1,0,1 -> left,center,right
        targetPosition += Vector3.right * xTarget;

        Vector3 diff = targetPosition - transform.position;
        float xMove = diff.x * laneChangeSpeed;

        moveVector.x = xMove;

        // Vertical (jump/gravity)
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0) verticalVelocity = -1f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        moveVector.y = verticalVelocity;

        controller.Move(moveVector * Time.deltaTime);
    }

    private void MoveLane(int change)
    {
        desiredLane = Mathf.Clamp(desiredLane + change, 0, 2);
    }

    private void TryJump()
    {
        if (controller.isGrounded)
            verticalVelocity = jumpForce;
    }

    // EnhancedTouch callbacks
    private void OnFingerDown(Finger finger)
    {
        isSwiping = true;
        touchStartPos = finger.screenPosition;
    }

    private void OnFingerUp(Finger finger)
    {
        if (!isSwiping) return;
        Vector2 end = finger.screenPosition;
        Vector2 delta = end - touchStartPos;
        if (delta.magnitude < minSwipeDistancePixels)
        {
            isSwiping = false;
            return;
        }

        // horizontal swipe
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x > 0) MoveLane(1);
            else MoveLane(-1);
        }
        else // vertical swipe
        {
            if (delta.y > 0) TryJump();
            else
            {
                // swipe down -> slide (optional)
                // Implement slide mechanic if desired
            }
        }
        isSwiping = false;
    }
}
