using System;
using System.Collections;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class PlayerMovementController : MonoBehaviour, IResetPowerUp
{
    /*[Header("CameraRef")]
    public CinemachineVirtualCamera norCamera;
    private CameraShakeController _cameraShake;
    [SerializeField] private Camera mainCam;
    [SerializeField] private Transform lookAtTransform;
    
    [Header("Physics")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private CapsuleCollider _capsuleCollider;
    private float turnSmoothVelocity;
    [SerializeField] private bool canMove;
    [SerializeField] private bool isWalking;
    public bool IsAbleMove
    {
        get
        {
            return canMove;
        }
    }
    [SerializeField]private float _moveSpeed;
    public bool IsAbleDamage
    {
        get
        {
            return ableTakeDamage;
        }
    }

    [Header("AudioData")] 
    public AudioObject audioData;
    public AudioObject walkAudioData;
    public List<AudioClip> swordATKSound;  
    public List<AudioClip> swordATKMissSound;
    public List<AudioClip> axeATKSound;
    public GameObject SFXPrefab;
    //Delegater
    public delegate void playerAttack();
    public static playerAttack OnSwordAttack;
    public static playerAttack OnSwordMissAttack;
    public static playerAttack OnAxeAttack;

    [FormerlySerializedAs("_cameraLockOn")]
    [Header("LockOn")] 
    [SerializeField] private CinemachineVirtualCamera _cameraTargetLocking;
    [SerializeField] private CameraAimController _cameraAim;
    // [SerializeField] private CinemachineFreeLook _cameraFreeLook;
    [SerializeField] private Animator _cameraAnimator;
    [SerializeField] private float _radiusSphereOverlap;
    private string cameraAnimator_LockOn = "LockOn";
    [SerializeField] private bool _isLocked;
    private Collider[] _enemies;
    
    [Header("Collider")] 
    [SerializeField] private GameObject _groundCheck;
    [SerializeField] private GameObject _attackPoint;
    private bool _canAttack;
    public bool canAttack
    {
        set
        {
            _canAttack = value;
        }
    }
    private int _currentSwordAtkState;
    public int CurrentSwordAtkState
    {
        get { return _currentSwordAtkState; }
        set { _currentSwordAtkState = value; }
    }
    private int _currentAxeAtkState;
    public int CurrentAxeAtkState
    {
        get
        {
            return _currentAxeAtkState;
        }

        set
        {
            _currentAxeAtkState = value;
        }
    }
    [SerializeField] private float _meleeRange;
    [FormerlySerializedAs("_isGround")] [SerializeField] private bool _isGrounded;
    [SerializeField] private float _groundDrag;

    [Header("Animation")] 
    // [SerializeField] private GameObject tail;
    public Animator playerAnimator;
    private PlayerUpdateAnimation _animationController;
    private bool canDash = true;
    public bool isRunning = false;
    private string animation_directionMagnitude = "directionMagnitude";
    private string animation_Roll = "Roll";
    private string animation_IsRunning = "IsRunning";
    private string animation_Falling = "Falling";
    private string animation_IsGrounded = "IsGrounded";
    private string animation_Jumping = "Jumping";
    // UpdateAnimation _updateAnimation = new UpdateAnimation();

    // [Header("Player state")] 
    // public PlayerMoveState moveState;
    
    [Header("Player shooting gun")] [Tooltip("Define attribute for player shooting gun")] 
    [SerializeField] private float _maxShootDistance = 100f;
    private int _reloadCount = 0;
    [Tooltip("Number of time to attack for reload magazine")]
    [SerializeField] private int _attackTimeReload;
    // public int CurrentMagazine { get; private set; }
    public bool IsReloading { get; private set; }

    public bool IsLocked
    {
        get => _isLocked;
        set => _isLocked = value;
    }

    private void Awake()
    {
        CameraShaker = norCamera.GetComponent<CameraShakeController>();
    }

    protected void OnEnable()
    {
        GameManager.OnGamePlayReset += Respawn;
        OnSwordAttack += SwordAttackSound;
        OnSwordMissAttack += SwordAttackMissSound;
        OnAxeAttack += AxeAttackSound;
    }
    
    protected void OnDisable()
    {
        GameManager.OnGamePlayReset -= Respawn;
        OnSwordAttack -= SwordAttackSound;
        OnSwordMissAttack -= SwordAttackMissSound;
        OnAxeAttack -= AxeAttackSound;
    }

    protected override void Start()
    {
        base.Start();
        
        //set attributes
        _canAttack = true;
        _moveSpeed = _stats.walkingSpeed;
        CurrentMagazine = _stats.MAXMAGAZINE;
        // _moveSpeed = walkingSpeed;

        moveState = PlayerMoveState.NorMove;

        if (!(_stats.actionTapAndHold.action.interactions.Contains("Hold") && _stats.actionTapAndHold.action.interactions.Contains("SlowTap")))
        {
            Debug.Log("exiting contain");
            return;
        }

        //Add all audio to audio dictionary struct
        foreach (var data in audioData.AudioList)
        {
            audioData.audioDict.TryAdd(data._name, data._audio);
        }

        #region InitSound
        
        #region SwordSound
        //Set audio list (swordATK)
        swordATKSound.Add(audioData.audioDict["SwordATK_HitBoss1"]);
        swordATKSound.Add(audioData.audioDict["SwordATK_HitBoss2"]);
        swordATKSound.Add(audioData.audioDict["SwordATK_HitBoss3"]);
        swordATKSound.Add(audioData.audioDict["SwordATK_HitBoss4"]);
        //Set audio list (swordATKMiss)
        swordATKMissSound.Add(audioData.audioDict["SwordATK_Miss1"]);
        swordATKMissSound.Add(audioData.audioDict["SwordATK_Miss2"]);
        swordATKMissSound.Add(audioData.audioDict["SwordATK_Miss3"]);
        swordATKMissSound.Add(audioData.audioDict["SwordATK_Miss4"]);
        #endregion

        #region AxeSound
        axeATKSound.Add(audioData.audioDict["AxeATK_HitBoss1"]);
        axeATKSound.Add(audioData.audioDict["AxeATK_HitBoss2"]);
        axeATKSound.Add(audioData.audioDict["AxeATK_HitBoss3"]);
        #endregion
        
        
        
        #endregion
        

        #region TakeMissingComponent
        
        //check missing component
        if(mainCam == null)
        {
            mainCam = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
        }
        if (_cameraTargetLocking == null)
        {
            _cameraTargetLocking = GameObject.FindWithTag("CamLock").GetComponent<CinemachineVirtualCamera>();
        }
        if (_cameraAnimator == null)
        {
            _cameraAnimator = GameObject.FindWithTag("CamState").GetComponent<Animator>();
        }
        
        
        //Move to camera script
        if (_cameraTargetLocking.LookAt == null)
        {
            _cameraTargetLocking.LookAt = GetComponent<LockOnTransform>().lockOn;
        }
        if (_cameraTargetLocking.Follow == null)
        {
            _cameraTargetLocking.Follow = transform;
        }
        
        //update animation script
        if (!GetComponent<PlayerUpdateAnimation>())
        {
            _animationController = gameObject.AddComponent<PlayerUpdateAnimation>();
        }
        else
        {
            _animationController = GetComponent<PlayerUpdateAnimation>();
        }

        #endregion
        
        NotifyObservers(PlayerAction.Test);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (gameObject.activeInHierarchy)
        {
            if (isAlive)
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
                        if (!playerAnimator.GetBool("isDashing"))
                        {
                            Jump();
                        }
                    }
                };
                _stats.actionTapAndHold.action.performed += context =>
                {
                    if (context.interaction is HoldInteraction)
                    {
                        //Kuy game kak
                        Sprint(movement);
                    }
                };
                _stats.actionTapAndHold.action.canceled += context => {
                    if (context.interaction is HoldInteraction)
                    {
                        _moveSpeed = _stats.walkingSpeed;
                        if(playerAnimator)
                            playerAnimator.SetBool("isRunning", false);
                        isRunning = false;
                    }
                };
            
                //move
                if (canMove)
                {
                    switch (moveState)
                    {
                        case PlayerMoveState.NorMove:
                            ChangeWeapon();
                            NorMove(direction);
                            _animationController.NorWalk(playerAnimator, rb, direction);
                            break;
                        case PlayerMoveState.FocusMove:
                            ChangeWeapon();
                            NorMove(direction);
                            // FocusMove(direction);
                            _animationController.FocusWalk(playerAnimator, direction.x, direction.z);
                            break;
                        case PlayerMoveState.AimMove:
                            AimMove(direction);
                            GunShooting();
                            _animationController.NorWalk(playerAnimator, rb, direction);
                            break;
                        default:
                            break;
                    }
                
                    UseHeal();
                    if (playerAnimator.GetBool("isHealing"))
                    {
                        SlowMoveSpeed();
                        if (isRunning)
                        {
                            if(playerAnimator)
                                playerAnimator.SetBool("isRunning", false);
                            isRunning = false;
                        }
                    }

                    //Running condition
                    if (isRunning)
                    {
                        if (CurrentStamina > _stats.runningStaminaUsed * Time.deltaTime)
                        {
                            CurrentStamina -= _stats.runningStaminaUsed * Time.deltaTime;
                        }
                        else
                        {
                            _moveSpeed = _stats.walkingSpeed;
                            if(playerAnimator)
                                playerAnimator.SetBool("isRunning", false);
                            isRunning = false;
                        }
                    }
                    
                }
            
                //update attacking
                if (_stats.actionLightAtk.action.triggered)
                {
                    if (_isGrounded && !playerAnimator.GetBool("isHealing") && !playerAnimator.GetBool("isDashing") &&
                        !playerAnimator.GetBool("HoldGun"))
                    {
                        rb.linearVelocity = Vector3.zero;
                        switch (currentWeapon)
                        {
                            case PlayerWeapons.Sword:
                                SwordAttacking();
                                break;
                            case PlayerWeapons.Axe:
                                AxeAttacking();
                                break;
                            default:
                                break;
                        }
                    
                    }
                }
            
                //Update potion status
                if (canMove)
                {
                    if (healingPotion > 0)
                    {
                        playerAnimator.SetBool("emptyPotion", false);
                    }
                    else if(healingPotion <= 0)
                    {
                        playerAnimator.SetBool("emptyPotion", true);
                    }    
                }
            
                //cant move while attacking
                if (!playerAnimator.GetBool("isKnock"))
                {
                    switch (currentWeapon)
                    {
                        case PlayerWeapons.Sword:
                            if (_currentSwordAtkState == 0)
                            {
                                canMove = true;
                            }
                            else if(_currentSwordAtkState > 0)
                            {
                                canMove = false;
                            }
                            break;
                        case PlayerWeapons.Axe:
                            if (_currentAxeAtkState == 0)
                            {
                                canMove = true;
                            }
                            else if (_currentAxeAtkState > 0)
                            {
                                canMove = false;
                            }
                            break;
                    }
                }
                _animationController.Attack(playerAnimator, swordAttackState, _currentSwordAtkState);
                _animationController.Attack(playerAnimator, axeAttackState, _currentAxeAtkState);
            }    
        }
        
    }
    
    private void FixedUpdate()
    {
        //isGround check
        _isGrounded = Physics.CheckBox(_groundCheck.transform.position, new Vector3(0.5f, 0.25f, 0.5f), Quaternion.identity, _stats.groundLayer);
        playerAnimator.SetBool("isGrounded", _isGrounded);
        //When player falling
        if (rb.linearVelocity.y < 0 && !_isGrounded)
        {
            // playerAnimator.SetBool(animation_Falling, true); old animation
            _animationController.Falling();
        }
    }

    private void UseHeal()
    {
        if (_stats.actionHealing.action.triggered &&
            _stats.healingPotion > 0)
        {
            if(!playerAnimator.GetBool("isHealing"))
                _animationController.Healing();
        }
    }

    public void HealAnimEvent()
    {
        healingPotion -= 1;
        CurrentHealth = _stats.MAXHEALTH;
    }

    private void ChangeWeapon()
    {
        if (_stats.actionChangeWeapon.action.triggered)
        {
            //player animation and switch player's weapon
            _animationController.ChangeWeapon();
            if (currentWeapon == PlayerWeapons.Sword)
            {
                currentWeapon = PlayerWeapons.Axe;
            }
            else if (currentWeapon == PlayerWeapons.Axe)
            {
                currentWeapon = PlayerWeapons.Sword;                
            }
        }
    }

    public void AbleMoving()
    {
        canMove = true;
        canDash = true;
    }

    public void DisableMoving()
    {
        canMove = false;
        canDash = false;
    }
    

    #region Rolling
    IEnumerator DashCooldown(float timeToCooldown)
    {
        yield return new WaitForSeconds(timeToCooldown);
        canDash = true;
    }

    private void NorDashing()
    {
        if (CurrentStamina > _stats.rollingStaminaUsed && !playerAnimator.GetBool("isDashing") &&
            !playerAnimator.GetBool("isHealing"))
        {
            // rb.AddForce(transform.forward * _stats.rollingForce, ForceMode.Impulse);
            canDash = false;
            ableTakeDamage = false;
            CurrentStamina -= _stats.rollingStaminaUsed;
            _animationController.Dash(playerAnimator, _capsuleCollider);
            // StartCoroutine(DashCooldown(1f));
        }
    }

    private void FocusDashing(Vector3 direction, Vector2 controller)
    {
        if (CurrentStamina > _stats.rollingStaminaUsed && !playerAnimator.GetBool("isDashing"))
        {
            if (controller == Vector2.zero)
            {
                // rb.AddForce(-transform.forward * _stats.rollingForce, ForceMode.Impulse);
                canDash = false;
                ableTakeDamage = false;
                CurrentStamina -= _stats.rollingStaminaUsed;
                // StartCoroutine(DashCooldown(1f));
                _animationController.Dash(playerAnimator, _capsuleCollider);
            }
            else
            {
                // rb.AddForce(direction * _stats.rollingForce, ForceMode.Impulse);
                canDash = false;
                ableTakeDamage = false;
                CurrentStamina -= _stats.rollingStaminaUsed;
                // StartCoroutine(DashCooldown(1f));
                _animationController.Dash(playerAnimator, _capsuleCollider);
            }
        }
    }

    public void DashAnimEvent()
    {
        rb.AddForce(transform.forward * _stats.rollingForce, ForceMode.Impulse);
    }

    public void EnableTakeDamage()
    {
        ableTakeDamage = true;
    }
    

    #endregion
    
    #region Moving
    private Vector3 dashDir;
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
            
            rb.linearVelocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            isWalking = true;
        }
        else if (direction.magnitude < 0.1f && _isGrounded)
        {
            isWalking = false;
        }
       

        //Add ground friction
        if (_isGrounded)
        {
            rb.linearDamping = _groundDrag;
            
            //Dashing
            if (_stats.actionRolling.action.triggered)
            {
                NorDashing();
            }
        }
        else
        {
            rb.linearDamping = 0f;
        }
    }
    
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
            rb.linearVelocity += moveDir.normalized * (_moveSpeed * Time.deltaTime);
            
        }
       

        //Add ground friction
        if (_isGrounded)
        {
            rb.linearDamping = _groundDrag;
            
            //Dashing
            if (_stats.actionRolling.action.triggered)
            {
                Debug.Log($"Focus dash");
                FocusDashing(dashDir, _stats.actionMoveControl.action.ReadValue<Vector2>());
            }
        }
        else
        {
            rb.linearDamping = 0f;
        }
        
        Vector3 _direction = _cameraTargetLocking.GetComponent<CameraTargetLockingController>().Target.position - this.transform.position;
        transform.rotation = Quaternion.LookRotation(new Vector3(_direction.x, 0, _direction.z));
    }

    public void AimMove(Vector3 direction)
    {
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, _stats.turnSmoothTime);
        // transform.rotation = Quaternion.Euler(0f, angle, 0f);
        
        if (direction.magnitude >= 0.1f && _isGrounded)
        {
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            rb.linearVelocity += moveDir.normalized * (_moveSpeed/2 * Time.deltaTime);
            Quaternion rotation = Quaternion.Euler(0, mainCam.transform.eulerAngles.y, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, _stats.turnSmoothTime);
        }
        else if(direction.magnitude < 0.1f && _isGrounded)
        {
            Quaternion rotation = Quaternion.Euler(0, mainCam.transform.eulerAngles.y, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, _stats.turnSmoothTime);
        }
    }
    
    
    //player sprint
    public void Sprint(Vector2 input)
    {
        if (isWalking)
        {
            _moveSpeed = _stats.runningSpeed;
            if(playerAnimator)
                playerAnimator.SetBool("isRunning", true);
            isRunning = true;
        }
    }

    //player jump
    public void Jump()
    {
        if (_isGrounded && canMove)
        {
            if (CurrentStamina >= _stats.jumpStaminaUsed &&
                !playerAnimator.GetBool("isJumping"))
            {
                _animationController.Jump();
                CurrentStamina -= _stats.jumpStaminaUsed;
            }
        }
    }

    public void JumpAnimEvent()
    {
        //Add force at jump frame (Jump animation)
        rb.AddForce(Vector3.up * _stats.jumpingForce, ForceMode.Impulse);
    }
    
    //slow player move speed
    public void SlowMoveSpeed()
    {
        _moveSpeed = _stats.aimingWalkSpeed;
    }

    public void CancelSlowMoveSpeed()
    {
        _moveSpeed = _stats.walkingSpeed;
    }

    #endregion

    #region Attacking

    #region SwordAttacking
    private string swordAttackState = "swordAttackState";
    public void SwordAttacking()
    {
        if (_canAttack)
        {
            if(moveState == PlayerMoveState.FocusMove)
                RotatePlayerAttacking();
            _canAttack = false;
            CurrentStamina -= _stats.swordAtkStaminaUsed;
            _currentSwordAtkState += 1;
        }
    }
    public void EndSwordCombo()
    {
        timer = 0;
        _currentSwordAtkState = 0;
        _canAttack = true;
    }
    #endregion
    
    #region AxeAttacking

    private string axeAttackState = "axeAttackState";
    public void AxeAttacking()
    {
        if (_canAttack)
        {
            if(moveState == PlayerMoveState.FocusMove)
                RotatePlayerAttacking();
            CurrentStamina -= _stats.axeAtkStaminaUsed;
            _canAttack = false;
            _currentAxeAtkState += 1;
        }   
    }

    public void EndAxeCombo()
    {
        timer = 0;
        _currentAxeAtkState = 0;
        _canAttack = true;
    }
    #endregion
    
    private float timer = 0;
    IEnumerator CountAtkTime(float delayTime)
    {
        while ((_canAttack == true && _currentSwordAtkState != 0) ||
               (_canAttack == true && _currentAxeAtkState != 0))
        {
            timer += Time.deltaTime;
            if (timer > delayTime) //reset attack state
            {
                switch (currentWeapon)
                {
                    case PlayerWeapons.Sword:
                        _currentSwordAtkState = 0;
                        break;
                    case PlayerWeapons.Axe:
                        _currentAxeAtkState = 0;
                        break;
                    default:
                        break;
                }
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
    
    public void AttackingAnimEvent()
    {
        Collider[] enemies = Physics.OverlapSphere(_attackPoint.transform.position, _meleeRange, LayerManager.instance.GetEnemyLayer());

        if (enemies.Length != 0)
        {
            foreach (Collider enemy in enemies)
            {
                GameObject _enemy = enemy.gameObject;
                if (_enemy.CompareTag("Boss") || _enemy.CompareTag("Monster"))
                {
                    if (_enemy.TryGetComponent(out BossPart bossPart))
                    {
                        switch (currentWeapon)
                        {
                            case PlayerWeapons.Sword:
                                OnSwordAttack?.Invoke();
                                bossPart.TakeDamage(_stats.swordLightAtkDamage);
                                ReloadCount(1);
                                break;
                            case PlayerWeapons.Axe:
                                OnAxeAttack?.Invoke();
                                bossPart.TakeDamage(_stats.axeLightAtkDamage);
                                ReloadCount(3);
                                break;
                            default:
                                break;
                        }
                    }
                }
            }    
        }
        else
        {
            //Play sound attack missed
            switch (currentWeapon)
            {
                case PlayerWeapons.Sword:
                    OnSwordMissAttack?.Invoke();
                    break;
                case PlayerWeapons.Axe:
                    OnAxeAttack?.Invoke();
                    break;
                default:
                    break;
            }
            
        }
        
        
        rb.AddForce(transform.forward * 2.5f, ForceMode.Impulse);
    }
    
    public void RotatePlayerAttacking()
    {
        Vector3 direction = _cameraTargetLocking.LookAt.position - transform.position;
        // float angle = Vector3.Angle(direction, transform.forward) * Mathf.Rad2Deg;
        // transform.rotation = Quaternion.Euler(0, angle, 0);

        
        
        var newDirection = Vector3.RotateTowards(transform.forward, direction, 360, 0);
        transform.rotation = Quaternion.LookRotation(newDirection);
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);

    }

    #region GunAttacking

    public void GunShooting()
    {
        RaycastHit hit;
        if (_stats.actionShoot.action.triggered && !IsReloading)
        {
            if (CurrentMagazine > 0)
            {
                NotifyObservers(PlayerAction.Shooting);
                if (Physics.Raycast(_cameraAim.transform.position, _cameraAim.transform.forward, 
                        out hit, _maxShootDistance, LayerManager.instance.GetEnemyLayer()))
                {
                    //Custom logic shooting here
                    Debug.Log($"Cast hit enemy");
                    if (hit.transform.CompareTag("Boss") || hit.transform.CompareTag("Monster"))
                    {
                        if (hit.transform.TryGetComponent(out BossPart bossPart))
                        {
                            if (bossPart.isHead)
                            {
                                //Check if its boss head
                                bossPart.TakeDamage(_stats.shootingDamage);
                                //Call boss function stunning
                            }
                        }
                    }
                }
                //Decrease ammo
                CurrentMagazine -= 1;    
                var audioController = GetComponent<PlayerAudioControler>();
                audioController.GunShot();
            }
            else
            {
                // //Reloading
                // IsReloading = true;
                // Invoke(nameof(ReloadMagazine), 3f);
                var audioController = GetComponent<PlayerAudioControler>();
                audioController.GunNoAmmo();
            }
        }
        
    }

    public void ReloadMagazine()
    {
        CurrentMagazine = _stats.MAXMAGAZINE;
        IsReloading = false;
    }

    
    public void ReloadCount(int num)
    {
        if (_reloadCount < 6)
        {
            //Count
            _reloadCount += num;
        }
        else if (_reloadCount >= 6)
        {
            //Increase 1 ammo
            if (CurrentMagazine < 8)
            {
                CurrentMagazine += 1;
                _reloadCount -= 6;
                var audioController = GetComponent<PlayerAudioControler>();
                audioController.GetAmmo();
            }
        }
        Debug.Log($"Reloadcharge : {_reloadCount}");

    }
    
    #endregion
    #endregion

    #region Audio

    public void SwordAttackSound()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, swordATKSound[_currentSwordAtkState-1]);
    }

    public void SwordAttackMissSound()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, swordATKMissSound[_currentSwordAtkState-1]);
    }

    public void AxeAttackSound()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, axeATKSound[_currentAxeAtkState-1]);
    }

    public void WalkSoundAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, walkAudioData.AudioList[Random.Range(0, walkAudioData.AudioList.Count)]._audio);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["GotHit"]);
    }

    public void KnockBackSoundAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["Knock"]);
    }

    public void RolligSoundAnimAEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["Rolling"]);
    }

    public void JumpSoundAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["Jump_Up"]);
        
    }

    public void LandedSoundAnimEvent()
    {
        AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["Jump_Down"]);
    }

    #endregion
    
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
        Gizmos.DrawWireSphere(_attackPoint.transform.position, _meleeRange);
    }*/

    [Header("Model")] 
    public PlayerMovementModel movementModel;
    public PlayerInputModel input;
    [Header("Controllers")]
    private PlayerStaminaController _staminaController;
    private PlayerHealthController _healthController;

    [Header("Animator")]
    private Animator _animator;

    [Header("Ground check")] 
    public Transform groundCheck;
    public float distance;
    public LayerMask groundLayer;
    private bool _isGrounded;
    private bool _isJumping;

    [Header("Physics")] 
    public bool canMove;
    private Rigidbody _rb;

    [Header("Stamina used")]
    public float runningStaminaUsed = 1.3f;
    private bool _canRunning;
    private float _delayRunningTime = 2.3f;
    public float jumpStaminaUsed = 10f;
    public float rollingStaminaUsed = 20f;

    private void Start()
    {
        //initial
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        _staminaController = GetComponent<PlayerStaminaController>();
        _healthController = GetComponent<PlayerHealthController>();

        canMove = true;
        _canRunning = true;
        movementModel.ChangeSpeed(movementModel.walkingSpeed);
        
        input.EnableInput();
    }

    private void Update()
    {
        if (input.enableInput)
        {
            Vector2 rawInput = input.actionMoveControl.action.ReadValue<Vector2>();
            Vector3 direction = new Vector3(rawInput.x, 0, rawInput.y).normalized;
        
            //If on the ground
            if (_isGrounded && canMove)
            {
                //Jumping
                /*if (input.actionJumping.action.WasPressedThisFrame() && !_animator.GetBool("isRolling")
                                                                     && !_animator.GetBool("isHealing"))
                {
                    if (_staminaController.GetModel().CheckStaminaEnough(jumpStaminaUsed))
                    {
                        movementModel.Jump(_rb, transform);
                        _isJumping = true;
                        //Decrease stamina
                        _staminaController.DecreaseStamina(jumpStaminaUsed);
                    }
                }*/

                //Walking and Running
                if (rawInput.magnitude >= 0.1)
                {
                    if (input.actionRunning.action.IsInProgress() && _canRunning
                                                                  && !_animator.GetBool("isRolling") 
                                                                  && !_animator.GetBool("isHealing")
                                                                  && !_animator.GetBool("isAiming"))
                    {
                        if (_staminaController.GetModel().CheckStaminaEnough(runningStaminaUsed))
                        {
                            movementModel.ChangeSpeed(movementModel.runningSpeed);
                            movementModel.CharacterRun(direction, Camera.main.transform, transform, _rb);
                            //Decrease stamina
                            _staminaController.DecreaseStamina(runningStaminaUsed, Time.deltaTime);
                        }
                        else
                        {
                            _canRunning = false;
                            StartCoroutine(DelayRun(_delayRunningTime));
                        }
                    }
                    else
                    {
                        movementModel.ChangeSpeed(movementModel.walkingSpeed);
                        movementModel.CharacterWalk(direction, Camera.main.transform, transform);
                    }
                }
            
                //Rolling
                if (input.actionRolling.action.WasPressedThisFrame() && !_animator.GetBool("isRolling") 
                                                                     && !_animator.GetBool("isHealing")
                                                                     && !_animator.GetBool("isAiming"))
                {
                    if (_staminaController.GetModel().CheckStaminaEnough(rollingStaminaUsed))
                    {
                        _animator.SetBool("isRolling", true);
                        _rb.linearVelocity = Vector3.zero;
                        //Cant take any damage from monster
                        _healthController.SetCanDamage(false);
                        //Check if player got rogue card increase dash distance when holding axe
                        if (TryGetComponent(out DashDistanceAbility ability))
                        {
                            _rb.AddForce(transform.forward * (movementModel.rollingForce + ability.PowerUpDashing()), ForceMode.Impulse);
                        }
                        else
                        {
                            _rb.AddForce(transform.forward * (movementModel.rollingForce), ForceMode.Impulse);
                        }
                        //Decrease stamina
                        _staminaController.DecreaseStamina(rollingStaminaUsed);
                    }
                }
                //Update animator blend character move speed
                _animator.SetFloat("Y", _rb.linearVelocity.magnitude);
                _animator.SetFloat("X", rawInput.x);
            }
        }
    }

    private void FixedUpdate()
    {
        _isGrounded = GroundCheck(groundCheck);
        _animator.SetBool("isGrounded", _isGrounded);
    }

    private bool GroundCheck(Transform groundCheckTransform)
    {
        Ray groundRay = new Ray(groundCheckTransform.position, Vector3.down);
        Debug.DrawRay(groundCheckTransform.position, Vector3.down*distance);
        if (Physics.Raycast(groundRay, distance, groundLayer))
        {
            _isJumping = false;
            return true;
        }
        else
        {
            return false;
        }
    }

    public void PushCharacter(float force)
    {
        _rb.linearVelocity = Vector3.zero;
        _rb.AddForce(transform.forward * force, ForceMode.Impulse);
    }

    public void RotateFollowCamera()
    {
        Quaternion rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0);
        transform.rotation = Quaternion.Lerp(transform.rotation, rotation, movementModel.turnSmoothTime);
    }

    private IEnumerator DelayRun(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        _canRunning = true;
    }

    public void CancelWalkingAnimation()
    {
        _animator.SetFloat("Y", 0);
        _animator.SetFloat("X", 0);
    }
    
    public void ResetPowerUp()
    {
        movementModel.IncreaseMoveSpeedPercents(0);
        if (TryGetComponent(out DashDistanceAbility Dashability))
        {
            Destroy(Dashability);
        }
    }

    public void EndRolling()
    {
        _healthController.SetCanDamage(true);
    }
}
