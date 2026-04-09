using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 1.5f;
    public float spreadAngle = 15f;

    private float nextFireTime;

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Atacar();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Atacar()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closestEnemy = null;
        float shortestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                closestEnemy = enemy;
            }
        }

        if (closestEnemy != null)
        {
            Vector2 direction = (closestEnemy.transform.position - transform.position).normalized;
            float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float[] angles = { 0f, -spreadAngle, spreadAngle };

            foreach (float angleOffset in angles)
            {
                float finalAngle = baseAngle + angleOffset;
                Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, finalAngle));
            }
        }
    }
}