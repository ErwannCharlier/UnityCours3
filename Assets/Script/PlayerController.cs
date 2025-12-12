using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : Entity
{
    private Animator animator;
    private float rotationSpeed = 30;
    private Vector3 inputVec;
    private Vector3 targetDirection;
    // Start is called before the first frame update
    void Start()
    {
        SetPlayerOne();
        animator = GetComponent<Animator>();
    }
    void SetPlayerOne()
    {
        Name = "PlayerOne";
    }

    IEnumerator AnimPause(float pauseTime)
    {
        yield return new WaitForSeconds(pauseTime);
    }

    void UpdateMovement()
    {
        GetCameraRelativeMovement();
        RotateTowardMovementDirection();
    }

    void RotateTowardMovementDirection()
    {
        if (inputVec != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(targetDirection),
                Time.deltaTime * rotationSpeed);
        }
    }

    void GetCameraRelativeMovement()
    {
        Transform cameraTransform = Camera.main.transform;

        Vector3 forward = cameraTransform.TransformDirection(Vector3.forward);
        forward.y = 0;
        forward = forward.normalized;

        Vector3 right = new Vector3(forward.z, 0, -forward.x);

        float horizontal = Input.GetAxisRaw("HorizontalPlayerOne");
        float vertical = Input.GetAxisRaw("VerticalPlayerOne");

        targetDirection = horizontal * right + vertical * forward;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("HorizontalPlayerOne");
        float vertical = Input.GetAxisRaw("VerticalPlayerOne");
        inputVec = new Vector3(horizontal, 0, vertical);

        animator.SetFloat("Input X", horizontal);
        animator.SetFloat("Input Z", vertical);

        if (vertical != 0 || horizontal != 0)
        {
            animator.SetBool("Moving", true);
        }
        else
            animator.SetBool("Moving", false);

        if (Input.GetButtonDown("AttackPlayerOne"))
        {
            animator.SetTrigger("Attack1Trigger");
            StartCoroutine(AnimPause(1.2f));
        }
        UpdateMovement();
    }

    void FootR() { }
    void FootL() { }
    void Hit() { }
}
