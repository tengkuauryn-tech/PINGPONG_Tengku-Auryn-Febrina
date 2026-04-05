using UnityEngine;
using TMPro;
using UnityEngine.Events; 
using System.Collections; 

public class GameManager : MonoBehaviour
{
    public int leftScore = 0;
    public int rightScore = 0;

    public TextMeshProUGUI leftText;
    public TextMeshProUGUI rightText;

    public Ball ball;
    public UnityEvent onGoal;

    AudioSource audioSource;

    // Tambahin variabel buat sound hit
    public AudioClip hitSound; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

        public void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
            audioSource.time = 0.7f; 
            
            Invoke("StopSound", 0.2f); 
        }
    }

    void StopSound()
    {
        audioSource.Stop();
    }

    public void LeftScore()
    {
        leftScore++;
        UpdateUI();
        if (onGoal != null) onGoal.Invoke(); 
        if (ball != null) ball.ResetBall();
        CheckWin();
    }

    public void RightScore()
    {
        rightScore++;
        UpdateUI();
        if (onGoal != null) onGoal.Invoke(); 
        if (ball != null) ball.ResetBall();
        CheckWin();
    }

    void UpdateUI()
    {
        if (leftText != null)
            leftText.text = leftScore.ToString();
        if (rightText != null)
            rightText.text = rightScore.ToString();
    }

    void CheckWin()
    {
        if (leftScore >= 11 || rightScore >= 11)
        {
            if (audioSource != null) audioSource.Play(); 
            Debug.Log(leftScore >= 11 ? "Left Wins!" : "Right Wins!");
            if (ball != null) ball.gameObject.SetActive(false);
        }
    }
}