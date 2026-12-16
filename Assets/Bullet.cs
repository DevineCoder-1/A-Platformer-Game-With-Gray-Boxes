using UnityEngine;
using System.Collections;
public class Bullet : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        transform.position = new Vector3(0, 0, 0);
        StartCoroutine(DestroyBullet()); //Start IEnumerator coroutine named “DestroyBullet”
    }
    void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(-180f, 180));
    }
    IEnumerator DestroyBullet()
    {
        Debug.Log(gameObject);
        yield return new WaitForSeconds(10f); //Wait for 10 seconds
        spriteRenderer.color = new Color(0, 1, 0);
        yield return new WaitForSeconds(2f);
        Debug.Log(transform.position);
        Debug.Log(transform.eulerAngles);
        Destroy(gameObject);
    }

}
