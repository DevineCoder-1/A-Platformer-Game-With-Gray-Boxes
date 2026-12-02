using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class PressButton : MonoBehaviour
{
    public GameObject elevator;
    public float threshold;
    public bool goingUp;
    public float maxSpeed;
    public GameObject txt;
    bool canDescend = true, isTouch = true;
    public AudioSource asource;
    public AudioSource wind;
    public float von;
    private void Start() {
        isTouch = false;
        canDescend = true;
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.E) && isTouch
            && canDescend) {
            canDescend = false;
            asource.Play();
            if (!goingUp) { StartCoroutine(descend()); }
            else { StartCoroutine(ascend()); StartCoroutine(goup()); }
                
        } 
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            txt.SetActive(true); isTouch = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            txt.SetActive(false); isTouch = false;
        }
    }


    IEnumerator descend()
    {
        elevator.GetComponent<Rigidbody2D>().constraints =
        RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        float time = 0;
        while (elevator.transform.position.y > threshold + 0.5f)
        {
            time += Time.deltaTime;
            elevator.GetComponent<Rigidbody2D>().linearVelocityY = -Mathf.Min(maxSpeed, elevator.transform.position.y - threshold);
            yield return new WaitForEndOfFrame();
        }
        Debug.Log(time);
        elevator.GetComponent<Rigidbody2D>().constraints =
        RigidbodyConstraints2D.FreezeAll;
        canDescend = true;
    }

    IEnumerator ascend() {
        elevator.GetComponent<Rigidbody2D>().constraints =
        RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        Debug.Log("Try to ascend");
        while (elevator.transform.position.y < threshold - 0.5f)
        {
            elevator.GetComponent<Rigidbody2D>().linearVelocityY = Mathf.Min(maxSpeed, threshold - elevator.transform.position.y);
            yield return new WaitForEndOfFrame();
        }
        elevator.GetComponent<Rigidbody2D>().constraints =
        RigidbodyConstraints2D.FreezeAll;
        canDescend = true;
    }

    IEnumerator goup() {
        float vol = 0f;
        while(vol < 1f) {
            wind.volume = vol*von;
            yield return new WaitForEndOfFrame();
            vol += Time.deltaTime/3f;
        }
        wind.volume = 1f*von;
    }
}
