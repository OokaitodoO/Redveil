using UnityEngine;

public class PlayerHealthController : ViewRegister, IDamagable
{
    [Header("Models")] 
    public PlayerHealthModel model;
    public PlayerInputModel input;
    private PlayerHealthView _view;

    [Header("Potion")] 
    public float efficiency;
    
    private Animator _animator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        
        model.Init();
    }

    // Update is called once per frame
    void Update()
    {
        if (input.actionHealing.action.WasPressedThisFrame())
        {
            _animator.SetBool("isHealing", true);
        }
    }

    public void HealHP()
    {
        model.IncreaseHP(efficiency);
        View.Notify();
    }

    public void TakeDamage(float damage)
    {
        model.DecreaseHP(damage);
        View.Notify();
    }
}
