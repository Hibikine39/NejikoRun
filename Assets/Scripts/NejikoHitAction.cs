using System.Collections;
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
        this.GetComponent<Animator>().SetTrigger("damage");
        this.GetComponent<Animator>().SetBool("IsStan", true);

        nejikoData.NejikoDamage();

        Debug.Log("$‚Ë‚¶‚±‚ÌŽc‚èHP:{nejikoData.GetNejikoLife()}");

        lifeImages[nejikoData.GetNejikoLife()].gameObject.SetActive(false);

        Destroy(other.gameObject);

        nejikoData.IsMoveStop = true;
        StartCoroutine(NejikoStan());

    }

    private IEnumerator NejikoStan()
    {
        yield return new WaitForSeconds(1f);
        nejikoData.IsMoveStop = false;
        this.GetComponent<Animator>().SetBool("IsStan", false);
    }
}
