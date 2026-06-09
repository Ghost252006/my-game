using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // أضفنا هذه المكتبة للتحكم بنظام التحديد

public class gamemanager : MonoBehaviour
{
    public Player player;
    public Text scoreText;
    public GameObject gameOver;
    public GameObject playButton;

    private int score;

    private void Awake()
    {
        Application.targetFrameRate = 60;

        gameOver.SetActive(false);
        playButton.SetActive(true);

        if (player == null)
        {
            player = Object.FindAnyObjectByType<Player>();
        }

        Pause();
    }

    public void Play()
    {
        score = 0;
        scoreText.text = "0";

        gameOver.SetActive(false);
        playButton.SetActive(false);

        Time.timeScale = 1f;

        // سحب التحديد من الزر حتى لا يتداخل مع زر الـ Space الخاص بالقفز
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (player != null)
        {
            player.ResetPlayer();
            player.enabled = true;
        }

        // تنظيف الشاشة من الأنابيب القديمة
        Pipes[] pipes = Object.FindObjectsByType<Pipes>(FindObjectsSortMode.None);
        for (int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);
        }

       
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        if (player != null)
        {
            player.enabled = false;
        }
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        gameOver.SetActive(true);
        playButton.SetActive(true);
        Pause();
    }
}