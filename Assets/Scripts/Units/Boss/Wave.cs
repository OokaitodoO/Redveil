using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Wave : MonoBehaviour
{
    public bool WaveState;
    private bool WaveanimReady;
    private bool minusScale;
    private bool stayScale;
    [SerializeField] private GameObject Wavecollision;
    private bool stop;
    private Vector3 scale;
    private float timer;
    void Start()
    {
        scale = new Vector3(1f, 1f, 1f);
    }
    void Update()
    {
        if (WaveState && WaveanimReady)
        {
            timer += Time.deltaTime;
            if (timer <= 0.7f)
            {
                Wavecollision.transform.localScale += scale;
            }
            else if (stayScale)
            {
                Wavecollision.transform.localScale = scale;
            }
            else if (minusScale)
            {
                Wavecollision.transform.localScale -= scale;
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
        minusScale = false;
    }
    public void resetstate()
    {
        WaveanimReady = false;
        stayScale = false;
        timer = 0;
        Wavecollision.transform.localScale = scale;
        WaveState = false;
    }
}
