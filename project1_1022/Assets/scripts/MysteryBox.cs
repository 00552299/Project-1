using UnityEngine;

public class MysteryBox : MonoBehaviour
{
    public float speedBoostAmount = 8f;
    public float speedDebuffAmount = 2f;
    public float effectDuration = 5f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            int effect = Random.Range(0, 3);
            PlayerController[] allPlayers = FindObjectsOfType<PlayerController>();
            string message = "";

            switch (effect)
            {
                case 0: // 加速自己
                    player.ChangeSpeed(speedBoostAmount, effectDuration);
                    message = $"Player {player.playerID} speed up for {effectDuration} seconds.";
                    break;
                case 1: // 减速对手
                    foreach (PlayerController p in allPlayers)
                    {
                        if (p != player)
                        {
                            p.ChangeSpeed(speedDebuffAmount, effectDuration);
                            message = $"Player {p.playerID} speed down for {effectDuration} seconds.";
                        }
                    }
                    break;
                case 2: // 减速自己
                    player.ChangeSpeed(speedDebuffAmount, effectDuration);
                    message = $"Player {player.playerID} speed down for {effectDuration} seconds.";
                    break;
            }

            if (gameManager != null && message != "")
            {
                gameManager.ShowEffectText(message, effectDuration);
            }

            // 禁用盒子，避免重复触发
            gameObject.SetActive(false);
        }
    }
}