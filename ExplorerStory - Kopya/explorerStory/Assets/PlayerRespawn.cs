using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Death Settings")]
    public float fallThreshold = -10f;      // Bu Y konumunun altına düşünürse sahne yeniden başlar
    public string obstacleTag = "Obstacle"; // Engellerin tag'i

    void Update()
    {
        // Eğer karakter çok aşağıya düşerse sahneyi yeniden yükle
        if (transform.position.y < fallThreshold)
        {
            RestartScene();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Engel ile çarpıştıysa sahneyi yeniden başlat
        if (collision.gameObject.CompareTag(obstacleTag))
        {
            RestartScene();
        }
    }

    void RestartScene()
    {
        // Şu anki sahneyi baştan yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("💀 Karakter öldü — oyun yeniden başladı!");
    }
}
