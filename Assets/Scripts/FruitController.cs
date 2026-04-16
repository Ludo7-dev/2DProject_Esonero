using UnityEngine;
using System.Collections;

public class FruitController : MonoBehaviour
{
    private GameManager gameManager;
    private Animator anim;
    public bool IsTouched = true; 

    void Start()
    {
        gameManager = GameManager.instance;
        anim = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.AddFruit();
            Debug.Log(gameManager.FruitPoint);

            anim.SetBool("IsTouched", true);

            anim.Play("Slide_Flame");

            // viene disabilitato il collider così non viene triggerato di nuovo
            GetComponent<Collider2D>().enabled = false;

            // distrugge l'oggetto dopo che l'animazione è finita
            StartCoroutine(DestroyAfterAnimation());
        }
    }

    private IEnumerator DestroyAfterAnimation()
    {
        yield return null; // aspetta che l'animazione parta

        float animationLength = anim.GetCurrentAnimatorStateInfo(0).length;

        yield return new WaitForSeconds(animationLength - 0.1f); // sparisce leggermente prima

        Destroy(gameObject);
    }

}

