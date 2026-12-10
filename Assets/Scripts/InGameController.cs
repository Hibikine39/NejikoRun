using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class InGameController : MonoBehaviour
{
    [SerializeField]
    private GameObject nejikoObject;

    [SerializeField]
    private GameObject[] stagePrefabs;

    [SerializeField]
    private NejikoData nejikoData;

    private int stageCreateCount = 1;

    private bool isStageCreateFlag = false;

    private List<GameObject> createStageObjects = new List<GameObject>();
    
    

    private void Update()
    {
        if(nejikoData.GetNejikoLife() <= 0)
        {
            Debug.Log("ゲームオーバー");
            return;
        }

        if(nejikoObject.transform.localPosition.z > 30* stageCreateCount -20)
        {
            isStageCreateFlag = true;
        }

        if(isStageCreateFlag == true)
        {
            GameObject newStage = Instantiate(stagePrefabs[0]);

            createStageObjects.Add(newStage);
            if(createStageObjects.Count >= 5)
            {
                Destroy(createStageObjects[0]);
                createStageObjects.RemoveAt(0);
            }

            newStage.transform.localPosition = Vector3.forward * 30 * stageCreateCount;
            stageCreateCount++;
            isStageCreateFlag = false;
        }
    }
}
