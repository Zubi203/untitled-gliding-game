using SaveAndLoadSystem;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ScoreData", menuName = "Scriptable Objects/ScoreData")]
public class ScoreData : ScriptableObject, ISaveable<ScoreSaveData>
{
    public ScoreSaveData scoreRecords;

    [Header("Display")]
    public string CurrentTimeDisplay;
    public string TopSpeedDisplay;
    public string FinalTimeDisplay;
    public string ComboCounterDisplay;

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
    }

    public float GetTopSpeed()
    {
        if (topSpeed > scoreRecords.highestSpeed)
        {
            scoreRecords.highestSpeed = topSpeed;
        }
        return topSpeed;
    }

    #endregion

    #region Time Methods
    public void IncrementTimer()
    {
        timeInSeconds += Time.deltaTime;
        UpdateTimeDisplay();
    }
    public void ResetTimer()
    {
        timeInSeconds = 0;
        UpdateTimeDisplay();
    }
    private void UpdateTimeDisplay()
    {
        int minutes = (int)Mathf.Floor(timeInSeconds / 60);
        int seconds = (int)timeInSeconds % 60;
        int milliseconds = (int)((timeInSeconds * 100) % 100);
        CurrentTimeDisplay = string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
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
