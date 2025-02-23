using UnityEngine;

[CreateAssetMenu(fileName = "Cheat_floor", menuName = "Scriptable Objects/Cheat commands/Floor")]
public class Cheat_Floor : CheatCommand
{
    private LevelsModel _model;
    private GameObject _spawner;
    private GameObject _startPoint;
    public Cheat_Floor(LevelsModel model)
    {
        _model = model;
    }
    public override string CommandName => "floor";
    public override void Execute(string param)
    {
        if (int.TryParse(param, out int floorNum))
        {
            Debug.Log($"Now floor is change to {floorNum}");

            var monsters = GameObject.FindGameObjectsWithTag("Monster");
            foreach (var monster in monsters)
            {
                monster.GetComponent<MonsterHealthController>().DestroyGameObject();
            }
            
            _model.SetCurrentFloor(floorNum);
            
            //Reset spawner
            var spawner = GameObject.FindWithTag("Spawner");
            if(spawner && spawner.activeSelf)
            {
                spawner.GetComponent<Spawner>().ResetWaveCount();
                spawner.SetActive(false);
            }
            //Reactive start point
            var startPoint = GameObject.FindWithTag("Startpoint");
            if(startPoint && !startPoint.activeSelf)
            {
                startPoint.SetActive(true);
            }
            //Cancel player walking animation
            var player = GameObject.FindWithTag("Player");
            player.GetComponent<PlayerMovementController>().CancelWalkingAnimation();
            player.GetComponent<PlayerGunController>().CancelAiming();
            //Reset all camera state to default state
            var camStateController = GameObject.FindWithTag("CamStateController");
            camStateController.GetComponent<CameraStateController>().ResetCameraState();
        }
        else
        {
            Debug.Log($"Invalid floor, enter the int number!");
        }
    }
}
