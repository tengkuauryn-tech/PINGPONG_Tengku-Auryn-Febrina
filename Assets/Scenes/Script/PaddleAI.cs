using UnityEngine;

public class PaddleAI : MonoBehaviour
{
    [Header("Pengaturan AI")]
    [SerializeField] float speed = 5f; 
    [SerializeField] float deadzone = 0.5f; 
    
    [SerializeField] Transform ball;

    void Update()
    {
        if (ball == null) return;

       
        float targetY = ball.position.y;
        float currentY = transform.position.y;
        float diffY = targetY - currentY;

      
        if (Mathf.Abs(diffY) > deadzone)
        {
            float direction = diffY > 0 ? 1 : -1;

            
            transform.position += Vector3.up * direction * speed * Time.deltaTime;
        }

        
        float clampedY = Mathf.Clamp(transform.position.y, -3.8f, 3.8f);
        transform.position = new Vector3(transform.position.x, clampedY, transform.position.z);
    }
}