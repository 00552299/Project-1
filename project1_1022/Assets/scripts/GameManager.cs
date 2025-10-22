using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Button restartButton;
    public TextMeshProUGUI effectText;

    void Start()
    {
        restartButton.gameObject.SetActive(false);
        restartButton.onClick.AddListener(RestartGame);
        if (effectText != null) effectText.gameObject.SetActive(false);
    }

    public void ShowRestartButton()
    {
        restartButton.gameObject.SetActive(true);
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowEffectText(string message, float duration)
    {
        StartCoroutine(EffectTextCoroutine(message, duration));
    }

    private IEnumerator EffectTextCoroutine(string message, float duration)
    {
        if (effectText != null)
        {
            effectText.text = message;
            effectText.gameObject.SetActive(true);
            yield return new WaitForSeconds(duration);
            effectText.gameObject.SetActive(false);
        }
    }
}