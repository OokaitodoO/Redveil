using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private InputActionReference movementControl;
    [SerializeField] private InputActionReference dashing;
    [SerializeField] private InputActionReference sprint;
    private float _moveSpeed;
    [SerializeField] private float walkingSpeed;
    [SerializeField] private float runningSpeed;
    [FormerlySerializedAs("MaxSpeed")] [SerializeField] private float MaxWalkingSpeed;
    [SerializeField] private float decelerating;
    [SerializeField] private float MaxRunningSpeed;
    [SerializeField] private float dashForce = 10f;
    [SerializeField] private float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    [Header("Animation")] 
    public Animator playerAnimator;
    private bool canDash = true;
    private string animator_directionMagnitude = "directionMagnitude";
    private string animator_Roll = "Roll";
    private string animator_IsRunning = "IsRunning";

    private void Start()
    {
        _moveSpeed = walkingSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        //move
        Vector2 movement = movementControl.action.ReadValue<Vector2>();
        //normalize vector move
        Vector3 direction = new Vector3(movement.x, 0f, movement.y).normalized;
        // playerAnimator.SetFloat(animator_directionMagnitude, direction.magnitude);
        playerAnimator.SetFloat(animator_directionMagnitude, rb.velocity.magnitude);
        
        
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            // Quaternion rotation = Quaternion.Euler(0f, angle, 0f);
            // transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * turnSmoothTime);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            //update movement
            if (rb.velocity.magnitude < MaxWalkingSpeed && !playerAnimator.GetBool(animator_IsRunning))
            {
                rb.velocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            }
            else if (rb.velocity.magnitude < MaxRunningSpeed && playerAnimator.GetBool(animator_IsRunning))
            {
                rb.velocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            }
            
            if (sprint.action.IsPressed())
            {
                playerAnimator.SetBool(animator_IsRunning, true);
                _moveSpeed = runningSpeed;
            }
            else
            {
                playerAnimator.SetBool(animator_IsRunning, false);
                _moveSpeed = walkingSpeed;
            }
        }
        else
        {
            playerAnimator.SetBool(animator_IsRunning, false);
            _moveSpeed = walkingSpeed;
            if (rb.velocity.magnitude > 0.1f)
            {
                rb.velocity -= rb.velocity.normalized * (decelerating * Time.deltaTime);
            }
        }
        
        
        //Dashing
        if (dashing.action.triggered && canDash)
        {
            playerAnimator.SetTrigger(animator_Roll);
            rb.AddForce(transform.forward * dashForce, ForceMode.Impulse);
            canDash = false;
            StartCoroutine(DashCooldown(3f));
        }
    }

    IEnumerator DashCooldown(float timeToColldown)
    {
        yield return new WaitForSeconds(timeToColldown);
        canDash = true;
    }
}
