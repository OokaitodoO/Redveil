using UnityEngine;

public class DieParticleLifeSpan : MonoBehaviour
{
    private float Timer;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Timer += Time.deltaTime;
        if (Timer >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
