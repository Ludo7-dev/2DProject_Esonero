using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyAi : MonoBehaviour
{
    public Transform target;

    public float speed = 200f;
    public float nextWaypointDistance = 3f;

    public Transform EnemyAnim;

    Path path;
    /*int currentWaypoint = 0;
    bool reachedEndOfPath = false;*/

    Seeker seeker;
    Rigidbody2D rb;

    public int health = 2;
    private Animator anim;

    private bool isTakingDamage = false;

    private bool isChasing = false;

    private Vector3 spawnPosition;

    private bool isRespawning = false;

    private bool isReturning = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        spawnPosition = transform.position;

        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        seeker = GetComponent<Seeker>();

        /*EnemyWakeZoneTrigger zone = FindFirstObjectByType<EnemyWakeZoneTrigger>();

        if (zone != null)
            zone.enemy = this;*/
    }


    void UpdatePath()
    {
        if (GameManager.instance.PlayerController != null)
        {
            target = GameManager.instance.PlayerController.transform;
        }

        if (!isChasing) return;
        if (target == null) return;

        if (seeker.IsDone())
            seeker.StartPath(rb.position, target.position, OnPathComplete);
    }

    void OnPathComplete(Path p)
    {
        if(!p.error)
        {
            path = p;
            //currentWaypoint = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 targetPosition;

        if (isChasing && GameManager.instance.PlayerController != null)
        {
            targetPosition = GameManager.instance.PlayerController.transform.position;
        }
        else if (isReturning)
        {
            targetPosition = spawnPosition;
        }
        else
        {
            // Se non sta inseguendo e non sta tornando, resta idle
            rb.linearVelocity = Vector2.zero;

            return;
        }

        // Calcola direzione e movimento
        Vector2 direction = (targetPosition - rb.position).normalized;
        Vector2 force = direction * speed * Time.deltaTime;
        rb.AddForce(force);

        // Flip sprite
        if (force.x >= 0.01f)
            EnemyAnim.localScale = new Vector3(-1f, 1f, 1f);
        else if (force.x <= -0.01f)
            EnemyAnim.localScale = new Vector3(1f, 1f, 1f);

        // Controlla se ha raggiunto la spawn (solo se sta tornando)
        if (isReturning && Vector2.Distance(rb.position, spawnPosition) < 0.3f)
        {
            isReturning = false;
            rb.linearVelocity = Vector2.zero;


            if (anim != null)
                anim.SetTrigger("Return");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null)
        {
            if (player.IsAttacking())
            {
                TakeDamage();
            }
            else
            {
                player.Die();
                //GameManager.instance.RespawnPlayer();
            }
        }
    }

    public void Die()
    {
        if (isRespawning) return;
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        GetComponent<Collider2D>().enabled = false;
        isChasing = false;
        rb.linearVelocity = Vector2.zero;


        if (anim != null)
            anim.SetTrigger("Return");

        yield return new WaitForSeconds(1f);

        health = 2;
        transform.position = spawnPosition;
        GetComponent<Collider2D>().enabled = true;

        if (anim != null)
            anim.SetTrigger("WakeUp");

        isRespawning = false;

        StartChasing();
    }


    public void TakeDamage()
    {
        if (isTakingDamage || isRespawning) return;

        StartCoroutine(DamageRoutine());
    }

    IEnumerator DamageRoutine()
    {
        isTakingDamage = true;

        health--;

        anim.SetTrigger("Hurt");

        if (health <= 0)
        {
            Die();
        }

        yield return new WaitForSeconds(0.3f);

        isTakingDamage = false;
    }

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isChasing = true;
            anim.SetTrigger("WakeUp");
            InvokeRepeating("UpdatePath", 0f, 0.5f);
        }
    }*/

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StopChasing();
        }
    }

    public void StartChasing()
    {
        if (isChasing) return; // evita duplicati

        isChasing = true;
        isReturning = false;

        if (anim != null)
            anim.SetTrigger("WakeUp");

        InvokeRepeating("UpdatePath", 0f, 0.5f);

        target = GameManager.instance.PlayerController.transform;
    }


    public void StopChasing()
    {
        isChasing = false;
        isReturning = true;

        CancelInvoke("UpdatePath");

        Debug.Log("Enemy stopped chasing");
    }


}
