using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeManager : MonoBehaviour
{
    public static Action OnMinuteChanged;
    public static Action OnHourChanged;

    public static int Minute { get; private set; }
    public static int Hour { get; private set; }

    [SerializeField] private string endSceneName = "EndScene";
    [SerializeField] private int shiftLengthHours = 12;

    private float minToIRL = .5f;
    private float timer;
    private int startHour = 10;
    private bool shiftEnded;

    void Start()
    {
        Minute = 0;
        Hour = startHour;
        timer = minToIRL;
        shiftEnded = false;
    }

    void Update()
    {
        if (shiftEnded) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            Minute++;
            if (Minute >= 60)
            {
                Minute = 0;
                Hour++;

                if (Hour >= 24)
                    Hour = 0;

                OnHourChanged?.Invoke();

                // Hours passed since the shift started (handles the wrap past midnight)
                int hoursPassed = (Hour - startHour + 24) % 24;
                if (hoursPassed == shiftLengthHours % 24)
                {
                    EndShift();
                    return;
                }
            }

            OnMinuteChanged?.Invoke();
            timer = minToIRL;
        }
    }

    void EndShift()
    {
        shiftEnded = true;
        SceneManager.LoadScene(endSceneName);
    }
}