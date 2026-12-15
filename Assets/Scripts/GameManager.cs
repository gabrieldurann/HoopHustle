using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Runs one level: the button, the score, the streak, the clock, and winning or losing.
public class GameManager : MonoBehaviour
{
    public static int currentLevel = 0;   // static so it is kept when the scene reloads

    const int pointsToWin = 21;
    const int streakForGold = 7;

    [Header("Levels")]
    public LevelData[] levels;
    public float yellowChance = 0.65f;

    [Header("Game objects")]
    public ShotMeter meter;
    public Ball ball;
    public Smoke smoke;
    public GameObject alley;
    public GameObject rooftop;

    [Header("HUD")]
    public Text pointsText;
    public Text streakText;
    public Text timerText;
    public Text levelText;
    public Text messageText;

    [Header("End screen")]
    public GameObject endPanel;
    public Image endBall;
    public Text endTitle;
    public Text endScore;
    public GameObject nextButton;
    public GameObject retryButton;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip goldSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    LevelData level;
    int points;
    int streak;
    float timeLeft;
    bool ballInAir;
    bool gameOver;

    void Start()
    {
        level = levels[currentLevel];
        timeLeft = level.startTime;

        alley.SetActive(!level.rooftop);
        rooftop.SetActive(level.rooftop);
        smoke.gameObject.SetActive(level.smoke);
        endPanel.SetActive(false);

        meter.speed = level.markerSpeed;
        meter.SetZones(level.redSize, level.yellowSize);
        meter.Restart();

        Music.instance.PlayMusic(level.rooftop);

        levelText.text = "LEVEL " + (currentLevel + 1);
        messageText.text = "";
        UpdateHud();
    }

    void Update()
    {
        if (gameOver) return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);

        // Smoke makes the bar mostly red
        if (level.smoke && smoke.isActive)
            meter.SetZones(0.70f, 0.24f);
        else
            meter.SetZones(level.redSize, level.yellowSize);

        // A ball in the air can still score, so wait for it to land
        if (timeLeft <= 0f && !ballInAir)
        {
            EndLevel(false);
            return;
        }

        bool pressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
        if (pressed && !ballInAir)
        {
            StartCoroutine(Shoot());
        }

        UpdateHud();
    }

    IEnumerator Shoot()
    {
        ballInAir = true;
        meter.moving = false;
        messageText.text = "";

        bool golden = streak == streakForGold;
        bool scored = IsBasket(meter.GetZone());

        yield return ball.Fly(scored, golden);

        if (scored)
            AddBasket(golden);
        else
            messageText.text = "MISS";

        // A miss or a golden shot starts the streak again
        if (!scored || golden)
            streak = 0;
        else
            streak++;

        bool nextIsGold = streak == streakForGold;
        ball.SetGold(nextIsGold);
        if (nextIsGold) audioSource.PlayOneShot(goldSound);

        ball.ResetBall();
        ballInAir = false;
        UpdateHud();

        if (points >= pointsToWin)
            EndLevel(true);
        else
            meter.Restart();
    }

    bool IsBasket(Zone zone)
    {
        if (zone == Zone.Green) return true;
        if (zone == Zone.Red) return false;
        return Random.value < yellowChance;
    }

    void AddBasket(bool golden)
    {
        int multiplier = golden ? 2 : 1;
        points += multiplier;
        timeLeft += level.timePerBasket * multiplier;
        messageText.text = "+" + multiplier;
    }

    void EndLevel(bool won)
    {
        gameOver = true;
        meter.moving = false;
        smoke.gameObject.SetActive(false);

        audioSource.PlayOneShot(won ? winSound : loseSound);
        if (!won) Music.instance.StopMusic();

        bool lastLevel = currentLevel == levels.Length - 1;

        if (!won)
            endTitle.text = "TIME'S UP";
        else if (lastLevel)
            endTitle.text = "YOU BEAT THE GAME!";
        else
            endTitle.text = "LEVEL COMPLETE";

        endBall.sprite = won ? ball.goldFrames[0] : ball.orangeFrames[0];
        endScore.text = Mathf.Min(points, pointsToWin) + " / " + pointsToWin;
        nextButton.SetActive(won && !lastLevel);
        retryButton.SetActive(!won);
        endPanel.SetActive(true);
    }

    void UpdateHud()
    {
        pointsText.text = "POINTS " + points + " / " + pointsToWin;
        streakText.text = "STREAK " + streak + " / " + streakForGold;
        timerText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    // These three are called by the buttons on the end screen
    public void NextLevel()
    {
        currentLevel++;
        SceneManager.LoadScene("Game");
    }

    public void Retry()
    {
        SceneManager.LoadScene("Game");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
