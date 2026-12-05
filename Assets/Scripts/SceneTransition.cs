using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    private Image panelImage;

    void Start()
    {
        panelImage = GetComponent<Image>();
        if(panelImage == null)
        {
            Debug.LogError("Panel image not found");
            return;
        }
    }

    private IEnumerator FadeInProc()
    {
        Color c = panelImage.color;
        while(c.a < 255)
        {
            c.a += 1;
            panelImage.color = c;
            yield return new WaitForFixedUpdate();
        }
    }

    private IEnumerator FadeOutProc()
    {
        Color c = panelImage.color;
        while(c.a > 0)
        {
            c.a -= 1;
            panelImage.color = c;
            yield return new WaitForSeconds(.1f);
        }
    }

    public void FadeIn()
    {
        StartCoroutine(FadeInProc());
    }

    public void FadeOut()
    {
        StartCoroutine(FadeOutProc());
    }
}
