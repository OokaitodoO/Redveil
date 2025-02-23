using UnityEngine;

public class Cheat_Floor : CheatCommand
{
    private LevelsModel _model;
    private GameObject _spawner;
    private GameObject _startPoint;
    public Cheat_Floor(LevelsModel model, GameObject spawner, GameObject startPoint)
    {
        _model = model;
        _spawner = spawner;
        _startPoint = startPoint;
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
            _spawner.SetActive(false);
            //Reactive start point
            _startPoint.SetActive(true);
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
