using UnityEngine;

public class ReviveButton : MonoBehaviour
{
    public int reviveCost = 50;

    public void OnReviveClick()
    {
        int totalCoins = PlayerPrefs.GetInt("Coins", 0);

        if (totalCoins >= reviveCost)
        {
            totalCoins -= reviveCost;
            PlayerPrefs.SetInt("Coins", totalCoins);
            PlayerPrefs.Save();

            GS.Instance.canvasRevive?.SetActive(false);
            GS.Instance.canvasPlay?.SetActive(true);

            if (GS.Instance.playerPrefab != null)
            {
                GS.Instance.SpawnPlayer();

                var playerScript = GS.Instance.player.GetComponent<Player>();
                if (playerScript != null)
                    playerScript.OnRevived();

                GS.Instance.isPlaying = true;

                GS.Instance.enemySpawner.ClearAllEnemies();
                GS.Instance.enemySpawner.RestartSpawn();
            }
        }
        else
        {
            GS.Instance.SkipRevive();
        }
    }


    public void OnSkipClick()
    {
        GS.Instance.SkipRevive();
    }
}
