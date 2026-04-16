using UnityEngine;
using UnityEngine.Rendering.Universal; 

public class BearTrigger : MonoBehaviour
{
    public BearChase bear;

    [Header("Visual Effects")]
    [SerializeField] private Light2D bearRedLight; 

    private void Start()
    {
        
        if (bearRedLight != null)
            bearRedLight.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            bear.StartChase();

            // Accende la luce quando inizia l'inseguimento
            if (bearRedLight != null)
                bearRedLight.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            bear.ResetBear();

            // Spegne la luce quando il lupo scappa o esce dalla zona
            if (bearRedLight != null)
                bearRedLight.enabled = false;
        }
    }
}