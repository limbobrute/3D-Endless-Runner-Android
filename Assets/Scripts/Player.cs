using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject GroundCheck;

    [Header("Jump")]
    [Tooltip("Make sure the player doesn't jump while in the middle of a jump.")]public bool isJumping = false;
    [Tooltip("How high can the player jump.")]public float maxHeight = 2.0f;
    [Tooltip("How long the jump lasts, in seconds.")]public float timePeriod = 2.0f;
    private Vector3 StartPos;
    [Tooltip("Make sure that the Player is touching a platform while not jumping.")]public int touching = 0;
    public Rigidbody rb;

    /// <summary>
    /// Check every frame to make sure the player is still on a platform
    /// </summary>
    void Update()
    {
        if(touching == 0 && !isJumping)
        {
            rb.useGravity = true;
            gameManager.GameEnd();
            Debug.Log("You're falling into the abyss. Game Over");
        }
    }

    /// <summary>
    /// Used to check if the player made contact with a platfrom after jumping. Also used to track distance traveled.
    /// </summary>
    public void Add()
    {
        touching++;
    }

    /// <summary>
    /// Made sure that the player isn't touching a platform while jumping
    /// </summary>
    public void Minus()
    {
        touching--;
    }

    /// <summary>
    /// Make sure the player can't jump while jumping. Starts the CoRotuine to jump.
    /// </summary>
    public void StartJump()
    {
        if (!isJumping)
        {
            isJumping = true;
            StartPos = transform.position;
            StartCoroutine(Jump());
        }
    }

    /// <summary>
    /// Makesure that the Game Manager keeps an accurate count of the distance traveled by the Player
    /// </summary>
    public void IncreaseDistance()
    {
        gameManager.IncreaseDistance();
    }

    /// <summary>
    /// Allows the player to jump over obscatles. Math for the jump is done via Sine waves. This executes side-by-side with the Update method.
    /// </summary>
    /// <returns></returns>
    IEnumerator Jump()
    {
        float x = transform.position.x;
        /*if (StartPos.x == 1)
        { x = 1f; }
        else if (StartPos.x == -1f)
        { x = -1f; }*/
        transform.position = new Vector3(x, transform.position.y + 0.05f, transform.position.z);//Get the current location of the Player in 3D.
        float step = 0.1f;
        while (transform.position.y > StartPos.y)//Ienumerator methods require a segemant of code to loop through, so we'll be using a while loop for that.
        {//This loop moves the player along the Y-axis by small amounts.
            if(x != transform.position.x)
            { x = transform.position.x; StartPos.x = x; }

            Vector3 nextPoint = transform.position;
            nextPoint.y = StartPos.y + maxHeight * Mathf.Sin((Mathf.PI * 2 / (timePeriod*gameManager.GlobalSpeedMulti)) * step);
            step += Time.deltaTime;
            transform.position = nextPoint;
            yield return null;//This is required by the IEumerator method. Because of where in the method this is placed, this forces Unity to update the player's location every frame.
        }
        transform.position = StartPos;//Now we make sure the new location is saved for the next loop through this method.
        isJumping = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Coin(Clone)")
        { gameManager.AddCoin(); other.gameObject.SetActive(false); }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        { Add(); }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        { Minus(); }
    }
}
