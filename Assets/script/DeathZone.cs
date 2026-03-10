using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public GameManager gm;

    void Start()
    {
        if (gm == null)
        {
            gm = FindObjectOfType<GameManager>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("كتبنا في: GAME_OVER");  // يُلتقط من بايثون
            gm.PlayerDied();  // يظهر Game Over ويوقف اللعبة
            Destroy(other.gameObject);  // يحذف السيارة
        }
    }
}
