using UnityEngine;
using System.Collections;

public class TutorialTrigger : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject tutorialTextUI;
    private CanvasGroup canvasGroup;

    [Header("Impostazioni Dissolvenza")]
    public float fadeDuration = 0.5f; // IMPORTANTE: Assicurati che nell'Inspector sia > 0 (es. 0.5)

    [Header("Comportamento Scomparsa")]
    public bool hideAfterTime = true; // Se VERO: scompare da sola dopo X secondi
    public float displayTime = 3f;    // Quanti secondi resta a schermo
    public bool hideOnExit = false;   // Se VERO: scompare appena il lupo esce dal trigger
    public bool destroyAfterUse = true;

    [Header("Abilità Sbloccabili")]
    public bool unlocksSprint = false;

    private bool hasBeenTriggered = false; // Evita bug se il lupo fa avanti e indietro

    private void Start()
    {
        if (tutorialTextUI != null)
        {
            canvasGroup = tutorialTextUI.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = tutorialTextUI.AddComponent<CanvasGroup>();

            tutorialTextUI.SetActive(false);
            canvasGroup.alpha = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasBeenTriggered)
        {
            hasBeenTriggered = true; // Blocca il trigger, così scatta una volta sola

            if (unlocksSprint && GameManager.instance != null)
                GameManager.instance.sprintUnlocked = true;

            tutorialTextUI.SetActive(true);

            StopAllCoroutines();
            StartCoroutine(ShowSequence());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Interviene solo se hai scelto di farla sparire all'uscita invece che a tempo
        if (collision.CompareTag("Player") && hideOnExit && !hideAfterTime)
        {
            StopAllCoroutines();
            StartCoroutine(FadeOutAndDestroy());
        }
    }

    private IEnumerator ShowSequence()
    {
        // 1. Dissolvenza in entrata (Fade In)
        yield return StartCoroutine(Fade(1f));

        // 2. Se hai scelto il timer, aspetta i secondi impostati
        if (hideAfterTime)
        {
            yield return new WaitForSeconds(displayTime);

            // 3. Dissolvenza in uscita (Fade Out) e distruzione
            yield return StartCoroutine(FadeOutAndDestroy());
        }
    }

    // Il "motore" della dissolvenza
    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float timeElapsed = 0f;

        while (timeElapsed < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, timeElapsed / fadeDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
    }

    private IEnumerator FadeOutAndDestroy()
    {
        yield return StartCoroutine(Fade(0f)); // Sfuma verso lo 0

        tutorialTextUI.SetActive(false);

        if (destroyAfterUse)
        {
            Destroy(gameObject);
        }
    }
}