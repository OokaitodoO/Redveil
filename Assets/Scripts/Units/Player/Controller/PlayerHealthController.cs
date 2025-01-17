using System;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerHealthController : SubjectObserve, IDamagable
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
    
    private Animator _animator;

    private void Awake()
    {
        model.Init();
        
        potionAmount = _maxPotion;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (input.enableInput)
        {
            //Pressed heal
            if (input.actionHealing.action.WasPressedThisFrame() && potionAmount > 0
                                                                 && !_animator.GetBool("isHealing")
                                                                 && !_animator.GetBool("isAiming"))
            {
                _animator.SetBool("isHealing", true);
            }
        }
    }

    public void HealHP()
    {
        model.IncreaseHP(efficiency);
        NotifyObserver();
    }

    public void DecreasePotion()
    {
        potionAmount--;
    }
    
    public void IncreasePotion(int value)
    {
        int possible = potionAmount + value;
        if (possible < _maxPotion)
        {
            potionAmount += value;
        }
    }

    public void Recovery()
    {
        model.IncreaseHP(model.MAXHP);
        NotifyObserver();
    }

    public void IncreaseMaxPotion(int value)
    {
        _maxPotion += value;
    }

    public void TakeDamage(float damage)
    {
        model.DecreaseHP(damage);
        NotifyObserver();
    }

    public HealthModel GetModel()
    {
        return model;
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
