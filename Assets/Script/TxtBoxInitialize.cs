using System.Collections;
using UnityEngine;

public class TxtBoxInitialize : MonoBehaviour {
    Vector3 oriPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        oriPos = transform.position;
        StartCoroutine(backUp());
    }

    IEnumerator backUp() {
        float offset = 10000f;
        while (offset > 2f) {
            transform.position = oriPos - new Vector3(0,offset,0);
            offset /= (1f + Time.deltaTime*3f);
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(10f);
        offset = 2f;
        while (offset < 10000f)
        {
            transform.position = oriPos - new Vector3(0, offset, 0);
            offset *= (1f + Time.deltaTime * 3f);
            yield return new WaitForEndOfFrame();
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
