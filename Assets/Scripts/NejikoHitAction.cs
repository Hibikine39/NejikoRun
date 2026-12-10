using UnityEngine;
using UnityEngine.UI;
public class NejikoHit : MonoBehaviour
{
    [SerializeField]
    private NejikoData nejikoData;

    [SerializeField]
    private Image[] lifeImages;

    private void Start()
    {
        nejikoData.Initialize();
    }
    private void OnTriggerEnter(Collider other)
    {
        nejikoData.NejikoDamage();
        Debug.Log("$‚Ë‚¶‚±‚ÌŽc‚èHP:{nejikoData.GetNejikoLife()}");
        lifeImages[nejikoData.GetNejikoLife()].gameObject.SetActive(false);
    }
}
