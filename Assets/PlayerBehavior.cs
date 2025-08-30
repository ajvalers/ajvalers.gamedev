using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float jumpSpeed = 7f;
    [SerializeField] float climbSpeed = 5f;
	public Rigidbody2D playerBody;
    public Animator playerAnimator;
    public BoxCollider2D playerCollider;

	void Start()
	{
        playerAnimator = GetComponent<Animator>();
        playerCollider = GetComponent<BoxCollider2D>();
	}

	void Update()
	{
		Run();
        Jump();
        Climb();
	}

    private void Run()
    {
        float controlRun = Input.GetAxis("Horizontal"); 	

        Vector2 playerVelocity = new Vector2(controlRun * runSpeed, playerBody.linearVelocity.y); 
        playerBody.linearVelocity = playerVelocity;

        FlipSprite();
        bool runningLR = Mathf.Abs(playerBody.linearVelocity.x) > Mathf.Epsilon;
        playerAnimator.SetBool("running", runningLR);
    }

    private void Jump()
    {
        if (!playerCollider.IsTouchingLayers(LayerMask.GetMask("ground")))
        {return;}

        bool jumpingUD = Input.GetButtonDown("Jump");
        
        if (jumpingUD)
        {
            Vector2 jumpVelocity = new Vector2(playerBody.linearVelocity.x, jumpSpeed); 
            playerBody.linearVelocity = jumpVelocity;
        }
    }

    private void Climb()
    {
        if (playerCollider.IsTouchingLayers(LayerMask.GetMask("climbables")))
        {
            playerBody.gravityScale = 0f;
            float controlClimb = Input.GetAxis("Vertical");
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, controlClimb * climbSpeed);
            playerAnimator.SetBool("climbing", Mathf.Abs(controlClimb) > 0.01f);
        }
        else
        {
            playerBody.gravityScale = 1f;
            playerAnimator.SetBool("climbing", false);
        }
    }




    private void FlipSprite()
    {
        bool runningLR = Mathf.Abs(playerBody.linearVelocity.x) > Mathf.Epsilon;

        if (runningLR)
        {
            transform.localScale = new Vector2(Mathf.Sign(playerBody.linearVelocity.x), 1f);
        }
    }

}