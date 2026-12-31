using SaveAndLoadSystem;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ScoreData", menuName = "Scriptable Objects/ScoreData")]
public class ScoreData : ScriptableObject, ISaveable<ScoreSaveData>
{
    public ScoreSaveData scoreRecords;

    [Header("Display")]
    // Best Time
    public string CurrentTimeDisplay;
    public string FinalTimeDisplay = "--:--.--";
    public string BestTimeDisplay = "--:--.--";
    
    // Top Speed
    public string CurrentTopSpeedDisplay; 
    public string BestTopSpeedDisplay = "---- m/s"; 

    // Highest Combo
    public int ComboCounterDisplay => comboCounter;

    [Header("Speed")]
    private float topSpeed;

    [Header("Combo")]
    private int comboCounter;

    [Header("Time")]
    private float timeInSeconds;

    #region Combo Methods
    public void ResetComboCounter()
    {
        comboCounter = 0;
    }

    public void IncrementComboCounter(int amount = 1)
    {
        comboCounter += amount;
    }

    public int GetComboCounter()
    {
        if (comboCounter > scoreRecords.highestPerfectCombos)
        {
            scoreRecords.highestPerfectCombos = comboCounter;
        }
        return comboCounter;
    }
    #endregion

    #region Speed Methods
    public void ResetTopSpeed()
    {
        topSpeed = 0f;
    }

    public void UpdateTopSpeed(float currentSpeed)
    {
        if(currentSpeed < topSpeed) return;
        topSpeed = currentSpeed;
        UpdateTopSpeedDisplay(ref CurrentTopSpeedDisplay, topSpeed);
    }

    public float GetTopSpeed()
    {
        if (topSpeed > scoreRecords.highestSpeed)
        {
            scoreRecords.highestSpeed = topSpeed;
            UpdateTopSpeedDisplay(ref BestTopSpeedDisplay, scoreRecords.highestSpeed);
        }
        return topSpeed;
    }

    private void UpdateTopSpeedDisplay(ref string display, float speed)
    {
        speed = (int)speed;
        display = speed.ToString() + " m/s";
    }
    #endregion

    #region Time Methods
    public void IncrementTimer()
    {
        timeInSeconds += Time.deltaTime;
        UpdateTimeDisplay(ref CurrentTimeDisplay, timeInSeconds);
    }
    public void ResetTimer()
    {
        timeInSeconds = 0;
        UpdateTimeDisplay(ref CurrentTimeDisplay, timeInSeconds);
    }
    public void SetFinalTime()
    {
        float finalTime = timeInSeconds;
        UpdateTimeDisplay(ref FinalTimeDisplay, finalTime);
        if (finalTime < scoreRecords.bestTime)
        {
            scoreRecords.bestTime = finalTime;
            UpdateTimeDisplay(ref BestTimeDisplay, scoreRecords.bestTime);
        }
    }
    public void InitializeBestTime()
    {
        if (scoreRecords.bestTime <= 0f)
        {
            scoreRecords.bestTime = Mathf.Infinity;
        }
        UpdateTimeDisplay(ref BestTimeDisplay, scoreRecords.bestTime);
    }
    private void UpdateTimeDisplay(ref string display, float time)
    {
        int minutes = (int)Mathf.Floor(time / 60);
        int seconds = (int)time % 60;
        int milliseconds = (int)((time * 100) % 100);
        display = string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }
    #endregion

    public void Save(ref ScoreSaveData data)
    {
        data.highestAverageSpeed = scoreRecords.highestAverageSpeed;
        data.highestPerfectCombos = scoreRecords.highestPerfectCombos;
        data.highestSpeed = scoreRecords.highestSpeed;
        data.bestTime = scoreRecords.bestTime;
    }

    public void Load(ScoreSaveData data)
    {
        scoreRecords.highestAverageSpeed =  data.highestAverageSpeed;
        scoreRecords.highestPerfectCombos = data.highestPerfectCombos;
        scoreRecords.highestSpeed = data.highestSpeed;
        scoreRecords.bestTime = data.bestTime;

        UpdateTimeDisplay(ref BestTimeDisplay, scoreRecords.bestTime);
        UpdateTopSpeedDisplay(ref BestTopSpeedDisplay, scoreRecords.highestSpeed);
    }

}

[System.Serializable]
public struct ScoreSaveData
{
    public float highestSpeed;
    public int highestPerfectCombos;
    public float highestAverageSpeed;
    public float bestTime;
}
