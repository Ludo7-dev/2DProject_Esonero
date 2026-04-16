using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using Unity.Cinemachine;

public class PurpleFlameEvent : MonoBehaviour
{
    [Header("UI References")]
    public GameObject interactPrompt;
    public GameObject attackTutorialUI;

    [Header("Flame Settings")]
    public Light2D flameLight;
    public Transform flameVisual;
    private Transform flameRoot;

    [Header("Cinemachine")]
    private CinemachineCamera vcam;
    public float zoomInSize = 11.8f;
    private float originalSize;
    private bool zooming = false;
    private float zoomVelocity = 0f;

    private bool playerInZone = false;
    private bool activated = false;
    private PlayerController player;

    void Start()
    {
        flameRoot = transform.parent;
        vcam = FindFirstObjectByType<CinemachineCamera>();
        if (vcam != null) originalSize = vcam.Lens.OrthographicSize;

        if (interactPrompt != null) interactPrompt.SetActive(false);
        if (attackTutorialUI != null) attackTutorialUI.SetActive(false);
    }

    void Update()
    {
        if (playerInZone && !activated && Input.GetKeyDown(KeyCode.E))
        {
            ActivateEvent();
        }

        if (vcam != null && zooming)
        {
            float targetSize = playerInZone ? zoomInSize : originalSize;
            vcam.Lens.OrthographicSize = Mathf.SmoothDamp(vcam.Lens.OrthographicSize, targetSize, ref zoomVelocity, 0.2f);
        }
    }

    void ActivateEvent()
    {
        activated = true;
        if (interactPrompt != null) interactPrompt.SetActive(false);

        if (player != null)
        {
            player.attackUnlocked = true;
            GameManager.instance.attackUnlocked = true;
            player.GetComponentInChildren<Animator>().SetTrigger("Howl_A");
        }

        if (flameLight != null) flameLight.intensity = 4f;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        yield return new WaitForSeconds(1f);
        float t = 0;
        Vector3 startScale = flameVisual.localScale;
        while (t < 1.0f)
        {
            t += Time.deltaTime * 2f;
            flameVisual.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            if (flameLight != null) flameLight.intensity = Mathf.Lerp(4f, 0f, t);
            yield return null;
        }

        // Sblocca il salto immediatamente dopo la sparizione visiva
        if (player != null)
        {
            player.CanDoubleJump = true;
            player.canJump = true;
        }

        // 1. FA APPARIRE L'ATTACCO
        if (attackTutorialUI != null) attackTutorialUI.SetActive(true);

        // 2. IL TIMER: Aspetta 3 secondi (come gli altri tutorial)
        yield return new WaitForSeconds(3f);

        // 3. FA SPARIRE L'ATTACCO
        if (attackTutorialUI != null) attackTutorialUI.SetActive(false);

        // 4. FINE: Distrugge tutto il complesso della fiamma
        Destroy(flameRoot.gameObject);
    }

    // OnDestroy rimosso o svuotato per evitare doppie attivazioni buggate
    private void OnDestroy() { }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !activated)
        {
            player = collision.GetComponent<PlayerController>();
            playerInZone = true;
            zooming = true;
            if (interactPrompt != null) interactPrompt.SetActive(true);
            player.CanDoubleJump = false;
            player.canJump = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !activated)
        {
            playerInZone = false;
            zooming = true;
            if (interactPrompt != null) interactPrompt.SetActive(false);
            player.CanDoubleJump = true;
            player.canJump = true;
        }
    }
}