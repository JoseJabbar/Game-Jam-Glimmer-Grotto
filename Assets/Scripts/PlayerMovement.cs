using UnityEngine;
using UnityEngine.InputSystem;   // InputValue lives in the Input System namespace

// PlayerMovement: Evren's controls. Runs left and right, turns to face the way he
// runs, jumps (with optional double jump for Level 4), climbs ladders and fires stars.
// Tells the Animator when he runs and when he climbs. When an enemy or a hazard touches
// him, he loses: no more control, the dying pose, and a kick into the air. Then the
// GameSession decides what happens next: the same level again, or a new game.
// Needs a Player Input component on the same GameObject (Behavior: Send Messages),
// which calls OnMove, OnJump and OnAttack when the Move, Jump and Attack actions
// happen.
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float runSpeed = 10f;   // units per second at full input
    [SerializeField] float jumpSpeed = 25f;  // upward speed at take-off
    [SerializeField] float climbSpeed = 5f;  // units per second on a ladder
    [SerializeField] bool canDoubleJump = false;   // enable in Inspector for Level 4
    [SerializeField] Vector2 deathKick = new Vector2(10f, 20f);   // his last velocity
    [SerializeField] GameObject bullet;   // the Bullet prefab: what Evren fires
    [SerializeField] Transform gun;       // the Gun child: where the stars appear
    [SerializeField] AudioClip dieSFX;
    [SerializeField] float dieSfxVolume = 0.5f;

    // The Animator finds parameters by number. We work out the numbers for the
    // parameter names once, so each name is typed in exactly one place.
    static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    static readonly int IsClimbingHash = Animator.StringToHash("isClimbing");
    static readonly int DyingHash = Animator.StringToHash("dying");   // a trigger

    Vector2 moveInput;   // the latest value of the Move action
    Rigidbody2D body;    // moves Evren; gravity acts on it
    Animator animator;   // plays Idling, Running, Climbing or Dying
    BoxCollider2D feetCollider;   // Evren's feet: what he stands on
    int groundMask;      // the Ground layer as a layer mask (one bit per layer)
    int climbingMask;    // the Climbing layer as a layer mask
    int dangerMask;      // the Enemy and Hazards layers together, as one layer mask
    float gravityScaleAtStart;   // Evren's own Gravity Scale, from the Inspector
    bool isAlive = true;         // false once an enemy or a hazard has caught him
    public bool IsAlive => isAlive;
    bool canAirJump;             // true while the extra mid-air jump is available

    void Start()
    {
        body = GetComponent<Rigidbody2D>();   // look it up once and keep it
        animator = GetComponent<Animator>();
        feetCollider = GetComponent<BoxCollider2D>();   // his only Box Collider 2D
        groundMask = LayerMask.GetMask("Ground");   // look the layer up once
        climbingMask = LayerMask.GetMask("Climbing");
        dangerMask = LayerMask.GetMask("Enemy", "Hazards");   // two layers, one mask
        gravityScaleAtStart = body.gravityScale;   // before any ladder changes it
    }

    void Update()
    {
        if (!isAlive) return;   // caught: nothing below runs any more

        Run();   // every frame
        FlipSprite();
        ClimbLadder();
        Die();   // last: has an enemy or a hazard touched him?
    }

    // Player Input sends this message when the Move value changes,
    // and once more with (0, 0) when the player lets go.
    void OnMove(InputValue value)
    {
        if (!isAlive) return;   // no new input once he is caught

        moveInput = value.Get<Vector2>();
    }

    // Player Input sends this message when the Jump button is pressed.
    void OnJump(InputValue value)
    {
        if (!isAlive) return;   // a caught explorer does not jump either
        if (!value.isPressed) return;

        bool isGrounded = feetCollider.IsTouchingLayers(groundMask);

        if (isGrounded)
        {
            Jump();
            canAirJump = canDoubleJump;   // grant one mid-air jump when enabled
        }
        else if (canAirJump)
        {
            Jump();
            canAirJump = false;           // consume the double jump
        }
    }

    // Player Input sends this message when the Attack button is pressed:
    // the left mouse button or Enter.
    void OnAttack(InputValue value)
    {
        if (!isAlive) return;   // nor does he shoot

        // A new copy of the Bullet prefab, at the gun, turned the way Evren is.
        Instantiate(bullet, gun.position, transform.rotation);
    }

    void Run()
    {
        // The input decides the horizontal speed; the vertical speed stays
        // whatever physics (gravity, a jump, a landing) has made it.
        Vector2 playerVelocity = new Vector2(moveInput.x * runSpeed,
                                             body.linearVelocity.y);
        body.linearVelocity = playerVelocity;

        animator.SetBool(IsRunningHash, IsMovingHorizontally());
    }

    void Jump()
    {
        // Set the vertical speed to jumpSpeed; keep the horizontal speed.
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpSpeed);
    }

    void FlipSprite()
    {
        // Turn only while moving, so Evren keeps facing the way he last ran.
        if (IsMovingHorizontally())
        {
            // Scale x = 1 faces right, -1 faces left. Mathf.Sign gives 1 or -1.
            float direction = Mathf.Sign(body.linearVelocity.x);
            transform.localScale = new Vector3(direction, 1f, 1f);
        }
    }

    void ClimbLadder()
    {
        // Feet not on anything of the Climbing layer? Then this is not a ladder:
        // give Evren his normal gravity back and leave the method.
        if (!feetCollider.IsTouchingLayers(climbingMask))
        {
            body.gravityScale = gravityScaleAtStart;
            animator.SetBool(IsClimbingHash, false);   // off the ladder: not climbing
            return;
        }

        // On a ladder, the y of the input decides the vertical speed. The
        // horizontal speed stays whatever Run has just set.
        Vector2 climbVelocity = new Vector2(body.linearVelocity.x,
                                            moveInput.y * climbSpeed);
        body.linearVelocity = climbVelocity;
        body.gravityScale = 0f;   // no gravity on a ladder, so Evren stays put

        // The climbing animation plays only while Evren moves up or down.
        animator.SetBool(IsClimbingHash, IsMovingVertically());
    }

    void Die()
    {
        // Is any of Evren's colliders, body or feet, touching an enemy or a hazard?
        // The Rigidbody 2D asks all of them at once. No? Then all is well.
        if (!body.IsTouchingLayers(dangerMask)) return;

        isAlive = false;   // now Update, OnMove, OnJump and OnAttack stop at once
        if (dieSFX != null)
        {
            AudioSource.PlayClipAtPoint(dieSFX, Camera.main.transform.position, dieSfxVolume);
        }
        animator.SetTrigger(DyingHash);   // Any State -> Dying
        body.gravityScale = gravityScaleAtStart;   // he may have died on a ladder
        body.linearVelocity = deathKick;   // up and away

        // Lives and reloads are the GameSession's job. Find it, and tell it.
        FindAnyObjectByType<GameSession>().ProcessPlayerDeath();
    }

    // One test, used by Run and FlipSprite. Mathf.Epsilon is the smallest
    // positive float, so this simply means "the x velocity is not 0".
    bool IsMovingHorizontally()
    {
        return Mathf.Abs(body.linearVelocity.x) > Mathf.Epsilon;
    }

    // The same test for the y velocity, used by ClimbLadder.
    bool IsMovingVertically()
    {
        return Mathf.Abs(body.linearVelocity.y) > Mathf.Epsilon;
    }
}
