using UnityEngine;

public class Monster2bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float timer;
    [SerializeField] private float Lifespan;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float forceAmount = 10f;
    [SerializeField] private Transform self;
    private AudioSource Audio;
    [SerializeField] private GameObject ExplosionVFX;
    void Start()
    {
        Audio = GetComponent<AudioSource>();
        Audio.Play();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        timer += Time.deltaTime;
        if (Lifespan <= timer)
        {
            Destroy(gameObject);
        }
        rb.AddForce(self.forward * forceAmount * Time.deltaTime, ForceMode.Impulse);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Instantiate(ExplosionVFX, transform.position, Quaternion.identity);
        }
    }
}
