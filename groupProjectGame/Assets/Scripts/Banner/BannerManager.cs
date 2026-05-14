using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class BannerManager : MonoBehaviour
{
    public GameObject bannerGO;
    public TextMeshProUGUI bannerText;
    public Image bannerIcon;
    public CanvasGroup canvasGroup;

    [Header("General Sprites")]
    public Sprite roundStartIcon;
    public Sprite winIcon;
    public Sprite passIcon;
    public Sprite loseIcon;

    [Header("Default Turn Icons")]
    public Sprite playerTurnIcon;
    public Sprite enemyTurnIcon;

    [Header("Settings")]
    public float fadeDuration = 0.5f;
    public float displayDuration = 1.5f;

    public void ShowBanner(string message, string type, string factionCode = "")
    {
        bannerGO.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(BannerFadeRoutine(message, type, factionCode));
    }

    private IEnumerator BannerFadeRoutine(string message, string type, string factionCode)
    {
        bannerText.text = message;

        switch (type)
        {
            case "start":
                bannerIcon.sprite = roundStartIcon;
                break;
            case "win":
                bannerIcon.sprite = winIcon;
                break;
            case "lose":
                bannerIcon.sprite = loseIcon;
                break;
            case "pass":
                bannerIcon.sprite = passIcon;
                break;
            case "player":
            case "enemy":
                Sprite factionSprite = Resources.Load<Sprite>("Banner/Factions/" + factionCode);

                if (factionSprite != null)
                {
                    bannerIcon.sprite = factionSprite;
                }
                else
                {
                    bannerIcon.sprite = (type == "player") ? playerTurnIcon : enemyTurnIcon;
                }
                break;
        }

        yield return StartCoroutine(FadeCanvas(0, 1, fadeDuration));
        yield return new WaitForSeconds(displayDuration);
        yield return StartCoroutine(FadeCanvas(1, 0, fadeDuration));

        bannerGO.SetActive(false);
    }

    private IEnumerator FadeCanvas(float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        canvasGroup.alpha = endAlpha;
    }
}