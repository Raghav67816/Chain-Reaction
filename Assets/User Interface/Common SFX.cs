using UnityEngine;

public class CommonSFX : MonoBehaviour
{
    public CommonAudioClips uiSfx;

    public void PlayHoverSound()
    {
        AudioSource.PlayClipAtPoint(uiSfx.hoverSound, Camera.main.transform.position);
    }

    public void PlayClickSound()
    {
        AudioSource.PlayClipAtPoint(uiSfx.clickSound, Camera.main.transform.position);
    }
}
