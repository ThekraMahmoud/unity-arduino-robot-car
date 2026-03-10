using UnityEngine;
using System.Collections;

public class CollisionTrigger : MonoBehaviour
{
    private bool isPaused = false;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Crate") && !isPaused)
        {
            Debug.Log("📦 تم جمع مكعب!");

            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.AddScore(1);
            }

            Destroy(collision.gameObject);

            // نوقف لحظة
            StartCoroutine(PauseForASecond());
        }

        if (collision.gameObject.name == "DeathZone")
        {
            Debug.Log("💀 اصطدم بمنطقة الموت!");

            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.PlayerDied();
            }

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
                rb.velocity = Vector3.zero;
        }
    }

    IEnumerator PauseForASecond()
    {
        isPaused = true;

        // نحفظ السرعة
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 originalVelocity = rb.velocity;

        // نوقف الحركة
        rb.velocity = Vector3.zero;

        yield return new WaitForSeconds(1f);

        // نرجّع السرعة
        rb.velocity = originalVelocity;
        isPaused = false;
    }
}
