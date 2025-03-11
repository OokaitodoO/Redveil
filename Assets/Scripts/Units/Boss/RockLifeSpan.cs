using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockLifeSpan : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private float TimeToGo;
    private Transform Self;
    private float timer;
    private float Skilltimer;
    public RockThrow RockThrow;
    public bool DoneRock;

    private BossLegacy _bossLegacy;

    [Header("Audio")] 
    public AudioObject audioData;
    public GameObject SFXPrefab;
    private AudioSource _audio;

    private void OnEnable()
    {
        _audio.clip = audioData.audioDict["RockSpawn"];
        _audio.loop = false;
        _audio.Play();
    }

    void Start()
    {
        Self = GetComponent<Transform>();
        if (!_bossLegacy)
            _bossLegacy = FindObjectOfType<BossLegacy>();

        _audio = gameObject.AddComponent<AudioSource>();
        
        audioData.InitAudioDict();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (RockThrow.GetPos && RockThrow.RockThrowState)
        {
            if (RockThrow.GetPos)
            {
                timer += Time.deltaTime;
                if (TimeToGo <= timer)
                {
                    if (!_audio.isPlaying)
                    {
                        _audio.clip = audioData.audioDict["RockThrowing"];
                        _audio.loop = true;
                        _audio.Play();
                    }
                    Skilltimer += Time.deltaTime * 0.25f;
                    Self.position = Vector3.Slerp(Self.position, RockThrow.LastPlayerPos.position, Skilltimer);
                }
            }
        } 
        if (DoneRock)
        {
            gameObject.SetActive(false);
            Skilltimer = 0;
            timer = 0;
            DoneRock = false;

            if (_audio.isPlaying)
            {
                _audio.clip = null;
                _audio.loop = false;
                _audio.Stop();
            }
        }
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            /*if(other.gameObject.TryGetComponent(out PlayerMovementController player))
                player.TakeDamage(_boss.Stats.rockDamage);*/
            var boss = _bossLegacy.gameObject.GetComponent<AttackingAnimEvent>();
            // boss.HandExplosion(this.transform);
            AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["RockHit"]);
            DoneRock = true;
        }
        else
        {
            AudioManager.Instance.PlaySFX(SFXPrefab, transform.position, audioData.audioDict["RockHit"]);
            DoneRock = true;
        }
        
    }
}
