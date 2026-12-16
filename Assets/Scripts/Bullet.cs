using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float damage = 10f;

    void Start()
    {
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            GameManager game = FindFirstObjectByType<GameManager>();
            if (game != null)
            {
                game.HitZombie(other.gameObject, damage);
            }
            Destroy(gameObject);
        }
    }
}