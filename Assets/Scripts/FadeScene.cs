using System.Collections;
using UnityEngine;

public class FadeScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CanvasGroup canvasGroup;

    public IEnumerator Fade(float start, float end, float duration)
    {
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
           canvasGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
         
            yield return null;
        }
        canvasGroup.alpha = end;
    }
}
