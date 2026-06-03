using System.Collections;
using UnityEngine;
using DG.Tweening;

public class ScreenFadeManager : MonoBehaviour
{
    public float baslangicAlpha = 1f;
    public float bitisAlpha = 0f;

    public float beklemeSuresi = 0f;
    public float fadeSuresi = 1f;

    private void Start()
    {
        GetComponent<CanvasGroup>().alpha = baslangicAlpha;
        StartCoroutine(FadeRoutineFNC());
    }

    IEnumerator FadeRoutineFNC()
    {
        yield return new WaitForSeconds(beklemeSuresi);
        yield return DOTween.To(() => GetComponent<CanvasGroup>().alpha, x => GetComponent<CanvasGroup>().alpha = x, bitisAlpha, fadeSuresi).WaitForCompletion();
    }
}
