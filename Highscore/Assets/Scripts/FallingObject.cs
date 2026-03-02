using UnityEngine;

public class FallingObject : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Ground"))
        {
            GameManager.Instance.LoseLife();
            Destroy(gameObject);
        }
    }
}
