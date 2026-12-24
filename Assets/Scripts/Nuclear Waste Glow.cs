using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NuclearWasteGlow : MonoBehaviour
{
    public Light2D targetLight;

    [Header("Intensity Settings")]
    public float minIntensity = .8f;
    public float maxIntensity = 1.4f;
    public float pulseSpeed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = targetLight.transform.position;
    }

    void Update()
    {
        if(targetLight != null)
        {
            float wave = (Mathf.Sin(pulseSpeed * Time.deltaTime) + 1f) * .5f;
            targetLight.intensity = Mathf.Lerp(
                minIntensity,
                maxIntensity,
                wave
            );
        }
    }
}
