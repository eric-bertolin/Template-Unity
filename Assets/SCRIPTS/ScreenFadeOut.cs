using System.Numerics;
using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

public class ScreenFadeOut : MonoBehaviour
{
    public static ScreenFadeOut Instance;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float fadeDuration = 0.5f;
    //[SerializeField] CinemachineVirtualCamera Vcam;
    [SerializeField]CinemachinePositionComposer transposer;
    UnityEngine.Vector3 originalDamping;

    private void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);

        //transposer = Vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
        originalDamping = new UnityEngine.Vector3(transposer.Damping.x, transposer.Damping.y, transposer.Damping.z);
    }

    async Task Fade(float targetTransperency)
    {
        float start = canvasGroup.alpha, t = 0;
        while (t < fadeDuration)
        {
            t+=Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, targetTransperency, t/fadeDuration);
            await Task.Yield();
        }
        canvasGroup.alpha = targetTransperency;
    }

    public async Task FadeOut()
    {
        await Fade(1);
        setDamping(UnityEngine.Vector3.zero);
    }

    public async Task FadeIn()
    {
        await Fade(0);
        setDamping(originalDamping);
    }

    void setDamping(UnityEngine.Vector3 d)
    {
        if(!transposer) return;
        transposer.Damping.x = d.x;
        transposer.Damping.y = d.y;
        transposer.Damping.z = d.z;
    }
}
