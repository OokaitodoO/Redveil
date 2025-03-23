using System;
using System.Collections;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class PlayerMovementController : MonoBehaviour, IResetPowerUp
{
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
    [SerializeField] private bool _canMove;
    private Rigidbody _rb;

    [Header("Stamina used")]
    public float runningStaminaUsed = 1.3f;
    private bool _canRunning;
    private float _delayRunningTime = 2.3f;
    public float jumpStaminaUsed = 10f;
    public float rollingStaminaUsed = 20f;

    [Header("Audio")] 
    [SerializeField] private AudioObject audioDatabase;
    private AudioController _audioController;


    private void Start()
    {
        //initial
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        _staminaController = GetComponent<PlayerStaminaController>();
        _healthController = GetComponent<PlayerHealthController>();

        _canMove = true;
        _canRunning = true;
        movementModel.ChangeSpeed(movementModel.walkingSpeed);
        
        input.EnableInput();

        _audioController = new AudioController(audioDatabase);
        
        ResetPowerUp();
    }

    private void Update()
    {
        if (input.enableInput)
        {
            Vector2 rawInput = input.actionMoveControl.action.ReadValue<Vector2>();
            Vector3 direction = new Vector3(rawInput.x, 0, rawInput.y).normalized;
        
            //If on the ground
            if (_isGrounded && _canMove)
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
                                                                  && !_animator.GetBool("isAiming")
                                                                  && !_animator.GetBool("isKnocking"))
                    {
                        if (_staminaController.GetModel().CheckStaminaEnough(runningStaminaUsed))
                        {
                            movementModel.ChangeSpeed(movementModel.runningSpeed);
                            movementModel.CharacterRun(direction, Camera.main.transform, transform, _rb);
                            //Decrease stamina
                            if (_staminaController.isActiveAndEnabled)
                            {
                                _staminaController.DecreaseStamina(runningStaminaUsed, Time.deltaTime);
                            }
                        }
                        else
                        {
                            _canRunning = false;
                            StartCoroutine(DelayRun(_delayRunningTime));
                        }
                    }
                    else if(!_animator.GetBool("isKnocking") && !_animator.GetBool("isRolling"))
                    {
                        movementModel.ChangeSpeed(movementModel.walkingSpeed);
                        movementModel.CharacterWalk(direction, Camera.main.transform, transform, _animator.GetBool("isAiming"));
                    }
                }
            
                //Rolling
                if (input.actionRolling.action.WasPressedThisFrame() && _canMove
                                                                     && !_animator.GetBool("isRolling") 
                                                                     && !_animator.GetBool("isHealing")
                                                                     && !_animator.GetBool("isAiming")
                                                                     && !_animator.GetBool("isKnocking"))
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
                        if (_staminaController.isActiveAndEnabled)
                        {
                            _staminaController.DecreaseStamina(rollingStaminaUsed);
                        }
                    }
                }
                //Update animator blend character move speed
                if (_rb.linearVelocity.magnitude < 0.1f)
                {
                    _animator.SetFloat("Y", 0);
                }
                else
                {
                    _animator.SetFloat("Y", _rb.linearVelocity.magnitude);
                }
                _animator.SetFloat("X", rawInput.x);
            }
        }

        Debug.Log($"Player movement speed : {movementModel.currentSpeed}");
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

    public void SetCanMove(bool value)
    {
        _canMove = value;
    }

    public void PlayWalkingSound()
    {
        _audioController.Play3DSound(_audioController.RandomAudio(audioDatabase), transform.position, 0, true);
    }
}
