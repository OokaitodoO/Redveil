using UnityEngine;


public class MonsterShieldController : MonoBehaviour
{
    private MonsterHealthController _healthController;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _healthController = GetComponent<MonsterHealthController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    
}
