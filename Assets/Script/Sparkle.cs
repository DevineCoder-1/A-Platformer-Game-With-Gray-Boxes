using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Sparkle : MonoBehaviour {
    Light2D light2D;
    public float waitTime;
    public float twinkleTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        light2D = GetComponent<Light2D>();
        StartCoroutine(Twinkle());
    }

    IEnumerator Twinkle()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitTime);
            float i = 0f;
            while (i < twinkleTime)
            {
                yield return new WaitForEndOfFrame();
                i += Time.deltaTime;
                light2D.intensity = i;
            }
            light2D.intensity = twinkleTime; i = twinkleTime;
            while (i > 0f)
            {
                yield return new WaitForEndOfFrame();
                i -= Time.deltaTime;
                light2D.intensity = i;
            }
            light2D.intensity = 0f;
        }
    }
}
