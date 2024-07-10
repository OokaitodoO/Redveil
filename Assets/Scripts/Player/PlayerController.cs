using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    [SerializeField] private Rigidbody rb;
    
    
    [Header("Input")]
    [FormerlySerializedAs("movementControl")] [SerializeField] private InputActionReference moveControl;
    [FormerlySerializedAs("dashing")] [SerializeField] private InputActionReference dash;
    [SerializeField] private InputActionReference sprint;
    [FormerlySerializedAs("jumping")] [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference changeWeapon;
    [SerializeField] private InputActionReference lightAtk;
    [SerializeField] private InputActionReference heavyAtk;
    [SerializeField] private InputActionReference heal;
    [FormerlySerializedAs("_actionReference")] [SerializeField] private InputActionReference tapAndHold;
    [SerializeField] private InputActionReference LockEnemy;
    
    
    [Header("Stats")]
    private float _moveSpeed;
    [SerializeField] private float walkingSpeed;
    [SerializeField] private float runningSpeed;
    [SerializeField] private float jumpingForce;
    [FormerlySerializedAs("MaxSpeed")] [SerializeField] private float MaxWalkingSpeed;
    [SerializeField] private float decelerating;
    [SerializeField] private float MaxRunningSpeed;
    [SerializeField] private float dashForce = 10f;
    [SerializeField] private float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    [Header("LockOn")] 
    [SerializeField] private CinemachineVirtualCamera _cameraLockOn;
    [SerializeField] private Animator _cameraAnimator;
    [SerializeField] private float _radiusSphereOverlap;
    [SerializeField] private LayerMask _enemyLayer;
    public LayerMask EnemyLayer
    {
        get => _enemyLayer;
    }
    [SerializeField] private LayerMask _enviroLayer;
    public LayerMask EnviroLayer
    {
        get => _enviroLayer;
    }
    private string cameraAnimator_LockOn = "LockOn";
    [SerializeField] private bool _isLocked;
    private Collider[] _enemies;
    
    [Header("Collider")] 
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private GameObject _groundCheck;
    [FormerlySerializedAs("_isGround")] [SerializeField] private bool _isGrounded;
    [SerializeField] private float _groundDrag;

    [Header("Animation")] 
    public Animator playerAnimator;
    private bool canDash = true;
    private string animation_directionMagnitude = "directionMagnitude";
    private string animation_Roll = "Roll";
    private string animation_IsRunning = "IsRunning";
    private string animation_Falling = "Falling";
    private string animation_IsGrounded = "IsGrounded";
    private string animation_Jumping = "Jumping";

    public bool IsLocked
    {
        get => _isLocked;
        set => _isLocked = value;
    }

    private void Start()
    {
        _moveSpeed = walkingSpeed;

        if (!(tapAndHold.action.interactions.Contains("Hold") && tapAndHold.action.interactions.Contains("SlowTap")))
        {
            Debug.Log("exiting contain");
            return;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        //move
        Vector2 movement = moveControl.action.ReadValue<Vector2>();
        //normalize vector move
        Vector3 direction = new Vector3(movement.x, 0f, movement.y).normalized;
        playerAnimator.SetFloat(animation_directionMagnitude, rb.velocity.magnitude);
        
        //multi-interaction
        tapAndHold.action.started += context =>
        {
            if (context.interaction is SlowTapInteraction)
            {
                Jump();
            }
        };
        tapAndHold.action.performed += context =>
        {
            if (context.interaction is HoldInteraction)
            {
                Sprint();
            }
        };
        tapAndHold.action.canceled += context => {
            if (context.interaction is HoldInteraction)
            {
                playerAnimator.SetBool(animation_IsRunning, false);
                _moveSpeed = walkingSpeed;
            }
        };

        _enemies = Physics.OverlapSphere(transform.position, _radiusSphereOverlap, _enemyLayer);
        // Debug.Log(distance);
        if (!_isLocked)
        {
            NorMove(direction);
            // if (LockEnemy.action.triggered)
            // {
            //     _isLocked = true;
            //     // _cameraLockOn.LockOnEnemy(_enemies);
            //     // TriggerCamState();
            // }
        }
        else
        {
            NorMove(direction);
            FocusMove();
            // if (LockEnemy.action.triggered)
            // {
            //     _isLocked = false;
            //     // _cameraLockOn.UnlockOn();
            //     // TriggerCamState();
            // }
        }



    }

    private void FixedUpdate()
    {
        //isGround check
        _isGrounded = Physics.CheckBox(_groundCheck.transform.position, new Vector3(0.5f, 0.125f, 0.5f), Quaternion.identity, _groundLayer);
        //When player falling
        if (rb.velocity.y < 0 && !_isGrounded)
        {
            playerAnimator.SetBool(animation_Falling, true);
        }
    }

    //Use for test (will change base on stamina)
    IEnumerator DashCooldown(float timeToCooldown)
    {
        yield return new WaitForSeconds(timeToCooldown);
        canDash = true;
    }
    
    //Moving character
    public void NorMove(Vector3 direction)
    {
        if (direction.magnitude >= 0.1f && _isGrounded)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            //update movement
            if (!playerAnimator.GetBool(animation_IsRunning))
            {
                rb.velocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            }
            else if (playerAnimator.GetBool(animation_IsRunning))
            {
                rb.velocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            }
        }
        else
        {
            playerAnimator.SetBool(animation_IsRunning, false);
            _moveSpeed = walkingSpeed;
        }

        //Add ground friction
        if (_isGrounded)
        {
            playerAnimator.SetBool(animation_Falling, false);
            rb.drag = _groundDrag;
            
            //Dashing
            if (dash.action.triggered && canDash)
            {
                playerAnimator.SetTrigger(animation_Roll);
                rb.AddForce(transform.forward * dashForce, ForceMode.Impulse);
                canDash = false;
                StartCoroutine(DashCooldown(3f));
            }
        }
        else
        {
            rb.drag = 0f;
        }
        playerAnimator.SetBool(animation_IsGrounded, _isGrounded);
    }

    public void FocusMove()
    {
        Vector3 direction = _cameraLockOn.GetComponent<SecCamera>().Target.position - this.transform.position;
        transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        // transform.LookAt(_cameraLockOn.LookAt.transform, Vector3.up);
    }
    
    //player sprint
    public void Sprint()
    {
        playerAnimator.SetBool(animation_IsRunning, true);
        _moveSpeed = runningSpeed;
    }

    //player jump
    public void Jump()
    {
        if (_isGrounded)
        {
            playerAnimator.SetTrigger(animation_Jumping);
            rb.AddForce(Vector3.up * jumpingForce, ForceMode.Impulse);
        }
    }

    public void TriggerCamState()
    {
        if (_cameraAnimator.GetBool(cameraAnimator_LockOn))
        {
            _cameraAnimator.SetBool(cameraAnimator_LockOn,false);
        }
        else
        {
            _cameraAnimator.SetBool(cameraAnimator_LockOn,true);
        }
    }

    private void OnDrawGizmos()
    {
        // Gizmos.DrawWireSphere(transform.position, _radiusSphereOverlap);
    }
}
