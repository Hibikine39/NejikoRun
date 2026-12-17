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

    private void Start()
    {
        nejikoData.ScoreReset();
    }

    private void AddScore(int nejiko_z)
    {
        nejikoData.score = nejiko_z;
    }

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
            //冬休み課題
            //ステージ生成 stagePrefabs[0] = Inspector上のstagePrefabsの一番上
            //stagePrefabs[0～2]の間でランダムに変更する
            //1.Random.Rangeを使用して0～2までの乱数を取得
            //2.取得した乱数をstagePrefabs[ここ]に入れる
            //3.生成されるステージが変化するか確認する
            //EX.スコア(NejikoData.ScoreをUI(TextMeshProなどで表示)として表示
            //EX2.NejikoData.moveSpeedを参照してねじこの動く速度を変更する
            //EX3.ねじこが左右に動くとき、ワープせずに移動前から移動先への座標をフレーム毎に描画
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

        AddScore((int)nejikoObject.transform.localPosition.z);
    }
}
