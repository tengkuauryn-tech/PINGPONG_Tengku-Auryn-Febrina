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
        // Jaga kecepatan bola tetep stabil (Unity 6 pake linearVelocity)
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
        // 1. Logika Pantulan (Variasi dikit biar seru)
        float randomVariation = Random.Range(-0.2f, 0.2f);
        Vector2 newVelocity = rb.linearVelocity;
        newVelocity.y += randomVariation;
        rb.linearVelocity = newVelocity.normalized * speed;

        // 2. Logika Suara (Mulai dari 0.7)
        if (audioSource != null && audioSource.clip != null)
        {
            // WAJIB Stop dulu biar posisinya bisa di-reset ke 0.7
            audioSource.Stop();       
            
            // Cek apakah durasi audionya emang nyampe 0.7 detik
            if (audioSource.clip.length > 0.7f)
            {
                audioSource.time = 0.7f; 
                audioSource.Play();
            }
            else
            {
                // Kalau audio kependekan (ga sampe 0.7 detik), play biasa aja
                audioSource.PlayOneShot(audioSource.clip);
            }
        }
    }
}