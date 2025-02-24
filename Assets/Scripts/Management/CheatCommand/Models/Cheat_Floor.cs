using UnityEngine;

public class Cheat_Floor : CheatCommand
{
    private LevelsModel _model;
    private GameObject _spawner;
    private GameObject _startPoint;
    private CheatCodeController _controller;
    public Cheat_Floor(CheatCodeController controller, LevelsModel model, GameObject spawner, GameObject startPoint)
    {
        _controller = controller;
        _model = model;
        _spawner = spawner;
        _startPoint = startPoint;
    }
    public override string CommandName => "floor";
    public override void Execute(string param)
    {
        if (int.TryParse(param, out int floorNum))
        {
            if (floorNum <= _model.data.Count)
            {
                _controller.AddLog($"[/] Now floor is change to {floorNum}");

                var boss = GameObject.FindWithTag("Boss");
                if (boss)
                {
                    boss.GetComponent<MonsterHealthController>().DestroyGameObject();
                }
                
                var monsters = GameObject.FindGameObjectsWithTag("Monster");
                foreach (var monster in monsters)
                {
                    monster.GetComponent<MonsterHealthController>().DestroyGameObject();
                }
            
                _model.SetCurrentFloor(floorNum);
            
                //Reset spawner
                _spawner.GetComponent<Spawner>().ResetWaveCount();
                _spawner.SetActive(false);
                //Reactive start point
                _startPoint.SetActive(true);
                //Cancel player walking animation
                var player = GameObject.FindWithTag("Player");
                if (player)
                {
                    player.GetComponent<PlayerMovementController>().CancelWalkingAnimation();
                    player.GetComponent<PlayerGunController>().CancelAiming();
                    player.GetComponent<ResetPosition>().ResetPos();
                }
                //Reset all camera state to default state
                var camStateController = GameObject.FindWithTag("CamStateController");
                if (camStateController)
                {
                    camStateController.GetComponent<CameraStateController>().ResetCameraState();
                }
            }
            else
            {
                _controller.AddLog($"[X] Invalid floor, Please enter number under the level count!");
            }
        }
        else
        {
            _controller.AddLog($"[X] Please enter the param to int!");
        }
    }

    public override void Execute(string param, string param2)
    {
        
    }
}
