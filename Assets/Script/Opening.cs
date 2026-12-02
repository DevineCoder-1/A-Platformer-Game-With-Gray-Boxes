using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Collections;
public class Opening : MonoBehaviour
{
    public CanvasGroup group;
    [SerializeField] Volume volume;
    [SerializeField] LiftGammaGain gammaCain;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (volume != null && volume.profile.TryGet(out gammaCain))
        {
            gammaCain.active = true;
            gammaCain.gamma.overrideState = true;
        }
        StartCoroutine(dmg(1f, 3f, 1f));
    }

    public void SetGamma(float gammaValue)
    {
        gammaCain.active = true;
        gammaCain.lift.overrideState = true;
        Vector4 newGamma = new Vector4(1f, 1f, 1f, gammaValue);
        gammaCain.lift.Override(newGamma);
    }

    IEnumerator dmg(float t1, float t3, float multi) {
        float timing = t1;
        SetGamma(-multi * timing);
        group.alpha = 0;
        yield return new WaitForSeconds(t3);
        while (timing > 0)
        {
            group.alpha = 1 - timing;
            SetGamma(-multi * timing);
            timing -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        SetGamma(0);
    }
}
