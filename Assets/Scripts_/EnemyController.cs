using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Configurações de Status")]
    public float moveSpeed = 3f;

    public int maxHits = 2;
    private int currentHits = 0;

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

            // ?? efeito visual de dano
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
        yield return new WaitForSeconds(0.15f); // tempo vermelho
        spriteRenderer.color = Color.white;
    }

    IEnumerator CooldownHit()
    {
        podeTomarHit = false;
        yield return new WaitForSeconds(cooldownHit);
        podeTomarHit = true;
    }

    void Morrer()
    {
        Destroy(gameObject);
    }
}