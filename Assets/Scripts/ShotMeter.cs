using UnityEngine;

public enum Zone { Red, Yellow, Green }

// The vertical bar. The marker moves up and down and the zone under it decides the shot.
public class ShotMeter : MonoBehaviour
{
    public RectTransform redBar;
    public RectTransform yellowBar;
    public RectTransform greenBar;
    public RectTransform marker;

    public float speed;
    public bool moving;
    public float position;        // 0 = bottom of the bar, 1 = top

    float redSize;
    float yellowSize;
    int direction = 1;

    void Update()
    {
        if (!moving) return;

        position += direction * speed * Time.deltaTime;

        if (position >= 1f)
        {
            position = 1f;
            direction = -1;
        }
        else if (position <= 0f)
        {
            position = 0f;
            direction = 1;
        }

        PlaceMarker();
    }

    public void SetZones(float red, float yellow)
    {
        redSize = red;
        yellowSize = yellow;

        // Anchors go from 0 to 1, the same as the zone sizes
        SetBar(redBar, 0f, red);
        SetBar(yellowBar, red, red + yellow);
        SetBar(greenBar, red + yellow, 1f);
    }

    void SetBar(RectTransform bar, float bottom, float top)
    {
        bar.anchorMin = new Vector2(0f, bottom);
        bar.anchorMax = new Vector2(1f, top);
    }

    public Zone GetZone()
    {
        if (position < redSize) return Zone.Red;
        if (position < redSize + yellowSize) return Zone.Yellow;
        return Zone.Green;
    }

    public void Restart()
    {
        position = 0f;
        direction = 1;
        moving = true;
        PlaceMarker();
    }

    void PlaceMarker()
    {
        marker.anchorMin = new Vector2(0.5f, position);
        marker.anchorMax = new Vector2(0.5f, position);
    }
}
