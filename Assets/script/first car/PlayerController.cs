using UnityEngine;

public class SmoothCarController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float turnSpeed = 100f;

    void Update()
    {
        // التحرك للأمام/الخلف
        float move = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;

        // الدوران يمين/يسار
        float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;

        // تطبيق الحركة والدوران
        transform.Translate(Vector3.forward * move);
        transform.Rotate(Vector3.up * turn);
    }
}
