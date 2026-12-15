using UnityEngine;

// The rooftop hazard. A puff drifts in as a warning, then the cloud covers the hoop.
public class Smoke : MonoBehaviour
{
    public Transform puff;        // the warning
    public GameObject cloud;      // the smoke over the hoop and the haze on the screen

    public float firstCloud = 10f;
    public float repeatTime = 15f;
    public float cloudTime = 4f;
    public float warningTime = 1f;
    public float puffStartX = -5.6f;
    public float puffEndX = -0.6f;

    public bool isActive;

    float timer;                  // counts down to the next cloud, goes below 0 while it is here

    void Start()
    {
        timer = firstCloud;
        puff.gameObject.SetActive(false);
        cloud.SetActive(false);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= -cloudTime)
        {
            timer += repeatTime;
        }

        isActive = timer <= 0f;
        cloud.SetActive(isActive);

        bool warning = timer > 0f && timer <= warningTime;
        puff.gameObject.SetActive(warning);
        if (warning)
        {
            float t = 1f - timer / warningTime;
            float x = Mathf.Lerp(puffStartX, puffEndX, t);
            puff.position = new Vector3(x, puff.position.y, 0f);
        }
    }
}
