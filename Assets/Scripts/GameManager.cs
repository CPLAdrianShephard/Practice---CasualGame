using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Objects and prefabs")]
    public GameObject zombiePrefab;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform zombieSpawnPoint;
    public float loseLineX = -6f; 
    [Header("Weapons sprites (0-pistol, 1-assault rifle, 2-machine gun)")]
    public SpriteRenderer weaponSprite;
    public Sprite[] gunSprites;

    [Header("Text")]
    public TMP_Text moneyText;
    public TMP_Text scoreText;
    public TMP_Text bestScoreText;
    public TMP_Text damageBtnText;
    public TMP_Text fireRateBtnText;
    public TMP_Text incomeBtnText;
    public GameObject gameOverPanel;

    private int money = 15;
    private int score = 0;
    private int bestScore = 0;
    private bool isGameOver = false;

    private float damage = 10f;
    private float fireInterval = 0.8f; 
    private int moneyPerShot = 1;

    private int damageCost = 10;
    private int fireRateCost = 10;
    private int incomeCost = 10;
    private float zombieHp = 20f;
    private int zombieReward = 5;
    private float spawnInterval = 2f;

    private float shootTimer = 0f;
    private float spawnTimer = 0f;
    private float difficultyTimer = 0f;

    void Start()
    {
        Time.timeScale = 1f; 
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        gameOverPanel.SetActive(false);
        UpdateAllTexts();
    }

    void Update()
    {
        if (isGameOver) return;

        difficultyTimer += Time.deltaTime;
        if (difficultyTimer >= 10f)
        {
            difficultyTimer = 0f;
            zombieHp += 10f;
            zombieReward += 3;
            spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.15f);
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnZombie();
        }

        shootTimer += Time.deltaTime;
        if (shootTimer >= fireInterval && GameObject.FindGameObjectWithTag("Enemy") != null)
        {
            shootTimer = 0f;
            Shoot();
        }

        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject z in zombies)
        {
            z.transform.Translate(Vector2.left * 1.5f * Time.deltaTime);

            if (z.transform.position.x <= loseLineX)
            {
                GameOver();
                return;
            }
        }
    }

    void SpawnZombie()
    {
        float randomY = Random.Range(-1.5f, -1.2f);
        Vector3 pos = new Vector3(zombieSpawnPoint.position.x, randomY, 0f);
        GameObject z = Instantiate(zombiePrefab, pos, Quaternion.identity);
        z.name = "Zombie_" + zombieHp;
    }

    void Shoot()
    {
        GameObject b = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet bulletScript = b.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = damage;
        }
        money += moneyPerShot;
        UpdateAllTexts();
    }

    public void HitZombie(GameObject zombie, float dmg)
    {
        float hp = zombieHp;
        string[] parts = zombie.name.Split('_');
        if (parts.Length > 1 && float.TryParse(parts[1], out float parsedHp))
        {
            hp = parsedHp;
        }

        hp -= dmg;

        if (hp <= 0f)
        {
            money += zombieReward;
            score += 1;
            if (score > bestScore)
            {
                bestScore = score;
                PlayerPrefs.SetInt("BestScore", bestScore);
            }
            Destroy(zombie);
            UpdateAllTexts();
        }
        else
        {
            zombie.name = "Zombie_" + hp;
        }
    }


    public void BuyDamage()
    {
        if (money < damageCost) return;

        money -= damageCost;
        damage += 5f;
        damageCost = Mathf.RoundToInt(damageCost * 1.2f);

        if (gunSprites.Length >= 3 && weaponSprite != null)
        {
            if (damage >= 110f) weaponSprite.sprite = gunSprites[2];
            else if (damage >= 60f) weaponSprite.sprite = gunSprites[1];
            else weaponSprite.sprite = gunSprites[0];
        }

        UpdateAllTexts();
    }

    public void BuyFireRate()
    {
        if (money < fireRateCost) return;

        money -= fireRateCost;
        fireInterval = Mathf.Max(0.1f, fireInterval - 0.08f);
        fireRateCost = Mathf.RoundToInt(fireRateCost * 1.2f);

        UpdateAllTexts();
    }

    public void BuyIncome()
    {
        if (money < incomeCost) return;

        money -= incomeCost;
        moneyPerShot += 1;
        incomeCost = Mathf.RoundToInt(incomeCost * 1.25f);

        UpdateAllTexts();
    }


    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        UpdateAllTexts();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateAllTexts()
    {
        moneyText.text = money + "$";
        scoreText.text = "Killed: " + score;
        bestScoreText.text = "Record: " + bestScore;

        damageBtnText.text = "Damage (" + damageCost + "$)";
        fireRateBtnText.text = "FireRate (" + fireRateCost + "$)";
        incomeBtnText.text = "Per shot (" + incomeCost + "$)";
    }
}