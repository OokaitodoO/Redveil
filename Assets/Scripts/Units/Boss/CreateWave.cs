using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CreateWave : MonoBehaviour
{
    // Start is called before the first frame update
    public bool Wavestate;
    private bool WaveanimReady;
    private bool minusScale;
    private bool stayScale;
    [SerializeField] private GameObject Wavecollision;
    private bool stop;
    private Vector3 scale;
    private float timer;
    [FormerlySerializedAs("_boss")] public BossLegacy bossLegacy;
    void Start()
    {
        scale = new Vector3(1f, 1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Wavestate && WaveanimReady)
        {
            if (!stop)
            {
                timer += Time.deltaTime;
                if (timer <= 0.7f)
                {
                    Wavecollision.transform.localScale += scale;
                }
                else if(stayScale)
                {
                    Wavecollision.transform.localScale = scale;
                    minusScale = false;
                }
                else if (minusScale)
                {
                    Wavecollision.transform.localScale -= scale;
                }
            }
            
        }
    }

    public void Waveanim()
    {
        WaveanimReady = true;
    }
    public void MinusScale()
    {
        minusScale = true;
    }
    public void StayScale()
    {
        stayScale = true;
    }
    public void resetstate()
    {
        WaveanimReady = false;
        stayScale = false;
        timer = 0;
        Wavecollision.transform.localScale = scale;
        Wavestate = false;
        bossLegacy.Bosscooldown();
    }
}
