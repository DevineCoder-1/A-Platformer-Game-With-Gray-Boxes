using UnityEngine;

public class Scroll : MonoBehaviour
{
    public float threshold;
    public float speed;
    Vector3 oriPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        oriPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
        if (transform.position.x > oriPos.x + threshold)
        {
            transform.position = oriPos;
        }
    }
}