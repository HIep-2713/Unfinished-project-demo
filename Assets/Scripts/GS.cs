using UnityEngine;

public class GS : MonoBehaviour
{
    public static GS Instance;

    [Header("Canvases")]
    public GameObject canvasMenu;
    public GameObject canvasPlay;
    public GameObject canvasRevive;
    public GameObject canvasGameOver;

    [Header("Game Objects")]
    public GameObject playerPrefab;
    [HideInInspector] public GameObject player;

    public EnemySpawner enemySpawner;

    [Header("Game State")]
    public bool isPlaying = false;
    public int score = 0;
    public int coinsEarned = 0;
    public int deathCount = 0;

    [Header("Spawn Point")]
    public Transform playerStartPosition;
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip buttonClick;

    [Header("Player Stats")]
    public int mana = 0;
    public int defaultMana = 0; // giá tr? ban ??u khi start game
    [Header("UI References")]
    public ManaUI manaUI;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayGame()
    {
        isPlaying = true;

        canvasMenu?.SetActive(false);
        canvasPlay?.SetActive(true);
        canvasRevive?.SetActive(false);
        canvasGameOver?.SetActive(false);

        // Reset khi b?t ??u game m?i
        score = 0;
        coinsEarned = 0;
        deathCount = 0;

        // Reset mana ??
        if (manaUI != null)
            manaUI.ResetMana();

        // N?u ch?a có player thì spawn m?i
        if (player == null)
            SpawnPlayer();
        else
        {
            var script = player.GetComponent<Player>();
            if (script != null) script.enabled = true;

            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = true;
        }

        enemySpawner.RestartSpawn();

        UIGameplay.Instance?.UpdateScore(score);
        UIGameplay.Instance?.UpdateCoins(coinsEarned);
    }



    public void SpawnPlayer()
    {
        if (player != null) Destroy(player);

        if (playerPrefab == null)
        {
            Debug.LogError("? playerPrefab b? m?t reference.");
            return;
        }

        Vector3 spawnPos = playerStartPosition != null ? playerStartPosition.position : Vector3.zero;
        player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        player.name = "Player";

        // B?t l?i components
        var col = player.GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.simulated = true;
            rb.isKinematic = true;
        }

        var anim = player.GetComponent<Animator>();
        if (anim != null) anim.enabled = true;

        var script = player.GetComponent<Player>();
        if (script != null) script.enabled = true;

        Transform shadow = player.transform.Find("Shadow");
        if (shadow != null)
            shadow.gameObject.SetActive(true);
    }

    public void PlayerDie()
    {
        isPlaying = false;
        enemySpawner.canSpawn = false;

        ScoreHolder.lastScore = score;
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins", 0) + coinsEarned);
        PlayerPrefs.Save();

        // ? t?ng s? l?n ch?t
        deathCount++;
        Debug.Log(">>> PlayerDie called, deathCount = " + deathCount);

        if (deathCount == 1)
        {
            Debug.Log(">>> L?n ch?t ??u ? canvasRevive");
            // ...
        }
        else
        {
            Debug.Log(">>> L?n ch?t >= 2 ? canvasGameOver");
            // ...
        }

        if (deathCount == 1)
        {
            // ?? L?n ch?t ??u tiên ? cho Revive
            canvasPlay?.SetActive(false);
            canvasRevive?.SetActive(true);
            canvasMenu?.SetActive(false);
            canvasGameOver?.SetActive(false);
        }
        else
        {
            // ?? L?n ch?t th? 2 tr? ?i ? Game Over
            canvasPlay?.SetActive(false);
            canvasRevive?.SetActive(false);
            canvasMenu?.SetActive(false);
            canvasGameOver?.SetActive(true);
        }

        if (player != null)
        {
            Destroy(player);
            player = null;
        }
    }




    public void SkipRevive()
    {
        SaveGameData();

        canvasRevive?.SetActive(false);
        canvasGameOver?.SetActive(true);
    }

    private void SaveGameData()
    {
        PlayerPrefs.SetInt("LastScore", score);

        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
            PlayerPrefs.SetInt("BestScore", score);

        int totalCoins = PlayerPrefs.GetInt("Coins", 0) + coinsEarned;
        PlayerPrefs.SetInt("Coins", totalCoins);

        PlayerPrefs.Save();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UIGameplay.Instance?.UpdateScore(score);
    }

    public void AddCoin(int amount)
    {
        coinsEarned += amount;
        UIGameplay.Instance?.UpdateCoins(coinsEarned);
    }
    public void BackToMenuFromRevive()
    {
        SaveGameData(); // l?u Score, Coins, BestScore

        isPlaying = false;

        if (enemySpawner != null)
        {
            enemySpawner.ClearAllEnemies();
            enemySpawner.canSpawn = false;
        }

        if (player != null)
        {
            Destroy(player);
            player = null;
        }

        canvasRevive?.SetActive(false);
        canvasPlay?.SetActive(false);
        canvasGameOver?.SetActive(false);

        canvasMenu?.SetActive(true);

        // Spawn player ??ng yên ? menu
        SpawnPlayer();

        if (player != null)
        {
            var script = player.GetComponent<Player>();
            if (script != null) script.enabled = false;

            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;
        }

        // Reset mana khi v? Menu ??
        if (manaUI != null)
            manaUI.ResetMana();
    }




    public void PlayClickSound()
    {
        if (audioSource != null && buttonClick != null)
            audioSource.PlayOneShot(buttonClick);
    }
}
