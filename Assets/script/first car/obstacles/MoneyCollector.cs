using UnityEngine;
using TMPro;

public class MoneyCollector : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        UpdateScoreText();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Money"))
        {
            score += 1;
            UpdateScoreText();

            Destroy(other.gameObject);

            // نرسل أمر للروبوت للتوقف ثانية
            Debug.Log("كتبنا في : stop1sec");
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
}
