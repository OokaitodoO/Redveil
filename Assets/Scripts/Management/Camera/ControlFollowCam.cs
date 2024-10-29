using System.Threading.Tasks;
using Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

public class ControlFollowCam : MonoBehaviour
{
    // [SerializeField] private InputActionReference _moveCam;
    [SerializeField] private Transform player;
    [FormerlySerializedAs("_CV")] 
    [SerializeField] private CinemachineVirtualCamera cv;
    [SerializeField] private CinemachineVirtualCamera cvAim;
    // [SerializeField] private Transform mainCam;
    // Start is called before the first frame update
    [SerializeField] private bool nothing;
    // Update is called once per frame

    private Transform _enemyTransform;
    
    private CinemachineFreeLook _cmFreelook;
    private bool _isRecentering;
    private void Start()
    {
        //missing player
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }
        
        _isRecentering = false;
        if (!_cmFreelook)
        {
            _cmFreelook = GetComponent<CinemachineFreeLook>();
        }
    }

    public async void Recentre()
    {
        _isRecentering = true;
        _enemyTransform = cv.LookAt;
        await Recentering();
        _enemyTransform = cv.LookAt;
    }

    public async void Aim()
    {
        //await Aiming();
    }

    public async Task Aiming()
    {
        while (true)
        {
            if (Application.isEditor)
            {
                if (CinemachineCore.Instance.IsLive(cvAim))
                {
                    
                }
            }
        }
    }

    public void UnRecentre()
    {
        _isRecentering = false;
    }

    public async Task Recentering()
    {
        while (_isRecentering)
        {
            if (Application.isEditor)
            {
                if(CinemachineCore.Instance.IsLive(cv))
                {
                    Vector3 direction = _enemyTransform.position - player.position;
                    float angle = Mathf.Atan2( -direction.z,direction.x) * Mathf.Rad2Deg +90;
                    _cmFreelook.m_XAxis.Value = angle;
                    _cmFreelook.m_YAxis.Value = 0.5f;
                }    
            }
            else
            {
                break;
            }
            
            await Task.Yield();
        }
    }
    
}
