using UnityEngine;
using TMPro;

public class Goal : MonoBehaviour
{
    public TextMeshProUGUI topResultText;    // Player 1 屏幕
    public TextMeshProUGUI bottomResultText; // Player 2 屏幕

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            triggered = true;

            if (player.playerID == 1)
            {
                // Player 1 赢
                topResultText.text = "WIN!";
                bottomResultText.text = "LOSE!";
            }
            else if (player.playerID == 2)
            {
                // Player 2 赢
                topResultText.text = "LOSE!";
                bottomResultText.text = "WIN!";
            }

            // 停止游戏
            Time.timeScale = 0;
        }
    }
}