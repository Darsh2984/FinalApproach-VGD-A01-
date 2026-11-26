
using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class PreparationTimer : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text timerText;

    [Header("Settings")]
    public float preparationTime = 10f;

    public event Action OnTimeExpired;

    private float timeRemaining;
    private bool isRunning;
    private bool unlimitedForStory;

    public bool HasTimeRemaining => unlimitedForStory || timeRemaining > 0f;

    void Awake()
    {
        unlimitedForStory = SceneManager.GetActiveScene().name.StartsWith(
            "Story_", StringComparison.OrdinalIgnoreCase);

        if (unlimitedForStory && timerText != null)
            timerText.gameObject.SetActive(false);
    }

    void Start()
    {
        if (!unlimitedForStory)
            ResetTimer();
    }

    void Update()
    {
        if (!isRunning)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            isRunning = false;

            UpdateDisplay();
            OnTimeExpired?.Invoke();
            return;
        }

        UpdateDisplay();
    }

    public void ResetTimer()
    {
        if (unlimitedForStory)
        {
            isRunning = false;
            if (timerText != null)
                timerText.gameObject.SetActive(false);
            return;
        }

        timeRemaining = preparationTime;
        isRunning = true;
        UpdateDisplay();
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    private void UpdateDisplay()
    {
        if (timerText == null)
            return;

        timerText.text =
            "TIME: " + Mathf.CeilToInt(timeRemaining);

        timerText.color = timeRemaining <= 3f
            ? Color.red
            : Color.white;
    }
}
