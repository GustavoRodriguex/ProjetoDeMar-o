using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Configurações de Status")]
    public float moveSpeed = 3f;

    public int maxHits = 2;
    private int currentHits = 0;

    public float health = 10f;

    [Header("XP Drop")]
    public GameObject xpPrefab; // ?? prefab do XP

    private Transform playerTransform;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private bool podeTomarHit = true;
    public float cooldownHit = 0.5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform != null)
        {
            SeguirJogador();
            ControlarFlip();
        }
    }

    void SeguirJogador()
    {
        Vector2 direcao = (playerTransform.position - transform.position).normalized;
        rb.MovePosition(rb.position + direcao * moveSpeed * Time.deltaTime);
    }

    void ControlarFlip()
    {
        spriteRenderer.flipX = playerTransform.position.x > transform.position.x;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && podeTomarHit)
        {
            currentHits++;

            Debug.Log("Hits no inimigo: " + currentHits);

            StartCoroutine(EfeitoDano());

            if (currentHits >= maxHits)
            {
                Morrer();
            }

            StartCoroutine(CooldownHit());
        }
    }

    IEnumerator EfeitoDano()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
    }

    IEnumerator CooldownHit()
    {
        podeTomarHit = false;
        yield return new WaitForSeconds(cooldownHit);
        podeTomarHit = true;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        StartCoroutine(EfeitoDano());

        if (health <= 0)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        // ?? Spawn do XP
        if (xpPrefab != null)
        {
            Instantiate(xpPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}