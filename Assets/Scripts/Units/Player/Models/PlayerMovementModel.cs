using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "PlayerMovementProperties", menuName = "Scriptable Objects/Player/PlayerMovementProperties")]
public class PlayerMovementModel : ScriptableObject
{
    public float currentSpeed { get; private set; }
    public float aimingWalkSpeed = 10f;
    public float maxWalkVelocity = 3;
    public float walkingSpeed = 20f;
    public float maxRunVelocity = 6;
    public float runningSpeed = 35f;
    public float jumpingForce = 12f;
    public float rollingForce = 10f;
    public float turnSmoothTime = 0.25f;
    private float turnSmoothVelocity;
    
    //Rogue-Card 
    private float _increaseMoveSpeedPerceents;

    public void ChangeSpeed(float speed)
    {
        currentSpeed = speed;
    }

    public void CharacterWalk(Vector3 direction, Transform mainCam, Transform player, bool isAiming)
    {
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(player.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
        if (!isAiming)
        {
            player.rotation = Quaternion.Euler(0f, angle, 0f);
        }

        Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb.linearVelocity.magnitude <= maxWalkVelocity)
        {
            rb.linearVelocity += moveDir.normalized * ((currentSpeed + ConvertPercents(_increaseMoveSpeedPerceents)) * Time.deltaTime);
        }
    }
    
    public void CharacterRun(Vector3 direction, Transform mainCam, Transform player, Rigidbody rb)
    {
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCam.transform.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(player.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
        player.rotation = Quaternion.Euler(0f, angle, 0f);

        Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

        if (rb.linearVelocity.magnitude <= maxRunVelocity)
        {
            rb.linearVelocity += moveDir.normalized * ((currentSpeed + ConvertPercents(_increaseMoveSpeedPerceents)) * Time.deltaTime);
        }
    }

    public void Jump(Rigidbody rb, Transform player)
    {
        rb.AddForce(player.up * jumpingForce, ForceMode.Impulse);
    }

    public void IncreaseMoveSpeedPercents(float value)
    {
        _increaseMoveSpeedPerceents = value;
    }

    private float ConvertPercents(float percents)
    {
        return currentSpeed * (percents / 100);
    }

}
