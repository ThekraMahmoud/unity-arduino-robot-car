using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Button restartButton;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;

    private int score = 0;
    private bool gameEnded = false;

    void Start()
    {
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false); // نخفي "Game Over" بالبداية

        UpdateScoreText();

        if (restartButton != null)
            restartButton.gameObject.SetActive(false); // نخفي زر الإعادة بالبداية
    }

    void Update()
    {
        // هذا السطر تقدر تشيله لو تبغين ما يرجع إلا بزر فقط
        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddScore(int amount)
    {
        if (gameEnded) return;

        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    public void PlayerDied()
    {
        gameEnded = true;

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(true); // نظهر "Game Over"

        // نوقف سكربت الحركة
        var controller = GameObject.FindWithTag("Player").GetComponent<RobotBluetoothController>();
        if (controller != null)
            controller.enabled = false;

        // نوقف الفيزياء
        Rigidbody rb = GameObject.FindWithTag("Player").GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (restartButton != null)
            restartButton.gameObject.SetActive(true); // نُظهر زر إعادة التشغيل
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
