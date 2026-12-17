using UnityEngine;

[CreateAssetMenu(fileName = "NejikoData", menuName = "ScriptableObjects/NejikoData")]
public class NejikoData : ScriptableObject
{
    public void Initialize()
    {
        nejikoLife = 3;
        IsMoveStop = false;
    }
    private int nejikoLife = 3;

    public int GetNejikoLife() { return nejikoLife; }
    public void NejikoDamage()
    {
        nejikoLife--;
        Debug.Log($"1ダメージ！ 残りのLife : {nejikoLife}");
    }
    private float hitStopSec = 1f;
    
    public float GetHitStopSec()
    {
        return hitStopSec;
    }
    public float moveSpead = 1f;
    public float jumpPower = 5f;
    public float jumpDuration = 1f;
    public int score = 0;
    public void ScoreReset()
    {
        score = 0;
    }

    public bool IsMoveStop = false;
}
