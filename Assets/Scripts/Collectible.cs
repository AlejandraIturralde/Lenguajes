using UnityEngine;
public class Collectible : MonoBehaviour
{
    public int points = 10;
    public AudioClip collectSound;
    private bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(!collected && other.CompareTag("Player"))
        {
            if (GameManager.Instance == null) return;
            collected = true;
            GameManager.Instance.AddScore(points);
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            Destroy(gameObject);
        }
    }
}
