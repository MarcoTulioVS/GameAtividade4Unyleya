using UnityEngine;
using System.Collections;
using TMPro;
public class HudController : MonoBehaviour
{
    public GameObject text;
    public GameObject button;
    void Start()
    {
        StartCoroutine(ShowText());
    }


    IEnumerator ShowText()
    {
        yield return new WaitForSeconds(3.5f);
        text.SetActive(true);
        button.SetActive(true);
    }

    
}
