using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
public class StartPlay : MonoBehaviour {
    public float t1, t3, multi;
    public CanvasGroup group;
    bool notLoading;
    [SerializeField] Volume volume;
    [SerializeField] LiftGammaGain gammaCain;

    private void Start() {
        notLoading = true;
        if (volume != null && volume.profile.TryGet(out gammaCain))
        {
            gammaCain.active = true;
            gammaCain.gamma.overrideState = true;
        }
    }
    public void NextScene(int num) {
        if (notLoading) { StartCoroutine(dmg(t1,t3,multi)); }
    }

    public void SetGamma(float gammaValue) {
        gammaCain.active = true;
        gammaCain.lift.overrideState = true;
        Vector4 newGamma = new Vector4(1f, 1f, 1f, gammaValue);
        gammaCain.lift.Override(newGamma);
    }
    IEnumerator dmg(float t1, float t3, float multi) {
        notLoading = false;
        float timing = 0;
        while (timing < t1)
        {
            group.alpha = 1-timing;
            SetGamma(-multi * timing);
            timing += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        timing = t1;
        SetGamma(-multi * timing);
        yield return new WaitForSeconds(t3);
        SceneManager.LoadScene("SampleScene");
    }
}
