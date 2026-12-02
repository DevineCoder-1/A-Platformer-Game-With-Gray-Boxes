using UnityEngine;

public class move : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * 5 * Time.deltaTime * Input.GetAxis("Horizontal"));
        transform.Translate(Vector3.up * 5 * Time.deltaTime * Input.GetAxis("Vertical"));
    }
}
