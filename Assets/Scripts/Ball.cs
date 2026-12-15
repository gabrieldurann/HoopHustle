using System.Collections;
using UnityEngine;

// The basketball: flies to the hoop, spins, and turns gold.
public class Ball : MonoBehaviour
{
    public Sprite[] orangeFrames;
    public Sprite[] goldFrames;
    public GameObject glow;

    public Transform hoopTarget;  // the middle of the rim
    public float flightTime = 1f;
    public float dropTime = 0.25f;
    public float arcHeight = 2f;
    public float missDistance = 0.9f;
    public float endScale = 0.45f; // the ball gets smaller as it flies away

    public AudioClip shootSound;
    public AudioClip scoreSound;
    public AudioClip goldScoreSound;
    public AudioClip missSound;

    AudioSource audioSource;
    SpriteRenderer spriteRenderer;
    Sprite[] frames;
    Vector3 startPosition;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPosition = transform.position;
        SetGold(false);
    }

    public void SetGold(bool gold)
    {
        frames = gold ? goldFrames : orangeFrames;
        spriteRenderer.sprite = frames[0];
        glow.SetActive(gold);
    }

    // GameManager waits for this to finish before it counts the points
    public IEnumerator Fly(bool scored, bool golden)
    {
        audioSource.PlayOneShot(shootSound);

        Vector3 target = hoopTarget.position;
        if (!scored)
        {
            // A miss goes to the left or the right of the rim
            float side = Random.value < 0.5f ? -1f : 1f;
            target.x += side * missDistance;
        }

        // Fly in an arc
        float timer = 0f;
        while (timer < flightTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / flightTime);

            Vector3 position = Vector3.Lerp(startPosition, target, t);
            position.y += arcHeight * 4f * t * (1f - t);
            transform.position = position;
            transform.localScale = Vector3.one * Mathf.Lerp(1f, endScale, t);
            Spin(timer);
            yield return null;
        }

        if (!scored)
            audioSource.PlayOneShot(missSound);
        else if (golden)
            audioSource.PlayOneShot(goldScoreSound);
        else
            audioSource.PlayOneShot(scoreSound);

        // Drop down, through the net or past it
        timer = 0f;
        while (timer < dropTime)
        {
            timer += Time.deltaTime;
            transform.position = target + Vector3.down * 0.8f * (timer / dropTime);
            yield return null;
        }
    }

    void Spin(float timer)
    {
        int frame = (int)(timer * 12f) % frames.Length;
        spriteRenderer.sprite = frames[frame];
    }

    public void ResetBall()
    {
        transform.position = startPosition;
        transform.localScale = Vector3.one;
        spriteRenderer.sprite = frames[0];
    }
}
