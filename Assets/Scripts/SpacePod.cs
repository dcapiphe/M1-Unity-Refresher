using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SpacePod : MonoBehaviour
{
    public float startSpeed = 4f;    // m/s
    public float mass = 2f;          // kg
    public float brakeForce = -4f;   // N
    public float bayStart = 8f;      // m
    public float bayEnd = 10f;       // m
    public Text infoText;
    public Text resultText;

    float x;
    float velocity;
    float brakeX;
    bool braking;
    bool stopped;

    void Start()
    {
        ResetPod();
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetPod();
            return;
        }

        if (stopped) return;

        if (!braking && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            braking = true;
            brakeX = x;
        }

        Move();
        ShowInfo();

        if (velocity <= 0f)
        {
            stopped = true;
            ShowResult();
        }
    }

    void Move()
    {
        float u = velocity;

        if (braking)
        {
            float a = brakeForce / mass;                          // a = F / m
            velocity = Mathf.Max(0f, u + a * Time.deltaTime);     // v = u + a * dt
        }

        x += (u + velocity) / 2f * Time.deltaTime;                // average velocity * dt
        transform.position = new Vector3(x, 0f, 0f);
    }

    void ResetPod()
    {
        x = 0f;
        velocity = startSpeed;
        braking = false;
        stopped = false;
        transform.position = Vector3.zero;
        resultText.text = "";
        ShowInfo();
    }

    void ShowInfo()
    {
        infoText.text = $"Position: {x:F2} m   Speed: {velocity:F2} m/s";
        if (braking) infoText.text += $"   Braked at: {brakeX:F2} m";
    }

    void ShowResult()
    {
        if (x < bayStart)
            resultText.text = $"Stopped short\n{bayStart - x:F2} m from the dock";
        else if (x > bayEnd)
            resultText.text = $"Overshot\n{x - bayEnd:F2} m from the dock";
        else
            resultText.text = "Docked!";
    }
}
