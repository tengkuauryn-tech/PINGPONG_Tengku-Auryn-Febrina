using UnityEngine;

public class PaddlePlayer : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float batasAtas = 4.5f;
    [SerializeField] float batasBawah = -4.5f;

    Rigidbody2D rb;
    float halfHeight;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

     
        halfHeight = GetComponent<Collider2D>().bounds.extents.y;
    }

    void Update()
    {
        float move = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector2(0, move * speed);

        
        float y = Mathf.Clamp(transform.position.y, batasBawah + halfHeight, batasAtas - halfHeight);

        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }
}