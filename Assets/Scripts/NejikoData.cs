using UnityEngine;

public class NejikoData : MonoBehaviour
{
    private int nejikoLife = 3;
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

}
