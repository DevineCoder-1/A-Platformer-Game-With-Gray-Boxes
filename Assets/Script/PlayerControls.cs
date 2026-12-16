using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;
using NUnit.Framework.Constraints;
public class PlayerControls : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    float timeHolding;
    [Header("Audio System")]
    private Vector3 pv;
    public AudioSource footsteps;
    public AudioSource fallingWind;
    public AudioSource landing;
    
    [Header("Jumping System")]
    private bool holding = false;
    Rigidbody2D rb;
    private bool touchGround, nearGround, jumped;
    private Vector2 oriPos;
    [Header("Healthbar System")]
    public int hp;
    public TextMeshProUGUI tmPro;
    [SerializeField] Volume volume;
    [SerializeField] LiftGammaGain gammaCain;
    [SerializeField] Animator animator;
    public CanvasGroup cg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int facing = 1;
    public int frameOn;
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        oriPos = transform.position;
        hp = 100;
        if (volume != null && volume.profile.TryGet(out gammaCain)) {
            gammaCain.active = true;
            gammaCain.gamma.overrideState = true;
        }
    }

    // Update is called once per frame
    void FixedUpdate() {
        frameOn++;
        if(frameOn % 500 == 0 && hp < 100) { ++hp; tmPro.text = "Hp - " + hp + "/100"; }
        if (holding && touchGround) {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (Input.GetAxisRaw("Horizontal") != 0) {
                facing = (int)Input.GetAxisRaw("Horizontal");
                transform.localScale = new Vector2(0.8f * facing, 0.8f);
            }
        } else if (touchGround) {
            rb.linearVelocity = new Vector2(speed*Input.GetAxisRaw("Horizontal"), rb.linearVelocity.y);
            if(Input.GetAxisRaw("Horizontal") != 0) {
                facing = (int)Input.GetAxisRaw("Horizontal");
                transform.localScale = new Vector2(0.8f * facing, 0.8f);
            }
        } else if(!holding && jumped) {
            rb.linearVelocity = new Vector2(speed * facing * Mathf.Max(Mathf.Min(0.7f, timeHolding), 0.2f), rb.linearVelocity.y);
        } else {
            rb.linearVelocity = new Vector2(speed * facing * 0.2f, rb.linearVelocity.y);
        }
        fallingWind.volume = Mathf.Abs(rb.linearVelocity.y) / 25f;
        footsteps.volume = (touchGround && !holding && Input.GetAxisRaw("Horizontal") != 0)?1:0;
        animator.SetBool("isWalking", Input.GetAxisRaw("Horizontal") != 0);
        animator.SetBool("isJump", holding);
        pv = rb.linearVelocity;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (touchGround) {
            jumped = false;
            landing.volume = Mathf.Abs(pv.y) / 14f;
            landing.Play();
        }
    }

    void KYS()
    {
        hp = 0;
        transform.position = oriPos;
        StartCoroutine(dmg(0f, 2f, 2f, -5f));
        StartCoroutine(heal());
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("Spikes")) {
            hp -= Random.Range(9,14);
            tmPro.text = "Hp - "+hp+"/100";
            hp = Mathf.Max(0, hp);
            if (hp > 0) {
                StartCoroutine(dmg(0.125f, 0f, 0.125f, -2.5f));
            } else {
                transform.position = oriPos;
                StartCoroutine(dmg(0f, 2f, 2f, -5f));
                StartCoroutine(heal());
            } 
        }
        if (collision.CompareTag("Death")) {
            KYS();
        }
    }
    public void SetGamma(float gammaValue) {
        gammaCain.active = true;
        gammaCain.lift.overrideState = true;
        Vector4 newGamma = new Vector4(1f, 1f, 1f, gammaValue);
        gammaCain.lift.Override(newGamma);
    }

    IEnumerator heal() {
        yield return new WaitForSeconds(4f);
        hp = 100;
        tmPro.text = "Hp - " + hp + "/100";
    }
    IEnumerator dmg(float t1, float t3, float t2, float multi) {
        float timing = 0;
        while(timing < t1) {
            cg.alpha = 1 - timing;
            SetGamma(multi * timing);
            timing += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        timing = t2;
        cg.alpha = 1 - timing;
        SetGamma(multi * timing);
        yield return new WaitForSeconds(t3);
        while (timing > 0f) {
            cg.alpha = 1 - timing;
            SetGamma(multi *timing);
            timing -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        cg.alpha = 1;
        SetGamma(0);
    }

    void Update() {
        touchGround = Physics2D.Raycast(transform.position, Vector2.down, 0.501f, 1 << 0) |
            Physics2D.Raycast(transform.position + new Vector3(0.368f, 0, 0), Vector2.down, 0.501f, 1 << 0) |
            Physics2D.Raycast(transform.position + new Vector3(-0.368f, 0, 0), Vector2.down, 0.501f, 1 << 0);
        if (Input.GetKeyDown(KeyCode.Space)) {
            timeHolding = 0;
            holding = true;
        }
        if (Input.GetKey(KeyCode.Space))
        { timeHolding += Time.deltaTime * 0.7f; }
        if (Input.GetKeyUp(KeyCode.Space) && touchGround) {
            holding = false;
            jumped = true;
            rb.AddForce(jumpForce * Mathf.Max(Mathf.Min(1f, timeHolding), 0.2f) *
            Vector2.up, ForceMode2D.Impulse);
        }
        if (transform.position.y < -10000f) KYS();
    }
}
