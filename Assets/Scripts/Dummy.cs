using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class Dummy : MonoBehaviour
{
    // private bool _IsAlive;
    //
    // [SerializeField] private float _hp;
    // [SerializeField] private float _difHp;
    //
    // private Animator anim;
    // // Start is called before the first frame update
    // void Start()
    // {
    //     if (!GetComponent<ApplyDamage>())
    //     {
    //         gameObject.AddComponent<ApplyDamage>();
    //     }
    //
    //     anim = GetComponent<Animator>();
    //     _difHp = GetComponent<PlayerStats>().CurrentHealth;
    //     _hp = _difHp;
    //     anim.Play("Revive");
    // }
    //
    // // Update is called once per frame
    // private async void Update()
    // {
    //     _IsAlive = GetComponent<PlayerStats>().IsAlive;
    //     if (!_IsAlive)
    //     {
    //         anim.Play("died");
    //         await ReviveTime(3);
    //     }
    //     else if(_IsAlive)
    //     {
    //         _difHp = GetComponent<PlayerStats>().CurrentHealth;
    //         if (_difHp < _hp)
    //         {
    //             anim.Play("pushed");
    //             _hp = _difHp;
    //         }
    //     }
    // }
    //
    // async Task ReviveTime(int time)
    // {
    //     await Task.Delay(time * 1000);
    //     anim.Play("Revive");
    //     GetComponent<PlayerStats>().Revive();
    //     _hp = _difHp;
    // }
    //
    // public void EndPushAnim()
    // {
    //     anim.Play("Idle");
    // }
    //
}
