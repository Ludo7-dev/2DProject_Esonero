using UnityEngine;

public class BearChase : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;
    public PlayerController player; // assegna il player nell'Inspector

    [Header("Animator")]
    public Animator anim;

    [Header("Trigger Zone")]
    public Collider2D chaseTrigger; // la zona trigger che fa partire l'inseguimento

    private bool isChasing = false;
    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
        anim.SetBool("IsRunning", false);

        // Assicurati che il collider dell'orso non interferisca prima che inizi l'inseguimento
        GetComponent<Collider2D>().enabled = false;
    }

    private void Update()
    {
        // se il player non esiste più, prendilo dal GameManager
        if (player == null && GameManager.instance != null)
        {
            player = GameManager.instance.PlayerController;
        }

        if (isChasing && player != null)
        {
            Vector3 targetPos = new Vector3(player.transform.position.x, transform.position.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        }
    }

    // Chiamato dal trigger del livello
    public void StartChase()
    {
        isChasing = true;
        anim.SetBool("IsRunning", true);
        GetComponent<Collider2D>().enabled = true;
    }

    // Chiamato quando il player esce dal trigger o viene catturato
    public void ResetBear()
    {
        isChasing = false;

        // Rete di sicurezza: lo fa solo se l'animator esiste ancora!
        if (anim != null)
        {
            anim.SetBool("IsRunning", false);
        }

        // Altra rete di sicurezza per il Collider
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        transform.position = startPosition; // torna al punto di partenza
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isChasing && collision.CompareTag("Player"))
        {
            StartChase();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (isChasing && collision.CompareTag("Player"))
        {
            ResetBear();
        }
    }
}