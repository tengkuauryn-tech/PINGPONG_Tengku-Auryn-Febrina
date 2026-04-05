using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isLeftGoal;
    private GameManager gm;

    void Start()
    {
        // Cari GameManager di scene
        gm = Object.FindFirstObjectByType<GameManager>();

        if (gm == null)
        {
            Debug.LogError("GameManager tidak ditemukan!");
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // Cek apakah yang masuk gawang itu bola
        if (col.CompareTag("Ball"))
        {
            // 1. Tambah Skor
            if (gm != null)
            {
                if (isLeftGoal)
                    gm.RightScore();  
                else
                    gm.LeftScore();   
            }

           
            Ball scriptBola = col.GetComponent<Ball>();
            if (scriptBola != null)
            {
                scriptBola.ResetBall(); 
            }
            else 
            {
                Debug.LogWarning("Script Ball tidak ditemukan di objek Bola!");
            }
        }
    }
}