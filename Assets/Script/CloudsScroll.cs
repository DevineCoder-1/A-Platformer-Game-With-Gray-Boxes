using UnityEngine;

public class CloudsScroll : MonoBehaviour
{
    public float speed;
    public Transform player;
    void Start() {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x % 21.6f+
            Mathf.FloorToInt(player.position.x/21.6f)
            *21.6f, transform.position.y, transform.position.z);
    }
}
