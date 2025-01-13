using UnityEngine;

public class Armor : MonoBehaviour
{
    public float ArmorHp;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (ArmorHp <= 0)
        {
            Destroy(gameObject);
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            ArmorHp = 0;
        }
    }
}
