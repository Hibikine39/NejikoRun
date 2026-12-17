using System.Collections;
using UnityEngine;

public class TestCoroutine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      ViewText("É@");
      ViewText("ÉB");
        StartCoroutine(ViewCoroutine("ÉD"));
      ViewText("ÉF");
      ViewText("Ç®");
    }

    private void ViewText(string text)
    {
        Debug.Log(text);
    }

    private IEnumerator ViewCoroutine(string text)
    {
        yield return new WaitForSeconds(3f);
        Debug.Log(text);
    }

}
