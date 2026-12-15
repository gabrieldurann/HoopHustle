// The settings for one level. The list of levels is filled in on the GameManager in the Inspector.
[System.Serializable]
public class LevelData
{
    public bool rooftop;          // false = alley, true = rooftop
    public bool smoke;            // does this level have the smoke hazard?
    public float markerSpeed;     // bar lengths per second
    public float redSize;         // part of the bar that is red (0 to 1)
    public float yellowSize;      // part of the bar that is yellow, green is what is left
    public float startTime;       // seconds on the clock
    public float timePerBasket;   // seconds added by a basket (only the last level), doubled for a golden ball
}
