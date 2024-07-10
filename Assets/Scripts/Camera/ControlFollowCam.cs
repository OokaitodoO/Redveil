using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class ControlFollowCam : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveCam;
    [SerializeField] private Transform player;
    [SerializeField] private Transform mainCam;
    // Start is called before the first frame update
    [SerializeField] private bool nothing;
    // Update is called once per frame
    void Update()
    {
        Vector3 direction = player.position - mainCam.transform.position;
    }
    
    
}
