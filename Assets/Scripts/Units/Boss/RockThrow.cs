using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockThrow : MonoBehaviour
{
    [SerializeField] private GameObject Rock;
    [SerializeField] private List<Transform> RockPos;
    private List<GameObject> instantiatedRocks = new List<GameObject>();
    public bool RockThrowState = false;
    private bool CreateFinish = false;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (RockThrowState)
        {
            for (int i = 0; i < instantiatedRocks.Count; i++)
            {
                if (RockPos[i] != null && instantiatedRocks[i] != null)
                {
                    instantiatedRocks[i].transform.position = RockPos[i].position;
                }
            }

            if (!CreateFinish)
            {
                CreateRock();
            }
        }
    }

    public void CreateRock()
    {
        foreach (var rockPos in RockPos)
        {
            if (rockPos != null)
            {
                GameObject instantiatedRock = Instantiate(Rock, rockPos.position, Quaternion.identity);
                instantiatedRocks.Add(instantiatedRock);
            }
        }

        CreateFinish = true;
    }
}
