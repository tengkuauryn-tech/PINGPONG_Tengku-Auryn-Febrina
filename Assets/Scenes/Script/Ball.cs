using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    Rigidbody2D rb;
    AudioSource audioSource; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>(); 
        Launch();
    }

    void Update()
    {
        if (rb.linearVelocity != Vector2.zero)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    void Launch()
    {
        float x = Random.value > 0.5f ? 1 : -1;
        float y = Random.Range(-0.5f, 0.5f);
        rb.linearVelocity = new Vector2(x, y).normalized * speed;
    }

    public void ResetBall()
    {
        transform.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero; 
        Invoke(nameof(Launch), 1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        float randomVariation = Random.Range(-0.2f, 0.2f);
        Vector2 newVelocity = rb.linearVelocity;
        newVelocity.y += randomVariation;
        rb.linearVelocity = newVelocity.normalized * speed;

        
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Stop();       
            audioSource.time = 0.7f;  
            audioSource.Play();      
        }
    }
}