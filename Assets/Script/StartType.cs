using System.Collections;
using TMPro;
using UnityEngine;

public class StartType : MonoBehaviour {
    public string txt;
    public TextMeshProUGUI textTo;
    public float timebeforeTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        StartCoroutine(TypeAni());
    }

    IEnumerator TypeAni() {
        yield return new WaitForSeconds(timebeforeTime);
        for(int i = 0; i < txt.Length; ++i) {
            textTo.text = txt.Substring(0, i + 1) + "|";
            yield return new WaitForSeconds(0.1f);
        }
        textTo.text = txt;
    }
}
