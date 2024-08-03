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

public class PlayerController : PlayerStats
{
    [Header("CameraRef")]
    [SerializeField] private Camera mainCam;
    [SerializeField] private Transform lookAtTransform;
    
    [Header("Physics")]
    [SerializeField] private Rigidbody rb;
    private float turnSmoothVelocity;
    private bool canMove;
    private float _moveSpeed;

    [Header("LockOn")] 
    [SerializeField] private CinemachineVirtualCamera _cameraLockOn;
    [SerializeField] private CinemachineFreeLook _cameraFreeLook;
    [SerializeField] private Animator _cameraAnimator;
    [SerializeField] private float _radiusSphereOverlap;
    private string cameraAnimator_LockOn = "LockOn";
    [SerializeField] private bool _isLocked;
    private Collider[] _enemies;
    
    [Header("Collider")] 
    [SerializeField] private GameObject _groundCheck;
    [SerializeField] private GameObject _attackPoint;
    private bool _canAttack;
    private int _currentSwordAtkState;
    [SerializeField] private float _meleeRange;
    [FormerlySerializedAs("_isGround")] [SerializeField] private bool _isGrounded;
    [SerializeField] private float _groundDrag;

    [Header("Animation")] 
    [SerializeField] private GameObject tail;
    public Animator playerAnimator;
    private bool canDash = true;
    private string animation_directionMagnitude = "directionMagnitude";
    private string animation_Roll = "Roll";
    private string animation_IsRunning = "IsRunning";
    private string animation_Falling = "Falling";
    private string animation_IsGrounded = "IsGrounded";
    private string animation_Jumping = "Jumping";
    UpdateAnimation _updateAnimation = new UpdateAnimation();
    
    
    public bool IsLocked
    {
        get => _isLocked;
        set => _isLocked = value;
    }

    protected override void Start()
    {
        base.Start();
        
        //set attributes
        _canAttack = true;
        _moveSpeed = _stats.walkingSpeed;
        // _moveSpeed = walkingSpeed;

        if (!(_stats.actionTapAndHold.action.interactions.Contains("Hold") && _stats.actionTapAndHold.action.interactions.Contains("SlowTap")))
        {
            Debug.Log("exiting contain");
            return;
        }
        DisableTail();
        
        //check missing component
        if(mainCam == null)
        {
            mainCam = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        }
        if (_cameraLockOn == null)
        {
            _cameraLockOn = GameObject.FindWithTag("CamLock").GetComponent<CinemachineVirtualCamera>();
        }
        if (_cameraFreeLook == null)
        {
            _cameraFreeLook = GameObject.FindWithTag("CamFreelook").GetComponent<CinemachineFreeLook>();
        }
        if (_cameraAnimator == null)
        {
            _cameraAnimator = GameObject.FindWithTag("CamState").GetComponent<Animator>();
        }
        
        //check missing cam info
        if (_cameraFreeLook.LookAt == null)
        {
            _cameraFreeLook.LookAt = lookAtTransform;
        }
        if (_cameraFreeLook.Follow == null)
        {
            _cameraFreeLook.Follow = transform;
        }
        
        //Move to camera script
        if (_cameraLockOn.LookAt == null)
        {
            _cameraLockOn.LookAt = GetComponent<LockOnTransform>().lockOn;
        }
        if (_cameraLockOn.Follow == null)
        {
            _cameraLockOn.Follow = transform;
        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (IsAlive)
        {
            //move
            Vector2 movement = _stats.actionMoveControl.action.ReadValue<Vector2>();
            //normalize vector move
            Vector3 direction = new Vector3(movement.x, 0f, movement.y).normalized;
        
            //multi-interaction
            _stats.actionTapAndHold.action.started += context =>
            {
                if (context.interaction is SlowTapInteraction)
                {
                    Jump();
                }
            };
            _stats.actionTapAndHold.action.performed += context =>
            {
                if (context.interaction is HoldInteraction)
                {
                    Sprint();
                }
            };
            _stats.actionTapAndHold.action.canceled += context => {
                if (context.interaction is HoldInteraction)
                {
                    playerAnimator.SetBool(animation_IsRunning, false);
                    _moveSpeed = _stats.walkingSpeed;
                }
            };
            
            //check lock on target mode
            if (!_isLocked)
            {
                if (canMove)
                {
                    NorMove(direction);
                }
                _updateAnimation.NorWalk(playerAnimator, rb, direction);
                
            }
            else
            {
                if (canMove)
                {
                    FocusMove(direction);
                }
                _updateAnimation.FocusWalk(playerAnimator, direction.x, direction.z);
                
            }
        
            //update attacking
            if (_stats.actionLightAtk.action.triggered)
            {
                Attacking();
                rb.velocity = Vector3.zero;
            }
            if (_currentSwordAtkState == 0)
            {
                canMove = true;
            }
            else if(_currentSwordAtkState > 0)
            {
                canMove = false;
            }
            _updateAnimation.Attack(playerAnimator, swordAttackState, _currentSwordAtkState);
        }

    }

    

    private void FixedUpdate()
    {
        //isGround check
        _isGrounded = Physics.CheckBox(_groundCheck.transform.position, new Vector3(0.5f, 0.125f, 0.5f), Quaternion.identity, _stats.groundLayer);
        //When player falling
        if (rb.velocity.y < 0 && !_isGrounded)
        {
            // playerAnimator.SetBool(animation_Falling, true); old animation
        }
    }

    //Use for test (will change base on stamina)
    IEnumerator DashCooldown(float timeToCooldown)
    {
        yield return new WaitForSeconds(timeToCooldown);
        canDash = true;
    }

    private void NorDashing()
    {
        if (CurrentStamina > _stats.rollingStaminaUsed)
        {
            rb.AddForce(transform.forward * _stats.rollingForce, ForceMode.Impulse);
            canDash = false;
            CurrentStamina -= _stats.rollingStaminaUsed;
            StartCoroutine(DashCooldown(1f));
        }
    }

    private void FocusDashing(Vector3 direction, Vector2 controller)
    {
        if (CurrentStamina > _stats.rollingStaminaUsed)
        {
            if (controller == Vector2.zero)
            {
                rb.AddForce(-transform.forward * _stats.rollingForce, ForceMode.Impulse);
                canDash = false;
                CurrentStamina -= _stats.rollingStaminaUsed;
                StartCoroutine(DashCooldown(1f));
            }
            else
            {
                rb.AddForce(direction * _stats.rollingForce, ForceMode.Impulse);
                canDash = false;
                CurrentStamina -= _stats.rollingStaminaUsed;
                StartCoroutine(DashCooldown(1f));
            }
        }
        
    }

    
    //Moving character
    public void NorMove(Vector3 direction)
    {
        //IsGrounded walking
        if (direction.magnitude >= 0.1f && _isGrounded)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, _stats.turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            //Update movement new naimation
            rb.velocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
        }
        else //Running
        {
            _moveSpeed = _stats.walkingSpeed;
        }
       

        //Add ground friction
        if (_isGrounded)
        {
            rb.drag = _groundDrag;
            
            //Dashing
            if (_stats.actionRolling.action.triggered && canDash)
            {
                NorDashing();
            }
        }
        else
        {
            rb.drag = 0f;
        }
    }

    private Vector3 dashDir;
    public void FocusMove(Vector3 direction)
    {
        
        //IsGrounded walking
        if (direction.magnitude >= 0.1f && _isGrounded)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, _stats.turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            dashDir = moveDir;
            rb.velocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            
        }
        else //Running
        {
            _moveSpeed = _stats.walkingSpeed;
        }
       

        //Add ground friction
        if (_isGrounded)
        {
            rb.drag = _groundDrag;
            
            //Dashing
            if (_stats.actionRolling.action.triggered && canDash)
            {
                FocusDashing(dashDir, _stats.actionMoveControl.action.ReadValue<Vector2>());
            }
        }
        else
        {
            rb.drag = 0f;
        }
        
        Vector3 _direction = _cameraLockOn.GetComponent<SecCamera>().Target.position - this.transform.position;
        transform.rotation = Quaternion.LookRotation(new Vector3(_direction.x, 0, _direction.z));
    }
    
    //player sprint
    public void Sprint()
    {
        _moveSpeed = _stats.runningSpeed;
    }

    //player jump
    public void Jump()
    {
        if (_isGrounded && canMove)
        {
            rb.AddForce(Vector3.up * _stats.jumpingForce, ForceMode.Impulse);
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


    private string swordAttackState = "swordAttackState";
    public void Attacking()
    {
        if (_canAttack)
        {
            _canAttack = false;
            _currentSwordAtkState += 1;
        }
    }

    private float timer = 0;
    IEnumerator CountAtkTime(float delayTime)
    {
        while (_canAttack == true && _currentSwordAtkState != 0)
        {
            timer += Time.deltaTime;
            if (timer > delayTime) //reset attack state
            {
                _currentSwordAtkState = 0;
                timer = 0;
            }

            yield return null;
        }
    }
    
    public void EndAttackAnimEvent()
    {
        _canAttack = true;
        StartCoroutine(CountAtkTime(0.250f));
        timer = 0;
    }

    public void EndSwordCombo()
    {
        timer = 0;
        _currentSwordAtkState = 0;
        _canAttack = true;
    }
    
    public void AttackingAnimEvent()
    {
        Collider[] enemies = Physics.OverlapSphere(_attackPoint.transform.position, _meleeRange, LayerManage.instance.GetEnemyLayer());
        foreach (Collider enemy in enemies)
        {
            GameObject _enemy = enemy.gameObject;
            if (_enemy.CompareTag("Boss"))
            {
                _enemy.GetComponent<MonsterStats>().TakeDamage(_stats.swordLightAtkDamage);
            }
        }
    }
    
    void EnableTail()
    {
        tail.SetActive(true);
    }

    void DisableTail() 
    { 
        tail.SetActive(false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(_attackPoint.transform.position, _meleeRange);
    }
}

public class UpdateAnimation
{
    public void Run()
    {
        
    }

    public void Idle()
    {
        
    }

    //need to blend animation
    private float _norWalkY = 0;
    private float _norWalkX = 0;
    public void NorWalk(Animator animator, Rigidbody rb, Vector3 direction)
    {
        _norWalkY = Mathf.Abs(direction.z);
        _norWalkX = direction.x;

        if (_norWalkY > 1)
        {
            _norWalkY = 1;
        }
        else if (_norWalkY < -1)
        {
            _norWalkY = -1;
        }
        
        animator.SetFloat("y", _norWalkY);
        animator.SetFloat("x", _norWalkX);
    }

    //need to blend animation
    public void FocusWalk(Animator animator, float x, float y)
    {
        //limit X
        if (x >= 1)
        {
             x = 1;
        }
        else if (x <= -1)
        {
            x = -1;
        }
        //limit Y
        if (y >= 1)
        {
            y = 1;
        }
        else if(y <= -1)
        {
            y = -1;
        }
        
        //update walk animator
        animator.SetFloat("x", x);
        animator.SetFloat("y", y);
    }

    public void Roll()
    {
        
    }

    public void Attack(Animator animator, string animName,int state)
    {
        animator.SetInteger(animName, state);
    }

    public void Jump()
    {
        
    }
    
}
