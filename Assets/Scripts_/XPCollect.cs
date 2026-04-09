using UnityEngine;

public class XPCollect : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            XPControl.instance.AddXP(1);
            Destroy(gameObject);
        }
    }
}