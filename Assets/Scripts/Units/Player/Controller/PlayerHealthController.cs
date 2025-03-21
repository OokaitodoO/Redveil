using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class PlayerHealthController : SubjectObserve, IDamagable, IResetPowerUp
{
    [Header("Models")] 
    public HealthModel model;
    public PlayerInputModel input;
    private PlayerHealthView _view;

    [FormerlySerializedAs("MAXPOTION")]
    [Header("Potion")] 
    [SerializeField] private int _maxPotion = 4;
    public int MaxPotion
    {
        get { return _maxPotion; }
        private set { _maxPotion = value; }
    }
    public int potionAmount;
    public float efficiency;

    [Header("OnDead")] 
    [SerializeField] private UnityEvent onDead;

    [Header("Audio")] 
    [SerializeField] private AudioObject audioDatabase;

    [Header("Particle")] 
    [SerializeField] private ParticleSystem particle;
    
    private bool _canDamage;
    
    private Animator _animator;

    private void Awake()
    {
        model.Init();
        
        potionAmount = _maxPotion;
        
        ResetPowerUp();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        _canDamage = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!model.isAlive)
        {
            //Force to play knock animation
            _animator.Play("Knock_NoRecovery");
            return;
        }
        
        if (input.enableInput)
        {
            //Pressed heal
            if (input.actionHealing.action.WasPressedThisFrame() && potionAmount > 0
                                                                 && !_animator.GetBool("isHealing")
                                                                 && !_animator.GetBool("isAiming")
                                                                 && !_animator.GetBool("isKnocking")
                                                                 )
            {
                if (!Mathf.Approximately(model.currentHP, model.GetMaxHP()))
                {
                    _animator.SetBool("isHealing", true);   
                }
                else
                {
                    Debug.LogWarning($"Your HP is Full");
                }
            }
        }
    }

    public void HealHP()
    {
        particle.Play();
        model.IncreaseHP(efficiency);
        NotifyObserver();
    }

    public void DecreasePotion()
    {
        potionAmount--;
    }
    
    public void TakePotion(int value)
    {
        int possible = potionAmount + value;
        if (possible <= _maxPotion)
        {
            potionAmount += value;
        }
        else
        {
            potionAmount = _maxPotion;
        }
        NotifyObserver();
    }
    
    public void IncreaseMaxPotion(int value)
    {
        _maxPotion += value;
        NotifyObserver();
    }
    
    public void Recovery()
    {
        model.IncreaseHP(model.GetMaxHP());
        NotifyObserver();
    }

    public void TakeDamage(float damage)
    {
        if (_canDamage)
        {
            model.DecreaseHP(damage);
            NotifyObserver();
            Debug.Log($"Player get {damage} damage");
            
            //Vibrate gamepad
            VibrateController vibrator = new VibrateController(0.1f, 0.8f, 0.1f);
            vibrator.Vibrate();

            if (!model.isAlive)
            {
                onDead?.Invoke();
            }
        }
    }

    public void TriggerKnocking()
    {
        if (_canDamage)
        {
            _animator.SetTrigger("knockTrigger");
        }
    }

    public HealthModel GetModel()
    {
        return model;
    }

    public void IncreaseMaxHP(float percents)
    {
        model.SetIncreaseMaxHP(ConvertPercents(percents));
        NotifyObserver();
    }
    
    public void ResetPowerUp()
    {
        model.SetIncreaseMaxHP(0);
        _maxPotion = 4;
        NotifyObserver();
    }

    private float ConvertPercents(float percents)
    {
        return model.MAXHP * (percents / 100);
    }

    public void SetCanDamage(bool value)
    {
        _canDamage = value;
    }

    public void ResetCurrentPotion()
    {
        potionAmount = _maxPotion;
    }

    public bool GetCanDamage()
    {
        return _canDamage;
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        if (GUI.Button(new Rect(new Vector2(10, 60), new Vector2(250, 20)), "Damage player"))
        {
            TakeDamage(10f);
            Debug.Log($"Current hp : {model.currentHP}");
        }
    }
#endif

}
