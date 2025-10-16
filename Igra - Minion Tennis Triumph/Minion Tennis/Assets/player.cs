using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Transform aimTarget; // the target where we aim to land the ball
    float speed = 6f; // move speed
    float force = 13; // ball impact force

    bool hitting; // boolean to know if we are hitting the ball or not 

    public Transform ball; // the ball 
    Animator animator;

    Vector3 aimTargetInitialPosition; // initial position of the aiming gameObject which is the center of the opposite court

    ShotManager shotManager; // reference to the shotmanager component
    Shot currentShot; // the current shot we are playing to access its attributes

    [SerializeField] Transform serveRight;
    [SerializeField] Transform serveLeft;
    [SerializeField] private AudioClip hitSound;

    bool servedRight = true;

    private AudioSource audioSource; // Reference to the AudioSource component
    public AudioClip startSound; // The sound to play at the start of the game

    private void Start()
    {
        animator = GetComponent<Animator>(); // reference to our animator
        aimTargetInitialPosition = aimTarget.position; // initialize the aim position to the center (where we placed it in the editor)
        shotManager = GetComponent<ShotManager>(); // accessing our shot manager component 
        currentShot = shotManager.topSpin; // defaulting our current shot as topspin
        audioSource = GetComponent<AudioSource>(); // reference to the AudioSource component
        PlayStartSound(); // Play the start sound
    }

    void Update()
    {
        float v = Input.GetAxisRaw("Horizontal"); // get the horizontal axis of the keyboard
        float h = Input.GetAxisRaw("Vertical"); // get the vertical axis of the keyboard

        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            hitting = true; // we are trying to hit the ball and aim where to make it land
            currentShot = shotManager.topSpin; // set our current shot to top spin
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            hitting = false; // we let go of the key so we are not hitting anymore and this 
        }                    // is used to alternate between moving the aim target and ourselves

        if (Input.GetKeyDown(KeyCode.E))
        {
            hitting = true; // we are trying to hit the ball and aim where to make it land
            currentShot = shotManager.flat; // set our current shot to flat
        }
        else if (Input.GetKeyUp(KeyCode.E))
        {
            hitting = false;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            hitting = true; // we are trying to hit the ball and aim where to make it land
            currentShot = shotManager.flatServe; // set our current shot to flat serve
            GetComponent<BoxCollider>().enabled = false;
            animator.Play("serveprepare");
        }
        else if (Input.GetKeyUp(KeyCode.R))
        {
            hitting = false;
            GetComponent<BoxCollider>().enabled = true;
            ball.transform.position = transform.position + new Vector3(0.2f, 1, 0);
            Vector3 dir = aimTarget.position - transform.position; // get the direction to where we want to send the ball
            ball.GetComponent<Rigidbody>().velocity = dir.normalized * currentShot.hitForce + new Vector3(0, currentShot.upForce, 0);
            animator.Play("serve");
            ball.GetComponent<Ball>().hitter = "player";
            ball.GetComponent<Ball>().playing = true;
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            hitting = true; // we are trying to hit the ball and aim where to make it land
            currentShot = shotManager.kickServe; // set our current shot to kick serve
            GetComponent<BoxCollider>().enabled = false;
            animator.Play("serveprepare");
        }
        else if (Input.GetKeyUp(KeyCode.T))
        {
            hitting = false;
            GetComponent<BoxCollider>().enabled = true;
            ball.transform.position = transform.position + new Vector3(0.2f, 1, 0);
            Vector3 dir = aimTarget.position - transform.position; // get the direction to where we want to send the ball
            ball.GetComponent<Rigidbody>().velocity = dir.normalized * currentShot.hitForce + new Vector3(0, currentShot.upForce, 0);
            animator.Play("serve");
            ball.GetComponent<Ball>().hitter = "player";
            ball.GetComponent<Ball>().playing = true;
        }

        if (hitting)  // if we are trying to hit the ball
        {
            if (Input.GetKey(KeyCode.RightArrow))
            {
                MoveAimTarget(Vector3.left); // Move aim target left
            }
            else if (Input.GetKey(KeyCode.LeftArrow))
            {
                MoveAimTarget(Vector3.right); // Move aim target right
            }
        }

        if ((h != 0 || v != 0) && !hitting) // if we want to move and we are not hitting the ball
        {
            transform.Translate(new Vector3(h, 0, v) * speed * Time.deltaTime); // move on the court
        }
    }

    void MoveAimTarget(Vector3 direction)
    {
        Vector3 newPosition = aimTarget.position + direction * speed * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, 2.34f, 7.64f); // Clamp x position
        aimTarget.position = newPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball")&& (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.R) || Input.GetKey(KeyCode.T))) // if we collide with the ball 
        {
            Vector3 dir = aimTarget.position - transform.position; // get the direction to where we want to send the ball
            other.GetComponent<Rigidbody>().velocity = dir.normalized * currentShot.hitForce + new Vector3(0, currentShot.upForce, 0);
            // add force to the ball plus some upward force according to the shot being played

            Vector3 ballDir = ball.position - transform.position; // get the direction of the ball compared to us to know if it is
            if (ballDir.x < 0)                                   // on our right or left side 
            {
                animator.Play("forehand");                        // play a forehand animation if the ball is on our right
            }
            else                                                  // otherwise play a backhand animation 
            {
                animator.Play("backhand");
            }

            // Play the hit sound
            audioSource.PlayOneShot(hitSound);
            ball.GetComponent<Ball>().hitter = "player";
        }
    }

    public void Reset()
    {
        if(servedRight)
            transform.position = serveLeft.position;
        else
            transform.position = serveRight.position;

        servedRight = !servedRight;
    }

    public void PlayStartSound()
    {
        audioSource.PlayOneShot(startSound);
    }
}
