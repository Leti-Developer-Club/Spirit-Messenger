using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 10f;
    public float laneDistance = 3f; 
    public float sideSpeed = 20f;   
    public float maxSpeed = 30f;
    public float speedIncrement = 1f;
    

    [Header("Jump & Slide Settings")]
    public float jumpForce = 8f;
    public float gravity = -20f;
    public float slideHeight = 0.5f; 
    private float originalHeight;
    private float verticalVelocity;

    private CharacterController controller;

    private Animator animator;
    private int targetLane = 1; 
    private Vector3 targetPosition;

    private Vector3 moveDelta;
    private float targetX;
    private Vector3 sideMove;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        originalHeight = controller.height;
        InputReader.OnSwipe += HandleSwipe;
    }

    private void HandleSwipe(Vector2 direction)
    {   
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0 && targetLane < 2) 
            {
                targetLane++; 
                AudioManager.instance.PlaySFX(AudioManager.instance.swipeSound);
            }
            else if (direction.x < 0 && targetLane > 0) 
            {
                targetLane--;
                AudioManager.instance.PlaySFX(AudioManager.instance.swipeSound);
            }
        }
        else 
        {
            if (direction.y > 0 && controller.isGrounded)
            {
                verticalVelocity = jumpForce;
                animator.Play("Jump");
            }
            else if (direction.y < 0)
            {
                StartCoroutine(Slide());
                animator.Play("Slide");
            }
        }
    }

    void Update()
    {
        // slowly increase speed over time, capped at maxSpeed
        forwardSpeed = Mathf.MoveTowards(forwardSpeed, maxSpeed, speedIncrement * Time.deltaTime);

        moveDelta = Vector3.forward * forwardSpeed * Time.deltaTime;

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -1f; 
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        moveDelta.y = verticalVelocity * Time.deltaTime;

        targetX = (targetLane - 1) * laneDistance;
        
        targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
     
        sideMove = Vector3.Lerp(transform.position, targetPosition, sideSpeed * Time.deltaTime);

        moveDelta.x = sideMove.x - transform.position.x;

        controller.Move(moveDelta);   
    }
    
    private void OnDestroy()
    {
        InputReader.OnSwipe -= HandleSwipe;
    }

    private IEnumerator Slide()
    {
        controller.height = slideHeight;
        controller.center = new Vector3(0, slideHeight / 2, 0); 

        yield return new WaitForSeconds(1.533f); 

        controller.height = originalHeight;
        controller.center = new Vector3(0, originalHeight / 2, 0);
    }
}