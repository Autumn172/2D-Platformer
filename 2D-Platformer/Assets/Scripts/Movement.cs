using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
    {
    [SerializeField]
    private float moveSpeed = 1.0f;
    [SerializeField]
    private float jumpHeight = 3.6f;
    private bool jumpQueued;
    private bool isGrounded;
    private Vector2 input;
    private float yVelocity;
    private float raycastHeight;
    private Vector3 checkpointOffset;
    [SerializeField] private LayerMask walkableLayers;
    private Rigidbody2D rb;

    void Awake() {
        raycastHeight = 0.5f;
        rb = GetComponent<Rigidbody2D>();
        }

    private void FixedUpdate() {
        Vector3 pos = transform.position;

        Vector3 normal = transform.up;
        //RaycastHit hit;
        //if (isGrounded = Physics.Raycast(transform.position + Vector3.down * 0.7f, Vector3.down, out hit, raycastHeight, walkableLayers) && yVelocity <= 0) {
        //    normal = hit.normal;
        //    pos += Vector3.down * (hit.distance - 0.3f);
        //    if (hit.rigidbody != null)
        //        pos += hit.rigidbody.linearVelocity * Time.deltaTime;
        //    }


        // Flat movement
        //Vector3 projectedRight = Vector3.ProjectOnPlane(transform.right, normal).normalized;
        //Vector3 projectedForward = Vector3.ProjectOnPlane(transform.forward, normal).normalized;
        //Vector3 xVelocity = input.x * moveSpeed * Time.deltaTime * projectedRight;
        //Vector3 zVelocity = input.z * moveSpeed * Time.deltaTime * projectedForward;

        float xVelocity = input.x * moveSpeed;
        float moveDist = xVelocity * Time.deltaTime;
        if (moveDist > 0.0001f) {
            float radius = 0.45f;
            float halfHeight = 0.85f;
            Vector3 top = pos + Vector3.up * (halfHeight - radius);
            Vector3 bottom = pos - Vector3.up * (halfHeight - radius);

            // TODO: Fix Collision

            //// 1. First wall check: slide along wall
            //if (Physics.CapsuleCast(top, bottom, radius, flatMove.normalized, out RaycastHit wallHit, moveDist + 0.02f, walkableLayers, QueryTriggerInteraction.Ignore)) {
            //    flatMove = Vector3.ProjectOnPlane(flatMove, wallHit.normal);
            //    moveDist = flatMove.magnitude;

            //    // 2. Second wall check: stop cleanly in 90-degree corners
            //    if (moveDist > 0.0001f &&
            //        Physics.CapsuleCast(top, bottom, radius, flatMove.normalized, out RaycastHit cornerHit, moveDist + 0.02f, walkableLayers, QueryTriggerInteraction.Ignore)) {
            //        flatMove = Vector3.zero;
            //        }
            //    }
            }

        pos += new Vector3(xVelocity * Time.deltaTime, 0, 0);

        // Vertical movement
        if (jumpQueued && isGrounded) {
            yVelocity = jumpHeight;
            isGrounded = false;
            jumpQueued = false;
            }

        if (!isGrounded) {
            if (yVelocity > 2.5f)
                yVelocity -= 0.06f;
            else if (yVelocity > 1.5f)
                yVelocity -= 0.25f;
            else if (yVelocity > 0.3f)
                yVelocity -= 0.34f;
            else if (yVelocity > -0.12f)
                yVelocity -= 0.08f;
            else if (yVelocity > -3f)
                yVelocity -= 0.3f;
            else if (yVelocity > -4f)
                yVelocity -= 0.34f;
            else if (yVelocity > -6f)
                yVelocity -= 0.44f;
            }
        else
            yVelocity = 0;
        pos += new Vector3(0, yVelocity * Time.deltaTime, 0);

        // Out of bounds check
        //if (pos.y < -5) {
        //    pos = new Vector3(0, 1, 0) + checkpointOffset;
        //    isGrounded = true;
        //    }
        rb.MovePosition(pos);
        }
    public void OnMove(InputAction.CallbackContext ctx) {
        input = ctx.ReadValue<Vector2>();
        //input.z = input.y;
        //input.y = 0;
        }

    public void OnJump(InputAction.CallbackContext ctx) {
        if (!ctx.performed || !isGrounded) return;
        jumpQueued = true;
        }

    }